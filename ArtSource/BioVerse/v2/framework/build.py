"""python build.py OUT_DIR [--render DIR] [Species ...]   Adding a species = adding one file in species/."""
import importlib
import json
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path[:0] = [HERE, os.path.join(HERE, "species")]
import bvkit as kit
from bvkit import bpy, sin

STAGES = ("1_Micro", "2_Developing", "3_Mature", "4_Legendary")
SIZES = (0.55, 0.8, 1.15, 1.45)
BUDGET = (12000, 20000, 35000, 50000)

args = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else sys.argv[1:]
out = os.path.abspath(args.pop(0))
previews = None
if args[:1] == ["--render"]:
    previews = os.path.abspath(args[1])
    args = args[2:]
modules = sorted(f[:-3] for f in os.listdir(os.path.join(HERE, "species")) if f.endswith(".py"))
report = []
for module in modules:
    species = importlib.import_module(module).SPECIES
    if args and species["key"] not in args:
        continue
    folder = os.path.join(out, species["key"])
    os.makedirs(folder, exist_ok=True)
    for stage, size, budget, (nickname, build) in zip(STAGES, SIZES, BUDGET, species["stages"]):
        name = f"BV_{species['key']}_{stage}"
        kit.reset()
        root = kit.group(name, None)
        build(root)
        kit.merge(root)
        motion = species["motion"]
        if "wave" in motion:
            kit.travelling_wave(*motion["wave"], height_of_head=1.2)
        root.scale = (size,) * 3
        bob = motion["bob"] * size
        kit.motion(root, location=lambda a, bob=bob: (0, 0, bob * sin(a)))
        kit.bake()
        meshes, tris = kit.stats()
        kit.export(folder, name)
        bpy.ops.wm.save_as_mainfile(filepath=os.path.join(folder, name + ".blend"), compress=True)
        report.append(dict(name=name, nickname=nickname, meshes=meshes, triangles=tris,
                           within_budget=tris <= budget))
        print("BUILT", json.dumps(report[-1]), flush=True)
        if previews:
            os.makedirs(previews, exist_ok=True)
            kit.render(os.path.join(previews, name + ".png"), species["tint"])
cat_path = os.path.join(out, "build_report.json")
with open(cat_path, "w") as handle:
    json.dump(report, handle, indent=1)
