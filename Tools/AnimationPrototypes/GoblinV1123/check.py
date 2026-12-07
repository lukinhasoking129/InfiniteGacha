"""Independent anatomical-side, stored-curve and sampled-deformation checks."""
import argparse, hashlib, json, math, sys
from pathlib import Path
import bpy
from mathutils import Vector

p=argparse.ArgumentParser()
p.add_argument('--baseline',required=True)
p.add_argument('--source',required=True)
p.add_argument('--result',required=True)
a=p.parse_args(sys.argv[sys.argv.index('--')+1:])
out=Path(a.result)
if out.exists(): raise RuntimeError('New evidence required')
allowed={'pose.bones["'+n+'"].rotation_quaternion' for n in ('Bone_019','Bone_018')}

def inspect(path, geometry):
    bpy.ops.wm.open_mainfile(filepath=path)
    scene=bpy.context.scene
    arm=next(o for o in scene.objects if o.type=='ARMATURE')
    prop=bpy.data.objects['Prototype_SwordGrip']
    bodies=[o for o in scene.objects if o.type=='MESH' and o.name.startswith('Goblin_LOD')]
    receipt=json.loads((Path(path).parent/'authoring-receipt.json').read_text())
    curves={}
    rows={}
    for clip in receipt['clips']:
        action=bpy.data.actions[clip['action']]
        curves[action.name]={fc.data_path+'#'+str(fc.array_index):
            (fc.data_path,fc.extrapolation,[(list(k.co),list(k.handle_left),list(k.handle_right),k.interpolation) for k in fc.keyframe_points]) for fc in action.fcurves}
        arm.animation_data.action=action
        radial_min=1.
        floor=1e9
        determinant=1e9
        joints=[]
        blades=[]
        socket=None
        drift=0.
        for frame in range(1,clip['frames']+2):
            scene.frame_set(frame)
            bpy.context.view_layer.update()
            pb=arm.pose.bones
            radial=(pb['Bone_032'].head-(pb['Bone_029'].head+pb['Bone_035'].head)*.5)
            radial=(arm.matrix_world.to_3x3()@radial).normalized()
            blade=(prop.matrix_world.to_3x3()@Vector((0,0,1))).normalized()
            radial_min=min(radial_min,radial.dot(blade))
            blades.append(list(blade))
            joints.append([list(pb['Bone_019'].head),list(pb['Bone_018'].head)])
            rel=(arm.matrix_world@pb['Bone_017'].matrix).inverted()@prop.matrix_world
            if socket is None: socket=rel.copy()
            drift=max(drift,max(abs(rel[r][c]-socket[r][c]) for r in range(4) for c in range(4)))
            determinant=min(determinant,prop.matrix_world.to_3x3().determinant(),
                            *(b.matrix.to_3x3().determinant() for b in pb))
            if geometry:
                dg=bpy.context.evaluated_depsgraph_get()
                for obj in bodies:
                    ev=obj.evaluated_get(dg)
                    mesh=ev.to_mesh()
                    floor=min(floor,min((obj.matrix_world@v.co).z for v in mesh.vertices))
                    ev.to_mesh_clear()
        rows[clip['name']]={'minimumBladeDotThumbSide':radial_min,
            'minimumAllBakedFramesAllLodsZ':floor if geometry else None,
            'minimumTransformDeterminant':determinant,'maximumSwordSocketDrift':drift,
            'jointSamples':joints,'bladeSamples':blades}
    return curves,rows

old_curves,old_rows=inspect(a.baseline,False)
new_curves,new_rows=inspect(a.source,True)
assert set(old_curves)==set(new_curves)
changed=[]
bad=[]
same=0
for name,curves in old_curves.items():
    assert set(curves)==set(new_curves[name])
    for key,value in curves.items():
        if value==new_curves[name][key]: same+=1
        else:
            changed.append({'action':name,'path':value[0],'channel':key.rsplit('#',1)[1]})
            if value[0] not in allowed: bad.append(name+':'+key)
rows={}
for name,metrics in new_rows.items():
    old=old_rows[name]
    metrics['baselineMinimumBladeDotThumbSide']=old['minimumBladeDotThumbSide']
    metrics['maximumJointHeadDifference']=max((Vector(x)-Vector(y)).length for frame,previous in zip(metrics.pop('jointSamples'),old['jointSamples']) for x,y in zip(frame,previous))
    metrics['maximumBladeAxisDifference']=max((Vector(x)-Vector(y)).length for x,y in zip(metrics.pop('bladeSamples'),old['bladeSamples']))
    rows[name]=metrics
receipt=json.loads((Path(a.source).parent/'authoring-receipt.json').read_text())
data={'scope':'Every baked frame, three LODs; radial-side proxy uses verified thumb knuckle032 versus knuckles029/035. Not full finger collision/artistic certification.',
      'unchangedCurves':same,'changedChannels':changed,'unexpectedChanges':bad,
      'baselineUnchanged':hashlib.sha256(Path(a.baseline).read_bytes()).hexdigest()==receipt['baselineBlendSHA256'],
      'clips':rows}
out.parent.mkdir(parents=True,exist_ok=True)
out.write_text(json.dumps(data,indent=2),encoding='utf-8')
assert not bad
assert all(m['minimumBladeDotThumbSide']>.8 and m['baselineMinimumBladeDotThumbSide']<-.8 for m in rows.values())
assert all(m['maximumJointHeadDifference']<1e-5 and m['maximumBladeAxisDifference']<1e-5 for m in rows.values())
assert all(m['minimumAllBakedFramesAllLodsZ']>=-.013 and m['maximumSwordSocketDrift']<1e-4 and m['minimumTransformDeterminant']>0 for m in rows.values())
print('ANATOMICAL_GRIP_CHECKS_PASS '+str(same)+' curves unchanged; '+str(len(changed))+' allowed changes',flush=True)
