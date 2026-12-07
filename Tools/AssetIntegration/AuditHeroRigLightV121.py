"""Static FBX/ZIP proof and bind-coordinate diagram. No Blender/Unity or source edits."""
from collections import Counter, defaultdict
import hashlib
import html
import json
import math
from pathlib import Path
import sys
import zipfile
from InspectHeroRigBinaryV121 import Fbx, audit, children, values


def name(node):
    return node[1][1].split('\0')[0]


def properties(node):
    p = children(node, 'Properties70')
    return {v[1][0]: v[1][4:] for v in p[0][2] if v[0] == 'P'} if p else {}


def product(a, b):
    # Explicit column-major arithmetic, not an FBX importer or evaluated pose.
    return [sum(a[k*4+r]*b[c*4+k] for k in range(4)) for c in range(4) for r in range(4)]


def determinant(a):
    return a[0]*(a[5]*a[10]-a[9]*a[6])-a[4]*(a[1]*a[10]-a[9]*a[2])+a[8]*(a[1]*a[6]-a[5]*a[2])


def inspect(data, source):
    basic = audit(data, source)
    fbx = Fbx(data)
    objects = next(n for n in fbx.nodes if n[0] == 'Objects')[2]
    links = [n[1][1:3] for n in next(n for n in fbx.nodes if n[0] == 'Connections')[2] if n[0] == 'C' and n[1][0] == 'OO']
    models = {n[1][0]: n for n in objects if n[0] == 'Model'}
    parent_edges = defaultdict(list)
    for child, parent in links:
        if child in models and parent in models:
            parent_edges[child].append(parent)
    duplicates = [i for i,n in Counter(o[1][0] for o in objects).items() if n > 1]
    cycles = []
    for i in models:
        seen, current = set(), i
        while current in parent_edges:
            if current in seen:
                cycles.append(i)
                break
            seen.add(current)
            current = parent_edges[current][0]
    clusters = [n for n in objects if n[0] == 'Deformer' and n[1][2] == 'Cluster']
    bind = []
    first_product = None
    product_error = 0.
    for cluster in clusters:
        matrix, transform = list(values(cluster,'TransformLink')), list(values(cluster,'Transform'))
        finite = len(matrix)==16 and len(transform)==16 and all(math.isfinite(v) for v in matrix+transform)
        if not finite:
            raise ValueError('Invalid matrix: '+name(cluster))
        value = product(matrix, transform)
        if first_product is None:
            first_product = value
        product_error = max(product_error,max(abs(x-y) for x,y in zip(value,first_product)))
        bind.append({'bone':name(cluster),'translationRawFbx':matrix[12:15],
                     'determinant':determinant(matrix),
                     'axisLengths':[math.sqrt(sum(matrix[c*4+r]**2 for r in range(3))) for c in range(3)]})
    negative = [b['bone'] for b in bind if b['determinant']<=0]
    globals_node = next(n for n in fbx.nodes if n[0]=='GlobalSettings')
    basic.update({'duplicateObjectIds':duplicates,'multipleModelParents':[i for i,v in parent_edges.items() if len(v)!=1],
                  'cycles':cycles,'nonPositiveBindDeterminants':negative,
                  'globalSettings':properties(globals_node),'bindCoordinates':bind,
                  'linkTimesTransformMaxDifference':product_error,
                  'linkTimesTransformReference':first_product,
                  'matrixScope':'Raw column-major TransformLink * Transform consistency only; not final bind-pose parity, anatomical correctness, Blender deformation or Unity import approval.'})
    return basic


def diagram(model, destination):
    unit = model['globalSettings']['UnitScaleFactor'][0] / 100
    positions = {b['bone']:[x*unit for x in b['translationRawFbx']] for b in model['bindCoordinates']}
    parents = {b['name']:b['parent'] for b in model['hierarchy']}
    ys = [p[1] for p in positions.values()]
    scale = 500/max(max(ys)-min(ys),.01)
    rows = ['<svg xmlns="http://www.w3.org/2000/svg" width="1200" height="660" viewBox="0 0 1200 660">',
            '<rect width="1200" height="660" fill="#18232d"/>',
            '<g fill="#f5f7fa" font-family="sans-serif"><text x="20" y="24" font-size="19">Feminina — coordenadas de bind do FBX</text>',
            '<text x="20" y="48" font-size="14">Diagrama estático; não é renderização, pose testada ou aprovação anatômica.</text></g>']
    for panel,(axis,title) in enumerate([(0,'X/Y — frontal matemático'),(2,'Z/Y — lateral matemático')]):
        origin = 300+panel*600
        rows.append(f'<text x="{origin-200}" y="85" fill="#cde5f5" font-family="sans-serif" font-size="16">{title}</text>')
        def point(p):
            return origin+p[axis]*scale, 610-(p[1]-min(ys))*scale
        for bone,p in positions.items():
            if parents.get(bone) in positions:
                x,y=point(p);a,b=point(positions[parents[bone]])
                rows.append(f'<path d="M{a:.2f},{b:.2f} L{x:.2f},{y:.2f}" stroke="#6cc5eb" stroke-width="2"/>')
        for bone,p in positions.items():
            x,y=point(p)
            rows.append(f'<circle cx="{x:.2f}" cy="{y:.2f}" r="2.5" fill="#ffc26a"><title>{html.escape(bone)}</title></circle>')
            if int(bone.split('_')[-1])<30:
                rows.append(f'<text x="{x+5:.2f}" y="{y-3:.2f}" fill="#fff1d7" font-family="monospace" font-size="11">{bone[5:]}</text>')
    rows.append('</svg>')
    destination.write_text('\n'.join(rows),encoding='utf-8')


if __name__ == '__main__':
    archive_path, kit_path, output = map(Path,sys.argv[1:])
    if output.exists():
        raise ValueError('New audit destination required')
    output.mkdir(parents=True)
    with zipfile.ZipFile(archive_path) as archive:
        models=[inspect(archive.read(entry),entry.filename) for entry in archive.infolist() if entry.filename.endswith('.fbx')]
    # One existing body read for skeleton names only. No importing its assets.
    kit=Fbx(kit_path.read_bytes())
    kit_objects=next(n for n in kit.nodes if n[0]=='Objects')[2]
    kit_bones=sorted(name(n) for n in kit_objects if n[0]=='Model' and n[1][2]=='LimbNode')
    for model in models:
        model['nameOverlapWithKit']=sorted(set(kit_bones)&{b['name'] for b in model['hierarchy']})
    diagram(models[1],output/'Female-bind-diagram.svg')
    report={'models':models,'kit':{'source':str(kit_path),'sha256':hashlib.sha256(kit_path.read_bytes()).hexdigest(),'bones':kit_bones},
            'scope':'Lightweight binary arithmetic/structure only. No Blender, Unity, transfer or campaign access.'}
    (output/'audit.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps([{'source':m['source'],'bones':m['boneCount'],'duplicateIds':len(m['duplicateObjectIds']),
                      'cycles':len(m['cycles']),'multipleParents':len(m['multipleModelParents']),
                      'nonPositiveBindDeterminants':len(m['nonPositiveBindDeterminants']),
                      'productDifference':m['linkTimesTransformMaxDifference'],
                      'kitOverlap':len(m['nameOverlapWithKit'])} for m in models]))
