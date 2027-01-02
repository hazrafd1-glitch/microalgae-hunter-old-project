"""Arthrospira (Limnospira) platensis. Science anchors: one unbranched multicellular filament in an open
helix, cross-walls between cells, gas vesicles, blue-green phycocyanin. Head, crest and horns are fiction."""
from bvkit import *
from fx import *

IRIS = (0.05, 0.85, 1.0)
TINT = (0.004, 0.016, 0.038)


def palette(rare=False):
    return dict(
        body=mat("BV_Art_Indigo" if rare else "BV_Art_Body",
                 (0.018, 0.045, 0.30) if rare else (0.006, 0.30, 0.30), 0.24, glow=0.12 if rare else 0.07),
        belly=mat("BV_Art_HeadRare" if rare else "BV_Art_Head",
                  (0.02, 0.18, 0.62) if rare else (0.015, 0.50, 0.46), 0.25, glow=0.06),
        wall=mat("BV_Art_Crosswall", (0.05, 0.9, 1.0), 0.2, glow=0.8),
        fin=mat("BV_Art_Fin", (0.06, 0.42, 0.95), 0.1, glow=0.4, alpha=0.6),
        violet=mat("BV_Art_Violet", (0.55, 0.14, 1.0), 0.18, glow=1.2),
        lip=mat("BV_Art_Mouth", (0.002, 0.03, 0.05), 0.3),
        cheek=mat("BV_Art_Cheek", (0.9, 0.25, 0.75), 0.4, glow=0.35))


def trichome(root, p, path, thick, cells, tail=0.5):
    profile = lambda t: (tail + (1 - tail) * min(1, t * 2.2)) * (0.9 + 0.1 * abs(sin(t * cells * pi)) ** 0.35)
    tube("trichome", path, thick, p["body"], root, radii=profile, detail=4)
    n = len(path) - 1
    for c in range(1, cells):
        i = round(c / cells * n)
        tangent = (path[min(i + 1, n)] - path[max(i - 1, 0)]).normalized()
        a = tangent.orthogonal().normalized()
        b = tangent.cross(a)
        r = thick * profile(i / n) * 1.005
        ring = [path[i] + (a * cos(k / 20 * 2 * pi) + b * sin(k / 20 * 2 * pi)) * r for k in range(21)]
        tube(f"crosswall_{c}", ring, thick * 0.045, p["wall"], root, detail=0)
    blob("tailcell", path[0], (thick * profile(0) * 0.92,) * 3, p["body"], root, 16)


def vesicles(root, p, path, thick, count, material="wall"):
    for k in range(count):
        t = 0.08 + 0.8 * k / count
        i = int(t * (len(path) - 1))
        out = V((path[i].x, path[i].y, 0.2)).normalized()
        blob("vesicle", path[i] + out * thick * 0.92, (thick * 0.14,) * 3, p[material], root, 10)


def head(root, p, centre, r, mood=0.0, cover=0.9, eye_size=0.4, muzzle=False):
    c = V(centre)
    blob("head", c, (r, r * 0.88, r * (0.84 if muzzle else 0.92)), p["belly"], root, 36,
         shape=lambda d: 1 + 0.12 * max(0, -d.y) * max(0, -d.z))
    if muzzle:
        blob("muzzle", c + V((0, -r * 0.78, -r * 0.4)), (r * 0.52, r * 0.52, r * 0.3), p["belly"], root, 24)
        for s in (-1, 1):
            blob("nostril", c + V((s * r * 0.17, -r * 1.27, -r * 0.32)), (r * 0.045,) * 3, p["wall"], root, 8)
    for s in (-1, 1):
        eye(root, f"Art{s}", c + V((s * r * 0.4, -r * 0.8, r * 0.1)), r * eye_size, IRIS, p["belly"], s,
            mood, cover, yaw=s * 0.38)
        blob("cheek", c + V((s * r * 0.68, -r * 0.65, -r * 0.28)), (r * 0.13, r * 0.07, r * 0.08), p["cheek"], root, 10)
    mouth(root, c + V((0, -r * (1.31 if muzzle else 0.99), -r * (0.48 if muzzle else 0.36))), r * 0.22, p["lip"], 0.5)


def coil(turns, radius, z0, z1, end=pi / 2, per=34, taper=0.0):
    n = int(turns * per)
    out = []
    for i in range(n + 1):
        t = i / n
        a = end - (1 - t) * turns * 2 * pi
        r = radius * (1 - taper * (1 - t))
        out.append(V((r * cos(a), r * sin(a), z0 + (z1 - z0) * t)))
    return out


def micro(root):
    p = palette()
    path = coil(1.15, 0.34, -0.55, 0.1, per=60) + catmull([(0, 0.34, 0.1), (-0.14, 0.12, 0.34), (0, -0.08, 0.52)], 14)[1:]
    trichome(root, p, path, 0.2, 13, tail=0.65)
    head(root, p, (0, -0.12, 0.66), 0.5, eye_size=0.44)
    blob("sprout", (0.08, -0.1, 1.2), (0.07,) * 3, p["wall"], root, 10)
    tube("sprout_stem", [(0, -0.12, 1.08), (0.02, -0.11, 1.17), (0.08, -0.1, 1.2)], 0.022, p["fin"], root)
    attacks(root, p, 0, (0, -0.72, 0.5))


def developing(root):
    p = palette()
    path = coil(2.3, 0.56, -1.0, 0.35, taper=0.25) + catmull([(0, 0.56, 0.35), (-0.18, 0.3, 0.75), (0, -0.12, 0.98)], 14)[1:]
    trichome(root, p, path, 0.19, 32)
    head(root, p, (0, -0.18, 1.1), 0.42, mood=0.12, cover=0.78)
    vesicles(root, p, path, 0.19, 12)
    for s in (-1, 1):
        petal("finlet", (s * 0.34, -0.12, 1.12), (s * 0.7, 0.75, 0.6), (0, -1, 0.2), 0.62, 0.22, p["fin"], root,
              curl=0.2, rim=p["wall"])
    attacks(root, p, 1, (0, -0.72, 0.95))


def serpent(root, p, turns, radius, thick, cells, neck):
    path = coil(turns, radius, -1.25, -0.35, taper=0.18) + catmull([(0, radius, -0.35)] + neck, 16)[1:]
    trichome(root, p, path, thick, cells, tail=0.25)
    return path


def mature(root):
    p = palette()
    neck = [(-0.42, 0.55, 0.2), (0.2, 0.3, 0.75), (0.08, 0.05, 1.3), (0, -0.3, 1.62)]
    path = serpent(root, p, 2.0, 0.9, 0.24, 46, neck)
    head(root, p, (0, -0.46, 1.74), 0.43, mood=0.42, cover=0.6, eye_size=0.34, muzzle=True)
    vesicles(root, p, path, 0.24, 20)
    for k in range(7):
        i = int((0.64 + 0.045 * k) * (len(path) - 1))
        petal("dorsal", path[i] + V((0, 0.14, 0.05)), (0, 1, 0.7), (1, 0, 0), 0.42 + 0.06 * k, 0.24, p["fin"], root,
              curl=0.2, rim=p["wall"])
    for s in (-1, 1):
        for j, (up, ln) in enumerate(((0.9, 0.9), (0.35, 0.75), (-0.2, 0.55))):
            petal(f"gill_{j}", (s * 0.32, -0.33, 1.76 - j * 0.07), (s, 0.5, up), (0, -1, 0.1), ln, 0.27, p["fin"],
                  root, curl=0.28, rim=p["wall"])
        crystal("horn", (s * 0.2, -0.42, 2.08), (s * 0.45, 0.35, 1), 0.5, 0.075, p["wall"], root, 5)
    attacks(root, p, 2, (0, -1.15, 1.55))


def attacks(root, p, level, mouth_at, jaw=None):
    """Phycocyanin Pulse: rear back, open the jaw, fire a twin-helix beam with shock rings."""
    attack(root, "location", lambda t: (0, 0.22 * wind(t) - 0.3 * strike(t), 0.18 * wind(t)))
    attack(root, "rotation_euler", lambda t: (-0.2 * wind(t) + 0.12 * strike(t), 0, 0.1 * sin(t * 18) * strike(t)))
    if jaw:
        attack(jaw, "rotation_euler", lambda t: (0.55 * max(wind(t), strike(t)), 0, 0))
    m = V(mouth_at)
    charge = burst(root, "charge", m, appear=0.08, gone=0.42, grow=(0.3, 1.0), spin=(0, 5, 0))
    blob("charge_core", (0, 0, 0), (0.1 + 0.025 * level,) * 3, p["wall"], charge, 16)
    for i in range(6):
        a = 2 * pi * i / 6
        crystal("charge_spark", (0.28 * cos(a), 0, 0.28 * sin(a)), (cos(a), 0, sin(a)), 0.14, 0.035, p["violet"],
                charge, 4)
    length = 0.9 + 0.75 * level
    beam = burst(root, "beam", m, appear=0.38, gone=0.9, grow=(0.35, 1.0), spin=(0, 9, 0))
    for k, material in enumerate(("wall", "violet")):
        pts = []
        for i in range(61):
            u = i / 60
            a = u * 4 * pi * (1 + level * 0.4) + k * pi
            r = (0.08 + 0.2 * u) * (1 + 0.4 * level)
            pts.append((r * cos(a), -u * length, r * sin(a)))
        tube(f"beam{k}", pts, 0.03 + 0.018 * level, p[material], beam, detail=0)
    for i in range(1 + level):
        pulse = burst(root, f"pulse{i}", m + V((0, -0.35, 0)), appear=0.4 + 0.06 * i, gone=0.9, grow=(0.3, 1.5),
                      travel=(0, -length * 0.9, 0))
        ring("pulse_ring", 0.34 + 0.07 * level, 0.022, p["wall" if i % 2 == 0 else "violet"], pulse, n=32)


def legendary(root):
    """Helixarch. Extra ribbons, jaw, horns, wings and halo are fiction layered on the helical filament."""
    p = palette(rare=True)
    neck = [(-0.72, 0.72, 0.42), (0.34, 0.55, 1.0), (0.46, 0.18, 1.7), (-0.05, -0.08, 2.2), (0, -0.5, 2.45)]
    turns, radius = 2.35, 1.32
    body = coil(turns, radius, -1.55, -0.1, taper=-0.05, per=40)
    for i, q in enumerate(body):                            # broad base coil narrowing as it rises
        u = i / (len(body) - 1)
        q.x *= 1.22 - 0.42 * u
        q.y *= 1.22 - 0.42 * u
    path = body + catmull([tuple(body[-1])] + neck, 18)[1:]
    trichome(root, p, path, 0.29, 58, tail=0.16)
    n = len(path) - 1
    for k, material in enumerate(("wall", "violet")):       # two light ribbons winding round the trichome
        pts = []
        for i in range(0, n + 1):
            t = i / n
            tangent = (path[min(i + 1, n)] - path[max(i - 1, 0)]).normalized()
            a = tangent.orthogonal().normalized() if i == 0 else (a - tangent * a.dot(tangent)).normalized()
            b = tangent.cross(a)
            angle = t * 26 + k * pi
            r = 0.29 * min(1, 0.2 + t * 2.4) + 0.085
            pts.append(path[i] + (a * cos(angle) + b * sin(angle)) * r)
        tube(f"ribbon{k}", pts[4:int(n * 0.93)], 0.027, p[material], root, radii=lambda t: 0.35 + 0.65 * sin(pi * t),
             detail=0)
    for k in range(11):                                     # three-row blade mane
        i = int((0.64 + 0.031 * k) * n)
        size = 0.42 + 0.07 * k
        petal("mane_top", path[i] + V((0, 0.14, 0.14)), (0, 1, 0.7), (1, 0, 0), size * 1.15, size * 0.34, p["fin"],
              root, curl=0.4, rim=p["violet"], jag=0.25)
        if k % 2 == 0:
            for s in (-1, 1):
                petal("mane_side", path[i] + V((s * 0.18, 0.1, 0.04)), (s, 0.85, 0.35), (0, 0, 1), size * 0.8,
                      size * 0.24, p["fin"], root, curl=0.3, rim=p["wall"])
    # dragon head
    c = V((0, -0.72, 2.62))
    hd = group("Head", root, tuple(c * -0.32))
    hd.scale = (1.32,) * 3
    blob("skull", c, (0.46, 0.46, 0.42), p["belly"], hd, 36, shape=lambda d: 1 + 0.1 * max(0, -d.y) * max(0, -d.z))
    blob("snout", c + V((0, -0.46, -0.1)), (0.28, 0.42, 0.17), p["belly"], hd, 28)
    jaw = group("Jaw", hd, tuple(c + V((0, -0.16, -0.24))))
    blob("jaw", (0, -0.34, -0.1), (0.24, 0.42, 0.085), p["body"], jaw, 28)
    for s in (-1, 1):
        crystal("fang", c + V((s * 0.13, -0.72, -0.2)), (0, 0, -1), 0.13, 0.03, p["wall"], hd, 5)
        crystal("fang_low", (s * 0.12, -0.6, -0.05), (0, 0, 1), 0.11, 0.027, p["wall"], jaw, 5)
        blob("nostril", c + V((s * 0.1, -0.85, -0.02)), (0.035,) * 3, p["wall"], hd, 8)
        eye(hd, f"Art{s}", c + V((s * 0.23, -0.36, 0.1)), 0.19, IRIS, p["belly"], s, 0.6, 0.55, yaw=s * 0.5)
        petal("brow", c + V((s * 0.1, -0.42, 0.28)), (s, 0.5, 0.5), (0, -1, 0.5), 0.55, 0.16, p["body"], hd,
              curl=0.25, rim=p["violet"])
        tube("horn", catmull([tuple(c + V(q)) for q in ((s * 0.2, -0.05, 0.32), (s * 0.5, 0.28, 0.75),
                                                         (s * 0.56, 0.72, 1.06), (s * 0.4, 1.15, 1.12))], 14),
             0.1, p["wall"], hd, radii=lambda t: 1 - 0.92 * t, detail=2)
        tube("horn_low", catmull([tuple(c + V(q)) for q in ((s * 0.36, 0.02, 0.14), (s * 0.74, 0.3, 0.28),
                                                             (s * 0.98, 0.66, 0.22))], 12),
             0.06, p["violet"], hd, radii=lambda t: 1 - 0.9 * t, detail=1)
        tube("whisker", catmull([tuple(c + V(q)) for q in ((s * 0.2, -0.78, -0.08), (s * 0.66, -0.86, -0.18),
                                                            (s * 1.06, -0.62, -0.02), (s * 1.34, -0.3, 0.3))], 14),
             0.028, p["wall"], hd, radii=lambda t: 1 - 0.8 * t, detail=0)
        for pair, (z, y, scale, ups) in enumerate(((1.85, 0.1, 0.86, (1.15, 0.6, 0.1)), (1.05, 0.34, 0.74, (0.1, -0.4, -0.9)))):
            wing = group(f"Wing{pair}{s}", root, (s * 0.3, y, z))
            for j, up in enumerate(ups):
                d = V((s, 0.22, up)).normalized()
                ln = (2.3 - 0.36 * j) * scale
                petal(f"aurora_{j}", (0, j * 0.06, 0), d, (0, -1, 0.05), ln, 0.52 * scale, p["fin"], wing, curl=0.2,
                      rim=p["wall" if j % 2 == 0 else "violet"], jag=0.35)
                tube("spar", [d * (ln * t) + V((0, j * 0.06 - 0.2 * ln * t * t * 0.9 - 0.03, 0)) for t in (0, .3, .6, .9)],
                     0.028, p["violet"], wing, radii=lambda t: 1 - 0.75 * t, detail=1)
            motion(wing, rotation_euler=lambda a, s=s, pair=pair: (0, s * 0.18 * sin(a - pair), s * 0.1 * cos(a)))
            attack(wing, "rotation_euler", lambda t, s=s: (0, s * (-0.35 * wind(t) + 0.3 * strike(t)),
                                                           s * (-0.4 * wind(t) + 0.3 * strike(t))))
    crystal("crown_gem", c + V((0, -0.3, 0.36)), (0, -0.5, 1), 0.3, 0.12, p["violet"], hd, 6)
    for i in range(3):                                      # tail crown
        tip = path[0]
        petal("tailblade", tip, (0.55 * (i - 1), 0.5, -0.25 + 0.5 * abs(i - 1)), (0, 0, 1), 0.85, 0.3, p["fin"], root,
              curl=0.25, rim=p["violet"])
    aura = group("Constellation", root, (0, 0, 0.35))
    for i in range(36):                                     # a halo that is itself an open helix
        a = 2 * pi * i / 18
        q = (1.95 * cos(a), 1.95 * sin(a), -1.3 + 2.4 * i / 36)
        crystal("spark", q, (0, 0, 1), 0.13 + 0.05 * (i % 3 == 0), 0.045, p["violet" if i % 2 else "wall"], aura, 4)
    motion(aura, rotation_euler=lambda a: (0, 0, a / 18))
    attack(aura, "rotation_euler", lambda t: (0, 0, 2.4 * ease(t, 0.1, 0.9)))
    attacks(root, p, 3, tuple(c + V((0, -1.4, -0.28))), jaw)


SPECIES = dict(
    key="Arthrospira", scientific="Arthrospira (Limnospira) platensis", tint=TINT,
    stages=[("Spiri", micro), ("Spiralo", developing), ("Spiragon", mature), ("Helixarch", legendary)],
    motion=dict(bob=0.06, wave=(0.14, 2.6)))
