"""Lighter COPIES of legacy armor/lining LOD0 for the new body prefabs only.

Protected kit masters and their LOD1/2 are never changed. Morph displacements
are interpolated from the original authored surfaces, not fabricated names.
"""
import json,sys
from pathlib import Path
import bpy
from mathutils.bvhtree import BVHTree
from mathutils.geometry import barycentric_transform
sys.path.insert(0,str(Path(__file__).parent))
import HeroFitCoreV1212 as core

project,output=map(lambda p:Path(p).resolve(),sys.argv[sys.argv.index('--')+1:])
if output.exists():raise RuntimeError('New fallback destination required')
output.mkdir(parents=True);owner=core.pipeline(project);report={}
for sex in ('Male','Female'):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    path=project/('Assets/Art/Characters/Generated/'+sex+'Kit.fbx');before=core.digest(path)
    original=core.load(path);rig=core.single(original,'ARMATURE');rig.data.pose_position='REST';parts=[];stats=[]
    for prefix in ('ArmorHeavy','ArmorMedium','TopLining','Bottom0','Boots0','Belt'):
        source=next(o for o in original if o.type=='MESH' and o.name==prefix+'_LOD0')
        basis=[v.co.copy() for v in source.data.vertices];source.data.calc_loop_triangles()
        triangles=[tuple(t.vertices) for t in source.data.loop_triangles];tree=BVHTree.FromPolygons(basis,triangles,all_triangles=True)
        shapes={k.name:[v.co.copy() for v in k.data] for k in source.data.shape_keys.key_blocks if k.name!='Basis'}
        piece=core.clone_mesh(source,prefix+'_LOD0.Derived');piece.shape_key_clear();owner.select_only([piece],piece)
        mod=piece.modifiers.new('BudgetedFallbackLOD0','DECIMATE');mod.ratio=.58;mod.use_collapse_triangulate=True
        while piece.modifiers.find(mod.name)>0:bpy.ops.object.modifier_move_up(modifier=mod.name)
        bpy.ops.object.modifier_apply(modifier=mod.name)
        weights=owner.normalize_and_validate(piece,{b.name for b in rig.data.bones},4)
        piece.shape_key_add(name='Basis')
        for name,values in shapes.items():
            shape=piece.shape_key_add(name=name)
            for point,vertex in zip(shape.data,piece.data.vertices):
                hit,normal,index,distance=tree.find_nearest(vertex.co);a,b,c=triangles[index]
                projected=barycentric_transform(hit,basis[a],basis[b],basis[c],values[a],values[b],values[c])
                point.co=vertex.co+projected-hit
        piece.data.calc_loop_triangles();count=len(piece.data.loop_triangles)
        lower=next(o for o in original if o.type=='MESH' and o.name==prefix+'_LOD1');lower.data.calc_loop_triangles()
        if not len(triangles)>count>len(lower.data.loop_triangles):raise RuntimeError('LOD0 must remain above untouched LOD1: '+prefix)
        stats.append({'name':prefix+'_LOD0','originalTriangles':len(triangles),'triangles':count,'untouchedLOD1':len(lower.data.loop_triangles),'morphs':list(shapes),'weights':weights})
        parts.append(piece)
    # Avoid duplicate names during export, while preserving source object names in memory.
    for obj in original:
        if obj.type=='MESH':obj.name='ReadOnly.'+obj.name
    for piece,item in zip(parts,stats):piece.name=piece.data.name=item['name']
    fbx=output/(sex+'Fallbacks.fbx');core.export(fbx,parts+[rig],parts[0],owner)
    if core.digest(path)!=before:raise RuntimeError('Master changed')
    report[sex]={'fbx':str(fbx),'sha256':core.digest(fbx),'source':str(path),'sourceSha256':before,'parts':stats}
(output/'prepared.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
print('FALLBACK_COPIES_PREPARED',json.dumps(report),flush=True)
