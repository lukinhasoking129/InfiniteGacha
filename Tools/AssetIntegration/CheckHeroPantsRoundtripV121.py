"""Native read-only roundtrip check; numerical PASS is not garment acceptance."""
import hashlib
import json
import math
from pathlib import Path
import sys

import bpy
from mathutils.bvhtree import BVHTree

root, output = map(Path, sys.argv[sys.argv.index('--')+1:])
if output.exists():
    raise RuntimeError('New report required')
paths = {
    'body':root/'Rigs-r01/Meshy_AI_Bald_Armored_Sentinel_20261022_animate_ccbfacf2/Meshy_AI_Character_output.fbx',
    'aligned':root/'Prepared/r03/FemalePants/Fit/FemalePants_aligned.fbx',
    'weighted':root/'Prepared/r03/FemalePants/Weighted/FemalePants_Meshy70_Candidate_LOD0.fbx',
}
digests = {key:hashlib.sha256(path.read_bytes()).hexdigest() for key,path in paths.items()}
bpy.ops.wm.read_factory_settings(use_empty=True)
checks = 0
def check(condition, label):
    global checks
    checks += 1
    if not condition:
        raise RuntimeError(label)

def load(path):
    before = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=str(path),use_anim=False,use_image_search=False,colors_type='LINEAR')
    return set(bpy.data.objects)-before

def one(objects, kind):
    selected = [obj for obj in objects if obj.type == kind]
    check(len(selected)==1, 'Ambiguous '+kind)
    return selected[0]

body_objects = load(paths['body'])
source_rig = one(body_objects,'ARMATURE')
aligned_objects = load(paths['aligned'])
aligned = one(aligned_objects,'MESH')
weighted_objects = load(paths['weighted'])
target_rig = one(weighted_objects,'ARMATURE')
weighted = one(weighted_objects,'MESH')
source_rig.data.pose_position = target_rig.data.pose_position = 'REST'
check(len(source_rig.data.bones)==len(target_rig.data.bones)==70,'Bone count drift')
check(set(source_rig.data.bones.keys())==set(target_rig.data.bones.keys()),'Bone name drift')
matrix_errors = {}
for source in source_rig.data.bones:
    target = target_rig.data.bones[source.name]
    check((source.parent.name if source.parent else None)==(target.parent.name if target.parent else None),
          'Parent drift: '+source.name)
    source_world = source_rig.matrix_world @ source.matrix_local
    target_world = target_rig.matrix_world @ target.matrix_local
    error = max(abs(source_world[r][c]-target_world[r][c]) for r in range(4) for c in range(4))
    matrix_errors[source.name] = error
    check(error<=2e-5,'Rest matrix drift: '+source.name+' '+str(error))
check(len(weighted.data.uv_layers)==len(aligned.data.uv_layers)==1,'UV layer drift')
aligned_uvs = sorted(tuple(round(v,6) for v in loop.uv) for loop in aligned.data.uv_layers.active.data)
weighted_uvs = sorted(tuple(round(v,6) for v in loop.uv) for loop in weighted.data.uv_layers.active.data)
check(aligned_uvs==weighted_uvs,'UV loop data drift')
check(len(weighted.data.polygons)==len(aligned.data.polygons),'Polygon count drift')
coords = [aligned.matrix_world @ v.co for v in aligned.data.vertices]
tree = BVHTree.FromPolygons(coords,[tuple(p.vertices) for p in aligned.data.polygons])
distances = [tree.find_nearest(weighted.matrix_world @ v.co)[3] for v in weighted.data.vertices]
check(max(distances)<=2e-5,'Rest geometry drift')
groups = {g.index:g.name for g in weighted.vertex_groups}
max_error, max_influences = 0.,0
for vertex in weighted.data.vertices:
    raw_weights = [(groups[g.group],g.weight) for g in vertex.groups]
    weights = [(name,value) for name,value in raw_weights if value>1e-8]
    check(bool(weights),'Unweighted roundtrip vertex')
    check(all(name in target_rig.data.bones and math.isfinite(value) and value>=0 for name,value in raw_weights),
          'Invalid roundtrip weight')
    check(len(weights)<=4,'Roundtrip influence limit')
    error = abs(sum(value for _,value in weights)-1)
    check(error<=1e-5,'Roundtrip normalization')
    max_error = max(max_error,error)
    max_influences = max(max_influences,len(weights))
check(any(m.type=='ARMATURE' and m.object==target_rig for m in weighted.modifiers),'Binding absent')
for key,path in paths.items():
    check(hashlib.sha256(path.read_bytes()).hexdigest()==digests[key],'Source changed: '+key)
output.parent.mkdir(parents=True,exist_ok=True)
report = {'checks':checks,'result':'PASS numerical roundtrip ONLY','sources':digests,
    'bones':70,'matrixErrors':matrix_errors,'maxWorldRestMatrixElementError':max(matrix_errors.values()),
    'verticesAfterReimport':len(weighted.data.vertices),'maxRestSurfaceDistanceMeters':max(distances),
    'maxInfluences':max_influences,'maxWeightSumError':max_error,
    'visualStatus':'NOT ADMITTED: visible colant/garment intersections in Native-r03. Not production game42, Unity, devices, LOD or approved animation.'}
output.write_text(json.dumps(report,indent=2),encoding='utf-8')
print(json.dumps(report),flush=True)
