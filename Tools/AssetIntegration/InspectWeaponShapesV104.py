"""CPU orthographic source inspection, no GPU/provider, not engine evidence."""
import bpy
import sys
import json
import zlib
import struct
import numpy as np
from pathlib import Path
from mathutils import Vector
root, output = map(Path, sys.argv[sys.argv.index('--')+1:])
if output.exists():
    raise RuntimeError('Do not overwrite inspection')
specs = [('Sword','01a12924-85e5-70a3-8e5e-0f7065136ac9'),
         ('Dagger','01a12927-19c6-7437-b533-6f741abb5386'),
         ('Axe','01a12928-0b41-70c6-a3af-63be6710fcea'),
         ('Spear','01a12928-7134-741f-85c6-0e5eb0de7be8'),
         ('Hammer','01a12929-8221-71f8-bf92-a2f282cc9204'),
         ('Staff','01a1292a-931a-71cc-87d4-df81e1339ae1')]
canvas = np.zeros((500, 1200, 3),dtype=np.uint8)+18
results = []
for index,(name,folder) in enumerate(specs):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(root/folder/'Meshy_AI_model.fbx'),use_image_search=False)
    obj = next(o for o in bpy.context.scene.objects if o.type=='MESH')
    coords = np.array([tuple(obj.matrix_world @ v.co) for v in obj.data.vertices])
    sizes = np.ptp(coords,axis=0)
    axial = int(np.argmax(sizes))
    thin = int(np.argmin(sizes))
    radial = next(i for i in range(3) if i not in (axial,thin))
    image = bpy.data.images.load(str(next((root/folder).glob('*_texture.png'))))
    pixels = np.empty(len(image.pixels),dtype=np.float32)
    image.pixels.foreach_get(pixels)
    pixels = pixels.reshape((image.size[1],image.size[0],4))
    obj.data.calc_loop_triangles()
    scale = 440/sizes[axial]
    projected = np.empty((len(coords),2))
    projected[:,0] = 100+(coords[:,radial]-(coords[:,radial].min()+coords[:,radial].max())/2)*scale
    projected[:,1] = 470-(coords[:,axial]-coords[:,axial].min())*scale
    depth = np.zeros((500,200))-np.inf
    uvs = obj.data.uv_layers.active.data
    for face in obj.data.loop_triangles:
        ids = list(face.vertices)
        points = projected[ids]
        uv = sum((uvs[i].uv for i in face.loops),Vector((0,0)))/3
        color = pixels[int(uv.y*image.size[1])%image.size[1],int(uv.x*image.size[0])%image.size[0],:3]
        normal = np.cross(coords[ids[1]]-coords[ids[0]],coords[ids[2]]-coords[ids[0]])
        lighting = .35+.65*abs(normal[thin])/max(1e-8,np.linalg.norm(normal))
        color = np.clip(color**(1/2.2)*255*lighting,0,255).astype(np.uint8)
        a,b,c = points
        denom = (b[1]-c[1])*(a[0]-c[0])+(c[0]-b[0])*(a[1]-c[1])
        if abs(denom)<1e-8:
            continue
        for y in range(max(0,int(np.floor(points[:,1].min()))),min(499,int(np.ceil(points[:,1].max())))+1):
            xs = np.arange(max(0,int(np.floor(points[:,0].min()))),min(199,int(np.ceil(points[:,0].max())))+1)
            p = ((b[1]-c[1])*(xs-c[0])+(c[0]-b[0])*(y-c[1]))/denom
            q = ((c[1]-a[1])*(xs-c[0])+(a[0]-c[0])*(y-c[1]))/denom
            r = 1-p-q
            z = p*coords[ids[0],thin]+q*coords[ids[1],thin]+r*coords[ids[2],thin]
            hit = (p>=0)&(q>=0)&(r>=0)&(z>depth[y,xs])
            canvas[y,index*200+xs[hit]] = color
            depth[y,xs[hit]] = z[hit]
    results.append({'name':name,'column':index+1,'axial':axial,'radial':radial,'thin':thin})
def chunk(kind,payload):
    return struct.pack('>I',len(payload))+kind+payload+struct.pack('>I',zlib.crc32(kind+payload)&0xffffffff)
raw = b''.join(b'\0'+row.tobytes() for row in canvas)
output.parent.mkdir(parents=True,exist_ok=True)
output.write_bytes(b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',1200,500,8,2,0,0,0))+chunk(b'IDAT',zlib.compress(raw))+chunk(b'IEND',b''))
print(json.dumps(results),flush=True)
