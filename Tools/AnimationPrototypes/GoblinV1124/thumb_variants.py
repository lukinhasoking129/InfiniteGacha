"""Thumb-only alternatives, with outside-pad geometry measured in rest-hand space."""
import argparse,hashlib,json,math,sys
from pathlib import Path
import bpy
from mathutils import Matrix,Quaternion,Vector
sys.path.insert(0,str(Path(__file__).parent))
from thumb_geometry import inspect as thumb_geometry
p=argparse.ArgumentParser();p.add_argument('--source',required=True);p.add_argument('--output',required=True)
a=p.parse_args(sys.argv[sys.argv.index('--')+1:]);out=Path(a.output)
if out.exists():raise RuntimeError('New output required')
out.mkdir(parents=True);src=Path(a.source);digest=hashlib.sha256(src.read_bytes()).hexdigest()
bpy.ops.wm.open_mainfile(filepath=str(src));scene=bpy.context.scene
arm=next(o for o in scene.objects if o.type=='ARMATURE');body=bpy.data.objects['Goblin_LOD0'];camera=scene.camera
arm.animation_data.action=bpy.data.actions['Goblin_Idle'];scene.frame_set(1);arm.animation_data.action=None
stored={b.name:b.matrix_basis.copy() for b in arm.pose.bones}
rest=arm.data.bones['Bone_018'].matrix_local
delta=arm.pose.bones['Bone_018'].matrix.to_quaternion()@rest.to_quaternion().inverted()
def rotate(n,axis,angle):
    pb=arm.pose.bones['Bone_%03d'%n];m=pb.matrix.copy();pos=m.translation.copy()
    q=Quaternion(delta@Vector(axis),math.radians(angle))
    pb.matrix=Matrix.Translation(pos)@q.to_matrix().to_4x4()@Matrix.Translation(-pos)@m
    bpy.context.view_layer.update()
def metrics():
    dg=bpy.context.evaluated_depsgraph_get();ev=body.evaluated_get(dg);mesh=ev.to_mesh()
    to_rest=rest@arm.pose.bones['Bone_018'].matrix.inverted()@arm.matrix_world.inverted()@body.matrix_world
    groups={g.index:g.name for g in body.vertex_groups}
    data={}
    for label,ids in [('thumbPad',(31,30)),('fingerPads',(28,27,34,33))]:
        names={'Bone_%03d'%n for n in ids}
        points=[to_rest@mesh.vertices[v.index].co for v in body.data.vertices if sum(g.weight for g in v.groups if groups[g.group] in names)>.65]
        data[label]={'count':len(points),'center':[sum(p[k] for p in points)/len(points) for k in range(3)],'yMin':min(p.y for p in points),'yMax':max(p.y for p in points)}
    ev.to_mesh_clear();return data
scene.render.engine='BLENDER_WORKBENCH';scene.display.render_aa='8'
sh=scene.display.shading;sh.light='STUDIO';sh.studio_light='paint.sl';sh.color_type='TEXTURE';sh.show_shadows=False;sh.show_cavity=True
for mat in bpy.data.materials:
    if mat.use_nodes:
        ns=[n for n in mat.node_tree.nodes if n.type=='TEX_IMAGE' and n.image and n.image.colorspace_settings.name=='sRGB']
        if ns:mat.node_tree.nodes.active=ns[0]
for obj in scene.objects:
    if obj.type=='MESH':obj.hide_render=obj!=body and not obj.name.startswith('Sword_')
scene.render.resolution_x=1280;scene.render.resolution_y=720;scene.render.resolution_percentage=100;scene.render.image_settings.file_format='PNG'
rows={}
for label,angles in [('OLD',None),('Q',[-15,(.065,-.065,.045),(.045,-.065,.055)]),('R',[-15,(.06,-.065,.06),(.045,-.06,.05)]),('S',[-10,(.06,-.07,.04),(.045,-.065,.06)]),('T',[-20,(.06,-.07,.04),(.045,-.06,.065)])]:
    for n,m in stored.items():arm.pose.bones[n].matrix_basis=m
    bpy.context.view_layer.update()
    if angles:
        # Keep the nonintersecting metacarpal from the baseline; correct only
        # the phalanges by aiming their actual segments outside the closed fist.
        for n in (31,30):arm.pose.bones['Bone_%03d'%n].matrix_basis=Matrix.Identity(4)
        bpy.context.view_layer.update()
        rotate(32,(0,1,0),angles[0])
        for n,direction in [(31,angles[1]),(30,angles[2])]:
            pb=arm.pose.bones['Bone_%03d'%n];mat=pb.matrix.copy();origin=mat.translation.copy()
            swing=(pb.tail-pb.head).normalized().rotation_difference(delta@Vector(direction).normalized())
            pb.matrix=Matrix.Translation(origin)@swing.to_matrix().to_4x4()@Matrix.Translation(-origin)@mat
            bpy.context.view_layer.update()
    prop=bpy.data.objects['Prototype_SwordGrip'];bone=arm.data.bones['Bone_017'];center=Vector((.8483814,.14,.605))
    prop.matrix_basis=Matrix.Translation((0,-bone.length,0))@bone.matrix_local.inverted()@Matrix.Translation(center)@Quaternion(Vector((0,1,0)),-math.pi/2).to_matrix().to_4x4()
    bpy.context.view_layer.update()
    rows[label]={'angles':angles,'gripCenter':list(center),'metrics':metrics(),'geometry':thumb_geometry(arm,body),'rotations':{'Bone_%03d'%n:list(arm.pose.bones['Bone_%03d'%n].rotation_quaternion) for n in (32,31,30)}}
    focus=arm.matrix_world@arm.pose.bones['Bone_017'].head
    for view,off in [('front',Vector((.45,-1,.15))),('outer',Vector((1,-.25,.15))),('tip',arm.matrix_world.to_quaternion()@delta@Vector((0,0,-1)))]:
        camera.location=focus+off;camera.rotation_euler=(-off).to_track_quat('-Z','Y').to_euler();camera.data.ortho_scale=.72
        scene.render.filepath=str(out/(label+'-'+view+'.png'));bpy.ops.render.render(write_still=True)
assert hashlib.sha256(src.read_bytes()).hexdigest()==digest
(out/'variants.json').write_text(json.dumps(rows,indent=2),encoding='utf-8')
print('THUMB_VARIANTS_COMPLETE '+str(out),flush=True)
