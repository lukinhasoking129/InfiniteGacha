"""Read-only anatomy/prop inspection for the requested Goblin revision."""
import bpy, sys, json, argparse
from pathlib import Path
from mathutils import Vector
p=argparse.ArgumentParser();p.add_argument('--source',required=True);p.add_argument('--result',required=True)
a=p.parse_args(sys.argv[sys.argv.index('--')+1:]);dst=Path(a.result)
if dst.exists():raise RuntimeError('New receipt required')
bpy.ops.wm.open_mainfile(filepath=a.source)
arm=next(o for o in bpy.context.scene.objects if o.type=='ARMATURE')
rows={}
for state in ('REST','POSE'):
    arm.data.pose_position=state;bpy.context.scene.frame_set(1);bpy.context.view_layer.update()
    rows[state]={n:{'head':list(arm.pose.bones[n].head),'tail':list(arm.pose.bones[n].tail),'axes':[list(arm.pose.bones[n].matrix.to_3x3().col[i]) for i in range(3)]} for n in ['Bone_%03d'%i for i in (0,1,2,4,7,8,9,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,31,32,33,34,35)]}
    weapon=[o for o in bpy.context.scene.objects if o.type=='MESH' and not o.name.startswith('Goblin') and 'LOD0' in o.name]
    rows[state]['weapon']=[{'name':o.name,'matrix':[list(r) for r in o.matrix_world],'bounds':[list(o.matrix_world@Vector(c)) for c in o.bound_box]} for o in weapon]
    rows[state]['prop']=[{'name':o.name,'matrix':[list(r) for r in o.matrix_world],'basis':[list(r) for r in o.matrix_basis]} for o in bpy.context.scene.objects if o.name=='Prototype_SwordGrip']
dst.parent.mkdir(parents=True,exist_ok=True);dst.write_text(json.dumps(rows,indent=2),encoding='utf-8')
print('INSPECTION_COMPLETE '+str(dst),flush=True)
