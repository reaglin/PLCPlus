"""Draws PLC+'s splash screen (W.15, LearningCore 1.42.0 pilot): the picture shown the moment the program starts,
until the main window has drawn its first frame.

    python packaging/make-splash.py

Writes src/Learning.Shell/Images/splash.png (from 3.5.0 Neon's 960 x 540 painting copied from ../Neon_Images, Ron 2026-12-16;
the 560 x 320 drawing below only when that file is missing; built in as a WPF Resource and shown by App via Learning.Wpf.Splash).
Uses PLC+'s steel-blue palette (#14324A) and ladder-rung icon from packaging/Assets, plus the candidate-B PlusBook white lockup.
"""
from pathlib import Path
import os

from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parent.parent
MARK = ROOT / "packaging" / "Assets" / "Square44x44Logo.targetsize-256_altform-unplated.png"
LOCKUP = ROOT / "packaging" / "plusbook" / "lockup-white-1200x400.png"
OUT = ROOT / "src" / "Learning.Shell" / "Images" / "splash.png"

W, H = 560, 320
GROUND = (0x14, 0x32, 0x4A)       # PLC+ steel blue (packaging/make-store-assets.ps1)
BORDER = (0x0B, 0x1E, 0x2E)       # PLC+ deep steel border
WHITE = (255, 255, 255)
MUTED = (0xA9, 0xC1, 0xD6)        # PLC+ light steel tint for attribution lines
FONTS = Path(os.environ.get("WINDIR", r"C:\Windows")) / "Fonts"


def font(name: str, size: int) -> ImageFont.FreeTypeFont:
    return ImageFont.truetype(str(FONTS / name), size)


# Ron, 2026-12-16: Neon's painting is the splash from 3.5.0 (960 x 540, title, "Loading the book..." and the "a PlusBook"
# logo drawn in; installed by docs/plusbook35-tools/neon_splash.py in the portfolio repo). When it is there it is copied in
# and nothing is drawn over it; the drawing below is kept only as the fallback when Neon's file is missing.
NEON_SPLASH = ROOT.parent / "Neon_Images" / "PLCPlus-splash.png"


def main() -> None:
    if NEON_SPLASH.exists():
        OUT.parent.mkdir(parents=True, exist_ok=True)
        OUT.write_bytes(NEON_SPLASH.read_bytes())
        print(f"{OUT} {OUT.stat().st_size} bytes (Neon's splash, kept as it is)")
        return
    img = Image.new("RGB", (W, H), GROUND)
    draw = ImageDraw.Draw(img)

    mark = Image.open(MARK).convert("RGBA").resize((200, 200), Image.LANCZOS)
    img.paste(mark, (24, (H - 200) // 2), mark)

    x = 244
    draw.text((x, 78), "PLC+", font=font("segoeuib.ttf", 54), fill=WHITE)
    draw.text((x + 2, 156), "Loading the book\u2026", font=font("segoeui.ttf", 22), fill=WHITE)
    small = font("segoeui.ttf", 15)
    draw.text((x + 2, 214), "Created by Dr. Ron Eaglin", font=small, fill=MUTED)
    draw.text((x + 2, 236), "SoftwarePlus.ai", font=small, fill=MUTED)

    lockup = Image.open(LOCKUP).convert("RGBA").resize((138, 46), Image.LANCZOS)
    lx, ly = W - lockup.width - 18, H - lockup.height - 16
    img.paste(lockup, (lx, ly), lockup)
    draw.text((lx - 2, ly + lockup.height / 2 + 7), "a", font=font("segoeui.ttf", 17), fill=WHITE, anchor="rs")

    draw.rectangle((0, 0, W - 1, H - 1), outline=BORDER, width=2)

    OUT.parent.mkdir(parents=True, exist_ok=True)
    img.save(OUT, optimize=True)
    print(f"{OUT} {OUT.stat().st_size} bytes")


if __name__ == "__main__":
    main()
