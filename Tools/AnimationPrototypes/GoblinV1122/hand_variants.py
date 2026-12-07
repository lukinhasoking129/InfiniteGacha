"""Try anatomical grip poses in memory, saving only new previews and pose data."""
import bpy,sys,json,math,argparse
from pathlib import Path
from mathutils import Vector,Quaternion,Matrix
p=argparse.ArgumentParser();p.add_argument('--source',required=True);p.add_argument('--output',required=True)
a=p.parse_args(sys.argv[sys.argv.index('--')+1:]);out=Path(a.output)
if out.exists():raise RuntimeError('New destination required')
out.mkdir(parents=True);bpy.ops.wm.open_mainfile(filepath=a.source);scene=bpy.context.scene
arm=next(o for o in scene.objects if o.type=='ARMATURE');prop=bpy.data.objects['Prototype_SwordGrip']
arm.animation_data.action=bpy.data.actions['Goblin_Idle'];scene.frame_set(1);arm.animation_data.action=None
rest=arm.data.bones['Bone_018'].matrix_local.to_quaternion();delta=arm.pose.bones['Bone_018'].matrix.to_quaternion()@rest.inverted()
center=Vector((.8133814,.14,.605));bone=arm.data.bones['Bone_017']
prop.matrix_basis=Matrix.Translation((0,-bone.length,0))@bone.matrix_local.inverted()@Matrix.Translation(center)@Quaternion(Vector((0,1,0)),math.pi/2).to_matrix().to_4x4()
def rotate(n,axis,degrees):
    b=arm.pose.bones['Bone_%03d'%n];m=b.matrix.copy();o=m.translation.copy();q=Quaternion(delta@Vector(axis),math.radians(degrees))
    b.matrix=Matrix.Translation(o)@q.to_matrix().to_4x4()@Matrix.Translation(-o)@m;bpy.context.view_layer.update()
variants=[('A',[32,58,42],[-35,45,-20,40,35]),('B',[50,75,45],[-50,25,-15,35,30]),('C',[25,70,60],[-40,55,-10,55,45]),('D',[50,80,55],[-65,15,0,30,20])]
scene.render.engine='BLENDER_WORKBENCH';scene.display.render_aa='8';sh=scene.display.shading;sh.light='STUDIO';sh.studio_light='paint.sl';sh.color_type='TEXTURE';sh.show_shadows=False;sh.show_cavity=False
for m in bpy.data.materials:
    if m.use_nodes:
        candidates=[n for n in m.node_tree.nodes if n.type=='TEX_IMAGE' and n.image and n.image.colorspace_settings.name=='sRGB']
        if candidates:m.node_tree.nodes.active=candidates[0]
for o in scene.objects:
    if o.type=='MESH' and not o.name.startswith(('Goblin_','Sword_')):o.hide_render=True
scene.render.resolution_x=1280;scene.render.resolution_y=720;scene.render.resolution_percentage=100;scene.render.image_settings.file_format='PNG'
camera=scene.camera;rows={}
for name,angles,thumb in variants:
    for i in range(27,36):arm.pose.bones['Bone_%03d'%i].matrix_basis=Matrix.Identity(4)
    bpy.context.view_layer.update()
    for chain in ((29,28,27),(35,34,33)):
        for n,angle in zip(chain,angles):rotate(n,(1,0,0),angle)
    rotate(32,(0,1,0),thumb[0]);rotate(32,(1,0,0),thumb[1]);rotate(31,(0,1,0),thumb[2]);rotate(31,(1,0,0),thumb[3]);rotate(30,(1,0,0),thumb[4])
    rows[name]={'gripCenter':list(center),'rotations':{'Bone_%03d'%i:list(arm.pose.bones['Bone_%03d'%i].rotation_quaternion) for i in range(27,36)}}
    target=arm.matrix_world@arm.pose.bones['Bone_017'].head
    for label,offset in [('palm',Vector((.15,-1,.2))),('under',Vector((.15,-.6,-.7))),('outer',Vector((.9,-.4,.1)))]:
        offset=delta@offset;camera.location=target+offset;camera.rotation_euler=(-offset).to_track_quat('-Z','Y').to_euler();camera.data.ortho_scale=.72
        scene.render.filepath=str(out/(name+'-'+label+'.png'));bpy.ops.render.render(write_still=True)
(out/'variants.json').write_text(json.dumps(rows,indent=2),encoding='utf-8');print('HAND_VARIANTS '+str(out))
