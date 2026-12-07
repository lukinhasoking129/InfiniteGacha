"""Lower LODs from exact Unity LOD0 channels; no rig/LOD0/source export.

Weld coincident seam vertices in a temporary mesh while retaining per-loop UVs,
then collapse a connected surface. Re-sample original weights and normals.
Output is geometry JSON, deliberately sharing the unchanged native bindposes.
"""
import argparse
import json
import math
import sys
from pathlib import Path

import bmesh
import bpy
from mathutils import Vector
from mathutils.bvhtree import BVHTree

parser = argparse.ArgumentParser()
parser.add_argument('--source', required=True)
parser.add_argument('--out', required=True)
cfg = parser.parse_args(sys.argv[sys.argv.index('--') + 1:])
source, out = Path(cfg.source).resolve(), Path(cfg.out).resolve()
if out.exists():
    raise RuntimeError('Fresh destination required')
out.mkdir(parents=True)
names = ['Goblin', 'Werewolf', 'Mantis', 'Beetle', 'Ogre', 'Horse', 'WolfMount']
receipts = []


def topology(mesh, distance):
    bm = bmesh.new()
    bm.from_mesh(mesh)
    bmesh.ops.remove_doubles(bm, verts=list(bm.verts), dist=distance)
    unseen = set(bm.verts)
    islands = 0
    while unseen:
        islands += 1
        stack = [unseen.pop()]
        while stack:
            v = stack.pop()
            for e in v.link_edges:
                other = e.other_vert(v)
                if other in unseen:
                    unseen.remove(other)
                    stack.append(other)
    result = {'islands': islands, 'boundaryEdges': sum(e.is_boundary for e in bm.edges),
              'nonManifoldEdges': sum(len(e.link_faces) > 2 for e in bm.edges),
              'zeroAreaFaces': sum(f.calc_area() < distance * distance * 1e-3 for f in bm.faces)}
    bm.free()
    return result


def barycentric(point, a, b, c):
    ab, ac, ap = b - a, c - a, point - a
    aa, bb, cc = ab.dot(ab), ab.dot(ac), ac.dot(ac)
    denominator = aa * cc - bb * bb
    if abs(denominator) < 1e-20:
        return (1, 0, 0)
    v = (cc * ap.dot(ab) - bb * ap.dot(ac)) / denominator
    w = (aa * ap.dot(ac) - bb * ap.dot(ab)) / denominator
    weights = [max(0, min(1, x)) for x in (1 - v - w, v, w)]
    total = sum(weights)
    return [x / total for x in weights]


def make_mesh(data):
    mesh = bpy.data.meshes.new(data['name'])
    positions = [(v['x'], v['y'], v['z']) for v in data['vertices']]
    faces = [data['triangles'][i:i + 3] for i in range(0, len(data['triangles']), 3)]
    mesh.from_pydata(positions, [], faces)
    mesh.update()
    layer = mesh.uv_layers.new(name='ProvidedUV')
    for loop in mesh.loops:
        uv = data['uv'][loop.vertex_index]
        layer.data[loop.index].uv = (uv['x'], uv['y'])
    for poly in mesh.polygons:
        poly.use_smooth = True
    return mesh, [Vector(p) for p in positions], faces


for name in names:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    data = json.loads((source / (name + '-LOD0.json')).read_text(encoding='utf-8-sig'))
    original, positions, faces = make_mesh(data)
    low = Vector([min(p[k] for p in positions) for k in range(3)])
    high = Vector([max(p[k] for p in positions) for k in range(3)])
    diagonal = (high - low).length
    weld = diagonal * 1e-6
    base = topology(original, weld)
    tree = BVHTree.FromPolygons(positions, faces, all_triangles=True)
    row = {'name': name, 'sourceHash': data['sourceHash'], 'sourceTriangles': len(faces),
           'sourceTopology': base, 'weldDistanceLocalUnits': weld, 'lods': []}
    for level, ratio in ((1, .50), (2, .25)):
        mesh = original.copy()
        raw_vertices = len(mesh.vertices)
        bm = bmesh.new()
        bm.from_mesh(mesh)
        bmesh.ops.remove_doubles(bm, verts=list(bm.verts), dist=weld)
        bm.to_mesh(mesh)
        bm.free()
        mesh.update()
        connected_vertices = len(mesh.vertices)
        obj = bpy.data.objects.new(name + '_LOD' + str(level), mesh)
        bpy.context.collection.objects.link(obj)
        bpy.context.view_layer.objects.active = obj
        obj.select_set(True)
        modifier = obj.modifiers.new('ConnectedSurfaceLOD', 'DECIMATE')
        modifier.ratio = ratio
        modifier.use_collapse_triangulate = True
        bpy.ops.object.modifier_apply(modifier=modifier.name)
        mesh = obj.data
        mesh.calc_loop_triangles()
        current = topology(mesh, weld)
        if current['islands'] > base['islands'] or current['boundaryEdges'] > base['boundaryEdges'] or current['nonManifoldEdges'] or current['zeroAreaFaces']:
            raise RuntimeError('Connected topology rejected ' + name + '/' + str(level) + ': ' + str(current))
        # Each collapsed vertex gets weights from the original, not from an
        # unrelated donor or a second skeleton. Bone indices are never remapped.
        sampled = []
        distances = []
        for vertex in mesh.vertices:
            hit, _, triangle, distance = tree.find_nearest(vertex.co)
            if triangle is None:
                raise RuntimeError('Nearest source surface missing')
            indices = faces[triangle]
            factors = barycentric(hit, *(positions[i] for i in indices))
            influences = {}
            normal = Vector((0, 0, 0))
            for index, factor in zip(indices, factors):
                n = data['normals'][index]
                normal += Vector((n['x'], n['y'], n['z'])) * factor
                for offset in range(4):
                    bone, weight = data['joints'][index * 4 + offset], data['weights'][index * 4 + offset]
                    influences[bone] = influences.get(bone, 0) + weight * factor
            influences = sorted(((b, w) for b, w in influences.items() if w > 1e-8), key=lambda x: (-x[1], x[0]))[:4]
            total = sum(w for _, w in influences)
            if total < .001 or normal.length < 1e-6:
                raise RuntimeError('Invalid source weights/normal')
            influences = [(b, w / total) for b, w in influences]
            while len(influences) < 4:
                influences.append((0, 0))
            sampled.append((normal.normalized(), influences))
            distances.append(distance)
        reduced_tree = BVHTree.FromPolygons([v.co.copy() for v in mesh.vertices], [list(t.vertices) for t in mesh.loop_triangles], all_triangles=True)
        reverse = [reduced_tree.find_nearest(p)[3] for p in positions]
        maximum = max(distances + reverse)
        if maximum / diagonal > (.025 if level == 1 else .04):
            raise RuntimeError('Surface deviation rejected ' + name + '/' + str(level) + ': ' + str(maximum / diagonal))
        result = {'name': name, 'level': level, 'sourceHash': data['sourceHash'],
                  'vertices': [], 'normals': [], 'uv': [], 'triangles': [], 'joints': [], 'weights': []}
        lookup = {}
        uv_layer = mesh.uv_layers.active.data
        for triangle in mesh.loop_triangles:
            for loop_index in triangle.loops:
                loop = mesh.loops[loop_index]
                vi = loop.vertex_index
                uv = uv_layer[loop_index].uv
                # Split for UV storage only AFTER simplifying connected geometry.
                key = (vi, round(uv.x, 7), round(uv.y, 7))
                if key not in lookup:
                    lookup[key] = len(result['vertices'])
                    point = mesh.vertices[vi].co
                    normal, weights = sampled[vi]
                    result['vertices'].append(dict(zip(('x', 'y', 'z'), point)))
                    result['normals'].append(dict(zip(('x', 'y', 'z'), normal)))
                    result['uv'].append({'x': uv.x, 'y': uv.y})
                    result['joints'].extend(b for b, _ in weights)
                    result['weights'].extend(w for _, w in weights)
                result['triangles'].append(lookup[key])
        # Verify serialized channels too; no quiet reintroduction of cracks.
        roundtrip, _, _ = make_mesh(result)
        roundtrip_topology = topology(roundtrip, weld)
        if roundtrip_topology != current:
            raise RuntimeError('JSON seam split changed welded topology')
        triangles = len(result['triangles']) // 3
        if not 0 < triangles < len(faces):
            raise RuntimeError('Missing/non-reduced geometry')
        (out / (name + '-LOD' + str(level) + '.json')).write_text(json.dumps(result, separators=(',', ':')), encoding='utf-8')
        row['lods'].append({'level': level, 'triangles': triangles, 'vertices': len(result['vertices']),
                            'topology': current, 'maxSymmetricSurfaceDistanceLocalUnits': maximum,
                            'maxSymmetricSurfaceDistanceDiagonalFraction': maximum / diagonal,
                            'verticesBeforeWeld': raw_vertices, 'verticesAfterWeld': connected_vertices})
        obj.select_set(False)
        print('REBUILT', name, level, triangles, current, flush=True)
    if row['sourceTriangles'] + sum(l['triangles'] for l in row['lods']) > 8000:
        raise RuntimeError('Existing three-LOD package triangle budget exceeded')
    receipts.append(row)
    (out / 'metrics.json').write_text(json.dumps(receipts, indent=2), encoding='utf-8')
print('V122_CONNECTED_LODS_PASS', len(receipts), flush=True)
