"""Native CPU-rendered diagnostic poses, not approved gameplay animations.

Read the supplied rig only; write a new review directory. Use guarded Blender.
Pose axes come from the imported rest segments, not arbitrary Bone_ name parity.
No original bind, vertex group, material file or animation is exported/rewritten.
"""
import hashlib
import json
import math
from pathlib import Path
import sys

import bpy
from mathutils import Quaternion, Vector


source, output = map(Path, sys.argv[sys.argv.index('--') + 1:])
source = source.resolve()
if output.exists():
    raise RuntimeError('Use a NEW review directory')
source_hash = hashlib.sha256(source.read_bytes()).hexdigest()
output.mkdir(parents=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(source), use_anim=False, use_image_search=False)
rigs = [o for o in bpy.context.scene.objects if o.type == 'ARMATURE']
meshes = [o for o in bpy.context.scene.objects if o.type == 'MESH']
if len(rigs) != 1 or len(meshes) != 1:
    raise RuntimeError('Ambiguous rig/body')
rig, body = rigs[0], meshes[0]
if not any(m.type == 'ARMATURE' and m.object == rig for m in body.modifiers):
    raise RuntimeError('Missing source armature binding')

# Only the in-memory diagnostic material: actual supplied color, neutral lighting.
# This does not certify final PBR/Unity material behavior.
material = bpy.data.materials.new('Diagnostic.SourceBaseColor')
material.use_nodes = True
bsdf = material.node_tree.nodes.get('Principled BSDF')
bsdf.inputs['Roughness'].default_value = .7
tex = material.node_tree.nodes.new('ShaderNodeTexImage')
tex.image = bpy.data.images.load(str(source.parent / 'Meshy_AI_texture_0.png'))
material.node_tree.links.new(tex.outputs['Color'], bsdf.inputs['Base Color'])
body.data.materials.clear()
body.data.materials.append(material)
for polygon in body.data.polygons:
    polygon.use_smooth = True

scene = bpy.context.scene
scene.render.engine = 'CYCLES'
scene.cycles.device = 'CPU'
scene.cycles.samples = 12
scene.cycles.use_denoising = False
scene.render.threads_mode = 'FIXED'
scene.render.threads = 2
scene.render.resolution_x = 600
scene.render.resolution_y = 720
scene.render.resolution_percentage = 100
scene.render.image_settings.file_format = 'PNG'
scene.render.image_settings.color_mode = 'RGB'
scene.render.image_settings.compression = 80
scene.render.film_transparent = False
scene.world = bpy.data.worlds.new('DiagnosticWorld')
scene.world.use_nodes = True
scene.world.node_tree.nodes['Background'].inputs[0].default_value = (.065, .075, .09, 1)
scene.world.node_tree.nodes['Background'].inputs[1].default_value = .7
scene.view_settings.view_transform = 'Standard'

def aim(obj, target):
    obj.rotation_euler = (Vector(target) - obj.location).to_track_quat('-Z', 'Y').to_euler()

for name, position, energy, size in (
    ('Key', (-3, -4, 5), 450, 4), ('Fill', (3, -1, 3), 200, 3),
    ('Back', (0, 3, 4), 300, 3)):
    light = bpy.data.lights.new(name, 'AREA')
    light.energy, light.shape, light.size = energy, 'DISK', size
    obj = bpy.data.objects.new(name, light)
    scene.collection.objects.link(obj)
    obj.location = position
    aim(obj, (0, 0, .9))
camera_data = bpy.data.cameras.new('DiagnosticCamera')
camera_data.type = 'ORTHO'
camera = bpy.data.objects.new('DiagnosticCamera', camera_data)
scene.collection.objects.link(camera)
scene.camera = camera


def point(name):
    return rig.matrix_world @ rig.data.bones[name].head_local


def direction(name):
    bone = rig.data.bones[name]
    return (rig.matrix_world.to_3x3() @ (bone.tail_local - bone.head_local)).normalized()


def reset():
    for bone in rig.pose.bones:
        bone.matrix_basis.identity()
    bpy.context.view_layer.update()


def rotate(name, axis, angle):
    # Axis is a world-space REST axis. Parent/child rotations are intentionally
    # relative joint rotations, not claimed to be a world-space IK solution.
    bone = rig.pose.bones[name]
    local = (rig.matrix_world.to_3x3() @ bone.bone.matrix_local.to_3x3()).inverted() @ Vector(axis)
    bone.rotation_mode = 'QUATERNION'
    bone.rotation_quaternion = Quaternion(local.normalized(), math.radians(angle))


def geometry():
    bpy.context.view_layer.update()
    evaluated = body.evaluated_get(bpy.context.evaluated_depsgraph_get())
    mesh = evaluated.to_mesh()
    coords = [evaluated.matrix_world @ v.co for v in mesh.vertices]
    edges = [tuple(edge.vertices) for edge in mesh.edges]
    evaluated.to_mesh_clear()
    if any(not math.isfinite(c) for vertex in coords for c in vertex):
        raise RuntimeError('Non-finite deformation')
    return coords, edges


imported_pose, _ = geometry()
imported_basis = {b.name: [list(row) for row in b.matrix_basis] for b in rig.pose.bones}
# FBX import can retain a non-identity initial basis. Compare every diagnostic
# against the SAME explicit zero pose, not import-time basis versus reset basis.
reset()
rest, edges = geometry()
import_to_zero_error = max((a-b).length for a,b in zip(imported_pose, rest))
edge_rest = [(rest[a] - rest[b]).length for a, b in edges]
elbow_a = direction('Bone_023').cross(direction('Bone_022')).normalized()
elbow_b = direction('Bone_028').cross(direction('Bone_027')).normalized()
hand_a = [('Bone_' + f'{index:03}', (0, 1, 0), angle)
          for base in (37, 41, 45, 49) for index, angle in ((base, 35), (base-1, 45), (base-2, 35))]
hand_b = [('Bone_' + f'{index:03}', (0, -1, 0), angle)
          for base in (57, 61, 65, 69) for index, angle in ((base, 35), (base-1, 45), (base-2, 35))]

# Explicit side labels avoid asserting left/right from unverified source axes.
# Source front is -Y, visually confirmed in Native-r01; leg flexion is not +X hip extension.
cases = [
    ('00-Rest', [], 'full'),
    ('01-ShouldersRaised', [('Bone_024', (0, 1, 0), -10), ('Bone_029', (0, 1, 0), 10),
                           ('Bone_023', (0, 1, 0), -70), ('Bone_028', (0, 1, 0), 70)], 'full'),
    ('02-ElbowsFlexed', [('Bone_022', tuple(elbow_a), 65), ('Bone_027', tuple(elbow_b), 65)], 'upper'),
    ('03-ForearmTwist', [('Bone_022', tuple(direction('Bone_022')), 60),
                        ('Bone_027', tuple(direction('Bone_027')), -60)], 'upper'),
    ('04-HipKneeFlex', [('Bone_011', (1, 0, 0), -45), ('Bone_010', (1, 0, 0), 90),
                      ('Bone_016', (1, 0, 0), -25), ('Bone_015', (1, 0, 0), 55)], 'lower'),
    ('05-Ankles', [('Bone_009', (1, 0, 0), -20), ('Bone_014', (1, 0, 0), 20)], 'lower'),
    ('06-TorsoHead', [('Bone_004', (0, 0, 1), 20), ('Bone_018', (0, 0, 1), -30)], 'upper'),
    ('07-HandA-Rest', [], 'hand_a'),
    ('08-HandA-Curl', hand_a, 'hand_a'),
    ('09-HandB-Rest', [], 'hand_b'),
    ('10-HandB-Curl', hand_b, 'hand_b'),
    ('11-ThumbA', [('Bone_033', (0, 1, 0), -25), ('Bone_032', (0, 1, 0), -25)], 'hand_a'),
    ('12-ThumbB', [('Bone_053', (0, 1, 0), 25), ('Bone_052', (0, 1, 0), 25)], 'hand_b'),
]
frames = {
    'full': (Vector((0, 0, .85)), 1.94),
    'upper': (Vector((0, 0, 1.22)), 1.08),
    'lower': (Vector((0, .12, .51)), 1.32),
    'hand_a': (point('Bone_020') + Vector((.01, 0, -.015)), .27),
    'hand_b': (point('Bone_025') + Vector((-.01, 0, -.015)), .27),
}
samples = []
for label, rotations, framing in cases:
    reset()
    for name, axis, angle in rotations:
        rotate(name, axis, angle)
    posed, _ = geometry()
    ratios = sorted((posed[a]-posed[b]).length / length
                    for (a, b), length in zip(edges, edge_rest) if length > 1e-6)
    sample = {'case': label, 'rotationsRestWorldAxisDegrees': rotations,
              'maximumDisplacementMeters': max((a-b).length for a,b in zip(posed, rest)),
              'edgeRatioMin': min(ratios), 'edgeRatioMax': max(ratios),
              'edgeRatioP99': ratios[int(.99*(len(ratios)-1))],
              'edgesUnderHalf': sum(r < .5 for r in ratios),
              'edgesAboveDouble': sum(r > 2 for r in ratios), 'images': []}
    target, scale = frames[framing]
    # Fixed region/framing across rest/curl, no camera following individual fingers.
    views = [('front', (0, -4, 0)), ('side', (4, 0, 0))]
    if framing in ('hand_a', 'hand_b'):
        views = [('palm-side', ((-4 if framing == 'hand_a' else 4), -1, .3)),
                 ('back-side', ((4 if framing == 'hand_a' else -4), 1, .3))]
    elif framing == 'full':
        views.append(('back', (0, 4, 0)))
    for view, offset in views:
        camera.location = target + Vector(offset)
        camera_data.ortho_scale = scale
        aim(camera, target)
        filename = label + '-' + view + '.png'
        scene.render.filepath = str(output / filename)
        bpy.ops.render.render(write_still=True)
        sample['images'].append(filename)
    samples.append(sample)
    print('DETAIL_REVIEW ' + label, flush=True)
    # Preserve a small resumable report even if a later guard interrupts the run.
    (output / 'review.json').write_text(json.dumps({
        'source': str(source), 'sha256': source_hash, 'blender': bpy.app.version_string,
        'completed': False, 'samples': samples,
        'limits': 'Native Blender skin evaluation + Cycles CPU, neutral base-color diagnostic. Not Unity, not production material, not IK/approved clips, not a collision test. Extreme edge ratios flag inspection, not automatic failure/approval.'
    }, indent=2), encoding='utf-8')
reset()
reset_coords, _ = geometry()
reset_error = max((a-b).length for a,b in zip(rest, reset_coords))
final_source_hash = hashlib.sha256(source.read_bytes()).hexdigest()
(output / 'reset.json').write_text(json.dumps({
    'importedToExplicitZeroPoseDifferenceMeters': import_to_zero_error,
    'explicitZeroPoseResetErrorMeters': reset_error,
    'sourceSha256Before': source_hash, 'sourceSha256After': final_source_hash,
    'importedBasis': imported_basis,
}, indent=2), encoding='utf-8')
if reset_error > 1e-6 or final_source_hash != source_hash:
    raise RuntimeError('Rest reset or source preservation failed')
report = json.loads((output / 'review.json').read_text(encoding='utf-8'))
report.update(completed=True, restResetErrorMeters=reset_error,
              importedToExplicitZeroPoseDifferenceMeters=import_to_zero_error)
(output / 'review.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
print('DETAIL_REVIEW_COMPLETE', flush=True)
