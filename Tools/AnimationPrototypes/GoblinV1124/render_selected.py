"""Review measured candidates visually before baking any accepted copy."""
import bpy,sys,json,argparse
from pathlib import Path
from mathutils import Quaternion,Vector,Matrix
p=argparse.ArgumentParser();p.add_argument('--source',required=True);p.add_argument('--poses',required=True);p.add_argument('--output',required=True)
a=p.parse_args(sys.argv[sys.argv.index('--')+1:]);out=Path(a.output)
if out.exists():raise RuntimeError('New destination required')
out.mkdir(parents=True);bpy.ops.wm.open_mainfile(filepath=a.source);scene=bpy.context.scene
arm=next(o for o in scene.objects if o.type=='ARMATURE');camera=scene.camera
arm.animation_data.action=bpy.data.actions['Goblin_Idle'];scene.frame_set(1);arm.animation_data.action=None
scene.render.engine='BLENDER_WORKBENCH';scene.display.render_aa='8';sh=scene.display.shading
sh.light='STUDIO';sh.studio_light='paint.sl';sh.color_type='TEXTURE';sh.show_shadows=False;sh.show_cavity=True
for mat in bpy.data.materials:
    if mat.use_nodes:
        ns=[n for n in mat.node_tree.nodes if n.type=='TEX_IMAGE' and n.image and n.image.colorspace_settings.name=='sRGB']
        if ns:mat.node_tree.nodes.active=ns[0]
for obj in scene.objects:
    if obj.type=='MESH':obj.hide_render=obj.name!='Goblin_LOD0' and not obj.name.startswith('Sword_')
scene.render.resolution_x=1280;scene.render.resolution_y=720;scene.render.resolution_percentage=100;scene.render.image_settings.file_format='PNG'
for name,pose in json.loads(Path(a.poses).read_text()).items():
    for bn,values in pose['rotations'].items():arm.pose.bones[bn].rotation_quaternion=Quaternion(values)
    prop=bpy.data.objects['Prototype_SwordGrip'];bone=arm.data.bones['Bone_017']
    prop.matrix_basis=Matrix.Translation((0,-bone.length,0))@bone.matrix_local.inverted()@Matrix.Translation(Vector(pose['gripCenter']))@Quaternion(Vector((0,1,0)),-3.141592653589793/2).to_matrix().to_4x4()
    bpy.context.view_layer.update();focus=arm.matrix_world@arm.pose.bones['Bone_017'].head
    delta=arm.pose.bones['Bone_018'].matrix.to_quaternion()@arm.data.bones['Bone_018'].matrix_local.to_quaternion().inverted()
    for label,off in [('front',Vector((.45,-1,.15))),('outer',Vector((1,-.25,.15))),('tip',arm.matrix_world.to_quaternion()@delta@Vector((0,0,-1)))]:
        camera.location=focus+off;camera.rotation_euler=(-off).to_track_quat('-Z','Y').to_euler();camera.data.ortho_scale=.72
        scene.render.filepath=str(out/(name+'-'+label+'.png'));bpy.ops.render.render(write_still=True)
print('SELECTED_CANDIDATES_RENDERED '+str(out),flush=True)
