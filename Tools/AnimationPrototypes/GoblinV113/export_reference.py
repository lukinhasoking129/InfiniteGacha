"""Read approved work only; export anatomical reference, never save the blend."""
import bpy, sys, json, hashlib
from pathlib import Path
from mathutils import Vector
source, output = map(Path, sys.argv[sys.argv.index('--') + 1:])
if output.exists():
    raise RuntimeError('Never overwrite evidence')
digest = hashlib.sha256(source.read_bytes()).hexdigest()
bpy.ops.wm.open_mainfile(filepath=str(source))
arm = next(o for o in bpy.context.scene.objects if o.type == 'ARMATURE')
prop = bpy.data.objects['Prototype_SwordGrip']
actor = arm.parent
actor.scale = (1, 1, 1)
bpy.context.view_layer.update()
names = [b.name for b in arm.data.bones]
rest = [{'name': n, 'position': list(arm.data.bones[n].matrix_local.translation)} for n in names]
samples = []
for label, frame in [('Idle',1),('Walk',9),('Run',6),('SwordSlash',18),('Hit',10),('Collapse',55)]:
    arm.animation_data.action = bpy.data.actions['Goblin_' + label]
    bpy.context.scene.frame_set(frame)
    inverse = arm.matrix_world.inverted()
    grip = inverse @ prop.matrix_world
    samples.append({'clip': label, 'time': (frame-1)/30,
                    'bones': [{'name':n,'position':list(arm.pose.bones[n].matrix.translation)} for n in names],
                    'grip': list(grip.translation),
                    'tipAxis': list(grip.to_3x3() @ Vector((0,0,1))),
                    'upAxis': list(grip.to_3x3() @ Vector((0,1,0)))})
assert digest == hashlib.sha256(source.read_bytes()).hexdigest()
output.parent.mkdir(parents=True, exist_ok=True)
output.write_text(json.dumps({'sourceSHA256':digest,'rest':rest,'samples':samples},indent=2),encoding='utf-8')
print('REFERENCE_EXPORTED', output, flush=True)
