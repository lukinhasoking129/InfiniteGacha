"""Read anatomy and render hand closeups in an isolated copy; no source writes."""
import bpy,sys,json,argparse
from pathlib import Path
from mathutils import Vector
p=argparse.ArgumentParser();p.add_argument('--source',required=True);p.add_argument('--output',required=True)
a=p.parse_args(sys.argv[sys.argv.index('--')+1:]);out=Path(a.output)
if out.exists():raise RuntimeError('New output required')
out.mkdir(parents=True)
bpy.ops.wm.open_mainfile(filepath=a.source);scene=bpy.context.scene
arm=next(o for o in scene.objects if o.type=='ARMATURE');body=bpy.data.objects['Goblin_LOD0']
rows={}
for i in [17,18,*range(27,36)]:
    b=arm.data.bones['Bone_%03d'%i];g=body.vertex_groups.get(b.name)
    coords=[x.co for x in body.data.vertices if any(w.group==g.index and w.weight>.5 for w in x.groups)] if g else []
    rows[b.name]={'parent':b.parent.name if b.parent else None,'children':[x.name for x in b.children],'head':list(b.head_local),'tail':list(b.tail_local),'strongWeightVertices':len(coords),'strongWeightedCenter':[sum(c[k] for c in coords)/len(coords) for k in range(3)] if coords else None}
scene.render.engine='BLENDER_WORKBENCH';scene.display.render_aa='8'
sh=scene.display.shading;sh.light='STUDIO';sh.studio_light='paint.sl';sh.color_type='TEXTURE';sh.show_shadows=False;sh.show_cavity=True
for m in bpy.data.materials:
    if m.use_nodes:
        images=[n for n in m.node_tree.nodes if n.type=='TEX_IMAGE' and n.image and n.image.colorspace_settings.name=='sRGB']
        if images:m.node_tree.nodes.active=images[0]
for o in scene.objects:
    if o.type=='MESH' and not o.name.startswith('Goblin_') and not o.name.startswith('Sword_'):o.hide_render=True
scene.render.resolution_x=1280;scene.render.resolution_y=720;scene.render.resolution_percentage=100
scene.render.image_settings.file_format='PNG';camera=scene.camera
for state in ('REST','POSE'):
    arm.data.pose_position=state;scene.frame_set(1);bpy.context.view_layer.update()
    center=arm.matrix_world@arm.pose.bones['Bone_017'].head
    for label,offset in [('front',Vector((.25,-1,.35))),('back',Vector((.25,1,.35))),('side',Vector((1,0,.15)))]:
        camera.location=center+offset;camera.rotation_euler=(-offset).to_track_quat('-Z','Y').to_euler();camera.data.ortho_scale=.65
        scene.render.filepath=str(out/(state+'-'+label+'.png'));bpy.ops.render.render(write_still=True)
(out/'bones.json').write_text(json.dumps(rows,indent=2),encoding='utf-8')
print('HAND_PROBE '+str(out),flush=True)
