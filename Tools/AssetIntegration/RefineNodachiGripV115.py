"""Preserve the two authored handles; translate native derivatives onto the primary grip."""
import bpy,sys,json,hashlib
from pathlib import Path
from mathutils import Matrix,Vector
import numpy as np
package,target=map(Path,sys.argv[sys.argv.index('--')+1:])
receipt=target.parent/'nodachi-grip-r02.json'
if target.exists() or receipt.exists(): raise RuntimeError('Never overwrite a derivative/receipt')
manifest=json.loads((package/'manifest.json').read_text())
for f in manifest['files']:
    source=package/f['path']
    if not source.resolve().is_relative_to(package.resolve()) or hashlib.sha256(source.read_bytes()).hexdigest()!=f['sha256']: raise RuntimeError('Canonical bytes changed')
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=str(package/'model.glb'))
meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
base=next(o for o in meshes if o.name.endswith('_LOD0'))
coords=np.array([tuple(base.matrix_world@v.co) for v in base.data.vertices])
band=coords[(np.abs(coords[:,2])<.04)&(coords[:,0]>.004)]
if len(band)<12: raise RuntimeError('Primary-handle selection has insufficient evidence')
grip=Vector((float(np.median(band[:,0])),float(np.median(band[:,1])),0))
if not .01<grip.x<.10: raise RuntimeError('Unexpected primary-grip offset')
length=float(np.ptp(coords[:,2])); fit={}
for obj in meshes:
    original=np.array([tuple(obj.matrix_world@v.co) for v in obj.data.vertices])
    factor=1 if obj==base else length/float(np.ptp(original[:,2]))
    obj.data.transform(Matrix.Scale(factor,4)@Matrix.Translation(-grip)@obj.matrix_world)
    obj.matrix_world=Matrix.Identity(4);obj.data.update()
    if obj.data.validate(clean_customdata=True): raise RuntimeError('Mesh unexpectedly needs repair')
    fit[obj.name]=factor
bpy.ops.export_scene.fbx(filepath=str(target),object_types={'MESH'},use_mesh_modifiers=False,bake_anim=False,add_leaf_bones=False,axis_forward='-Z',axis_up='Y',apply_unit_scale=True,apply_scale_options='FBX_SCALE_ALL',path_mode='STRIP')
receipt.write_text(json.dumps({'canonical':str(package),'primaryGripOffsetMeters':list(grip),'selectedVertices':len(band),'lodUniformFit':fit,'target':str(target),'sha256':hashlib.sha256(target.read_bytes()).hexdigest(),'scope':'Translation to primary handle only; both authored handles, UVs/materials and LOD0 topology preserved.'},indent=2))
print('NODACHI_GRIP_REFINED',list(grip),flush=True)
