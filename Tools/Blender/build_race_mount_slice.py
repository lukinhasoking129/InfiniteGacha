"""Additive v063 race and mounted-rider meshes for Blender 4.4.

The v044 sources, FBX files and animation library are deliberately untouched.
Run from the repository with Blender --background --factory-startup --python.
"""
import argparse
import importlib.util
import os
import sys

import bpy

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, "../.."))
SOURCE = os.path.join(ROOT, "Assets/Art/Source/Blender")
CHARACTERS = os.path.join(ROOT, "Assets/Art/Characters/Generated")
SCRIPT = os.path.join(HERE, "build_character_slice.py")

spec = importlib.util.spec_from_file_location("character_slice_v044", SCRIPT)
base = importlib.util.module_from_spec(spec)
spec.loader.exec_module(base)


def options():
    parser = argparse.ArgumentParser()
    parser.add_argument("--variants", default="dwarf,mounted-human,fae,sylvan,beastkin,draconid,revenant,demonkin")
    parser.add_argument("--replace-v063", action="store_true",
                        help="Replace only the requested v063 outputs owned by this script")
    return parser.parse_args(sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else [])


def dwarf_head(female):
    surface = base.Surface("DwarfHeadDetail")
    if female:
        # Two heavy side braids hang clear of the cheeks and equipment sockets.
        for side in (-1, 1):
            x = side * .086
            surface.tube([(x, .005, 1.764), (x + side * .017, .017, 1.718),
                          (x + side * .016, .013, 1.654),
                          (x + side * .010, .014, 1.575),
                          (x + side * .007, .018, 1.51)],
                         [.018, .024, .026, .019, .002], base.HAIR, "Head", 12)
            surface.ring([(x + side * .010, .014, 1.573),
                          (x + side * .010, .014, 1.552)],
                         [(.020, .020), (.018, .018)], base.GOLD, "Head", 10)
    else:
        # Five tapered locks form a complete beard silhouette, not a stock cube.
        for index in range(5):
            x = (index - 2) * .027
            end = 1.485 if index == 2 else 1.52 if abs(index - 2) == 1 else 1.565
            surface.tube([(x, -.078, 1.626), (x * 1.05, -.095, 1.600),
                          (x * 1.12, -.098, 1.555), (x * 1.20, -.079, end)],
                         [.015, .021, .020, .002], base.HAIR, "Head", 12)
        for side in (-1, 1):
            x = side * .078
            surface.tube([(x, -.052, 1.675), (x + side * .014, -.065, 1.630),
                          (x + side * .009, -.078, 1.576)],
                         [.012, .017, .003], base.HAIR, "Head", 10)
    return surface


def riding_guards():
    surface = base.Surface("RiderGuards")
    for side, side_name in ((-1, "Left"), (1, "Right")):
        x = side * .103
        # Separate thigh guards use the existing skin weights and follow the seat.
        surface.ring([(x, -.010, .955), (x, -.015, .900),
                      (x, -.018, .840), (x, -.016, .810)],
                     [(.062, .066), (.068, .073), (.066, .072), (.057, .060)],
                     base.LEATHER, side_name + "UpperLeg", sides=16)
        surface.ring([(x, -.079, .874), (x, -.081, .845)],
                     [(.061, .010), (.058, .010)],
                     base.GOLD, side_name + "UpperLeg", sides=12)
    return surface


def fae_wings():
    wing = base.Surface("FaeWings")
    for side in (-1, 1):
        # Two independent, swept lobes per side are visible from front and back.
        # Each membrane follows the chest rig, never the equipment sockets.
        for upper in (True, False):
            height = 1.69 if upper else 1.30
            tip = 1.95 if upper else 1.13
            points = [(side*.12,.13,1.45), (side*.30,.23,height),
                      (side*.62,.31,tip), (side*.80,.35,tip+(.025 if upper else -.015)),
                      (side*.67,.32,height+(.07 if upper else -.07)),
                      (side*.34,.22,1.42 if upper else 1.30)]
            center=(side*.47,.28,(height+tip+1.45)/3)
            middle=wing.vertex(center,base.GLOW,bone="Chest")
            edge=[wing.vertex(point,base.GLOW,bone="Chest") for point in points]
            for index in range(len(edge)):
                a,b=edge[index],edge[(index+1)%len(edge)]
                wing.f.append((middle,a,b));wing.f.append((middle,b,a))
            for spoke in (points[2],points[3],points[4]):
                wing.tube([points[0],(side*.40,.24,(1.45+spoke[2])/2),spoke],
                          [.007,.006,.002],base.GOLD,"Chest",6)
    return wing


def sylvan_ears():
    ears=base.Surface("SylvanEars")
    for side in (-1,1):
        ears.tube([(side*.077,-.007,1.724),(side*.107,-.013,1.747),
                   (side*.161,-.009,1.792),(side*.242,.008,1.873)],
                  [.019,.033,.024,.002],base.SKIN,"Head",12,depth=.58)
        # Recessed inner cartilage adds readable shape in the close profile.
        ears.patch([[(side*.102,-.030,1.742),(side*.140,-.032,1.775),
                     (side*.214,-.015,1.846)],
                    [(side*.105,-.031,1.728),(side*.145,-.031,1.758),
                     (side*.214,-.016,1.846)]],base.HAIR,"Head")
    return ears


def beastkin_traits():
    traits=base.Surface("BeastkinTraits")
    for side in (-1,1):
        # Broad lynx-like ears are backed by smaller dark inner planes.
        traits.tube([(side*.058,.018,1.781),(side*.095,.025,1.836),
                     (side*.159,.048,1.929),(side*.184,.053,1.994)],
                    [.024,.037,.027,.002],base.HAIR,"Head",12,depth=.60)
        traits.patch([[(side*.090,-.011,1.832),(side*.136,-.002,1.900),
                       (side*.181,.038,1.980)],
                      [(side*.087,-.012,1.821),(side*.140,-.003,1.874),
                       (side*.181,.039,1.980)]],base.DARK,"Head")
        traits.tube([(side*.052,-.050,1.663),(side*.105,-.061,1.647),
                     (side*.127,-.052,1.611)],
                    [.012,.019,.002],base.HAIR,"Head",8)
    traits.tube([(0,.085,.96),(0,.19,.86),(.015,.34,.82),
                 (.025,.47,.92),(.030,.54,1.10),(.015,.53,1.21)],
                [.050,.058,.056,.049,.071,.003],base.HAIR,"Hips",12)
    return traits


def draconid_traits():
    traits=base.Surface("DraconidTraits")
    for side in (-1,1):
        traits.tube([(side*.068,.032,1.783),(side*.087,.076,1.850),
                     (side*.143,.100,1.943),(side*.188,.118,2.049)],
                    [.026,.039,.027,.002],base.WHITE,"Head",12,depth=.82)
    traits.tube([(0,.09,.96),(0,.27,.84),(.016,.48,.70),
                 (.024,.67,.59),(.027,.81,.54)],
                [.060,.073,.065,.041,.002],base.DARK,"Hips",12)
    for index in range(4):
        y=.20+index*.16;z=.88-index*.105
        traits.tube([(0,y,z),(0,y+.026,z+.095),(0,y+.050,z+.140)],
                    [.026,.030,.002],base.METAL,"Hips",8)
    for side in (-1,1):
        traits.tube([(side*.105,.095,1.41),(side*.131,.14,1.51),
                     (side*.15,.17,1.59)],
                    [.025,.021,.002],base.METAL,"Chest",8)
    return traits


def revenant_traits():
    traits=base.Surface("RevenantTraits")
    # Bone brow plate and four broken crown spurs; skin/eyes remain readable.
    traits.patch([[(-.076,-.080,1.740),(0,-.091,1.749),(.076,-.080,1.740)],
                  [(-.066,-.082,1.757),(0,-.090,1.766),(.066,-.082,1.757)]],
                 base.WHITE,"Head")
    for side in (-1,1):
        for offset in (.038,.075):
            traits.tube([(side*offset,.016,1.795),(side*(offset+.015),.027,1.854),
                         (side*(offset+.037),.045,1.935)],
                        [.017,.019,.002],base.WHITE,"Head",8)
        # Ripped mantle strips form an unmistakable vertical silhouette.
        x=side*.16
        traits.patch([[(x,.105,1.44),(x+side*.08,.130,1.44)],
                      [(x+side*.025,.18,1.02),(x+side*.12,.21,1.00)],
                      [(x+side*.010,.25,.68),(x+side*.16,.29,.58)]],
                     base.DARK,"Chest")
        traits.tube([(side*.17,.06,1.46),(side*.24,.11,1.53),
                     (side*.29,.15,1.60)],
                    [.023,.022,.002],base.WHITE,"Chest",8)
    return traits


def demonkin_traits():
    traits=base.Surface("DemonkinTraits")
    for side in (-1,1):
        traits.tube([(side*.066,.021,1.790),(side*.096,.061,1.865),
                     (side*.136,.083,1.935),(side*.174,.070,1.983),
                     (side*.179,.025,2.025)],
                    [.027,.036,.030,.017,.002],base.DARK,"Head",12)
        traits.patch([[(side*.13,.14,1.44),(side*.32,.21,1.55),(side*.51,.27,1.66)],
                      [(side*.15,.16,1.41),(side*.30,.22,1.33),(side*.49,.29,1.36)]],
                     base.DARK,"Chest")
    traits.tube([(0,.10,.97),(0,.22,.85),(.014,.43,.76),
                 (.015,.61,.86),(.012,.73,.91)],
                [.042,.053,.046,.036,.006],base.DARK,"Hips",12)
    # Spade tip, distinct from the beastkin plume and draconid spine.
    traits.patch([[(-.072,.70,.91),(0,.72,1.02),(.072,.70,.91)],
                  [(-.043,.81,.90),(0,.84,.96),(.043,.81,.90)]],
                 base.DARK,"Hips")
    return traits


def character_surfaces(female, variant):
    body, head = base.skin_mesh(female)
    faces = [head] + [base.skin_mesh(female, i)[1] for i in range(1, 6)]
    wardrobe = [base.clothes(female, i) for i in range(12)]
    surfaces = ([body] + faces + [base.hair(i, female) for i in range(10)] +
                [item[0] for item in wardrobe] +
                [item[1] for item in wardrobe[:6]] +
                [item[2] for item in wardrobe[:3]] +
                [base.armor_lining(female), wardrobe[0][3],
                 base.armour(female), base.flexible_armour(female, False),
                 base.flexible_armour(female, True), base.cargo()])
    detail={"dwarf":lambda:dwarf_head(female),"mounted-human":riding_guards,
            "fae":fae_wings,"sylvan":sylvan_ears,"beastkin":beastkin_traits,
            "draconid":draconid_traits,"revenant":revenant_traits,"demonkin":demonkin_traits}
    surfaces.append(detail[variant]())
    return surfaces


def produce(variant, female, replace):
    label = {"dwarf":"Dwarf","mounted-human":"Rider","fae":"Fae",
             "sylvan":"Sylvan","beastkin":"Beastkin","draconid":"Draconid",
             "revenant":"Revenant","demonkin":"Demonkin"}[variant] + ("Female" if female else "Male")
    fbx = os.path.join(CHARACTERS, label + "Kit.fbx")
    blend = os.path.join(SOURCE, label + "-v063.blend")
    if not replace and (os.path.exists(fbx) or os.path.exists(blend)):
        raise FileExistsError("v063 output already exists: " + label)
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)
    for datablocks in (bpy.data.meshes, bpy.data.armatures, bpy.data.actions):
        for block in list(datablocks):
            if block.users == 0:
                datablocks.remove(block)
    base.PALETTE = base.material()
    rig = base.skeleton()
    rig["kit_version"] = "0.63.0"
    rig["species"] = {"dwarf":"Dwarf","mounted-human":"Human",
                      "fae":"Fae","sylvan":"Sylvan","beastkin":"Beastkin",
                      "draconid":"Draconid","revenant":"Revenant",
                      "demonkin":"Demonkin"}[variant]
    rig["rider"] = variant == "mounted-human"
    objects = base.export_meshes(rig, character_surfaces(female, variant), fbx)
    bpy.ops.file.pack_all()
    bpy.ops.wm.save_as_mainfile(filepath=blend)
    names = [o.name for o in objects if o.type == "MESH"]
    print("V063_CHARACTER " + label + " " + str(len(names)) + " meshes " + fbx)


def main():
    args = options()
    requested = set(args.variants.split(","))
    if not requested or requested - {"dwarf", "mounted-human", "fae", "sylvan", "beastkin", "draconid", "revenant", "demonkin"}:
        raise ValueError("Allowed variants: dwarf,mounted-human,fae,sylvan,beastkin,draconid,revenant,demonkin")
    for variant in ("dwarf", "mounted-human", "fae", "sylvan", "beastkin", "draconid", "revenant", "demonkin"):
        if variant in requested:
            for female in (False, True):
                produce(variant, female, args.replace_v063)


if __name__ == "__main__":
    main()
