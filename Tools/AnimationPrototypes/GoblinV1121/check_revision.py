"""Measured bone checks for revision; not a claim of artistic acceptance."""
import bpy,sys,json,math,argparse
from pathlib import Path
from mathutils import Vector
p=argparse.ArgumentParser();p.add_argument('--baseline',required=True);p.add_argument('--source',required=True);p.add_argument('--result',required=True)
a=p.parse_args(sys.argv[sys.argv.index('--')+1:]);out=Path(a.result)
if out.exists():raise RuntimeError('New evidence required')
def inspect(path,geometry=False):
    bpy.ops.wm.open_mainfile(filepath=path);scene=bpy.context.scene
    arm=next(o for o in scene.objects if o.type=='ARMATURE')
    rows={};body=[o for o in scene.objects if o.type=='MESH' and o.name.startswith('Goblin_LOD')]
    rest_wrist=(arm.data.bones['Bone_019'].matrix_local.inverted()@arm.data.bones['Bone_018'].matrix_local).to_quaternion()
    head_rest=arm.data.bones['Bone_015'].matrix_local.to_quaternion()
    receipt=json.loads((Path(path).parent/'authoring-receipt.json').read_text())
    for clip in receipt['clips']:
        arm.animation_data.action=bpy.data.actions[clip['action']]
        values=[];wrist=0.;low=1e9;frame_at_low=0;socket_error=0.;socket_ref=None
        for f in range(clip['frames']+1):
            scene.frame_set(f+1);bpy.context.view_layer.update()
            relative=(arm.pose.bones['Bone_019'].matrix.inverted()@arm.pose.bones['Bone_018'].matrix).to_quaternion()
            relative.normalize();angle=rest_wrist.rotation_difference(relative).angle
            wrist=max(wrist,min(angle,2*math.pi-angle))
            delta=arm.pose.bones['Bone_015'].matrix.to_quaternion()@head_rest.inverted()
            forward=delta@Vector((0,-1,0));values.append(math.degrees(math.asin(max(-1,min(1,forward.normalized().z)))))
            prop=bpy.data.objects.get('Prototype_SwordGrip')
            if prop:
                rel=(arm.matrix_world@arm.pose.bones['Bone_017'].matrix).inverted()@prop.matrix_world
                if socket_ref is None:socket_ref=rel.copy()
                socket_error=max(socket_error,max(abs(rel[r][c]-socket_ref[r][c]) for r in range(4) for c in range(4)))
            if geometry:
                dg=bpy.context.evaluated_depsgraph_get()
                for obj in body:
                    ev=obj.evaluated_get(dg);mesh=ev.to_mesh()
                    z=min((obj.matrix_world@x.co).z for x in mesh.vertices);ev.to_mesh_clear()
                    if z<low:low=z;frame_at_low=f+1
        rows[clip['name']]={'gazeProxyDegrees':values,'maxWristRelativeRotationChangeDegrees':math.degrees(wrist),'minimumAllBakedFramesAllLodsZ':low if geometry else None,'minimumFrame':frame_at_low,'maxSwordSocketMatrixDrift':socket_error}
    return rows
old=inspect(a.baseline);new=inspect(a.source,True)
data={'scope':'All baked frames; bone forward-axis proxy is not an eye-tracking measurement; no Unity integration','clips':{}}
for name,metrics in new.items():
    metrics['minimumGazeProxyIncreaseVsOldDegrees']=min(x-y for x,y in zip(metrics['gazeProxyDegrees'],old[name]['gazeProxyDegrees']))
    metrics['baselineMaxWristRelativeRotationChangeDegrees']=old[name]['maxWristRelativeRotationChangeDegrees']
    metrics['passesUnchangedWristRelativeRotation']=metrics['maxWristRelativeRotationChangeDegrees']<.1
    metrics['passesSampledFloorAt1mmTolerance']=metrics['minimumAllBakedFramesAllLodsZ']>=-.013
    metrics['passesSwordSocketRigidAttachment']=metrics['maxSwordSocketMatrixDrift']<1e-4
    data['clips'][name]=metrics
out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(data,indent=2),encoding='utf-8')
print('REVISION_CHECKS '+str(out),flush=True)
