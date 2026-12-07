"""Bake a radial-side grip without mirroring, changing only right forearm/wrist."""
import argparse, hashlib, json, math, sys
from pathlib import Path
import bpy
from mathutils import Matrix, Quaternion, Vector

p = argparse.ArgumentParser()
p.add_argument('--source', required=True)
p.add_argument('--output', required=True)
a = p.parse_args(sys.argv[sys.argv.index('--')+1:])
source, out = Path(a.source), Path(a.output)
if out.exists():
    raise RuntimeError('Never overwrite an earlier prototype')
digest = hashlib.sha256(source.read_bytes()).hexdigest()
receipt = json.loads((source.parent/'authoring-receipt.json').read_text())
bpy.ops.wm.open_mainfile(filepath=str(source))
scene = bpy.context.scene
arm = next(o for o in scene.objects if o.type == 'ARMATURE')
body = [o for o in scene.objects if o.type == 'MESH' and o.name.startswith('Goblin_LOD')]
lower, wrist = (arm.pose.bones[n] for n in ('Bone_019','Bone_018'))
rest_lower, rest_wrist = (arm.data.bones[n] for n in ('Bone_019','Bone_018'))
axis = (rest_wrist.head_local-rest_lower.head_local).normalized()
flip_axis = axis-Vector((1,0,0))*axis.x
flip_axis.normalize()
roll = Quaternion(axis, math.pi)
flip = Quaternion(flip_axis, math.pi)
allowed = {'pose.bones["'+n+'"].rotation_quaternion' for n in ('Bone_019','Bone_018')}

def curve_values(fc):
    return (fc.data_path,fc.array_index,fc.extrapolation,
            [(list(k.co),list(k.handle_left),list(k.handle_right),k.interpolation) for k in fc.keyframe_points])

preserved = {act.name:[curve_values(fc) for fc in act.fcurves if fc.data_path not in allowed]
             for act in bpy.data.actions if act.name.startswith('Goblin_')}
joint_drift = 0.
blade_drift = 0.
for clip in receipt['clips']:
    action = bpy.data.actions[clip['action']]
    arm.animation_data.action = action
    samples = {}
    prev = {}
    for frame in range(1,clip['frames']+2):
        scene.frame_set(frame)
        bpy.context.view_layer.update()
        original_head = wrist.head.copy()
        original_lower_head = lower.head.copy()
        delta = wrist.matrix.to_quaternion() @ rest_wrist.matrix_local.to_quaternion().inverted()
        old_blade = delta @ Vector((1,0,0))
        lower.matrix = Matrix.LocRotScale(original_lower_head,
                    delta @ roll @ rest_lower.matrix_local.to_quaternion(),Vector((1,1,1)))
        bpy.context.view_layer.update()
        wrist.matrix = Matrix.LocRotScale(original_head,
                    delta @ flip @ rest_wrist.matrix_local.to_quaternion(),Vector((1,1,1)))
        bpy.context.view_layer.update()
        joint_drift = max(joint_drift,(wrist.head-original_head).length,(lower.head-original_lower_head).length)
        new_delta = wrist.matrix.to_quaternion() @ rest_wrist.matrix_local.to_quaternion().inverted()
        blade_drift = max(blade_drift,(new_delta @ Vector((-1,0,0))-old_blade).length)
        samples[frame] = {}
        for pb in (lower,wrist):
            q = pb.rotation_quaternion.copy()
            q.normalize()
            if pb.name in prev and q.dot(prev[pb.name]) < 0:
                q.negate()
            prev[pb.name] = q.copy()
            samples[frame][pb.name] = q
    for fc in action.fcurves:
        if fc.data_path not in allowed:
            continue
        bn = 'Bone_019' if 'Bone_019' in fc.data_path else 'Bone_018'
        for k in fc.keyframe_points:
            frame = round(k.co.x)
            assert abs(k.co.x-frame) < 1e-5
            value = samples[frame][bn][fc.array_index]
            offset = value-k.co.y
            k.co.y = value
            k.handle_left.y += offset
            k.handle_right.y += offset
        fc.update()
assert all(preserved[name] == [curve_values(fc) for fc in bpy.data.actions[name].fcurves
                               if fc.data_path not in allowed] for name in preserved)
prop = bpy.data.objects['Prototype_SwordGrip']
bone = arm.data.bones['Bone_017']
center = Vector((.8133814,.14,.605))
prop.matrix_basis = (Matrix.Translation((0,-bone.length,0)) @ bone.matrix_local.inverted() @
                    Matrix.Translation(center) @ Quaternion(Vector((0,1,0)),-math.pi/2).to_matrix().to_4x4())
arm.animation_data.action = bpy.data.actions['Goblin_Idle']
scene.frame_set(1)
out.mkdir(parents=True)
actor = arm.parent
scale = actor.scale.copy()
actor.scale = (1,1,1)
bpy.context.view_layer.update()
bpy.ops.object.select_all(action='DESELECT')
for obj in [arm,*body]:
    obj.select_set(True)
bpy.context.view_layer.objects.active = arm
bpy.ops.export_scene.fbx(filepath=str(out/'Goblin_Prototype.fbx'),use_selection=True,
    object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',
    apply_scale_options='FBX_SCALE_UNITS',add_leaf_bones=False,bake_anim=True,
    bake_anim_use_all_actions=True,bake_anim_use_nla_strips=False,
    bake_anim_simplify_factor=0.0,path_mode='AUTO',mesh_smooth_type='FACE')
actor.scale = scale
bpy.context.view_layer.update()
bpy.ops.wm.save_as_mainfile(filepath=str(out/'Goblin_Review.blend'),check_existing=False)
assert hashlib.sha256(source.read_bytes()).hexdigest() == digest
assert all(hashlib.sha256(Path(p).read_bytes()).hexdigest() == h for p,h in receipt['sourceHashes'].items())
receipt.update(baselineBlend=str(source),baselineBlendSHA256=digest,baselineUnchanged=True,
    allowedRotationBones=['Bone_019','Bone_018'],allOtherStoredCurvesExactlyEqual=True,
    gripCenterRest=list(center),bladeAxisRest=[-1,0,0],forearmRollRest=list(roll),handFlipRest=list(flip),
    wristCorrectionDegrees=math.degrees(roll.rotation_difference(flip).angle),
    maxMeasuredWristElbowHeadDrift=joint_drift,maxBladeAxisDifferenceVsOld=blade_drift,
    scope='Prototype right forearm/wrist rotation plus sword calibration. No integration; no mesh/weight/bind-pose editing.')
(out/'authoring-receipt.json').write_text(json.dumps(receipt,indent=2),encoding='utf-8')
assert joint_drift < 1e-5 and blade_drift < 1e-5
print('ANATOMICAL_GRIP_BUILT '+str(out),flush=True)
