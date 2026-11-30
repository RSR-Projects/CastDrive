import pathlib,subprocess,re
p=pathlib.Path('app/src/main/java/com/example/stream/StreamServer.kt');a=subprocess.check_output(['git','show','v2.0.0:'+p.as_posix()]).decode();b=p.read_text(encoding='utf-8')
a=a[a.index('<!DOCTYPE html>'):];b=b[b.index('<!DOCTYPE html>'):]
start=b.index('  // Presentation-only localization;');end=b.index('  var isCover = false;',start)
b=b[:start]+b[end:]
b=re.sub(r"\bt\(('[^']*')\)",r'\1',b)
assert a.split()==b.split(),'Browser code changed beyond localization wrappers'
print('Browser protocol/media/rotation code matches upstream after removing localization wrappers.')



