"""Pack Gnar's 2D Chibi modular parts cleanly into SmoothMoves TextureAtlas UVs with zero flat cuts or misaligned limbs."""

import argparse
from collections import deque
import os
import struct
from PIL import Image, ImageDraw, ImageFilter
import UnityPy

PARTS_IMG = r"C:\Users\PC\.gemini\antigravity\brain\50df0d60-1411-4bdf-9b10-88f7535ecda1\.user_uploaded\media_1796657931284_b4456a98.jpg"
FULL_IMG = r"C:\Users\PC\.gemini\antigravity\brain\50df0d60-1411-4bdf-9b10-88f7535ecda1\.user_uploaded\media_1796658699009_c167b640.jpg"
SRC_ANI = "apk_extracted/assets/res/android/animation/timoAnimation.bundle"
DST_ANI = "apk_extracted/assets/res/android/animation/gnar01Animation.bundle"
EXPORT_PNG = "bundle_exports/gnar01Animation/gnar01Atlas.png"
TEX_DIR = "apk_extracted/assets/res/android/texture"


class _Reader:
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

    def s(self) -> str:
        n = self.i32()
        if n <= 0:
            return ""
        raw = self.data[self.pos : self.pos + n]
        self.pos += n
        self.align()
        return raw.decode("utf-8", errors="replace")

    def s_arr(self):
        return [self.s() for _ in range(self.i32())]


def read_atlas_uv_boxes(env, atlas_w: int, atlas_h: int) -> dict:
    for obj in env.objects:
        if obj.type.name == "MonoBehaviour":
            raw = obj.get_raw_data()
            if b"timoAtlas" in raw:
                r = _Reader(raw, 20)
                _ = r.s()
                _ = (r.i32(), r.i32())
                uvs = [(r.f32(), r.f32(), r.f32(), r.f32()) for _ in range(r.i32())]
                _ = r.s_arr()
                _ = [(r.f32(), r.f32()) for _ in range(r.i32())]
                _ = [(r.f32(), r.f32()) for _ in range(r.i32())]
                names = r.s_arr()
                boxes = {}
                for name, uv in zip(names, uvs):
                    boxes[name] = (
                        round(uv[0] * atlas_w),
                        round((1.0 - uv[1] - uv[3]) * atlas_h),
                        round(uv[2] * atlas_w),
                        round(uv[3] * atlas_h),
                    )
                return boxes
    raise RuntimeError("TextureAtlas MonoBehaviour not found")


def flood_remove_outer_white(img: Image.Image, thresh: int = 232) -> Image.Image:
    rgba = img.convert("RGBA")
    w, h = rgba.size
    px = rgba.load()
    vis = [[False] * w for _ in range(h)]
    q = deque()
    for x in range(w):
        q.append((x, 0))
        q.append((x, h - 1))
    for y in range(h):
        q.append((0, y))
        q.append((w - 1, y))
    while q:
        cx, cy = q.popleft()
        if cx < 0 or cx >= w or cy < 0 or cy >= h or vis[cy][cx]:
            continue
        vis[cy][cx] = True
        r, g, b, a = px[cx, cy]
        if r >= thresh and g >= thresh and b >= thresh:
            px[cx, cy] = (r, g, b, 0)
            q.append((cx + 1, cy))
            q.append((cx - 1, cy))
            q.append((cx, cy + 1))
            q.append((cx, cy - 1))
    return rgba


def fit_paste(canvas: Image.Image, part: Image.Image, box: tuple, rotate_deg: float = 0.0) -> None:
    if rotate_deg != 0.0:
        part = part.rotate(rotate_deg, expand=True, resample=Image.BICUBIC)
    bbox = part.getbbox()
    if bbox:
        part = part.crop(bbox)
    bx, by, bw, bh = box
    scale = min(float(bw) / part.width, float(bh) / part.height)
    nw, nh = max(1, int(part.width * scale)), max(1, int(part.height * scale))
    resized = part.resize((nw, nh), Image.LANCZOS)
    canvas.paste(resized, (bx + (bw - nw) // 2, by + (bh - nh) // 2), resized)


PREVIEW_PNG = "bundle_exports/gnar01Animation/gnar01_preview.png"


def keep_largest_component(im: Image.Image) -> Image.Image:
    """Drop stray disconnected pixels/triangles from neighboring parts in the sheet."""
    rgba = im.convert("RGBA")
    w, h = rgba.size
    px = rgba.load()
    vis = [[False] * w for _ in range(h)]
    best = []
    for y in range(h):
        for x in range(w):
            if not vis[y][x] and px[x, y][3] > 20:
                q = deque([(x, y)])
                vis[y][x] = True
                comp = []
                while q:
                    cx, cy = q.popleft()
                    comp.append((cx, cy))
                    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                        nx, ny = cx + dx, cy + dy
                        if 0 <= nx < w and 0 <= ny < h and not vis[ny][nx] and px[nx, ny][3] > 20:
                            vis[ny][nx] = True
                            q.append((nx, ny))
                if len(comp) > len(best):
                    best = comp
    out = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    opx = out.load()
    for x, y in best:
        opx[x, y] = px[x, y]
    bbox = out.getbbox()
    return out.crop(bbox) if bbox else out


def make_shaded_arm(w: int, h: int) -> Image.Image:
    """Shaded orange cartoon forearm capsule matching the Chibi Gnar ink style."""
    im = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle([1, 1, w - 2, h - 2], radius=min(w, h) // 2, fill=(238, 122, 22, 255), outline=(22, 12, 6, 255), width=2)
    d.rounded_rectangle([4, 3, w - 5, max(5, h // 2)], radius=3, fill=(255, 152, 46, 255))
    return im


def build_gnar_atlas(timo_img: Image.Image, sheet: Image.Image, boxes: dict) -> tuple:
    orig = timo_img.convert("RGBA")
    img = Image.new("RGBA", orig.size, (0, 0, 0, 0))
    if "shadow" in boxes:
        sx, sy, sw, sh = boxes["shadow"]
        shadow = orig.crop((sx, sy, sx + sw, sy + sh))
        img.paste(shadow, (sx, sy), shadow)

    head = keep_largest_component(flood_remove_outer_white(sheet.crop((14, 22, 522, 342))))
    tail = keep_largest_component(flood_remove_outer_white(sheet.crop((560, 74, 880, 372))))
    torso = keep_largest_component(flood_remove_outer_white(sheet.crop((196, 350, 402, 596))))
    loincloth = keep_largest_component(flood_remove_outer_white(sheet.crop((200, 496, 396, 594))))
    boom = keep_largest_component(flood_remove_outer_white(sheet.crop((800, 394, 986, 580))))

    # Real shaded limbs from the user's Chibi Gnar sheet
    paw_left = keep_largest_component(flood_remove_outer_white(sheet.crop((58, 456, 148, 534))))
    fist_right = keep_largest_component(flood_remove_outer_white(sheet.crop((494, 424, 586, 506))))
    foot_right = keep_largest_component(flood_remove_outer_white(sheet.crop((408, 646, 500, 714))))

    # 1. Head
    fit_paste(img, head, boxes["head"])

    # 2. Full uncut torso in 'neck' + real ragged loincloth in 'boby'
    fit_paste(img, torso, boxes["neck"])
    fit_paste(img, loincloth, boxes["boby"])

    # 3. Tail positioned lower inside 'bag' so it sticks out behind hips, NOT above head
    tx, ty, tw, th = boxes["bag"]
    fit_paste(img, tail, (tx + 4, ty + 14, tw - 8, th - 14), rotate_deg=-30)

    # 4. Boomerang (preserve aspect ratio)
    fit_paste(img, boom, boxes["weapon"], rotate_deg=-42)

    # 5. Real shaded paws, forearm capsule, and foot
    fit_paste(img, fist_right, boxes["hand_right1"])
    fit_paste(img, fist_right, boxes["hand_right2"])
    fit_paste(img, paw_left, boxes["hand_left"], rotate_deg=25)
    ax, ay, aw, ah = boxes["arm"]
    arm_cap = make_shaded_arm(aw, ah)
    img.paste(arm_cap, (ax, ay), arm_cap)
    fit_paste(img, foot_right, boxes["boot"])

    return img, head


def save_preview(atlas: Image.Image, boxes: dict) -> None:
    """Render an assembled Gnar mockup next to the 256x256 atlas for visual inspection before APK packing."""
    pw, ph = 560, 290
    canvas = Image.new("RGBA", (pw, ph), (16, 36, 58, 255))
    draw = ImageDraw.Draw(canvas)

    def crop_part(name: str, scale: float = 1.0, rot: float = 0.0, flip_x: bool = False) -> Image.Image:
        x, y, w, h = boxes[name]
        p = atlas.crop((x, y, x + w, y + h))
        bbox = p.getbbox()
        if bbox:
            p = p.crop(bbox)
        if flip_x:
            p = p.transpose(Image.FLIP_LEFT_RIGHT)
        if rot != 0.0:
            p = p.rotate(rot, expand=True, resample=Image.BICUBIC)
        if scale != 1.0:
            p = p.resize((max(1, int(p.width * scale)), max(1, int(p.height * scale))), Image.LANCZOS)
        return p

    def paste_center(im: Image.Image, cx: int, cy: int) -> None:
        canvas.paste(im, (cx - im.width // 2, cy - im.height // 2), im)

    # Left half: Assembled Gnar on game-like dark background
    cx, cy = 145, 165
    paste_center(crop_part("shadow", scale=0.85), cx, cy + 62)
    paste_center(crop_part("bag", scale=1.15, rot=18), cx - 44, cy + 8)
    paste_center(crop_part("boot", scale=0.95, flip_x=True), cx - 20, cy + 52)
    paste_center(crop_part("boot", scale=0.95), cx + 22, cy + 52)
    paste_center(crop_part("arm", scale=1.0, rot=-55), cx - 34, cy + 16)
    paste_center(crop_part("hand_left", scale=0.95, rot=-20), cx - 42, cy + 32)
    paste_center(crop_part("neck", scale=1.25), cx, cy + 16)
    paste_center(crop_part("boby", scale=1.05), cx, cy + 32)
    paste_center(crop_part("arm", scale=1.0, rot=40, flip_x=True), cx + 34, cy + 16)
    paste_center(crop_part("weapon", scale=0.95, rot=50), cx + 54, cy + 18)
    paste_center(crop_part("hand_right1", scale=0.95), cx + 42, cy + 28)
    paste_center(crop_part("head", scale=1.35), cx, cy - 36)

    # Divider & right half: 256x256 Atlas
    draw.line([(290, 12), (290, ph - 12)], fill=(60, 95, 130, 255), width=2)
    canvas.paste(atlas, (296, 17), atlas)
    canvas.save(PREVIEW_PNG)


def update_icon_and_card(head_rgba: Image.Image) -> None:
    icon_src = os.path.join(TEX_DIR, "icon_annie01.bundle")
    icon_dst = os.path.join(TEX_DIR, "icon_gnar01.bundle")
    env = UnityPy.load(icon_src)
    for obj in env.objects:
        if obj.type.name == "Texture2D":
            d = obj.read()
            w, h = d.m_Width, d.m_Height
            bg = Image.new("RGBA", (w, h), (30, 50, 82, 255))
            draw = ImageDraw.Draw(bg)
            for y in range(h):
                t = y / max(1, h - 1)
                draw.line([(0, y), (w, y)], fill=(int(46 * (1 - t) + 20 * t), int(88 * (1 - t) + 38 * t), int(128 * (1 - t) + 66 * t), 255))
            fit_paste(bg, head_rgba, (4, 8, w - 8, h - 12))
            d.m_Name = "icon_gnar01"
            d.image = bg
            d.save()
        elif obj.type.name == "AssetBundle":
            ab = obj.read()
            ab.m_Container = [("icon_gnar01" if k.lower() == "icon_annie01" else k, v) for k, v in ab.m_Container]
            ab.save()
    with open(icon_dst, "wb") as f:
        f.write(env.file.save())

    card_src = os.path.join(TEX_DIR, "card_darius01.bundle")
    card_dst = os.path.join(TEX_DIR, "card_gnar01.bundle")
    full_gnar = flood_remove_outer_white(Image.open(FULL_IMG))
    env2 = UnityPy.load(card_src)
    for obj in env2.objects:
        if obj.type.name == "Texture2D":
            d = obj.read()
            w, h = d.m_Width, d.m_Height
            bg = Image.new("RGBA", (w, h), (22, 42, 68, 255))
            draw = ImageDraw.Draw(bg)
            for y in range(h):
                t = y / max(1, h - 1)
                draw.line([(0, y), (w, y)], fill=(int(36 * (1 - t) + 28 * t), int(112 * (1 - t) + 64 * t), int(142 * (1 - t) + 38 * t), 255))
            draw.ellipse([int(w * 0.10), int(h * 0.14), int(w * 0.90), int(h * 0.84)], fill=(255, 198, 92, 85))
            fit_paste(bg, full_gnar, (int(w * 0.05), int(h * 0.10), int(w * 0.90), int(h * 0.78)))
            d.m_Name = "card_gnar01"
            d.image = bg
            d.save()
        elif obj.type.name == "AssetBundle":
            ab = obj.read()
            ab.m_Container = [("card_gnar01" if k.lower() == "card_darius01" else k, v) for k, v in ab.m_Container]
            ab.save()
    with open(card_dst, "wb") as f:
        f.write(env2.file.save())


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--preview-only", action="store_true", help="Generate atlas + preview PNG without packing bundles")
    args = parser.parse_args()

    os.makedirs(os.path.dirname(EXPORT_PNG), exist_ok=True)
    sheet = Image.open(PARTS_IMG)
    env = UnityPy.load(SRC_ANI)

    boxes = None
    for obj in env.objects:
        if obj.type.name == "Texture2D":
            d = obj.read()
            boxes = read_atlas_uv_boxes(env, d.m_Width, d.m_Height)
            break

    head_rgba = None
    for obj in env.objects:
        if obj.type.name == "Texture2D":
            d = obj.read()
            gnar_atlas, head_rgba = build_gnar_atlas(d.image, sheet, boxes)
            gnar_atlas.save(EXPORT_PNG)
            save_preview(gnar_atlas, boxes)
            if args.preview_only:
                print(f"Preview generated: {PREVIEW_PNG}")
                return
            d.m_Name = "gnar01Atlas"
            d.image = gnar_atlas
            d.save()
        elif obj.type.name == "GameObject":
            d = obj.read()
            if d.m_Name == "timoAnimation":
                d.m_Name = "gnar01Animation"
                d.save()
        elif obj.type.name == "AssetBundle":
            ab = obj.read()
            new_container = []
            for k, v in ab.m_Container:
                if k.lower() == "timoanimation":
                    new_container.append(("gnar01animation", v))
                elif k.lower() == "timoatlas":
                    new_container.append(("gnar01atlas", v))
                else:
                    new_container.append((k, v))
            ab.m_Container = new_container
            ab.save()

    with open(DST_ANI, "wb") as f:
        f.write(env.file.save())
    print(f"Updated clean Gnar animation: {DST_ANI}")
    if head_rgba is not None:
        update_icon_and_card(head_rgba)


if __name__ == "__main__":
    main()
