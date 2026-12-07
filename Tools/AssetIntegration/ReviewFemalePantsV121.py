"""Inspect experimental Meshy70 pants with the source colant left visible.

No production admission, no hiding body triangles to disguise fit defects.
Nearest-normal signed samples are a diagnostic, not certified collisions.
"""
import hashlib
import json
import math
from pathlib import Path
import sys

import bpy
from mathutils import Quaternion, Vector
from mathutils.bvhtree import BVHTree

blend, textures, output = map(Path, sys.argv[sys.argv.index('--')+1:])
if output.exists():
    raise RuntimeError('New review output required')
source_hash = hashlib.sha256(blend.read_bytes()).hexdigest()
output.mkdir(parents=True)
bpy.ops.wm.open_mainfile(filepath=str(blend))
body = bpy.data.objects.get('Mesh_0')
pants = bpy.data.objects.get('FemalePants_Meshy70_Candidate_LOD0')
if body is None or pants is None:
    raise RuntimeError('Exact body/candidate absent')
rigs = {m.object for obj in (body,pants) for m in obj.modifiers if m.type == 'ARMATURE'}
if len(rigs) != 1 or None in rigs:
    raise RuntimeError('Candidate does not share donor rig')
rig = rigs.pop()
for obj in list(bpy.data.objects):
    if obj.type == 'MESH':
        obj.hide_set(obj not in (body,pants))
        obj.hide_render = obj not in (body,pants)
rig.data.pose_position = 'POSE'
bone_names = {b.name for b in rig.data.bones}
group_names = {g.index:g.name for g in pants.vertex_groups}
influences = {group_names[g.group] for v in pants.data.vertices for g in v.groups if g.weight>1e-8}
if not influences.issubset(bone_names) or influences.intersection({'Bone_'+f'{n:03}' for n in range(17,70)}):
    raise RuntimeError('Foreign or upper-limb weights in pants')

def material(obj, path):
    mat = bpy.data.materials.new('Diagnostic.'+obj.name)
    mat.use_nodes = True
    node = mat.node_tree.nodes.get('Principled BSDF')
    node.inputs['Roughness'].default_value = .8
    tex = mat.node_tree.nodes.new('ShaderNodeTexImage')
    tex.image = bpy.data.images.load(str(path))
    mat.node_tree.links.new(tex.outputs['Color'],node.inputs['Base Color'])
    obj.data.materials.clear()
    obj.data.materials.append(mat)
    for poly in obj.data.polygons:
        poly.use_smooth = True

material(body, textures/'Rigs-r01/Meshy_AI_Bald_Armored_Sentinel_20261022_animate_ccbfacf2/Meshy_AI_texture_0.png')
pants_maps = list((textures/'Raw/Meshy_AI_Teal_Tactical_Cargo_Pants_20261022_texture_1dac5450').glob('*_texture.png'))
if len(pants_maps) != 1:
    raise RuntimeError('Ambiguous source color')
material(pants, pants_maps[0])
scene = bpy.context.scene
scene.render.engine = 'CYCLES'
scene.cycles.device = 'CPU'
scene.cycles.samples = 12
scene.cycles.use_denoising = False
scene.render.threads_mode = 'FIXED'
scene.render.threads = 2
scene.render.resolution_x, scene.render.resolution_y = 600,720
scene.render.resolution_percentage = 100
scene.render.image_settings.file_format = 'PNG'
scene.render.image_settings.color_mode = 'RGB'
scene.render.image_settings.compression = 80
scene.world = bpy.data.worlds.new('DiagnosticWorld')
scene.world.use_nodes = True
scene.world.node_tree.nodes['Background'].inputs[0].default_value = (.065,.075,.09,1)
scene.world.node_tree.nodes['Background'].inputs[1].default_value = .7
scene.view_settings.view_transform = 'Standard'

def aim(obj, point):
    obj.rotation_euler = (Vector(point)-obj.location).to_track_quat('-Z','Y').to_euler()

for name, position, energy in (('Key',(-3,-4,5),450),('Fill',(3,-1,3),200),('Back',(0,3,4),300)):
    data = bpy.data.lights.new(name,'AREA')
    data.energy, data.size = energy,4
    obj = bpy.data.objects.new(name,data)
    scene.collection.objects.link(obj)
    obj.location = position
    aim(obj,(0,0,.8))
data = bpy.data.cameras.new('DiagnosticCamera')
data.type, data.ortho_scale = 'ORTHO',1.30
camera = bpy.data.objects.new('DiagnosticCamera',data)
scene.collection.objects.link(camera)
scene.camera = camera

def zero_pose():
    for bone in rig.pose.bones:
        bone.matrix_basis.identity()
    bpy.context.view_layer.update()

def rotate(name, degrees):
    pb = rig.pose.bones[name]
    axis = (rig.matrix_world.to_3x3() @ pb.bone.matrix_local.to_3x3()).inverted() @ Vector((1,0,0))
    pb.rotation_mode = 'QUATERNION'
    pb.rotation_quaternion = Quaternion(axis.normalized(),math.radians(degrees))

def surface(obj):
    evaluated = obj.evaluated_get(bpy.context.evaluated_depsgraph_get())
    mesh = evaluated.to_mesh()
    coords = [evaluated.matrix_world @ v.co for v in mesh.vertices]
    faces = [tuple(p.vertices) for p in mesh.polygons]
    evaluated.to_mesh_clear()
    if any(not math.isfinite(value) for point in coords for value in point):
        raise RuntimeError('Non-finite candidate deformation')
    return coords, faces

rows = []
for label, rotations in [('00-Rest',[]),('01-Step',[('Bone_011',-25),('Bone_010',45)]),
                         ('02-DeepFlex',[('Bone_011',-45),('Bone_010',90),('Bone_016',-25),('Bone_015',55)])]:
    zero_pose()
    for name,degrees in rotations:
        rotate(name,degrees)
    bpy.context.view_layer.update()
    donor_points, donor_faces = surface(body)
    garment_points, _ = surface(pants)
    tree = BVHTree.FromPolygons(donor_points,donor_faces)
    signed = [(point-tree.find_nearest(point)[0]).dot(tree.find_nearest(point)[1]) for point in garment_points]
    row = {'pose':label,'rotations':rotations,'sampledVertices':len(signed),
           'nearestNormalSamplesBelowMinus1mm':sum(value < -.001 for value in signed),
           'minimumNearestNormalSignedMeters':min(signed),'images':[]}
    target = Vector((0,0,.56))
    for view,offset in [('front',(0,-4,0)),('back',(0,4,0)),('side',(4,0,0))]:
        camera.location = target+Vector(offset)
        aim(camera,target)
        filename = label+'-'+view+'.png'
        scene.render.filepath = str(output/filename)
        bpy.ops.render.render(write_still=True)
        row['images'].append(filename)
    rows.append(row)
    print('PANTS_REVIEW '+label,flush=True)
zero_pose()
if hashlib.sha256(blend.read_bytes()).hexdigest() != source_hash:
    raise RuntimeError('Source blend changed')
(output/'review.json').write_text(json.dumps({'blend':str(blend),'sha256':source_hash,
    'sharedDonorBones':len(rig.data.bones),'weightedBoneNames':sorted(influences),'poses':rows,
    'limits':'Native Blender candidate only. Colant geometry not hidden/removed. Signed nearest-surface samples are not complete collision or coverage tests. Not game42 binding, Unity, LOD/morphs or admission.'},indent=2),encoding='utf-8')
