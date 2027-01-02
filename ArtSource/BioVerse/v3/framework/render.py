"""python render.py OUT PREVIEW_DIR MODE name...   MODE: views | front | strip | gif"""
import math
import sys

sys.path.insert(0, __file__.rsplit("/", 1)[0])
import bvkit as kit
from bvkit import bpy

args = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else sys.argv[1:]
out, dest, mode, names = args[0], args[1], args[2], args[3:]
for name in names:
    key = name.split("_")[1]
    if mode in ("strip", "gif"):
        bpy.ops.wm.open_mainfile(filepath=f"/tmp/bv_attack/{name}.blend")
    else:
        bpy.ops.wm.open_mainfile(filepath=f"{out}/{key}/{name}.blend")
    kit.studio()
    scene = bpy.context.scene
    if mode in ("views", "front", "quick"):
        scene.frame_set(1)
        points = kit.bounds([1, 13])
        views = kit.VIEWS if mode == "views" else (["front"] if mode == "front" else ["front", "threequarter"])
        for view in views:
            scene.frame_set(1)
            kit.shoot(f"{dest}/{name}_{view}.png", view, points, size=560 if mode == "views" else 420,
                      samples=28 if mode == "views" else 12)
    elif mode == "strip":
        frames = [10, 19, 25]
        points = kit.bounds(frames)
        for i, f in enumerate(frames):
            scene.frame_set(f)
            kit.shoot(f"{dest}/{name}_attack{i}.png", "threequarter", points, size=440, samples=20)
    else:
        frames = list(range(1, 38, 2))
        points = kit.bounds(frames[::2])
        for i, f in enumerate(frames):
            scene.frame_set(f)
            kit.shoot(f"{dest}/{name}_gif{i:02d}.png", "threequarter", points, size=360, samples=10)
    print("RENDERED", name, flush=True)
