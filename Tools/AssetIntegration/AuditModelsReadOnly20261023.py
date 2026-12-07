"""Read-only native mesh audit and contact sheets; never exports source assets.

Run with InvokeGuardedBlender.ps1. Topology counters are diagnostics, not an
artistic PASS: intentional islands/open cloth must be interpreted visually.
"""
import argparse
import hashlib
import json
import math
import sys
from pathlib import Path

import bmesh
import bpy
from mathutils import Matrix, Vector

args = argparse.ArgumentParser()
args.add_argument('--repo', required=True)
args.add_argument('--out', required=True)
args.add_argument('--small', action='store_true')
args.add_argument('--hero-only', action='store_true')
cfg = args.parse_args(sys.argv[sys.argv.index('--') + 1:])
repo, out = Path(cfg.repo).resolve(), Path(cfg.out).resolve()
if out.exists():
    raise RuntimeError('New audit directory required')
out.mkdir(parents=True)
rows, display = [], {'Weapons': [], 'World': [], 'Creatures': []}


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def stats(obj):
    mesh = obj.data
    mesh.calc_loop_triangles()
    bm = bmesh.new()
    bm.from_mesh(mesh)
    bounds = [Vector(p) for p in obj.bound_box]
    diagonal = (bounds[6] - bounds[0]).length
    bmesh.ops.remove_doubles(bm, verts=list(bm.verts), dist=max(1e-8, diagonal * 1e-6))
    bm.verts.ensure_lookup_table()
    unseen = set(bm.verts)
    islands = []
    while unseen:
        seed = unseen.pop()
        stack, count = [seed], 0
        while stack:
            v = stack.pop()
            count += 1
            for edge in v.link_edges:
                other = edge.other_vert(v)
                if other in unseen:
                    unseen.remove(other)
                    stack.append(other)
        islands.append(count)
    data = {
        'name': obj.name, 'vertices': len(mesh.vertices),
        'triangles': len(mesh.loop_triangles), 'uvLayers': len(mesh.uv_layers),
        'nonFiniteVertices': sum(not all(math.isfinite(c) for c in v.co) for v in mesh.vertices),
        'zeroAreaTriangles': sum(t.area <= max(1e-16, diagonal * diagonal * 1e-14) for t in mesh.loop_triangles),
        'weldedIslands': len(islands), 'smallIslandsUnder8Vertices': sum(n < 8 for n in islands),
        'weldedBoundaryEdges': sum(e.is_boundary for e in bm.edges),
        'weldedEdgesOver2Faces': sum(len(e.link_faces) > 2 for e in bm.edges),
        'islandSizesLargest': sorted(islands, reverse=True)[:10],
    }
    bm.free()
    rig = obj.find_armature()
    if rig:
        bone_ids = {g.index for g in obj.vertex_groups if g.name in rig.data.bones}
        weights = [[g.weight for g in v.groups if g.group in bone_ids and g.weight > 1e-7] for v in mesh.vertices]
        data['weights'] = {
            'bones': len(rig.data.bones), 'unweighted': sum(not w for w in weights),
            'maxInfluences': max(map(len, weights), default=0),
            'maxSumError': max((abs(sum(w) - 1) for w in weights), default=0),
        }
    return data


if cfg.hero_only:
    sources = repo.parent / 'AssetSources' / 'Meshy-v0.121.0'
    paths = [p for p in (sources / 'Raw').rglob('*.fbx') if 'texture' in p.parent.name]
    paths += list((sources / 'Rigs-r01').rglob('*.fbx'))
    paths += [Path(part['fbx']) for part in json.loads((sources / 'Prepared/HeroSet-r05/Pieces-r11/prepared.json').read_text())['parts']]
    for path in paths:
        bpy.ops.wm.read_factory_settings(use_empty=True)
        digest = sha(path)
        bpy.ops.import_scene.fbx(filepath=str(path), use_image_search=False)
        rigs = [o for o in bpy.context.scene.objects if o.type == 'ARMATURE']
        row = {'path': str(path), 'sha256Before': digest,
               'meshes': [stats(o) for o in bpy.context.scene.objects if o.type == 'MESH'],
               'rigs': [{'name': r.name, 'bones': len(r.data.bones),
                         'zeroLengthBones': sum(b.length < 1e-7 for b in r.data.bones),
                         'names': [b.name for b in r.data.bones]} for r in rigs],
               'shapeKeys': {o.name: list(o.data.shape_keys.key_blocks.keys()) if o.data.shape_keys else []
                             for o in bpy.context.scene.objects if o.type == 'MESH'}}
        row['sha256After'] = sha(path)
        rows.append(row)
        (out / 'hero-inventory.json').write_text(json.dumps(rows, indent=2), encoding='utf-8')
        print('HERO_AUDIT', path.parent.name, flush=True)

for manifest in ([] if cfg.hero_only else sorted((repo / 'Vendor').glob('*/*/manifest.json'))):
    path = manifest.parent / 'model.glb'
    if not path.exists():
        continue
    bpy.ops.wm.read_factory_settings(use_empty=True)
    digest = sha(path)
    bpy.ops.import_scene.gltf(filepath=str(path))
    widgets = {b.custom_shape for r in bpy.context.scene.objects if r.type == 'ARMATURE'
               for b in r.pose.bones if b.custom_shape}
    meshes = [o for o in bpy.context.scene.objects if o.type == 'MESH' and o not in widgets]
    row = {'package': manifest.parent.parent.name, 'asset': manifest.parent.name,
           'path': str(path), 'sha256Before': digest, 'meshes': [stats(o) for o in meshes]}
    row['sha256After'] = sha(path)
    rows.append(row)
    if not (row['package'] == 'MeshyEnvironmentV103' and row['asset'] == 'TreeEvergreen'):
        category = 'Creatures' if any(o.find_armature() for o in meshes) else (
            'Weapons' if manifest.parent.name in {
                'Sword', 'Dagger', 'Axe', 'Spear', 'Hammer', 'Staff', 'ShortSword',
                'LongSword', 'Musket', 'Crossbow', 'Mace', 'Wand', 'Chakram', 'Grimoire',
                'Shield', 'Katana', 'Wakizashi', 'Pistol', 'Jian', 'Dao', 'Nodachi',
                'Rapier', 'Scimitar', 'Falcata'} else 'World')
        display[category].append({'asset': row['asset'], 'path': str(path)})
    (out / 'inventory.json').write_text(json.dumps(rows, indent=2), encoding='utf-8')
    print('AUDIT', row['package'], row['asset'], flush=True)


def render_page(category, items, page, angle):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.engine = 'CYCLES'
    scene.cycles.device = 'CPU'
    scene.cycles.samples = 4
    scene.cycles.use_denoising = False
    scene.render.threads_mode = 'FIXED'
    scene.render.threads = 2
    scene.render.resolution_x = 960 if cfg.small else 1280
    scene.render.resolution_y = 720 if cfg.small else 960
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = 'PNG'
    scene.render.image_settings.color_mode = 'RGB'
    scene.view_settings.view_transform = 'Standard'
    scene.world = bpy.data.worlds.new('NeutralReview')
    scene.world.use_nodes = True
    scene.world.node_tree.nodes['Background'].inputs[0].default_value = (.10, .12, .16, 1)
    scene.world.node_tree.nodes['Background'].inputs[1].default_value = .8
    for i, item in enumerate(items):
        existing = set(bpy.data.objects)
        bpy.ops.import_scene.gltf(filepath=item['path'])
        if cfg.small:
            for im in bpy.data.images:
                if max(im.size) > 512:
                    im.scale(512, 512)  # review RAM only; no image is saved/exported
        imported = set(bpy.data.objects) - existing
        level = item.get('lod', 0)
        lod0 = next(o for o in imported if o.type == 'MESH' and o.name.endswith('_LOD' + str(level)))
        graph = bpy.context.evaluated_depsgraph_get()
        snap = bpy.data.meshes.new_from_object(lod0.evaluated_get(graph))
        snap.transform(lod0.matrix_world)
        rot = Matrix.Rotation(math.radians(angle), 4, 'Z') @ Matrix.Rotation(math.radians(10), 4, 'X')
        snap.transform(rot)
        lower = Vector([min(v.co[k] for v in snap.vertices) for k in range(3)])
        upper = Vector([max(v.co[k] for v in snap.vertices) for k in range(3)])
        center = (upper + lower) / 2
        scale = 1.80 / max((upper - lower).x, (upper - lower).z, .001)
        offset = Vector(((i % 4 - 1.5) * 2.5, 0, (1 - i // 4) * 2.45 + .1))
        for v in snap.vertices:
            v.co = (v.co - center) * scale + offset
        for obj in imported:
            bpy.data.objects.remove(obj, do_unlink=True)
        review = bpy.data.objects.new(item['asset'] + '_ReviewOnly', snap)
        scene.collection.objects.link(review)
        label = bpy.data.curves.new('Label', 'FONT')
        label.body = item['asset'] + (' LOD' + str(level) if 'lod' in item else '')
        label.align_x = 'CENTER'
        label.size = .17
        text = bpy.data.objects.new('Label', label)
        scene.collection.objects.link(text)
        text.location = (offset.x, -.9, offset.z - 1.14)
        text.rotation_euler = (math.pi / 2, 0, 0)
    data = bpy.data.lights.new('Key', 'AREA')
    data.energy = 1800
    data.size = 10
    light = bpy.data.objects.new('Key', data)
    scene.collection.objects.link(light)
    light.location = (-4, -6, 7)
    light.rotation_euler = (-light.location).to_track_quat('-Z', 'Y').to_euler()
    data = bpy.data.cameras.new('Review')
    data.type = 'ORTHO'
    data.ortho_scale = 10.1
    camera = bpy.data.objects.new('Review', data)
    scene.collection.objects.link(camera)
    camera.location = (0, -20, 0)
    camera.rotation_euler = (math.pi / 2, 0, 0)
    scene.camera = camera
    scene.render.filepath = str(out / f'{category}-{page}-{angle}.png')
    bpy.ops.render.render(write_still=True)
    print('SHEET', category, page, angle, flush=True)


for category, items in display.items():
    if cfg.small and category == 'Weapons':
        continue
    batch = 4 if cfg.small else 12
    for start in range(0, len(items), batch):
        for angle in (25, 205):
            render_page(category, items[start:start + batch], start // batch + 1, angle)
if cfg.small:
    for start in range(0, len(display['Creatures']), 2):
        items = [dict(item, lod=level) for level in range(3) for item in display['Creatures'][start:start + 2]]
        # Two creatures in adjacent columns, LOD0/1/2 in successive rows.
        arranged = []
        for i in range(0, len(items), 2):
            arranged.extend(items[i:i+2])
            if len(items[i:i+2]) == 2:
                arranged.extend(items[i:i+2])
        render_page('CreatureLODs', arranged, start // 2 + 1, 25)

print('READ_ONLY_AUDIT_COMPLETE', len(rows), 'packages', flush=True)
