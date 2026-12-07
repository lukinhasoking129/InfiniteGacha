"""Shared local mesh fitting/export helpers; source files are never overwritten."""
import hashlib,importlib.util,json,math
from pathlib import Path
import bpy,bmesh
from mathutils import Matrix,Vector
from mathutils.bvhtree import BVHTree

def digest(path):return hashlib.sha256(Path(path).read_bytes()).hexdigest()
def pipeline(project):
    spec=importlib.util.spec_from_file_location('owner_transfer',project/'Tools/Blender/transfer_weights.py')
    result=importlib.util.module_from_spec(spec);spec.loader.exec_module(result);return result
def load(path):
    before=set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=str(path),use_anim=False,use_image_search=False,colors_type='LINEAR')
    return list(set(bpy.data.objects)-before)
def single(objects,kind):
    result=[o for o in objects if o.type==kind]
    if len(result)!=1:raise RuntimeError('Expected one '+kind+': '+str([o.name for o in result]))
    return result[0]
def interpolate(x,knots):
    for (a,av),(b,bv) in zip(knots,knots[1:]):
        if x<=b:return av+(bv-av)*(x-a)/(b-a)
    return knots[-1][1]
def frame(head,tail,across=None):
    along=(tail-head).normalized()
    if across is None:
        back=Vector((0,1,0));back=(back-along*back.dot(along)).normalized()
        across=along.cross(back).normalized()
    else:across=(across-along*across.dot(along)).normalized()
    normal=across.cross(along).normalized()
    return Matrix(((across.x,along.x,normal.x,head.x),
                   (across.y,along.y,normal.y,head.y),
                   (across.z,along.z,normal.z,head.z),(0,0,0,1)))
def segment_map(sh,st,th,tt,source_across=None,target_across=None,radial=1):
    scale=Matrix.Diagonal(Vector((radial,(tt-th).length/(st-sh).length,radial,1)))
    return frame(th,tt,target_across)@scale@frame(sh,st,source_across).inverted()
def freeze(obj,coords,owner):
    owner.strip_binding(obj);obj.matrix_world=Matrix.Identity(4)
    for v,p in zip(obj.data.vertices,coords):v.co=p
    obj.data.update()
def nearest_tree(objects):
    verts=[];faces=[]
    for obj in objects:
        offset=len(verts);verts.extend(obj.matrix_world@v.co for v in obj.data.vertices)
        faces.extend(tuple(i+offset for i in face.vertices) for face in obj.data.polygons)
    return BVHTree.FromPolygons(verts,faces)
def bind(piece,surface,rig,owner,max_distance):
    tree=nearest_tree([surface]);distances=[tree.find_nearest(piece.matrix_world@v.co)[3] for v in piece.data.vertices]
    if max(distances)>max_distance:
        far=sorted(enumerate(distances),key=lambda x:-x[1])[:8]
        raise RuntimeError('Fit outside gate '+str(max_distance)+': '+str([(i,round(d,4),list(piece.data.vertices[i].co)) for i,d in far]))
    for name in sorted(b.name for b in rig.data.bones):piece.vertex_groups.new(name=name)
    owner.select_only([piece],piece)
    transfer=piece.modifiers.new('NearestSurfaceWeights','DATA_TRANSFER');transfer.object=surface
    transfer.use_vert_data=True;transfer.data_types_verts={'VGROUP_WEIGHTS'};transfer.vert_mapping='POLYINTERP_NEAREST'
    transfer.layers_vgroup_select_src='ALL';transfer.layers_vgroup_select_dst='NAME';transfer.use_object_transform=True
    transfer.use_max_distance=True;transfer.max_distance=max_distance;transfer.mix_mode='REPLACE';transfer.mix_factor=1
    bpy.ops.object.modifier_apply(modifier=transfer.name)
    stats=owner.normalize_and_validate(piece,{b.name for b in rig.data.bones},4)
    matrix=piece.matrix_world.copy();piece.parent=rig;piece.matrix_world=matrix
    arm=piece.modifiers.new('ProjectArmature','ARMATURE');arm.object=rig;arm.use_deform_preserve_volume=False
    stats['maxNearestMeters']=max(distances);stats['limitMeters']=max_distance
    return stats
def export(path,objects,active,owner):
    if path.exists():raise RuntimeError('New export destination required: '+str(path))
    owner.select_only(objects,active)
    bpy.ops.export_scene.fbx(filepath=str(path),use_selection=True,object_types={'MESH','ARMATURE'},
        add_leaf_bones=False,use_armature_deform_only=False,bake_anim=False,axis_forward='-Z',axis_up='Y',
        apply_scale_options='FBX_SCALE_UNITS',colors_type='LINEAR',use_mesh_modifiers=False,use_custom_props=False)
def trim(obj,point,normal,remove_below=True):
    bm=bmesh.new();bm.from_mesh(obj.data)
    bmesh.ops.bisect_plane(bm,geom=list(bm.verts)+list(bm.edges)+list(bm.faces),dist=1e-6,
        plane_co=point,plane_no=normal,clear_inner=remove_below,clear_outer=not remove_below)
    bm.to_mesh(obj.data);bm.free();obj.data.update()
def clone_mesh(obj,name):
    result=obj.copy();result.data=obj.data.copy();bpy.context.collection.objects.link(result)
    result.name=result.data.name=name;return result
def remove_faces(obj,keep):
    bm=bmesh.new();bm.from_mesh(obj.data)
    bmesh.ops.delete(bm,geom=[f for f in bm.faces if not keep(f)],context='FACES')
    loose=[v for v in bm.verts if not v.link_faces]
    if loose:bmesh.ops.delete(bm,geom=loose,context='VERTS')
    bm.to_mesh(obj.data);bm.free();obj.data.update()
def morphology(point,power):
    p=point.copy();head=1-max(0,min(1,(p.z-1.43)/.08))
    if abs(p.x)>.27 and p.z<1.00:return p
    factor=1+power*head
    if p.z<.94:cx=.10 if p.x>0 else -.10
    elif abs(p.x)>.23:
        a=Vector((.18 if p.x>0 else -.18,0,1.47));b=Vector((.35 if p.x>0 else -.35,-.045,.96))
        t=max(0,min(1,(p-a).dot(b-a)/(b-a).length_squared));center=a+(b-a)*t
        return center+(p-center)*factor
    else:cx=0
    p.x=cx+(p.x-cx)*factor;p.y*=factor
    return p
def add_morphs(obj):
    obj.shape_key_add(name='Basis')
    for name,power in (('Slender',-.06),('Powerful',.08)):
        shape=obj.shape_key_add(name=name)
        for point,vertex in zip(shape.data,obj.data.vertices):point.co=morphology(vertex.co,power)
def lods(piece,rig,owner,ratios=(1,.52,.25),budget=None):
    levels=[];stats=[]
    piece.data.calc_loop_triangles();original=len(piece.data.loop_triangles)
    base=min(1,budget/original) if budget else 1
    for level,ratio in enumerate(ratios):
        obj=clone_mesh(piece,piece.name.rsplit('_LOD',1)[0]+'_LOD'+str(level))
        owner.select_only([obj],obj)
        if base*ratio<.999:
            mod=obj.modifiers.new('ActualLOD','DECIMATE');mod.ratio=base*ratio;mod.use_collapse_triangulate=True
            while obj.modifiers.find(mod.name)>0:bpy.ops.object.modifier_move_up(modifier=mod.name)
            bpy.ops.object.modifier_apply(modifier=mod.name)
        weights=owner.normalize_and_validate(obj,{b.name for b in rig.data.bones},4) if rig else None
        obj.data.calc_loop_triangles();levels.append(obj)
        stats.append({'lod':level,'triangles':len(obj.data.loop_triangles),'vertices':len(obj.data.vertices),'weights':weights})
    if not(stats[0]['triangles']>stats[1]['triangles']>stats[2]['triangles']>0):raise RuntimeError('Three real LODs required')
    return levels,stats
