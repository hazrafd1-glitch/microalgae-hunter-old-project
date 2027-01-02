"""Attack timing and effect helpers shared by all species. t runs 0..1 over the clip."""
from bvkit import *


def ease(t, a, b):
    x = max(0.0, min(1.0, (t - a) / (b - a)))
    return x * x * (3 - 2 * x)


def wind(t):
    return ease(t, 0, 0.28) * (1 - ease(t, 0.3, 0.42))


def strike(t):
    return ease(t, 0.32, 0.46) * (1 - ease(t, 0.72, 0.98))


def burst(root, name, at, appear=0.34, gone=0.86, grow=(0.25, 1.0), travel=(0, 0, 0), spin=(0, 0, 0)):
    """A hidden effect group that pops in, grows, travels and disappears."""
    g = group(f"FX_{name}", root, at)
    g.scale = (0.001,) * 3

    def size(t):
        on = ease(t, appear, appear + 0.07) * (1 - ease(t, gone - 0.1, gone))
        k = grow[0] + (grow[1] - grow[0]) * ease(t, appear, gone)
        return (1 + (1000 * k - 1) * on,) * 3

    flight = lambda t: ease(t, appear, gone)
    attack(g, "scale", size)
    attack(g, "location", lambda t: tuple(c * flight(t) for c in travel))
    attack(g, "rotation_euler", lambda t: tuple(c * flight(t) for c in spin))
    return g


def ring(name, radius, thick, material, parent, n=48, wobble=0.0, lobes=8):
    pts = []
    for i in range(n + 1):
        a = 2 * pi * i / n
        r = radius * (1 + wobble * sin(lobes * a))
        pts.append((r * cos(a), 0, r * sin(a)))
    tube(name, pts, thick, material, parent, detail=0)


def lunge(root, back=0.16, forward=0.34):
    attack(root, "location", lambda t: (0, back * wind(t) - forward * strike(t), 0.06 * wind(t)))
    attack(root, "rotation_euler", lambda t: (-0.12 * wind(t) + 0.14 * strike(t), 0, 0))
