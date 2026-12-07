"""Read-only world-space seam measurements of existing kit and a candidate."""
from pathlib import Path
import sys
import bpy

project,candidate=map(Path,sys.argv[sys.argv.index('--')+1:])
bpy.ops.wm.read_factory_settings(use_empty=True)
for path in (project/'Assets/Art/Characters/Generated/FemaleKit.fbx',candidate):
    bpy.ops.import_scene.fbx(filepath=str(path),use_anim=False,use_image_search=False)
for obj in bpy.context.scene.objects:
    if obj.type!='MESH' or not(obj.name in ('Top0_LOD0','Bottom0_LOD0','Boots0_LOD0') or obj.name.startswith('FemalePants_Kit42_LOD0')):continue
    points=[obj.matrix_world@v.co for v in obj.data.vertices]
    print(obj.name,'bounds',[(min(p[i] for p in points),max(p[i] for p in points)) for i in range(3)],flush=True)
    for low,high in ((.14,.20),(.20,.25),(.25,.31),(.31,.38),(.97,1.07)):
        sample=[p for p in points if low<=p.z<=high and p.x>=0]
        if sample:print((low,high),'points',len(sample),'x,y',[(min(p[i] for p in sample),max(p[i] for p in sample)) for i in range(2)],flush=True)
