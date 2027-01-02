"""python build.py OUT_DIR [Species ...]   Writes <name>.fbx (idle), <name>@Attack.fbx, <name>.blend and textures."""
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
BUDGET = (25000, 35000, 50000, 70000)

args = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else sys.argv[1:]
out = os.path.abspath(args.pop(0))
kit.TEXTURE_DIR = os.path.join(out, "textures")
scratch = "/tmp/bv_attack"
os.makedirs(scratch, exist_ok=True)
report_path = os.path.join(out, "build_report.json")
report = {r["name"]: r for r in json.load(open(report_path))} if os.path.exists(report_path) else {}
for module in sorted(f[:-3] for f in os.listdir(os.path.join(HERE, "species")) if f.endswith(".py")):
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
        kit.bake_idle()
        meshes, tris = kit.stats()
        kit.export(os.path.join(folder, name + ".fbx"))
        blend = os.path.join(folder, name + ".blend")
        bpy.ops.wm.save_as_mainfile(filepath=blend, compress=True)
        bpy.ops.file.make_paths_relative()
        bpy.ops.wm.save_as_mainfile(filepath=blend, compress=True)
        kit.bake_attack()
        kit.export(os.path.join(folder, name + "@Attack.fbx"))
        bpy.ops.wm.save_as_mainfile(filepath=os.path.join(scratch, name + ".blend"), copy=True)
        report[name] = dict(name=name, nickname=nickname, meshes=meshes, triangles=tris, within_budget=tris <= budget)
        print("BUILT", json.dumps(report[name]), flush=True)
with open(report_path, "w") as handle:
    json.dump([report[k] for k in sorted(report)], handle, indent=1)
