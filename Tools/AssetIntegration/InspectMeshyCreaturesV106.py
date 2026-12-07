"""Inspect copied FBXs only; never alter source files or infer animation from a rig."""
import bpy
import hashlib
import json
import sys
from pathlib import Path
from mathutils import Vector

source, destination = map(Path, sys.argv[sys.argv.index('--') + 1:])
if destination.exists():
    raise RuntimeError('Never overwrite an inspection receipt')
rows = []
for path in sorted((source / 'Raw').rglob('*.fbx')):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(path), use_image_search=False)
    meshes = []
    points = []
    for obj in bpy.context.scene.objects:
        if obj.type != 'MESH':
            continue
        mesh = obj.data
        mesh.calc_loop_triangles()
        points.extend(obj.matrix_world @ Vector(c) for c in obj.bound_box)
        influenced = sum(bool(v.groups) for v in mesh.vertices)
        max_influences = max((len(v.groups) for v in mesh.vertices), default=0)
        meshes.append({'name': obj.name, 'vertices': len(mesh.vertices),
            'triangles': len(mesh.loop_triangles), 'uvLayers': len(mesh.uv_layers),
            'materials': [s.material.name if s.material else None for s in obj.material_slots],
            'weightedVertices': influenced, 'maxInfluences': max_influences,
            'vertexGroups': [g.name for g in obj.vertex_groups],
            'armatureModifiers': [m.object.name if m.object else None for m in obj.modifiers if m.type == 'ARMATURE'],
            'matrixWorld': [list(row) for row in obj.matrix_world]})
    armatures = [{'name': o.name, 'bones': [{'name': b.name,
        'parent': b.parent.name if b.parent else None, 'deform': b.use_deform,
        'head': list(b.head_local), 'tail': list(b.tail_local)} for b in o.data.bones]}
        for o in bpy.context.scene.objects if o.type == 'ARMATURE']
    row = {'source': str(path), 'sha256': hashlib.sha256(path.read_bytes()).hexdigest(),
        'meshes': meshes, 'armatures': armatures,
        'actions': [{'name': a.name, 'range': list(a.frame_range),
            'curves': len(a.fcurves)} for a in bpy.data.actions],
        'boundsMin': [min(p[i] for p in points) for i in range(3)] if points else None,
        'boundsMax': [max(p[i] for p in points) for i in range(3)] if points else None,
        'scope': 'Blender FBX import only; no Unity/GPU/animation suitability certification'}
    rows.append(row)
    print('CREATURE_SOURCE=' + json.dumps({'source': str(path), 'meshes': len(meshes),
        'triangles': sum(m['triangles'] for m in meshes),
        'bones': sum(len(a['bones']) for a in armatures), 'actions': len(row['actions']),
        'boundsMin': row['boundsMin'], 'boundsMax': row['boundsMax']}), flush=True)
destination.parent.mkdir(parents=True, exist_ok=True)
destination.write_text(json.dumps(rows, indent=2), encoding='utf-8')
