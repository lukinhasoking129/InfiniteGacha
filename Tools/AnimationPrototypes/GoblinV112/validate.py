"""Read-only prototype/FBX validation; writes a new evidence JSON only."""
import bpy,sys,json,argparse,math,hashlib,re
from pathlib import Path
from mathutils import Vector,Quaternion
pa=argparse.ArgumentParser();pa.add_argument('--source',required=True);pa.add_argument('--result',required=True)
args=pa.parse_args(sys.argv[sys.argv.index('--')+1:]);source=Path(args.source);result=Path(args.result)
if result.exists():raise RuntimeError('Never overwrite evidence')
bpy.ops.wm.open_mainfile(filepath=str(source))
arm=next(o for o in bpy.context.scene.objects if o.type=='ARMATURE')
body=[o for o in bpy.context.scene.objects if o.type=='MESH' and o.name.startswith('Goblin_LOD')]
scene=bpy.context.scene
receipt=json.loads((source.parent/'authoring-receipt.json').read_text())
preserved={p:hashlib.sha256(Path(p).read_bytes()).hexdigest()==h for p,h in receipt['sourceHashes'].items()}
def skeleton(a):return {b.name:{'parent':b.parent.name if b.parent else None,'matrix':[x for row in b.matrix_local for x in row]} for b in a.data.bones}
def meshes(objects):
    values={}
    for o in objects:
        weights=[[sorted((o.vertex_groups[g.group].name,round(g.weight,6)) for g in p.groups if g.weight>1e-7)] for p in o.data.vertices]
        values[o.name]={'count':len(o.data.vertices),'coords':[list(p.co) for p in o.data.vertices],'weights':weights,'uvLayers':len(o.data.uv_layers)}
    return values
auth_skeleton=skeleton(arm);auth_mesh=meshes(body)
checks=[]
min_dot=1
maxscale=0
for clip in receipt['clips']:
    action=bpy.data.actions[clip['action']];arm.animation_data.action=action
    groups={}
    for fc in action.fcurves:
        if fc.data_path.endswith('rotation_quaternion'):
            groups.setdefault(fc.data_path,{})[fc.array_index]=fc
    dot=1
    for group in groups.values():
        prev=None
        for f in range(clip['frames']+1):
            q=Quaternion([group[i].evaluate(f+1) for i in range(4)]);q.normalize()
            if prev is not None:dot=min(dot,prev.dot(q))
            prev=q
    min_dot=min(min_dot,dot)
    endpoints=[]
    low=math.inf;finite=True;minimum_by_lod={}
    for frame in sorted(set([1,clip['frames']+1,*[1+round(clip['frames']*k/6) for k in range(7)]])):
        scene.frame_set(frame);dg=bpy.context.evaluated_depsgraph_get()
        data={}
        for obj in body:
            ev=obj.evaluated_get(dg);em=ev.to_mesh()
            data[obj.name]=[obj.matrix_world@p.co for p in em.vertices]
            finite=finite and all(math.isfinite(c) for p in data[obj.name] for c in p)
            point=min(data[obj.name],key=lambda p:p.z)
            if obj.name not in minimum_by_lod or point.z<minimum_by_lod[obj.name]['z']:
                minimum_by_lod[obj.name]={'z':point.z,'point':list(point),'frame':frame}
            low=min(low,point.z);ev.to_mesh_clear()
        maxscale=max(maxscale,max(abs(s-1) for p in arm.pose.bones for s in p.scale))
        if frame in (1,clip['frames']+1):endpoints.append(data)
    loop_error=None
    if clip['loop']:
        loop_error=max((a-b).length for name in endpoints[0] for a,b in zip(endpoints[0][name],endpoints[1][name]))
    slip=0.;samples=0
    if clip['name'] in ('Walk','Run'):
        isrun=clip['name']=='Run';duty=.42 if isrun else .62;speed=(2/.6 if isrun else 1.05/(32/30))*.78
        last={}
        for f in range(clip['frames']):
            scene.frame_set(f+1);t=f/30
            for side,bn,shift in [('R','Bone_007',0),('L','Bone_012',.5)]:
                phase=(t/clip['duration']+shift)%1
                pos=arm.matrix_world@arm.pose.bones[bn].head+Vector((0,-speed*t,0))
                if phase<duty:
                    if side in last and phase>last[side][0]:
                        slip=max(slip,(pos-last[side][1]).length);samples+=1
                    last[side]=(phase,pos)
                elif side in last:del last[side]
    checks.append({'clip':clip['name'],'finiteAllThreeLODs':finite,'minimumSampledWorldZ':low,'minimumByLod':minimum_by_lod,'loopEndpointMaxVertexDifferenceMeters':loop_error,'minimumAdjacentQuaternionDot':dot,'maximumStanceAnkleStepSlipMeters':slip if samples else None,'stanceAnkleStepPairs':samples,'contactScope':'Ankle marker at baked frames + virtual advancement; not sole contact/penetration certification'})
# Real FBX reimport; do not change source or blend.
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(source.parent/'Goblin_Prototype.fbx'),use_image_search=False,use_anim=True)
export_arm=next(o for o in bpy.context.scene.objects if o.type=='ARMATURE')
export_mesh=meshes([o for o in bpy.context.scene.objects if o.type=='MESH'])
export_skeleton=skeleton(export_arm)
roundtrip={'bones':len(export_skeleton),'namesAndParentsEqual':{n:v['parent'] for n,v in auth_skeleton.items()}=={n:v['parent'] for n,v in export_skeleton.items()},'restMatrixMaxDifference':max(abs(a-b) for n in auth_skeleton for a,b in zip(auth_skeleton[n]['matrix'],export_skeleton[n]['matrix'])),'actions':[{'name':a.name,'range':list(a.frame_range)} for a in bpy.data.actions],'meshes':{}}
for n,m in auth_mesh.items():
    other=export_mesh.get(n)
    roundtrip['meshes'][n]={'sameVertexCount':other is not None and m['count']==other['count'],'sameWeightsAtSixDecimals':other is not None and m['weights']==other['weights'],'maxVertexDifference':max((Vector(a)-Vector(b)).length for a,b in zip(m['coords'],other['coords'])) if other else None,'uvLayers':other['uvLayers'] if other else None}
bpy.ops.wm.read_factory_settings(use_empty=True)
native=next(p for p in receipt['sourceHashes'] if p.endswith('Goblin.fbx'))
bpy.ops.import_scene.fbx(filepath=native,use_image_search=False,use_anim=False)
native_arm=next(o for o in bpy.context.scene.objects if o.type=='ARMATURE')
native_meshes=meshes([o for o in bpy.context.scene.objects if o.type=='MESH'])
original_comparison={'skeletonDataExactlyEqual':auth_skeleton==skeleton(native_arm),'meshDataExactlyEqual':auth_mesh==native_meshes}
data={'scope':'Prototype CPU checks and FBX roundtrip; no Unity or device certification','sourcesUnchanged':preserved,'authoredCopyVsNative':original_comparison,'clips':checks,'maxScaleDeviation':maxscale,'minimumAdjacentQuaternionDot':min_dot,'fbxRoundtrip':roundtrip}
result.parent.mkdir(parents=True,exist_ok=True);result.write_text(json.dumps(data,indent=2),encoding='utf-8')
print(json.dumps(data),flush=True)
