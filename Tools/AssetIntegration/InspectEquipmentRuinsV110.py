"""CPU UV-coloured orthographic inspection. Not Unity/GPU/final material evidence."""
import bpy
import json
import struct
import sys
import zlib
from pathlib import Path
import numpy as np
from mathutils import Vector

root, output = map(Path, sys.argv[sys.argv.index('--') + 1:])
if output.exists():
    raise RuntimeError('Never overwrite source shape evidence')
specs = [('ShortSword', '01a13a0b-585a-7042-9534-0c754809b110'),
         ('LongSword', '01a13a0b-f233-71be-89a5-ce7fcb52b959'),
         ('Musket', '01a13a1b-ce2d-7453-9277-de27876706e4'),
         ('RuinsPillar', '01a13a0c-f19a-738c-9084-fa71715693cf')]
width, height, cell = 1600, 720, 400
canvas = np.zeros((height, width, 3), dtype=np.uint8) + 24
rows = []
for column, (name, folder) in enumerate(specs):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(root / 'Raw' / folder / 'Meshy_AI_model.fbx'), use_image_search=False)
    meshes = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    if len(meshes) != 1 or not meshes[0].data.uv_layers:
        raise RuntimeError('Expected inspected single textured mesh')
    obj = meshes[0]
    coords = np.array([tuple(obj.matrix_world @ v.co) for v in obj.data.vertices])
    sizes = np.ptp(coords, axis=0)
    axial, thin = int(np.argmax(sizes)), int(np.argmin(sizes))
    radial = next(i for i in range(3) if i not in (axial, thin))
    color_files = list((root / 'Raw' / folder).glob('*_texture.png'))
    if len(color_files) != 1:
        raise RuntimeError('Ambiguous source base color')
    image = bpy.data.images.load(str(color_files[0]))
    pixels = np.empty(len(image.pixels), dtype=np.float32)
    image.pixels.foreach_get(pixels)
    pixels = pixels.reshape((image.size[1], image.size[0], 4))
    scale = min((height - 80) / sizes[axial], (cell - 40) / sizes[radial])
    projected = np.empty((len(coords), 2))
    projected[:, 0] = cell / 2 + (coords[:, radial] - (coords[:, radial].min() + coords[:, radial].max()) / 2) * scale
    projected[:, 1] = height / 2 - (coords[:, axial] - (coords[:, axial].min() + coords[:, axial].max()) / 2) * scale
    depth = np.full((height, cell), -np.inf)
    uvs = obj.data.uv_layers.active.data
    obj.data.calc_loop_triangles()
    for face in obj.data.loop_triangles:
        ids = list(face.vertices)
        points = projected[ids]
        uv = sum((uvs[i].uv for i in face.loops), Vector((0, 0))) / 3
        color = pixels[int(uv.y * image.size[1]) % image.size[1], int(uv.x * image.size[0]) % image.size[0], :3]
        normal = np.cross(coords[ids[1]] - coords[ids[0]], coords[ids[2]] - coords[ids[0]])
        light = .45 + .55 * abs(normal[thin]) / max(1e-8, np.linalg.norm(normal))
        color = np.clip(color ** (1 / 2.2) * 255 * light, 0, 255).astype(np.uint8)
        a, b, c = points
        denominator = (b[1] - c[1]) * (a[0] - c[0]) + (c[0] - b[0]) * (a[1] - c[1])
        if abs(denominator) < 1e-8:
            continue
        for y in range(max(0, int(np.floor(points[:, 1].min()))), min(height - 1, int(np.ceil(points[:, 1].max()))) + 1):
            xs = np.arange(max(0, int(np.floor(points[:, 0].min()))), min(cell - 1, int(np.ceil(points[:, 0].max()))) + 1)
            p = ((b[1] - c[1]) * (xs - c[0]) + (c[0] - b[0]) * (y - c[1])) / denominator
            q = ((c[1] - a[1]) * (xs - c[0]) + (a[0] - c[0]) * (y - c[1])) / denominator
            r = 1 - p - q
            z = p * coords[ids[0], thin] + q * coords[ids[1], thin] + r * coords[ids[2], thin]
            hit = (p >= 0) & (q >= 0) & (r >= 0) & (z > depth[y, xs])
            canvas[y, column * cell + xs[hit]] = color
            depth[y, xs[hit]] = z[hit]
    # Different coloured headers identify columns without relying on filename artwork.
    canvas[12:20, column * cell + 20:(column + 1) * cell - 20] = [(100, 185, 220), (240, 190, 80), (180, 120, 70), (105, 185, 100)][column]
    rows.append({'name': name, 'column': column + 1, 'sourceFolder': folder, 'axis': axial,
                 'thin': thin, 'radial': radial, 'boundsMin': coords.min(axis=0).tolist(),
                 'boundsMax': coords.max(axis=0).tolist(), 'textureSize': list(image.size)})

def chunk(kind, payload):
    return struct.pack('>I', len(payload)) + kind + payload + struct.pack('>I', zlib.crc32(kind + payload) & 0xffffffff)

raw = b''.join(b'\0' + row.tobytes() for row in canvas)
output.parent.mkdir(parents=True, exist_ok=True)
output.write_bytes(b'\x89PNG\r\n\x1a\n' + chunk(b'IHDR', struct.pack('>IIBBBBB', width, height, 8, 2, 0, 0, 0)) + chunk(b'IDAT', zlib.compress(raw)) + chunk(b'IEND', b''))
output.with_suffix('.json').write_text(json.dumps(rows, indent=2), encoding='utf-8')
print(json.dumps(rows), flush=True)
