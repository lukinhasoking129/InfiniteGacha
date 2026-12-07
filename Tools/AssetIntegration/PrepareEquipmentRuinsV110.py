"""Source-preserving static PBR GLBs, measured scale/grips, three LODs. No engine import."""
import bpy
import hashlib
import json
import sys
from pathlib import Path
from mathutils import Vector, Matrix

root, destination = map(Path, sys.argv[sys.argv.index('--') + 1:])
if destination.exists():
    raise RuntimeError('Never overwrite prepared derivatives')
inspection = json.loads((root / 'Inspection/First/fbx-inspection.json').read_text())
inventory = json.loads((root / 'raw-inventory.json').read_text(encoding='utf-8-sig'))
for item in inventory:
    if hashlib.sha256(Path(item['Path']).read_bytes()).hexdigest().upper() != item['SHA256']:
        raise RuntimeError('Authorized source changed')
# Source directions and grip bands reviewed in the CPU shape sheet, not inferred from names.
specs = [('ShortSword', '01a13a0b-585a-7042-9534-0c754809b110', .80, 2, 1, .15),
         ('LongSword', '01a13a0b-f233-71be-89a5-ce7fcb52b959', 1.24, 0, -1, .19),
         ('Musket', '01a13a1b-ce2d-7453-9277-de27876706e4', 1.35, 0, -1, .31),
         ('RuinsPillar', '01a13a0c-f19a-738c-9084-fa71715693cf', 3.20, 2, 1, 0)]
destination.mkdir(parents=True)
receipts = []
for name, folder, length, axis, direction, grip_fraction in specs:
    source_folder = root / 'Raw' / folder
    source = source_folder / 'Meshy_AI_model.fbx'
    digest = hashlib.sha256(source.read_bytes()).hexdigest()
    inspected = next(r for r in inspection if Path(r['source']) == source)
    if digest != inspected['sha256'] or inspected['armatures'] or inspected['actions']:
        raise RuntimeError('Source digest/rig/animation differs from inspected static asset')
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(source), use_image_search=False)
    objects = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    if len(objects) != 1 or not objects[0].data.uv_layers:
        raise RuntimeError('Expected single inspected UV mesh')
    obj = objects[0]
    mesh = obj.data
    source_normals = [Vector(c.vector) for c in mesh.corner_normals]
    world = obj.matrix_world.copy()
    source_direction = Vector(tuple(direction if i == axis else 0 for i in range(3)))
    rotation = source_direction.rotation_difference(Vector((0, 0, 1))).to_matrix().to_4x4()
    oriented = [rotation @ world @ v.co for v in mesh.vertices]
    low, high = min(p.z for p in oriented), max(p.z for p in oriented)
    if high - low < .001:
        raise RuntimeError('Degenerate axial bounds')
    anchor_z = low + (high - low) * grip_fraction
    if name == 'RuinsPillar':
        pivot = Vector(((min(p.x for p in oriented) + max(p.x for p in oriented)) / 2,
                        (min(p.y for p in oriented) + max(p.y for p in oriented)) / 2, low))
    else:
        band = [p for p in oriented if abs(p.z - anchor_z) <= (high - low) * .035]
        if len(band) < 8:
            raise RuntimeError('Insufficient physical grip vertices; inspect manually')
        # Median in the reviewed handle band avoids centering on the wide guard/stock.
        def median(values):
            values = sorted(values)
            return (values[(len(values) - 1) // 2] + values[len(values) // 2]) / 2
        pivot = Vector((median([p.x for p in band]), median([p.y for p in band]), anchor_z))
    factor = length / (high - low)
    transform = Matrix.Scale(factor, 4) @ Matrix.Translation(-pivot) @ rotation @ world
    normal_transform = transform.to_3x3().inverted().transposed()
    mesh.transform(transform)
    mesh.update()
    # Preserve imported split normals in the transformed space, not stale FBX axes.
    if len(source_normals) != len(mesh.loops):
        raise RuntimeError('Split normal roster changed')
    mesh.normals_split_custom_set([tuple((normal_transform @ n).normalized()) for n in source_normals])
    obj.matrix_world = Matrix.Identity(4)
    obj.name = mesh.name = name + '_LOD0'
    mesh.materials.clear()
    material = bpy.data.materials.new(name + '_PBR')
    material.use_nodes = True
    nodes, links = material.node_tree.nodes, material.node_tree.links
    shader = nodes.get('Principled BSDF')
    color_files = list(source_folder.glob('*_texture.png'))
    if len(color_files) != 1:
        raise RuntimeError('Ambiguous base color')
    paths = {'BaseColor': color_files[0], 'Normal': source_folder / 'Meshy_AI_texture_0_normal.png',
             'Metallic': source_folder / 'Meshy_AI_texture_0_metallic.png',
             'Roughness': source_folder / 'Meshy_AI_texture_0_roughness.png'}
    textures = []
    for channel, path in paths.items():
        image = bpy.data.images.load(str(path), check_existing=False)
        if list(image.size) != [2048, 2048]:
            raise RuntimeError('Unexpected source texture dimensions')
        if channel != 'BaseColor':
            image.colorspace_settings.name = 'Non-Color'
        image.name = name + '_' + channel
        node = nodes.new('ShaderNodeTexImage')
        node.image = image
        if channel == 'Normal':
            normal = nodes.new('ShaderNodeNormalMap')
            links.new(node.outputs['Color'], normal.inputs['Color'])
            links.new(normal.outputs['Normal'], shader.inputs['Normal'])
        else:
            socket = {'BaseColor': 'Base Color', 'Metallic': 'Metallic', 'Roughness': 'Roughness'}[channel]
            links.new(node.outputs['Color'], shader.inputs[socket])
        textures.append({'channel': channel, 'source': str(path), 'sha256': hashlib.sha256(path.read_bytes()).hexdigest(), 'size': list(image.size)})
    mesh.materials.append(material)
    for other in list(bpy.context.scene.objects):
        if other != obj:
            bpy.data.objects.remove(other, do_unlink=True)
    mesh.calc_loop_triangles()
    triangles = [len(mesh.loop_triangles)]
    for level, ratio in [(1, .45), (2, .18)]:
        lower = obj.copy()
        lower.data = mesh.copy()
        bpy.context.collection.objects.link(lower)
        lower.name = lower.data.name = name + '_LOD' + str(level)
        bpy.ops.object.select_all(action='DESELECT')
        lower.select_set(True)
        bpy.context.view_layer.objects.active = lower
        modifier = lower.modifiers.new('DistanceLOD', 'DECIMATE')
        modifier.ratio = ratio
        bpy.ops.object.modifier_apply(modifier=modifier.name)
        lower.data.validate(clean_customdata=True)
        lower.data.update()
        lower.data.calc_loop_triangles()
        if not lower.data.uv_layers:
            raise RuntimeError('LOD lost UVs')
        triangles.append(len(lower.data.loop_triangles))
    output_folder = destination / name
    output_folder.mkdir()
    output = output_folder / (name + '.glb')
    bpy.ops.export_scene.gltf(filepath=str(output), export_format='GLB', export_tangents=True,
                              export_animations=False, export_yup=True, export_extras=True)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(output))
    reimported = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    if len(reimported) != 3 or any(o.type == 'ARMATURE' for o in bpy.context.scene.objects):
        raise RuntimeError('GLB reimport does not contain exactly three static LODs')
    row = {'name': name, 'source': str(source), 'sourceSha256': digest, 'output': str(output),
           'sha256': hashlib.sha256(output.read_bytes()).hexdigest(), 'lodTriangles': triangles,
           'lengthMeters': length, 'sourceAxis': axis, 'sourceDirection': direction,
           'gripFraction': grip_fraction, 'orientedSourcePivot': list(pivot), 'uniformScale': factor,
           'category': 'environment' if name == 'RuinsPillar' else 'weapon', 'textures': textures,
           'transformation': 'Original LOD0 topology/UV preserved; split normals rotated, uniform scale, physical grip/base origin, LOD1 .45/LOD2 .18; glTF Y-up.',
           'limitations': 'CPU/source import and GLB reimport only; not Unity, GPU, actual hand fit or mobile certification.'}
    receipts.append(row)
    print('EQUIPMENT_RUINS_PREPARED=' + json.dumps({k: row[k] for k in ['name', 'lodTriangles', 'lengthMeters', 'sha256']}), flush=True)
(destination / 'receipts.json').write_text(json.dumps(receipts, indent=2), encoding='utf-8')
