import re,json,pathlib
root=pathlib.Path('app/src/main/java')
rows=[]
for p in root.rglob('*.kt'):
 for n,line in enumerate(p.read_text(encoding='utf-8').splitlines(),1):
  if re.match(r'\s*(//|import |package )',line) or 'Log.' in line: continue
  for m in re.finditer(r'"(?:[^"\\]|\\.)*"',line):
   s=m.group()[1:-1]
   if re.search('[A-Za-z]',s): rows.append([str(p.relative_to(root)),n,s])
pathlib.Path('audits/remaining-literals.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
for i,r in enumerate(rows): print(i,*r,sep=' | ')

