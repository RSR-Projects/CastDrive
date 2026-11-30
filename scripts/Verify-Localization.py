import pathlib,re,subprocess,xml.etree.ElementTree as ET,json
root=pathlib.Path('.')
def load(p): return {x.attrib['name']:x.text or '' for x in ET.parse(p).getroot()}
en=load('app/src/main/res/values/strings.xml');zh=load('app/src/main/res/values-zh-rCN/strings.xml')
assert en.keys()==zh.keys()
for k in en: assert re.findall(r'%\d+\$s',en[k])==re.findall(r'%\d+\$s',zh[k]),k
files=subprocess.check_output(['git','diff','--name-only','v2.0.0']).decode().splitlines()
checks=[]
for f in files:
 if f.endswith('/i18n/CnStrings.kt'):continue
 if not f.startswith('app/src/main/') or not f.endswith('.kt') or '/model/' in f:continue
 original=subprocess.check_output(['git','show','v2.0.0:'+f]).decode()
 current=pathlib.Path(f).read_text(encoding='utf-8-sig')
 if '/StreamServer.kt' in f:
  original=original[:original.index('<!DOCTYPE html>')]
  current=current[:current.index('<!DOCTYPE html>')]
 literals=re.findall(r'"(?:[^"\\]|\\.)*"',original)
 def fmt(s):
  n=0
  def sub(m):
   nonlocal n
   n+=1;return '%'+str(n)+'$s'
  return re.sub(r'\$\{([^}]+)\}|\$([A-Za-z_]\w*)',sub,s[1:-1])
 def restore(m):
  key=m[1]
  english=en[key].replace("\\'", "'").replace('\\"','"')
  candidates=[s for s in literals if fmt(s)==english]
  assert candidates,(f,key,english)
  return candidates[0]
 restored=re.sub(r'com\.example\.i18n\.CnStrings\.get\(com\.example\.R\.string\.(cn_\d+)(?:,[^)]*)?\)',restore,current)
 assert original.strip()==restored.strip(),f
 checks.append(f)
# Core networking and reverse-touch source files must remain byte-for-byte upstream.
for f in ['network/NetworkManager.kt','touch/TouchController.kt','service/AutoMirrorAccessibilityService.kt','car/AutoMirrorSession.kt','car/AutoMirrorCarAppService.kt','util/TetheringHelper.kt']:
 path='app/src/main/java/com/example/'+f
 assert pathlib.Path(path).read_text(encoding='utf-8')==subprocess.check_output(['git','show','v2.0.0:'+path]).decode().replace('\\r\\n','\\n'),f
before=subprocess.check_output(['git','show','v2.0.0:app/src/main/AndroidManifest.xml']).decode()
after=pathlib.Path('app/src/main/AndroidManifest.xml').read_text(encoding='utf-8')
assert re.findall(r'<uses-permission\b[^>]+>',before)==re.findall(r'<uses-permission\b[^>]+>',after)
report={'resourceCount':len(en),'matchingLanguages':True,'formatPlaceholdersMatch':True,'presentationOnlyKotlinFiles':checks,'coreFilesUnchanged':True,'permissionsUnchanged':True}
pathlib.Path('audits/static-verification.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(report,ensure_ascii=False,indent=2))


