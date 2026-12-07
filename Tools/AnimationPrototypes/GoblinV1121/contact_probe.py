import bpy,sys,json,argparse
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--source',required=True);p.add_argument('--result',required=True)
a=p.parse_args(sys.argv[sys.argv.index('--')+1:]);out=Path(a.result)
if out.exists():raise RuntimeError('New destination required')
bpy.ops.wm.open_mainfile(filepath=a.source);scene=bpy.context.scene
arm=next(o for o in scene.objects if o.type=='ARMATURE');arm.animation_data.action=bpy.data.actions['Goblin_Collapse'];scene.frame_set(55)
body=next(o for o in scene.objects if o.type=='MESH' and o.name=='Goblin_LOD0')
ev=body.evaluated_get(bpy.context.evaluated_depsgraph_get());mesh=ev.to_mesh()
groups={g.index:g.name for g in body.vertex_groups};regions={}
for vert,posed in zip(body.data.vertices,mesh.vertices):
    dominant=max(vert.groups,key=lambda g:g.weight);bn=groups[dominant.group];co=body.matrix_world@posed.co
    if bn not in regions:regions[bn]={'low':list(co),'high':list(co),'count':0}
    entry=regions[bn];entry['count']+=1
    if co.z<entry['low'][2]:entry['low']=list(co)
    if co.z>entry['high'][2]:entry['high']=list(co)
ev.to_mesh_clear()
data={'regions':regions,'joints':{b.name:{'head':list(arm.matrix_world@b.head),'tail':list(arm.matrix_world@b.tail)} for b in arm.pose.bones}}
out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(data,indent=2),encoding='utf-8');print('CONTACT_PROBE '+str(out))
