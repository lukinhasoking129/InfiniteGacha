"""Isolated anatomical grip alternatives; source blend is read-only."""
import argparse, hashlib, json, math, sys
from pathlib import Path
import bpy
from mathutils import Matrix, Quaternion, Vector

p = argparse.ArgumentParser()
p.add_argument('--source', required=True)
p.add_argument('--output', required=True)
a = p.parse_args(sys.argv[sys.argv.index('--') + 1:])
out = Path(a.output)
if out.exists():
    raise RuntimeError('New destination required')
out.mkdir(parents=True)
src = Path(a.source)
digest = hashlib.sha256(src.read_bytes()).hexdigest()
bpy.ops.wm.open_mainfile(filepath=str(src))
scene = bpy.context.scene
arm = next(o for o in scene.objects if o.type == 'ARMATURE')
prop = bpy.data.objects['Prototype_SwordGrip']
arm.animation_data.action = bpy.data.actions['Goblin_Idle']
scene.frame_set(1)
arm.animation_data.action = None
stored = {b.name: b.matrix_basis.copy() for b in arm.pose.bones}
lower_rest = arm.data.bones['Bone_019']
wrist_rest = arm.data.bones['Bone_018']
forearm_axis = (wrist_rest.head_local - lower_rest.head_local).normalized()
flip_axis = forearm_axis - Vector((1, 0, 0)) * forearm_axis.x
flip_axis.normalize()
flip = Quaternion(flip_axis, math.pi)
roll = Quaternion(forearm_axis, math.pi)
center = Vector((.8133814, .14, .605))
bone = arm.data.bones['Bone_017']
prop.matrix_basis = (Matrix.Translation((0, -bone.length, 0)) @
                    bone.matrix_local.inverted() @ Matrix.Translation(center) @
                    Quaternion(Vector((0, 1, 0)), -math.pi/2).to_matrix().to_4x4())
scene.render.engine = 'BLENDER_WORKBENCH'
scene.display.render_aa = '8'
sh = scene.display.shading
sh.light = 'STUDIO'
sh.studio_light = 'paint.sl'
sh.color_type = 'TEXTURE'
sh.show_shadows = False
sh.show_cavity = True
for mat in bpy.data.materials:
    if mat.use_nodes:
        nodes = [n for n in mat.node_tree.nodes if n.type == 'TEX_IMAGE' and
                 n.image and n.image.colorspace_settings.name == 'sRGB']
        if nodes:
            mat.node_tree.nodes.active = nodes[0]
for o in scene.objects:
    if o.type == 'MESH' and not o.name.startswith(('Goblin_', 'Sword_')):
        o.hide_render = True
scene.render.resolution_x = 1280
scene.render.resolution_y = 720
scene.render.resolution_percentage = 100
scene.render.image_settings.file_format = 'PNG'
camera = scene.camera
rows = {}
for name, mix, curl in [('A', 1., 0.), ('D', 1., 12.), ('E', 1., 22.)]:
    for bn, mat in stored.items():
        arm.pose.bones[bn].matrix_basis = mat
    bpy.context.view_layer.update()
    wrist = arm.pose.bones['Bone_018']
    lower = arm.pose.bones['Bone_019']
    delta = wrist.matrix.to_quaternion() @ wrist_rest.matrix_local.to_quaternion().inverted()
    old_head = wrist.head.copy()
    new_lower = lower.matrix.copy()
    new_lower = Matrix.LocRotScale(new_lower.translation,
                    delta @ roll @ lower_rest.matrix_local.to_quaternion(), Vector((1,1,1)))
    hand_rot = roll.slerp(flip, mix)
    lower.matrix = new_lower
    bpy.context.view_layer.update()
    wrist.matrix = Matrix.LocRotScale(old_head, delta @ hand_rot @ wrist_rest.matrix_local.to_quaternion(), Vector((1,1,1)))
    bpy.context.view_layer.update()
    new_delta = wrist.matrix.to_quaternion() @ wrist_rest.matrix_local.to_quaternion().inverted()
    for chain in [(29,28,27),(35,34,33)]:
        for n, amount in zip(chain, (curl, curl, curl/2)):
            pb = arm.pose.bones['Bone_%03d'%n]
            mat = pb.matrix.copy()
            origin = mat.translation.copy()
            q = Quaternion(new_delta @ Vector((1,0,0)), math.radians(amount))
            pb.matrix = Matrix.Translation(origin) @ q.to_matrix().to_4x4() @ Matrix.Translation(-origin) @ mat
            bpy.context.view_layer.update()
    rows[name] = {'mix': mix, 'handRotationRest': list(hand_rot),
                  'forearmRotationRest': list(roll), 'gripCenter': list(center),
                  'bladeAxisRest': [-1,0,0],
                  'wristCorrectionDegrees': math.degrees(roll.rotation_difference(hand_rot).angle),
                  'extraFingerCurlDegrees': curl,
                  'fingerRotations': {'Bone_%03d'%n: list(arm.pose.bones['Bone_%03d'%n].rotation_quaternion) for n in range(27,36)}}
    focus = arm.matrix_world @ arm.pose.bones['Bone_017'].head
    # Fixed actor/world cameras, not a hand-following orientation.
    for label, off in [('front', Vector((.45,-1,.15))),
                       ('back', Vector((.2,1,.25))),
                       ('below', Vector((.45,-.8,-.5))),
                       ('whole', None)]:
        if off is not None:
            camera.location = focus + off
            camera.rotation_euler = (-off).to_track_quat('-Z','Y').to_euler()
            camera.data.ortho_scale = .8
        else:
            target = Vector((0,-.12,.8))
            camera.location = Vector((3.5,-5,2.6))
            camera.rotation_euler = (target-camera.location).to_track_quat('-Z','Y').to_euler()
            camera.data.ortho_scale = 3.8
        scene.render.filepath = str(out/(name+'-'+label+'.png'))
        bpy.ops.render.render(write_still=True)
assert hashlib.sha256(src.read_bytes()).hexdigest() == digest
(out/'variants.json').write_text(json.dumps(rows,indent=2),encoding='utf-8')
print('ANATOMICAL_VARIANTS_COMPLETE '+str(out), flush=True)
