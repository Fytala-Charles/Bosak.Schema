from pathlib import Path
import json,hashlib,zipfile,xml.etree.ElementTree as ET
D=Path(__file__).resolve().parent;R=D.parent.parent;N={'t':'http://microsoft.com/schemas/VisualStudio/TeamTest/2010'}
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
for name,digest in json.loads((D/'PACKET-SHA256.json').read_text()).items():assert sha(D/name)==digest,name
for manifest in ['PROTECTED-INPUTS.json','PRODUCTION-INPUTS.json']:
 for name,digest in json.loads((D/manifest).read_text()).items():assert sha(R/name)==digest,name
for row in json.loads((D/'FROZEN-INDEX.json').read_text()).values():assert sha(R/row['path'])==row['sha256']
q=json.loads((D/'QUALIFICATION.json').read_text());assert q['experimentalOnly'] and not q['productionAdoption'] and not q['productionSourceChanged'] and not q['newFullPackageQualification'];assert q['sourcePassed']==31355 and q['priorNamesPreserved']==31260 and q['newNames']==95 and q['historicalExpectationChanges']==0 and q['originalAdmissions']==0
with zipfile.ZipFile(D/'EXECUTION-EVIDENCE.zip') as z:
 counters=[ET.fromstring(z.read(n)).find('.//t:Counters',N).attrib for n in z.namelist() if n.startswith('experiment-regression/') and n.endswith('.trx')];assert sorted(int(c['passed']) for c in counters)==[2222,29133] and all(c['failed']=='0' for c in counters)
with zipfile.ZipFile(D/'EXPERIMENT-SOURCE.zip') as z:
 for name,digest in json.loads((D/'EXPERIMENT-SOURCE-HASHES.json').read_text()).items():assert hashlib.sha256(z.read('candidate/'+name)).hexdigest()==digest
api=json.loads((D/'API-REVIEW.json').read_text());assert api['exportedTypes']==55 and api['rows']==663 and not api['added'] and not api['removed']
catalog=json.loads((D/'CATALOG-PREFLIGHT.json').read_text());assert len(catalog['roots'])==8 and catalog['indexedDistinctSchemaPaths']==687 and catalog['detailedAssemblyDiagnosticsFresh'];assert all(f['outcome']=='Unsupported' and f['error'] is None for r in catalog['roots'] for f in r['facades']);assert len(catalog['controls'])==4 and all(r['outcome']==('Valid' if r['id']=='CONTROL-include-present' else 'Unsupported') for r in catalog['controls'])
matrix=json.loads((D/'CURRENT-MATRIX.json').read_text());assert len(matrix['rows'])==28 and not any(r['fullyConformant'] for r in matrix['rows']);assert matrix['normativeDenominator'] is None and matrix['conformancePercentage'] is None
print('PASS: isolated feasibility, original inputs, production boundary, frozen catalog, API/runtime and sealed evidence')
