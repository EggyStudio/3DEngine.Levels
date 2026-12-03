# Draws a level's triangles as build/sheet's JSON gives them, each triangle's edges in a dark line
# over a flat shade by the way it faces a fixed sun, both sides alike, the farthest first, from an
# oblique eye to the south-east, on a white ground, so the cut of a curved surface into triangles
# shows. A material named is left out, the floor under a patch. It needs Pillow.
#
#   python3 -I build/sheet/wire.py <level.json> <out.png> <material to leave out> <frame.json>
#
# The frame is a level's JSON whose triangles the picture is fitted to, the same for every panel of
# a sheet, so a coarse cut and a fine one are drawn at one scale and one place.
import json
import math
import sys

from PIL import Image, ImageDraw

level = json.load(open(sys.argv[1]))
SIZE, MARGIN, SAMPLES = 480, 40, 3
SUN = (0.35, 0.85, 0.4)
COLORS = {name: tuple(int(round(c * 255)) for c in tone) for name, tone in level["tones"].items()}


def unit(v):
    length = math.sqrt(sum(c * c for c in v)) or 1
    return tuple(c / length for c in v)


def dot(a, b):
    return sum(x * y for x, y in zip(a, b))


def cross(a, b):
    return (a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0])


yaw, pitch = math.radians(-35), math.radians(35)
toward = (math.sin(yaw) * math.cos(pitch), -math.sin(pitch), -math.cos(yaw) * math.cos(pitch))
right = unit((math.cos(yaw), 0, math.sin(yaw)))
up = cross(right, toward)
up = up if up[1] > 0 else tuple(-c for c in up)


def shown(source):
    return [m for m in source["meshes"] if m["material"] != sys.argv[3]]


meshes = shown(level)
frame = [p for m in shown(json.load(open(sys.argv[4]))) for t in m["triangles"] for p in t]
xs, ys = [dot(p, right) for p in frame], [dot(p, up) for p in frame]
scale = (SIZE - 2 * MARGIN) / max(max(xs) - min(xs), max(ys) - min(ys))
cx, cy = (max(xs) + min(xs)) / 2, (max(ys) + min(ys)) / 2
big = SIZE * SAMPLES
image = Image.new("RGB", (big, big), (255, 255, 255))
draw = ImageDraw.Draw(image)


def place(p):
    return ((SIZE / 2 + (dot(p, right) - cx) * scale) * SAMPLES, (SIZE / 2 - (dot(p, up) - cy) * scale) * SAMPLES)


sun = unit(SUN)
faces = []
for m in meshes:
    base = COLORS.get(m["material"], (120, 120, 210))
    for t in m["triangles"]:
        n = unit(cross([b - a for a, b in zip(t[0], t[1])], [b - a for a, b in zip(t[0], t[2])]))
        light = 0.45 + 0.55 * abs(dot(n, sun))
        depth = sum(dot(p, toward) for p in t) / 3
        faces.append((depth, [place(p) for p in t], tuple(int(c * light) for c in base)))
for depth, corners, color in sorted(faces, key=lambda f: -f[0]):
    draw.polygon(corners, fill=color, outline=(40, 40, 40), width=SAMPLES)
image.resize((SIZE, SIZE), Image.BOX).save(sys.argv[2])
print(f"{len(faces)} triangles")
