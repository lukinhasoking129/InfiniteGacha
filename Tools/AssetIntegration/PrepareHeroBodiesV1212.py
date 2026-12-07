"""Repose COPIES of both supplied bodies, then rebind to unchanged game42.

Source skin weights drive a one-time anatomical rest conversion only. No source
bone is renamed; no local rotations are copied; no animations are generated.
The final weights come from the owner's existing nearest-surface pipeline.
"""
import json,sys
from pathlib import Path
import bpy
import bmesh
from mathutils import Matrix,Vector
sys.path.insert(0,str(Path(__file__).parent))
import HeroFitCoreV1212 as core

project,sources,output=map(Path,sys.argv[sys.argv.index('--')+1:])
if output.exists():raise RuntimeError('New body output required')
output.mkdir(parents=True);owner=core.pipeline(project);report={}
for sex,folder in (('Female','Meshy_AI_Bald_Armored_Sentinel_20261022_animate_ccbfacf2'),('Male','Meshy_AI_Azure_Sentinel_20261022_animate_e3c3a265')):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    target=project/('Assets/Art/Characters/Generated/'+sex+'Kit.fbx')
    source=sources/'Rigs-r01'/folder/'Meshy_AI_Character_output.fbx'
    digests={str(p):core.digest(p) for p in (target,source,project/'Tools/Blender/transfer_weights.py')}
    game=core.load(target);rig=core.single(game,'ARMATURE');rig.data.pose_position='REST'
    reference={b.name:(rig.matrix_world@b.head_local,rig.matrix_world@b.tail_local) for b in rig.data.bones}
    donor_names=['Body_LOD0','Face0_LOD0','TopLining_LOD0','Bottom0_LOD0','Boots0_LOD0']
    donors=[next(o for o in game if o.type=='MESH' and o.name==n) for n in donor_names]
    surface=owner.donor_surface(donors)
    supplied=core.load(source);old_rig=core.single(supplied,'ARMATURE');body=core.single(supplied,'MESH')
    bones={b.name:(old_rig.matrix_world@b.head_local,old_rig.matrix_world@b.tail_local) for b in old_rig.data.bones}
    mapping={};labels={}
    def number(i):return 'Bone_'+str(i).zfill(3)
    def assign(i,name,start=0,end=1,source_across=None,target_across=None,radial=1):
        sh,st=bones[number(i)];th,tt=reference[name];delta=tt-th
        mapping[number(i)]=core.segment_map(sh,st,th+delta*start,th+delta*end,source_across,target_across,radial)
        labels[number(i)]={'target':name,'fraction':[start,end]}
    if sex=='Female':
        knots=[(0,0),(.933,.94),(1.096,1.10),(1.312,1.29),(1.428,1.478),(1.531,1.62),(1.7,1.84)]
        central=[0,2,1,6,5,4,3,19,18,17]
        limbs=((24,23,22,21,'Right'),(29,28,27,26,'Left'))
        legs=((16,15,14,13,12,'Right'),(11,10,9,8,7,'Left'))
    else:
        knots=[(0,0),(.941,.94),(1.128,1.10),(1.336,1.29),(1.531,1.49),(1.571,1.62),(1.7,1.84)]
        central=[0,2,1,7,6,5,4,3,23,22]
        limbs=((35,34,33,32,'Right'),(29,28,27,26,'Left'))
        legs=((21,20,19,18,17,'Right'),(14,13,12,11,10,'Left'))
    # Torso helper bones retain their relative place on the vertical chain.
    for i in central:
        sh,st=bones[number(i)]
        def centered(p):return Vector((p.x-.00332,0,core.interpolate(p.z,knots)))
        th,tt=centered(sh),centered(st)
        if (tt-th).length<.005:tt=th+Vector((0,0,.02))
        mapping[number(i)]=core.segment_map(sh,st,th,tt);labels[number(i)]={'target':'anatomical torso rest field'}
    for shoulder,upper,lower,hand,side in limbs:
        for i,suffix in ((shoulder,'Shoulder'),(upper,'UpperArm'),(lower,'LowerArm')):assign(i,side+suffix)
        if sex=='Female':
            # Four source phalanges to the same two-segment game finger chain.
            base=49 if side=='Right' else 69
            wrist=bones[number(hand)][0]
            finger_heads=[bones[number(base-4*n)][0] for n in range(4)]
            source_along=sum(finger_heads,Vector())/4-wrist
            source_end=wrist+source_along
            target_head,target_end=reference[side+'Hand']
            across_source=finger_heads[-1]-finger_heads[0]
            across_target=reference[side+'LittleProximal'][0]-reference[side+'IndexProximal'][0]
            mapping[number(hand)]=core.segment_map(wrist,source_end,target_head,target_end,across_source,across_target,.85)
            labels[number(hand)]={'target':side+'Hand','basis':'verified wrist + ordered finger bases, not source roll'}
            # Small auxiliary palm bone shares the palm transformation.
            auxiliary=20 if side=='Right' else 25
            mapping[number(auxiliary)]=mapping[number(hand)];labels[number(auxiliary)]={'target':side+'Hand'}
            for n,finger in enumerate(('Index','Middle','Ring','Little')):
                b=base-4*n
                assign(b,side+finger+'Proximal',source_across=across_source,target_across=across_target,radial=.85)
                for i,a,z in ((b-1,0,.55),(b-2,.55,.90),(b-3,.90,1)):assign(i,side+finger+'Distal',a,z,source_across=across_source,target_across=across_target,radial=.85)
            thumb=33 if side=='Right' else 53
            assign(thumb,side+'ThumbProximal',source_across=across_source,target_across=across_target,radial=.85)
            for i,a,z in ((thumb-1,0,.55),(thumb-2,.55,.90),(thumb-3,.90,1)):assign(i,side+'ThumbDistal',a,z,source_across=across_source,target_across=across_target,radial=.85)
        else:
            assign(hand,side+'Hand',radial=.80)
            # The supplied male has no separate four-finger chains; those final
            # skin groups are recovered spatially from the target donor surface.
            end=31 if side=='Right' else 25
            for i in (end,end-1):
                mapping[number(i)]=mapping[number(hand)];labels[number(i)]={'target':side+'Hand auxiliary','note':'Source has no separate finger chains; do not mistake palm-end helpers for thumb joints.'}
    for upper,lower,foot,toe,tip,side in legs:
        assign(upper,side+'UpperLeg');assign(lower,side+'LowerLeg');assign(foot,side+'Foot')
        # Game toe bones extend beyond the authored boot surface; do not stretch
        # the supplied anatomical toes to the unused end of that control bone.
        assign(toe,side+'Toes',0,.20);assign(tip,side+'Toes',.20,.40)
    if sex=='Male':
        for i in (9,8):mapping[number(i)]=mapping[number(12)];labels[number(i)]={'target':'LeftFoot auxiliary'}
        for i in (16,15):mapping[number(i)]=mapping[number(19)];labels[number(i)]={'target':'RightFoot auxiliary'}
    group_names={g.index:g.name for g in body.vertex_groups};coords=[]
    for vertex in body.data.vertices:
        point=body.matrix_world@vertex.co
        weights=[(group_names[g.group],g.weight) for g in vertex.groups if g.weight>1e-8]
        if any(n not in mapping for n,w in weights):raise RuntimeError('Unmapped source influence '+str(weights))
        total=sum(w for n,w in weights)
        if total<1e-8:raise RuntimeError('Source unweighted vertex')
        coords.append(sum(((mapping[n]@point)*w/total for n,w in weights),Vector()))
    core.freeze(body,coords,owner);body.name=body.data.name=sex+'Base_LOD0'
    def joint_region(p):
        return .10<abs(p.x)<.29 and 1.24<p.z<1.51 or .045<abs(p.x)<.20 and .47<p.z<.65
    bm=bmesh.new();bm.from_mesh(body.data)
    selected=[e for e in bm.edges if joint_region((e.verts[0].co+e.verts[1].co)*.5)]
    bmesh.ops.subdivide_edges(bm,edges=selected,cuts=1,use_grid_fill=True)
    bm.to_mesh(body.data);bm.free();body.data.update()
    # The supplied female head/neck have a large boundary between face and torso
    # weights. New bind uses the shared game skeleton rather than retaining that defect.
    stats=core.bind(body,surface,rig,owner,.08)
    # Local weight diffusion on added joint rows. Hands remain separate so this
    # cannot blend fingers together across nearby but disconnected surfaces.
    neighbors=[set() for v in body.data.vertices]
    for edge in body.data.edges:
        a,b=edge.vertices;neighbors[a].add(b);neighbors[b].add(a)
    values=[{g.group:g.weight for g in v.groups} for v in body.data.vertices]
    region=[v.index for v in body.data.vertices if joint_region(v.co)]
    for repeat in range(6):
        revised=[dict(w) for w in values]
        for i in region:
            if not neighbors[i]:continue
            names=set(values[i]).union(*(set(values[j]) for j in neighbors[i]))
            revised[i]={g:.5*values[i].get(g,0)+.5*sum(values[j].get(g,0) for j in neighbors[i])/len(neighbors[i]) for g in names}
        values=revised
    for i in region:
        for g in list(body.data.vertices[i].groups):body.vertex_groups[g.group].remove([i])
        for g,w in values[i].items():
            if w>1e-8:body.vertex_groups[g].add([i],w,'REPLACE')
    stats.update(owner.normalize_and_validate(body,{b.name for b in rig.data.bones},4))
    stats['jointRowsSubdividedEdges']=len(selected);stats['locallySmoothedVertices']=len(region)
    entry={'sources':digests,'conversion':labels,'weights':stats,'donors':donor_names,
        'scope':'Full supplied colant/base geometry, rest converted once and rebound to unchanged game42. NOT visual approval; no source rig edits or new clips.'}
    folder_out=output/sex;folder_out.mkdir()
    core.export(folder_out/(sex+'Base42.fbx'),[body,rig],body,owner)
    for obj in bpy.data.objects:
        if obj.type=='MESH':obj.hide_render=obj!=body
    bpy.ops.wm.save_as_mainfile(filepath=str(folder_out/(sex+'Base42.blend')))
    if any(core.digest(p)!=h for p,h in digests.items()):raise RuntimeError('Input changed')
    entry['fbx']=str(folder_out/(sex+'Base42.fbx'));entry['sha256']=core.digest(entry['fbx'])
    (folder_out/'prepared.json').write_text(json.dumps(entry,indent=2),encoding='utf-8');report[sex]=entry
    print('BODY42_PREPARED',sex,stats,flush=True)
(output/'prepared.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
