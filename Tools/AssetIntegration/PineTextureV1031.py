"""Texture-only canonical revision. Run with bounded local Blender, no mesh export.

prepare: ZIP old-FBX old-package new-staging
derive: verified-new-package new-native-texture-directory
Source files, UVs, LODs and all non-image GLB bufferView bytes are preserved.
"""
import hashlib
import json
import shutil
import struct
import sys
import zipfile
from pathlib import Path
import bpy
import numpy as np
from io_scene_fbx import parse_fbx


def digest(data):
    return hashlib.sha256(data).hexdigest()


def verify_package(package):
    manifest = json.loads((package / 'manifest.json').read_text(encoding='utf-8'))
    for row in manifest['files']:
        target = (package / row['path']).resolve()
        if not target.is_relative_to(package.resolve()) or digest(target.read_bytes()) != row['sha256']:
            raise RuntimeError('Canonical package integrity error: ' + row['path'])
    if manifest['license'] != 'LicenseRef-Meshy-Pro':
        raise RuntimeError('Unexpected license')
    return manifest


def glb_read(data):
    magic, version, length = struct.unpack_from('<III', data)
    if magic != 0x46546c67 or version != 2 or length != len(data):
        raise RuntimeError('Invalid GLB')
    size, kind = struct.unpack_from('<II', data, 12)
    if kind != 0x4e4f534a:
        raise RuntimeError('Expected JSON chunk')
    doc = json.loads(data[20:20 + size])
    binary_size, binary_kind = struct.unpack_from('<II', data, 20 + size)
    if binary_kind != 0x004e4942:
        raise RuntimeError('Expected BIN chunk')
    return doc, data[28 + size:28 + size + binary_size]


def geometry(path):
    root, version = parse_fbx.parse(str(path))
    objects = next(e for e in root.elems if e.id == b'Objects')
    records = {}
    watched = {b'Vertices', b'PolygonVertexIndex', b'UV', b'UVIndex', b'Normals',
               b'NormalsIndex', b'MappingInformationType', b'ReferenceInformationType'}

    def visit(elem, prefix):
        key = prefix + '/' + elem.id.decode()
        if elem.id in watched:
            values = [v.tobytes() if hasattr(v, 'tobytes') else str(v).encode() for v in elem.props]
            records[key] = digest(b''.join(values))
        for child in elem.elems:
            visit(child, key)

    for index, elem in enumerate(e for e in objects.elems if e.id == b'Geometry'):
        visit(elem, str(index))
    if not records:
        raise RuntimeError('No source geometry')
    return records


def load_pixels(path):
    image = bpy.data.images.load(str(path), check_existing=False)
    image.colorspace_settings.name = 'Non-Color'
    if list(image.size) != [2048, 2048]:
        raise RuntimeError('Texture budget differs from approved 2K')
    pixels = np.empty(len(image.pixels), dtype=np.float32)
    image.pixels.foreach_get(pixels)
    return pixels.reshape((-1, 4))


def write_pixels(path, pixels):
    image = bpy.data.images.new(path.stem, width=2048, height=2048, alpha=True)
    image.colorspace_settings.name = 'Non-Color'
    image.pixels.foreach_set(pixels.ravel())
    image.filepath_raw = str(path)
    image.file_format = 'PNG'
    image.save()


def image_view(doc, texture_info):
    return doc['images'][doc['textures'][texture_info['index']]['source']]['bufferView']


def prepare(archive, old_fbx, package, staging):
    if staging.exists():
        raise RuntimeError('Do not overwrite staging')
    manifest = verify_package(package)
    source, output = staging / 'Source', staging / 'Prepared'
    source.mkdir(parents=True)
    output.mkdir()
    with zipfile.ZipFile(archive) as zipped:
        for info in zipped.infolist():
            target = (source / info.filename).resolve()
            if not target.is_relative_to(source.resolve()) or info.is_dir() or target.exists():
                raise RuntimeError('Unsafe/unexpected ZIP member')
            if target.suffix not in {'.fbx', '.png'} or info.file_size > 32 * 1024 * 1024:
                raise RuntimeError('Unexpected source bytes')
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_bytes(zipped.read(info))
    new_fbx = next(source.rglob('*.fbx'))
    old_geo, new_geo = geometry(old_fbx), geometry(new_fbx)
    if old_geo != new_geo:
        raise RuntimeError('UV/geometry mismatch: texture-only replacement refused')
    maps = {}
    for channel, ending in [('BaseColor', '_texture.png'), ('Normal', '_normal.png'),
                            ('Metallic', '_metallic.png'), ('Roughness', '_roughness.png')]:
        maps[channel] = next(p for p in source.rglob('*.png') if p.name.endswith(ending))
        # All original channels are already2K, including the supplied normal map.
        if struct.unpack('>II', maps[channel].read_bytes()[16:24]) != (2048, 2048):
            raise RuntimeError('Unexpected PNG dimensions')
    metallic, roughness = load_pixels(maps['Metallic']), load_pixels(maps['Roughness'])
    packed = np.ones_like(metallic)
    packed[:, 1], packed[:, 2] = roughness[:, 0], metallic[:, 0]
    mr = output / 'MetallicRoughness.png'
    write_pixels(mr, packed)
    old_data = (package / 'model.glb').read_bytes()
    doc, binary = glb_read(old_data)
    surface = doc['materials'][0]
    replacements = {
        image_view(doc, surface['pbrMetallicRoughness']['baseColorTexture']): maps['BaseColor'].read_bytes(),
        image_view(doc, surface['normalTexture']): maps['Normal'].read_bytes(),
        image_view(doc, surface['pbrMetallicRoughness']['metallicRoughnessTexture']): mr.read_bytes(),
    }
    rebuilt = bytearray()
    preserved = {}
    for index, view in enumerate(doc['bufferViews']):
        start = view.get('byteOffset', 0)
        original = binary[start:start + view['byteLength']]
        payload = replacements.get(index, original)
        rebuilt.extend(b'\0' * ((-len(rebuilt)) % 4))
        view['byteOffset'], view['byteLength'] = len(rebuilt), len(payload)
        rebuilt.extend(payload)
        if index not in replacements:
            preserved[str(index)] = digest(original)
    doc['buffers'][0]['byteLength'] = len(rebuilt)
    rebuilt.extend(b'\0' * ((-len(rebuilt)) % 4))
    encoded = json.dumps(doc, separators=(',', ':')).encode()
    encoded += b' ' * ((-len(encoded)) % 4)
    total = 12 + 8 + len(encoded) + 8 + len(rebuilt)
    glb = struct.pack('<III', 0x46546c67, 2, total) + struct.pack('<II', len(encoded), 0x4e4f534a) + encoded
    glb += struct.pack('<II', len(rebuilt), 0x004e4942) + rebuilt
    target = output / 'TreeEvergreen.glb'
    target.write_bytes(glb)
    checked, payload = glb_read(glb)
    for index, expected in preserved.items():
        view = checked['bufferViews'][int(index)]
        if digest(payload[view['byteOffset']:view['byteOffset'] + view['byteLength']]) != expected:
            raise RuntimeError('Non-image bytes changed')
    receipt = {'zipSha256': digest(archive.read_bytes()), 'oldPackageId': manifest['packageId'],
               'oldCanonicalSha256': digest(old_data), 'sourceFbxSha256': digest(new_fbx.read_bytes()),
               'sourceGeometryUVNormalsExactMatch': True, 'geometryRecords': old_geo,
               'preservedNonImageBufferViews': preserved, 'outputSha256': digest(glb),
               'textures': {key: {'source': str(p), 'sha256': digest(p.read_bytes())} for key, p in maps.items()},
               'packing': 'glTF R=1/G=roughness/B=metallic/A=1, linear; no mesh export'}
    (output / 'receipt.json').write_text(json.dumps(receipt, indent=2), encoding='utf-8')
    print('PINE_PREPARED=' + json.dumps(receipt), flush=True)


def derive(package, destination):
    if destination.exists():
        raise RuntimeError('Do not overwrite native maps')
    manifest = verify_package(package)
    doc, binary = glb_read((package / 'model.glb').read_bytes())
    mat = doc['materials'][0]
    destination.mkdir(parents=True)
    for name, info in [('BaseColor', mat['pbrMetallicRoughness']['baseColorTexture']),
                       ('Normal', mat['normalTexture']),
                       ('MetallicRoughness', mat['pbrMetallicRoughness']['metallicRoughnessTexture'])]:
        view = doc['bufferViews'][image_view(doc, info)]
        start = view.get('byteOffset', 0)
        (destination / (name + '.png')).write_bytes(binary[start:start + view['byteLength']])
    mr = load_pixels(destination / 'MetallicRoughness.png')
    native = np.zeros_like(mr)
    native[:, 0], native[:, 3] = mr[:, 2], 1 - mr[:, 1]
    write_pixels(destination / 'MetallicSmoothness.png', native)
    receipt = {'packageId': manifest['packageId'], 'canonicalSha256': digest((package / 'model.glb').read_bytes()),
               'packing': 'Unity R=canonical B, A=1-canonical G, linear',
               'files': {p.name: digest(p.read_bytes()) for p in destination.glob('*.png')}}
    (destination / 'derivation-receipt.json').write_text(json.dumps(receipt, indent=2), encoding='utf-8')
    print('PINE_DERIVED=' + json.dumps(receipt), flush=True)


mode, *args = sys.argv[sys.argv.index('--') + 1:]
if mode == 'prepare':
    prepare(*(Path(arg).resolve() for arg in args))
elif mode == 'derive':
    derive(*(Path(arg).resolve() for arg in args))
else:
    raise RuntimeError('Unknown invocation')
