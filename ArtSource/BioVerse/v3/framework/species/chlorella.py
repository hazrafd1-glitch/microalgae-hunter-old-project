"""Chlorella vulgaris. Science anchors: round non-motile green cell with a thick wall, one cup-shaped
chloroplast, a pyrenoid with starch plates, reproduction by autospores released from the mother wall.
Body shape, armour, arms, wings, crown and attacks are FICTION."""
from bvkit import *
from fx import *

IRIS = (0.45, 1.0, 0.1)
TINT = (0.004, 0.026, 0.022)


def palette():
    return dict(
        body=mat("BV_Chl_Body", (0.26, 0.68, 0.09), 0.3, glow=0.04),
        deep=mat("BV_Chl_Cup", (0.008, 0.17, 0.05), 0.24),
        leaf=mat("BV_Chl_Cup_Light", (0.05, 0.42, 0.06), 0.26),
        armour=mat("BV_Chl_Armour", (0.006, 0.10, 0.07), 0.2, metal=0.35),
        wall=mat("BV_Chl_Wall", (0.35, 1.0, 0.7), 0.08, glow=0.1, alpha=0.38),
        mint=mat("BV_Chl_Rim", (0.4, 1.0, 0.55), 0.2, glow=0.65),
        gold=mat("BV_Chl_Pyrenoid", (1.0, 0.68, 0.06), 0.18, glow=0.9, metal=0.5),
        lip=mat("BV_Chl_Mouth", (0.01, 0.06, 0.02), 0.3),
        cheek=mat("BV_Chl_Cheek", (1.0, 0.35, 0.2), 0.5, glow=0.1))


def face(root, p, y, z, spread, size, mood=0.0, cover=0.9, smile=0.5, cheeks=True):
    for s in (-1, 1):
        eye(root, f"Chl{s}", (s * spread, y, z), size, IRIS, p["body"], s, mood, cover, yaw=s * 0.24)
        if cheeks:
            blob("cheek", (s * spread * 1.6, y + size * 0.55, z - size * 1.05),
                 (size * 0.4, size * 0.14, size * 0.22), p["cheek"], root, 12)
    mouth(root, (0, y - size * 0.24, z - size * 1.2), size * 0.52, p["lip"], smile)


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


def attacks(root, p, level, y=-1.0, z=0.0):
    """Autospore Barrage: wind up, fire daughter cells forward, raise a wall-shard shield ring."""
    lunge(root)
    for i in range(3 + level * 2):
        n = 3 + level * 2
        a = 2 * pi * i / n
        g = burst(root, f"spore{i}", (cos(a) * 0.35, y, z + sin(a) * 0.35), appear=0.34 + 0.015 * i,
                  grow=(0.6, 1.25), travel=(cos(a) * 0.9, -1.4 - 0.2 * level, sin(a) * 0.7))
        blob("spore", (0, 0, 0), (0.12,) * 3, p["body"], g, 14)
        blob("spore_wall", (0, 0, 0), (0.17,) * 3, p["wall"], g, 14)
    shield = burst(root, "shield", (0, y * 0.9, z), appear=0.3, grow=(0.4, 1.0 + 0.22 * level),
                   spin=(0, 1.2, 0))
    ring("shield_ring", 0.8, 0.028, p["mint"], shield, wobble=0.05, lobes=12)
    if level >= 2:
        ring("shield_ring2", 1.05, 0.018, p["gold"], shield, wobble=0.09, lobes=7)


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
        attack(fin, "rotation_euler", lambda t, s=s: (0, s * (0.7 * wind(t) - 1.0 * strike(t)), 0))
    face(root, p, -0.69, 0.04, 0.29, 0.23)
    attacks(root, p, 0, -0.9)


def head_cell(root, p, z, r, level, mood, cover):
    """Egg-shaped face with a pointed chin, wearing the cup chloroplast as a crested helmet."""
    sections = [(z - r * 0.92, 0.01, 0.01, -r * 0.2), (z - r * 0.78, r * 0.34, r * 0.34, -r * 0.14),
                (z - r * 0.48, r * 0.72, r * 0.7, -r * 0.05), (z, r * 0.94, r * 0.88, 0),
                (z + r * 0.42, r * 0.86, r * 0.82, 0), (z + r * 0.74, r * 0.6, r * 0.58, 0),
                (z + r * 0.9, r * 0.3, r * 0.3, 0), (z + r * 0.96, 0.01, 0.01, 0)]
    loft("head", sections, p["body"], root, 40)
    helm = lambda d: d.z > 0.5 - max(0, d.y) * 1.3 + 0.16 * max(0, -d.y) * (1 - min(1, abs(d.x) * 3))
    blob("helmet", (0, 0, z + r * 0.06), (r * 1.06, r * 1.0, r * 1.0), p["deep"], root, 48, keep=helm)
    rim = []
    for i in range(49):
        a = 2 * pi * i / 48
        x, y = cos(a), sin(a)
        dz = 0.5 - max(0, y * 0.8) * 1.0 + (0.14 * max(0, -y) * (1 - min(1, abs(x) * 3)))
        dz = max(-0.75, min(0.75, dz))
        k = math.sqrt(1 - dz * dz)
        rim.append((x * k * r * 1.075, y * k * r * 1.015, z + r * 0.06 + dz * r * 1.0))
    tube("helmet_rim", rim, r * 0.035, p["mint"], root, detail=0)
    for k in range(-level, level + 1):
        petal("crest", (k * r * 0.34, -r * 0.1, z + r * (0.95 - abs(k) * 0.1)), (k * 0.45, 0.3, 1), (0, -1, 0),
              r * (1.15 - abs(k) * 0.24), r * 0.34, p["leaf" if k % 2 else "armour"], root, curl=0.25, rim=p["mint"])
    face(root, p, -r * 0.82, z - r * 0.06, r * 0.4, r * 0.33, mood=mood, cover=cover, smile=0.4, cheeks=level < 2)


def torso(root, p, z0, z1, waist, chest):
    h = z1 - z0
    sections = [(z0, 0.01, 0.01, 0), (z0 + h * 0.12, waist, waist * 0.85, 0), (z0 + h * 0.34, waist * 0.82, waist * 0.74, 0),
                (z0 + h * 0.62, chest * 0.78, chest * 0.62, -0.03), (z0 + h * 0.84, chest, chest * 0.68, 0),
                (z0 + h * 0.95, chest * 0.7, chest * 0.5, 0), (z1, 0.01, 0.01, 0)]
    loft("torso", sections, p["body"], root, 40)


def arm(root, p, s, shoulder, elbow, hand, thick, shield):
    g = group(f"Arm{s}", root, shoulder)
    local = [V((0, 0, 0)), V(elbow) - V(shoulder), V(hand) - V(shoulder)]
    tube("arm", catmull(local, 14), thick, p["body"], g, radii=lambda t: 1 - 0.45 * t, detail=3)
    end = local[-1]
    petal("forearm_shield", end + V((-s * 0.04, -0.1, shield * 0.55)), (s * 0.18, 0, -1), (s * 0.2, -1, 0), shield,
          shield * 0.62, p["armour"], g, curl=-0.06, cup=-0.16, thick=0.08, rim=p["gold"], tip=0.7)
    petal("shield_inlay", end + V((-s * 0.04, -0.22, shield * 0.42)), (s * 0.18, 0, -1), (s * 0.2, -1, 0),
          shield * 0.66, shield * 0.3, p["leaf"], g, curl=-0.06, thick=0.04, rim=p["mint"])
    blob("hand", end, (thick * 0.9,) * 3, p["leaf"], g, 16)
    motion(g, rotation_euler=lambda a, s=s: (0.05 * sin(a), s * 0.07 * sin(a), 0))
    attack(g, "rotation_euler", lambda t, s=s: (-0.5 * wind(t) - 1.0 * strike(t), s * (-0.45 * wind(t) + 0.3 * strike(t)), 0))
    return g


def tendrils(root, p, n, z, reach, drop, thick):
    for i, a, o in around(n, pi / 2):
        front = o.y < -0.7
        pts = [o * 0.16 + V((0, 0, z)), o * reach * 0.5 + V((0, 0, z - drop * 0.55)),
               o * reach + V((0, 0, z - drop)), o * (reach * 1.3) + V((0, 0, z - drop + 0.22))]
        if not front:
            tube("tendril", catmull(pts, 12), thick, p["leaf" if i % 2 else "deep"], root,
                 radii=lambda t: 1 - 0.88 * t, detail=1)
            petal("tendril_leaf", pts[1], o * 0.6 + V((0, 0, -1)), o, drop * 0.75, drop * 0.36,
                  p["deep" if i % 2 else "leaf"], root, curl=0.22, rim=p["mint"])


def developing(root):
    p = palette()
    torso(root, p, -0.78, 0.3, 0.34, 0.5)
    tendrils(root, p, 7, -0.5, 0.75, 0.62, 0.13)
    for i, a, o in around(8, pi / 8):
        back = o.y > 0.2
        petal(f"ruff_{i}", o * 0.26 + V((0, 0, 0.22)), o + V((0, 0, 0.75 if back else -0.35)), V((0, 0, 1)) + o * 0.3,
              0.74 if back else 0.46, 0.4, p["leaf" if i % 2 else "deep"], root, curl=0.18, rim=p["mint"])
    for s in (-1, 1):
        arm(root, p, s, (s * 0.38, 0, 0.14), (s * 0.82, -0.06, -0.06), (s * 0.86, -0.26, -0.36), 0.12, 0.36)
    head_cell(root, p, 0.86, 0.6, 0, 0.1, 0.82)
    gem(root, p, (0, -0.42, 0.02), 0.085)
    attacks(root, p, 1, -0.95, 0.35)


def pauldrons(root, p, s, x, z, layers, length):
    g = group(f"Pauldron{s}", root, (s * x, 0.04, z))
    for j in range(layers):
        petal(f"plate_{j}", (-s * 0.05, -0.14 + j * 0.09, 0.2 - j * 0.19), (s, 0.06, 0.62 - j * 0.46), (0, -0.55, 1),
              length - j * 0.18, (length - j * 0.18) * 0.54, p["armour" if j != 1 else "deep"], g, curl=-0.2,
              cup=-0.24, thick=0.11, rim=p["gold" if j == 0 else "mint"], tip=0.8, jag=0.16)
    motion(g, rotation_euler=lambda a, s=s: (0, s * 0.06 * sin(a), 0))
    attack(g, "rotation_euler", lambda t, s=s: (0, s * (-0.3 * wind(t) + 0.15 * strike(t)), 0))


def breastplate(root, p, y, z, size):
    petal("breast", (0, y + 0.06, z + size * 0.62), (0, -0.08, -1), (0, -1, 0), size * 1.25, size * 1.15,
          p["armour"], root, curl=0.02, cup=-0.22, thick=0.08, rim=p["gold"], tip=0.75)
    gem(root, p, (0, y - 0.1, z), size * 0.16)


def mature(root):
    p = palette()
    torso(root, p, -0.75, 0.72, 0.4, 0.68)
    tendrils(root, p, 9, -0.4, 1.0, 0.95, 0.17)
    for i, a, o in around(7, -pi / 2 + pi / 7):
        petal(f"fauld_{i}", o * 0.3 + V((0, 0, -0.18)), o * 0.55 + V((0, 0, -1)), o, 0.62, 0.38,
              p["armour"], root, curl=0.18, rim=p["mint"])
    for s in (-1, 1):
        pauldrons(root, p, s, 0.62, 0.56, 3, 0.98)
        arm(root, p, s, (s * 0.66, 0, 0.36), (s * 1.2, -0.02, -0.02), (s * 1.24, -0.3, -0.42), 0.2, 0.86)
    breastplate(root, p, -0.52, 0.28, 0.56)
    for s in (-1, 1):
        petal("gorget", (s * 0.08, -0.34, 0.6), (s, 0.1, 0.75), (0, -1, 0), 0.62, 0.3, p["leaf"], root, curl=0.2,
              rim=p["mint"])
    head_cell(root, p, 1.22, 0.6, 1, 0.34, 0.66)
    orbit = group("Autospores", root, (0, 0, 0))
    for i, x in enumerate((-1.15, 1.15)):
        c = V((x, 0.45, 1.25))
        blob("spore", c, (0.14,) * 3, p["body"], orbit, 16)
        blob("spore_wall", c, (0.2,) * 3, p["wall"], orbit, 16)
    motion(orbit, location=lambda a: (0, 0, 0.12 * sin(a)))
    attacks(root, p, 2, -1.1, 0.4)


def legendary(root):
    p = palette()
    torso(root, p, -0.95, 0.9, 0.38, 0.72)
    tendrils(root, p, 11, -0.6, 1.25, 1.25, 0.19)
    for i, a, o in around(9, -pi / 2 + pi / 9):
        petal(f"fauld_{i}", o * 0.3 + V((0, 0, -0.26)), o * 0.5 + V((0, 0, -1)), o, 0.92 + 0.18 * (i % 2), 0.34,
              p["armour" if i % 2 else "deep"], root, curl=0.22, rim=p["gold"])
    for s in (-1, 1):
        wing = group(f"Wing{s}", root, (s * 0.35, 0.34, 0.55))
        for j, (up, ln, wd) in enumerate(((1.25, 2.6, 0.72), (0.7, 2.55, 0.66), (0.18, 2.15, 0.58), (-0.36, 1.6, 0.46))):
            d = V((s, 0.12, up)).normalized()
            petal(f"wallwing_{j}", (0, j * 0.05, -j * 0.06), d, (0, -1, 0), ln, wd, p["wall"], wing, curl=0.15,
                  rim=p["mint"], jag=0.3)
            vein = [d * (ln * t) + V((0, j * 0.05 - 0.18 * ln * t * t * 0.9 - 0.05, -j * 0.06)) for t in (0, .22, .45, .68, .9)]
            tube("vein", vein, 0.034, p["gold"], wing, radii=lambda t: 1 - 0.75 * t, detail=1)
            petal(f"bone_{j}", (0, j * 0.05 - 0.06, -j * 0.06), d, (0, -1, 0), ln * 0.4, wd * 0.5, p["armour"], wing,
                  curl=0.15, rim=p["gold"])
        motion(wing, rotation_euler=lambda a, s=s: (0, s * 0.16 * sin(a), s * 0.09 * cos(a)))
        attack(wing, "rotation_euler", lambda t, s=s: (0, s * (0.4 * wind(t) - 0.25 * strike(t)),
                                                       s * (-0.35 * wind(t) + 0.55 * strike(t))))
        pauldrons(root, p, s, 0.66, 0.74, 3, 1.16)
        arm(root, p, s, (s * 0.7, 0, 0.5), (s * 1.34, -0.02, 0.06), (s * 1.38, -0.34, -0.42), 0.22, 1.08)
    breastplate(root, p, -0.57, 0.42, 0.66)
    for s in (-1, 1):
        for j in range(2):
            petal("gorget", (s * 0.08, -0.36 + 0.06 * j, 0.78), (s, 0.1, 0.95 - 0.5 * j), (0, -1, 0), 0.78 - 0.14 * j,
                  0.28, p["leaf" if j else "armour"], root, curl=0.24, rim=p["gold"])
    head_cell(root, p, 1.5, 0.62, 2, 0.4, 0.62)
    for s in (-1, 1):                                    # branching crown
        main = catmull([(s * 0.32, 0.02, 1.76), (s * 0.7, 0.08, 2.08), (s * 0.78, 0.12, 2.5), (s * 0.6, 0.1, 2.82)], 12)
        tube("antler", main, 0.1, p["armour"], root, radii=lambda t: 1 - 0.85 * t, detail=2)
        for at, tip in ((0.35, (s * 1.18, 0.05, 2.32)), (0.62, (s * 0.46, 0.08, 2.62))):
            start = main[int(at * (len(main) - 1))]
            tube("antler_branch", catmull([start, (start + V(tip)) / 2 + V((0, 0, -0.06)), tip], 8), 0.06, p["gold"],
                 root, radii=lambda t: 1 - 0.85 * t, detail=1)
            blob("antler_bud", tip, (0.075,) * 3, p["mint"], root, 10)
    halo = group("Halo", root, (0, 0.62, 1.15))
    ring("halo_ring", 1.38, 0.022, p["gold"], halo, n=40)
    for i, a, o in around(8):
        c = V((cos(a) * 1.38, 0, sin(a) * 1.38))
        blob("spore", c, (0.12,) * 3, p["mint"], halo, 14)
        blob("spore_wall", c, (0.19,) * 3, p["wall"], halo, 14)
    motion(halo, rotation_euler=lambda a: (0, a / 8, 0))
    attack(halo, "rotation_euler", lambda t: (0, 2 * pi * ease(t, 0.2, 0.9), 0))
    attacks(root, p, 3, -1.25, 0.5)


SPECIES = dict(
    key="Chlorella", scientific="Chlorella vulgaris", tint=TINT,
    stages=[("Chlorip", micro), ("Chloruff", developing), ("Chlorward", mature), ("Chlorarch", legendary)],
    motion=dict(bob=0.08))
