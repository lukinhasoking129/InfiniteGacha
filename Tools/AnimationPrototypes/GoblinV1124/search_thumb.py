"""Bounded local pose search: retain candidates without measured finger crossings."""
import argparse,hashlib,itertools,json,math,sys
from pathlib import Path
import bpy
from mathutils import Matrix,Quaternion,Vector
sys.path.insert(0,str(Path(__file__).parent))
from thumb_geometry import inspect
p=argparse.ArgumentParser();p.add_argument('--source',required=True);p.add_argument('--output',required=True);p.add_argument('--all-lods',action='store_true')
a=p.parse_args(sys.argv[sys.argv.index('--')+1:]);src=Path(a.source);out=Path(a.output)
if out.exists():raise RuntimeError('New output required')
out.mkdir(parents=True);digest=hashlib.sha256(src.read_bytes()).hexdigest()
bpy.ops.wm.open_mainfile(filepath=str(src));scene=bpy.context.scene
arm=next(o for o in scene.objects if o.type=='ARMATURE');body=bpy.data.objects['Goblin_LOD0']
bodies=[o for o in scene.objects if o.type=='MESH' and o.name.startswith('Goblin_LOD')]
arm.animation_data.action=bpy.data.actions['Goblin_Idle'];scene.frame_set(1);arm.animation_data.action=None
stored={b.name:b.matrix_basis.copy() for b in arm.pose.bones}
delta=arm.pose.bones['Bone_018'].matrix.to_quaternion()@arm.data.bones['Bone_018'].matrix_local.to_quaternion().inverted()
rows=[]
for root,middle,tip in itertools.product(range(-60,11,5),[(.04,-.06,.07),(.05,-.06,.06),(.04,-.08,.04),(.03,-.06,.08),(.05,-.08,.07)],[(.02,-.04,-.07),(.04,-.06,-.04),(.02,-.07,-.025)]):
    for n in (32,31,30):arm.pose.bones['Bone_%03d'%n].matrix_basis=stored['Bone_%03d'%n]
    for n in (31,30):arm.pose.bones['Bone_%03d'%n].matrix_basis=Matrix.Identity(4)
    bpy.context.view_layer.update()
    pb=arm.pose.bones['Bone_032'];mat=pb.matrix.copy();origin=mat.translation.copy()
    q=Quaternion(delta@Vector((0,1,0)),math.radians(root))
    pb.matrix=Matrix.Translation(origin)@q.to_matrix().to_4x4()@Matrix.Translation(-origin)@mat
    bpy.context.view_layer.update()
    for n,direction in [(31,middle),(30,tip)]:
        pb=arm.pose.bones['Bone_%03d'%n];mat=pb.matrix.copy();origin=mat.translation.copy()
        q=(pb.tail-pb.head).normalized().rotation_difference(delta@Vector(direction).normalized())
        pb.matrix=Matrix.Translation(origin)@q.to_matrix().to_4x4()@Matrix.Translation(-origin)@mat
        bpy.context.view_layer.update()
    geometry=inspect(arm,body);center=Vector(geometry['padCentersRestHand']['thumbPad']['center'])
    rows.append({'root':root,'middle':middle,'tip':tip,'geometry':geometry,
        'otherLods':{o.name:inspect(arm,o) for o in bodies if o!=body} if a.all_lods else {},
        'score':(center-Vector((.84,.05,.655))).length+abs(root)*.0002,
        'rotations':{'Bone_%03d'%n:list(arm.pose.bones['Bone_%03d'%n].rotation_quaternion) for n in (32,31,30)}})
valid=sorted([r for r in rows if r['geometry']['interiorThumbFingerCrossings']==0 and r['geometry']['outsideDepthDifference']>.05 and all(g['interiorThumbFingerCrossings']==0 and g['outsideDepthDifference']>.05 for g in r['otherLods'].values())],key=lambda r:r['score'])
selected={str(i):dict(r,gripCenter=[.8483814,.14,.605]) for i,r in enumerate(valid[:4])}
(out/'search.json').write_text(json.dumps({'count':len(rows),'zeroCrossingOutsideCount':len(valid),'candidates':rows},indent=2),encoding='utf-8')
(out/'selected.json').write_text(json.dumps(selected,indent=2),encoding='utf-8')
assert hashlib.sha256(src.read_bytes()).hexdigest()==digest
print('SEARCH_COMPLETE '+str(len(rows))+' sampled; '+str(len(valid))+' measured zero-crossing outside candidates; '+json.dumps([{k:v for k,v in r.items() if k in ('root','middle','tip','score')} for r in valid[:4]]),flush=True)
