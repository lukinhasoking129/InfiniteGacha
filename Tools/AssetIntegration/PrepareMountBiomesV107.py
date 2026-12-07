"""Derive eight source-preserving GLBs after the recorded FBX inspection."""
import bpy
import hashlib
import json
import sys
from pathlib import Path
from mathutils import Vector

root, destination = map(Path, sys.argv[sys.argv.index('--') + 1:])
specs = json.loads((root / 'asset-specs.json').read_text(encoding='utf-8-sig'))
inspection = json.loads((root / 'Inspection/First/fbx-inspection.json').read_text())
heights = {'WolfMount': 1.7, 'ForestTree': 3.5, 'ForestLog': .48,
           'PlainsGrass': .4, 'PlainsRocks': .9, 'MineCrystal': 1.25,
           'MineCart': .85, 'MineTower': 3.4}
if destination.exists():
    raise RuntimeError('Never overwrite prepared models or prior evidence')
destination.mkdir(parents=True)
receipts = []
for spec in specs:
    name = spec['Name']
    source = Path(spec['SourceModel'])
    digest = hashlib.sha256(source.read_bytes()).hexdigest().upper()
    if digest != spec['SourceSHA256']:
        raise RuntimeError('Source changed: ' + name)
    inspected = next(r for r in inspection if Path(r['source']) == source)
    if inspected['sha256'].upper() != digest:
        raise RuntimeError('Inspection does not describe current source: ' + name)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(source), use_image_search=False)
    meshes = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    rigs = [o for o in bpy.context.scene.objects if o.type == 'ARMATURE']
    if len(meshes) != 1 or not meshes[0].data.uv_layers:
        raise RuntimeError('Expected inspected single UV mesh: ' + name)
    obj = meshes[0]
    is_mount = spec['ExpectedRig']
    if len(rigs) != (1 if is_mount else 0):
        raise RuntimeError('Rig contract changed: ' + name)
    actions = [{'name': a.name, 'range': list(a.frame_range)} for a in bpy.data.actions]
    if any(a['range'][1] > a['range'][0] for a in actions):
        raise RuntimeError('Actual animation found: preserve/inventory before export')
    original_bones = [b.name for r in rigs for b in r.data.bones]
    if is_mount:
        if not all(v.groups for v in obj.data.vertices) or len(original_bones) != 51:
            raise RuntimeError('Wolf source skin differs from inspection')
        rigs[0].animation_data_clear()
        rigs[0].data.pose_position = 'REST'
        rigs[0].name = name + '_Rig'
        obj.animation_data_clear()
        # Source is already grounded and 1.7m high. Do not rewrite bind geometry.
        if abs(inspected['boundsMax'][2] - inspected['boundsMin'][2] - heights[name]) > .01:
            raise RuntimeError('Unexpected wolf reference scale')
        factor = 1.0
    else:
        # Static mesh only: preserve topology/UVs, bake transform then base-center pivot.
        for vertex in obj.data.vertices:
            vertex.co = obj.matrix_world @ vertex.co
        obj.matrix_world.identity()
        minimum = Vector([min(v.co[i] for v in obj.data.vertices) for i in range(3)])
        maximum = Vector([max(v.co[i] for v in obj.data.vertices) for i in range(3)])
        if maximum.z - minimum.z < .001:
            raise RuntimeError('Degenerate source height')
        pivot = Vector(((minimum.x + maximum.x)/2, (minimum.y + maximum.y)/2, minimum.z))
        factor = heights[name] / (maximum.z-minimum.z)
        for vertex in obj.data.vertices:
            vertex.co = (vertex.co-pivot)*factor
    obj.name = obj.data.name = name + '_LOD0'
    obj.data.materials.clear()
    material = bpy.data.materials.new(name + '_PBR')
    material.use_nodes = True
    nodes, links = material.node_tree.nodes, material.node_tree.links
    shader = nodes.get('Principled BSDF')
    textures = []
    for channel, path_string in spec['Textures'].items():
        path = Path(path_string)
        image = bpy.data.images.load(str(path), check_existing=False)
        if list(image.size) != [2048,2048]:
            raise RuntimeError('Unexpected source texture dimensions')
        if channel != 'BaseColor':
            image.colorspace_settings.name = 'Non-Color'
        image.name = name + '_' + channel
        node = nodes.new('ShaderNodeTexImage')
        node.image = image
        if channel == 'Normal':
            normal = nodes.new('ShaderNodeNormalMap')
            links.new(node.outputs['Color'],normal.inputs['Color'])
            links.new(normal.outputs['Normal'],shader.inputs['Normal'])
        else:
            socket = {'BaseColor':'Base Color','Metallic':'Metallic','Roughness':'Roughness'}[channel]
            links.new(node.outputs['Color'],shader.inputs[socket])
        textures.append({'channel':channel,'source':str(path),'sha256':hashlib.sha256(path.read_bytes()).hexdigest(),'size':list(image.size)})
    obj.data.materials.append(material)
    obj.data.calc_loop_triangles()
    triangles = [len(obj.data.loop_triangles)]
    for level, ratio in [(1,.45),(2,.18)]:
        lower = obj.copy()
        lower.data = obj.data.copy()
        bpy.context.collection.objects.link(lower)
        lower.name = lower.data.name = name + '_LOD' + str(level)
        lower.modifiers.clear()
        bpy.ops.object.select_all(action='DESELECT')
        lower.select_set(True)
        bpy.context.view_layer.objects.active = lower
        modifier = lower.modifiers.new('DistanceLOD','DECIMATE')
        modifier.ratio = ratio
        bpy.ops.object.modifier_apply(modifier=modifier.name)
        if is_mount:
            bpy.ops.object.vertex_group_limit_total(limit=4)
            bpy.ops.object.vertex_group_normalize_all(lock_active=False)
            skin = lower.modifiers.new('SuppliedRig','ARMATURE')
            skin.object = rigs[0]
        lower.data.validate(clean_customdata=True)
        lower.data.update()
        if not lower.data.uv_layers or (is_mount and not all(v.groups for v in lower.data.vertices)):
            raise RuntimeError('Derivative lost UV/weights')
        lower.data.calc_loop_triangles()
        triangles.append(len(lower.data.loop_triangles))
    asset_dir = destination / name
    asset_dir.mkdir()
    output = asset_dir / (name+'.glb')
    bpy.ops.export_scene.gltf(filepath=str(output),export_format='GLB',export_tangents=True,
        export_animations=False,export_skins=True,export_all_influences=False,export_yup=True,export_extras=True)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(output))
    exported_rigs = [o for o in bpy.context.scene.objects if o.type == 'ARMATURE']
    widgets = {b.custom_shape for r in exported_rigs for b in r.pose.bones if b.custom_shape}
    exported_meshes = [o for o in bpy.context.scene.objects if o.type == 'MESH' and o not in widgets]
    if len(exported_meshes) != 3 or len(exported_rigs) != (1 if is_mount else 0):
        raise RuntimeError('GLB reimport lost LOD/rig contract')
    exported_bones = {b.name for r in exported_rigs for b in r.data.bones}
    if not set(original_bones).issubset(exported_bones):
        raise RuntimeError('Wolf GLB lost source bones')
    if is_mount and not all(any(m.type == 'ARMATURE' and m.object for m in o.modifiers) for o in exported_meshes):
        raise RuntimeError('LOD detached from source skin')
    row = {'name':name,'source':str(source),'sourceSha256':digest,'output':str(output),
           'sha256':hashlib.sha256(output.read_bytes()).hexdigest(),'lodTriangles':triangles,
           'heightMeters':heights[name],'uniformScale':factor,'sourceBones':len(original_bones),
           'sourceActions':actions,'exportedAnimationClips':0,'textures':textures,
           'category':spec['Category'],'transformation':'Preserved LOD0 topology/UV; static base pivot/uniform scale; wolf source skin retained; Y-up export; LOD1 .45/LOD2 .18',
           'limitations':'No complete wolf clips. Unity import/rendering and artistic review not certified by this receipt.'}
    receipts.append(row)
    print('BIOME_PREPARED='+json.dumps({k:row[k] for k in ['name','lodTriangles','sourceBones','heightMeters','sha256']}),flush=True)
(destination/'receipts.json').write_text(json.dumps(receipts,indent=2),encoding='utf-8')
