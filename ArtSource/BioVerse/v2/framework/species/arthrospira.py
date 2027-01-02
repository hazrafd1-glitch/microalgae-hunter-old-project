"""Arthrospira (Limnospira) platensis. Science anchors: one unbranched multicellular filament in an open
helix, cross-walls between cells, gas vesicles, blue-green phycocyanin. Head, crest and horns are fiction."""
from bvkit import *

IRIS = (0.05, 0.85, 1.0)
TINT = (0.004, 0.016, 0.038)


def palette(rare=False):
    return dict(
        body=mat("BV_Art_Indigo" if rare else "BV_Art_Body",
                 (0.018, 0.045, 0.30) if rare else (0.006, 0.30, 0.30), 0.24, glow=0.12 if rare else 0.07),
        belly=mat("BV_Art_Head", (0.02, 0.18, 0.62) if rare else (0.015, 0.50, 0.46), 0.25, glow=0.1),
        wall=mat("BV_Art_Crosswall", (0.05, 0.9, 1.0), 0.2, glow=1.1),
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


def developing(root):
    p = palette()
    path = coil(2.3, 0.56, -1.0, 0.35, taper=0.25) + catmull([(0, 0.56, 0.35), (-0.18, 0.3, 0.75), (0, -0.12, 0.98)], 14)[1:]
    trichome(root, p, path, 0.19, 32)
    head(root, p, (0, -0.18, 1.1), 0.42, mood=0.12, cover=0.78)
    vesicles(root, p, path, 0.19, 12)
    for s in (-1, 1):
        petal("finlet", (s * 0.34, -0.12, 1.12), (s * 0.7, 0.75, 0.6), (0, -1, 0.2), 0.62, 0.22, p["fin"], root,
              curl=0.2, rim=p["wall"])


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


def legendary(root):
    p = palette(rare=True)
    neck = [(-0.6, 0.62, 0.2), (0.38, 0.4, 0.8), (0.28, 0.12, 1.45), (-0.1, -0.08, 1.88), (0, -0.4, 2.1)]
    path = serpent(root, p, 2.6, 1.1, 0.26, 62, neck)
    head(root, p, (0, -0.56, 2.22), 0.46, mood=0.5, cover=0.55, eye_size=0.34, muzzle=True)
    vesicles(root, p, path, 0.26, 26, "violet")
    for k in range(10):
        i = int((0.62 + 0.033 * k) * (len(path) - 1))
        petal("mane", path[i] + V((0, 0.12, 0.08)), (0.35 * (-1) ** k, 1, 0.8), (1, 0, 0), 0.65 + 0.07 * k, 0.28,
              p["fin"], root, curl=0.35, rim=p["violet"])
    for s in (-1, 1):
        for j, (up, ln) in enumerate(((1.3, 1.6), (0.65, 1.45), (0.05, 1.15), (-0.5, 0.75))):
            petal(f"aurora_{j}", (s * 0.34, -0.4, 2.24 - j * 0.08), (s, 0.55, up), (0, -1, 0.1), ln, 0.3, p["fin"],
                  root, curl=0.3, rim=p["wall" if j % 2 == 0 else "violet"])
        tube("horn", catmull([(s * 0.18, -0.5, 2.58), (s * 0.42, -0.3, 2.95), (s * 0.35, 0.05, 3.25),
                              (s * 0.12, 0.1, 3.38)], 12), 0.085, p["wall"], root, radii=lambda t: 1 - 0.9 * t)
    crystal("crown_gem", (0, -0.9, 2.56), (0, -0.4, 1), 0.2, 0.095, p["violet"], root, 6)
    aura = group("Constellation", root, (0, 0, 0.2))
    for i in range(12):
        a = 2 * pi * i / 12
        crystal("spark", (1.75 * cos(a), 1.75 * sin(a), 0.3 * (-1) ** i), (0, 0, 1), 0.2, 0.07,
                p["violet" if i % 2 else "wall"], aura, 4)
    motion(aura, rotation_euler=lambda a: (0, 0, a / 6))


SPECIES = dict(
    key="Arthrospira", scientific="Arthrospira (Limnospira) platensis", tint=TINT,
    stages=[("Spiri", micro), ("Spiralo", developing), ("Spiragon", mature), ("Helixarch", legendary)],
    motion=dict(bob=0.06, wave=(0.14, 2.6)))
