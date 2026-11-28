from pathlib import Path,PurePosixPath
import json,hashlib
D=Path(__file__).resolve().parent;R=D.parent.parent
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
for name,digest in json.loads((D/'PACKET-SHA256.json').read_text()).items():assert sha(D/name)==digest,name
for file in ['PROTECTED-INPUTS.json','PRODUCTION-INPUTS.json']:
 for name,digest in json.loads((D/file).read_text()).items():assert sha(R/name)==digest,name
v=json.loads((D/'RECOVERY.json').read_text());commit=json.loads((D/'UPSTREAM-COMMIT.json').read_text());assert v['revision']==commit['sha']=='7bc3365c652a322f3d762021b3879eb92dae7e30';assert v['commitTreeSha']==commit['tree']['sha']
for expected,tree in v['treeObjects'].items():
 entries=sorted(tree['tree'],key=lambda e:e['path'].encode('utf-8')+(b'/' if e['type']=='tree' else b'\0'))
 raw=b''.join(e['mode'].lstrip('0').encode()+b' '+e['path'].encode('utf-8')+b'\0'+bytes.fromhex(e['sha']) for e in entries);assert hashlib.sha1(b'tree '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==expected
for artifact in v['artifacts']:
 raw=(D/'upstream'/artifact['path']).read_bytes();assert sha(D/'upstream'/artifact['path'])==artifact['sha256'];assert hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==artifact['gitBlobSha'];current=v['commitTreeSha']
 for i,part in enumerate(PurePosixPath(artifact['path']).parts):
  entry=next(e for e in v['treeObjects'][current]['tree'] if e['path']==part)
  if i==len(PurePosixPath(artifact['path']).parts)-1:assert entry['sha']==artifact['gitBlobSha']
  else:current=entry['sha']
assert len(v['roots'])==8 and sum('schema' in a['roles'] for a in v['artifacts'])==14 and len(v['licensing'])==3
assert sha(D/'W3C-DOCUMENT-LICENSE-19990405.html')==v['licenseSupplement']['sha256'];assert len(v['missingAtPin'])==1
for root in v['roots']:
 frozen=(R/root['frozenPath']).read_bytes();raw=(D/'upstream'/root['path']).read_bytes();assert hashlib.sha256(frozen).hexdigest()==root['frozenSha256'];assert raw==frozen or raw.replace(b'\r\n',b'\n')==frozen.replace(b'\r\n',b'\n')
t=json.loads((D/'CATALOG-TRIALS.json').read_text());assert len(t['rows'])==50 and all(r['error'] is None for r in t['rows']);assert len({r['caseId'] for r in t['rows'] if r['original']})==11
for stage in ['frozen-root-only','recovered-closure']:
 rows=[r for r in t['rows'] if r['stage']==stage];assert len(rows)==22 and all(r['classification']=='unsupported' and r['compile']=='Unsupported' for r in rows)
controls=[r for r in t['rows'] if r['stage']=='control'];assert len(controls)==6 and sum(r['classification']=='match' for r in controls)==4 and sum(r['classification']=='unsupported' for r in controls)==2
e=json.loads((D/'EVIDENCE-BASIS.json').read_text());assert not any(e[k] for k in ['semanticAdoption','sourceChanges','testChanges','apiChanges','coreChanges','versionChanges','controllerChanges','publication']);assert not e['fullSource']['fresh'] and not e['fullPackage']['fresh'] and not e['wholeCorpusRerun']
q=json.loads((R/'docs/strict-suffix-open-content/QUALIFICATION.json').read_text());assert e['fullSource']['passed']==q['sourcePassed']==31378 and e['fullPackage']['passed']==q['packagePublicPassed']==29155;assert t['schemaDllSha256']==q['schemaDllSha256'] and t['core']==q['core']
m=json.loads((D/'CURRENT-MATRIX.json').read_text());assert len(m['rows'])==28 and all(not r['fullyConformant'] for r in m['rows']);assert m['normativeDenominator'] is None and m['conformancePercentage'] is None;assert next(r for r in m['rows'] if r['id']=='SC17')['schemaNative']=='bounded-native';assert 'strict suffix' not in next(r for r in m['rows'] if r['id']=='SC19')['implementedBound']
print('PASS: exact Git trees/blobs/licenses, unchanged originals/production, phase-correct catalog trials and sealed evidence')
