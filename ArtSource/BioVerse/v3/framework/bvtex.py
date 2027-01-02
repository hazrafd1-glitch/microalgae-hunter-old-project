"""Tileable painted textures (colour, normal, glow) generated from code, so every species can have its own skin."""
import os

import numpy as np
from PIL import Image

N = 512


def _grid():
    a = np.arange(N) / N
    return np.meshgrid(a, a)


def voronoi(count, seed):
    rng = np.random.default_rng(seed)
    u, v = _grid()
    first = np.full((N, N), 9.0)
    second = np.full((N, N), 9.0)
    for px, py in rng.random((count, 2)):
        dx = np.abs(u - px); dx = np.minimum(dx, 1 - dx)
        dy = np.abs(v - py); dy = np.minimum(dy, 1 - dy)
        d = np.sqrt(dx * dx + dy * dy)
        second = np.where(d < first, first, np.minimum(second, d))
        first = np.minimum(first, d)
    return first, second - first


def smooth(e0, e1, x):
    t = np.clip((x - e0) / (e1 - e0), 0, 1)
    return t * t * (3 - 2 * t)


def pattern(kind):
    """Returns (shade multiplier, height, glow mask)."""
    u, v = _grid()
    t = 2 * np.pi
    mottling = 0.5 + 0.25 * np.sin(t * (3 * u + np.sin(t * 2 * v))) + 0.25 * np.sin(t * (4 * v + np.sin(t * u)))
    if kind == "cells":
        d, edge = voronoi(70, 3)
        line = 1 - smooth(0.004, 0.022, edge)
        shade = 0.72 + 0.38 * smooth(0.09, 0.0, d) + 0.2 * mottling + 0.18 * line
        return shade, smooth(0.0, 0.035, edge) - 0.3 * d * 6, line * 0.4 + 0.08 * smooth(0.035, 0.0, d)
    if kind == "filament":
        d, _ = voronoi(220, 7)
        dots = smooth(0.016, 0.006, d)
        stripe = 0.5 + 0.5 * np.sin(t * 16 * v)
        shade = 0.72 + 0.22 * mottling + 0.1 * stripe + 0.75 * dots
        return shade, 0.25 * stripe + dots, dots
    if kind == "cyst":
        d, edge = voronoi(110, 11)
        bumps = smooth(0.05, 0.0, d)
        crack = 1 - smooth(0.002, 0.012, edge)
        shade = 0.7 + 0.45 * bumps + 0.25 * mottling - 0.2 * crack
        return shade, bumps - 0.5 * crack, crack * 0.55 + 0.25 * smooth(0.018, 0.0, d)
    if kind == "filigree":
        swirl = np.sin(t * (2 * u + 0.35 * np.sin(t * 3 * v))) * np.sin(t * (3 * v + 0.35 * np.sin(t * 2 * u)))
        line = smooth(0.1, 0.02, np.abs(swirl))
        shade = 0.75 + 0.3 * mottling + 0.5 * line
        return shade, line + 0.2 * mottling, line
    if kind == "veins":
        main = smooth(0.035, 0.005, np.abs(((v * 2) % 1) - 0.5))
        branch = smooth(0.09, 0.01, np.abs(((u * 7 + np.abs(v - 0.5) * 5) % 1) - 0.5))
        line = np.maximum(main, branch * 0.75)
        return 0.78 + 0.22 * mottling + 0.5 * line, line, line
    raise ValueError(kind)


def _srgb(x):
    x = np.clip(x, 0, 1)
    return np.where(x <= 0.0031308, x * 12.92, 1.055 * x ** (1 / 2.4) - 0.055)


def _save(path, rgb):
    Image.fromarray((np.clip(rgb, 0, 1) * 255 + 0.5).astype(np.uint8)).save(path)


def make(folder, name, kind, colour):
    os.makedirs(folder, exist_ok=True)
    shade, height, glow = pattern(kind)
    colour = np.array(colour)
    albedo = _srgb(shade[..., None] * colour)
    gy, gx = np.gradient(height)
    normal = np.dstack((-gx * 9, gy * 9, np.ones_like(gx)))
    normal /= np.linalg.norm(normal, axis=2, keepdims=True)
    lit = _srgb(glow[..., None] * np.clip(colour * 2.2 + 0.12, 0, 1))
    paths = [os.path.join(folder, f"{name}_{s}.png") for s in ("color", "normal", "glow")]
    for path, data in zip(paths, (albedo, normal * 0.5 + 0.5, lit)):
        _save(path, data)
    return paths


def iris(folder, name, colour):
    os.makedirs(folder, exist_ok=True)
    u, v = _grid()
    x, y = u - 0.5, v - 0.5
    r, a = np.sqrt(x * x + y * y) * 2, np.arctan2(y, x)
    streak = 0.5 + 0.5 * np.sin(a * 38 + np.sin(a * 7) * 3)
    light = 0.25 + 1.25 * smooth(-0.5, 0.5, y) + 0.3 * streak * smooth(0.3, 0.8, r)
    light = light * (1 - 0.75 * smooth(0.78, 1.0, r))
    path = os.path.join(folder, f"{name}_iris.png")
    _save(path, _srgb(light[..., None] * np.array(colour) + (smooth(0.35, 0.5, y) * 0.25)[..., None]))
    return path
