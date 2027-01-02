"""Builds the BioVerse starter creatures and exports FBX, .blend and preview renders.

Run:  blender --background --python build_starters.py -- <repo_root> [preview_dir]
Faces are fictional character design. Body structures are stylised, not identification art.
"""
import math
import os
import random
import sys

import bpy
from mathutils import Vector

args = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else sys.argv[1:]
REPO = os.path.abspath(args[0])
PREVIEWS = os.path.abspath(args[1]) if len(args) > 1 else None
FBX_DIR = os.path.join(REPO, "Assets", "BioVerse", "Art", "Creatures")
BLEND_DIR = os.path.join(REPO, "ArtSource", "BioVerse")
FRAMES = 48


def material(name, rgb, rough=0.35, glow=0.0, alpha=1.0):
    mat = bpy.data.materials.get(name)
    if mat:
        return mat
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    mat.diffuse_color = (*rgb, alpha)
    shader = mat.node_tree.nodes["Principled BSDF"]
    shader.inputs["Base Color"].default_value = (*rgb, 1)
    shader.inputs["Roughness"].default_value = rough
    shader.inputs["Alpha"].default_value = alpha
    if glow:
        shader.inputs["Emission Color"].default_value = (*rgb, 1)
        shader.inputs["Emission Strength"].default_value = glow
    if alpha < 1:
        mat.surface_render_method = "BLENDED"
    return mat


def add(name, mesh, mat, parent, location=(0, 0, 0)):
    mesh.materials.clear()
    mesh.materials.append(mat)
    for poly in mesh.polygons:
        poly.use_smooth = True
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.parent = parent
    obj.location = location
    return obj


def ball(name, location, scale, mat, parent, segments=32, keep=None):
    rings = segments // 2
    verts, faces = [], []
    for r in range(rings + 1):
        phi = math.pi * r / rings
        for s in range(segments):
            theta = 2 * math.pi * s / segments
            d = Vector((math.sin(phi) * math.cos(theta), math.sin(phi) * math.sin(theta), math.cos(phi)))
            verts.append((d.x * scale[0], d.y * scale[1], d.z * scale[2]))
    for r in range(rings):
        for s in range(segments):
            a, b = r * segments + s, r * segments + (s + 1) % segments
            face = (a, a + segments, b + segments, b)
            if keep is None or all(keep(Vector(verts[i]).normalized()) for i in face):
                faces.append(face)
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    return add(name, mesh, mat, parent, location)


def tube(name, points, radius, mat, parent, location=(0, 0, 0), taper=None, detail=3):
    curve = bpy.data.curves.new(name, "CURVE")
    curve.dimensions = "3D"
    curve.bevel_depth = radius
    curve.bevel_resolution = detail
    curve.use_fill_caps = True
    spline = curve.splines.new("POLY")
    spline.points.add(len(points) - 1)
    for i, (point, co) in enumerate(zip(spline.points, points)):
        point.co = (*co, 1)
        point.radius = taper(i / (len(points) - 1)) if taper else 1
    temp = bpy.data.objects.new(name + "_curve", curve)
    bpy.context.collection.objects.link(temp)
    mesh = bpy.data.meshes.new_from_object(temp.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    bpy.data.objects.remove(temp)
    return add(name, mesh, mat, parent, location)


def face(parent, surface_y, z, spread, size):
    """surface_y(x, z) gives the front (-Y) surface the face sits on."""
    dark = material("BV_Eye", (0.006, 0.012, 0.025), 0.08)
    white = material("BV_EyeGlint", (1, 1, 1), 0.2, glow=1.5)
    cheek = material("BV_Cheek", (0.95, 0.24, 0.28), 0.5)
    for side in (-1, 1):
        x = side * spread
        y = surface_y(x, z) - size * 0.15
        ball(f"Eye_{side}", (x, y, z), (size * 0.8, size * 0.42, size), dark, parent, 24)
        ball(f"Glint_{side}", (x - size * 0.22, y - size * 0.42, z + size * 0.38),
             (size * 0.24,) * 3, white, parent, 12)
        cx, cz = side * spread * 1.65, z - size * 1.15
        ball(f"Cheek_{side}", (cx, surface_y(cx, cz) + size * 0.03, cz),
             (size * 0.55, size * 0.12, size * 0.28), cheek, parent, 16)
    smile = []
    for i in range(13):
        t = i / 12 * 2 - 1
        x, mz = t * spread * 0.45, z - size * 1.35 + t * t * size * 0.45
        smile.append((x, surface_y(x, mz) - size * 0.16, mz))
    tube("Mouth", smile, size * 0.13, dark, parent)


def front(rx, ry, rz, cz=0.0):
    return lambda x, z: -ry * math.sqrt(max(0.05, 1 - (x / rx) ** 2 - ((z - cz) / rz) ** 2))


def keyframes(obj, path, value_at, step=4):
    for frame in range(1, FRAMES + 2, step):
        setattr(obj, path, value_at(2 * math.pi * (frame - 1) / FRAMES))
        obj.keyframe_insert(path, frame=frame)


def flagellum(name, base, side, length, mat, root):
    points = []
    for i in range(41):
        t = i / 40
        points.append((side * (0.15 * t + 0.75 * t * t) * length + math.sin(t * 9) * 0.07 * t,
                       -0.12 * t, (t - 0.28 * t * t) * length))
    obj = tube(name, points, 0.035, mat, root, base, taper=lambda t: 1 - 0.65 * t)
    keyframes(obj, "rotation_euler", lambda a: (0, side * 0.22 * math.sin(2 * a), 0.18 * math.cos(2 * a)))


def chlorella(root):
    wall = material("BV_Chlorella_Wall", (0.35, 0.9, 0.42), 0.12, alpha=0.2)
    plast = material("BV_Chlorella_Chloroplast", (0.025, 0.38, 0.045), 0.4, glow=0.08)
    cytoplasm = material("BV_Chlorella_Cytoplasm", (0.38, 0.74, 0.16), 0.45)
    ball("CellWall", (0, 0, 0), (1, 1, 1), wall, root, 48)
    ball("Cytoplasm", (0, 0.02, 0), (0.76,) * 3, cytoplasm, root)
    opening = Vector((0, -1, 0.25)).normalized()
    cup = ball("CupChloroplast", (0, 0, 0), (0.87,) * 3, plast, root, 48, keep=lambda d: d.z < 0.4)
    cup.data.transform(Vector((0, 0, 1)).rotation_difference(opening).to_matrix().to_4x4())
    ball("Pyrenoid", (0.42, 0.62, -0.5), (0.2,) * 3,
         material("BV_Pyrenoid", (0.75, 0.95, 0.35), 0.3, glow=0.4), root)
    ball("Nucleus", (-0.2, -0.3, 0.64), (0.17,) * 3,
         material("BV_Nucleus", (0.55, 0.82, 0.55), 0.35), root)
    face(root, front(1.01, 1.01, 1.01), 0.04, 0.3, 0.17)


def arthrospira(root):
    main = material("BV_Arthrospira_Cell", (0.006, 0.33, 0.29), 0.28, glow=0.08)
    band = material("BV_Arthrospira_Crosswall", (0.05, 0.74, 0.68), 0.25, glow=0.45)
    turns, radius, height, thick = 3.5, 0.55, 2.5, 0.22
    end = -math.pi / 2

    def helix(t):
        angle = end - (1 - t) * turns * 2 * math.pi
        return Vector((radius * math.cos(angle), radius * math.sin(angle), (t - 0.5) * height))

    cells = 46
    points = [tuple(helix(i / (cells * 5))) for i in range(cells * 5 + 1)]
    tube("Trichome", points, thick, main, root,
         taper=lambda t: 0.93 + 0.07 * abs(math.sin(t * cells * math.pi)) ** 0.35)
    for i in range(1, cells):
        t = i / cells
        tangent = (helix(t + 0.001) - helix(t - 0.001)).normalized()
        side = tangent.orthogonal().normalized()
        other = tangent.cross(side)
        ring = [tuple(helix(t) + (side * math.cos(a) + other * math.sin(a)) * thick * 0.935)
                for a in (k / 24 * 2 * math.pi for k in range(25))]
        tube(f"Crosswall_{i:02d}", ring, 0.009, band, root, detail=0)
    for name, t in (("Tip_Base", 0.0), ("Tip_Head", 1.0)):
        ball(name, tuple(helix(t)), (thick * 0.93,) * 3, main, root)
    head = helix(1.0)
    face(root, lambda x, z: head.y - thick * 0.93 * math.sqrt(
        max(0.05, 1 - (x / thick) ** 2 - ((z - head.z) / thick) ** 2)), head.z + 0.035, 0.085, 0.062)


def haematococcus_green(root):
    wall = material("BV_Haemato_Matrix", (0.55, 0.92, 0.75), 0.1, alpha=0.16)
    body = material("BV_Haemato_Protoplast", (0.09, 0.47, 0.055), 0.4, glow=0.06)
    strand = material("BV_Haemato_Strand", (0.3, 0.72, 0.18), 0.45)
    red = material("BV_Haemato_Astaxanthin", (0.72, 0.025, 0.012), 0.3, glow=0.35)
    ball("Matrix", (0, 0, 0), (0.98, 0.98, 1.16), wall, root, 48)
    ball("Protoplast", (0, 0, -0.03), (0.64, 0.64, 0.78), body, root, 48)
    rng = random.Random(7)
    for i in range(22):
        z = 1 - 2 * (i + 0.5) / 22
        a = i * 2.399963
        d = Vector((math.sqrt(1 - z * z) * math.cos(a), math.sqrt(1 - z * z) * math.sin(a), z))
        if d.y < -0.55:
            continue
        start = Vector((d.x * 0.62, d.y * 0.62, d.z * 0.76 - 0.03))
        stop = Vector((d.x * 0.95, d.y * 0.95, d.z * 1.13))
        bend = Vector((rng.uniform(-.06, .06), rng.uniform(-.06, .06), rng.uniform(-.06, .06)))
        tube(f"Strand_{i:02d}", [tuple(start), tuple((start + stop) / 2 + bend), tuple(stop)], 0.017, strand, root)
    for i, p in enumerate(((0.3, -0.5, -0.46), (-0.36, -0.46, -0.4), (0.04, -0.52, -0.58))):
        ball(f"PigmentGranule_{i}", p, (0.075,) * 3, red, root, 16)
    flag = material("BV_Flagellum", (0.5, 0.88, 0.45), 0.35)
    for side in (-1, 1):
        flagellum(f"Flagellum_{side}", (side * 0.07, 0, 0.74), side, 1.25, flag, root)
    face(root, front(0.645, 0.645, 0.785, -0.03), 0.08, 0.22, 0.14)


def haematococcus_red(root):
    wall = material("BV_Cyst_Wall", (0.95, 0.2, 0.12), 0.22, alpha=0.2)
    body = material("BV_Cyst_Body", (0.36, 0.004, 0.006), 0.42, glow=0.05)
    drop = material("BV_Cyst_LipidDroplet", (0.95, 0.13, 0.015), 0.18, glow=0.3)
    ball("ThickWall", (0, 0, 0), (1.04,) * 3, wall, root, 48)
    ball("InnerWall", (0, 0, 0), (0.93,) * 3, material("BV_Cyst_InnerWall", (0.7, 0.06, 0.04), 0.3, alpha=0.16), root)
    ball("RedProtoplast", (0, 0, 0), (0.84,) * 3, body, root, 48)
    for i in range(36):
        z = 1 - 2 * (i + 0.5) / 36
        a = i * 2.399963
        d = Vector((math.sqrt(1 - z * z) * math.cos(a), math.sqrt(1 - z * z) * math.sin(a), z))
        if d.y < -0.5 and d.z < 0.5:
            continue
        ball(f"Droplet_{i:02d}", tuple(d * 0.84), (0.07 + 0.045 * (i % 3) / 2,) * 3, drop, root, 16)
    face(root, front(1.05, 1.05, 1.05), 0.03, 0.31, 0.17)


CREATURES = (
    ("BV_Chlorella_vulgaris", chlorella),
    ("BV_Arthrospira_platensis", arthrospira),
    ("BV_Haematococcus_green", haematococcus_green),
    ("BV_Haematococcus_cyst", haematococcus_red),
)


def animate_root(root, name):
    keyframes(root, "location", lambda a: (0, 0, 0.09 * math.sin(a)))
    if "Arthrospira" in name:
        keyframes(root, "rotation_euler", lambda a: (0, 0, 0.22 * math.sin(a)))
    else:
        keyframes(root, "scale", lambda a: (1 + 0.025 * math.sin(a), 1 + 0.025 * math.sin(a),
                                            1 - 0.03 * math.sin(a)))


def render(path):
    scene = bpy.context.scene
    world = bpy.data.worlds.new("BV_Studio")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs["Color"].default_value = (0.006, 0.028, 0.045, 1)
    scene.world = world
    camera = bpy.data.objects.new("Camera", bpy.data.cameras.new("Camera"))
    camera.data.lens = 70
    scene.collection.objects.link(camera)
    target = Vector((0, 0, 0.2 if "green" in path else 0))
    camera.location = target + Vector((1.5, -6.6, 1.2))
    camera.rotation_euler = (target - camera.location).to_track_quat("-Z", "Y").to_euler()
    scene.camera = camera
    for location, energy, colour, size in (((-3, -4, 4), 260, (1, 0.93, 0.82), 3),
                                           ((4, -2, 0), 80, (0.65, 0.85, 1), 4),
                                           ((1, 4, 3), 320, (0.2, 1, 0.85), 2)):
        light = bpy.data.objects.new("Light", bpy.data.lights.new("Light", "AREA"))
        light.data.energy, light.data.color, light.data.size = energy, colour, size
        light.location = location
        light.rotation_euler = (-Vector(location)).to_track_quat("-Z", "Y").to_euler()
        scene.collection.objects.link(light)
    scene.render.engine = "CYCLES"
    scene.cycles.samples = 48
    scene.cycles.transparent_max_bounces = 32
    scene.render.resolution_x = scene.render.resolution_y = 640
    scene.view_settings.view_transform = "Standard"
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)


os.makedirs(FBX_DIR, exist_ok=True)
os.makedirs(BLEND_DIR, exist_ok=True)
for name, build in CREATURES:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.frame_start, scene.frame_end, scene.render.fps = 1, FRAMES, 24
    root = bpy.data.objects.new(name, None)
    scene.collection.objects.link(root)
    build(root)
    animate_root(root, name)
    scene.frame_set(1)
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.export_scene.fbx(
        filepath=os.path.join(FBX_DIR, name + ".fbx"), use_selection=True,
        object_types={"EMPTY", "MESH"}, apply_scale_options="FBX_SCALE_ALL",
        axis_forward="-Z", axis_up="Y", add_leaf_bones=False,
        bake_anim=True, bake_anim_use_all_actions=False, bake_anim_use_nla_strips=False,
        bake_anim_simplify_factor=0.2)
    meshes = [o for o in scene.objects if o.type == "MESH"]
    print("BUILT", name, "objects", len(meshes),
          "triangles", sum(len(p.vertices) - 2 for o in meshes for p in o.data.polygons))
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(BLEND_DIR, name + ".blend"), compress=True)
    if PREVIEWS:
        os.makedirs(PREVIEWS, exist_ok=True)
        render(os.path.join(PREVIEWS, name + ".png"))
