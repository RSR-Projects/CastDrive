const fs = require('fs');
const vm = require('vm');
const assert = require('assert');
const source = fs.readFileSync('app/src/main/java/com/example/stream/StreamServer.kt','utf8');
const script = source.match(/<script>([\s\S]*?)<\/script>/)[1];
for (const language of ['zh-CN','en-US']) {
 const elements = {};
 const requests = [];
 const get = id => elements[id] ||= {textContent:id==='btnFit'?'Aspect: Fit':'Connecting...',alt:'Car Screen Mirror',style:{},classList:{add(){},remove(){}},addEventListener(){},getContext(){return {};},getBoundingClientRect(){return {left:0,top:0,width:100,height:100};}};
 const document={title:'CastDrive Car Stereo Stream',documentElement:{},getElementById:get,querySelectorAll(){return [get('btnFit'),get('statusBadge')];},addEventListener(){}};
 class XHR {open(method,url){requests.push(url);} send(){} }
 const ctx={navigator:{language},document,XMLHttpRequest:XHR,window:{},setInterval(){},setTimeout(){},clearTimeout(){},console,Date,Image:class{}};
 vm.createContext(ctx); vm.runInContext(script,ctx);
 assert.equal(document.documentElement.lang,language==='zh-CN'?'zh-CN':'en');
 assert.equal(get('btnFit').textContent,language==='zh-CN'?'比例：适应':'Aspect: Fit');
 ctx.toggleFit();assert.equal(get('btnFit').innerText,language==='zh-CN'?'比例：填满':'Aspect: Fill');
 ctx.sendKey('back'); assert.equal(requests.at(-1),'/touch?action=back');
 ctx.sendTouch('down',0.25,0.5);assert.equal(requests.at(-1),'/touch?action=down&x=0.2500&y=0.5000');
 console.log(language+': browser text, fit toggle and unchanged touch/key requests passed');
}
