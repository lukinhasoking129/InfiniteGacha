"""Original firearm and thrown-weapon meshes for the v063 modular kit.

Blender 4.4, additive outputs only. The v044 weapons/source remain untouched.
"""
import importlib.util
import math
import os
import sys

import bpy

HERE=os.path.dirname(os.path.abspath(__file__))
ROOT=os.path.abspath(os.path.join(HERE,"../.."))
spec=importlib.util.spec_from_file_location("character_slice_v044",os.path.join(HERE,"build_character_slice.py"))
base=importlib.util.module_from_spec(spec)
spec.loader.exec_module(base)
EQUIPMENT=os.path.join(ROOT,"Assets/Art/Equipment/Generated")
SOURCE=os.path.join(ROOT,"Assets/Art/Source/Blender/ExtraWeapons-v063.blend")


def firearm(name):
    surface=base.Surface(name)
    length={"Pistol":.35,"Musket":.91,"Rifle":.73}[name]
    stock=.12 if name=="Pistol" else .16
    # The grip crosses the palm at local origin; -Y is the muzzle axis.
    surface.tube([(0,.020,-.16),(0,.016,-.10),(0,-.005,-.035),(0,-.035,.005)],
                 [.025,.029,.033,.019],base.LEATHER,sides=12,depth=.66)
    surface.tube([(0,stock,.030),(0,.10,.040),(0,-.13,.040),
                  (0,-length+.08,.047)],
                 [.050,.050,.045,.028],base.LEATHER,sides=12,depth=.65)
    surface.tube([(0,-.09,.063),(0,-.31,.064),(0,-length,.064)],
                 [.027,.025,.022],base.METAL,sides=16,depth=1)
    surface.ring([(0,-length,.064),(0,-length-.025,.064)],
                 [(.030,.030),(.030,.030)],base.DARK,sides=16)
    surface.tube([(0,-.02,.012),(0,-.05,.014),(0,-.09,.030)],
                 [.023,.027,.023],base.GOLD,sides=12)
    surface.tube([(-.04,-.04,-.018),(-.04,-.085,-.025),
                  (.04,-.085,-.025),(.04,-.04,-.018)],
                 [.006]*4,base.METAL,sides=8)
    surface.tube([(0,-length+.035,.092),(0,-length+.035,.114)],
                 [.012,.004],base.METAL,sides=8)
    if name!="Pistol":
        surface.tube([(0,stock,.039),(0,stock+.06,.016),(0,stock+.12,-.004)],
                     [.052,.064,.048],base.LEATHER,sides=12,depth=.55)
        surface.tube([(0,-.10,.088),(0,-.16,.088)],
                     [.016,.011],base.GOLD,sides=8)
    if name=="Rifle":
        surface.tube([(0,-.16,.105),(0,-.19,.125),(0,-.25,.125)],
                     [.012,.013,.010],base.DARK,sides=8)
        surface.tube([(0,-.38,.092),(0,-.42,.082)],
                     [.021,.015],base.GOLD,sides=8)
    else:
        surface.tube([(0,-.16,.085),(0,-.19,.096)],
                     [.013,.009],base.GOLD,sides=8)
    return surface


def chakram():
    surface=base.Surface("Chakram")
    ring=[]
    for index in range(25):
        angle=2*math.pi*index/24
        ring.append((.19*math.cos(angle),0,.17+.19*math.sin(angle)))
    surface.tube(ring,[.026]*len(ring),base.METAL,sides=8,depth=.70)
    for index in range(8):
        angle=2*math.pi*index/8
        a=(.19*math.cos(angle),-.016,.17+.19*math.sin(angle))
        b=(.19*math.cos(angle+.19),-.016,.17+.19*math.sin(angle+.19))
        surface.tube([a,b],[.027,.027],base.GOLD,sides=6)
    surface.tube([(-.052,0,.03),(0,0,-.005),(.052,0,.03)],
                 [.010,.018,.010],base.LEATHER,sides=8)
    return surface


def main():
    names=("Pistol","Musket","Rifle","Chakram")
    outputs=[os.path.join(EQUIPMENT,name+".fbx") for name in names]
    if any(os.path.exists(path) for path in outputs+[SOURCE]) and "--replace-v063" not in sys.argv:
        raise FileExistsError("v063 weapon output already exists")
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)
    base.PALETTE=base.material()
    for index,name in enumerate(names):
        surface=chakram() if name=="Chakram" else firearm(name)
        obj=surface.object();obj.name=name
        bpy.ops.object.select_all(action="DESELECT")
        obj.select_set(True);bpy.context.view_layer.objects.active=obj
        bpy.ops.export_scene.fbx(filepath=outputs[index],use_selection=True,
                                 object_types={'MESH'},bake_anim=False,
                                 axis_forward='-Z',axis_up='Y',
                                 apply_scale_options='FBX_SCALE_UNITS',colors_type='LINEAR')
        obj.location.x=index*1.2
        print("V063_WEAPON "+name+" triangles="+
              str(sum(len(poly.vertices)-2 for poly in obj.data.polygons)))
    bpy.ops.file.pack_all()
    bpy.ops.wm.save_as_mainfile(filepath=SOURCE)
    print("V063_EXTRA_WEAPONS_OK "+str(len(names)))


if __name__=="__main__":main()
