"""BioVerse creature kit v3: textured parts, faces, idle + attack animation, optimisation, export, review renders."""
import math
import os
from math import cos, pi, sin

import bpy
from mathutils import Vector

import bvtex

FRAMES, ATTACK_FRAMES = 48, 36
V = Vector
MOTIONS, ATTACKS = [], []
TEXTURE_DIR = "/tmp/bv_textures"
# material name fragment -> surface pattern
SKINS = (("BV_Chl_Body", "cells"), ("BV_Chl_Cup", "cells"), ("BV_Chl_Armour", "cells"), ("BV_Chl_Wall", "veins"),
         ("BV_Art_Body", "filament"), ("BV_Art_Indigo", "filament"), ("BV_Art_Head", "filament"), ("BV_Art_Fin", "veins"),
         ("BV_Hae_Crimson", "cyst"), ("BV_Hae_Green", "cells"), ("BV_Hae_Armour", "filigree"), ("BV_Hae_Flame", "veins"),
         ("BV_Hae_Gold", "filigree"))


def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    MOTIONS.clear()
    ATTACKS.clear()
    scene = bpy.context.scene
    scene.frame_start, scene.frame_end, scene.render.fps = 1, FRAMES + 1, 24


def _image(path, data=False):
    img = bpy.data.images.load(path, check_existing=True)
    if data:
        img.colorspace_settings.name = "Non-Color"
    return img


def mat(name, rgb, rough=0.32, glow=0.0, alpha=1.0, metal=0.0):
    m = bpy.data.materials.get(name)
    if m:
        return m
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    m.diffuse_color = (*rgb, alpha)
    nodes, links = m.node_tree.nodes, m.node_tree.links
    p = nodes["Principled BSDF"]
    for key, value in (("Base Color", (*rgb, 1)), ("Roughness", rough), ("Alpha", alpha), ("Metallic", metal),
                       ("Coat Weight", 0.6), ("Coat Roughness", 0.08),
                       ("Emission Color", (*rgb, 1)), ("Emission Strength", glow)):
        p.inputs[key].default_value = value
    kind = next((k for fragment, k in SKINS if name.startswith(fragment)), None)
    if name.startswith("BV_Iris"):
        tex = nodes.new("ShaderNodeTexImage")
        tex.image = _image(bvtex.iris(TEXTURE_DIR, name, rgb))
        links.new(tex.outputs["Color"], p.inputs["Base Color"])
        links.new(tex.outputs["Color"], p.inputs["Emission Color"])
    elif kind:
        colour, normal, lit = bvtex.make(TEXTURE_DIR, name, kind, rgb)
        tc = nodes.new("ShaderNodeTexImage")
        tc.image = _image(colour)
        links.new(tc.outputs["Color"], p.inputs["Base Color"])
        tn = nodes.new("ShaderNodeTexImage")
        tn.image = _image(normal, data=True)
        nm = nodes.new("ShaderNodeNormalMap")
        nm.inputs["Strength"].default_value = 0.7
        links.new(tn.outputs["Color"], nm.inputs["Color"])
        links.new(nm.outputs["Normal"], p.inputs["Normal"])
        te = nodes.new("ShaderNodeTexImage")
        te.image = _image(lit)
        links.new(te.outputs["Color"], p.inputs["Emission Color"])
        p.inputs["Emission Strength"].default_value = 0.35 + glow
    if alpha < 1:
        m.surface_render_method = "BLENDED"
    return m


def group(name, parent, location=(0, 0, 0)):
    g = bpy.data.objects.new(name, None)
    bpy.context.scene.collection.objects.link(g)
    g.parent, g.location = parent, location
    return g


def motion(obj, **channels):
    MOTIONS.append((obj, channels))


def attack(obj, channel, fn):
    """fn(t) for t in 0..1 gives an offset (location, rotation) or a factor (scale) on the rest pose."""
    ATTACKS.append((obj, channel, fn))


def obj_from(name, verts, faces, material, parent, smooth=True, uvs=None):
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata([tuple(v) for v in verts], [], faces)
    mesh.update()
    mesh.materials.append(material)
    for poly in mesh.polygons:
        poly.use_smooth = smooth
    layer = mesh.uv_layers.new(name="UVMap")
    loop = 0
    for f, face in enumerate(faces):
        for c, i in enumerate(face):
            layer.data[loop].uv = uvs[f][c] if uvs else (verts[i][0], verts[i][2])
            loop += 1
    o = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(o)
    o.parent = parent
    return o


def _grid_faces(rows, cols, uv, keep=None):
    faces, uvs = [], []
    for r in range(rows - 1):
        for c in range(cols - 1):
            ids = (r * cols + c, (r + 1) * cols + c, (r + 1) * cols + c + 1, r * cols + c + 1)
            if keep is None or all(keep(i) for i in ids):
                faces.append(ids)
                uvs.append([uv(i) for i in ids])
    return faces, uvs


def blob(name, loc, scale, material, parent, seg=32, keep=None, shape=None, rot=None, planar=False):
    rings = seg // 2
    verts, dirs, coords = [], [], []
    for r in range(rings + 1):
        phi = pi * r / rings
        for s in range(seg + 1):
            th = 2 * pi * s / seg
            d = V((sin(phi) * cos(th), sin(phi) * sin(th), cos(phi)))
            k = shape(d) if shape else 1
            dirs.append(d)
            verts.append(V((d.x * scale[0] * k, d.y * scale[1] * k, d.z * scale[2] * k)))
            coords.append((d.x * 0.5 + 0.5, d.z * 0.5 + 0.5) if planar else (2 * s / seg, 1 - r / rings))
    faces, uvs = _grid_faces(rings + 1, seg + 1, coords.__getitem__, (lambda i: keep(dirs[i])) if keep else None)
    o = obj_from(name, verts, faces, material, parent, uvs=uvs)
    o.location = loc
    if rot:
        o.rotation_euler = rot
    return o


def loft(name, sections, material, parent, seg=36, ridges=0, depth=0.0):
    """Body of revolution with elliptical sections (z, rx, ry, y_offset); ridges add fluted armour."""
    verts, coords = [], []
    for i, (z, rx, ry, yo) in enumerate(sections):
        for s in range(seg + 1):
            a = 2 * pi * s / seg
            k = 1 + depth * abs(sin(a * ridges / 2)) if ridges else 1
            verts.append(V((cos(a) * rx * k, sin(a) * ry * k + yo, z)))
            coords.append((2 * s / seg, i / (len(sections) - 1) * 1.5))
    faces, uvs = _grid_faces(len(sections), seg + 1, coords.__getitem__)
    faces = [f[::-1] for f in faces]
    uvs = [u[::-1] for u in uvs]
    return obj_from(name, verts, faces, material, parent, uvs=uvs)


def tube(name, points, radius, material, parent, location=(0, 0, 0), radii=None, detail=3):
    pts = [V(p) for p in points]
    seg = {0: 5, 1: 7, 2: 9, 3: 12, 4: 18}[detail]
    length = sum((b - a).length for a, b in zip(pts, pts[1:]))
    verts, coords, normal, run = [], [], None, 0.0
    for i, p in enumerate(pts):
        t = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
        normal = t.orthogonal().normalized() if normal is None else (normal - t * normal.dot(t)).normalized()
        side = t.cross(normal)
        run += (p - pts[i - 1]).length if i else 0
        r = radius * (radii(i / (len(pts) - 1)) if radii else 1)
        for s in range(seg + 1):
            a = 2 * pi * s / seg
            verts.append(p + (normal * cos(a) + side * sin(a)) * r)
            coords.append((s / seg, run / max(2 * pi * radius, 0.25)))
    faces, uvs = _grid_faces(len(pts), seg + 1, coords.__getitem__)
    faces = [f[::-1] for f in faces]
    uvs = [u[::-1] for u in uvs]
    for ring, flip in ((0, False), (len(pts) - 1, True)):
        ids = [ring * (seg + 1) + s for s in range(seg)]
        if flip:
            ids.reverse()
        faces.append(tuple(ids))
        uvs.append([coords[i] for i in ids])
    o = obj_from(name, verts, faces, material, parent, uvs=uvs)
    o.location = location
    return o


def petal(name, base, direction, normal, length, width, material, parent,
          curl=0.25, cup=0.15, thick=0.035, rim=None, nu=14, nv=8, tip=0.8, jag=0.0):
    base, d = V(base), V(direction).normalized()
    n = V(normal)
    n = (n - d * n.dot(d)).normalized()
    side = d.cross(n).normalized()

    def point(u, v, lift):
        w = width * (sin(pi * min(u * 0.93 + 0.04, 1)) ** tip) * (1 - jag * abs(sin(u * 17)) * abs(v) ** 3)
        return (base + d * (u * length) + side * (v * w * 0.5)
                + n * (curl * length * u * u + cup * w * v * v + lift * thick * sin(pi * min(u, 0.97))))

    verts, coords = [], []
    row = nv + 1
    for layer in (1, 0):
        for i in range(nu + 1):
            for j in range(row):
                verts.append(point(i / nu, j / nv * 2 - 1, layer))
                coords.append((i / nu, j / nv))
    off = (nu + 1) * row
    faces, uvs = _grid_faces(nu + 1, row, coords.__getitem__)
    faces += [tuple(off + i for i in f[::-1]) for f in faces]
    uvs += [u[::-1] for u in uvs]
    o = obj_from(name, verts, faces, material, parent, uvs=uvs)
    if rim:
        edge = [point(i / nu, -1, 0.5) for i in range(nu + 1)] + [point(i / nu, 1, 0.5) for i in range(nu, -1, -1)]
        tube(name + "_rim", edge, max(thick * 0.45, 0.018), rim, parent, detail=1)
    return o


def crystal(name, loc, direction, length, radius, material, parent, sides=6):
    d = V(direction).normalized()
    a = d.orthogonal().normalized()
    b = d.cross(a)
    c = V(loc)
    ring = [c + (a * cos(2 * pi * i / sides) + b * sin(2 * pi * i / sides)) * radius for i in range(sides)]
    verts = ring + [c + d * length, c - d * length * 0.35]
    faces = []
    for i in range(sides):
        j = (i + 1) % sides
        faces += [(i, j, sides), (j, i, sides + 1)]
    return obj_from(name, verts, faces, material, parent, smooth=False)


def eye(root, name, pos, size, iris, lid, side, mood=0.0, lid_cover=0.72, yaw=0.0):
    g = group(f"Eye_{name}", root, pos)
    g.rotation_euler = (0, 0, yaw)
    r, gr, b = iris
    sclera = mat(f"BV_EyeDeep_{name[:3]}", (r * 0.05, gr * 0.05, b * 0.08), 0.05)
    ring = mat(f"BV_Iris_{name[:3]}", iris, 0.08, glow=0.55)
    pupil = mat("BV_Pupil", (0.002, 0.004, 0.012), 0.03)
    glint = mat("BV_Glint", (1, 1, 1), 0.1, glow=2.0)
    lash = mat("BV_Lash", (0.004, 0.006, 0.01), 0.35)
    blob("sclera", (0, 0, 0), (size * 0.82, size * 0.45, size), sclera, g, 24)
    blob("iris", (0, -size * 0.31, -size * 0.08), (size * 0.66, size * 0.2, size * 0.75), ring, g, 28, planar=True)
    blob("pupil", (0, -size * 0.46, -size * 0.04), (size * 0.33, size * 0.1, size * 0.43), pupil, g, 20)
    blob("glint_big", (-size * 0.25, -size * 0.57, size * 0.3), (size * 0.21,) * 3, glint, g, 12)
    blob("glint_mid", (size * 0.25, -size * 0.56, -size * 0.34), (size * 0.1,) * 3, glint, g, 10)
    blob("glint_low", (size * 0.04, -size * 0.55, -size * 0.52), (size * 0.05,) * 3, glint, g, 8)
    edge = lid_cover - 0.12
    blob("lid", (0, 0, 0), (size * 0.9, size * 0.62, size * 1.07), lid, g, 32,
         keep=lambda d: d.z > edge - side * d.x * mood)
    line = []
    for i in range(15):
        x = -0.78 + 1.56 * i / 14
        z = min(0.93, edge - side * x * mood + 0.03)
        y = -math.sqrt(max(0.02, 1 - x * x - z * z))
        line.append((x * size * 0.92, y * size * 0.65, z * size * 1.09))
    line.append((line[-1][0] + side * size * 0.17 if side > 0 else line[-1][0], line[-1][1], line[-1][2] + size * 0.12))
    tube("lash", line, size * 0.055, lash, g, detail=1)
    motion(g, scale=lambda a: (1, 1, 0.12 if abs(a - pi * 1.5) < 0.07 else (0.55 if abs(a - pi * 1.5) < 0.2 else 1)))
    return g


def mouth(root, centre, width, material, curve=0.4):
    c = V(centre)
    pts = [c + V((t * width, 0, (t * t - 0.5) * width * curve)) for t in [i / 6 - 1 for i in range(13)]]
    tube("mouth", pts, width * 0.11, material, root, detail=2)


def catmull(points, per=10):
    p = [V(points[0])] + [V(q) for q in points] + [V(points[-1])]
    out = []
    for i in range(1, len(p) - 2):
        for s in range(per):
            t = s / per
            out.append(0.5 * ((2 * p[i]) + (-p[i - 1] + p[i + 1]) * t
                              + (2 * p[i - 1] - 5 * p[i] + 4 * p[i + 1] - p[i + 2]) * t * t
                              + (-p[i - 1] + 3 * p[i] - 3 * p[i + 1] + p[i + 2]) * t ** 3))
    out.append(p[-2])
    return out


def in_fx(o):
    while o:
        if o.name.startswith("FX"):
            return True
        o = o.parent
    return False


def merge(root):
    bpy.context.view_layer.update()
    buckets = {}
    for o in list(bpy.context.scene.objects):
        if o.type == "MESH":
            buckets.setdefault((o.parent, o.data.materials[0]), []).append(o)
    for (parent, material), objs in buckets.items():
        verts, faces, smooth, uvs = [], [], [], []
        for o in objs:
            m, start = o.matrix_basis, len(verts)
            verts += [m @ v.co for v in o.data.vertices]
            layer = o.data.uv_layers.active.data
            for p in o.data.polygons:
                faces.append(tuple(start + i for i in p.vertices))
                uvs.append([tuple(layer[i].uv) for i in p.loop_indices])
                smooth.append(p.use_smooth)
        for o in objs:
            bpy.data.objects.remove(o)
        joined = obj_from(f"{parent.name}_{material.name}", verts, faces, material, parent, uvs=uvs)
        for poly, s in zip(joined.data.polygons, smooth):
            poly.use_smooth = s


def travelling_wave(amp, k, height_of_head):
    bpy.context.view_layer.update()
    for o in [o for o in bpy.context.scene.objects if o.type == "MESH" and not in_fx(o)]:
        world = o.matrix_world
        inverse = world.to_3x3().inverted()
        o.shape_key_add(name="Basis", from_mix=False)
        for n in range(3):
            key = o.shape_key_add(name=f"Wave{n}", from_mix=False)
            for i, v in enumerate(o.data.vertices):
                z = (world @ v.co).z
                weight = max(0.12, min(1.0, (height_of_head - z) / max(height_of_head, 0.1)))
                key.data[i].co = v.co + inverse @ V((amp * weight * sin(k * z + n * 2 * pi / 3), 0, 0))
        motion(o.data.shape_keys, **{
            f'key_blocks["Wave{n}"].value': (lambda a, n=n: (1 + cos(a - n * 2 * pi / 3)) / 3) for n in range(3)})


def bake_idle():
    for target, channels in MOTIONS:
        for frame in range(1, FRAMES + 2, 2):
            a = 2 * pi * (frame - 1) / FRAMES
            for path, fn in channels.items():
                if path.startswith("key_blocks"):
                    block = target.key_blocks[path.split('"')[1]]
                    block.value = fn(a)
                    block.keyframe_insert("value", frame=frame)
                else:
                    setattr(target, path, fn(a))
                    target.keyframe_insert(path, frame=frame)
    bpy.context.scene.frame_set(1)


def bake_attack():
    """Replaces the idle keys with the attack clip (rest pose + offsets)."""
    rest = {}
    bpy.context.scene.frame_set(1)
    for obj, _ in MOTIONS:
        if isinstance(obj, bpy.types.Object):
            obj.animation_data_clear()
    for obj, channels in MOTIONS:
        if not isinstance(obj, bpy.types.Object):
            obj.animation_data_clear()
    for obj, channel, _ in ATTACKS:
        rest.setdefault((obj, channel), V(getattr(obj, channel)))
    bpy.context.scene.frame_end = ATTACK_FRAMES + 1
    for frame in range(1, ATTACK_FRAMES + 2):
        t = (frame - 1) / ATTACK_FRAMES
        values = {}
        for obj, channel, fn in ATTACKS:
            base = values.get((obj, channel), rest[(obj, channel)].copy())
            delta = V(fn(t))
            values[(obj, channel)] = V([a * b for a, b in zip(base, delta)]) if channel == "scale" else base + delta
        for (obj, channel), value in values.items():
            setattr(obj, channel, value)
            obj.keyframe_insert(channel, frame=frame)
    bpy.context.scene.frame_set(1)


def export(path):
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.export_scene.fbx(
        filepath=path, use_selection=True, object_types={"EMPTY", "MESH"}, apply_scale_options="FBX_SCALE_ALL",
        axis_forward="-Z", axis_up="Y", add_leaf_bones=False, path_mode="RELATIVE",
        bake_anim=True, bake_anim_use_all_actions=False, bake_anim_use_nla_strips=False,
        bake_anim_simplify_factor=0.3)


def stats():
    meshes = [o for o in bpy.context.scene.objects if o.type == "MESH"]
    return len(meshes), sum(len(p.vertices) - 2 for o in meshes for p in o.data.polygons)


# ---------------------------------------------------------------- review renders
VIEWS = {"front": (0, -1, 0.04), "side": (1, 0, 0.04), "threequarter": (0.62, -0.78, 0.2)}


def studio():
    scene = bpy.context.scene
    world = bpy.data.worlds.new("studio")
    world.use_nodes = True
    bg = world.node_tree.nodes["Background"]
    bg.inputs["Color"].default_value = (0.06, 0.09, 0.13, 1)
    scene.world = world
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam"))
    cam.data.type = "ORTHO"
    scene.collection.objects.link(cam)
    scene.camera = cam
    for i in range(4):
        light = bpy.data.objects.new(f"light{i}", bpy.data.lights.new(f"light{i}", "AREA"))
        scene.collection.objects.link(light)
    scene.render.engine = "CYCLES"
    scene.cycles.transparent_max_bounces = 32
    scene.render.film_transparent = True
    scene.view_settings.view_transform = "Standard"


def bounds(frames):
    scene, points = bpy.context.scene, []
    for frame in frames:
        scene.frame_set(frame)
        dg = bpy.context.evaluated_depsgraph_get()
        for o in scene.objects:
            if o.type == "MESH":
                e = o.evaluated_get(dg)
                if e.matrix_world.to_scale().length < 0.05:
                    continue
                points += [e.matrix_world @ V(c) for c in e.bound_box]
    return points


def shoot(path, view, points, size=520, samples=28):
    scene = bpy.context.scene
    low = V([min(p[i] for p in points) for i in range(3)])
    high = V([max(p[i] for p in points) for i in range(3)])
    centre = (low + high) / 2
    direction = V(VIEWS[view]).normalized()
    quat = (-direction).to_track_quat("-Z", "Y")
    right, up = quat @ V((1, 0, 0)), quat @ V((0, 1, 0))
    xs = [(p - centre).dot(right) for p in points]
    ys = [(p - centre).dot(up) for p in points]
    centre += right * (max(xs) + min(xs)) / 2 + up * (max(ys) + min(ys)) / 2
    span = max(max(xs) - min(xs), max(ys) - min(ys))
    cam = scene.camera
    cam.data.ortho_scale = span * 1.1
    cam.location = centre + direction * 20
    cam.rotation_euler = quat.to_euler()
    k = span / 2.6
    setups = (((-3, -4, 4), 200, (1, 0.93, 0.84), 2.5), ((4, -3, 0), 60, (0.7, 0.85, 1), 4),
              ((3, 3, 3), 420, (0.35, 0.95, 1), 1.2), ((-4, 2, 0), 260, (0.85, 0.5, 1), 1.2))
    for i, (loc, energy, colour, s) in enumerate(setups):
        light = scene.objects[f"light{i}"]
        # lights follow the camera so that every view is lit the same way
        offset = right * loc[0] - direction * loc[1] + up * loc[2]
        light.data.energy, light.data.color, light.data.size = energy * k * k, colour, s * k
        light.location = centre + offset * k
        light.rotation_euler = (-offset).to_track_quat("-Z", "Y").to_euler()
    scene.cycles.samples = samples
    scene.render.resolution_x = scene.render.resolution_y = size
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
