"""Create isolated Goblin actions and neutral studio; no Unity integration."""
import bpy,sys,json,hashlib,math,argparse
from pathlib import Path
from mathutils import Vector,Matrix
sys.path.insert(0,str(Path(__file__).parent))
from motion import GoblinRig,v,qaxis
parser=argparse.ArgumentParser()
parser.add_argument('--project',required=True);parser.add_argument('--output',required=True)
args=parser.parse_args(sys.argv[sys.argv.index('--')+1:])
project=Path(args.project).resolve();out=Path(args.output).resolve()
if out.exists():raise RuntimeError('Output exists; use a new revision')
out.mkdir(parents=True)
folder=project/'Assets/Resources/CreaturesMeshyV106/Goblin'
source=folder/'Goblin.fbx'
sword_source=project/'Vendor/MeshyWeaponsV104/Sword/model.glb'
sources=[source,sword_source,*[folder/(n+'.png') for n in ('BaseColor','Normal','MetallicSmoothness')],project/'Assets/Scripts/MeshyCreatureView.cs',project/'Assets/Scripts/MeshyCreatureEquipment.cs']
hashes={str(p):hashlib.sha256(p.read_bytes()).hexdigest() for p in sources}
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(source),use_image_search=False)
arm=next(o for o in bpy.context.scene.objects if o.type=='ARMATURE')
meshes=sorted([o for o in bpy.context.scene.objects if o.type=='MESH'],key=lambda o:o.name)
assert len(arm.data.bones)==45 and len(meshes)==3
rest={b.name:[list(row) for row in b.matrix_local] for b in arm.data.bones}
geom={o.name:hashlib.sha256(b''.join(bytes(v.co) if False else str(tuple(v.co)).encode() for v in o.data.vertices)).hexdigest() for o in meshes}
rig=GoblinRig(arm)
scene=bpy.context.scene;scene.render.fps=30
clips=[('Idle',72),('Walk',32),('Run',18),('SwordSlash',36),('Hit',21),('Collapse',54)]
metadata=[]
for name,frames in clips:
    action=bpy.data.actions.new('Goblin_'+name)
    action.use_fake_user=True
    arm.animation_data_create();arm.animation_data.action=action
    for f in range(frames+1):
        scene.frame_set(f+1);rig.pose(name,f/30)
        # Revision rig resolves body contact and re-solves supports before baking.
        rig.key(f+1)
    for fc in action.fcurves:
        for k in fc.keyframe_points:k.interpolation='LINEAR'
    metadata.append({'name':name,'action':action.name,'frames':frames,'fps':30,'duration':frames/30,'loop':name in ('Idle','Walk','Run')})
    print('BAKED '+name,flush=True)
# Export only deform rig and its unchanged meshes, without studio/weapon/helpers.
arm.animation_data.action=bpy.data.actions['Goblin_Idle']
scene.frame_set(1)
bpy.ops.object.select_all(action='DESELECT')
for o in [arm,*meshes]:o.select_set(True)
bpy.context.view_layer.objects.active=arm
bpy.ops.export_scene.fbx(filepath=str(out/'Goblin_Prototype.fbx'),use_selection=True,object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_UNITS',add_leaf_bones=False,bake_anim=True,bake_anim_use_all_actions=True,bake_anim_use_nla_strips=False,bake_anim_simplify_factor=0.0,path_mode='AUTO',mesh_smooth_type='FACE')
# Explicit external PBR references, equivalent source maps without changing Unity materials.
mat=bpy.data.materials.new('Prototype_Goblin_OriginalPBR');mat.use_nodes=True
nodes=mat.node_tree.nodes;links=mat.node_tree.links;bs=nodes.get('Principled BSDF')
bs.inputs['Roughness'].default_value=.72
for name in ('BaseColor','Normal','MetallicSmoothness'):
    image=bpy.data.images.load(str(folder/(name+'.png')),check_existing=True)
    tex=nodes.new('ShaderNodeTexImage');tex.image=image
    if name=='BaseColor':links.new(tex.outputs['Color'],bs.inputs['Base Color'])
    elif name=='Normal':
        image.colorspace_settings.name='Non-Color';normal=nodes.new('ShaderNodeNormalMap')
        links.new(tex.outputs['Color'],normal.inputs['Color']);links.new(normal.outputs['Normal'],bs.inputs['Normal'])
    else:
        image.colorspace_settings.name='Non-Color'
        separate=nodes.new('ShaderNodeSeparateColor');links.new(tex.outputs['Color'],separate.inputs['Color'])
        links.new(separate.outputs['Red'],bs.inputs['Metallic'])
        invert=nodes.new('ShaderNodeMath');invert.operation='SUBTRACT';invert.inputs[0].default_value=1
        links.new(tex.outputs['Alpha'],invert.inputs[1]);links.new(invert.outputs[0],bs.inputs['Roughness'])
for o in meshes:
    o.data.materials.clear();o.data.materials.append(mat);o.hide_render=not o.name.endswith('LOD0')
# Owned sword, at the same subtree weighted centroid criterion as the game builder.
body=next(o for o in meshes if o.name.endswith('LOD0'))
hand=arm.pose.bones['Bone_017']
desc={b.name for b in arm.data.bones if b==arm.data.bones['Bone_017'] or arm.data.bones['Bone_017'] in b.parent_recursive}
indices={g.index for g in body.vertex_groups if g.name in desc}
total=0.;center=v((0,0,0))
for vert in body.data.vertices:
    w=sum(g.weight for g in vert.groups if g.group in indices)
    if w>=.2:center+=(body.matrix_world@vert.co)*w;total+=w
center/=total
# Subtree centroid includes long fingers; calibrate the cylinder at the palm,
# not below the fingertips. No source mesh, hand weights or game socket changes.
center.z+=.055
before=set(bpy.context.scene.objects)
bpy.ops.import_scene.gltf(filepath=str(sword_source))
weapon_objects=[o for o in bpy.context.scene.objects if o not in before]
for o in weapon_objects:
    if o.type=='MESH':o.hide_render=not o.name.endswith('LOD0')
# GLB names include original prefix; select largest mesh as LOD0.
weapon_meshes=[o for o in weapon_objects if o.type=='MESH']
counts=sorted(weapon_meshes,key=lambda o:len(o.data.polygons),reverse=True)
for i,o in enumerate(counts):o.hide_render=i!=0
prop=bpy.data.objects.new('Prototype_SwordGrip',None);scene.collection.objects.link(prop)
for o in weapon_objects:
    if o.parent not in weapon_objects:
        old=o.matrix_world.copy();o.parent=prop;o.matrix_world=old
prop.parent=arm;prop.parent_type='BONE';prop.parent_bone='Bone_017'
bind=(arm.matrix_world@arm.data.bones['Bone_017'].matrix_local).inverted()@Matrix.Translation(center)
prop.matrix_parent_inverse=Matrix.Identity(4)
prop.matrix_basis=Matrix.Translation((0,-arm.data.bones['Bone_017'].length,0))@bind@qaxis((0,1,0),90).to_matrix().to_4x4()
# Match existing actor scale; no deformation or geometry scaling is baked into rig.
actor=bpy.data.objects.new('PreviewActor_NotExported',None);scene.collection.objects.link(actor)
arm.parent=actor;actor.scale=(.78,.78,.72)
if scene.world is None:scene.world=bpy.data.worlds.new('PrototypeWorld')
scene.world.color=(.23,.23,.23)
world=scene.world;world.use_nodes=True
world.node_tree.nodes['Background'].inputs[0].default_value=(.36,.4,.46,1)
world.node_tree.nodes['Background'].inputs[1].default_value=.65
def surface(name,color,roughness=1):
    m=bpy.data.materials.new(name);m.diffuse_color=(*color,1);m.use_nodes=True
    s=m.node_tree.nodes.get('Principled BSDF');s.inputs['Base Color'].default_value=(*color,1);s.inputs['Roughness'].default_value=roughness
    return m
bpy.ops.mesh.primitive_plane_add(size=200,location=(0,0,-.012))
floor=bpy.context.object;floor.name='ReferenceFloor_NotExported'
fm=surface('Neutral floor',(.24,.27,.30))
nodes=fm.node_tree.nodes;links=fm.node_tree.links
check=nodes.new('ShaderNodeTexChecker');check.inputs['Color1'].default_value=(.24,.27,.30,1);check.inputs['Color2'].default_value=(.29,.32,.35,1);check.inputs['Scale'].default_value=2
coords=nodes.new('ShaderNodeTexCoord');links.new(coords.outputs['Object'],check.inputs['Vector']);links.new(check.outputs['Color'],nodes.get('Principled BSDF').inputs['Base Color'])
floor.data.materials.append(fm)
def area(name,position,energy,size):
    data=bpy.data.lights.new(name,'AREA');data.energy=energy;data.shape='DISK';data.size=size
    obj=bpy.data.objects.new(name,data);scene.collection.objects.link(obj);obj.location=position
    obj.rotation_euler=(v((0,0,.8))-obj.location).to_track_quat('-Z','Y').to_euler()
area('Neutral key',(-3,-4,6),650,4)
area('Soft fill',(4,-1,3),250,4)
area('Soft separation',(0,3,4),350,3)
camera_data=bpy.data.cameras.new('ReviewCamera');camera=bpy.data.objects.new('ReviewCamera',camera_data);scene.collection.objects.link(camera)
camera.location=(3.0,-4.4,2.4)
camera.rotation_euler=(v((0,0,.85))-camera.location).to_track_quat('-Z','Y').to_euler()
camera_data.type='ORTHO';camera_data.ortho_scale=2.8;scene.camera=camera
scene.render.engine='CYCLES' if False else 'BLENDER_EEVEE_NEXT'
scene.render.resolution_x=1280;scene.render.resolution_y=720;scene.render.resolution_percentage=100
scene.render.image_settings.file_format='PNG'
scene.render.film_transparent=False
scene.view_settings.view_transform='Standard';scene.view_settings.look='Medium High Contrast' if False else 'None'
scene.view_settings.exposure=0;scene.view_settings.gamma=1
if hasattr(scene,'eevee'):scene.eevee.taa_render_samples=16
scene.render.use_file_extension=True
for o in bpy.context.selected_objects:o.select_set(False)
arm.select_set(True);bpy.context.view_layer.objects.active=arm
arm.animation_data.action=bpy.data.actions['Goblin_Idle'];scene.frame_set(1)
bpy.ops.wm.save_as_mainfile(filepath=str(out/'Goblin_Review.blend'),check_existing=False)
for p,h in hashes.items():assert hashlib.sha256(Path(p).read_bytes()).hexdigest()==h,p
assert rest=={b.name:[list(row) for row in b.matrix_local] for b in arm.data.bones}
receipt={'sourceHashes':hashes,'clips':metadata,'bones':45,'meshes':[o.name for o in meshes],'sword':'Sword from admitted V104 package','gripCenterRest':list(center),'maximumAnalyticIKSolveError':rig.max_error,'maximumWristAngleChangeRadians':rig.max_wrist_angle_change,'maximumGroundCorrection':rig.max_ground_correction,'revision':'v0.112.1 wrist/forward gaze/supported forward collapse; authored slash roll','scope':'Local prototype only; Unity compatibility and human approval pending; no source/gameplay/save writes'}
(out/'authoring-receipt.json').write_text(json.dumps(receipt,indent=2),encoding='utf-8')
print('AUTHORING_COMPLETE '+str(out),flush=True)
