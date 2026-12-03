# Draws the example spawns level from build/sheet's JSON, seen from above with north up, the floor
# and the wall in their prototype tones, each sound volume's footprint tinted and labeled with its
# room and ambience, and each spawn point an arrow from its place the way it faces, a player's a
# disc and an item's a square, labeled with its item. It needs Pillow.
#
#   python3 -I build/sheet/spawns.py <level.json> <out.png>
import json
import sys

from PIL import Image, ImageDraw, ImageFont

level = json.load(open(sys.argv[1]))
SIZE, MARGIN, SAMPLES = 960, 60, 2
COLORS = {name: tuple(int(round(c * 255)) for c in tone) for name, tone in level["tones"].items()}
points = [p for m in level["meshes"] for t in m["triangles"] for p in t]
x0, x1 = min(p[0] for p in points), max(p[0] for p in points)
z0, z1 = min(p[2] for p in points), max(p[2] for p in points)
scale = (SIZE - 2 * MARGIN) / max(x1 - x0, z1 - z0)
big = SIZE * SAMPLES
image = Image.new("RGB", (big, big), (255, 255, 255))
draw = ImageDraw.Draw(image, "RGBA")  # an RGB image, so a tint blends
font = ImageFont.load_default(size=22 * SAMPLES)


def place(p):
    # Meters with Y up map to the picture with north, which is -Z, up.
    return ((MARGIN + (p[0] - x0) * scale) * SAMPLES, (MARGIN + (z1 - p[2]) * scale) * SAMPLES)


for m in sorted(level["meshes"], key=lambda m: sum(p[1] for t in m["triangles"] for p in t)):
    color = COLORS.get(m["material"], (120, 120, 210)) + (255,)
    for t in m["triangles"]:
        draw.polygon([place(p) for p in t], fill=color)

for sound in level["sounds"]:
    xs, zs = [c[0] for c in sound["corners"]], [c[2] for c in sound["corners"]]
    (left, top), (right, bottom) = place((min(xs), 0, max(zs))), place((max(xs), 0, min(zs)))
    draw.rectangle([left, top, right, bottom], fill=(0, 120, 255, 60), outline=(0, 90, 220, 255), width=3 * SAMPLES)
    label = f"{sound['name']}: " + ", ".join(f"{k} {v}" for k, v in (("room", sound["room"]), ("ambience", sound["ambience"])) if v)
    draw.text((left + 10 * SAMPLES, top + 8 * SAMPLES), label, fill=(0, 60, 160, 255), font=font)

for spawn in level["spawns"]:
    (x, y), r = place(spawn["at"]), 12 * SAMPLES
    color = (220, 40, 40, 255) if spawn["kind"] == "Player" else (230, 150, 0, 255)
    tip = place([spawn["at"][0] + spawn["facing"][0] * 0.9, 0, spawn["at"][2] + spawn["facing"][2] * 0.9])
    draw.line([(x, y), tip], fill=color, width=4 * SAMPLES)
    if spawn["kind"] == "Player":
        draw.ellipse([x - r, y - r, x + r, y + r], fill=color, outline=(0, 0, 0, 255), width=2 * SAMPLES)
    else:
        draw.rectangle([x - r, y - r, x + r, y + r], fill=color, outline=(0, 0, 0, 255), width=2 * SAMPLES)
    if spawn["item"]:
        draw.text((x + r + 4 * SAMPLES, y - r - 28 * SAMPLES), spawn["item"], fill=(120, 70, 0, 255), font=font)

image.resize((SIZE, SIZE), Image.LANCZOS).save(sys.argv[2])
