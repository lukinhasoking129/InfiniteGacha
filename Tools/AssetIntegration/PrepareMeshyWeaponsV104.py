"""Local export only: original FBX/UV/LOD0 preserved, grip-centred metre GLBs."""
import bpy
import json
import sys
import hashlib
from pathlib import Path
from mathutils import Vector

root, destination = map(Path, sys.argv[sys.argv.index('--') + 1:])
specs = [
    ('Sword', '01a12924-85e5-70a3-8e5e-0f7065136ac9', 1.08, .12),
    ('Dagger', '01a12927-19c6-7437-b533-6f741abb5386', .46, .20),
    ('Axe', '01a12928-0b41-70c6-a3af-63be6710fcea', .96, .14),
    ('Spear', '01a12928-7134-741f-85c6-0e5eb0de7be8', 1.88, .32),
    ('Hammer', '01a12929-8221-71f8-bf92-a2f282cc9204', .98, .16),
    ('Staff', '01a1292a-931a-71cc-87d4-df81e1339ae1', 1.72, .28),
]
if destination.exists():
    raise RuntimeError('Never overwrite a prepared set')
destination.mkdir(parents=True)
receipts = []
for name, folder, length, grip_fraction in specs:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    source = root / folder / 'Meshy_AI_model.fbx'
    bpy.ops.import_scene.fbx(filepath=str(source), use_image_search=False)
    objects = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    if len(objects) != 1 or not objects[0].data.uv_layers:
        raise RuntimeError('Unexpected source mesh/UVs: ' + name)
    obj = objects[0]
    for vertex in obj.data.vertices:
        vertex.co = obj.matrix_world @ vertex.co
    obj.matrix_world.identity()
    minimum = Vector([min(v.co[i] for v in obj.data.vertices) for i in range(3)])
    maximum = Vector([max(v.co[i] for v in obj.data.vertices) for i in range(3)])
    size = maximum - minimum
    axis = max(range(3), key=lambda i: size[i])
    direction = Vector((int(axis == 0), int(axis == 1), int(axis == 2)))
    rotation = direction.rotation_difference(Vector((0, 0, 1)))
    for vertex in obj.data.vertices:
        vertex.co = rotation @ vertex.co
    low = min(v.co.z for v in obj.data.vertices)
    high = max(v.co.z for v in obj.data.vertices)
    # The source exports have different axes. Keep the head on positive Z;
    # record measurements for visual review rather than guessing from filenames.
    widths = []
    for start, end in [(0.12, .35), (.65, .88)]:
        section = [v.co for v in obj.data.vertices if low+(high-low)*start <= v.co.z <= low+(high-low)*end]
        widths.append(max(max(p.x for p in section)-min(p.x for p in section),
                          max(p.y for p in section)-min(p.y for p in section)) if section else 0)
    # Explicitly reviewed in source-shapes.png: sword, axe and spear heads
    # point toward the negative source axis; dagger/hammer/staff toward positive.
    reversed_axis = name in ('Sword', 'Axe', 'Spear')
    if reversed_axis:
        from mathutils import Quaternion
        flip = Quaternion(Vector((0, 1, 0)), 3.141592653589793)
        for vertex in obj.data.vertices:
            vertex.co = flip @ vertex.co
        low, high = -high, -low
    transverse = Vector(((min(v.co.x for v in obj.data.vertices)+max(v.co.x for v in obj.data.vertices))/2,
                         (min(v.co.y for v in obj.data.vertices)+max(v.co.y for v in obj.data.vertices))/2,
                         low+(high-low)*grip_fraction))
    scale = length / (high-low)
    for vertex in obj.data.vertices:
        vertex.co = (vertex.co-transverse)*scale
    obj.name = obj.data.name = name + '_LOD0'
    asset_dir = destination / name
    asset_dir.mkdir()
    obj.data.materials.clear()
    mat = bpy.data.materials.new(name + '_PBR')
    mat.use_nodes = True
    nodes, links = mat.node_tree.nodes, mat.node_tree.links
    shader = nodes.get('Principled BSDF')
    paths = {'BaseColor': next((root/folder).glob('*_texture.png')),
             'Normal': root/folder/'Meshy_AI_texture_0_normal.png',
             'Metallic': root/folder/'Meshy_AI_texture_0_metallic.png',
             'Roughness': root/folder/'Meshy_AI_texture_0_roughness.png'}
    textures = []
    for channel, path in paths.items():
        image = bpy.data.images.load(str(path), check_existing=False)
        if list(image.size) != [2048, 2048]:
            raise RuntimeError('Unexpected 2K source: ' + str(path))
        if channel != 'BaseColor':
            image.colorspace_settings.name = 'Non-Color'
        image.name = name+'_'+channel
        node = nodes.new('ShaderNodeTexImage')
        node.image = image
        if channel == 'Normal':
            normal = nodes.new('ShaderNodeNormalMap')
            links.new(node.outputs['Color'], normal.inputs['Color'])
            links.new(normal.outputs['Normal'], shader.inputs['Normal'])
        else:
            links.new(node.outputs['Color'], shader.inputs[{'BaseColor':'Base Color', 'Metallic':'Metallic', 'Roughness':'Roughness'}[channel]])
        textures.append({'channel':channel, 'sha256':hashlib.sha256(path.read_bytes()).hexdigest(), 'size':list(image.size)})
    obj.data.materials.append(mat)
    for other in list(bpy.context.scene.objects):
        if other != obj:
            bpy.data.objects.remove(other, do_unlink=True)
    obj.data.calc_loop_triangles()
    counts = [len(obj.data.loop_triangles)]
    for level, ratio in [(1, .45), (2, .18)]:
        lower = obj.copy()
        lower.data = obj.data.copy()
        bpy.context.collection.objects.link(lower)
        lower.name = lower.data.name = name+'_LOD'+str(level)
        bpy.context.view_layer.objects.active = lower
        modifier = lower.modifiers.new('DistanceLOD', 'DECIMATE')
        modifier.ratio = ratio
        bpy.ops.object.modifier_apply(modifier=modifier.name)
        lower.data.validate(clean_customdata=True)
        lower.data.update()
        if not lower.data.uv_layers:
            raise RuntimeError('LOD UV lost')
        lower.data.calc_loop_triangles()
        counts.append(len(lower.data.loop_triangles))
    output = asset_dir/(name+'.glb')
    bpy.ops.export_scene.gltf(filepath=str(output), export_format='GLB', export_tangents=True,
                              export_animations=False, export_yup=True, export_extras=True)
    row = {'name':name, 'sourceSha256':hashlib.sha256(source.read_bytes()).hexdigest(),
           'sourceAxis':axis, 'reversedAxis':reversed_axis, 'sectionWidths':widths,
           'lengthMeters':length, 'gripFraction':grip_fraction, 'lodTriangles':counts,
           'textures':textures, 'sha256':hashlib.sha256(output.read_bytes()).hexdigest()}
    receipts.append(row)
    print('WEAPON_PREPARED='+json.dumps(row), flush=True)
(destination/'receipts.json').write_text(json.dumps(receipts, indent=2), encoding='utf-8')
