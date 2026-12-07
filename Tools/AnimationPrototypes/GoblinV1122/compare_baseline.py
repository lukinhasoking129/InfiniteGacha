"""Independent unchanged-motion gate; compare actual stored F-curves."""
import bpy,sys,json,argparse,hashlib
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--baseline',required=True);p.add_argument('--source',required=True);p.add_argument('--output',required=True)
a=p.parse_args(sys.argv[sys.argv.index('--')+1:]);out=Path(a.output)
if out.exists():raise RuntimeError('New evidence required')
allowed=['pose.bones["Bone_%03d"].rotation_quaternion'%i for i in range(27,36)]
def inspect(path):
    bpy.ops.wm.open_mainfile(filepath=path)
    result={}
    for action in bpy.data.actions:
        if not action.name.startswith('Goblin_'):continue
        result[action.name]={}
        for fc in action.fcurves:
            result[action.name][fc.data_path+'#'+str(fc.array_index)]=(fc.data_path,[(list(k.co),list(k.handle_left),list(k.handle_right),k.interpolation) for k in fc.keyframe_points],fc.extrapolation)
    return result
old=inspect(a.baseline);new=inspect(a.source);changed=[];unchanged=0;bad=[]
assert set(old)==set(new)
for name in old:
    assert set(old[name])==set(new[name])
    for key,value in old[name].items():
        if value==new[name][key]:unchanged+=1
        else:
            changed.append({'action':name,'path':value[0],'channel':int(key.rsplit('#',1)[1])})
            if value[0] not in allowed:bad.append(name+':'+key)
data={'changedChannels':changed,'unchangedChannels':unchanged,'unexpectedChanges':bad,'allNonFingerCurvesExactlyEqual':not bad,'sameActionNames':True,'baselineSHA256':hashlib.sha256(Path(a.baseline).read_bytes()).hexdigest(),'scope':'Stored animation curves, no claim of artistic quality or gameplay integration'}
out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(data,indent=2),encoding='utf-8')
assert not bad,'Unrelated motion changed';print('UNCHANGED_MOTION_PASS '+str(unchanged)+' preserved curves, '+str(len(changed))+' changed finger channels',flush=True)
