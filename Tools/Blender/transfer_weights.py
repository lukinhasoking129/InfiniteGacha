"""Project adaptation of the owner's untested transfer_weights.py (v0.109.0).

Local Blender 4.4 pipeline; never rewrites body/piece sources or an existing output.
Nearest-surface weights do NOT repair fit, topology, crossed limbs or missing body
surfaces. Inspect every new garment in motion before admitting it to the catalog.
The supplied original and its SHA256 are retained in Docs/0.109.0/Source.
"""
import argparse
import hashlib
import json
import math
import pathlib
import sys
import bpy


def parse_args():
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--body", required=True)
    p.add_argument("--piece", required=True)
    p.add_argument("--out", required=True)
    p.add_argument("--name", default="TransferredGarment")
    p.add_argument("--source-mesh", action="append", default=[],
                   help="Exact donor name; repeat for an explicitly chosen compatible surface set")
    p.add_argument("--piece-mesh", help="Exact garment name when the source has multiple meshes")
    p.add_argument("--body-colors", choices=("LINEAR", "SRGB", "NONE"), default="LINEAR",
                   help="Kit palette channels are numeric category masks, not SRGB colors")
    p.add_argument("--piece-colors", choices=("LINEAR", "SRGB", "NONE"), default="LINEAR",
                   help="Use LINEAR for kit palette masks; choose SRGB only for actual color data")
    p.add_argument("--vertex-group-limit", type=int, choices=range(1,5), default=4)
    p.add_argument("--max-distance", type=float, default=.08,
                   help="Maximum nearest-surface distance in Blender world units/meters")
    p.add_argument("--blend-out", help="Optional NEW .blend for direct pose inspection")
    p.add_argument("--report", help="Optional NEW JSON; default <out>.weights.json")
    return p.parse_args(argv)


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def select_only(objects, active):
    bpy.ops.object.select_all(action="DESELECT")
    for obj in objects:
        obj.hide_set(False)
        obj.select_set(True)
    bpy.context.view_layer.objects.active = active


def import_fbx(path, colors_type):
    before = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=str(path), use_anim=False, use_custom_props=False, colors_type=colors_type)
    return sorted(set(bpy.data.objects) - before, key=lambda o: o.name)


def choose_meshes(objects, requested, label):
    meshes = [o for o in objects if o.type == "MESH"]
    if requested:
        selected = []
        for name in requested:
            matches = [o for o in meshes if o.name == name]
            if len(matches) != 1:
                raise RuntimeError(f"{label}: mesh {name!r} missing/ambiguous; available: {[o.name for o in meshes]}")
            selected.append(matches[0])
        return selected
    if len(meshes) != 1:
        raise RuntimeError(f"{label}: choose exact mesh name(s), do not pick the first of {len(meshes)}. Available: {[o.name for o in meshes]}")
    return meshes


def strip_binding(obj):
    # Preserve WORLD geometry while dropping foreign parenting/rig/weights.
    matrix = obj.matrix_world.copy()
    obj.parent = None
    obj.matrix_world = matrix
    for modifier in list(obj.modifiers):
        if modifier.type == "ARMATURE":
            obj.modifiers.remove(modifier)
    obj.vertex_groups.clear()


def donor_surface(selected):
    copies = []
    for source in selected:
        copy = source.copy()
        copy.data = source.data.copy()
        bpy.context.collection.objects.link(copy)
        matrix = source.matrix_world.copy()
        copy.parent = None
        copy.matrix_world = matrix
        copy.modifiers.clear()
        if copy.data.shape_keys:
            copy.shape_key_clear()  # rest/basis only; source remains intact
        copies.append(copy)
    select_only(copies, copies[0])
    if len(copies) > 1:
        bpy.ops.object.join()
    donor = bpy.context.view_layer.objects.active
    donor.name = "WeightDonor.ValidationOnly"
    return donor


def normalize_and_validate(piece, bone_names, limit):
    group_names = {g.index: g.name for g in piece.vertex_groups}
    unweighted = []
    max_error = 0.
    max_influences = 0
    for vertex in piece.data.vertices:
        all_weights = [(g.group, g.weight) for g in vertex.groups]
        if any(not math.isfinite(w) or w < 0 for _, w in all_weights):
            raise RuntimeError(f"Non-finite/negative weights on vertex {vertex.index}")
        weights = [(index, weight) for index, weight in all_weights
                   if group_names.get(index) in bone_names and weight > 1e-8]
        weights.sort(key=lambda pair: (-pair[1], group_names[pair[0]]))
        weights = weights[:limit]
        total = sum(w for _, w in weights)
        if total <= 1e-8:
            unweighted.append(vertex.index)
            continue
        for group_index, _ in all_weights:
            piece.vertex_groups[group_index].remove([vertex.index])
        for index, weight in weights:
            piece.vertex_groups[index].add([vertex.index], weight / total, "REPLACE")
        value = sum(g.weight for g in vertex.groups)
        max_error = max(max_error, abs(value-1))
        max_influences = max(max_influences, len(vertex.groups))
    if unweighted:
        raise RuntimeError(f"{len(unweighted)} unweighted vertices (first {unweighted[:12]}). Check alignment/donor coverage/max-distance; no output was exported.")
    if max_error > 1e-5:
        raise RuntimeError(f"Weight normalization failed: {max_error}")
    return {"vertices": len(piece.data.vertices), "unweighted": 0,
            "maxInfluences": max_influences, "maxSumError": max_error}


def main():
    args = parse_args()
    body, raw, output = [pathlib.Path(v).resolve() for v in (args.body, args.piece, args.out)]
    report_path = pathlib.Path(args.report).resolve() if args.report else output.with_suffix(".weights.json")
    blend_path = pathlib.Path(args.blend_out).resolve() if args.blend_out else None
    targets = [output, report_path] + ([blend_path] if blend_path else [])
    if not body.is_file() or not raw.is_file() or body.suffix.lower() != ".fbx" or raw.suffix.lower() != ".fbx":
        raise RuntimeError("Require existing body and piece FBX sources")
    if len(set(targets)) != len(targets) or any(t in (body, raw) or t.exists() for t in targets):
        raise RuntimeError("Outputs must be distinct NEW paths, never sources or existing files")
    if output.suffix.lower() != ".fbx" or (blend_path and blend_path.suffix.lower() != ".blend"):
        raise RuntimeError("Invalid output extension")
    if not math.isfinite(args.max_distance) or args.max_distance <= 0:
        raise RuntimeError("max-distance must be finite and positive")
    for target in targets:
        target.parent.mkdir(parents=True, exist_ok=True)
    source_digests = {str(p): digest(p) for p in (body, raw)}
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)
    body_objects = import_fbx(body, args.body_colors)
    chosen = choose_meshes(body_objects, args.source_mesh, "Body donor")
    rigs = {modifier.object for obj in chosen for modifier in obj.modifiers
            if modifier.type == "ARMATURE" and modifier.object}
    if len(rigs) != 1:
        raise RuntimeError("Selected donor surfaces must share exactly one Armature")
    rig = rigs.pop()
    rig.data.pose_position = "REST"
    bone_names = {bone.name for bone in rig.data.bones}
    for obj in chosen:
        if not len(obj.vertex_groups) or not any(v.groups for v in obj.data.vertices):
            raise RuntimeError(f"Donor has no weights: {obj.name}")
    surface = donor_surface(chosen)
    piece_objects = import_fbx(raw, args.piece_colors)
    piece = choose_meshes(piece_objects, [args.piece_mesh] if args.piece_mesh else [], "Garment")[0]
    strip_binding(piece)
    for other in piece_objects:
        if other.type == "ARMATURE":
            bpy.data.objects.remove(other, do_unlink=True)
    # Geometry remains at its current world-space aligned/rest position.
    # Freeze transform before binding; use the SAME armature, not Meshy's rig.
    select_only([piece], piece)
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    piece.name = args.name
    piece.data.name = args.name
    for name in sorted(bone_names):
        piece.vertex_groups.new(name=name)
    transfer = piece.modifiers.new(name="NearestSurfaceWeights", type="DATA_TRANSFER")
    transfer.object = surface
    transfer.use_vert_data = True
    transfer.data_types_verts = {"VGROUP_WEIGHTS"}
    transfer.vert_mapping = "POLYINTERP_NEAREST"
    transfer.layers_vgroup_select_src = "ALL"
    transfer.layers_vgroup_select_dst = "NAME"
    transfer.use_object_transform = True
    transfer.use_max_distance = True
    transfer.max_distance = args.max_distance
    transfer.mix_mode = "REPLACE"
    transfer.mix_factor = 1.
    bpy.ops.object.modifier_apply(modifier=transfer.name)
    stats = normalize_and_validate(piece, bone_names, args.vertex_group_limit)
    matrix = piece.matrix_world.copy()
    piece.parent = rig
    piece.matrix_world = matrix
    armature = piece.modifiers.new(name="ProjectArmature", type="ARMATURE")
    armature.object = rig
    rig.data.pose_position = "POSE"
    select_only([piece, rig], piece)
    bpy.ops.export_scene.fbx(filepath=str(output), use_selection=True,
                            object_types={"MESH", "ARMATURE"}, add_leaf_bones=False,
                            use_armature_deform_only=False, bake_anim=False,
                            axis_forward="-Z", axis_up="Y", mesh_smooth_type="OFF",
                            apply_scale_options="FBX_SCALE_UNITS", colors_type="LINEAR",
                            use_mesh_modifiers=False, use_custom_props=False)
    if not output.is_file() or output.stat().st_size < 1024:
        raise RuntimeError("No valid FBX bytes were produced")
    if blend_path:
        # Hide donors/unused variants, keep only the piece visible for inspection.
        for obj in bpy.data.objects:
            if obj.type == "MESH" and obj != piece:
                obj.hide_set(True)
                obj.hide_render = True
        bpy.ops.wm.save_as_mainfile(filepath=str(blend_path))
    if any(digest(pathlib.Path(path)) != expected for path, expected in source_digests.items()):
        raise RuntimeError("Source digest changed")
    receipt = {"schema": 1, "blender": bpy.app.version_string,
               "sources": source_digests, "donors": args.source_mesh or [chosen[0].name],
               "piece": args.name, "method": "POLYINTERP_NEAREST",
               "maxDistanceMeters": args.max_distance, "weights": stats,
               "bones": sorted(bone_names), "out": str(output), "sha256": digest(output),
               "colorImport": {"body": args.body_colors, "piece": args.piece_colors},
               "blend": str(blend_path) if blend_path else None,
               "visualValidation": "pending Unity deformation/fit review; numerical weights are not visual approval",
               "bodyMorphs": "not generated; validate fit for each supported body shape"}
    report_path.write_text(json.dumps(receipt, indent=2, ensure_ascii=False), encoding="utf-8")
    print(json.dumps(receipt, ensure_ascii=False))


if __name__ == "__main__":
    main()
