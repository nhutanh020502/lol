"""Verify Supabase PostgreSQL connection and initialize game tables."""

import os
import ssl
from urllib.parse import urlparse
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


def main() -> None:
    env = load_env()
    direct_url = env.get("DIRECT_URL")
    if not direct_url:
        raise RuntimeError("DIRECT_URL not found in .env")

    parsed = urlparse(direct_url)
    ctx = ssl.create_default_context()
    ctx.check_hostname = False
    ctx.verify_mode = ssl.CERT_NONE
    conn = pg8000.native.Connection(
        user=parsed.username,
        password=parsed.password,
        host=parsed.hostname,
        port=parsed.port or 5432,
        database=parsed.path.lstrip("/") or "postgres",
        ssl_context=ctx,
    )

    version = conn.run("SELECT version()")[0][0]
    print("Connected to:", version[:80])

    conn.run(
        """
        CREATE TABLE IF NOT EXISTS public.players (
            id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
            account_name text UNIQUE NOT NULL,
            player_name text NOT NULL DEFAULT 'Anh Hung',
            level int NOT NULL DEFAULT 1,
            gold bigint NOT NULL DEFAULT 0,
            coin bigint NOT NULL DEFAULT 0,
            vip_exp int NOT NULL DEFAULT 0,
            arena_rank int NOT NULL DEFAULT 9999,
            password_hash text,
            save_json jsonb NOT NULL DEFAULT '{}'::jsonb,
            created_at timestamptz NOT NULL DEFAULT now(),
            updated_at timestamptz NOT NULL DEFAULT now()
        );
        """
    )

    conn.run("ALTER TABLE public.players ADD COLUMN IF NOT EXISTS password_hash text;")

    conn.run(
        """
        CREATE TABLE IF NOT EXISTS public.player_actions (
            id bigserial PRIMARY KEY,
            account_name text NOT NULL REFERENCES public.players(account_name) ON DELETE CASCADE,
            action text NOT NULL,
            payload jsonb NOT NULL DEFAULT '{}'::jsonb,
            created_at timestamptz NOT NULL DEFAULT now()
        );
        """
    )

    conn.run(
        "CREATE INDEX IF NOT EXISTS idx_player_actions_account_time ON public.player_actions (account_name, created_at DESC);"
    )

    conn.run(
        """
        CREATE TABLE IF NOT EXISTS public.chat_messages (
            id bigserial PRIMARY KEY,
            channel_id int NOT NULL DEFAULT 0,
            account_name text NOT NULL,
            player_name text NOT NULL,
            level int NOT NULL DEFAULT 1,
            icon text NOT NULL DEFAULT '',
            content text NOT NULL,
            created_at timestamptz NOT NULL DEFAULT now()
        );
        """
    )

    conn.run(
        """
        CREATE TABLE IF NOT EXISTS public.world_boss (
            id int PRIMARY KEY DEFAULT 1,
            boss_lv int NOT NULL DEFAULT 1,
            boss_hp double precision NOT NULL DEFAULT 10000000,
            max_hp double precision NOT NULL DEFAULT 10000000,
            killer_name text NOT NULL DEFAULT '',
            updated_at timestamptz NOT NULL DEFAULT now()
        );
        """
    )
    conn.run(
        "INSERT INTO public.world_boss (id, boss_lv, boss_hp, max_hp) VALUES (1, 1, 10000000, 10000000) ON CONFLICT (id) DO NOTHING;"
    )

    conn.run(
        """
        CREATE TABLE IF NOT EXISTS public.world_boss_damage (
            account_name text PRIMARY KEY,
            player_name text NOT NULL,
            level int NOT NULL DEFAULT 1,
            icon text NOT NULL DEFAULT '',
            damage double precision NOT NULL DEFAULT 0,
            attack_count int NOT NULL DEFAULT 0,
            updated_at timestamptz NOT NULL DEFAULT now()
        );
        """
    )

    # Enable Row Level Security so public anon key cannot read/write all players directly
    conn.run("ALTER TABLE public.players ENABLE ROW LEVEL SECURITY;")
    conn.run("ALTER TABLE public.player_actions ENABLE ROW LEVEL SECURITY;")
    conn.run("ALTER TABLE public.chat_messages ENABLE ROW LEVEL SECURITY;")
    conn.run("ALTER TABLE public.world_boss ENABLE ROW LEVEL SECURITY;")
    conn.run("ALTER TABLE public.world_boss_damage ENABLE ROW LEVEL SECURITY;")

    tables = conn.run(
        "SELECT tablename FROM pg_tables WHERE schemaname = 'public' ORDER BY tablename;"
    )
    print("Public tables:", [t[0] for t in tables])
    conn.close()
    print("Supabase schema setup complete!")


if __name__ == "__main__":
    main()
