"""Re-imports every exported FBX and checks hierarchy, clips and (idle) loop closure."""
import glob, json
import bpy
from mathutils import Vector

bad = []
for path in sorted(glob.glob("out/*/*.fbx")):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.context.scene.render.fps = 24
    bpy.ops.import_scene.fbx(filepath=path)
    objs = list(bpy.context.scene.objects)
    roots = [o for o in objs if o.parent is None]
    actions = [a for a in bpy.data.actions]
    meshes = [o for o in objs if o.type == "MESH"]
    missing = [i.filepath for i in bpy.data.images if i.source == "FILE" and not i.has_data and not i.pixels]
    ends = [a.frame_range for a in actions]
    lo, hi = int(min(e[0] for e in ends)), int(max(e[1] for e in ends))

    def snap(f):
        bpy.context.scene.frame_set(f)
        dg = bpy.context.evaluated_depsgraph_get()
        out = {}
        for o in meshes:
            e = o.evaluated_get(dg)
            out[o.name] = [e.matrix_world @ Vector(c) for c in e.bound_box]
        return out

    def gap(a, b):
        return max((p - q).length for n in a for p, q in zip(a[n], b[n]) if not any(x in n for x in ("Halo", "Constellation", "Embers", "FX", "spark")))

    first, last = snap(lo), snap(hi)
    loop = gap(first, last)
    moved = max(gap(first, snap(lo + (hi - lo) * k // 8)) for k in (1, 2, 3, 5))
    ok = len(roots) == 1 and actions and moved > 0.01 and ("@Attack" in path or loop < 0.01) and ("@Attack" not in path or loop < 0.05)
    if not ok:
        bad.append(path)
    print(f"{path.split('/')[-1]:45s} roots={len(roots)} frames={lo}-{hi} loop={loop:.3f} motion={moved:.2f} images={len(bpy.data.images)}")
print("files", len(glob.glob("out/*/*.fbx")), "problems", len(bad), bad)
