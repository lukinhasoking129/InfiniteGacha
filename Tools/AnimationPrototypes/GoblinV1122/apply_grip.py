"""Revise right finger rotation curves only, keeping all other authored motion."""
import bpy,sys,json,hashlib,argparse,math
from pathlib import Path
from mathutils import Vector,Quaternion,Matrix
p=argparse.ArgumentParser();p.add_argument('--source',required=True);p.add_argument('--poses',required=True);p.add_argument('--variant',default='A');p.add_argument('--output',required=True)
a=p.parse_args(sys.argv[sys.argv.index('--')+1:]);src=Path(a.source);out=Path(a.output)
if out.exists():raise RuntimeError('Never overwrite a prototype')
pose=json.loads(Path(a.poses).read_text())[a.variant]
source_receipt=json.loads((src.parent/'authoring-receipt.json').read_text())
source_hash=hashlib.sha256(src.read_bytes()).hexdigest()
bpy.ops.wm.open_mainfile(filepath=str(src));scene=bpy.context.scene
arm=next(o for o in scene.objects if o.type=='ARMATURE');body=[o for o in scene.objects if o.type=='MESH' and o.name.startswith('Goblin_LOD')]
allowed=set(pose['rotations']);before={};changed=[]
def curve_data(fc):
    return {'path':fc.data_path,'index':fc.array_index,'keys':[(list(k.co),list(k.handle_left),list(k.handle_right),k.interpolation) for k in fc.keyframe_points],'extrapolation':fc.extrapolation}
def related(fc):return any(fc.data_path=='pose.bones["'+n+'"].rotation_quaternion' for n in allowed)
for clip in source_receipt['clips']:
    action=bpy.data.actions[clip['action']]
    before[action.name]=[curve_data(fc) for fc in action.fcurves if not related(fc)]
    for bn,qdata in pose['rotations'].items():
        q=Quaternion(qdata);q.normalize()
        channels=[fc for fc in action.fcurves if fc.data_path=='pose.bones["'+bn+'"].rotation_quaternion']
        ref=Quaternion([next(fc for fc in channels if fc.array_index==i).evaluate(1) for i in range(4)])
        if q.dot(ref)<0:q.negate()
        for fc in channels:
            for key in fc.keyframe_points:
                key.co.y=q[fc.array_index];key.handle_left.y=q[fc.array_index];key.handle_right.y=q[fc.array_index]
            fc.update()
        changed.append({'action':action.name,'bone':bn})
assert all(before[name]==[curve_data(fc) for fc in bpy.data.actions[name].fcurves if not related(fc)] for name in before)
prop=bpy.data.objects['Prototype_SwordGrip'];bone=arm.data.bones['Bone_017'];center=Vector(pose['gripCenter'])
prop.matrix_basis=Matrix.Translation((0,-bone.length,0))@bone.matrix_local.inverted()@Matrix.Translation(center)@Quaternion(Vector((0,1,0)),math.pi/2).to_matrix().to_4x4()
arm.animation_data.action=bpy.data.actions['Goblin_Idle'];scene.frame_set(1)
out.mkdir(parents=True)
# The source scene carries only a presentation scale. Neutralize it temporarily
# for the same native FBX contract as v0.112.1, then restore for the review file.
actor=arm.parent;actor_scale=actor.scale.copy();actor.scale=(1,1,1);bpy.context.view_layer.update()
bpy.ops.object.select_all(action='DESELECT')
for obj in [arm,*body]:obj.select_set(True)
bpy.context.view_layer.objects.active=arm
bpy.ops.export_scene.fbx(filepath=str(out/'Goblin_Prototype.fbx'),use_selection=True,object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_UNITS',add_leaf_bones=False,bake_anim=True,bake_anim_use_all_actions=True,bake_anim_use_nla_strips=False,bake_anim_simplify_factor=0.0,path_mode='AUTO',mesh_smooth_type='FACE')
actor.scale=actor_scale;bpy.context.view_layer.update()
bpy.ops.wm.save_as_mainfile(filepath=str(out/'Goblin_Review.blend'),check_existing=False)
unchanged={path:hashlib.sha256(Path(path).read_bytes()).hexdigest()==digest for path,digest in source_receipt['sourceHashes'].items()}
assert all(unchanged.values()) and hashlib.sha256(src.read_bytes()).hexdigest()==source_hash
receipt={'sourceHashes':source_receipt['sourceHashes'],'baselineBlend':str(src),'baselineBlendSHA256':source_hash,'baselineUnchanged':True,'unrelatedCurvesExactlyEqual':True,'allowedRightFingerBones':sorted(allowed),'changes':changed,'gripCenterRest':list(center),'variant':a.variant,'clips':source_receipt['clips'],'bones':45,'meshes':[o.name for o in body],'sword':source_receipt['sword'],'scope':'Right finger rotation curves and prototype prop calibration only; no game integration'}
(out/'authoring-receipt.json').write_text(json.dumps(receipt,indent=2),encoding='utf-8')
print('GRIP_REVISION_COMPLETE '+str(out),flush=True)
