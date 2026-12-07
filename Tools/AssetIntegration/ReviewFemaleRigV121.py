"""Native Blender pose/weight audit of the owner's female base, originals read-only.

CPU projections use actual evaluated skinned triangles, no AI/interpolation.
They are Blender diagnostic evidence, never Unity/gameplay/device certification.
Run only with InvokeGuardedBlender.ps1. No rig/bind/weight changes are exported.
"""
import bpy
import hashlib
import json
import math
from pathlib import Path
import struct
import sys
import zlib
import numpy as np
from mathutils import Quaternion, Vector

source, output = map(Path, sys.argv[sys.argv.index('--')+1:])
if output.exists():
    raise RuntimeError('Never overwrite a rig review')
source = source.resolve()
original_hash = hashlib.sha256(source.read_bytes()).hexdigest()
output.mkdir(parents=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(source), use_anim=False, use_image_search=False)
rigs = [o for o in bpy.context.scene.objects if o.type == 'ARMATURE']
meshes = [o for o in bpy.context.scene.objects if o.type == 'MESH']
if len(rigs) != 1 or len(meshes) != 1:
    raise RuntimeError('Choose exact single body and rig; ambiguous payload')
rig, body = rigs[0], meshes[0]
if not any(m.type == 'ARMATURE' and m.object == rig for m in body.modifiers):
    raise RuntimeError('Mesh is not bound to the supplied rig')
rig.show_in_front = True
rig.data.display_type = 'OCTAHEDRAL'
material_image = source.parent / 'Meshy_AI_texture_0.png'
image = bpy.data.images.load(str(material_image))
pixels = np.empty(len(image.pixels), dtype=np.float32)
image.pixels.foreach_get(pixels)
pixels = pixels.reshape((image.size[1], image.size[0], 4))
bones = []
for bone in rig.data.bones:
    bones.append({'name': bone.name, 'parent': bone.parent.name if bone.parent else None,
                  'head': list(rig.matrix_world @ bone.head_local),
                  'tail': list(rig.matrix_world @ bone.tail_local),
                  'length': bone.length, 'deform': bone.use_deform,
                  'determinant': bone.matrix_local.determinant()})
weight_sums = [sum(g.weight for g in vertex.groups) for vertex in body.data.vertices]
stats = {'vertices': len(body.data.vertices), 'bones': len(bones),
         'unweighted': sum(w <= 1e-8 for w in weight_sums),
         'maxSumError': max(abs(w-1) for w in weight_sums),
         'maxInfluences': max(len(v.groups) for v in body.data.vertices),
         'nonFiniteWeights': sum(not math.isfinite(g.weight) or g.weight < 0 for v in body.data.vertices for g in v.groups),
         'zeroLengthBones': [b['name'] for b in bones if b['length'] < 1e-6]}
if stats['unweighted'] or stats['nonFiniteWeights']:
    raise RuntimeError('Invalid source binding; report before any transfer')


def evaluated():
    bpy.context.view_layer.update()
    obj = body.evaluated_get(bpy.context.evaluated_depsgraph_get())
    mesh = obj.to_mesh()
    mesh.calc_loop_triangles()
    coords = np.array([tuple(obj.matrix_world @ v.co) for v in mesh.vertices])
    triangles = [(list(t.vertices), list(t.loops)) for t in mesh.loop_triangles]
    uv = np.array([tuple(v.uv) for v in mesh.uv_layers.active.data])
    obj.to_mesh_clear()
    if not np.isfinite(coords).all():
        raise RuntimeError('Non-finite deformed geometry')
    return coords, triangles, uv


rest, faces, uv = evaluated()
center = (rest.min(axis=0) + rest.max(axis=0))*.5
span = np.ptp(rest, axis=0)


def write_png(path, data):
    h, w = data.shape[:2]
    def chunk(kind, payload):
        return struct.pack('>I', len(payload)) + kind + payload + struct.pack('>I', zlib.crc32(kind+payload)&0xffffffff)
    raw = b''.join(b'\0' + line.tobytes() for line in data)
    path.write_bytes(b'\x89PNG\r\n\x1a\n' + chunk(b'IHDR', struct.pack('>IIBBBBB', w,h,8,2,0,0,0)) + chunk(b'IDAT', zlib.compress(raw)) + chunk(b'IEND', b''))


def projection(coords, label):
    width, height = 400, 560
    canvas = np.full((height, width*3, 3), 33, np.uint8)
    # Both frontal sides are shown; source-facing direction is verified visually.
    for panel, (horizontal, depth) in enumerate([(np.array([1.,0,0]),np.array([0.,-1,0])),
                                               (np.array([-1.,0,0]),np.array([0.,1,0])),
                                               (np.array([0.,1,0]),np.array([1.,0,0]))]):
        scale = min((width-44)/max(span[0],.6), (height-44)/span[2])
        screen = np.stack([width*.5 + ((coords-center)@horizontal)*scale,
                           height*.5 - (coords[:,2]-center[2])*scale],axis=1)
        depth_values = coords@depth
        buffer = np.full((height,width), -np.inf)
        for indices, loops in faces:
            a,b,c = screen[indices]
            denominator = (b[1]-c[1])*(a[0]-c[0])+(c[0]-b[0])*(a[1]-c[1])
            if abs(denominator)<1e-9:
                continue
            sample = uv[loops].mean(axis=0)
            color = pixels[int(sample[1]*image.size[1])%image.size[1],int(sample[0]*image.size[0])%image.size[0],:3]
            normal = np.cross(coords[indices[1]]-coords[indices[0]],coords[indices[2]]-coords[indices[0]])
            lighting = .65 + .35*abs(normal@depth)/max(np.linalg.norm(normal),1e-9)
            color = np.clip(color**(1/2.2)*255*lighting,0,255).astype(np.uint8)
            xs = np.arange(max(0,int(np.floor(screen[indices,0].min()))),min(width-1,int(np.ceil(screen[indices,0].max())))+1)
            for y in range(max(0,int(np.floor(screen[indices,1].min()))),min(height-1,int(np.ceil(screen[indices,1].max())))+1):
                u=((b[1]-c[1])*(xs-c[0])+(c[0]-b[0])*(y-c[1]))/denominator
                v=((c[1]-a[1])*(xs-c[0])+(a[0]-c[0])*(y-c[1]))/denominator
                w=1-u-v
                z=u*depth_values[indices[0]]+v*depth_values[indices[1]]+w*depth_values[indices[2]]
                hit=(u>=0)&(v>=0)&(w>=0)&(z>buffer[y,xs])
                canvas[y,panel*width+xs[hit]]=color
                buffer[y,xs[hit]]=z[hit]
    write_png(output/(label+'.png'), canvas)


def reset_pose():
    for pb in rig.pose.bones:
        pb.matrix_basis.identity()


def rotate_world(bone, axis, degrees):
    pb=rig.pose.bones[bone]
    local=(rig.matrix_world.to_3x3()@pb.bone.matrix_local.to_3x3()).inverted()@Vector(axis)
    pb.rotation_mode='QUATERNION'
    pb.rotation_quaternion=Quaternion(local.normalized(),math.radians(degrees))


# Explicit test joints from the supplied hierarchy. Anatomical mapping remains
# subject to world-coordinate/visual review, not inferred from the Bone_ prefix.
poses=[('00-Rest', []),
       ('01-ArmJointA', [('Bone_023',(0,1,0),25)]),
       ('02-ElbowJointA', [('Bone_022',(1,0,0),60)]),
       ('03-ElbowJointB', [('Bone_027',(1,0,0),60)]),
       ('04-KneeJointA', [('Bone_010',(1,0,0),55)]),
       ('05-KneeJointB', [('Bone_015',(1,0,0),55)]),
       ('06-HipJointA', [('Bone_011',(1,0,0),35)]),
       ('07-HeadJoint', [('Bone_018',(0,0,1),25)]),
       ('08-DigitsA', [(name,(0,0,1),35) for name in ('Bone_032','Bone_036','Bone_040','Bone_044','Bone_048')]),
       ('09-DigitsB', [(name,(0,0,-1),35) for name in ('Bone_052','Bone_056','Bone_060','Bone_064','Bone_068')])]
samples=[]
for label, rotations in poses:
    reset_pose()
    for name, axis, degrees in rotations:
        if name not in rig.pose.bones:
            raise RuntimeError('Explicit review joint absent: '+name)
        rotate_world(name,axis,degrees)
    coords,_,_=evaluated()
    projection(coords,label)
    samples.append({'pose':label,'joints':rotations,'maximumVertexDisplacement':float(np.linalg.norm(coords-rest,axis=1).max()),
                    'min':coords.min(axis=0).tolist(),'max':coords.max(axis=0).tolist()})
    print('RIG_REVIEW '+label,flush=True)
reset_pose()
bpy.context.view_layer.update()
bpy.ops.wm.save_as_mainfile(filepath=str(output/'FemaleRigReview.blend'))
if hashlib.sha256(source.read_bytes()).hexdigest()!=original_hash:
    raise RuntimeError('Source changed')
(output/'review.json').write_text(json.dumps({'source':str(source),'sha256':original_hash,'blender':bpy.app.version_string,
    'stats':stats,'bones':bones,'poses':samples,'scope':'Actual native Blender deformation, fixed-scale CPU triangle projections. Poses are inspection tests, not approved animations. Numerical checks do not certify anatomy, contact, clipping, bind parity with project, material finality, Unity, LOD or devices.'},indent=2),encoding='utf-8')
