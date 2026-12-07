"""Native source piece silhouettes/material colors, no generated concepts."""
import sys
from pathlib import Path
import bpy
from mathutils import Vector
sys.path.insert(0,str(Path(__file__).parent))
import HeroFitCoreV1212 as core
sources,output=map(lambda p:Path(p).resolve(),sys.argv[sys.argv.index('--')+1:])
if output.exists():raise RuntimeError('New output required')
output.mkdir(parents=True)
for name,token in (('Top','Teal_Aristocrat_Attire'),('Armor','Ivory_Sentinel_Armor'),('Boot','Brown_Buckle_Boot'),('Hair','Midnight_Gaze'),('Narrow','Silent_Gaze'),('Oval','Stoic_Bald_Gaze')):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    folder=next((sources/'Raw').glob('*'+token+'*texture*'));piece=core.single(core.load(folder/'Meshy_AI_model.fbx'),'MESH')
    material=bpy.data.materials.new('ProvidedColor');material.use_nodes=True;bsdf=material.node_tree.nodes.get('Principled BSDF');bsdf.inputs['Roughness'].default_value=.7
    tex=material.node_tree.nodes.new('ShaderNodeTexImage');tex.image=bpy.data.images.load(str(next(folder.glob('*_texture.png'))));material.node_tree.links.new(tex.outputs['Color'],bsdf.inputs['Base Color']);piece.data.materials.clear();piece.data.materials.append(material)
    scene=bpy.context.scene;scene.render.engine='CYCLES';scene.cycles.device='CPU';scene.cycles.samples=8;scene.cycles.use_denoising=False
    scene.render.threads_mode='FIXED';scene.render.threads=2;scene.render.resolution_x=512;scene.render.resolution_y=512;scene.render.resolution_percentage=100
    scene.render.image_settings.file_format='PNG';scene.render.image_settings.color_mode='RGB';scene.view_settings.view_transform='Standard'
    scene.world=bpy.data.worlds.new('Neutral');scene.world.use_nodes=True;scene.world.node_tree.nodes['Background'].inputs[0].default_value=(.07,.08,.11,1);scene.world.node_tree.nodes['Background'].inputs[1].default_value=.8
    def aim(obj):obj.rotation_euler=(-obj.location).to_track_quat('-Z','Y').to_euler()
    for label,pos,power in (('Key',(-3,-4,5),450),('Fill',(3,-2,2),200)):
        data=bpy.data.lights.new(label,'AREA');data.energy=power;data.shape='DISK';data.size=4;obj=bpy.data.objects.new(label,data);scene.collection.objects.link(obj);obj.location=pos;aim(obj)
    data=bpy.data.cameras.new('Raw');data.type='ORTHO';data.ortho_scale=1.15;camera=bpy.data.objects.new('Raw',data);scene.collection.objects.link(camera);scene.camera=camera
    for side,pos in [('front',(0,-4,0))]+([('side',(4,0,0))] if name=='Boot' else []):
        camera.location=pos;aim(camera);scene.render.filepath=str(output/(name+'-'+side+'.png'));bpy.ops.render.render(write_still=True)
    print('RAW_REVIEW',name,flush=True)
