"""Fresh source hashes and output identities after the video; no source writes."""
import argparse,hashlib,json
from pathlib import Path
p=argparse.ArgumentParser()
p.add_argument('--source',required=True)
p.add_argument('--video',required=True)
p.add_argument('--result',required=True)
a=p.parse_args()
source,video,out=Path(a.source),Path(a.video),Path(a.result)
if out.exists(): raise RuntimeError('Never overwrite evidence')
def digest(path): return hashlib.sha256(Path(path).read_bytes()).hexdigest()
r=json.loads((source.parent/'authoring-receipt.json').read_text())
checks={p:digest(p)==h for p,h in r['sourceHashes'].items()}
checks[r['baselineBlend']]=digest(r['baselineBlend'])==r['baselineBlendSHA256']
outputs={str(p):{'bytes':p.stat().st_size,'sha256':digest(p)} for p in
         [source,source.parent/'Goblin_Prototype.fbx',source.parent/'authoring-receipt.json',video]}
data={'sourcesAndPreviousCandidateUnchanged':checks,'outputs':outputs,
      'scope':'Only enumerated sources; no claim of hashing personal saves or every project file.'}
out.write_text(json.dumps(data,indent=2),encoding='utf-8')
assert all(checks.values())
print('FINAL_AUDIT_PASS '+str(len(checks))+' sources/previous candidate unchanged; video '+str(video.stat().st_size)+' bytes')
