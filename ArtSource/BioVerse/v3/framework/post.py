"""Backdrop and soft bloom are added to the review images only; they are not part of the models."""
from PIL import Image, ImageChops, ImageFilter
import numpy as np

TINT = dict(Chlorella=(14, 52, 46), Arthrospira=(12, 34, 66), Haematococcus=(62, 20, 34))


def beauty(path, key, size):
    im = Image.open(path).convert("RGBA").resize((size, size), Image.LANCZOS)
    y, x = np.mgrid[0:size, 0:size] / size - 0.5
    glow = np.clip(1 - np.sqrt(x * x + (y + 0.05) ** 2) * 1.6, 0, 1)[..., None] ** 1.6
    base = np.array((6, 10, 18))
    bg = Image.fromarray((base + glow * (np.array(TINT[key]) * 1.35 - base)).clip(0, 255).astype(np.uint8), "RGB")
    bg.paste(im, (0, 0), im)
    arr = np.array(im).astype(float)
    bright = np.clip((arr[..., :3].max(axis=2) - 205) / 50, 0, 1) * (arr[..., 3] / 255)
    bloom = Image.fromarray((arr[..., :3] * bright[..., None]).astype(np.uint8), "RGB")
    bloom = bloom.filter(ImageFilter.GaussianBlur(size / 55)).point(lambda v: int(v * 0.7))
    return ImageChops.screen(bg, bloom)
