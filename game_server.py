"""Game Sync Server connecting the Android Unity client to Supabase PostgreSQL."""

from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
import hashlib
import hmac
import json
import os
import re
import ssl
import threading
from urllib.parse import parse_qs, urlparse
import pg8000.native


def load_env(path: str = ".env") -> dict:
    env = {}
    if not os.path.isfile(path):
        return env
    with open(path, "r", encoding="utf-8") as f:
        for line in f:
            line = line.strip()
            if not line or line.startswith("#") or "=" not in line:
                continue
            k, v = line.split("=", 1)
            env[k.strip()] = v.strip().strip('"').strip("'")
    return env


ENV = load_env()
DB_URL = ENV.get("DIRECT_URL") or ENV.get("DATABASE_URL")
if not DB_URL:
    raise RuntimeError("DIRECT_URL or DATABASE_URL must be set in .env")

PARSED_DB = urlparse(DB_URL)
SSL_CTX = ssl.create_default_context()
SSL_CTX.check_hostname = False
SSL_CTX.verify_mode = ssl.CERT_NONE

DB_LOCK = threading.Lock()
_CONN = None


def get_conn() -> pg8000.native.Connection:
    global _CONN
    if _CONN is None:
        _CONN = pg8000.native.Connection(
            user=PARSED_DB.username,
            password=PARSED_DB.password,
            host=PARSED_DB.hostname,
            port=PARSED_DB.port or 5432,
            database=PARSED_DB.path.lstrip("/") or "postgres",
            ssl_context=SSL_CTX,
        )
    return _CONN


def run_db(fn):
    global _CONN
    with DB_LOCK:
        for attempt in range(2):
            try:
                conn = get_conn()
                return fn(conn)
            except Exception:
                if _CONN is not None:
                    try:
                        _CONN.close()
                    except Exception:
                        pass
                    _CONN = None
                if attempt == 1:
                    raise


def hash_password(password: str) -> str:
    salt = os.urandom(16)
    dk = hashlib.pbkdf2_hmac("sha256", password.encode("utf-8"), salt, 100_000)
    return salt.hex() + ":" + dk.hex()


def verify_password(password: str, stored: str) -> bool:
    if not stored or ":" not in stored:
        return False
    salt_hex, dk_hex = stored.split(":", 1)
    try:
        salt = bytes.fromhex(salt_hex)
        expected = bytes.fromhex(dk_hex)
    except ValueError:
        return False
    actual = hashlib.pbkdf2_hmac("sha256", password.encode("utf-8"), salt, 100_000)
    return hmac.compare_digest(actual, expected)


ACCOUNT_RE = re.compile(r"^[A-Za-z0-9_]{3,24}$")


def ensure_player_row(conn, account_name: str) -> None:
    conn.run(
        """
        INSERT INTO public.players (account_name)
        VALUES (:acc)
        ON CONFLICT (account_name) DO NOTHING;
        """,
        acc=account_name,
    )


class GameSyncHandler(BaseHTTPRequestHandler):
    def _send_json(self, code: int, data: dict) -> None:
        body = json.dumps(data, separators=(",", ":")).encode("utf-8")
        self.send_response(code)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def _send_raw(self, code: int, body: bytes) -> None:
        self.send_response(code)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def do_GET(self) -> None:
        parsed = urlparse(self.path)
        qs = parse_qs(parsed.query)
        if parsed.path == "/health":
            self._send_json(200, {"ok": True})
            return

        if parsed.path == "/save":
            account = (qs.get("account") or ["offline_player"])[0]
            rows = run_db(
                lambda c: c.run(
                    "SELECT save_json::text FROM public.players WHERE account_name = :acc;",
                    acc=account,
                )
            )
            if not rows or not rows[0][0] or rows[0][0] == "{}":
                self._send_json(404, {"error": "save not found"})
                return
            self._send_raw(200, rows[0][0].encode("utf-8"))
            return

        if parsed.path == "/chat":
            channel = int((qs.get("channel") or ["0"])[0])
            rows = run_db(
                lambda c: c.run(
                    """
                    SELECT channel_id, player_name, level, icon, content,
                           EXTRACT(EPOCH FROM created_at)::bigint * 1000
                    FROM public.chat_messages
                    WHERE channel_id = :ch
                    ORDER BY id DESC LIMIT 30;
                    """,
                    ch=channel,
                )
            )
            msgs = [
                {
                    "channelId": r[0],
                    "name": r[1],
                    "lv": r[2],
                    "icon": r[3],
                    "content": r[4],
                    "time": int(r[5]),
                }
                for r in reversed(rows)
            ]
            self._send_json(200, {"ok": True, "messages": msgs})
            return

        if parsed.path == "/boss":
            account = (qs.get("account") or ["offline_player"])[0]
            def _get_boss(c):
                b = c.run("SELECT boss_lv, boss_hp, max_hp, killer_name FROM public.world_boss WHERE id = 1;")
                top = c.run(
                    """
                    SELECT account_name, player_name, level, icon, damage
                    FROM public.world_boss_damage
                    ORDER BY damage DESC LIMIT 10;
                    """
                )
                me = c.run(
                    "SELECT damage, attack_count FROM public.world_boss_damage WHERE account_name = :acc;",
                    acc=account,
                )
                return b, top, me

            b_rows, top_rows, me_rows = run_db(_get_boss)
            lv, hp, max_hp, killer = b_rows[0] if b_rows else (1, 10000000.0, 10000000.0, "")
            top_ten = []
            my_rank = 0
            for idx, r in enumerate(top_rows, 1):
                if r[0] == account:
                    my_rank = idx
                top_ten.append({
                    "rank": idx,
                    "name": r[1],
                    "lv": r[2],
                    "icon": r[3],
                    "damage": float(r[4]),
                })
            my_dam = float(me_rows[0][0]) if me_rows else 0.0
            my_cnt = int(me_rows[0][1]) if me_rows else 0
            if my_rank == 0 and my_dam > 0:
                r_rows = run_db(
                    lambda c: c.run(
                        "SELECT COUNT(*) + 1 FROM public.world_boss_damage WHERE damage > :dmg;",
                        dmg=my_dam,
                    )
                )
                if r_rows:
                    my_rank = int(r_rows[0][0])
            self._send_json(200, {
                "ok": True,
                "bossLv": lv,
                "bossHP": float(hp),
                "maxHP": float(max_hp),
                "killerName": killer,
                "myDamage": my_dam,
                "myRank": my_rank,
                "attackCount": my_cnt,
                "topTen": top_ten,
            })
            return

        if parsed.path == "/arena/tops":
            rows = run_db(
                lambda c: c.run(
                    """
                    SELECT account_name, player_name, level, COALESCE(save_json->>'playerIcon', ''), arena_rank, save_json::text
                    FROM public.players
                    WHERE account_name NOT IN ('test_verify', 'test_user1', 'offline_player')
                    ORDER BY level DESC, updated_at DESC
                    LIMIT 20;
                    """
                )
            )
            tops = []
            for idx, r in enumerate(rows, 1):
                acc, pname, lv, icon, arank, sjson_txt = r
                hero_ids = []
                try:
                    sj = json.loads(sjson_txt) if sjson_txt else {}
                    for h in (sj.get("heroes") or [])[:5]:
                        hid = int(h.get("heroId") or 0)
                        if hid > 0:
                            hero_ids.append(hid)
                except Exception:
                    pass
                if not hero_ids:
                    hero_ids = [1001, 1002, 1004, 1005, 1007]
                tops.append({
                    "rank": idx,
                    "account": acc,
                    "name": pname or acc,
                    "level": int(lv or 1),
                    "icon": icon or "",
                    "heroIds": hero_ids,
                })
            self._send_json(200, {"ok": True, "tops": tops})
            return

        self._send_json(404, {"error": "not found"})

    def do_POST(self) -> None:
        parsed = urlparse(self.path)
        qs = parse_qs(parsed.query)
        length = int(self.headers.get("Content-Length", "0"))
        raw = self.rfile.read(length) if length > 0 else b"{}"
        account = (qs.get("account") or ["offline_player"])[0]

        if parsed.path == "/auth/register":
            try:
                body = json.loads(raw.decode("utf-8"))
            except Exception:
                self._send_json(400, {"ok": False, "error": "Invalid JSON"})
                return
            acc = str(body.get("account") or "").strip()
            pwd = str(body.get("password") or "")
            if not ACCOUNT_RE.match(acc):
                self._send_json(400, {"ok": False, "error": "Tai khoan 3-24 ky tu (chu, so, _)"})
                return
            if len(pwd) < 4:
                self._send_json(400, {"ok": False, "error": "Mat khau toi thieu 4 ky tu"})
                return

            existing = run_db(
                lambda c: c.run(
                    "SELECT 1 FROM public.players WHERE account_name = :acc;",
                    acc=acc,
                )
            )
            if existing:
                self._send_json(409, {"ok": False, "error": "Tai khoan da ton tai"})
                return

            pw_hash = hash_password(pwd)
            run_db(
                lambda c: c.run(
                    """
                    INSERT INTO public.players (account_name, player_name, password_hash)
                    VALUES (:acc, :acc, :ph);
                    """,
                    acc=acc,
                    ph=pw_hash,
                )
            )
            print(f"[REGISTER] account={acc}", flush=True)
            self._send_json(200, {"ok": True, "account": acc})
            return

        if parsed.path == "/auth/login":
            try:
                body = json.loads(raw.decode("utf-8"))
            except Exception:
                self._send_json(400, {"ok": False, "error": "Invalid JSON"})
                return
            acc = str(body.get("account") or "").strip()
            pwd = str(body.get("password") or "")
            rows = run_db(
                lambda c: c.run(
                    "SELECT password_hash FROM public.players WHERE account_name = :acc;",
                    acc=acc,
                )
            )
            if not rows or not rows[0][0] or not verify_password(pwd, rows[0][0]):
                self._send_json(401, {"ok": False, "error": "Sai tai khoan hoac mat khau"})
                return
            print(f"[LOGIN] account={acc}", flush=True)
            self._send_json(200, {"ok": True, "account": acc})
            return

        if parsed.path == "/save":
            try:
                data = json.loads(raw.decode("utf-8"))
            except Exception:
                self._send_json(400, {"error": "invalid json"})
                return

            player_name = str(data.get("playerName") or "Anh Hung")
            level = int(float(data.get("level") or 1))
            gold = int(float(data.get("gold") or 0))
            coin = int(float(data.get("coin") or 0))
            vip_exp = int(float(data.get("vipExp") or 0))
            arena_rank = int(float(data.get("arenaRank") or 9999))
            save_text = json.dumps(data, ensure_ascii=False)

            def _upsert(c):
                c.run(
                    """
                    INSERT INTO public.players
                        (account_name, player_name, level, gold, coin, vip_exp, arena_rank, save_json, updated_at)
                    VALUES
                        (:acc, :pname, :lv, :gold, :coin, :vip, :rank, CAST(:sjson AS jsonb), now())
                    ON CONFLICT (account_name) DO UPDATE SET
                        player_name = EXCLUDED.player_name,
                        level = EXCLUDED.level,
                        gold = EXCLUDED.gold,
                        coin = EXCLUDED.coin,
                        vip_exp = EXCLUDED.vip_exp,
                        arena_rank = EXCLUDED.arena_rank,
                        save_json = EXCLUDED.save_json,
                        updated_at = now();
                    """,
                    acc=account,
                    pname=player_name,
                    lv=level,
                    gold=gold,
                    coin=coin,
                    vip=vip_exp,
                    rank=arena_rank,
                    sjson=save_text,
                )

            run_db(_upsert)
            print(f"[SAVE] account={account} lv={level} gold={gold} coin={coin}", flush=True)
            self._send_json(200, {"ok": True})
            return

        if parsed.path == "/action":
            opcode = (qs.get("opcode") or ["0"])[0]
            payload_text = raw.decode("utf-8", errors="ignore") or "{}"

            def _log(c):
                try:
                    c.run(
                        """
                        INSERT INTO public.player_actions (account_name, action, payload)
                        VALUES (:acc, :act, CAST(:pl AS jsonb));
                        """,
                        acc=account,
                        act=f"opcode_{opcode}",
                        pl=payload_text,
                    )
                except Exception:
                    ensure_player_row(c, account)
                    c.run(
                        """
                        INSERT INTO public.player_actions (account_name, action, payload)
                        VALUES (:acc, :act, CAST(:pl AS jsonb));
                        """,
                        acc=account,
                        act=f"opcode_{opcode}",
                        pl=payload_text,
                    )

            run_db(_log)
            self._send_json(200, {"ok": True})
            return

        if parsed.path == "/chat":
            try:
                body = json.loads(raw.decode("utf-8"))
            except Exception:
                self._send_json(400, {"ok": False, "error": "Invalid JSON"})
                return
            channel = int(body.get("channelId") or 0)
            acc = str(body.get("account") or account)
            pname = str(body.get("name") or acc)
            lv = int(body.get("lv") or 1)
            icon = str(body.get("icon") or "")
            content = str(body.get("content") or "").strip()[:200]
            if not content:
                self._send_json(400, {"ok": False, "error": "Empty message"})
                return

            def _post_chat(c):
                c.run(
                    """
                    INSERT INTO public.chat_messages (channel_id, account_name, player_name, level, icon, content)
                    VALUES (:ch, :acc, :pname, :lv, :icon, :content);
                    """,
                    ch=channel,
                    acc=acc,
                    pname=pname,
                    lv=lv,
                    icon=icon,
                    content=content,
                )
                return c.run(
                    """
                    SELECT channel_id, player_name, level, icon, content,
                           EXTRACT(EPOCH FROM created_at)::bigint * 1000
                    FROM public.chat_messages
                    WHERE channel_id = :ch
                    ORDER BY id DESC LIMIT 30;
                    """,
                    ch=channel,
                )

            rows = run_db(_post_chat)
            msgs = [
                {
                    "channelId": r[0],
                    "name": r[1],
                    "lv": r[2],
                    "icon": r[3],
                    "content": r[4],
                    "time": int(r[5]),
                }
                for r in reversed(rows)
            ]
            print(f"[CHAT] ch={channel} {pname}: {content}", flush=True)
            self._send_json(200, {"ok": True, "messages": msgs})
            return

        if parsed.path == "/boss/attack":
            try:
                body = json.loads(raw.decode("utf-8"))
            except Exception:
                self._send_json(400, {"ok": False, "error": "Invalid JSON"})
                return
            acc = str(body.get("account") or account)
            pname = str(body.get("name") or acc)
            lv = int(body.get("lv") or 1)
            icon = str(body.get("icon") or "")
            dmg = max(1000.0, float(body.get("damage") or 25000.0))

            def _attack(c):
                b = c.run("SELECT boss_lv, boss_hp, max_hp FROM public.world_boss WHERE id = 1;")[0]
                boss_lv, boss_hp, max_hp = int(b[0]), float(b[1]), float(b[2])
                new_hp = boss_hp - dmg
                is_win = False
                if new_hp <= 0:
                    is_win = True
                    boss_lv += 1
                    new_hp = 10000000.0 * boss_lv
                    c.run(
                        """
                        UPDATE public.world_boss
                        SET boss_lv = :lv, boss_hp = :hp, max_hp = :hp, killer_name = :k, updated_at = now()
                        WHERE id = 1;
                        """,
                        lv=boss_lv,
                        hp=new_hp,
                        k=pname,
                    )
                else:
                    c.run(
                        "UPDATE public.world_boss SET boss_hp = :hp, updated_at = now() WHERE id = 1;",
                        hp=new_hp,
                    )
                c.run(
                    """
                    INSERT INTO public.world_boss_damage (account_name, player_name, level, icon, damage, attack_count, updated_at)
                    VALUES (:acc, :pname, :lv, :icon, :dmg, 1, now())
                    ON CONFLICT (account_name) DO UPDATE SET
                        player_name = EXCLUDED.player_name,
                        level = EXCLUDED.level,
                        icon = EXCLUDED.icon,
                        damage = public.world_boss_damage.damage + EXCLUDED.damage,
                        attack_count = public.world_boss_damage.attack_count + 1,
                        updated_at = now();
                    """,
                    acc=acc,
                    pname=pname,
                    lv=lv,
                    icon=icon,
                    dmg=dmg,
                )
                return boss_lv, new_hp, is_win, boss_hp

            new_lv, new_hp, is_win, prev_hp = run_db(_attack)
            print(f"[BOSS] {pname} dealt {int(dmg)} dmg -> bossLv={new_lv} hp={int(new_hp)}", flush=True)
            self._send_json(200, {"ok": True, "bossLv": new_lv, "bossHP": new_hp, "prevHP": prev_hp, "isWin": is_win, "damage": dmg})
            return

        self._send_json(404, {"error": "not found"})

    def log_message(self, format: str, *args) -> None:
        return


def main() -> None:
    port = int(os.environ.get("GAME_SERVER_PORT", "9001"))
    server = ThreadingHTTPServer(("0.0.0.0", port), GameSyncHandler)
    print(f"Game Sync Server running on http://0.0.0.0:{port} (connected to Supabase)")
    try:
        server.serve_forever()
    except KeyboardInterrupt:
        print("\nShutting down Game Sync Server...")
        server.server_close()


if __name__ == "__main__":
    main()
