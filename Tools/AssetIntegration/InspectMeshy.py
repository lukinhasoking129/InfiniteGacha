"""Read-only source inspection; run in a bounded background Blender process."""
import bpy
import json
import sys
from pathlib import Path
from mathutils import Vector

source, output = map(Path, sys.argv[sys.argv.index('--') + 1:])
if output.exists():
    raise RuntimeError('Inspection receipt already exists')
results = []
for path in sorted(source.rglob('*.fbx')):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(path), use_image_search=False)
    meshes = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    points = [o.matrix_world @ Vector(c) for o in meshes for c in o.bound_box]
    counts = []
    for obj in meshes:
        obj.data.calc_loop_triangles()
        counts.append({'name': obj.name, 'vertices': len(obj.data.vertices),
                       'triangles': len(obj.data.loop_triangles), 'uvLayers': len(obj.data.uv_layers),
                       'materials': [s.material.name if s.material else None for s in obj.material_slots]})
    row = {'source': str(path), 'meshes': counts,
           'min': [min(p[i] for p in points) for i in range(3)],
           'max': [max(p[i] for p in points) for i in range(3)],
           'images': [{'name': im.name, 'size': list(im.size)} for im in bpy.data.images]}
    results.append(row)
    print('MESHY_INSPECT=' + json.dumps(row), flush=True)
output.parent.mkdir(parents=True, exist_ok=True)
output.write_text(json.dumps(results, indent=2), encoding='utf-8')
