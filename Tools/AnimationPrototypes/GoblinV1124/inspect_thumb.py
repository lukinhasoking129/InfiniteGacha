"""Read-only source; temporary per-chain colors identify actual deformed regions."""
import bpy,sys,argparse,json,hashlib
from pathlib import Path
from mathutils import Vector
p=argparse.ArgumentParser();p.add_argument('--source',required=True);p.add_argument('--output',required=True)
a=p.parse_args(sys.argv[sys.argv.index('--')+1:]);out=Path(a.output)
if out.exists(): raise RuntimeError('New output required')
out.mkdir(parents=True);src=Path(a.source);digest=hashlib.sha256(src.read_bytes()).hexdigest()
bpy.ops.wm.open_mainfile(filepath=str(src));scene=bpy.context.scene
arm=next(o for o in scene.objects if o.type=='ARMATURE');body=bpy.data.objects['Goblin_LOD0']
arm.animation_data.action=bpy.data.actions['Goblin_Idle'];scene.frame_set(1)
colors=[(.45,.45,.45,1),(.05,.25,1,1),(1,.04,.08,1),(1,.7,.04,1)]
mats=[]
for i,c in enumerate(colors):
    mat=bpy.data.materials.new('ChainDiagnostic'+str(i));mat.diffuse_color=c;mats.append(mat)
body.data.materials.clear()
for m in mats: body.data.materials.append(m)
names={g.index:g.name for g in body.vertex_groups}
def slot(v):
    if not v.groups:return 0
    n=names[max(v.groups,key=lambda x:x.weight).group]
    return 1 if n in ['Bone_%03d'%i for i in (29,28,27)] else 2 if n in ['Bone_%03d'%i for i in (32,31,30)] else 3 if n in ['Bone_%03d'%i for i in (35,34,33)] else 0
for poly in body.data.polygons:
    slots=[slot(body.data.vertices[i]) for i in poly.vertices]
    poly.material_index=max(set(slots),key=slots.count)
scene.render.engine='BLENDER_WORKBENCH';scene.display.render_aa='8'
sh=scene.display.shading;sh.light='STUDIO';sh.color_type='MATERIAL';sh.show_shadows=False;sh.show_cavity=True
for obj in scene.objects:
    if obj.type=='MESH':obj.hide_render=obj!=body and not obj.name.startswith('Sword_')
scene.render.resolution_x=1280;scene.render.resolution_y=720;scene.render.resolution_percentage=100
scene.render.image_settings.file_format='PNG';camera=scene.camera
rows={}
for state in ('REST','POSE'):
    arm.data.pose_position=state;bpy.context.view_layer.update()
    wrist=arm.pose.bones['Bone_018']
    delta=wrist.matrix.to_quaternion()@arm.data.bones['Bone_018'].matrix_local.to_quaternion().inverted()
    focus=arm.matrix_world@arm.pose.bones['Bone_017'].head
    rows[state]={n:{'head':list(b.head),'tail':list(b.tail)} for n,b in arm.pose.bones.items() if n in ['Bone_%03d'%i for i in [17,18,*range(27,36)]]}
    for label,off in [('front',Vector((.15,-1,.1))),('back',Vector((.15,1,.1))),('tip',Vector((.1,0,-1))),('radial',Vector((-1,-.1,0)))]:
        direction=arm.matrix_world.to_quaternion()@delta@off
        camera.location=focus+direction;camera.rotation_euler=(-direction).to_track_quat('-Z','Y').to_euler();camera.data.ortho_scale=.7
        scene.render.filepath=str(out/(state+'-'+label+'.png'));bpy.ops.render.render(write_still=True)
assert hashlib.sha256(src.read_bytes()).hexdigest()==digest
(out/'chains.json').write_text(json.dumps({'colors':{'blue':'029/028/027','red':'032/031/030','yellow':'035/034/033'},'poses':rows},indent=2),encoding='utf-8')
print('THUMB_CHAIN_INSPECTION '+str(out),flush=True)
