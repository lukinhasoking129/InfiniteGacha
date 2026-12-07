"""Derive Unity FBX/PNG only from verified, admitted canonical packages."""
import bpy
import json
import sys
import struct
import hashlib
from pathlib import Path
import numpy as np

arguments = sys.argv[sys.argv.index('--') + 1:]
weapons = '--weapons-v104' in arguments
arguments = [a for a in arguments if a != '--weapons-v104']
vendor, destination = map(Path, arguments)
if destination.exists():
    raise RuntimeError('Unity derivative destination exists; do not overwrite')
destination.mkdir(parents=True)
receipts = []
names = ['Sword', 'Dagger', 'Axe', 'Spear', 'Hammer', 'Staff'] if weapons else ['Wall', 'TreeBroadleaf', 'TreeEvergreen', 'Rocks', 'Well']
for name in names:
    package = vendor / name
    manifest = json.loads((package / 'manifest.json').read_text())
    for entry in manifest['files']:
        payload = package / entry['path']
        if hashlib.sha256(payload.read_bytes()).hexdigest() != entry['sha256']:
            raise RuntimeError('Package integrity mismatch: ' + str(payload))
    glb = package / 'model.glb'
    content = glb.read_bytes()
    if content[:4] != b'glTF' or struct.unpack_from('<I', content, 4)[0] != 2:
        raise RuntimeError('Not a canonical GLB 2.0: ' + name)
    json_length, kind = struct.unpack_from('<II', content, 12)
    document = json.loads(content[20:20+json_length])
    binary_start = 20 + json_length + 8
    images = document['images']
    textures = document['textures']
    material = document['materials'][0]
    asset = destination / name
    asset.mkdir()
    def extract_texture(info, output_name):
        image = images[textures[info['index']]['source']]
        view = document['bufferViews'][image['bufferView']]
        start = binary_start + view.get('byteOffset', 0)
        result = asset / output_name
        result.write_bytes(content[start:start+view['byteLength']])
        return result
    extract_texture(material['pbrMetallicRoughness']['baseColorTexture'], 'BaseColor.png')
    extract_texture(material['normalTexture'], 'Normal.png')
    mr = extract_texture(material['pbrMetallicRoughness']['metallicRoughnessTexture'], 'MetallicRoughness.png')
    bpy.ops.wm.read_factory_settings(use_empty=True)
    image = bpy.data.images.load(str(mr))
    image.colorspace_settings.name = 'Non-Color'
    pixels = np.empty(len(image.pixels), dtype=np.float32)
    image.pixels.foreach_get(pixels)
    rgba = pixels.reshape((-1, 4))
    packed = np.zeros_like(rgba)
    packed[:, 0] = rgba[:, 2]  # glTF metallic B -> Unity metallic R.
    packed[:, 3] = 1 - rgba[:, 1]  # glTF roughness G -> Unity smoothness A.
    result = bpy.data.images.new(name + '_MetallicSmoothness', width=image.size[0], height=image.size[1], alpha=True)
    result.colorspace_settings.name = 'Non-Color'
    result.pixels.foreach_set(packed.ravel())
    result.filepath_raw = str(asset / 'MetallicSmoothness.png')
    result.file_format = 'PNG'
    result.save()
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(glb))
    meshes = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    if len(meshes) != 3:
        raise RuntimeError('Expected exactly three LODs: ' + name)
    for obj in meshes:
        obj.data.validate(clean_customdata=True)
        if not obj.data.uv_layers:
            raise RuntimeError('UVs lost in derivative')
    # FBX metre convention; Unity importer explicitly disables implicit unit scaling.
    target = asset / (name + '.fbx')
    bpy.ops.export_scene.fbx(filepath=str(target), object_types={'MESH'}, use_mesh_modifiers=False,
                              bake_anim=False, add_leaf_bones=False, axis_forward='-Z', axis_up='Y',
                              apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL', path_mode='STRIP')
    row = {'name': name, 'packageId': manifest['packageId'], 'canonicalModelSha256': hashlib.sha256(content).hexdigest(),
           'fbxSha256': hashlib.sha256(target.read_bytes()).hexdigest(),
           'files': {f.name: hashlib.sha256(f.read_bytes()).hexdigest() for f in asset.iterdir() if f.is_file()},
           'metallicMapping': 'canonical B->R;1-G->A; linear', 'sourceRights': 'LicenseRef-Meshy-Pro user attestation'}
    receipts.append(row)
    print('UNITY_DERIVED=' + json.dumps(row), flush=True)
(destination / 'derivation-receipts.json').write_text(json.dumps(receipts, indent=2), encoding='utf-8')
