"""Parse HeroConfig.bundle and SkillConfig.bundle and translate using confTranslate.txt."""

import json
import struct
import UnityPy


class Reader:
    def __init__(self, data: bytes, pos: int = 0):
        self.data = data
        self.pos = pos

    def align(self):
        rem = self.pos % 4
        if rem:
            self.pos += 4 - rem

    def i32(self) -> int:
        v = struct.unpack_from("<i", self.data, self.pos)[0]
        self.pos += 4
        return v

    def f32(self) -> float:
        v = struct.unpack_from("<f", self.data, self.pos)[0]
        self.pos += 4
        return v

    def f64(self) -> float:
        v = struct.unpack_from("<d", self.data, self.pos)[0]
        self.pos += 8
        return v

    def b8(self) -> bool:
        v = self.data[self.pos] != 0
        self.pos += 1
        self.align()
        return v

    def s(self) -> str:
        n = self.i32()
        if n <= 0:
            return ""
        raw = self.data[self.pos : self.pos + n]
        self.pos += n
        self.align()
        return raw.decode("utf-8", errors="replace")

    def i32_arr(self):
        n = self.i32()
        return [self.i32() for _ in range(n)]

    def f32_arr(self):
        n = self.i32()
        return [self.f32() for _ in range(n)]

    def s_arr(self):
        n = self.i32()
        return [self.s() for _ in range(n)]


def load_translations(path: str) -> dict:
    tr = {}
    with open(path, "r", encoding="utf-8", errors="replace") as f:
        for line in f:
            line = line.rstrip("\r\n")
            if "<=====>" in line:
                zh, vi = line.split("<=====>", 1)
                tr[zh] = vi
    return tr


def get_mb_raw(bundle_path: str) -> bytes:
    env = UnityPy.load(bundle_path)
    for obj in env.objects:
        if obj.type.name == "MonoBehaviour":
            return obj.get_raw_data()
    raise RuntimeError(f"No MonoBehaviour in {bundle_path}")


def parse_heroes(tr: dict):
    raw = get_mb_raw("apk_extracted/assets/res/android/conf/HeroConfig.bundle")
    r = Reader(raw, 20)  # skip PPtr(8)+enabled(4)+PPtr(8)
    _mname = r.s()
    count = r.i32()
    heroes = []
    for _ in range(count):
        hid = r.i32()
        name = r.s()
        desc = r.s()
        skin_name = r.s()
        text = r.s()
        card = r.s_arr()
        card_name = r.s()
        gender = r.b8()
        figure_id = r.i32()
        prop_type = r.i32()
        row_type = r.i32()
        main_skill = r.i32()
        other_skills = r.i32_arr()
        init_star = r.i32()
        unlock_item = r.i32()
        unlock_cnt = r.i32()
        hero_skin_ids = r.i32_arr()
        return_cnt = r.i32()
        grade_ids = r.i32_arr()
        star_ids = r.i32_arr()
        rune_type = r.i32_arr()
        rune_lv = r.i32_arr()
        is_hide = r.b8()
        heroes.append({
            "id": hid,
            "name": tr.get(name, name),
            "name_raw": name,
            "desc": tr.get(desc, desc),
            "skin_name": tr.get(skin_name, skin_name),
            "text": tr.get(text, text),
            "card": card,
            "card_name": card_name,
            "prop_type": prop_type,
            "row_type": row_type,
            "main_skill": main_skill,
            "other_skills": other_skills,
            "init_star": init_star,
            "is_hide": is_hide,
        })
    return heroes


def parse_skills(tr: dict):
    raw = get_mb_raw("apk_extracted/assets/res/android/conf/SkillConfig.bundle")
    r = Reader(raw, 20)
    _mname = r.s()
    count = r.i32()
    skills = {}
    for _ in range(count):
        sid = r.i32()
        name = r.s()
        desc = r.s()
        desc_impls = r.i32_arr()
        icon = r.s()
        no_upgrade = r.b8()
        lv_hero_limit = r.i32()
        skill_ani = r.s()
        skill_trig_cnt = r.i32()
        skill_loop_ani = r.s()
        from_frame = r.i32()
        imp_skill_ids = r.i32_arr()
        skill_prop_type = r.i32()
        skill_type = r.i32()
        target_sel = r.i32()
        init_cd = r.f64()
        cd_len = r.f64()
        priority = r.i32()
        pre_att = r.f64()
        after_att = r.f64()
        trig_cond = r.i32()
        trig_limit = r.i32_arr()
        skill_se = r.s()
        skill_trig_se = r.s()
        eff_res = r.i32_arr()
        eff_pos = r.f32_arr()
        eff_delay = r.f32_arr()
        eff_destroy = r.f32_arr()
        skills[sid] = {
            "id": sid,
            "name": tr.get(name, name),
            "desc": tr.get(desc, desc),
            "icon": icon,
            "skill_type": skill_type,
            "init_cd": init_cd,
            "cd": cd_len,
            "no_upgrade": no_upgrade,
        }
    return skills


def main():
    tr = load_translations("apk_extracted/assets/res/android/text/confTranslate.txt")
    heroes = parse_heroes(tr)
    skills = parse_skills(tr)
    with open("tools/heroes_audit.json", "w", encoding="utf-8") as f:
        json.dump({"heroes": heroes, "skills": skills}, f, ensure_ascii=False, indent=2)
    print(f"Parsed {len(heroes)} heroes and {len(skills)} skills!")
    for h in heroes[:10]:
        s_ids = [h["main_skill"]] + h["other_skills"]
        s_names = [skills.get(x, {}).get("name", str(x)) for x in s_ids if x]
        print(f"  {h['id']}: {h['name']} (hide={h['is_hide']}) | skills={s_names}")


if __name__ == "__main__":
    main()
