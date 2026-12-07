"""Independent thumb-only curve gate and geometric placement comparison."""
import bpy,sys,argparse,json,hashlib
from pathlib import Path
from mathutils import Vector
sys.path.insert(0,str(Path(__file__).parent))
from thumb_geometry import inspect as geometry
p=argparse.ArgumentParser();p.add_argument('--baseline',required=True);p.add_argument('--source',required=True);p.add_argument('--result',required=True)
a=p.parse_args(sys.argv[sys.argv.index('--')+1:]);out=Path(a.result)
if out.exists():raise RuntimeError('New evidence required')
allowed={'pose.bones["Bone_%03d"].rotation_quaternion'%n for n in (32,31,30)}
def inspect(path,full):
    bpy.ops.wm.open_mainfile(filepath=path);scene=bpy.context.scene
    arm=next(o for o in scene.objects if o.type=='ARMATURE');prop=bpy.data.objects['Prototype_SwordGrip']
    bodies=[o for o in scene.objects if o.type=='MESH' and o.name.startswith('Goblin_LOD')]
    receipt=json.loads((Path(path).parent/'authoring-receipt.json').read_text())
    curves={};rows={}
    for clip in receipt['clips']:
        action=bpy.data.actions[clip['action']];arm.animation_data.action=action
        curves[action.name]={fc.data_path+'#'+str(fc.array_index):(fc.data_path,fc.extrapolation,[(list(k.co),list(k.handle_left),list(k.handle_right),k.interpolation) for k in fc.keyframe_points]) for fc in action.fcurves}
        metrics=[];floor=1e9;blade_side=1.;socket=None;drift=0.;lod_metrics={o.name:[] for o in bodies}
        frames=range(1,clip['frames']+2) if full else [1]
        for frame in frames:
            scene.frame_set(frame);bpy.context.view_layer.update()
            row=geometry(arm,next(o for o in bodies if o.name.endswith('LOD0')));metrics.append(row)
            for obj in bodies:
                lod_metrics[obj.name].append(row if obj.name.endswith('LOD0') else geometry(arm,obj))
            pb=arm.pose.bones
            radial=arm.matrix_world.to_3x3()@(pb['Bone_032'].head-(pb['Bone_029'].head+pb['Bone_035'].head)*.5)
            blade=prop.matrix_world.to_3x3()@Vector((0,0,1));blade_side=min(blade_side,radial.normalized().dot(blade.normalized()))
            rel=(arm.matrix_world@pb['Bone_017'].matrix).inverted()@prop.matrix_world
            if socket is None:socket=rel.copy()
            drift=max(drift,max(abs(rel[r][c]-socket[r][c]) for r in range(4) for c in range(4)))
            if full:
                dg=bpy.context.evaluated_depsgraph_get()
                for obj in bodies:
                    ev=obj.evaluated_get(dg);mesh=ev.to_mesh()
                    floor=min(floor,min((obj.matrix_world@v.co).z for v in mesh.vertices));ev.to_mesh_clear()
        scene.frame_set(1);bpy.context.view_layer.update()
        rows[clip['name']]={'sampledFrames':len(metrics),'minimumThumbOutsideDepth':min(m['outsideDepthDifference'] for m in metrics),
            'maximumThumbFingerCrossings':max(m['interiorThumbFingerCrossings'] for m in metrics),'firstFrameGeometry':metrics[0],
            'minimumAllBakedFramesAllLodsZ':floor if full else None,'minimumBladeDotThumbSide':blade_side,'maximumSwordSocketDrift':drift,
            'allSampledLods':{n:{'sampledFrames':len(values),'maximumCrossings':max(v['interiorThumbFingerCrossings'] for v in values),'minimumOutsideDepth':min(v['outsideDepthDifference'] for v in values)} for n,values in lod_metrics.items()},
            'firstFrameOtherLods':{o.name:geometry(arm,o) for o in bodies if not o.name.endswith('LOD0')}}
    return curves,rows
old,oldrows=inspect(a.baseline,False);new,newrows=inspect(a.source,True)
unchanged=0;changed=[];bad=[]
assert set(old)==set(new)
for name,curves in old.items():
    assert set(curves)==set(new[name])
    for key,val in curves.items():
        if val==new[name][key]:unchanged+=1
        else:
            changed.append({'action':name,'path':val[0],'channel':key.rsplit('#',1)[1]})
            if val[0] not in allowed:bad.append(name+':'+key)
r=json.loads((Path(a.source).parent/'authoring-receipt.json').read_text())
data={'unchangedCurves':unchanged,'changedChannels':changed,'unexpectedChanges':bad,'baseline':oldrows,'candidate':newrows,
      'baselineUnchanged':hashlib.sha256(Path(a.baseline).read_bytes()).hexdigest()==r['baselineBlendSHA256'],
      'scope':'All baked frames all three LODs thumb geometry/floor. No artistic/device/Unity certification; geometry scope/limitations in each sample.'}
out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(data,indent=2),encoding='utf-8')
assert not bad and data['baselineUnchanged']
assert all(m['minimumThumbOutsideDepth']>.05 and m['minimumBladeDotThumbSide']>.8 for m in newrows.values())
assert all(m['maximumThumbFingerCrossings']==0 for m in newrows.values()),'Measured thumb/finger crossing; reject candidate'
assert all(l['maximumCrossings']==0 and l['minimumOutsideDepth']>.05 for m in newrows.values() for l in m['allSampledLods'].values()),'Lower LOD crossing or internal thumb; reject candidate'
assert all(m['minimumAllBakedFramesAllLodsZ']>=-.013 and m['maximumSwordSocketDrift']<1e-4 for m in newrows.values())
print('THUMB_CHECKS '+str(unchanged)+' unchanged curves; '+str(len(changed))+' thumb channels; '+json.dumps({n:(x['minimumThumbOutsideDepth'],x['maximumThumbFingerCrossings']) for n,x in newrows.items()}),flush=True)
