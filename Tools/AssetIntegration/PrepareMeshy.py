"""Produce canonical, base-pivoted metre-scale GLBs from user-supplied FBXs.

Sources are never overwritten. No provider calls or regenerated UVs. Original
LOD0 geometry is preserved; decimation is only used for lower LOD derivatives.
"""
import bpy
import json
import sys
import hashlib
from pathlib import Path
from mathutils import Vector

root, destination = map(Path, sys.argv[sys.argv.index('--') + 1:])
specs = [
    ('Wall', '01a1278f-b4ca-7400-8be9-c15143f41d1c', 1.35),
    ('TreeBroadleaf', '01a1278f-e3d1-71e9-a63c-007f49ee61fc', 3.2),
    ('TreeEvergreen', '01a12790-0980-71b8-b18f-97d12922b741', 3.4),
    ('Rocks', '01a12790-290e-7420-8f0f-e6d63b613426', .7),
    ('Well', '01a12790-44bd-767f-8d2e-1f2299518ad5', 2.3),
]
if destination.exists():
    raise RuntimeError('Prepared destination exists; do not overwrite')
destination.mkdir(parents=True)
receipts = []
for name, folder, height in specs:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    source = root / folder / 'Meshy_AI_model.fbx'
    bpy.ops.import_scene.fbx(filepath=str(source), use_image_search=False)
    objects = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    if len(objects) != 1 or not objects[0].data.uv_layers:
        raise RuntimeError('Unexpected topology/UVs: ' + name)
    obj = objects[0]
    # Convert vertices to world coordinates before standardising the pivot.
    for vertex in obj.data.vertices:
        vertex.co = obj.matrix_world @ vertex.co
    obj.matrix_world.identity()
    bounds = [Vector(c) for c in obj.bound_box]
    # Recompute from vertices; bound_box can be stale before depsgraph update.
    minimum = Vector([min(v.co[i] for v in obj.data.vertices) for i in range(3)])
    maximum = Vector([max(v.co[i] for v in obj.data.vertices) for i in range(3)])
    size = maximum - minimum
    pivot = Vector(((minimum.x + maximum.x) / 2, (minimum.y + maximum.y) / 2, minimum.z))
    factor = height / size.z
    for vertex in obj.data.vertices:
        vertex.co = (vertex.co - pivot) * factor
    obj.name = obj.data.name = name + '_LOD0'
    asset_dir = destination / name
    asset_dir.mkdir()
    obj.data.materials.clear()
    mat = bpy.data.materials.new(name + '_PBR')
    mat.use_nodes = True
    nodes, links = mat.node_tree.nodes, mat.node_tree.links
    shader = nodes.get('Principled BSDF')
    paths = {
        'BaseColor': next((root / folder).glob('*_texture.png')),
        'Normal': root / folder / 'Meshy_AI_texture_0_normal.png',
        'Metallic': root / folder / 'Meshy_AI_texture_0_metallic.png',
        'Roughness': root / folder / 'Meshy_AI_texture_0_roughness.png',
    }
    texture_receipts = []
    for channel, path in paths.items():
        image = bpy.data.images.load(str(path), check_existing=False)
        original_size = list(image.size)
        if channel != 'BaseColor':
            image.colorspace_settings.name = 'Non-Color'
        image.scale(2048, 2048)
        image.name = name + '_' + channel
        image.filepath_raw = str(asset_dir / (channel + '.png'))
        image.file_format = 'PNG'
        image.save()
        node = nodes.new('ShaderNodeTexImage')
        node.image = image
        if channel == 'Normal':
            normal = nodes.new('ShaderNodeNormalMap')
            links.new(node.outputs['Color'], normal.inputs['Color'])
            links.new(normal.outputs['Normal'], shader.inputs['Normal'])
        else:
            links.new(node.outputs['Color'], shader.inputs[{'BaseColor': 'Base Color', 'Roughness': 'Roughness', 'Metallic': 'Metallic'}[channel]])
        texture_receipts.append({'channel': channel, 'source': str(path), 'sourceSize': original_size,
                                 'sha256': hashlib.sha256(path.read_bytes()).hexdigest(), 'outputSize': [2048, 2048]})
    obj.data.materials.append(mat)
    for other in list(bpy.context.scene.objects):
        if other != obj:
            bpy.data.objects.remove(other, do_unlink=True)
    obj.data.calc_loop_triangles()
    original_triangles = len(obj.data.loop_triangles)
    lods = [obj]
    for level, ratio in [(1, .45), (2, .18)]:
        lower = obj.copy()
        lower.data = obj.data.copy()
        bpy.context.collection.objects.link(lower)
        lower.name = lower.data.name = name + '_LOD' + str(level)
        bpy.context.view_layer.objects.active = lower
        modifier = lower.modifiers.new('DistanceLOD', 'DECIMATE')
        modifier.ratio = ratio
        bpy.ops.object.modifier_apply(modifier=modifier.name)
        # FBX custom split-normal layers become stale after decimation in Blender4.4.
        # Validate the derivative, retaining its UVs; never touch source/LOD0.
        lower.data.validate(clean_customdata=True)
        lower.data.update()
        if not lower.data.uv_layers:
            raise RuntimeError('LOD lost its existing UVs')
        lods.append(lower)
    # All three LODs share materials/textures; no overlap is rendered at runtime.
    output = asset_dir / (name + '.glb')
    bpy.ops.export_scene.gltf(filepath=str(output), export_format='GLB', export_tangents=True,
                              export_animations=False, export_yup=True, export_extras=True)
    counts = []
    for item in lods:
        item.data.calc_loop_triangles()
        counts.append(len(item.data.loop_triangles))
    receipt = {'name': name, 'source': str(source), 'sourceSha256': hashlib.sha256(source.read_bytes()).hexdigest(),
               'originalTriangles': original_triangles, 'lodTriangles': counts, 'heightMeters': height,
               'textures': texture_receipts, 'output': str(output), 'outputSha256': hashlib.sha256(output.read_bytes()).hexdigest()}
    receipts.append(receipt)
    print('MESHY_PREPARED=' + json.dumps(receipt), flush=True)
(destination / 'receipts.json').write_text(json.dumps(receipts, indent=2), encoding='utf-8')
