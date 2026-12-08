"""Generate CHAMPIONS_AUDIT.md from tools/heroes_audit.json and LoL master list."""

import json
import re


LOL_173 = [
    "Aatrox", "Ahri", "Akali", "Akshan", "Alistar", "Ambessa", "Amumu", "Anivia", "Annie", "Aphelios",
    "Ashe", "Aurelion Sol", "Aurora", "Azir", "Bard", "Bel'Veth", "Blitzcrank", "Brand", "Braum", "Briar",
    "Caitlyn", "Camille", "Cassiopeia", "Cho'Gath", "Corki", "Darius", "Diana", "Dr. Mundo", "Draven", "Ekko",
    "Elise", "Evelynn", "Ezreal", "Fiddlesticks", "Fiora", "Fizz", "Galio", "Gangplank", "Garen", "Gnar",
    "Gragas", "Graves", "Gwen", "Hecarim", "Heimerdinger", "Hwei", "Illaoi", "Irelia", "Ivern", "Janna",
    "Jarvan IV", "Jax", "Jayce", "Jhin", "Jinx", "K'Sante", "Kai'Sa", "Kalista", "Karma", "Karthus",
    "Kassadin", "Katarina", "Kayle", "Kayn", "Kennen", "Kha'Zix", "Kindred", "Kled", "Kog'Maw", "Leblanc",
    "Lee Sin", "Leona", "Lillia", "Lissandra", "Locke", "Lucian", "Lulu", "Lux", "Malphite", "Malzahar",
    "Maokai", "Master Yi", "Mel", "Milio", "Miss Fortune", "Mordekaiser", "Morgana", "Naafiri", "Nami", "Nasus",
    "Nautilus", "Neeko", "Nidalee", "Nilah", "Nocturne", "Nunu & Willump", "Olaf", "Orianna", "Ornn", "Pantheon",
    "Poppy", "Pyke", "Qiyana", "Quinn", "Rakan", "Rammus", "Rek'Sai", "Rell", "Renata Glasc", "Renekton",
    "Rengar", "Riven", "Rumble", "Ryze", "Samira", "Sejuani", "Senna", "Seraphine", "Sett", "Shaco",
    "Shen", "Shyvana", "Singed", "Sion", "Sivir", "Skarner", "Smolder", "Sona", "Soraka", "Swain",
    "Sylas", "Syndra", "Tahm Kench", "Taliyah", "Talon", "Taric", "Teemo", "Thresh", "Tristana", "Trundle",
    "Tryndamere", "Twisted Fate", "Twitch", "Udyr", "Urgot", "Varus", "Vayne", "Veigar", "Vel'Koz", "Vex",
    "Vi", "Viego", "Viktor", "Vladimir", "Volibear", "Warwick", "Wukong", "Xayah", "Xerath", "Xin Zhao",
    "Yasuo", "Yone", "Yorick", "Yuumi", "Yunara", "Zaahen", "Zac", "Zed", "Zeri", "Ziggs",
    "Zilean", "Zoe", "Zyra",
]


def norm(s: str) -> str:
    return re.sub(r"[^a-z0-9]", "", s.lower().strip())


def main() -> None:
    with open("tools/heroes_audit.json", "r", encoding="utf-8") as f:
        data = json.load(f)

    heroes = data["heroes"]
    skills = {int(k): v for k, v in data["skills"].items()}

    game_names = {norm(h["name"]) for h in heroes}
    missing = [c for c in LOL_173 if norm(c) not in game_names]

    lines = []
    lines.append("# CHAMPIONS_AUDIT.md — Kiểm Tra Giao Diện Thiếu & Danh Sách Tướng / Kỹ Năng")
    lines.append("")
    lines.append("## 1. Các tính năng đang thiếu có sẵn `.bundle` giao diện chưa?")
    lines.append("**Câu trả lời: ĐÃ CÓ SẴN ĐẦY ĐỦ UI `.bundle` TRONG `apk_extracted/assets/res/android/ngui/` — KHÔNG CẦN VẼ THÊM.**")
    lines.append("Chỉ thiếu phần code xử lý ở server (`OfflineServer.dll` / `game_server.py`):")
    lines.append("- **Boss Thế Giới**: `BossFrame.bundle`, `BossBonusFrame.bundle`, `BossExplainFrame.bundle`, `BossHurtRankFrame.bundle`")
    lines.append("- **Chat Thế Giới**: `ChatRoomFrame.bundle`, `ChatRoomAtlas.bundle`")
    lines.append("- **Sự kiện / Hoạt động**: `OperatingActFrame.bundle`, `OperatingActAtlas.bundle`")
    lines.append("- **Cửa hàng / Nạp**: `ShopFrame.bundle`, `ShopAtlas.bundle`, `ShopPreviewAtlas.bundle`")
    lines.append("- **Hộp thư**: `EmailFrame.bundle`, `EmailAtlas.bundle`, `EmailPreviewAtlas.bundle`")
    lines.append("- **Đấu trường**: `ArenaFrame.bundle`, `ArenaExplainFrame.bundle`, `ArenaRank.bundle`, `ArenaReport.bundle`, `ArenaPlayerInfoFrame.bundle`, `ArenaTopup.bundle`")
    lines.append("")
    lines.append("---")
    lines.append("")
    lines.append("## 2. Tổng quan đối chiếu Tướng với LMHT bản gốc (2026)")
    lines.append(f"- **Tổng số nhân vật trong game (`HeroConfig.bundle`)**: **{len(heroes)}** (gồm **49 tướng LMHT** + **1 nhân vật đặc biệt: Bạch Nương Tử**).")
    lines.append(f"- **Tổng số tướng LMHT bản gốc (tính đến 2026)**: **{len(LOL_173)}** tướng.")
    lines.append(f"- **Số tướng LMHT còn thiếu**: **{len(missing)}** tướng.")
    lines.append("")
    lines.append("---")
    lines.append("")
    lines.append("## 3. Chi tiết 50 Nhân vật & Toàn bộ Kỹ năng hiện có trong game")
    lines.append("")

    prop_map = {1: "Sức mạnh (Đấu sĩ/Tank)", 2: "Nhanh nhẹn (Xạ thủ/Sát thủ)", 3: "Trí tuệ (Pháp sư/Hỗ trợ)"}
    row_map = {1: "Hàng trước", 2: "Hàng giữa", 3: "Hàng sau"}

    for idx, h in enumerate(heroes, 1):
        hide_tag = " *(Ẩn: `isHide=true`)*" if h["is_hide"] else ""
        ptype = prop_map.get(h["prop_type"], str(h["prop_type"]))
        rtype = row_map.get(h["row_type"], str(h["row_type"]))
        lines.append(f"### {idx}. {h['name']} (ID: `{h['id']}`){hide_tag}")
        lines.append(f"- **Phân loại**: {ptype} | **Vị trí**: {rtype} | **Sao khởi đầu**: {h['init_star']}★ | **Asset**: `{h['card_name']}`")
        if h["desc"]:
            lines.append(f"- **Mô tả**: {h['desc']}")
        lines.append("- **Danh sách kỹ năng**:")
        s_ids = [h["main_skill"]] + [x for x in h["other_skills"] if x]
        for s_idx, sid in enumerate(s_ids):
            sk = skills.get(sid)
            if not sk:
                lines.append(f"  - `[Skill {sid}]`: *(Không tìm thấy trong SkillConfig)*")
                continue
            role_label = "Tuyệt chiêu (Ulti)" if s_idx == 0 else ("Đánh thường" if s_idx == 1 else f"Kỹ năng {s_idx}")
            sname = sk["name"] or f"Skill #{sid}"
            sdesc = (sk["desc"] or "").replace("\n", " ").strip()
            cd_str = f"CD: {sk['cd']:.1f}s" if sk["cd"] > 0 else "Bị động / Tự động"
            lines.append(f"  - **{role_label} — {sname}** (`ID: {sid}`, {cd_str}): {sdesc}")
        lines.append("")

    lines.append("---")
    lines.append("")
    lines.append(f"## 4. Danh sách {len(missing)} Tướng LMHT bản gốc còn thiếu")
    lines.append("")
    for i, name in enumerate(missing, 1):
        lines.append(f"{i}. {name}")

    with open("CHAMPIONS_AUDIT.md", "w", encoding="utf-8") as f:
        f.write("\n".join(lines))
    print(f"Generated CHAMPIONS_AUDIT.md ({len(lines)} lines)")


if __name__ == "__main__":
    main()
