"""Read-only originals -> static, axis/grip-calibrated PBR GLB derivatives."""
import bpy, sys, json, hashlib
from pathlib import Path
from mathutils import Vector, Matrix
import numpy as np
root,destination=map(Path,sys.argv[sys.argv.index('--')+1:])
if destination.exists(): raise RuntimeError('Never overwrite prepared output')
inspection=json.loads((root/'Inspection/r01/fbx-inspection.json').read_text())
for entry in json.loads((root/'raw-inventory.json').read_text(encoding='utf-8-sig')):
    if hashlib.sha256(Path(entry['Path']).read_bytes()).hexdigest().upper()!=entry['SHA256']: raise RuntimeError('Original changed')
specs=[('Shield','Azure_Guardian',.90),('Katana','Crimson_Fang_Katana',1.05),
       ('Wakizashi','Azure_Katana',.60),('Pistol','Golden_Flintlock_Pistol',.38),
       ('Jian','Gilded_Valor',1.0),('Dao','Emerald_Saber',.85),
       ('Nodachi','Moonlit_Katana',1.55),('Rapier','Gilded_Rapier',1.15),
       ('Scimitar','Crescent_Saber',.90),('Falcata','Eagle_Talon_Scimitar',.70)]
destination.mkdir(parents=True); receipts=[]
for name,token,length in specs:
    source=next(p for p in (root/'Raw').glob('*_texture_*/Meshy_AI_model.fbx') if token in p.parent.name)
    record=next(r for r in inspection if Path(r['source'])==source)
    if record['armatures'] or record['actions']: raise RuntimeError('Static contract changed')
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(source),use_image_search=False)
    meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
    if len(meshes)!=1 or not meshes[0].data.uv_layers: raise RuntimeError('Expected single UV mesh')
    obj=meshes[0]; mesh=obj.data; world=obj.matrix_world.copy()
    normals=[Vector(n.vector) for n in mesh.corner_normals]
    coords=np.array([tuple(world@v.co) for v in mesh.vertices]); lo=coords.min(axis=0); hi=coords.max(axis=0)
    rotation=Matrix.Identity(4)
    if name=='Pistol':
        # Examined XZ/XY: barrel -X, top +Z. Same tested V114 gun convention.
        rotation=Matrix(((0,1,0,0),(0,0,-1,0),(-1,0,0,0),(0,0,0,1)))
    elif name=='Wakizashi':
        _,vectors=np.linalg.eigh(np.cov(coords.T)); direction=Vector(vectors[:,-1])
        direction.y=0; direction.normalize()
        if direction.z>0: direction=-direction
        rotation=direction.rotation_difference(Vector((0,0,1))).to_matrix().to_4x4()
    elif name=='Nodachi':
        # Preserve the two authored handles; source tip is -Z, grips +Z.
        rotation=Matrix.Rotation(3.141592653589793,4,'Y')
    elif name=='Falcata':
        # Horizontal handle +X at the lower edge; do not use curved-blade PCA.
        rotation=Matrix.Rotation(1.5707963267948966,4,'Y')
    oriented=np.array([tuple(rotation@Vector(p)) for p in coords]); low=oriented.min(axis=0); high=oriented.max(axis=0)
    axial=2; factor=length/(high[axial]-low[axial])
    if name=='Pistol':
        pivot=rotation@Vector((hi[0]-.12*(hi[0]-lo[0]),(lo[1]+hi[1])/2,lo[2]+.30*(hi[2]-lo[2])))
    elif name=='Shield':
        central=oriented[(np.abs(oriented[:,0])<(high[0]-low[0])*.10)&(np.abs(oriented[:,2])<(high[2]-low[2])*.10)]
        if len(central)<5: raise RuntimeError('Shield rear inspection region missing')
        pivot=Vector((0,float(np.quantile(central[:,1],.95))+.02,0))
    else:
        fraction={'Katana':.14,'Wakizashi':.14,'Jian':.12,'Dao':.12,'Nodachi':.13,'Rapier':.12,'Scimitar':.12,'Falcata':.14}[name]
        z=low[2]+fraction*(high[2]-low[2]); mask=np.abs(oriented[:,2]-z)<(high[2]-low[2])*.025
        if name=='Falcata': mask &= oriented[:,0]<low[0]+.35*(high[0]-low[0])
        band=oriented[mask]
        if len(band)<5: raise RuntimeError('Insufficient grip vertices '+name)
        pivot=Vector((float(np.median(band[:,0])),float(np.median(band[:,1])),z))
    transform=Matrix.Scale(factor,4)@Matrix.Translation(-pivot)@rotation@world
    normal_transform=transform.to_3x3().inverted().transposed()
    mesh.transform(transform); mesh.update()
    mesh.normals_split_custom_set([tuple((normal_transform@n).normalized()) for n in normals])
    obj.matrix_world=Matrix.Identity(4); obj.name=mesh.name=name+'_LOD0'; mesh.materials.clear()
    mat=bpy.data.materials.new(name+'_PBR'); mat.use_nodes=True
    nodes,links=mat.node_tree.nodes,mat.node_tree.links; bsdf=nodes.get('Principled BSDF')
    maps={'BaseColor':next(source.parent.glob('*_texture.png')),'Normal':source.parent/'Meshy_AI_texture_0_normal.png',
          'Metallic':source.parent/'Meshy_AI_texture_0_metallic.png','Roughness':source.parent/'Meshy_AI_texture_0_roughness.png'}
    for channel,path in maps.items():
        im=bpy.data.images.load(str(path),check_existing=False)
        if list(im.size)!=[2048,2048]: raise RuntimeError('Unexpected texture size')
        if channel!='BaseColor': im.colorspace_settings.name='Non-Color'
        node=nodes.new('ShaderNodeTexImage'); node.image=im
        if channel=='Normal':
            normal=nodes.new('ShaderNodeNormalMap'); links.new(node.outputs['Color'],normal.inputs['Color']); links.new(normal.outputs['Normal'],bsdf.inputs['Normal'])
        else: links.new(node.outputs['Color'],bsdf.inputs[{'BaseColor':'Base Color','Metallic':'Metallic','Roughness':'Roughness'}[channel]])
    mesh.materials.append(mat)
    for other in list(bpy.context.scene.objects):
        if other!=obj: bpy.data.objects.remove(other,do_unlink=True)
    mesh.calc_loop_triangles(); triangles=[len(mesh.loop_triangles)]
    for level,ratio in [(1,.45),(2,.18)]:
        lower=obj.copy(); lower.data=mesh.copy(); bpy.context.collection.objects.link(lower)
        lower.name=lower.data.name=name+'_LOD'+str(level)
        bpy.ops.object.select_all(action='DESELECT'); lower.select_set(True); bpy.context.view_layer.objects.active=lower
        dec=lower.modifiers.new('DistanceLOD','DECIMATE'); dec.ratio=ratio; bpy.ops.object.modifier_apply(modifier=dec.name)
        lower.data.update(); lower.data.calc_loop_triangles()
        if not lower.data.uv_layers: raise RuntimeError('Lost UVs')
        triangles.append(len(lower.data.loop_triangles))
    folder=destination/name; folder.mkdir(); output=folder/(name+'.glb')
    bpy.ops.export_scene.gltf(filepath=str(output),export_format='GLB',export_tangents=True,export_animations=False,export_yup=True)
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=str(output))
    if len([o for o in bpy.context.scene.objects if o.type=='MESH'])!=3: raise RuntimeError('GLB LOD count')
    row={'name':name,'source':str(source),'sourceSha256':record['sha256'],'output':str(output),'sha256':hashlib.sha256(output.read_bytes()).hexdigest(),
         'lodTriangles':triangles,'lengthMeters':length,'measuredAxis':axial,'uniformScale':factor,'orientedPivot':list(pivot),
         'category':'weapon','orientationMatrix':[list(r) for r in rotation],
         'limitations':'Static exact-type model, existing animations only. Nodachi has two authored handles; shield rear has no added grip geometry. Pistol support/hand pose and Unity LOD appearance require visual review.'}
    receipts.append(row); print('PREPARED '+json.dumps(row),flush=True)
(destination/'receipts.json').write_text(json.dumps(receipts,indent=2),encoding='utf-8')
