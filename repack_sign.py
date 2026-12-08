"""Repackage `apk_extracted/` into a signed Android APK (`mobi_lol_offline_custom.apk`),
and optionally launch LDPlayer to install and run it (`--run`).
"""

import argparse
import os
import subprocess
import sys
import time
import zipfile

ORIG_APK = "mobi_lol_offline_android_cao.apk"
EXTRACTED_DIR = "apk_extracted"
UNALIGNED_APK = "mobi_lol_offline_unaligned.apk"
OUTPUT_APK = "mobi_lol_offline_custom.apk"
KEYSTORE = "debug.keystore"
KEY_ALIAS = "androiddebugkey"
KEY_PASS = "android"
PACKAGE_NAME = "com.ingamevn.lmhtmobile"
LDCONSOLE = r"D:\LDPlayer\LDPlayer14\ldconsole.exe"
LD_INDEX = "0"

BUILD_TOOLS = os.path.join(
    os.environ.get("LOCALAPPDATA", ""),
    "Android",
    "Sdk",
    "build-tools",
    "36.0.0",
)
ZIPALIGN = os.path.join(BUILD_TOOLS, "zipalign.exe")
APKSIGNER = os.path.join(BUILD_TOOLS, "apksigner.bat")

SIGNATURE_EXTS = (".SF", ".RSA", ".DSA", ".EC")


def is_old_signature(rel_path: str) -> bool:
    norm = rel_path.replace("\\", "/")
    if not norm.startswith("META-INF/"):
        return False
    upper = norm.upper()
    return upper == "META-INF/MANIFEST.MF" or upper.endswith(SIGNATURE_EXTS)


def build_and_sign() -> None:
    if not os.path.isdir(EXTRACTED_DIR):
        print(f"Error: '{EXTRACTED_DIR}' directory not found.", file=sys.stderr)
        sys.exit(1)

    orig_compress = {}
    if os.path.isfile(ORIG_APK):
        with zipfile.ZipFile(ORIG_APK, "r") as orig_zip:
            for info in orig_zip.infolist():
                orig_compress[info.filename] = info.compress_type

    print(f"Packing '{EXTRACTED_DIR}' -> '{UNALIGNED_APK}'...")
    with zipfile.ZipFile(UNALIGNED_APK, "w") as out_zip:
        for root, _, files in os.walk(EXTRACTED_DIR):
            for fname in sorted(files):
                full_path = os.path.join(root, fname)
                rel_path = os.path.relpath(full_path, EXTRACTED_DIR).replace("\\", "/")
                if is_old_signature(rel_path):
                    continue
                ctype = orig_compress.get(
                    rel_path,
                    zipfile.ZIP_STORED
                    if rel_path == "resources.arsc" or rel_path.endswith(".so")
                    else zipfile.ZIP_DEFLATED,
                )
                out_zip.write(full_path, arcname=rel_path, compress_type=ctype)

    print("Running zipalign...")
    subprocess.run([ZIPALIGN, "-p", "-f", "4", UNALIGNED_APK, OUTPUT_APK], check=True)
    if os.path.isfile(UNALIGNED_APK):
        os.remove(UNALIGNED_APK)

    if not os.path.isfile(KEYSTORE):
        print("Generating debug keystore...")
        subprocess.run(
            [
                "keytool",
                "-genkey",
                "-v",
                "-keystore",
                KEYSTORE,
                "-storepass",
                KEY_PASS,
                "-alias",
                KEY_ALIAS,
                "-keypass",
                KEY_PASS,
                "-keyalg",
                "RSA",
                "-keysize",
                "2048",
                "-validity",
                "10000",
                "-dname",
                "CN=Android Debug,O=Android,C=US",
            ],
            check=True,
        )

    print("Signing APK with apksigner...")
    subprocess.run(
        [
            APKSIGNER,
            "sign",
            "--ks",
            KEYSTORE,
            "--ks-pass",
            f"pass:{KEY_PASS}",
            "--ks-key-alias",
            KEY_ALIAS,
            "--key-pass",
            f"pass:{KEY_PASS}",
            OUTPUT_APK,
        ],
        check=True,
    )

    print("Verifying APK signature...")
    subprocess.run([APKSIGNER, "verify", OUTPUT_APK], check=True)
    print(f"Done! Signed APK created: {OUTPUT_APK}")


def run_on_ldplayer() -> None:
    apk_abs = os.path.abspath(OUTPUT_APK)
    if not os.path.isfile(apk_abs):
        print(f"Error: '{apk_abs}' not found.", file=sys.stderr)
        sys.exit(1)

    # First try ADB directly (works even when LDPlayer was started as Admin)
    subprocess.run(["adb", "connect", "127.0.0.1:5555"], capture_output=True)
    devs = subprocess.run(["adb", "devices"], capture_output=True, text=True).stdout
    if "127.0.0.1:5555\tdevice" in devs or "emulator-5554\tdevice" in devs:
        target = "127.0.0.1:5555" if "127.0.0.1:5555\tdevice" in devs else "emulator-5554"
        print(f"Installing {OUTPUT_APK} via ADB ({target})...")
        subprocess.run(["adb", "-s", target, "install", "-r", "--streaming", apk_abs], check=True)
        print(f"Launching {PACKAGE_NAME}...")
        subprocess.run(
            ["adb", "-s", target, "shell", "am", "start", "-n", f"{PACKAGE_NAME}/com.unity3d.player.UnityPlayerNativeActivity"],
            check=True,
        )
        return

    if not os.path.isfile(LDCONSOLE):
        print(f"Error: LDPlayer CLI not found at '{LDCONSOLE}'.", file=sys.stderr)
        sys.exit(1)

    status = subprocess.run(
        [LDCONSOLE, "isrunning", "--index", LD_INDEX],
        capture_output=True,
        text=True,
    ).stdout.strip()

    if status != "running":
        print("Launching LDPlayer...")
        subprocess.run([LDCONSOLE, "launch", "--index", LD_INDEX], check=True)
        for _ in range(60):
            time.sleep(2)
            boot = subprocess.run(
                [LDCONSOLE, "adb", "--index", LD_INDEX, "--command", "shell getprop sys.boot_completed"],
                capture_output=True,
                text=True,
            ).stdout.strip()
            if boot == "1":
                break
        else:
            print("Timed out waiting for LDPlayer to boot.", file=sys.stderr)
            sys.exit(1)

    print(f"Installing {OUTPUT_APK} on LDPlayer...")
    subprocess.run(
        [LDCONSOLE, "installapp", "--index", LD_INDEX, "--filename", apk_abs],
        check=True,
    )
    print(f"Launching {PACKAGE_NAME}...")
    subprocess.run(
        [LDCONSOLE, "runapp", "--index", LD_INDEX, "--packagename", PACKAGE_NAME],
        check=True,
    )


def main() -> None:
    parser = argparse.ArgumentParser(description="Repack, sign, and optionally run APK on LDPlayer.")
    parser.add_argument("--run", action="store_true", help="Install and launch on LDPlayer after building.")
    parser.add_argument("--no-build", action="store_true", help="Skip repack/sign and only run existing APK.")
    args = parser.parse_args()

    if not args.no_build:
        build_and_sign()
    if args.run:
        run_on_ldplayer()


if __name__ == "__main__":
    main()
