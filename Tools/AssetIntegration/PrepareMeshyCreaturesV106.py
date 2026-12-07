"""Preserve the supplied skinned reference meshes; add two bounded distance LODs."""
import bpy
import hashlib
import json
import sys
from pathlib import Path

root, destination = map(Path, sys.argv[sys.argv.index('--') + 1:])
specs = [('Goblin', '01a1305c-521b-73df-a8f5-7cbf4c6eb900'),
         ('Werewolf', '01a13060-ef71-7568-9625-df6aec8ed5e9'),
         ('Mantis', '01a13063-6122-76c6-9397-deb597b161a6'),
         ('Beetle', '01a13064-2ac5-73b6-8061-92c3a34bead4'),
         ('Ogre', '01a13067-7f82-70f7-9569-e7519969d2a8'),
         ('Horse', '01a13069-97ae-711b-bdd3-3cb5c08982b8')]
if destination.exists():
    raise RuntimeError('Never overwrite prepared assets')
destination.mkdir(parents=True)
receipts = []
for name, identifier in specs:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    folder = root / 'Raw' / 'Meshy_AI_assets_20261012_223259' / identifier
    source = folder / 'Meshy_AI_Character_output.fbx'
    bpy.ops.import_scene.fbx(filepath=str(source), use_image_search=False)
    meshes = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    rigs = [o for o in bpy.context.scene.objects if o.type == 'ARMATURE']
    if len(meshes) != 1 or len(rigs) != 1:
        raise RuntimeError('Expected one supplied mesh and one rig: ' + name)
    obj, rig = meshes[0], rigs[0]
    if not obj.data.uv_layers or not all(v.groups for v in obj.data.vertices):
        raise RuntimeError('Missing source UV/weights: ' + name)
    original_bones = [b.name for b in rig.data.bones]
    actions = [{'name': a.name, 'range': list(a.frame_range)} for a in bpy.data.actions]
    if any(a['range'][1] > a['range'][0] for a in actions):
        raise RuntimeError('Non-reference animation found; preserve separately before export')
    # Do not invent animation clips. Retain the supplied rest rig and weights.
    rig.animation_data_clear()
    obj.animation_data_clear()
    rig.data.pose_position = 'REST'
    rig.name = name + '_Rig'
    obj.name = obj.data.name = name + '_LOD0'
    obj.data.materials.clear()
    material = bpy.data.materials.new(name + '_PBR')
    material.use_nodes = True
    nodes, links = material.node_tree.nodes, material.node_tree.links
    shader = nodes.get('Principled BSDF')
    textures = []
    for channel, suffix, socket in [('BaseColor', '.png', 'Base Color'),
            ('Normal', '_normal.png', None), ('Metallic', '_metallic.png', 'Metallic'),
            ('Roughness', '_roughness.png', 'Roughness')]:
        path = folder / ('Meshy_AI_texture_0' + suffix)
        image = bpy.data.images.load(str(path), check_existing=False)
        if list(image.size) != [2048, 2048]:
            raise RuntimeError('Unexpected texture dimensions: ' + str(path))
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
            links.new(node.outputs['Color'], shader.inputs[socket])
        textures.append({'channel': channel, 'sha256': hashlib.sha256(path.read_bytes()).hexdigest(), 'size': list(image.size)})
    obj.data.materials.append(material)
    obj.data.calc_loop_triangles()
    counts = [len(obj.data.loop_triangles)]
    for level, ratio in [(1, .45), (2, .18)]:
        lower = obj.copy()
        lower.data = obj.data.copy()
        bpy.context.collection.objects.link(lower)
        lower.name = lower.data.name = name + '_LOD' + str(level)
        # Decimate rest geometry, not an already evaluated deformation.
        lower.modifiers.clear()
        bpy.ops.object.select_all(action='DESELECT')
        lower.select_set(True)
        bpy.context.view_layer.objects.active = lower
        modifier = lower.modifiers.new('DistanceLOD', 'DECIMATE')
        modifier.ratio = ratio
        bpy.ops.object.modifier_apply(modifier=modifier.name)
        bpy.ops.object.vertex_group_limit_total(limit=4)
        bpy.ops.object.vertex_group_normalize_all(lock_active=False)
        armature = lower.modifiers.new('SuppliedRig', 'ARMATURE')
        armature.object = rig
        lower.data.validate(clean_customdata=True)
        lower.data.update()
        if not lower.data.uv_layers or not all(v.groups for v in lower.data.vertices):
            raise RuntimeError('LOD lost UV/weights: ' + name)
        lower.data.calc_loop_triangles()
        counts.append(len(lower.data.loop_triangles))
    asset_dir = destination / name
    asset_dir.mkdir()
    output = asset_dir / (name + '.glb')
    bpy.ops.export_scene.gltf(filepath=str(output), export_format='GLB',
        export_tangents=True, export_animations=False, export_skins=True,
        export_all_influences=False, export_yup=True, export_extras=True)
    # Reimport the actual exported bytes to verify skinned LODs and bone names.
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(output))
    exported_rigs = [o for o in bpy.context.scene.objects if o.type == 'ARMATURE']
    # Blender's importer creates an Icosphere bone-widget mesh. It is not an
    # exported model primitive; exclude only objects referenced as custom shapes.
    bone_widgets = {b.custom_shape for r in exported_rigs for b in r.pose.bones if b.custom_shape}
    exported_meshes = [o for o in bpy.context.scene.objects if o.type == 'MESH' and o not in bone_widgets]
    exported_bones = {b.name for r in exported_rigs for b in r.data.bones}
    if len(exported_meshes) != 3 or not set(original_bones).issubset(exported_bones):
        print('EXPORT_REIMPORT_DIAGNOSTIC=' + json.dumps({'meshes': [o.name for o in exported_meshes],
            'rigs': [r.name for r in exported_rigs], 'bones': sorted(exported_bones),
            'missingBones': sorted(set(original_bones) - exported_bones)}), flush=True)
        raise RuntimeError('Export lost skinned LODs or source bones: ' + name)
    if not all(any(m.type == 'ARMATURE' and m.object for m in o.modifiers) for o in exported_meshes):
        raise RuntimeError('Exported LOD disconnected from skin: ' + name)
    row = {'name': name, 'source': str(source), 'sourceSha256': hashlib.sha256(source.read_bytes()).hexdigest(),
        'output': str(output), 'sha256': hashlib.sha256(output.read_bytes()).hexdigest(),
        'lodTriangles': counts, 'sourceBones': len(original_bones), 'exportedBones': len(exported_bones),
        'sourceActions': actions, 'exportedAnimationClips': 0, 'textures': textures,
        'transformation': 'Source rig/rest geometry/metric orientation preserved; glTF Y-up conversion; LOD1 .45/LOD2 .18, normalized maximum four influences. No paid call.',
        'limitations': 'Generic Bone_### rig; only reference pose supplied. Motion retargeting and engine/GPU validation pending.'}
    receipts.append(row)
    print('CREATURE_PREPARED=' + json.dumps(row), flush=True)
(destination / 'receipts.json').write_text(json.dumps(receipts, indent=2), encoding='utf-8')
