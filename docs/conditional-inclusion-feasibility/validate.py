from pathlib import Path
import json,hashlib,zipfile,xml.etree.ElementTree as ET
D=Path(__file__).resolve().parent;R=D.parent.parent;C=R/'docs/chameleon-context-preflight';N={'t':'http://microsoft.com/schemas/VisualStudio/TeamTest/2010'}
def read(name):return json.loads((D/name).read_text(encoding='utf-8'))
def digest(raw):return hashlib.sha256(raw).hexdigest()
for folder in [D,C]:
 for name,expected in json.loads((folder/'PACKET-SHA256.json').read_text()).items():assert digest((folder/name).read_bytes())==expected,name
lf=read('PRODUCTION-LF-INPUTS.json')
for name,expected in read('PRODUCTION-INPUTS.json').items():
 raw=(R/name).read_bytes()
 if digest(raw)!=expected:
  assert not name.startswith('tests/TestData/') and Path(name).suffix in {'.cs','.csproj','.props','.json'},name
  assert digest(raw.replace(b'\r\n',b'\n'))==lf[name],name
q=read('QUALIFICATION.json');assert q['experimentalOnly'] and not q['productionAdoption'] and not q['productionSourceChanged'] and not q['newFullPackageQualification'] and not q['packagePublication'];assert q['sourcePassed']==31533 and q['internal']==2234 and q['public']==29299 and q['priorNamesPreserved']==31387 and q['newNames']==146 and q['productionAdmissions']==0 and q['experimentalOriginalCatalogCaseMatches']==1
source=read('SOURCE-QUALIFICATION.json');assert source['stableThroughoutRun'] and source['historicalExpectationChanges']==0;names=set()
with zipfile.ZipFile(D/'EXECUTION-EVIDENCE.zip') as z:
 for lane in source['lanes']:
  raw=z.read('final/'+lane['lane']+'.trx');assert digest(raw)==lane['trxSha256'];root=ET.fromstring(raw);c=root.find('.//t:Counters',N).attrib;assert int(c['passed'])==lane['passed'] and c['failed']=='0';names|={t.attrib['testName'] for t in root.findall('.//t:UnitTestResult',N)}
 baseline=ET.fromstring(z.read('baseline/authored.trx')).find('.//t:Counters',N).attrib;assert baseline['passed']=='138' and baseline['failed']=='0'
 request=json.loads(z.read('runtime/TRIAL-REQUEST.json'));expected={r['id']:{c['id']:c for c in r['cases']} for r in request}
 baselineCases=json.loads(z.read('baseline/cases.json'))['cases'];candidateCases=read('CASE-PLAN.json')['cases'];assert len(baselineCases)==len(candidateCases)==69
 for old,new in zip(baselineCases,candidateCases):
  assert old['id']==new['id'] and all(old.get(k)==new.get(k) for k in ['schema','instance','catalog']),old['id']
 assert len(json.loads(z.read('runtime/CHAMELEON-PRODUCTION.json')))==50 and len(json.loads(z.read('runtime/CHAMELEON-EXPERIMENT.json')))==50
prior=set()
with zipfile.ZipFile(R/'docs/suffix-instance-type-refusal/EXECUTION-EVIDENCE.zip') as z:
 for file in ['tests/internal.trx','tests/source-public.trx']:prior|={t.attrib['testName'] for t in ET.fromstring(z.read(file)).findall('.//t:UnitTestResult',N)}
assert len(prior)==31387 and prior<=names and len(names)==31533
with zipfile.ZipFile(D/'EXPERIMENT-SOURCE.zip') as z:
 for name,expectedHash in read('EXPERIMENT-SOURCE-HASHES.json').items():assert digest(z.read('candidate/'+name))==expectedHash,name
api=read('API-REVIEW.json');assert api['exportedTypes']==55 and api['rows']==663 and not api['added'] and not api['removed'];identity=read('RUNTIME-IDENTITIES.json');assert len(identity['core'])==9 and all(c['version']=='1.86.0' for c in identity['core']) and not identity['experimentalPackageBuilt']
trial=read('CATALOG-TRIALS.json');assert trial['counts']=={'frozen-root-only':{'unsupported':22},'recovered-closure':{'unsupported':20,'match':2},'control':{'match':4,'unsupported':2}};assert trial['newOriginalCaseIds']==['VC/vc004/vc004.v1.xml'];assert all(r['error'] is None and r['classification'] not in {'mismatch','schema-mismatch'} for r in trial['rows'])
base=read('PRODUCTION-CATALOG-BASELINE.json');assert all(r['compile']=='Unsupported' and r['error'] is None for r in base['rows'] if r['stage']!='control')
ch=json.loads((C/'RUNTIME-TRIALS.json').read_text());assert ch['productionAndExperimentSame'] and not ch['chameleonImplementation'] and ch['newOriginalAdmissions']==0 and len(ch['reports'])==2 and sum(r['executions'] for r in ch['reports'])==100;assert all(r['error'] is None for lane in ch['reports'] for r in lane['rows']);contexts=json.loads((C/'SOURCE-CONTEXTS.json').read_text());assert len(contexts['records'])==46 and not any(r['transformExecuted'] for r in contexts['records'])
m=read('CURRENT-MATRIX.json');assert len(m['rows'])==28 and m['normativeDenominator'] is None and m['conformancePercentage'] is None and not any(r['fullyConformant'] for r in m['rows']);assert not m['experimentalReview']['productionAdoption'];assert not read('REVIEW.json')['blockingFindings']
assert all(not r['transformExecuted'] for r in contexts['records'])
for lane in ch['reports']:
 for row in lane['rows']:
  if row['stage']!='control':assert row['compile']=='Unsupported' and row['assessment'] is None
  elif row['schemaExpected']=='invalid':assert row['compile']=='Invalid' and row['assessment'] is None
  elif row['expected']=='unsupported':assert row['compile']=='Unsupported'
  else:assert row['compile']=='Valid' and row['assessment'].lower()==row['expected']
print('PASS: isolated31533/old31387, baseline138, original catalog, chameleon100, shipping inputs, API/Core and sealed archives')
