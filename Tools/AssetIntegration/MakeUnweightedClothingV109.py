"""Create ONE genuine unweighted garment fixture from owned kit geometry.

Not a Meshy sample. Original skin weights are removed BEFORE FBX export;
the transfer under test must recover them from a selected donor surface.
Only exact new paths may be passed. Master FBX is read-only.
"""
import bpy, json, pathlib, sys, hashlib

args=sys.argv[sys.argv.index("--")+1:]
if len(args)!=2:
    raise RuntimeError("Exact body FBX and NEW raw-garment FBX required")
body,output=[pathlib.Path(p).resolve() for p in args]
if not body.is_file() or output.exists() or body==output:
    raise RuntimeError("Source missing or destination collision")
source_digest=hashlib.sha256(body.read_bytes()).hexdigest()
bpy.ops.object.select_all(action="SELECT");bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.fbx(filepath=str(body),use_anim=False,use_custom_props=False,colors_type="LINEAR")
matches=[o for o in bpy.data.objects if o.type=="MESH" and o.name=="Top0_LOD0"]
if len(matches)!=1:
    raise RuntimeError("Top0_LOD0 missing: "+str([o.name for o in bpy.data.objects if o.type=="MESH"]))
source=matches[0];piece=source.copy();piece.data=source.data.copy();bpy.context.collection.objects.link(piece)
matrix=source.matrix_world.copy();piece.parent=None;piece.matrix_world=matrix
piece.modifiers.clear();piece.vertex_groups.clear()
if piece.data.shape_keys:piece.shape_key_clear()
# A modest collar widening makes this a new geometry fixture, not a replay of
# stored weights. No exotic topology or claim that any Meshy garment will fit.
for vertex in piece.data.vertices:
    if vertex.co.z>1.35:vertex.co.x*=1.008
piece.name="Top12_raw";piece.data.name="Top12_raw"
bpy.ops.object.select_all(action="DESELECT");piece.select_set(True);bpy.context.view_layer.objects.active=piece
output.parent.mkdir(parents=True,exist_ok=True)
bpy.ops.export_scene.fbx(filepath=str(output),use_selection=True,object_types={"MESH"},
                        add_leaf_bones=False,bake_anim=False,use_mesh_modifiers=False,
                        axis_forward="-Z",axis_up="Y",mesh_smooth_type="OFF",use_custom_props=False,
                        colors_type="LINEAR",apply_scale_options="FBX_SCALE_UNITS")
if hashlib.sha256(body.read_bytes()).hexdigest()!=source_digest:raise RuntimeError("Source changed")
receipt={"body":str(body),"bodySHA256":source_digest,"out":str(output),
         "sha256":hashlib.sha256(output.read_bytes()).hexdigest(),"vertices":len(piece.data.vertices),
         "groups":len(piece.vertex_groups),"armatureModifiers":sum(m.type=="ARMATURE" for m in piece.modifiers),
         "scope":"Owned real shirt mesh, weights and rig removed; NOT new Meshy artwork"}
output.with_suffix(".source.json").write_text(json.dumps(receipt,indent=2),encoding="utf8")
print(json.dumps(receipt))
