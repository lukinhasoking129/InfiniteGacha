"""Original low-poly riding horse and tack for the v063 modular rider.

Blender 4.4; additive outputs only. Coordinates follow the v044 authoring
convention, with -Y forward and Z up. No external geometry or texture sources.
"""
import importlib.util
import os
import sys

import bpy

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, "../.."))
spec = importlib.util.spec_from_file_location("character_slice_v044", os.path.join(HERE, "build_character_slice.py"))
base = importlib.util.module_from_spec(spec)
spec.loader.exec_module(base)
FBX = os.path.join(ROOT, "Assets/Art/Characters/Generated/MountHorse.fbx")
BLEND = os.path.join(ROOT, "Assets/Art/Source/Blender/MountHorse-v063.blend")


def mesh_surfaces():
    hide = base.Surface("MountHide")
    hide.tube([(0,.68,.80),(0,.54,.82),(0,.28,.85),(0,-.10,.87),
               (0,-.42,.85),(0,-.60,.82)],
              [.26,.36,.39,.40,.35,.20],base.LEATHER,sides=24,depth=.84)
    hide.tube([(0,-.46,.85),(0,-.60,1.02),(0,-.72,1.25),
               (0,-.83,1.43),(0,-.91,1.47)],
              [.23,.24,.20,.16,.13],base.LEATHER,sides=20,depth=.88)
    hide.tube([(0,-.84,1.45),(0,-.96,1.44),(0,-1.12,1.38),
               (0,-1.29,1.35),(0,-1.36,1.35)],
              [.18,.23,.22,.17,.11],base.LEATHER,sides=20,depth=.76)
    for side in (-1,1):
        for y in (-.43,.44):
            x=side*.27
            hide.tube([(x,y,.72),(x+side*.018,y-.015,.55),
                       (x+side*.010,y-.025,.36),(x+side*.022,y-.045,.15),
                       (x+side*.025,y-.09,.065)],
                      [.105,.088,.070,.055,.075],base.LEATHER,sides=12,depth=1.0)
            hide.tube([(x+side*.025,y-.09,.070),(x+side*.025,y-.17,.056)],
                      [.076,.060],base.DARK,sides=10,depth=.58)
        hide.tube([(side*.12,-.87,1.51),(side*.14,-.90,1.62),
                   (side*.13,-.91,1.70)],
                  [.055,.041,.006],base.LEATHER,sides=10,depth=.65)
    hide.tube([(0,.62,.92),(0,.83,.88),(.01,1.00,.64),(.02,1.10,.41)],
              [.10,.085,.061,.005],base.HAIR,sides=12,depth=.76)
    hide.tube([(0,-1.30,1.27),(0,-1.37,1.23)],
              [.098,.11],base.DARK,sides=14,depth=.45)

    tack = base.Surface("MountTack")
    # Contoured saddle clears the rider's pelvis and spans the body length.
    tack.patch([[(-.39,.30,1.14),(0,.30,1.23),(.39,.30,1.14)],
                [(-.44,.06,1.18),(0,.06,1.29),(.44,.06,1.18)],
                [(-.40,-.30,1.13),(0,-.30,1.25),(.40,-.30,1.13)]],base.DARK)
    for side in (-1,1):
        x=side*.37
        tack.tube([(x,.19,1.16),(x,.19,.94),(x,.18,.70),(x,.18,.58)],
                  [.023,.020,.018,.022],base.DARK,sides=8)
        tack.tube([(x,.18,.58),(x+side*.07,.18,.58)],
                  [.022,.022],base.METAL,sides=8)
        tack.tube([(side*.21,-.94,1.48),(side*.24,-1.16,1.38),
                   (side*.18,-1.32,1.34)],
                  [.015,.015,.012],base.DARK,sides=8)
    tack.tube([(-.40,.02,1.10),(-.43,.02,.91),(-.36,.02,.75),
               (0,.02,.69),(.36,.02,.75),(.43,.02,.91),(.40,.02,1.10)],
              [.018]*7,base.GOLD,sides=8)

    eyes = base.Surface("MountEyes")
    for side in (-1,1):
        eyes.tube([(side*.201,-1.095,1.475),(side*.228,-1.105,1.465)],
                  [.043,.025],base.GLOW,sides=12,depth=.5)
    return [hide,tack,eyes]


def main():
    if (os.path.exists(FBX) or os.path.exists(BLEND)) and "--replace-v063" not in sys.argv:
        raise FileExistsError("v063 horse output already exists")
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)
    base.PALETTE=base.material()
    objects=[]
    for surface in mesh_surfaces():
        original=surface.object();original.name=surface.name+"_LOD0";objects.append(original)
        for lod,ratio in ((1,.55),(2,.28)):
            clone=original.copy();clone.data=original.data.copy();clone.name=surface.name+"_LOD"+str(lod)
            bpy.context.collection.objects.link(clone)
            bpy.context.view_layer.objects.active=clone
            dec=clone.modifiers.new("LOD simplification","DECIMATE");dec.ratio=ratio
            bpy.ops.object.modifier_apply(modifier=dec.name)
            objects.append(clone)
    for obj in bpy.context.selected_objects:obj.select_set(False)
    for obj in objects:obj.select_set(True)
    bpy.context.view_layer.objects.active=objects[0]
    bpy.ops.export_scene.fbx(filepath=FBX,use_selection=True,object_types={'MESH'},
                             bake_anim=False,axis_forward='-Z',axis_up='Y',
                             apply_scale_options='FBX_SCALE_UNITS',colors_type='LINEAR')
    for obj in objects:obj.hide_render=not obj.name.endswith("LOD0")
    bpy.ops.file.pack_all()
    bpy.ops.wm.save_as_mainfile(filepath=BLEND)
    print("V063_MOUNT_HORSE_OK meshes="+str(len(objects))+" tris="+
          str(sum(len(poly.vertices)-2 for obj in objects if obj.name.endswith("LOD0")
                  for poly in obj.data.polygons)))


if __name__=="__main__":main()
