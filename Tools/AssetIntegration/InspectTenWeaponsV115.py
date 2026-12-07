"""Read-only Blender inspection and UV-coloured CPU projections; not Unity evidence."""
import bpy, json, sys, hashlib, struct, zlib
from pathlib import Path
import numpy as np
from mathutils import Vector
root, output = map(Path,sys.argv[sys.argv.index('--')+1:])
if output.exists(): raise RuntimeError('Never overwrite inspection')
output.mkdir(parents=True)
rows=[]
for source in sorted((root/'Raw').rglob('*.fbx')):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(source),use_image_search=False)
    meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
    points=np.array([tuple(o.matrix_world@v.co) for o in meshes for v in o.data.vertices])
    row={'source':str(source),'sha256':hashlib.sha256(source.read_bytes()).hexdigest(),
         'min':points.min(axis=0).tolist(),'max':points.max(axis=0).tolist(),
         'armatures':len([o for o in bpy.context.scene.objects if o.type=='ARMATURE']),
         'actions':len(bpy.data.actions),'meshes':[]}
    for obj in meshes:
        obj.data.calc_loop_triangles()
        row['meshes'].append({'name':obj.name,'vertices':len(obj.data.vertices),'triangles':len(obj.data.loop_triangles),'uvLayers':len(obj.data.uv_layers)})
    rows.append(row)
    if '_texture_' not in source.parent.name: continue
    if len(meshes)!=1 or not meshes[0].data.uv_layers: raise RuntimeError('Textured mesh contract')
    obj=meshes[0]; mesh=obj.data
    images=list(source.parent.glob('*_texture.png'))
    if len(images)!=1: raise RuntimeError('Ambiguous texture')
    im=bpy.data.images.load(str(images[0])); pixels=np.empty(len(im.pixels),np.float32); im.pixels.foreach_get(pixels)
    pixels=pixels.reshape((im.size[1],im.size[0],4))
    row['textureSize']=list(im.size)
    cell=400; height=500
    canvas=np.full((height,cell*3,3),30,np.uint8)
    coords=np.array([tuple(obj.matrix_world@v.co) for v in mesh.vertices]); uvs=mesh.uv_layers.active.data
    for projection,(haxis,vaxis,depthaxis) in enumerate([(0,2,1),(1,2,0),(0,1,2)]):
        ranges=np.ptp(coords,axis=0); scale=min((cell-30)/max(ranges[haxis],1e-8),(height-30)/max(ranges[vaxis],1e-8))
        p=np.stack([cell/2+(coords[:,haxis]-(coords[:,haxis].min()+coords[:,haxis].max())/2)*scale,
                    height/2-(coords[:,vaxis]-(coords[:,vaxis].min()+coords[:,vaxis].max())/2)*scale],axis=1)
        depth=np.full((height,cell),-np.inf)
        for face in mesh.loop_triangles:
            ids=list(face.vertices); a,b,c=p[ids]
            den=(b[1]-c[1])*(a[0]-c[0])+(c[0]-b[0])*(a[1]-c[1])
            if abs(den)<1e-8: continue
            uv=sum((uvs[i].uv for i in face.loops),Vector((0,0)))/3
            color=pixels[int(uv.y*im.size[1])%im.size[1],int(uv.x*im.size[0])%im.size[0],:3]
            normal=np.cross(coords[ids[1]]-coords[ids[0]],coords[ids[2]]-coords[ids[0]])
            shade=.6+.4*abs(normal[depthaxis])/max(np.linalg.norm(normal),1e-8)
            color=np.clip(color**(1/2.2)*255*shade,0,255).astype(np.uint8)
            xs=np.arange(max(0,int(np.floor(p[ids,0].min()))),min(cell-1,int(np.ceil(p[ids,0].max())))+1)
            for y in range(max(0,int(np.floor(p[ids,1].min()))),min(height-1,int(np.ceil(p[ids,1].max())))+1):
                u=((b[1]-c[1])*(xs-c[0])+(c[0]-b[0])*(y-c[1]))/den
                v=((c[1]-a[1])*(xs-c[0])+(a[0]-c[0])*(y-c[1]))/den; w=1-u-v
                z=u*coords[ids[0],depthaxis]+v*coords[ids[1],depthaxis]+w*coords[ids[2],depthaxis]
                hit=(u>=0)&(v>=0)&(w>=0)&(z>depth[y,xs])
                canvas[y,projection*cell+xs[hit]]=color; depth[y,xs[hit]]=z[hit]
    def chunk(kind,payload): return struct.pack('>I',len(payload))+kind+payload+struct.pack('>I',zlib.crc32(kind+payload)&0xffffffff)
    raw=b''.join(b'\0'+line.tobytes() for line in canvas)
    imagepath=output/(source.parent.name+'.png')
    imagepath.write_bytes(b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',cell*3,height,8,2,0,0,0))+chunk(b'IDAT',zlib.compress(raw))+chunk(b'IEND',b''))
    row['projection']=str(imagepath)
    print('INSPECTED '+source.parent.name,flush=True)
(output/'fbx-inspection.json').write_text(json.dumps(rows,indent=2),encoding='utf-8')
