"""Render actual exported-source geometry, never a generated concept substitute."""
import bpy, os, math
from mathutils import Vector
ROOT=os.path.abspath(os.path.join(os.path.dirname(__file__),'../..'))
out=os.path.join(ROOT,'Docs/Visual-v044/Captures');os.makedirs(out,exist_ok=True)
for body in ('Male','Female'):
    bpy.ops.wm.open_mainfile(filepath=os.path.join(ROOT,'Assets/Art/Source/Blender',body+'Kit-v044.blend'))
    scene=bpy.context.scene
    scene.render.engine='CYCLES';scene.cycles.samples=32
    scene.render.resolution_x=800;scene.render.resolution_y=1000;scene.render.resolution_percentage=100
    scene.world.color=(.2,.2,.2);scene.view_settings.view_transform='Standard'
    scene.view_settings.look='Medium High Contrast' if 'Medium High Contrast' in [] else 'None'
    scene.render.image_settings.file_format='PNG';scene.render.film_transparent=False
    for name,loc,power,size in [('Key',(-3,-4,5),500,4),('Fill',(3,-2,3),220,3),('Rim',(0,2,4),550,2)]:
        data=bpy.data.lights.new(name,'AREA');data.energy=power;data.shape='DISK';data.size=size
        ob=bpy.data.objects.new(name,data);scene.collection.objects.link(ob);ob.location=loc;ob.rotation_euler=(Vector((0,0,1))-ob.location).to_track_quat('-Z','Y').to_euler()
    camera=bpy.data.objects.new('ReviewCamera',bpy.data.cameras.new('ReviewCamera'));scene.collection.objects.link(camera)
    camera.data.type='ORTHO';camera.data.ortho_scale=2.15;scene.camera=camera
    for label,loc in [('front',(0,-4,1.08)),('side',(4,0,1.08)),('back',(0,4,1.08))]:
        camera.location=loc;camera.rotation_euler=(Vector((0,0,.95))-camera.location).to_track_quat('-Z','Y').to_euler()
        scene.render.filepath=os.path.join(out,body+'-'+label+'-Blender.png');bpy.ops.render.render(write_still=True)
