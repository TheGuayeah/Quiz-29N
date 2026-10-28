"""Android adaptive icon layers from Assets/_Project/icono-512.png.

Android 8+ launchers (every device the app supports) draw the adaptive icon: a 108 dp canvas that each launcher
crops to its own shape, keeping only the middle 72 dp and guaranteeing just the central 66 dp circle. The 512 px
icon fills its square edge to edge, so used as is its text would be cut. Here the icon goes in the middle of a
larger canvas, small enough for all its content to fit the safe circle, and the rays of its background are
continued outwards (same origin, 18 wedges of 10 degrees, same two colors), so the seam does not show.

Writes background (the whole icon) and a transparent foreground, both 432x432 (108 dp at xxxhdpi), into
Assets/_Project/Icons/Android. Run from the repo root: python3 Tools/generate_android_icons.py
"""
import math
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
SOURCE = ROOT / "Assets/_Project/icono-512.png"
OUT = ROOT / "Assets/_Project/Icons/Android"

LAYER = 432                 # 108 dp at xxxhdpi
SAFE_RATIO = 66 / 108       # diameter of the circle no launcher crops
CONTENT_RADIUS = 276        # farthest drawn pixel from the icon's center (the corners of ELECTORAL), in source px
RAY_ORIGIN = (255.5, 332)   # where the rays meet, in source px (the hemicycle's center)
RAY_WEDGES = 36             # light and dark wedges, 10 degrees each
RAY_PHASE = 0.13            # angle of the first boundary, in degrees
LIGHT = (38, 52, 90)
DARK = (30, 42, 68)
SUPERSAMPLE = 3


def ray_color(x, y, origin):
    angle = math.degrees(math.atan2(y - origin[1], x - origin[0])) - RAY_PHASE
    wedge = int(math.floor(angle / (360 / RAY_WEDGES))) % 2
    return wedge


def main():
    icon = Image.open(SOURCE).convert("RGB")
    size = icon.width
    # Canvas in source pixels: the content radius maps onto the safe circle.
    canvas = math.ceil(2 * CONTENT_RADIUS / SAFE_RATIO)
    offset = (canvas - size) // 2

    # Which parity is the light wedge: check a background pixel of the icon.
    sample = (5, 5)
    light_parity = ray_color(*sample, RAY_ORIGIN)
    if icon.getpixel(sample) != LIGHT and icon.getpixel(sample) == DARK:
        light_parity = 1 - light_parity

    big = canvas * SUPERSAMPLE
    origin = ((RAY_ORIGIN[0] + offset) * SUPERSAMPLE, (RAY_ORIGIN[1] + offset) * SUPERSAMPLE)
    rays = Image.new("RGB", (big, big))
    pixels = rays.load()
    for y in range(big):
        for x in range(big):
            pixels[x, y] = LIGHT if ray_color(x + 0.5, y + 0.5, origin) == light_parity else DARK
    background = rays.resize((canvas, canvas), Image.LANCZOS)
    background.paste(icon, (offset, offset))

    OUT.mkdir(parents=True, exist_ok=True)
    background.resize((LAYER, LAYER), Image.LANCZOS).save(OUT / "icon_background.png")
    Image.new("RGBA", (LAYER, LAYER), (0, 0, 0, 0)).save(OUT / "icon_foreground.png")
    print(f"canvas {canvas}px, icon {size}px at {offset}; layers {LAYER}px in {OUT.relative_to(ROOT)}")


if __name__ == "__main__":
    main()
