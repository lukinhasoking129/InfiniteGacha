"""Native derivatives from admitted, closed-roster verified canonical packages."""
import bpy
import hashlib
import json
import struct
import sys
from pathlib import Path
import numpy as np

vendor, destination = map(Path,sys.argv[sys.argv.index('--')+1:])
names = ['WolfMount','ForestTree','ForestLog','PlainsGrass','PlainsRocks','MineCrystal','MineCart','MineTower']
if destination.exists():
    raise RuntimeError('Never overwrite prior native derivatives')
destination.mkdir(parents=True)
rows = []
for name in names:
    package = vendor/name
    manifest = json.loads((package/'manifest.json').read_text())
    for item in manifest['files']:
        if hashlib.sha256((package/item['path']).read_bytes()).hexdigest() != item['sha256']:
            raise RuntimeError('Admitted package changed')
    content = (package/'model.glb').read_bytes()
    json_size = struct.unpack_from('<I',content,12)[0]
    document = json.loads(content[20:20+json_size])
    binary_start = 20+json_size+8
    material = document['materials'][0]
    output = destination/name
    output.mkdir()
    def texture(info, filename):
        image = document['images'][document['textures'][info['index']]['source']]
        view = document['bufferViews'][image['bufferView']]
        start = binary_start+view.get('byteOffset',0)
        target = output/filename
        target.write_bytes(content[start:start+view['byteLength']])
        return target
    texture(material['pbrMetallicRoughness']['baseColorTexture'],'BaseColor.png')
    texture(material['normalTexture'],'Normal.png')
    mr = texture(material['pbrMetallicRoughness']['metallicRoughnessTexture'],'MetallicRoughness.png')
    bpy.ops.wm.read_factory_settings(use_empty=True)
    image = bpy.data.images.load(str(mr))
    image.colorspace_settings.name = 'Non-Color'
    pixels = np.empty(len(image.pixels),dtype=np.float32)
    image.pixels.foreach_get(pixels)
    rgba = pixels.reshape((-1,4))
    packed = np.zeros_like(rgba)
    packed[:,0] = rgba[:,2]
    packed[:,3] = 1-rgba[:,1]
    target = bpy.data.images.new(name+'_MetallicSmoothness',width=image.size[0],height=image.size[1],alpha=True)
    target.colorspace_settings.name = 'Non-Color'
    target.pixels.foreach_set(packed.ravel())
    target.filepath_raw = str(output/'MetallicSmoothness.png')
    target.file_format = 'PNG'
    target.save()
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(package/'model.glb'))
    rigs = [o for o in bpy.context.scene.objects if o.type == 'ARMATURE']
    widgets = {b.custom_shape for r in rigs for b in r.pose.bones if b.custom_shape}
    meshes = [o for o in bpy.context.scene.objects if o.type == 'MESH' and o not in widgets]
    if len(meshes) != 3 or len(rigs) != (1 if name == 'WolfMount' else 0):
        raise RuntimeError('Unexpected canonical LOD/skin contract')
    canonical_bones = {document['nodes'][j]['name'] for skin in document.get('skins',[]) for j in skin['joints']}
    actual_bones = {b.name for r in rigs for b in r.data.bones}
    if not canonical_bones.issubset(actual_bones):
        raise RuntimeError('Import discarded canonical joints')
    bpy.ops.object.select_all(action='DESELECT')
    for obj in rigs+meshes:
        obj.select_set(True)
    fbx = output/(name+'.fbx')
    bpy.ops.export_scene.fbx(filepath=str(fbx),use_selection=True,object_types={'MESH','ARMATURE'},
        use_mesh_modifiers=False,bake_anim=False,add_leaf_bones=False,use_armature_deform_only=False,
        axis_forward='-Z',axis_up='Y',apply_unit_scale=True,apply_scale_options='FBX_SCALE_ALL',path_mode='STRIP')
    row = {'name':name,'packageId':manifest['packageId'],'canonicalBones':len(canonical_bones),
           'files':{f.name:hashlib.sha256(f.read_bytes()).hexdigest() for f in output.iterdir() if f.is_file()},
           'textureMapping':'GLB metallic B to Unity R; smoothness 1-G to A; linear',
           'scope':'Native FBX/PBR source derivation, not Unity import/GPU validation; no animation clips'}
    rows.append(row)
    print('BIOME_NATIVE='+json.dumps({'name':name,'canonicalBones':len(canonical_bones)}),flush=True)
(destination/'derivation-receipts.json').write_text(json.dumps(rows,indent=2),encoding='utf-8')
