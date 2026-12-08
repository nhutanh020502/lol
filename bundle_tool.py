"""Export and import Texture2D images from Unity .bundle files using UnityPy."""

import argparse
import os
import shutil
import sys
from PIL import Image
import UnityPy


def export_bundle(bundle_path: str, out_dir: str) -> int:
    env = UnityPy.load(bundle_path)
    stem = os.path.splitext(os.path.basename(bundle_path))[0]
    target_dir = os.path.join(out_dir, stem)
    count = 0

    for obj in env.objects:
        if obj.type.name == "Texture2D":
            data = obj.read()
            os.makedirs(target_dir, exist_ok=True)
            name = data.m_Name or f"texture_{obj.path_id}"
            out_path = os.path.join(target_dir, f"{name}.png")
            data.image.save(out_path)
            print(f"Exported: {out_path} ({data.m_Width}x{data.m_Height})")
            count += 1
    return count


def cmd_export(target: str, out_dir: str) -> None:
    total = 0
    if os.path.isfile(target):
        total += export_bundle(target, out_dir)
    elif os.path.isdir(target):
        for root, _, files in os.walk(target):
            for fname in sorted(files):
                if fname.endswith(".bundle"):
                    total += export_bundle(os.path.join(root, fname), out_dir)
    else:
        print(f"Error: '{target}' not found.", file=sys.stderr)
        sys.exit(1)
    print(f"Done! Exported {total} texture(s) into '{out_dir}'.")


def cmd_import(bundle_path: str, png_path: str, tex_name: str = None) -> None:
    if not os.path.isfile(bundle_path):
        print(f"Error: bundle '{bundle_path}' not found.", file=sys.stderr)
        sys.exit(1)
    if not os.path.isfile(png_path):
        print(f"Error: png '{png_path}' not found.", file=sys.stderr)
        sys.exit(1)

    backup_dir = os.path.join("tools", "bundle_backups")
    os.makedirs(backup_dir, exist_ok=True)
    backup_path = os.path.join(backup_dir, os.path.basename(bundle_path) + ".bak")
    if not os.path.isfile(backup_path):
        shutil.copy2(bundle_path, backup_path)

    env = UnityPy.load(bundle_path)
    tex_objs = [obj for obj in env.objects if obj.type.name == "Texture2D"]
    if not tex_objs:
        print("Error: no Texture2D found in bundle.", file=sys.stderr)
        sys.exit(1)

    target_name = tex_name or os.path.splitext(os.path.basename(png_path))[0]
    chosen = None
    for obj in tex_objs:
        d = obj.read()
        if d.m_Name == target_name:
            chosen = (obj, d)
            break
    if chosen is None and len(tex_objs) == 1:
        chosen = (tex_objs[0], tex_objs[0].read())

    if chosen is None:
        names = [o.read().m_Name for o in tex_objs]
        print(f"Error: texture '{target_name}' not found. Available: {names}", file=sys.stderr)
        sys.exit(1)

    _, data = chosen
    img = Image.open(png_path).convert("RGBA")
    data.image = img
    data.save()

    with open(bundle_path, "wb") as f:
        f.write(env.file.save())
    print(f"Imported '{png_path}' -> '{bundle_path}' (Texture: {data.m_Name}, {img.width}x{img.height})")


def main() -> None:
    parser = argparse.ArgumentParser(description="Export/Import PNG textures in Unity .bundle files.")
    sub = parser.add_subparsers(dest="cmd", required=True)

    p_exp = sub.add_parser("export", help="Export Texture2D from a .bundle file or directory.")
    p_exp.add_argument("target", help="Path to .bundle file or folder")
    p_exp.add_argument("--out", default="bundle_exports", help="Output folder (default: bundle_exports)")

    p_imp = sub.add_parser("import", help="Import a PNG back into a .bundle file.")
    p_imp.add_argument("bundle", help="Path to .bundle file")
    p_imp.add_argument("png", help="Path to modified .png file")
    p_imp.add_argument("--name", default=None, help="Texture2D name inside bundle (optional if only 1)")

    args = parser.parse_args()
    if args.cmd == "export":
        cmd_export(args.target, args.out)
    elif args.cmd == "import":
        cmd_import(args.bundle, args.png, args.name)


if __name__ == "__main__":
    main()
