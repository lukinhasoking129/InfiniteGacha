"""Read-only native landmarks for fitting copies to the existing animation rig."""
import hashlib,json,sys
from pathlib import Path
import bpy

project,sources,output=map(Path,sys.argv[sys.argv.index('--')+1:])
if output.exists():raise RuntimeError('New probe output required')
output.mkdir(parents=True)
paths={'GameFemale':project/'Assets/Art/Characters/Generated/FemaleKit.fbx',
       'GameMale':project/'Assets/Art/Characters/Generated/MaleKit.fbx'}
for sex,folder in (('Female','Meshy_AI_Bald_Armored_Sentinel_20261022_animate_ccbfacf2'),('Male','Meshy_AI_Azure_Sentinel_20261022_animate_e3c3a265')):
    paths[sex]=sources/'Rigs-r01'/folder/'Meshy_AI_Character_output.fbx'
for name,token in (('Hair','Midnight_Gaze'),('Narrow','Silent_Gaze'),('Oval','Stoic_Bald_Gaze'),('Top','Teal_Aristocrat_Attire'),('Pants','Teal_Tactical_Cargo_Pants'),('Boot','Brown_Buckle_Boot'),('Armor','Ivory_Sentinel_Armor')):
    paths[name]=next((sources/'Raw').glob('*'+token+'*texture*'))/'Meshy_AI_model.fbx'
report={}
for label,path in paths.items():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(path),use_anim=False,use_image_search=False,colors_type='LINEAR')
    entry={'path':str(path),'sha256':hashlib.sha256(path.read_bytes()).hexdigest(),'meshes':[],'bones':[]}
    for obj in bpy.context.scene.objects:
        if obj.type=='MESH':
            coords=[obj.matrix_world@v.co for v in obj.data.vertices];obj.data.calc_loop_triangles()
            entry['meshes'].append({'name':obj.name,'vertices':len(coords),'triangles':len(obj.data.loop_triangles),
                'bounds':[[min(p[i] for p in coords),max(p[i] for p in coords)] for i in range(3)],
                'groups':[g.name for g in obj.vertex_groups]})
        if obj.type=='ARMATURE':
            for bone in obj.data.bones:
                entry['bones'].append({'name':bone.name,'parent':bone.parent.name if bone.parent else None,
                    'head':list(obj.matrix_world@bone.head_local),'tail':list(obj.matrix_world@bone.tail_local),
                    'matrix':[list(row) for row in obj.matrix_world@bone.matrix_local]})
    report[label]=entry
    print(label,'bones',len(entry['bones']),'meshes',len(entry['meshes']),flush=True)
(output/'landmarks.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
