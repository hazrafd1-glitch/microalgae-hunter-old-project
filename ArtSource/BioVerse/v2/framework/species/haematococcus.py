"""Haematococcus pluvialis. Science anchors: green cell with two equal flagella in a wide gelatinous wall with
fine cytoplasmic strands; under stress a thick-walled red cyst rich in astaxanthin; cysts can germinate and
release swimming cells again. Armour, wings and tail flames are fiction."""
from bvkit import *

IRIS = (1.0, 0.55, 0.02)
TINT = (0.028, 0.008, 0.014)


def palette():
    return dict(
        green=mat("BV_Hae_Green", (0.14, 0.52, 0.04), 0.33, glow=0.07),
        jelly=mat("BV_Hae_Matrix", (0.5, 1.0, 0.75), 0.06, glow=0.1, alpha=0.2),
        strand=mat("BV_Hae_Strand", (0.45, 0.9, 0.2), 0.3, glow=0.35),
        red=mat("BV_Hae_Crimson", (0.5, 0.008, 0.012), 0.26, glow=0.08),
        armour=mat("BV_Hae_Armour", (0.16, 0.003, 0.022), 0.18, metal=0.35, glow=0.03),
        flame=mat("BV_Hae_Flame", (1.0, 0.09, 0.008), 0.25, glow=0.55),
        gold=mat("BV_Hae_Gold", (1.0, 0.52, 0.04), 0.2, metal=0.6, glow=0.45),
        lip=mat("BV_Hae_Mouth", (0.06, 0.004, 0.004), 0.3),
        cheek=mat("BV_Hae_Cheek", (1.0, 0.2, 0.1), 0.45, glow=0.25))


def face(root, p, skin, y, z, spread, size, mood=0.0, cover=0.9):
    for s in (-1, 1):
        eye(root, f"Hae{s}", (s * spread, y, z), size, IRIS, p[skin], s, mood, cover, yaw=s * 0.24)
        blob("cheek", (s * spread * 1.68, y + size * 0.52, z - size * 1.05), (size * 0.44, size * 0.14, size * 0.23),
             p["cheek"], root, 12)
    mouth(root, (0, y - size * 0.26, z - size * 1.18), size * 0.5, p["lip"], 0.5 if mood < 0.2 else 0.25)


def flagella(root, p, base_z, length, thick, material):
    for s in (-1, 1):
        g = group(f"Flagellum{s}", root, (s * 0.07, 0, base_z))
        pts = [V((s * (0.2 * t + 0.72 * t * t) * length + 0.07 * sin(t * 10) * t, -0.1 * t,
                  (t * 0.95 - 0.3 * t * t) * length)) for t in [i / 36 for i in range(37)]]
        tube("flagellum", pts, thick, p[material], g, radii=lambda t: 1 - 0.65 * t, detail=2)
        motion(g, rotation_euler=lambda a, s=s: (0.08 * sin(a), s * 0.24 * sin(2 * a), 0.16 * cos(2 * a)))


def drop(d):
    return 1 + 0.38 * max(0, d.z) ** 5


def micro(root):
    p = palette()
    blob("body", (0, 0, 0), (0.68, 0.62, 0.72), p["green"], root, 40, shape=drop)
    flagella(root, p, 0.9, 0.75, 0.04, "strand")
    blob("eyespot", (0.6, -0.2, 0.34), (0.06, 0.04, 0.09), p["flame"], root, 12)
    tail = group("Tail", root, (0, 0.1, -0.68))
    petal("tailfin", (0, 0, 0), (0.25, 0, -1), (0, -1, 0), 0.34, 0.34, p["strand"], tail, curl=0.3)
    motion(tail, rotation_euler=lambda a: (0, 0.35 * sin(2 * a), 0))
    face(root, p, "green", -0.59, 0.03, 0.25, 0.205)


def developing(root):
    p = palette()
    blob("body", (0, 0, -0.04), (0.6, 0.56, 0.74), p["green"], root, 40, shape=lambda d: 1 + 0.2 * max(0, d.z) ** 4)
    blob("matrix", (0, 0, 0), (0.94, 0.88, 1.08), p["jelly"], root, 48,
         shape=lambda d: 1 + 0.03 * sin(5 * math.atan2(d.y, d.x)) * (1 - d.z * d.z) + 0.1 * max(0, d.z) ** 6)
    for i in range(20):
        z = 1 - 2 * (i + 0.5) / 20
        a = i * 2.399963
        d = V((math.sqrt(1 - z * z) * cos(a), math.sqrt(1 - z * z) * sin(a), z))
        if d.y < -0.45:
            continue
        s, e = V((d.x * 0.58, d.y * 0.54, d.z * 0.72)), V((d.x * 0.92, d.y * 0.86, d.z * 1.06))
        tube("strand", [s, (s + e) / 2 + V((0.05 * sin(i), 0, 0.05 * cos(i))), e], 0.017, p["strand"], root, detail=1)
    flagella(root, p, 0.82, 1.35, 0.036, "strand")
    for k in range(-2, 3):                                  # astaxanthin beginning to collect low in the cell
        x, z = k * 0.13, -0.5 + 0.025 * k * k
        y = -0.56 * math.sqrt(1 - (x / 0.6) ** 2 - ((z + 0.04) / 0.74) ** 2)
        blob("astaxanthin", (x, y, z), (0.052 - 0.007 * abs(k),) * 3, p["flame"], root, 14)
    face(root, p, "green", -0.52, 0.12, 0.22, 0.165, mood=0.1, cover=0.8)


def mature(root):
    p = palette()
    blob("body", (0, 0, 0.1), (0.76, 0.72, 0.82), p["red"], root, 40)
    for i in range(9):                                     # cracked cyst wall worn as armour
        a = pi / 2 + 2 * pi * i / 9
        o = V((cos(a), sin(a), 0))
        front = o.y < -0.45
        petal(f"plate_low_{i}", o * 0.18 + V((0, 0, -0.78)), o + V((0, 0, 0.1 if front else 0.8)), V((0, 0, 1)) - o,
              0.72 if front else 1.25, 0.68, p["armour"], root, curl=0.12 if front else 0.28, thick=0.09, rim=None if front else p["gold"], tip=0.65)
    for s in (-1, 1):
        g = group(f"Pauldron{s}", root, (s * 0.62, 0.05, 0.3))
        for j, (up, ln, wd) in enumerate(((0.7, 1.35, 0.62), (0.15, 1.15, 0.48), (-0.4, 0.85, 0.36))):
            petal(f"pauldron_{j}", (0, j * 0.06, -j * 0.18), (s, 0.1, up), (0, -1, 0.35), ln, wd, p["armour"], g,
                  curl=-0.25, cup=-0.28, thick=0.1, rim=p["gold"], tip=1.25)
        motion(g, location=lambda a, s=s: (s * (0.62 + 0.04 * sin(a)), 0.05, 0.3 + 0.05 * sin(a)))
    petal("helm", (0, 0.5, 0.92), (0, -1, 0.16), (0, 0, 1), 1.0, 0.9, p["armour"], root, curl=-0.22, cup=-0.3,
          thick=0.09, rim=p["gold"], tip=0.55)
    for k in range(-1, 2):
        crystal("helm_spike", (k * 0.26, 0.02, 0.98 - abs(k) * 0.08), (k * 0.4, 0.2, 1), 0.58 - abs(k) * 0.18,
                0.1, p["flame"], root, 5)
    crystal("core", (0, -0.66, -0.42), (0, -1, 0), 0.12, 0.13, p["gold"], root, 6)
    orbit = group("Droplets", root, (0, 0, -0.1))
    for i in range(6):
        a = 2 * pi * i / 6
        blob("droplet", (1.5 * cos(a), 0.75 * sin(a), 0.14 * (-1) ** i), (0.11,) * 3, p["flame"], orbit, 14)
    motion(orbit, location=lambda a: (0, 0, -0.1 + 0.09 * sin(a)))
    face(root, p, "red", -0.69, 0.18, 0.28, 0.2, mood=0.46, cover=0.58)


def legendary(root):
    p = palette()
    blob("body", (0, 0, 0.25), (0.7, 0.66, 0.9), p["red"], root, 40, shape=lambda d: 1 + 0.22 * max(0, d.z) ** 4)
    flagella(root, p, 1.12, 2.1, 0.065, "gold")
    for s in (-1, 1):
        wing = group(f"Wing{s}", root, (s * 0.38, 0.22, 0.38))
        for j, (up, ln, wd) in enumerate(((0.95, 2.35, 0.56), (0.55, 2.4, 0.56), (0.18, 2.15, 0.52),
                                          (-0.2, 1.75, 0.46), (-0.58, 1.3, 0.4))):
            petal(f"feather_{j}", (0, j * 0.05, -j * 0.05), (s, 0.15, up), (0, -1, 0), ln, wd,
                  p["armour" if j % 2 else "red"], wing, curl=0.16, thick=0.05, rim=p["gold"])
            petal(f"inner_{j}", (0, j * 0.05 - 0.08, -j * 0.05), (s, 0.15, up), (0, -1, 0), ln * 0.55, wd * 0.6,
                  p["flame"], wing, curl=0.16, thick=0.04)
        motion(wing, rotation_euler=lambda a, s=s: (0, s * 0.22 * sin(a), s * 0.12 * cos(a)))
    for i, (x, ln) in enumerate(((-0.7, 1.7), (-0.3, 2.15), (0.15, 2.45), (0.6, 1.9))):
        g = group(f"Flame{i}", root, (x * 0.25, 0.12, -0.34))
        petal("tailflame", (0, 0, 0), (x * 0.7, 0.05, -1), (0, -1, 0), ln, 0.36, p["flame" if i % 2 else "red"], g,
              curl=-0.18, rim=p["gold"])
        motion(g, rotation_euler=lambda a, i=i: (0.08 * sin(a + i), 0.13 * sin(a + i * 1.6), 0))
    for k in range(-2, 3):
        crystal("crown", (k * 0.17, -0.06, 1.02 - abs(k) * 0.07), (k * 0.5, -0.1, 1), 0.52 - abs(k) * 0.11, 0.075,
                p["gold" if k % 2 == 0 else "flame"], root, 6)
    for i in range(7):
        a = -pi / 2 + (i - 3) * 0.4
        petal("ruff", (0.42 * cos(a), 0.42 * sin(a), -0.08), (cos(a) * 0.6, sin(a) * 0.4, -0.6), (0, -1, 0.3),
              0.48, 0.3, p["armour"], root, curl=0.15, rim=p["gold"])
    crystal("core", (0, -0.7, -0.3), (0, -1, 0), 0.14, 0.15, p["gold"], root, 8)
    embers = group("Embers", root, (0, 0.2, 0.2))
    for i in range(10):
        a = 2 * pi * i / 10
        crystal("ember", (1.75 * cos(a), 1.75 * sin(a), 0.35 * (-1) ** i), (0, 0, 1), 0.15, 0.055, p["flame"], embers, 4)
    motion(embers, rotation_euler=lambda a: (0, 0, a / 5))
    face(root, p, "red", -0.61, 0.4, 0.27, 0.195, mood=0.5, cover=0.55)


SPECIES = dict(
    key="Haematococcus", scientific="Haematococcus pluvialis", tint=TINT,
    stages=[("Haemi", micro), ("Haemarin", developing), ("Haemagard", mature), ("Pyrehaem", legendary)],
    motion=dict(bob=0.1))
