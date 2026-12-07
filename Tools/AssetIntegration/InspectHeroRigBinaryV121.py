"""Bounded, standard-library FBX structural audit; NOT a visual/skinning approval.

Reads the supplied archive in place. No Blender, integration, source modification,
external upload or dependencies. FBX node text is treated solely as data.
"""
import array
import hashlib
import io
import json
import math
from pathlib import Path
import struct
import sys
import zipfile
import zlib


class Fbx:
    def __init__(self, data):
        self.size = len(data)
        self.stream = io.BytesIO(data)
        if self.stream.read(23) != b'Kaydara FBX Binary  \x00\x1a\x00':
            raise ValueError('Expected binary FBX')
        self.version = self.read('I')[0]
        self.header = 'QQQB' if self.version >= 7500 else 'IIIB'
        self.nodes = []
        while node := self.node():
            self.nodes.append(node)

    def read(self, fmt):
        return struct.unpack('<' + fmt, self.stream.read(struct.calcsize('<' + fmt)))

    def prop(self):
        kind = self.stream.read(1).decode('ascii')
        scalar = {'Y': 'h', 'C': '?', 'I': 'i', 'F': 'f', 'D': 'd', 'L': 'q'}
        if kind in scalar:
            return self.read(scalar[kind])[0]
        if kind in 'SR':
            raw = self.stream.read(self.read('I')[0])
            return raw.decode('utf-8', errors='replace') if kind == 'S' else {'rawBytes': len(raw)}
        if kind in 'fdlibc':
            count, encoding, length = self.read('III')
            if count > 2000000 or length > 16000000:
                raise ValueError('Array bound exceeded')
            raw = self.stream.read(length)
            expected = count * struct.calcsize({'f': 'f', 'd': 'd', 'l': 'q', 'i': 'i', 'b': 'b', 'c': 'b'}[kind])
            if encoding == 1:
                decoder = zlib.decompressobj()
                raw = decoder.decompress(raw, expected+1)
                if len(raw) != expected or not decoder.eof or decoder.unconsumed_tail:
                    raise ValueError('Decompressed array bound/mismatch')
            elif encoding != 0:
                raise ValueError('Unknown array encoding')
            result = array.array({'f': 'f', 'd': 'd', 'l': 'q', 'i': 'i', 'b': 'b', 'c': 'b'}[kind])
            result.frombytes(raw)
            if sys.byteorder != 'little':
                result.byteswap()
            if len(result) != count:
                raise ValueError('Array size mismatch')
            return result
        raise ValueError('Unknown FBX property type: ' + kind)

    def node(self):
        end, count, length, name_length = self.read(self.header)
        if end == 0:
            return None
        if end > self.size or count > 100000:
            raise ValueError('Node bound exceeded')
        name = self.stream.read(name_length).decode('utf-8')
        start = self.stream.tell()
        properties = [self.prop() for _ in range(count)]
        if self.stream.tell()-start != length:
            raise ValueError('Property byte count mismatch')
        children = []
        while self.stream.tell() < end:
            child = self.node()
            if child is None:
                break
            children.append(child)
        if self.stream.tell() > end:
            raise ValueError('Node exceeded its boundary')
        self.stream.seek(end)
        return name, properties, children


def children(node, name):
    return [n for n in node[2] if n[0] == name]


def values(node, name):
    matches = children(node, name)
    return matches[0][1][0] if matches else []


def audit(data, name):
    fbx = Fbx(data)
    objects = next(n for n in fbx.nodes if n[0] == 'Objects')[2]
    objects_by_id = {n[1][0]: n for n in objects}
    connections = next(n for n in fbx.nodes if n[0] == 'Connections')[2]
    links = [n[1][1:3] for n in connections if n[0] == 'C' and n[1][0] == 'OO']
    parent = {child: target for child, target in links}
    models = [n for n in objects if n[0] == 'Model']
    model_ids = {n[1][0] for n in models}
    # A bone may also connect to skin clusters; that is NOT its skeleton parent.
    model_parent = {child: target for child, target in links if child in model_ids and target in model_ids}
    bones = [n for n in models if n[1][2] == 'LimbNode']
    bone_ids = {n[1][0] for n in bones}
    clusters = [n for n in objects if n[0] == 'Deformer' and n[1][2] == 'Cluster']
    meshes = []
    for node in objects:
        if node[0] != 'Geometry' or node[1][2] != 'Mesh':
            continue
        vertices = values(node, 'Vertices')
        count = len(vertices) // 3
        weights = [[] for _ in range(count)]
        invalid_indices = 0
        for cluster in clusters:
            skin_id = parent.get(cluster[1][0])
            if parent.get(skin_id) != node[1][0]:
                continue
            indices, influence = values(cluster, 'Indexes'), values(cluster, 'Weights')
            if len(indices) != len(influence):
                raise ValueError('Cluster index/weight mismatch')
            for index, weight in zip(indices, influence):
                if not 0 <= index < count:
                    invalid_indices += 1
                else:
                    weights[index].append(weight)
        meshes.append({'name': node[1][1], 'vertices': count,
                       'polygons': sum(i < 0 for i in values(node, 'PolygonVertexIndex')),
                       'unweighted': sum(sum(w) <= 1e-8 for w in weights),
                       'invalidVertexIndices': invalid_indices,
                       'invalidWeights': sum(not math.isfinite(w) or w < 0 for group in weights for w in group),
                       'maximumInfluences': max(map(len, weights), default=0),
                       'maxWeightSumError': max((abs(sum(w) - 1) for w in weights), default=0)})
    hierarchy = []
    for node in bones:
        properties = children(node, 'Properties70')
        props = {n[1][0]: n[1][4:] for n in properties[0][2] if n[0] == 'P'} if properties else {}
        target = objects_by_id.get(model_parent.get(node[1][0]))
        hierarchy.append({'id': node[1][0], 'name': node[1][1].split('\x00')[0],
                          'parent': target[1][1].split('\x00')[0] if target else None,
                          'localTranslation': props.get('Lcl Translation'),
                          'localRotation': props.get('Lcl Rotation'),
                          'preRotation': props.get('PreRotation'),
                          'localScale': props.get('Lcl Scaling')})
    bound_bones = {child for child, target in links if child in bone_ids and objects_by_id.get(target, ('', [], []))[0] == 'Deformer'}
    return {'source': name, 'sha256': hashlib.sha256(data).hexdigest(), 'fbxVersion': fbx.version,
            'boneCount': len(bones), 'boundBoneCount': len(bound_bones), 'clusterCount': len(clusters),
            'animationStacks': [n[1][1] for n in objects if n[0] == 'AnimationStack'],
            'meshes': meshes, 'hierarchy': hierarchy,
            'scope': 'Raw binary structure only. Local FBX transforms are NOT reconstructed Blender world joints. No visual, anatomical, bind-pose, IK, Unity or device certification.'}


if __name__ == '__main__':
    source, destination = map(Path, sys.argv[1:])
    if destination.exists():
        raise ValueError('Never overwrite an audit')
    rows = []
    with zipfile.ZipFile(source) as archive:
        for entry in archive.infolist():
            if entry.filename.lower().endswith('.fbx'):
                if entry.file_size > 16000000:
                    raise ValueError('Bounded read exceeded')
                rows.append(audit(archive.read(entry), entry.filename))
    destination.parent.mkdir(parents=True, exist_ok=True)
    destination.write_text(json.dumps({'archive': str(source), 'archiveSha256': hashlib.sha256(source.read_bytes()).hexdigest(), 'models': rows}, indent=2, ensure_ascii=False), encoding='utf-8')
    print(json.dumps([{k: row[k] for k in ('source', 'boneCount', 'boundBoneCount', 'clusterCount', 'animationStacks', 'meshes')} for row in rows], ensure_ascii=False))
