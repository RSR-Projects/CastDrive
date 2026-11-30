"""Run JUnit without a Java @argfile to support Windows non-ASCII workspaces.
The Gradle test task must have prepared its classpath first.
"""
import pathlib,json,subprocess,sys
repo=pathlib.Path(__file__).resolve().parent.parent
jhome=sys.argv[1] if len(sys.argv)>1 else 'C:/CastDriveBuild/jdk/jdk-21.0.13.1+2'
files=sorted((pathlib.Path.home()/'.gradle/.tmp').glob('gradle-worker-classpath*txt'),key=lambda p:p.stat().st_mtime,reverse=True)
cp=None
for p in files:
 lines=p.read_text(encoding='utf-8').splitlines()
 if len(lines)<2:continue
 candidate=json.loads(lines[1])
 if str(repo) in candidate and 'debugUnitTest' in candidate:
  cp=candidate;break
if not cp:raise SystemExit('No classpath for this workspace. Run the Gradle test task first.')
cmd=[str(pathlib.Path(jhome)/'bin/java.exe'),'-Xmx2g','-Dfile.encoding=UTF-8','-Djava.awt.headless=true','-Droborazzi.test.record=true','--add-opens=java.base/java.io=ALL-UNNAMED','-cp',cp,'org.junit.runner.JUnitCore','com.example.LocalizationTest','com.example.ExampleUnitTest','com.example.ExampleRobolectricTest','com.example.ChineseUiScreenshotTest']
report=repo/'audits/junit-results.txt'
with report.open('w',encoding='utf-8') as out:
 proc=subprocess.Popen(cmd,cwd=repo/'app',stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True,encoding='utf-8',errors='replace')
 for line in proc.stdout:
  print(line,end='',flush=True);out.write(line);out.flush()
 code=proc.wait()
raise SystemExit(code)
