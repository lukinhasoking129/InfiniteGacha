"""Fit-only candidate of the supplied pants to the supplied female rig.

Intermediate Meshy70 donor, NOT production kit42 or an admitted game asset.
Uses source-body geometry to prove front/units; never edits originals/rig/weights.
"""
import hashlib
import json
import math
from pathlib import Path
import sys

import bpy
from mathutils import Matrix, Vector
from mathutils.bvhtree import BVHTree

root, output = map(Path, sys.argv[sys.argv.index('--') + 1:])
root = root.resolve()
if output.exists():
    raise RuntimeError('Use a new candidate output')
paths = {
    'rig': root / 'Rigs-r01/Meshy_AI_Bald_Armored_Sentinel_20261022_animate_ccbfacf2/Meshy_AI_Character_output.fbx',
    'rawBody': root / 'Raw/Meshy_AI_Bald_Armored_Sentinel_20261021_texture_640500d1/Meshy_AI_model.fbx',
    'pants': root / 'Raw/Meshy_AI_Teal_Tactical_Cargo_Pants_20261022_texture_1dac5450/Meshy_AI_model.fbx',
}
digests = {key: hashlib.sha256(path.read_bytes()).hexdigest() for key,path in paths.items()}
output.mkdir(parents=True)
bpy.ops.wm.read_factory_settings(use_empty=True)

def load(path):
    before = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=str(path), use_anim=False, use_image_search=False, colors_type='LINEAR')
    return set(bpy.data.objects)-before

def mesh_one(objects):
    meshes = [o for o in objects if o.type == 'MESH']
    if len(meshes) != 1:
        raise RuntimeError('Ambiguous mesh')
    return meshes[0]

def points(obj):
    return [obj.matrix_world @ vertex.co for vertex in obj.data.vertices]

def bounds(coords):
    low = Vector(tuple(min(c[i] for c in coords) for i in range(3)))
    high = Vector(tuple(max(c[i] for c in coords) for i in range(3)))
    return low, high

rig_objects = load(paths['rig'])
body = mesh_one(rig_objects)
rigs = [o for o in rig_objects if o.type == 'ARMATURE']
if len(rigs) != 1:
    raise RuntimeError('Ambiguous source rig')
rig = rigs[0]
rig.data.pose_position = 'REST'
body_coords = points(body)
body_low, body_high = bounds(body_coords)
tree = BVHTree.FromPolygons(body_coords, [tuple(p.vertices) for p in body.data.polygons], all_triangles=False)
raw_body = mesh_one(load(paths['rawBody']))
raw_coords = points(raw_body)
raw_low, raw_high = bounds(raw_coords)
factor = (body_high.z-body_low.z)/(raw_high.z-raw_low.z)
source_center, target_center = (raw_high+raw_low)*.5, (body_high+body_low)*.5
orientation_checks = []
for degrees in (0,90,180,270):
    rotation = Matrix.Rotation(math.radians(degrees), 3, 'Z')
    coords = [target_center + rotation @ ((p-source_center)*factor) for p in raw_coords]
    distances = sorted(tree.find_nearest(p)[3] for p in coords)
    orientation_checks.append({'degrees': degrees, 'meanDistance': sum(distances)/len(distances),
                               'maxDistance': max(distances), 'p99': distances[int(.99*(len(distances)-1))]})
orientation_checks.sort(key=lambda row: row['meanDistance'])
winner = orientation_checks[0]
(output/'orientation.json').write_text(json.dumps(orientation_checks, indent=2), encoding='utf-8')
if winner['maxDistance'] > .003 or orientation_checks[1]['meanDistance'] < winner['meanDistance']*3:
    raise RuntimeError('Raw body/front correspondence not proven; do not guess pants orientation')
rotation = Matrix.Rotation(math.radians(winner['degrees']), 3, 'Z')
pants = mesh_one(load(paths['pants']))
if pants.vertex_groups or any(m.type == 'ARMATURE' for m in pants.modifiers):
    raise RuntimeError('Expected the explicit unrigged garment')
original_uv = [list(loop.uv) for loop in pants.data.uv_layers.active.data]
raw_pants = points(pants)
low, high = bounds(raw_pants)
source_knee_z = -.035  # explicit fit landmark from source knee pads, not an automatic anatomy claim
target_ankle_z, target_knee_z, target_waist_z = .085, .568, 1.035

def interpolate(z, knots):
    for (a, av), (b, bv) in zip(knots, knots[1:]):
        if z <= b:
            return av + (bv-av)*(z-a)/(b-a)
    return knots[-1][1]

aligned, pushes, before_distances, failures = [], [], [], []
for original in raw_pants:
    p = rotation @ original
    # Positive scale only. Spread the leg centers before binding, preserving UVs.
    z = interpolate(p.z, [(low.z,target_ankle_z), (source_knee_z,target_knee_z), (high.z,target_waist_z)])
    spread = interpolate(z, [(target_ankle_z,.065), (target_knee_z,.023), (.86,0), (target_waist_z,0)])
    # r02 diagnosed TWO center-rear crotch vertices ~7 cm off the female donor.
    # Raise the garment's local crotch envelope, not the transfer tolerance.
    z += .035 * max(0., 1-abs(p.x)/.06) * max(0., 1-abs(z-.85)/.11)
    p = Vector((p.x + (spread if p.x > 0 else -spread), p.y*1.12, z))
    nearest, normal, _, distance = tree.find_nearest(p)
    before_distances.append(distance)
    signed = (p-nearest).dot(normal)
    push = max(0., .006-signed)
    if distance > .065 or push > .045:
        failures.append({'vertex':len(aligned),'point':list(p),'nearest':list(nearest),'signed':signed,
                         'distance':distance,'push':push})
    aligned.append(p + normal*push)
    pushes.append(push)

if failures:
    (output/'fit-failure.json').write_text(json.dumps({'failedVertices':len(failures),
        'maxDistance':max(before_distances),'maxPush':max(pushes),'failures':failures,
        'scope':'Candidate rejected before export; change fit, never the transfer gate.'},indent=2),encoding='utf-8')
    raise RuntimeError('Fit outside explicit proximity/push budget')

pants.parent = None
pants.matrix_world = Matrix.Identity(4)
for vertex, point in zip(pants.data.vertices, aligned):
    vertex.co = point
pants.data.update()
pants.name = pants.data.name = 'FemalePants_FitCandidate'
if original_uv != [list(loop.uv) for loop in pants.data.uv_layers.active.data]:
    raise RuntimeError('UVs changed during fit')
after = [tree.find_nearest(p) for p in aligned]
signed_after = [(p-hit[0]).dot(hit[1]) for p,hit in zip(aligned,after)]
# These are nearest-point samples, not triangle intersection/coverage validation.
report = {'sources': {key:{'path':str(paths[key]),'sha256':value} for key,value in digests.items()},
    'donorMesh':body.name,'donorBones':len(rig.data.bones),'orientation':orientation_checks,
    'rawBodyScale':factor,'fit':{'waistMeters':target_waist_z,'kneeMeters':target_knee_z,'ankleMeters':target_ankle_z,
    'sourceKneeZ':source_knee_z,'positiveDepthScale':1.12,'clearanceMeters':.006,'pushCapMeters':.045,
    'localCrotchRiseMeters':.035,'localCrotchWidthRadiusMeters':.06,'localCrotchZRadiusMeters':.11,
    'maxInitialDistanceMeters':max(before_distances),'maxPushMeters':max(pushes),
    'pushedVertices':sum(value>0 for value in pushes),'minSampledSignedDistanceAfter':min(signed_after),
    'maxDistanceAfterMeters':max(hit[3] for hit in after)},
    'vertices':len(pants.data.vertices),'uvUnchanged':True,
    'status':'FIT CANDIDATE ONLY. Meshy70 intermediate donor, not shared game42. Pending surface intersection, motion, anatomy/LOD/material and production acceptance.'}
bpy.ops.object.select_all(action='DESELECT')
pants.select_set(True)
bpy.context.view_layer.objects.active = pants
bpy.ops.export_scene.fbx(filepath=str(output/'FemalePants_aligned.fbx'), use_selection=True,
    object_types={'MESH'}, bake_anim=False, axis_forward='-Z', axis_up='Y',
    apply_scale_options='FBX_SCALE_UNITS', colors_type='LINEAR', use_mesh_modifiers=False)
for key,path in paths.items():
    if hashlib.sha256(path.read_bytes()).hexdigest() != digests[key]:
        raise RuntimeError('Original changed')
(output/'fit.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
print(json.dumps(report),flush=True)
