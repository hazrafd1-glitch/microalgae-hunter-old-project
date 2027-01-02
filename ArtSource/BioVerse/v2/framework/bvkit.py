"""BioVerse creature kit: shared parts, faces, animation, optimisation and export.

Front is -Y, up is +Z. A species module builds parts under a root; moving parts go in groups.
"""
import math
import os
from math import cos, pi, sin

import bpy
from mathutils import Matrix, Vector

FRAMES = 48
V = Vector
MOTIONS = []          # (object, {channel: function(angle) -> value})


def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    MOTIONS.clear()
    scene = bpy.context.scene
    scene.frame_start, scene.frame_end, scene.render.fps = 1, FRAMES + 1, 24   # +1 closes the loop


def mat(name, rgb, rough=0.32, glow=0.0, alpha=1.0, metal=0.0):
    m = bpy.data.materials.get(name)
    if m:
        return m
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    m.diffuse_color = (*rgb, alpha)
    p = m.node_tree.nodes["Principled BSDF"]
    for key, value in (("Base Color", (*rgb, 1)), ("Roughness", rough), ("Alpha", alpha),
                       ("Metallic", metal), ("Coat Weight", 0.25),
                       ("Emission Color", (*rgb, 1)), ("Emission Strength", glow)):
        p.inputs[key].default_value = value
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


def obj_from(name, verts, faces, material, parent, smooth=True):
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata([tuple(v) for v in verts], [], faces)
    mesh.update()
    mesh.materials.append(material)
    for poly in mesh.polygons:
        poly.use_smooth = smooth
    o = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(o)
    o.parent = parent
    return o


def blob(name, loc, scale, material, parent, seg=32, keep=None, shape=None, rot=None):
    """Ellipsoid. shape(d) scales the radius per direction; keep(d) cuts openings."""
    rings = seg // 2
    verts, dirs, faces = [], [], []
    for r in range(rings + 1):
        phi = pi * r / rings
        for s in range(seg):
            th = 2 * pi * s / seg
            d = V((sin(phi) * cos(th), sin(phi) * sin(th), cos(phi)))
            k = shape(d) if shape else 1
            dirs.append(d)
            verts.append(V((d.x * scale[0] * k, d.y * scale[1] * k, d.z * scale[2] * k)))
    for r in range(rings):
        for s in range(seg):
            a, b = r * seg + s, r * seg + (s + 1) % seg
            face = (a, a + seg, b + seg, b)
            if keep is None or all(keep(dirs[i]) for i in face):
                faces.append(face)
    o = obj_from(name, verts, faces, material, parent)
    o.location = loc
    if rot:
        o.rotation_euler = rot
    return o


def tube(name, points, radius, material, parent, radii=None, detail=3):
    curve = bpy.data.curves.new(name, "CURVE")
    curve.dimensions, curve.bevel_depth, curve.bevel_resolution = "3D", radius, detail
    curve.use_fill_caps = True
    spline = curve.splines.new("POLY")
    spline.points.add(len(points) - 1)
    for i, (p, co) in enumerate(zip(spline.points, points)):
        p.co = (*co, 1)
        t = i / (len(points) - 1)
        p.radius = radii(t) if radii else 1
    temp = bpy.data.objects.new(name + "_curve", curve)
    bpy.context.scene.collection.objects.link(temp)
    mesh = bpy.data.meshes.new_from_object(temp.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    bpy.data.objects.remove(temp)
    mesh.materials.clear()
    mesh.materials.append(material)
    for poly in mesh.polygons:
        poly.use_smooth = True
    o = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(o)
    o.parent = parent
    return o


def petal(name, base, direction, normal, length, width, material, parent,
          curl=0.25, cup=0.15, thick=0.035, rim=None, nu=14, nv=8, tip=0.8):
    """A curved, thick leaf: used for ruffs, shields, fins, wings and armour."""
    base, d = V(base), V(direction).normalized()
    n = V(normal)
    n = (n - d * n.dot(d)).normalized()
    side = d.cross(n).normalized()

    def point(u, v, lift):
        w = width * (sin(pi * min(u * 0.93 + 0.04, 1)) ** tip)
        return (base + d * (u * length) + side * (v * w * 0.5)
                + n * (curl * length * u * u + cup * w * v * v + lift * thick * sin(pi * min(u, 0.97)) ))

    verts, faces = [], []
    row = nv + 1
    for layer in (1, 0):
        for i in range(nu + 1):
            for j in range(row):
                verts.append(point(i / nu, j / nv * 2 - 1, layer))
    off = (nu + 1) * row
    for i in range(nu):
        for j in range(nv):
            a = i * row + j
            faces.append((a, a + row, a + row + 1, a + 1))
            faces.append((off + a, off + a + 1, off + a + row + 1, off + a + row))
    o = obj_from(name, verts, faces, material, parent)
    if rim:
        edge = [point(i / nu, -1, 0.5) for i in range(nu + 1)] + [point(i / nu, 1, 0.5) for i in range(nu, -1, -1)]
        tube(name + "_rim", edge, thick * 0.55, rim, parent, detail=1)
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
    """Layered eye. mood tilts the lid (0 = innocent, 0.4 = determined); lower lid_cover = heavier lid."""
    g = group(f"Eye_{name}", root, pos)
    g.rotation_euler = (0, 0, yaw)
    r, g_rgb, b = iris
    sclera = mat(f"BV_EyeDeep_{name[:3]}", (r * 0.04, g_rgb * 0.04, b * 0.07), 0.06)
    ring = mat(f"BV_Iris_{name[:3]}", iris, 0.15, glow=0.75)
    pupil = mat("BV_Pupil", (0.002, 0.004, 0.012), 0.04)
    glint = mat("BV_Glint", (1, 1, 1), 0.1, glow=2.0)
    blob("sclera", (0, 0, 0), (size * 0.82, size * 0.45, size), sclera, g, 24)
    blob("iris", (0, -size * 0.31, -size * 0.1), (size * 0.62, size * 0.2, size * 0.7), ring, g, 24)
    blob("pupil", (0, -size * 0.45, -size * 0.06), (size * 0.36, size * 0.11, size * 0.44), pupil, g, 20)
    blob("glint_big", (-size * 0.24, -size * 0.55, size * 0.3), (size * 0.2,) * 3, glint, g, 12)
    blob("glint_small", (size * 0.22, -size * 0.54, -size * 0.36), (size * 0.09,) * 3, glint, g, 10)
    blob("lid", (0, 0, 0), (size * 0.9, size * 0.62, size * 1.07), lid, g, 24,
         keep=lambda d: d.z > lid_cover - 0.12 - side * d.x * mood)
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


def merge(root):
    """One mesh per (group, material) so that mobile draw calls stay low."""
    bpy.context.view_layer.update()
    buckets = {}
    for o in list(bpy.context.scene.objects):
        if o.type == "MESH":
            buckets.setdefault((o.parent, o.data.materials[0]), []).append(o)
    for (parent, material), objs in buckets.items():
        verts, faces, smooth = [], [], []
        for o in objs:
            m, start = o.matrix_basis, len(verts)
            verts += [m @ v.co for v in o.data.vertices]
            faces += [tuple(start + i for i in p.vertices) for p in o.data.polygons]
            smooth += [p.use_smooth for p in o.data.polygons]
        for o in objs:
            bpy.data.objects.remove(o)
        joined = obj_from(f"{parent.name}_{material.name}", verts, faces, material, parent)
        for poly, s in zip(joined.data.polygons, smooth):
            poly.use_smooth = s


def travelling_wave(amp, k, height_of_head):
    """Three positive-weight shape keys give a seamless wave; strongest at the tail, calm at the head."""
    bpy.context.view_layer.update()
    meshes = [o for o in bpy.context.scene.objects if o.type == "MESH"]
    for o in meshes:
        world = o.matrix_world
        inverse = world.to_3x3().inverted()
        o.shape_key_add(name="Basis", from_mix=False)
        for n in range(3):
            key = o.shape_key_add(name=f"Wave{n}", from_mix=False)
            for i, v in enumerate(o.data.vertices):
                z = (world @ v.co).z
                weight = max(0.15, min(1.0, (height_of_head - z) / max(height_of_head, 0.1)))
                key.data[i].co = v.co + inverse @ V((amp * weight * sin(k * z + n * 2 * pi / 3), 0, 0))
        motion(o.data.shape_keys, **{
            f'key_blocks["Wave{n}"].value': (lambda a, n=n: (1 + cos(a - n * 2 * pi / 3)) / 3) for n in range(3)})


def bake():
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


def export(folder, name):
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.export_scene.fbx(
        filepath=os.path.join(folder, name + ".fbx"), use_selection=True,
        object_types={"EMPTY", "MESH"}, apply_scale_options="FBX_SCALE_ALL",
        axis_forward="-Z", axis_up="Y", add_leaf_bones=False,
        bake_anim=True, bake_anim_use_all_actions=False, bake_anim_use_nla_strips=False,
        bake_anim_simplify_factor=0.3)


def stats():
    meshes = [o for o in bpy.context.scene.objects if o.type == "MESH"]
    return len(meshes), sum(len(p.vertices) - 2 for o in meshes for p in o.data.polygons)


def render(path, tint):
    scene = bpy.context.scene
    bpy.context.view_layer.update()
    pts = [o.matrix_world @ V(c) for o in scene.objects if o.type == "MESH" for c in o.bound_box]
    low = V([min(p[i] for p in pts) for i in range(3)])
    high = V([max(p[i] for p in pts) for i in range(3)])
    centre, size = (low + high) / 2, max(high.x - low.x, high.z - low.z, 0.5)
    world = bpy.data.worlds.new("studio")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs["Color"].default_value = (*tint, 1)
    scene.world = world
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam"))
    cam.data.lens = 80
    scene.collection.objects.link(cam)
    direction = V((0.28, -1, 0.16)).normalized()
    cam.location = centre + direction * (size * 2.6 + (high.y - low.y) * 0.5)
    cam.rotation_euler = (-direction).to_track_quat("-Z", "Y").to_euler()
    scene.camera = cam
    for loc, energy, colour, s in (((-3, -4, 4), 230, (1, 0.92, 0.82), 2.5), ((4, -3, 0), 60, (0.7, 0.85, 1), 4),
                                   ((2, 3, 3), 380, (0.35, 0.95, 1), 1.5), ((-3, 2, -1), 160, (0.8, 0.45, 1), 1.5)):
        light = bpy.data.objects.new("light", bpy.data.lights.new("light", "AREA"))
        k = size / 2.4
        light.data.energy, light.data.color, light.data.size = energy * k * k, colour, s * k
        light.location = centre + V(loc) * k
        light.rotation_euler = (-V(loc)).to_track_quat("-Z", "Y").to_euler()
        scene.collection.objects.link(light)
    scene.render.engine = "CYCLES"
    scene.cycles.samples, scene.cycles.transparent_max_bounces = 40, 32
    scene.render.resolution_x = scene.render.resolution_y = 600
    scene.view_settings.view_transform = "Standard"
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
