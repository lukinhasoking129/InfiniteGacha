"""Native derivatives only from admitted, verified canonical packages. No source replacement."""
import bpy
import hashlib
import json
import struct
import sys
from pathlib import Path
import numpy as np
from mathutils import Matrix, Vector

vendor, destination = map(Path, sys.argv[sys.argv.index('--') + 1:])
if destination.exists():
    raise RuntimeError('Never overwrite native derivatives')
destination.mkdir(parents=True)
rows = []
for name in ['Shield','Katana','Wakizashi','Pistol','Jian','Dao','Nodachi','Rapier','Scimitar','Falcata']:
    package = vendor / name
    manifest = json.loads((package / 'manifest.json').read_text())
    for entry in manifest['files']:
        payload = package / entry['path']
        if not payload.resolve().is_relative_to(package.resolve()) or hashlib.sha256(payload.read_bytes()).hexdigest() != entry['sha256']:
            raise RuntimeError('Closed canonical roster changed')
    glb = package / 'model.glb'
    content = glb.read_bytes()
    if content[:4] != b'glTF' or struct.unpack_from('<I', content, 4)[0] != 2:
        raise RuntimeError('Not a canonical GLB2')
    json_length, json_kind = struct.unpack_from('<II', content, 12)
    if json_kind != 0x4e4f534a:
        raise RuntimeError('Unexpected GLB JSON chunk')
    document = json.loads(content[20:20 + json_length])
    binary_start = 20 + json_length + 8
    if len(document['materials']) != 1:
        raise RuntimeError('Unexpected material count')
    material = document['materials'][0]
    asset = destination / name
    asset.mkdir()

    def extract(info, output_name):
        image = document['images'][document['textures'][info['index']]['source']]
        if image['mimeType'] != 'image/png':
            raise RuntimeError('PNG texture contract changed')
        view = document['bufferViews'][image['bufferView']]
        start = binary_start + view.get('byteOffset', 0)
        result = asset / output_name
        result.write_bytes(content[start:start + view['byteLength']])
        return result

    extract(material['pbrMetallicRoughness']['baseColorTexture'], 'BaseColor.png')
    extract(material['normalTexture'], 'Normal.png')
    mr = extract(material['pbrMetallicRoughness']['metallicRoughnessTexture'], 'MetallicRoughness.png')
    bpy.ops.wm.read_factory_settings(use_empty=True)
    image = bpy.data.images.load(str(mr))
    image.colorspace_settings.name = 'Non-Color'
    pixels = np.empty(len(image.pixels), dtype=np.float32)
    image.pixels.foreach_get(pixels)
    rgba = pixels.reshape((-1, 4))
    packed = np.zeros_like(rgba)
    packed[:, 0] = rgba[:, 2]
    packed[:, 3] = 1 - rgba[:, 1]
    result = bpy.data.images.new(name + '_MetallicSmoothness', width=image.size[0], height=image.size[1], alpha=True)
    result.colorspace_settings.name = 'Non-Color'
    result.pixels.foreach_set(packed.ravel())
    result.filepath_raw = str(asset / 'MetallicSmoothness.png')
    result.file_format = 'PNG'
    result.save()
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(glb))
    meshes = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    if len(meshes) != 3 or any(o.type == 'ARMATURE' for o in bpy.context.scene.objects):
        raise RuntimeError('Unexpected LOD/skin contract')
    for obj in meshes:
        if not obj.data.uv_layers:
            raise RuntimeError('Native derivative lost UVs')
        if obj.data.validate(clean_customdata=True):
            raise RuntimeError('Canonical reimport requires geometry repair: ' + obj.name)
        if not np.isfinite(np.array([tuple(v.co) for v in obj.data.vertices])).all():
            raise RuntimeError('Non-finite canonical vertex')
    # Fit reduced copies uniformly around the same grip origin; keep LOD0 intact.
    # Decimation can otherwise move a tip enough to fail the original scale gate.
    lod_fit = {}
    base = next(o for o in meshes if o.name.endswith('_LOD0'))
    ref = np.array([tuple(base.matrix_world @ v.co) for v in base.data.vertices])
    target_length = float(np.ptp(ref[:,2]))
    for obj in meshes:
        if obj == base: continue
        coords = np.array([tuple(obj.matrix_world @ v.co) for v in obj.data.vertices])
        factor = target_length / float(np.ptp(coords[:,2]))
        obj.data.transform(Matrix.Scale(factor,4) @ obj.matrix_world)
        obj.matrix_world = Matrix.Identity(4); obj.data.update()
        lod_fit[obj.name] = {'uniformScale':factor,'origin':'same grip at zero; LOD0 untouched'}
    target = asset / (name + '.fbx')
    # Same tested static metre convention as V104/V107; no skinned rig is exported.
    bpy.ops.export_scene.fbx(filepath=str(target), object_types={'MESH'}, use_mesh_modifiers=False,
        bake_anim=False, add_leaf_bones=False, axis_forward='-Z', axis_up='Y',
        apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL', path_mode='STRIP')
    row = {'name': name, 'packageId': manifest['packageId'],
           'actualLodTriangles': {o.name: sum(len(p.vertices)-2 for p in o.data.polygons) for o in meshes},
           'derivedPropLodFit': lod_fit,
           'canonicalModelSha256': hashlib.sha256(content).hexdigest(),
           'files': {f.name: hashlib.sha256(f.read_bytes()).hexdigest() for f in asset.iterdir() if f.is_file()},
           'metallicMapping': 'canonical B -> R, 1-G -> A, linear',
           'scope': 'Derived bytes only; Unity import/GPU/hand fit not certified'}
    rows.append(row)
    print('EQUIPMENT_NATIVE_DERIVED=' + json.dumps({'name': name, 'packageId': row['packageId']}), flush=True)
(destination / 'derivation-receipts.json').write_text(json.dumps(rows, indent=2), encoding='utf-8')
