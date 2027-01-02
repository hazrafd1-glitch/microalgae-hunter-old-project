"""Haematococcus pluvialis. Science anchors: green cell with two equal flagella in a wide gelatinous wall with
fine cytoplasmic strands; under stress a thick-walled red cyst rich in astaxanthin; cysts can germinate and
release swimming cells again. Armour, wings and tail flames are fiction."""
from bvkit import *
from fx import *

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
    mouth(root, (0, y - size * 0.3, z - size * 1.18), size * 0.56, p["lip" if skin == "green" else "cheek"], 0.5 if mood < 0.2 else 0.25)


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
    attacks(root, p, 0, (0, -0.9, 0.0))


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
    face(root, p, "green", -0.55, 0.12, 0.22, 0.175, mood=0.1, cover=0.8)
    attacks(root, p, 1, (0, -1.15, 0.0))


def attacks(root, p, level, front):
    """Astaxanthin Flare: draw in, sweep, fan burning droplets forward behind a golden shock ring."""
    lunge(root, 0.2, 0.3)
    m = V(front)
    charge = burst(root, "charge", m, appear=0.06, gone=0.4, grow=(1.2, 0.5), spin=(0, 4, 0))
    ring("charge_ring", 0.42 + 0.05 * level, 0.022, p["gold"], charge, n=32, wobble=0.12, lobes=8)
    for i in range(5 + 3 * level):
        n = 5 + 3 * level
        u = (i / (n - 1) - 0.5) * 2
        g = burst(root, f"ember{i}", m, appear=0.38 + 0.008 * i, gone=0.92, grow=(0.5, 1.3),
                  travel=(u * (0.8 + 0.3 * level), -1.2 - 0.25 * level, (1 - u * u) * 0.8 - 0.3 + 0.2 * (i % 2)))
        d = V((u * 0.5, -1, 0.2)).normalized()
        crystal("ember", (0, 0, 0), d, 0.3 + 0.06 * level, 0.1, p["flame"], g, 5)
        crystal("ember_core", (0, 0, 0), -d, 0.36 + 0.1 * level, 0.05, p["gold"], g, 4)
    shock = burst(root, "shock", m, appear=0.38, gone=0.88, grow=(0.3, 1.2 + 0.4 * level), travel=(0, -0.7, 0))
    ring("shock_ring", 0.6, 0.026, p["gold"], shock, wobble=0.06, lobes=10)
    if level >= 2:
        ring("shock_ring2", 0.82, 0.018, p["flame"], shock, wobble=0.14, lobes=7)


def mature(root):
    """Haemagard. A clear front: visor crest over the eyes, gold-edged breastplate, five tassets, two gauntlets."""
    p = palette()
    blob("body", (0, 0, 0.52), (0.62, 0.58, 0.64), p["red"], root, 40)          # head
    loft("torso", [(-0.78, 0.01, 0.01, 0), (-0.66, 0.3, 0.26, 0), (-0.38, 0.38, 0.32, 0), (-0.08, 0.62, 0.46, 0),
                   (0.1, 0.58, 0.44, 0), (0.22, 0.3, 0.28, 0), (0.28, 0.01, 0.01, 0)], p["red"], root, 40)
    # breastplate: one large dark shield with a bright rim and a single gem
    petal("breast", (0, -0.47, 0.17), (0, 0.02, -1), (0, -1, 0), 0.74, 0.92, p["armour"], root, curl=0.04, cup=-0.22,
          thick=0.08, rim=p["gold"], tip=0.6)
    crystal("core", (0, -0.62, -0.13), (0, -1, 0), 0.14, 0.14, p["flame"], root, 8)
    ring_g = group("CoreRing", root, (0, -0.66, -0.13))
    ring("core_ring", 0.19, 0.025, p["gold"], ring_g, n=24)
    for s in (-1, 1):
        petal("gorget", (s * 0.03, -0.44, 0.07), (s, 0.18, 0.02), (0, -1, 0), 0.6, 0.18, p["gold"], root,
              curl=0.1, thick=0.06)
    for i in range(5):                                     # tassets: clearly separated downward plates
        u = i - 2
        petal(f"tasset_{i}", (u * 0.17, -0.24 + abs(u) * 0.09, -0.5), (u * 0.42, -0.08, -1), (u * 0.5, -1, 0),
              0.72 - 0.08 * abs(u), 0.27, p["armour" if i % 2 == 0 else "red"], root, curl=0.1, thick=0.07,
              rim=p["gold"], tip=0.7)
    for s in (-1, 1):
        g = group(f"Pauldron{s}", root, (s * 0.62, 0.02, 0.16))
        for j, (up, ln, wd) in enumerate(((0.75, 1.02, 0.52), (0.12, 0.82, 0.4))):
            petal(f"pauldron_{j}", (-s * 0.08, -0.04 + j * 0.07, 0.02 - j * 0.2), (s, 0.1, up), (0, -0.5, 1), ln, wd,
                  p["armour"], g, curl=-0.22, cup=-0.26, thick=0.1, rim=p["gold"], tip=1.1)
            crystal("stud", (s * ln * 0.34, -0.22, ln * up * 0.32 - j * 0.2), (0, -1, 0.3), 0.08, 0.065, p["flame"],
                    g, 6)
        motion(g, location=lambda a, s=s: (s * (0.62 + 0.03 * sin(a)), 0.02, 0.16 + 0.04 * sin(a)))
        hand = group(f"Gauntlet{s}", root, (s * 1.08, -0.22, -0.4))
        blob("fist", (0, 0, 0), (0.22, 0.2, 0.24), p["red"], hand, 24)
        petal("knuckle", (0, -0.17, 0.26), (0, -0.08, -1), (0, -1, 0), 0.52, 0.42, p["armour"], hand, curl=0.08,
              cup=-0.25, thick=0.07, rim=p["gold"], tip=0.7)
        for k in (-1, 0, 1):
            crystal("claw", (k * 0.11, -0.1, -0.18), (k * 0.25, -0.35, -1), 0.24, 0.045, p["gold"], hand, 5)
        motion(hand, location=lambda a, s=s: (s * 1.08, -0.22, -0.4 + 0.08 * sin(a + s)))
        attack(hand, "location", lambda t, s=s: (s * (0.2 * wind(t) - 0.55 * strike(t)), 0.3 * wind(t) - 0.75 * strike(t),
                                                  0.25 * wind(t) + 0.2 * strike(t)))
        # visor crest: sweeps up and out above each eye
        petal("visor", (s * 0.04, -0.5, 0.88), (s, 0.55, 0.38), (0, -1, 0.5), 0.86, 0.26, p["armour"], root,
              curl=-0.12, thick=0.08, rim=p["gold"])
    for k in range(-1, 2):
        petal("crest", (k * 0.14, -0.22, 1.02), (k * 0.5, 0.2, 1), (0, -1, 0), 0.66 - 0.18 * abs(k), 0.22,
              p["flame" if k == 0 else "armour"], root, curl=0.22, rim=p["gold"])
    crystal("brow_gem", (0, -0.56, 0.93), (0, -1, 0.5), 0.09, 0.08, p["gold"], root, 6)
    orbit = group("Droplets", root, (0, 0, -0.1))
    for i in range(6):
        a = 2 * pi * i / 6
        blob("droplet", (1.45 * cos(a), 0.8 * sin(a) + 0.2, 0.14 * (-1) ** i), (0.08,) * 3, p["flame"], orbit, 14)
    motion(orbit, location=lambda a: (0, 0, -0.1 + 0.09 * sin(a)))
    face(root, p, "red", -0.55, 0.54, 0.24, 0.175, mood=0.42, cover=0.64)
    attacks(root, p, 2, (0, -1.0, 0.0))


def legendary(root):
    """Pyrehaem. Layered flight feathers, a crown of cracked cyst-shell, gold armour and tail flames (all fiction)."""
    p = palette()
    loft("torso", [(-0.72, 0.01, 0.01, 0), (-0.55, 0.22, 0.2, 0), (-0.2, 0.44, 0.38, -0.04), (0.18, 0.56, 0.46, -0.08),
                   (0.46, 0.4, 0.34, -0.02), (0.72, 0.22, 0.22, -0.04), (0.9, 0.18, 0.18, -0.06),
                   (1.0, 0.01, 0.01, -0.06)], p["red"], root, 40)
    blob("head", (0, -0.08, 1.2), (0.58, 0.52, 0.55), p["red"], root, 40, shape=lambda d: 1 + 0.16 * max(0, d.z) ** 4)
    for s in (-1, 1):
        wing = group(f"Wing{s}", root, (s * 0.4, 0.3, 0.42))
        arm_line = [(0, 0, 0), (s * 0.55, 0, 0.5), (s * 1.15, 0, 0.9), (s * 1.6, 0, 1.4)]
        bone = catmull(arm_line, 12)
        tube("wingbone", bone, 0.11, p["gold"], wing, radii=lambda t: 1 - 0.7 * t, detail=2)
        for j in range(9):                                  # primaries: long blades fanning from the leading edge
            u = j / 8
            base = bone[int((1 - u) * (len(bone) - 1) * 0.96)]
            up = 1.5 - 2.25 * u
            petal(f"primary_{j}", base + V((0, 0.02 + 0.012 * j, 0)), (s, 0.1, up), (0, -1, 0), 1.75 - 0.55 * u,
                  0.34, p["red" if j % 2 else "flame"], wing, curl=0.14, thick=0.035, rim=p["gold"], nu=9, nv=4)
        for j in range(7):                                  # secondaries and coverts layered in front
            u = j / 6
            base = bone[int((1 - u) * (len(bone) - 1) * 0.85)]
            petal(f"secondary_{j}", base + V((0, -0.09 + 0.008 * j, -0.03)), (s, 0.06, 1.0 - 1.9 * u), (0, -1, 0),
                  1.0 - 0.3 * u, 0.3, p["armour"], wing, curl=0.12, thick=0.045, rim=p["gold"], nu=9, nv=4)
            petal(f"covert_{j}", base + V((0, -0.18 + 0.008 * j, -0.02)), (s, 0.04, 0.3 - 1.25 * u), (0, -1, 0),
                  0.52 - 0.14 * u, 0.24, p["red"], wing, curl=0.1, thick=0.05, rim=p["flame"], nu=9, nv=4)
        motion(wing, rotation_euler=lambda a, s=s: (0, s * 0.2 * sin(a), s * 0.11 * cos(a)))
        attack(wing, "rotation_euler", lambda t, s=s: (0, s * (-0.35 * wind(t) + 0.55 * strike(t)),
                                                       s * (-0.55 * wind(t) + 0.8 * strike(t))))
        # pauldron and talon
        petal("shoulder", (s * 0.2, -0.3, 0.42), (s, 0.05, 0.4), (0, -0.7, 1), 0.72, 0.44, p["armour"], root,
              curl=-0.2, cup=-0.24, thick=0.09, rim=p["gold"])
        tube("leg", catmull([(s * 0.24, -0.1, -0.35), (s * 0.5, -0.28, -0.6), (s * 0.46, -0.34, -0.9)], 10), 0.09,
             p["armour"], root, radii=lambda t: 1 - 0.45 * t, detail=2)
        for k in (-1, 0, 1):
            crystal("talon", (s * 0.46 + k * 0.09, -0.36, -0.9), (k * 0.4, -0.5, -0.8), 0.24, 0.045, p["gold"], root, 5)
        # flagella as long ribbon streamers rising from the crown
        g = group(f"Flagellum{s}", root, (s * 0.09, -0.02, 1.66))
        pts = catmull([(0, 0, 0), (s * 0.35, -0.05, 0.75), (s * 1.0, 0.05, 1.15), (s * 1.65, 0.15, 1.0),
                       (s * 2.0, 0.2, 1.35)], 16)
        tube("flagellum", pts, 0.06, p["gold"], g, radii=lambda t: 1 - 0.75 * t, detail=2)
        petal("flag_vane", pts[-18], (s * 0.75, 0.05, 0.65), (0, -1, 0), 0.62, 0.24, p["flame"], g, curl=0.25,
              rim=p["gold"])
        motion(g, rotation_euler=lambda a, s=s: (0.06 * sin(a), s * 0.14 * sin(2 * a), 0))
    halo = group("Halo", root, (0, 0.42, 1.2))             # the opened cyst wall, worn as a segmented sun
    for i in range(12):
        a = 2 * pi * i / 12 + pi / 12
        o = V((cos(a), 0, sin(a)))
        petal(f"shell_{i}", o * 0.74, o, (0, -1, 0), 0.46 if i % 2 else 0.62, 0.36, p["armour"], halo, curl=0.16,
              cup=-0.2, thick=0.08, rim=p["gold"], tip=0.5, jag=0.3)
    ring("halo_ring", 0.72, 0.028, p["gold"], halo, n=48)
    motion(halo, rotation_euler=lambda a: (0, a / 12, 0))
    attack(halo, "rotation_euler", lambda t: (0, 2 * pi * ease(t, 0.15, 0.85), 0))
    attack(halo, "scale", lambda t: (1 + 0.35 * strike(t),) * 3)
    # chest armour
    petal("breast", (0, -0.52, 0.52), (0, -0.08, -1), (0, -1, 0), 0.82, 0.74, p["armour"], root, curl=0.0, cup=-0.22,
          thick=0.08, rim=p["gold"], tip=0.65)
    crystal("core", (0, -0.68, 0.18), (0, -1, 0), 0.18, 0.16, p["gold"], root, 8)
    for s in (-1, 1):
        for j in range(3):
            petal("filigree", (s * 0.12, -0.7, 0.24 - j * 0.12), (s, 0.1, 0.55 - j * 0.55), (0, -1, 0), 0.34, 0.08,
                  p["gold"], root, curl=0.2, thick=0.03)
        petal("collar", (s * 0.04, -0.48, 0.56), (s, 0.2, 0.28), (0, -1, 0), 0.6, 0.18, p["gold"], root, curl=0.18,
              thick=0.06)
    for k in range(-2, 3):
        petal("crown", (k * 0.14, -0.24, 1.58 - abs(k) * 0.07), (k * 0.42, 0.1, 1), (0, -1, 0), 0.74 - abs(k) * 0.16,
              0.17, p["gold" if k % 2 == 0 else "flame"], root, curl=0.3)
    # tail: five flames, each ending in an eyespot jewel
    for i in range(5):
        u = i - 2
        ln = 2.35 - 0.28 * abs(u)
        g = group(f"Flame{i}", root, (u * 0.1, 0.18, -0.42))
        pts = catmull([(0, 0, 0), (u * 0.26, 0.06, -ln * 0.4), (u * 0.62, 0.04, -ln * 0.72), (u * 0.72, -0.12, -ln * 0.92),
                       (u * 0.98 + 0.12, -0.16, -ln * 0.94)], 12)
        tube("tail_spine", pts, 0.045, p["gold"], g, radii=lambda t: 1 - 0.55 * t, detail=1)
        petal("tail_vane", (0, 0.03, 0), pts[-14] - pts[0], (0, -1, 0), ln * 1.0, 0.36, p["red" if i % 2 else "flame"],
              g, curl=-0.03, rim=p["gold"], jag=0.45)
        blob("eyespot_rim", pts[-1], (0.15, 0.07, 0.15), p["gold"], g, 20)
        blob("eyespot", pts[-1] + V((0, -0.06, 0)), (0.095, 0.045, 0.095), p["flame"], g, 16)
        motion(g, rotation_euler=lambda a, i=i: (0.08 * sin(a + i), 0.1 * sin(a + i * 1.6), 0))
        attack(g, "rotation_euler", lambda t, i=i, u=u: (0.5 * strike(t), -u * 0.18 * wind(t) + u * 0.22 * strike(t), 0))
    embers = group("Embers", root, (0, 0.2, 0.3))
    for i in range(14):
        a = 2 * pi * i / 14
        crystal("ember", (2.1 * cos(a), 2.1 * sin(a), 0.5 * (-1) ** i - 0.3), (0, 0, 1), 0.16, 0.05, p["flame"],
                embers, 4)
    motion(embers, rotation_euler=lambda a: (0, 0, a / 7))
    face(root, p, "red", -0.57, 1.23, 0.24, 0.19, mood=0.4, cover=0.65)
    attacks(root, p, 3, (0, -1.15, 0.5))


SPECIES = dict(
    key="Haematococcus", scientific="Haematococcus pluvialis", tint=TINT,
    stages=[("Haemi", micro), ("Haemarin", developing), ("Haemagard", mature), ("Pyrehaem", legendary)],
    motion=dict(bob=0.1))
