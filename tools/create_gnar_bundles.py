"""Generate all missing AssetBundles for Gnar (1049) from the user's image."""

import os
from PIL import Image, ImageDraw, ImageFont, ImageEnhance
import UnityPy

GNAR_IMG = r"C:\Users\PC\.gemini\antigravity\brain\50df0d60-1411-4bdf-9b10-88f7535ecda1\.user_uploaded\media_1796655632148_31388cc8.jpg"
TEX_DIR = "apk_extracted/assets/res/android/texture"
ANI_DIR = "apk_extracted/assets/res/android/animation"


def remove_white_bg(img: Image.Image, threshold: int = 232) -> Image.Image:
    rgba = img.convert("RGBA")
    px = rgba.load()
    w, h = rgba.size
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[x, y]
            if r >= threshold and g >= threshold and b >= threshold:
                px[x, y] = (r, g, b, 0)
    return rgba


def clone_texture_bundle(src_bundle: str, dst_bundle: str, old_name: str, new_name: str, new_img: Image.Image) -> None:
    env = UnityPy.load(src_bundle)
    for obj in env.objects:
        if obj.type.name == "Texture2D":
            d = obj.read()
            d.m_Name = new_name
            d.image = new_img.convert("RGBA")
            d.save()
        elif obj.type.name == "AssetBundle":
            ab = obj.read()
            new_container = []
            for k, v in ab.m_Container:
                nk = new_name.lower() if k.lower() == old_name.lower() else k
                new_container.append((nk, v))
            ab.m_Container = new_container
            ab.save()
    with open(dst_bundle, "wb") as f:
        f.write(env.file.save())
    print(f"Created {dst_bundle} ({new_img.width}x{new_img.height})")


def make_icon_img(gnar_rgba: Image.Image, size: tuple) -> Image.Image:
    w, h = size
    # Crop upper 65% centered on Gnar's head
    gw, gh = gnar_rgba.size
    head = gnar_rgba.crop((int(gw * 0.06), int(gh * 0.05), int(gw * 0.94), int(gh * 0.72)))
    bg = Image.new("RGBA", (w, h), (34, 46, 78, 255))
    draw = ImageDraw.Draw(bg)
    for y in range(h):
        t = y / max(1, h - 1)
        c = (int(48 * (1 - t) + 22 * t), int(84 * (1 - t) + 36 * t), int(120 * (1 - t) + 64 * t), 255)
        draw.line([(0, y), (w, y)], fill=c)
    head_resized = head.resize((int(w * 0.96), int(h * 0.96)), Image.LANCZOS)
    bg.paste(head_resized, ((w - head_resized.width) // 2, (h - head_resized.height) // 2), head_resized)
    return bg


def make_card_img(gnar_rgba: Image.Image, size: tuple) -> Image.Image:
    w, h = size
    bg = Image.new("RGBA", (w, h), (20, 35, 55, 255))
    draw = ImageDraw.Draw(bg)
    # Warm jungle-sky gradient
    for y in range(h):
        t = y / max(1, h - 1)
        r = int(42 * (1 - t) + 28 * t)
        g = int(115 * (1 - t) + 54 * t)
        b = int(145 * (1 - t) + 32 * t)
        draw.line([(0, y), (w, y)], fill=(r, g, b, 255))
    # Subtle golden aura behind Gnar
    draw.ellipse([int(w * 0.12), int(h * 0.14), int(w * 0.88), int(h * 0.82)], fill=(255, 190, 80, 75))
    scale = min((w * 0.85) / gnar_rgba.width, (h * 0.78) / gnar_rgba.height)
    nw, nh = int(gnar_rgba.width * scale), int(gnar_rgba.height * scale)
    fg = gnar_rgba.resize((nw, nh), Image.LANCZOS)
    bg.paste(fg, ((w - nw) // 2, int(h * 0.12)), fg)
    return bg


def make_name_img(size: tuple, text: str = "GNAR") -> Image.Image:
    w, h = size
    img = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    draw = ImageDraw.Draw(img)
    try:
        font = ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", int(h * 0.58))
    except Exception:
        font = ImageFont.load_default()
    bbox = draw.textbbox((0, 0), text, font=font)
    tw, th = bbox[2] - bbox[0], bbox[3] - bbox[1]
    tx, ty = (w - tw) // 2, (h - th) // 2 - 4
    for dx, dy in [(-2, 0), (2, 0), (0, -2), (0, 2), (-2, -2), (2, 2), (-2, 2), (2, -2)]:
        draw.text((tx + dx, ty + dy), text, font=font, fill=(20, 12, 4, 255))
    draw.text((tx, ty), text, font=font, fill=(255, 222, 105, 255))
    return img


def get_bundle_tex_size(bundle_path: str) -> tuple:
    env = UnityPy.load(bundle_path)
    for obj in env.objects:
        if obj.type.name == "Texture2D":
            d = obj.read()
            return (d.m_Width, d.m_Height)
    return (128, 128)


def create_gnar_animation() -> None:
    src = os.path.join(ANI_DIR, "sivir01Animation.bundle")
    dst = os.path.join(ANI_DIR, "gnar01Animation.bundle")
    env = UnityPy.load(src)
    for obj in env.objects:
        if obj.type.name == "GameObject":
            d = obj.read()
            if d.m_Name == "sivir01Animation":
                d.m_Name = "gnar01Animation"
                d.save()
        elif obj.type.name == "Texture2D":
            d = obj.read()
            d.m_Name = "gnar01Atlas"
            # Tint atlas warm orange-amber so Gnar looks distinct while keeping SmoothMoves UVs intact
            im = d.image.convert("RGBA")
            r, g, b, a = im.split()
            r = ImageEnhance.Brightness(r).enhance(1.35)
            g = ImageEnhance.Brightness(g).enhance(0.95)
            b = ImageEnhance.Brightness(b).enhance(0.65)
            d.image = Image.merge("RGBA", (r, g, b, a))
            d.save()
        elif obj.type.name == "AssetBundle":
            ab = obj.read()
            new_container = []
            for k, v in ab.m_Container:
                if k.lower() == "sivir01animation":
                    new_container.append(("gnar01animation", v))
                elif k.lower() == "sivir01atlas":
                    new_container.append(("gnar01atlas", v))
                else:
                    new_container.append((k, v))
            ab.m_Container = new_container
            ab.save()
    with open(dst, "wb") as f:
        f.write(env.file.save())
    print(f"Created {dst}")


def main() -> None:
    raw = Image.open(GNAR_IMG)
    gnar_rgba = remove_white_bg(raw)

    # 1. icon_gnar01.bundle
    icon_src = os.path.join(TEX_DIR, "icon_annie01.bundle")
    icon_sz = get_bundle_tex_size(icon_src)
    clone_texture_bundle(icon_src, os.path.join(TEX_DIR, "icon_gnar01.bundle"), "icon_annie01", "icon_gnar01", make_icon_img(gnar_rgba, icon_sz))

    # 2. card_gnar01.bundle
    card_src = os.path.join(TEX_DIR, "card_darius01.bundle")
    card_sz = get_bundle_tex_size(card_src)
    clone_texture_bundle(card_src, os.path.join(TEX_DIR, "card_gnar01.bundle"), "card_darius01", "card_gnar01", make_card_img(gnar_rgba, card_sz))

    # 3. heroname49.bundle
    name_src = os.path.join(TEX_DIR, "heroname48.bundle")
    name_sz = get_bundle_tex_size(name_src)
    clone_texture_bundle(name_src, os.path.join(TEX_DIR, "heroname49.bundle"), "heroname48", "heroname49", make_name_img(name_sz, "GNAR"))

    # 4. jineng_10492..10496.bundle
    for i in range(2, 7):
        src_n = f"jineng_1048{i}"
        dst_n = f"jineng_1049{i}"
        src_p = os.path.join(TEX_DIR, src_n + ".bundle")
        if os.path.isfile(src_p):
            env = UnityPy.load(src_p)
            orig_img = None
            for obj in env.objects:
                if obj.type.name == "Texture2D":
                    orig_img = obj.read().image.convert("RGBA")
                    break
            if orig_img is not None:
                # Warm orange tint for Gnar's skill icons
                r, g, b, a = orig_img.split()
                r = ImageEnhance.Brightness(r).enhance(1.25)
                b = ImageEnhance.Brightness(b).enhance(0.75)
                tinted = Image.merge("RGBA", (r, g, b, a))
                clone_texture_bundle(src_p, os.path.join(TEX_DIR, dst_n + ".bundle"), src_n, dst_n, tinted)

    # 5. gnar01Animation.bundle
    create_gnar_animation()
    print("All Gnar bundles generated successfully!")


if __name__ == "__main__":
    main()
