"""Chlorella vulgaris. Science anchors: round non-motile cell, one cup-shaped chloroplast, pyrenoid,
reproduction by autospores released from the mother wall. Petals, wings and crown are fiction."""
from bvkit import *

IRIS = (0.35, 0.95, 0.12)
TINT = (0.004, 0.026, 0.022)


def palette():
    return dict(
        body=mat("BV_Chl_Body", (0.30, 0.72, 0.10), 0.35, glow=0.07),
        deep=mat("BV_Chl_Cup", (0.012, 0.22, 0.045), 0.28, glow=0.04),
        leaf=mat("BV_Chl_CupLight", (0.07, 0.48, 0.07), 0.3, glow=0.06),
        wall=mat("BV_Chl_Wall", (0.45, 1.0, 0.72), 0.08, glow=0.12, alpha=0.32),
        mint=mat("BV_Chl_Rim", (0.45, 1.0, 0.55), 0.2, glow=0.9),
        gold=mat("BV_Chl_Pyrenoid", (1.0, 0.72, 0.08), 0.18, glow=1.1, metal=0.3),
        lip=mat("BV_Chl_Mouth", (0.01, 0.07, 0.02), 0.3),
        cheek=mat("BV_Chl_Cheek", (1.0, 0.35, 0.22), 0.5, glow=0.1))


def face(root, p, y, z, spread, size, mood=0.0, cover=0.9, smile=0.5):
    for s in (-1, 1):
        eye(root, f"Chl{s}", (s * spread, y, z), size, IRIS, p["body"], s, mood, cover, yaw=s * 0.22)
        blob("cheek", (s * spread * 1.7, y + size * 0.5, z - size * 1.05), (size * 0.45, size * 0.14, size * 0.24),
             p["cheek"], root, 12)
    mouth(root, (0, y - size * 0.28, z - size * 1.15), size * 0.55, p["lip"], smile)


def around(n, start=0.0):
    for i in range(n):
        a = start + 2 * pi * i / n
        yield i, a, V((cos(a), sin(a), 0))


def gem(root, p, loc, size):
    crystal("pyrenoid", loc, (0, -1, 0), size * 0.8, size, p["gold"], root, 6)
    for i in range(6):
        a = 2 * pi * i / 6 + pi / 6
        crystal("starch", V(loc) + V((cos(a), 0.15, sin(a))) * size * 1.35, (cos(a), -0.2, sin(a)),
                size * 0.55, size * 0.34, p["mint"], root, 5)


def micro(root):
    p = palette()
    blob("body", (0, 0, 0), (0.82, 0.74, 0.72), p["body"], root, 40, shape=lambda d: 1 + 0.08 * max(0, -d.z))
    cap = group("Cap", root, (0.08, 0.05, 0.12))
    cap.rotation_euler = (-0.18, 0.28, 0)
    edge = lambda d: d.z > 0.56 + 0.11 * sin(7 * math.atan2(d.y, d.x))
    blob("motherwall_cap", (0, 0, 0), (0.93, 0.87, 0.86), p["wall"], cap, 56, keep=edge)
    motion(cap, rotation_euler=lambda a: (-0.18 + 0.05 * sin(a), 0.28 + 0.07 * sin(2 * a), 0))
    for s in (-1, 1):
        fin = group(f"Fin{s}", root, (s * 0.7, 0, -0.18))
        petal("flipper", (0, 0, 0), (s, -0.2, -0.35), (0, -1, 0), 0.4, 0.34, p["leaf"], fin, curl=0.15)
        motion(fin, rotation_euler=lambda a, s=s: (0, s * 0.5 * sin(2 * a), 0))
    face(root, p, -0.69, 0.04, 0.29, 0.23)


def developing(root):
    p = palette()
    blob("body", (0, 0, 0.08), (0.74, 0.7, 0.8), p["body"], root, 40, shape=lambda d: 1 + 0.1 * max(0, -d.z))
    ruff = group("Cup", root)
    for i, a, o in around(9, pi / 2):
        front = o.y < -0.6
        if front:
            continue                                   # keep the face and chest gem clear
        petal(f"cup_{i}", o * 0.2 + V((0, 0, -0.74)), o + V((0, 0, 0.65 if front else 1.0)), o * -1 + V((0, 0, 1)),
              0.72 if front else 1.4 - 0.25 * max(0, -o.y), 0.66, p["deep" if i % 2 else "leaf"], ruff,
              curl=0.08 if front else 0.22, rim=p["mint"])
    motion(ruff, scale=lambda a: (1 + 0.04 * sin(a), 1 + 0.04 * sin(a), 1 - 0.03 * sin(a)))
    petal("bud", (0, 0, 0.82), (0.25, 0, 1), (0, -1, 0), 0.48, 0.26, p["leaf"], root, curl=0.45, rim=p["mint"])
    gem(root, p, (0, -0.72, -0.48), 0.09)
    face(root, p, -0.69, 0.17, 0.26, 0.19, smile=0.6)


def mature(root):
    p = palette()
    blob("body", (0, 0, 0.25), (0.76, 0.7, 0.92), p["body"], root, 40, shape=lambda d: 1 + 0.14 * max(0, d.z) ** 3)
    for i, a, o in around(8, pi / 8):
        petal(f"skirt_{i}", o * 0.34 + V((0, 0, -0.3)), o * 0.75 + V((0, 0, -1)), o, 1.05, 0.58,
              p["deep"], root, curl=0.3, rim=p["mint"])
    for s in (-1, 1):
        g = group(f"Mantle{s}", root, (s * 0.45, 0.12, 0.15))
        for j, (up, ln, wd) in enumerate(((1.35, 1.55, 0.78), (0.55, 1.35, 0.6), (-0.1, 1.0, 0.44))):
            petal(f"shield_{j}", (0, j * 0.07, -j * 0.08), (s, 0.15, up), (0, -1, 0.1), ln, wd,
                  p["leaf" if j % 2 == 0 else "deep"], g, curl=0.22, cup=0.3, thick=0.07, rim=p["mint"])
        motion(g, rotation_euler=lambda a, s=s: (0, s * 0.1 * sin(a), 0))
    for k in (-1, 0, 1):
        crystal("crest", (k * 0.22, -0.05, 1.12 - abs(k) * 0.12), (k * 0.5, 0, 1), 0.5 - abs(k) * 0.15, 0.09,
                p["leaf"], root, 5)
    gem(root, p, (0, -0.72, -0.22), 0.13)
    orbit = group("Autospores", root, (0, 0, -0.2))
    for i, a, o in around(4, pi / 4):
        c = V((o.x * 1.5, o.y * 0.8, 0.15 * (-1) ** i - 0.25))
        blob("spore", c, (0.17,) * 3, p["body"], orbit, 16)
        blob("spore_wall", c, (0.22,) * 3, p["wall"], orbit, 16)
        for s in (-1, 1):
            blob("spore_eye", c + V((s * 0.055, -0.165, 0.02)), (0.028, 0.02, 0.042), p["lip"], orbit, 10)
    motion(orbit, location=lambda a: (0, 0, -0.2 + 0.1 * sin(a)))
    face(root, p, -0.65, 0.43, 0.29, 0.21, mood=0.4, cover=0.62, smile=0.3)


def legendary(root):
    p = palette()
    blob("body", (0, 0, 0.2), (0.74, 0.68, 0.94), p["body"], root, 40, shape=lambda d: 1 + 0.12 * max(0, d.z) ** 3)
    for s in (-1, 1):
        wing = group(f"Wing{s}", root, (s * 0.35, 0.28, 0.35))
        for j, (up, ln, wd) in enumerate(((1.15, 2.35, 0.72), (0.55, 2.25, 0.68), (0.02, 1.85, 0.58),
                                          (-0.5, 1.4, 0.46))):
            d = V((s, 0.12, up)).normalized()
            petal(f"wallwing_{j}", (0, j * 0.04, 0), d, (0, -1, 0), ln, wd, p["wall"], wing, curl=0.18, rim=p["mint"])
            vein = [d * (ln * t) + V((0, -0.18 * ln * t * t * 0.9 - 0.04, 0)) for t in (0, .25, .5, .75, .92)]
            tube("vein", vein, 0.022, p["gold"], wing, radii=lambda t: 1 - 0.7 * t, detail=1)
        motion(wing, rotation_euler=lambda a, s=s: (0, s * 0.17 * sin(a), s * 0.08 * cos(a)))
    for i, a, o in around(7, pi / 2):
        petal(f"train_{i}", o * 0.25 + V((0, 0, -0.38)), o * 0.45 + V((0, 0, -1)), o, 1.35 + 0.35 * (i % 2), 0.4,
              p["deep" if i % 2 else "leaf"], root, curl=0.28, rim=p["gold"])
    for i, a, o in around(6):
        petal(f"collar_{i}", o * 0.4 + V((0, 0, -0.18)), o + V((0, 0, -0.05)), (0, 0, 1), 0.52, 0.4,
              p["leaf"], root, curl=0.35, rim=p["gold"])
    for k in range(-2, 3):
        crystal("crown", (k * 0.19, -0.04, 1.16 - abs(k) * 0.08), (k * 0.35, 0, 1), 0.62 - abs(k) * 0.14, 0.085,
                p["gold"], root, 6)
    gem(root, p, (0, -0.7, -0.28), 0.15)
    halo = group("Halo", root, (0, 0.55, 0.55))
    for i, a, o in around(8):
        c = V((cos(a) * 1.55, 0, sin(a) * 1.55))
        blob("spore", c, (0.13,) * 3, p["mint"], halo, 14)
        blob("spore_wall", c, (0.19,) * 3, p["wall"], halo, 14)
    motion(halo, rotation_euler=lambda a: (0, a / 8, 0))
    face(root, p, -0.63, 0.4, 0.28, 0.2, mood=0.48, cover=0.55, smile=0.25)


SPECIES = dict(
    key="Chlorella", scientific="Chlorella vulgaris", tint=TINT,
    stages=[("Chlorip", micro), ("Chloruff", developing), ("Chlorward", mature), ("Chlorarch", legendary)],
    motion=dict(bob=0.09, sway=0.0))
