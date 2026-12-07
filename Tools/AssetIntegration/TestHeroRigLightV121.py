"""Small standard-library tests. Not Unity, animation or garment transfer tests."""
import hashlib
import json
import struct
import sys
from pathlib import Path
import zipfile
import zlib
from InspectHeroRigBinaryV121 import Fbx, values
from AuditHeroRigLightV121 import inspect, product

checks = 0


def check(value, description):
    global checks
    checks += 1
    if not value:
        raise AssertionError(description)


def node(name, properties, children=(), start=27, version=7400):
    header = 'QQQB' if version >= 7500 else 'IIIB'
    size = struct.calcsize('<'+header)
    payload = b''.join(properties)
    position = start+size+len(name)+len(payload)
    body = b''
    for child in children:
        encoded = child(position)
        body += encoded
        position += len(encoded)
    body += bytes(size)
    end = position+size
    return struct.pack('<'+header,end,len(properties),len(payload),len(name))+name.encode()+payload+body


def document(root, version=7400):
    return b'Kaydara FBX Binary  \0\x1a\0'+struct.pack('<I',version)+root+bytes(25 if version>=7500 else 13)


def refuses(payload, description):
    try:
        Fbx(payload)
    except (ValueError,struct.error,UnicodeError,zlib.error):
        check(True,description)
    else:
        check(False,description)


def fixtures():
    for version in (7400,7500):
        for encoding in (0,1):
            raw=struct.pack('<3d',.2,.3,.5)
            encoded=zlib.compress(raw) if encoding else raw
            array=b'd'+struct.pack('<III',3,encoding,len(encoded))+encoded
            props=[b'L'+struct.pack('<q',12345),b'S'+struct.pack('<I',4)+b'test',array,b'C\1']
            fbx=Fbx(document(node('Probe',props,version=version),version))
            check(fbx.version==version,'Version decoding')
            check(fbx.nodes[0][1][0]==12345,'Integer decoding')
            check(fbx.nodes[0][1][1]=='test','String decoding')
            check(list(fbx.nodes[0][1][2])==[.2,.3,.5],'Array decoding')
            check(fbx.nodes[0][1][3] is True,'Boolean decoding')
        nested=lambda offset:node('Child',[b'I'+struct.pack('<i',7)],start=offset,version=version)
        fbx=Fbx(document(node('Parent',[],[nested],version=version),version))
        check(fbx.nodes[0][2][0][0]=='Child','Nested boundary')
        refuses(document(node('Broken',[b'd'+struct.pack('<III',1,0,8)+struct.pack('<2d',1,2)],version=version),version),'Property size mismatch')
        bad=b'd'+struct.pack('<III',2000001,0,0)
        refuses(document(node('Bound',[bad],version=version),version),'Array count bound')
        bad=b'd'+struct.pack('<III',1,1,len(zlib.compress(bytes(800))))+zlib.compress(bytes(800))
        refuses(document(node('Bound',[bad],version=version),version),'Bounded decompression')
        refuses(document(node('Bad',[b'!'],version=version),version),'Unknown type')
    refuses(b'not an FBX','Reject wrong magic')
    identity=[float(i%5==0) for i in range(16)]
    translation=identity.copy();translation[12:15]=[2.,3.,4.]
    check(product(identity,translation)==translation,'Column-major product')
    check(product(translation,identity)==translation,'Product identity')


if __name__=='__main__':
    archive_path, destination=map(Path,sys.argv[1:])
    if destination.exists():
        raise ValueError('Never overwrite test evidence')
    fixtures()
    digest=hashlib.sha256(archive_path.read_bytes()).hexdigest()
    actual=[]
    with zipfile.ZipFile(archive_path) as archive:
        for entry in archive.infolist():
            if not entry.filename.endswith('.fbx'):
                continue
            row=inspect(archive.read(entry),entry.filename)
            check(not row['duplicateObjectIds'],'Duplicate object ids')
            check(not row['cycles'],'Skeleton cycle')
            check(not row['multipleModelParents'],'Ambiguous parent')
            check(not row['nonPositiveBindDeterminants'],'Singular/mirrored bind')
            check(row['boundBoneCount']==row['boneCount'],'Unbound bone')
            check(row['linkTimesTransformMaxDifference']<.001,'Internal matrix product consistency')
            for mesh in row['meshes']:
                check(mesh['unweighted']==0,'Unweighted vertices')
                check(mesh['invalidVertexIndices']==0,'Invalid cluster index')
                check(mesh['invalidWeights']==0,'Invalid weight')
                check(mesh['maximumInfluences']<=4,'Weight cap')
                check(mesh['maxWeightSumError']<1e-5,'Normalization')
            actual.append({'source':entry.filename,'bones':row['boneCount'],'sha256':row['sha256']})
    check(len(actual)==2,'Exactly two supplied rigs')
    check(hashlib.sha256(archive_path.read_bytes()).hexdigest()==digest,'Original ZIP unchanged')
    destination.parent.mkdir(parents=True,exist_ok=True)
    with destination.open('x',encoding='utf-8') as receipt:
        json.dump({'result':'PASS','checks':checks,'models':actual,'archiveSha256':digest,
                   'scope':'Python binary reader/matrix/structural checks only. No Unity/Blender/pose/transfer/LOD/build/device validation.'},receipt,indent=2)
    print('PASS '+str(checks)+' light structural/reader checks; no pose or integration certification')
