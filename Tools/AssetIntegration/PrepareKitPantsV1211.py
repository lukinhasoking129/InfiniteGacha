"""New female pants candidate on the UNCHANGED game42 skeleton.

Uses the existing transfer pipeline. Does not rename Meshy70, change clips,
overwrite source FBXs or hide bad fit on the new Meshy base. Target here is the
existing fully-clothed kit, whose lower slot supplies the visible legs.
"""
import hashlib
import importlib.util
import json
from pathlib import Path
import sys

import bpy
import bmesh
from mathutils import Matrix, Vector
from mathutils.bvhtree import BVHTree

project, sources, output = map(Path,sys.argv[sys.argv.index('--')+1:])
project,sources,output = project.resolve(),sources.resolve(),output.resolve()
if output.exists():
    raise RuntimeError('NEW candidate output required')
kit = project/'Assets/Art/Characters/Generated/FemaleKit.fbx'
raw = sources/'Raw/Meshy_AI_Teal_Tactical_Cargo_Pants_20261022_texture_1dac5450/Meshy_AI_model.fbx'
transfer_script = project/'Tools/Blender/transfer_weights.py'
digests = {str(p):hashlib.sha256(p.read_bytes()).hexdigest() for p in (kit,raw,transfer_script)}
output.mkdir(parents=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(kit),use_anim=False,use_image_search=False,colors_type='LINEAR')
donors = [o for o in bpy.context.scene.objects if o.type=='MESH' and o.name=='Bottom0_LOD0']
if len(donors)!=1:
    raise RuntimeError('Exact game donor absent/ambiguous')
donor = donors[0]
tree = BVHTree.FromPolygons([donor.matrix_world@v.co for v in donor.data.vertices],
                           [tuple(p.vertices) for p in donor.data.polygons])
before = set(bpy.data.objects)
bpy.ops.import_scene.fbx(filepath=str(raw),use_anim=False,use_image_search=False,colors_type='LINEAR')
pieces = [o for o in set(bpy.data.objects)-before if o.type=='MESH']
if len(pieces)!=1:
    raise RuntimeError('Explicit raw pants required')
piece = pieces[0]
uv_before = [tuple(loop.uv) for loop in piece.data.uv_layers.active.data]
coords = [piece.matrix_world@v.co for v in piece.data.vertices]
zlow,zhigh = min(p.z for p in coords),max(p.z for p in coords)
def interpolate(z, knots):
    for (a,av),(b,bv) in zip(knots,knots[1:]):
        if z<=b:return av+(bv-av)*(z-a)/(b-a)
    return knots[-1][1]
fitted,distances = [],[]
for p in coords:
    z=interpolate(p.z,[(zlow,.145),(-.035,.56),(zhigh,1.055)])
    spread=interpolate(z,[(.145,.028),(.56,.02),(.86,0),(1.055,0)])
    x=p.x+(spread if p.x>0 else -spread)
    # Measured boot opening: x +/- .056 around .10, y +/- .067.
    # The supplied stirrup was biased behind that opening. Move the copy's
    # ankle cross-section into it, with a smooth transition above the boot.
    cuff=interpolate(z,[(.145,1),(.30,1),(.42,0),(1.055,0)])
    center=.11 if x>0 else -.11
    x=center+(x-center)*(1-.15*cuff)
    depth_offset=interpolate(z,[(.145,.06),(.31,.036),(.56,.015),(.85,0),(1.055,0)])
    point=Vector((x,p.y*.92-depth_offset,z))
    hit=tree.find_nearest(point)
    distances.append(hit[3]);fitted.append(point)
report={'sources':digests,'target':'Existing FemaleKit42, NOT Meshy70 base',
        'fitLandmarksMeters':{'sourceAnkle':.145,'tailoredHem':.275,'knee':.56,'waist':1.055},
        'cuffDepthOffsetMeters':[.06,.036,.015,0], 'cuffWidthFactor':.85,
        'sourceKneeZ':-.035,'depthScale':.92,'maxDistanceMeters':max(distances),
        'limitMeters':.065,'vertices':len(coords),'approval':'PENDING native fit/LOD/weapon review'}
(output/'fit.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
if max(distances)>.065:
    raise RuntimeError('Fit exceeds explicit distance gate; do not loosen it')
piece.parent=None;piece.matrix_world=Matrix.Identity(4)
for vertex,point in zip(piece.data.vertices,fitted):vertex.co=point
piece.data.update();piece.name=piece.data.name='KitPants_Female_Aligned'
if [tuple(loop.uv) for loop in piece.data.uv_layers.active.data]!=uv_before:
    raise RuntimeError('Fit changed source UVs')
# Tailor only the candidate's boot-covered cuff. Compressing the stirrup upward
# (r04) produced bunching/gaps. Cut that region and extend a clean calf hem;
# never remove the body or source geometry to claim the original fit passed.
bm=bmesh.new();bm.from_mesh(piece.data)
cut=.40;uv=bm.loops.layers.uv.active
bmesh.ops.bisect_plane(bm,geom=list(bm.verts)+list(bm.edges)+list(bm.faces),
    dist=1e-6,plane_co=(0,0,cut),plane_no=(0,0,1),clear_inner=True,clear_outer=False)
edges=[e for e in bm.edges if e.is_boundary and all(abs(v.co.z-cut)<1e-5 for v in e.verts)]
if not edges or any(sum(e in edges for e in v.link_edges)!=2 for e in edges for v in e.verts):
    raise RuntimeError('Tailored hem needs closed, non-branching calf rings')
top_uv={e:{loop.vert:loop[uv].uv.copy() for loop in e.link_faces[0].loops if loop.vert in e.verts} for e in edges}
top_verts={v for e in edges for v in e.verts}
result=bmesh.ops.extrude_edge_only(bm,edges=edges)
new_verts=[g for g in result['geom'] if isinstance(g,bmesh.types.BMVert)]
origin={v:min(top_verts,key=lambda old:(old.co-v.co).length_squared) for v in new_verts}
for v in new_verts:
    center=.11 if v.co.x>0 else -.11
    v.co.x=center+(v.co.x-center)*.90;v.co.y*=.90;v.co.z=.275
for face in [g for g in result['geom'] if isinstance(g,bmesh.types.BMFace)]:
    edge=next((e for e in face.edges if e in top_uv),None)
    if edge is None:raise RuntimeError('Hem UV ownership ambiguous')
    for loop in face.loops:
        old=origin.get(loop.vert,loop.vert)
        loop[uv].uv=top_uv[edge][old]+Vector((0,-.035 if loop.vert in origin else 0))
bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
bm.to_mesh(piece.data);bm.free();piece.data.update()
report['tailoring']={'cutAtMeters':cut,'hemAtMeters':.275,'newHemVertices':len(new_verts),
    'UVs':'Existing loops retained/interpolated at cut; new cuff strip UV extrapolated .035, requires native material review.'}
(output/'fit.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
bpy.ops.object.select_all(action='DESELECT');piece.select_set(True);bpy.context.view_layer.objects.active=piece
aligned=output/'FemalePants_aligned.fbx'
bpy.ops.export_scene.fbx(filepath=str(aligned),use_selection=True,object_types={'MESH'},bake_anim=False,
    axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_UNITS',colors_type='LINEAR',use_mesh_modifiers=False)
spec=importlib.util.spec_from_file_location('existing_weight_transfer',transfer_script)
pipeline=importlib.util.module_from_spec(spec);spec.loader.exec_module(pipeline)
sys.argv=[str(transfer_script),'--','--body',str(kit),'--piece',str(aligned),'--source-mesh','Bottom0_LOD0',
    '--max-distance','.065','--name','FemalePants_Kit42_LOD0','--out',str(output/'FemalePants_LOD0.fbx')]
pipeline.main()
piece=bpy.data.objects.get('FemalePants_Kit42_LOD0')
rig=next(m.object for m in piece.modifiers if m.type=='ARMATURE')
levels=[piece];stats=[]
for level,ratio in ((0,1.),(1,.50),(2,.22)):
    if level:
        obj=piece.copy();obj.data=piece.data.copy();bpy.context.collection.objects.link(obj)
        obj.name=obj.data.name='FemalePants_Kit42_LOD'+str(level)
        pipeline.select_only([obj],obj)
        decimate=obj.modifiers.new('ActualLOD','DECIMATE');decimate.ratio=ratio;decimate.use_collapse_triangulate=True
        while(obj.modifiers.find(decimate.name)>0):bpy.ops.object.modifier_move_up(modifier=decimate.name)
        bpy.ops.object.modifier_apply(modifier=decimate.name);levels.append(obj)
    else:obj=piece
    weights=pipeline.normalize_and_validate(obj,{b.name for b in rig.data.bones},4)
    obj.data.calc_loop_triangles();stats.append({'lod':level,'triangles':len(obj.data.loop_triangles),'weights':weights})
if not(stats[0]['triangles']>stats[1]['triangles']>stats[2]['triangles']>0):
    raise RuntimeError('LOD geometry did not actually reduce')
pipeline.select_only(levels+[rig],piece)
target=output/'FemalePants_Kit42_3LOD.fbx'
bpy.ops.export_scene.fbx(filepath=str(target),use_selection=True,object_types={'MESH','ARMATURE'},add_leaf_bones=False,
    use_armature_deform_only=False,bake_anim=False,axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_UNITS',
    colors_type='LINEAR',use_mesh_modifiers=False,use_custom_props=False)
for obj in list(bpy.data.objects):
    if obj.type=='MESH' and obj not in levels:bpy.data.objects.remove(obj,do_unlink=True)
for level,obj in enumerate(levels):obj.hide_render=level>0;obj.hide_set(level>0)
bpy.ops.wm.save_as_mainfile(filepath=str(output/'FemalePants_Kit42.blend'))
for path,expected in digests.items():
    if hashlib.sha256(Path(path).read_bytes()).hexdigest()!=expected:raise RuntimeError('Protected/source input changed')
(output/'prepared.json').write_text(json.dumps({'sources':digests,'bones':len(rig.data.bones),'levels':stats,
    'out':str(target),'sha256':hashlib.sha256(target.read_bytes()).hexdigest(),
    'limits':'Balanced female game42 candidate only. No Meshy body, morphs, gameplay, source edits or automatic catalog admission. Pending native motion/fit review.'},indent=2),encoding='utf-8')
print('KIT_PANTS_PREPARED '+str(stats),flush=True)
