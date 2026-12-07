"""Native diagnostic of the two converted copies, not new game animations."""
import json,math,sys
from pathlib import Path
import bpy
from mathutils import Vector,Quaternion
sys.path.insert(0,str(Path(__file__).parent))
import HeroFitCoreV1212 as core

bodies,sources,output=map(Path,sys.argv[sys.argv.index('--')+1:])
bodies,sources,output=bodies.resolve(),sources.resolve(),output.resolve()
if output.exists():raise RuntimeError('New render output required')
output.mkdir(parents=True);report={}
for sex,folder in (('Female','Meshy_AI_Bald_Armored_Sentinel_20261022_animate_ccbfacf2'),('Male','Meshy_AI_Azure_Sentinel_20261022_animate_e3c3a265')):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    imported=core.load(bodies/sex/(sex+'Base42.fbx'));body=core.single(imported,'MESH');rig=core.single(imported,'ARMATURE')
    material=bpy.data.materials.new('ProvidedColor.Diagnostic');material.use_nodes=True
    bsdf=material.node_tree.nodes.get('Principled BSDF');bsdf.inputs['Roughness'].default_value=.75
    texture=material.node_tree.nodes.new('ShaderNodeTexImage');texture.image=bpy.data.images.load(str(sources/'Rigs-r01'/folder/'Meshy_AI_texture_0.png'))
    material.node_tree.links.new(texture.outputs['Color'],bsdf.inputs['Base Color']);body.data.materials.clear();body.data.materials.append(material)
    scene=bpy.context.scene;scene.render.engine='CYCLES';scene.cycles.device='CPU';scene.cycles.samples=10
    scene.render.threads_mode='FIXED';scene.render.threads=2;scene.render.resolution_x=600;scene.render.resolution_y=720
    scene.render.resolution_percentage=100;scene.render.image_settings.file_format='PNG';scene.render.image_settings.color_mode='RGB';scene.render.image_settings.compression=80
    scene.view_settings.view_transform='Standard';scene.world=bpy.data.worlds.new('Neutral');scene.world.use_nodes=True
    scene.world.node_tree.nodes['Background'].inputs[0].default_value=(.04,.055,.08,1);scene.world.node_tree.nodes['Background'].inputs[1].default_value=.7
    def aim(obj,p):obj.rotation_euler=(Vector(p)-obj.location).to_track_quat('-Z','Y').to_euler()
    for label,power,pos,size in (('Key',450,(-3,-4,5),4),('Fill',200,(3,-1,3),3),('Rim',300,(0,3,4),3)):
        data=bpy.data.lights.new(label,'AREA');data.energy=power;data.shape='DISK';data.size=size
        obj=bpy.data.objects.new(label,data);scene.collection.objects.link(obj);obj.location=pos;aim(obj,(0,0,1))
    data=bpy.data.cameras.new('Review');data.type='ORTHO';camera=bpy.data.objects.new('Review',data);scene.collection.objects.link(camera);scene.camera=camera
    def reset():
        for bone in rig.pose.bones:bone.matrix_basis.identity()
        bpy.context.view_layer.update()
    def rotate(name,axis,angle):
        bone=rig.pose.bones[name];local=(rig.matrix_world.to_3x3()@bone.bone.matrix_local.to_3x3()).inverted()@Vector(axis)
        bone.rotation_mode='QUATERNION';bone.rotation_quaternion=Quaternion(local.normalized(),math.radians(angle))
    cases=[('Rest',[],(0,0,.92),2.05,('front','side')),
           ('Raised',[('LeftUpperArm',(0,1,0),65),('RightUpperArm',(0,1,0),-65)],(0,0,1.18),1.45,('front',)),
           ('Knee',[('LeftUpperLeg',(1,0,0),-45),('LeftLowerLeg',(1,0,0),90)],(0,0,.65),1.45,('side',)),
           ('RightHand',[],(.36,-.06,.90),.25,('front','back')),
           ('RightGrip',[("Right"+f+s,(1,0,0),a) for f in ('Index','Middle','Ring','Little') for s,a in (('Proximal',60),('Distal',45))],(.36,-.06,.90),.25,('front','back'))]
    samples=[]
    for label,rotations,target,scale,views in cases:
        reset()
        for name,axis,angle in rotations:rotate(name,axis,angle)
        bpy.context.view_layer.update()
        for view in views:
            camera.location=Vector(target)+Vector((0,-4,0) if view=='front' else (0,4,0) if view=='back' else (4,0,0));data.ortho_scale=scale;aim(camera,target)
            name=sex+'-'+label+'-'+view+'.png';scene.render.filepath=str(output/name);bpy.ops.render.render(write_still=True);samples.append(name)
        print('BODY_REVIEW',sex,label,flush=True)
    reset();report[sex]={'source':str(bodies/sex/(sex+'Base42.fbx')),'images':samples,'scope':'Supplied base/colant converted copy, unchanged game42 rest and linear skinning. Synthetic diagnostic rotations, no new animation approved. Neutral supplied BaseColor, not final PBR/Unity or grip approval.'}
    (output/'review.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
