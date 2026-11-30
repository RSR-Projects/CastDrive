import subprocess,pathlib,zipfile,re,json,hashlib
apk=pathlib.Path('dist/CastDrive-2.0.0-CN.2-Standalone.apk')
official=pathlib.Path('C:/CastDriveBuild/CastDrive-official-v2.0.0.apk')
aapt='C:/CastDriveBuild/sdk/build-tools/36.0.0/aapt.exe'
def run(*args):return subprocess.check_output(args).decode('utf-8',errors='replace')
badging=run(aapt,'dump','badging',str(apk)); old=run(aapt,'dump','badging',str(official))
assert "sdkVersion:'24'" in badging
assert "versionName='2.0.0-CN.2'" in badging
assert "application-label:'CastDrive 中文版'" in badging
newp=run(aapt,'dump','permissions',str(apk));oldp=run(aapt,'dump','permissions',str(official))
assert "name='com.aistudio.automirror.cxkmv.cn'" in badging
assert sorted(newp.replace('com.aistudio.automirror.cxkmv.cn','com.aistudio.automirror.cxkmv').splitlines())==sorted(oldp.splitlines()),'Permission difference beyond application identity'
with zipfile.ZipFile(apk) as z,zipfile.ZipFile(official) as o:
 libs=sorted(x for x in z.namelist() if x.startswith('lib/') and x.endswith('.so'))
 oldlibs=sorted(x for x in o.namelist() if x.startswith('lib/') and x.endswith('.so'))
 assert libs==oldlibs,(libs,oldlibs)
 assert all(z.read(x)==o.read(x) for x in libs),'Native libraries changed'
 abis=sorted({x.split('/')[1] for x in libs})
report={'apk':str(apk),'sha256':hashlib.sha256(apk.read_bytes()).hexdigest(),'minSdk':24,'targetSdk':36,'version':'2.0.0-CN.2','abis':abis,'permissionsIdenticalAfterNormalizingApplicationId':True,'applicationId':'com.aistudio.automirror.cxkmv.cn','nativeLibrariesIdenticalToOfficialApk':True,'nativeLibraries':libs,'officialApkSha256':hashlib.sha256(official.read_bytes()).hexdigest()}
pathlib.Path('audits/apk-verification.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
pathlib.Path('audits/apk-badging.txt').write_text(badging,encoding='utf-8')
pathlib.Path('audits/apk-permissions.txt').write_text(newp,encoding='utf-8')
print(json.dumps(report,ensure_ascii=False,indent=2))
