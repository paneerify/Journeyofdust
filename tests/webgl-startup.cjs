const assert = require('node:assert/strict'), fs=require('node:fs'), vm=require('node:vm');
const source=fs.readFileSync(process.argv[2] || 'script.js','utf8');
function setup({webgl=true,protocol='https:',mode='success',coarse=true,skip=true}={}) {
 const elements={}, scripts=[], listeners={}, timers=[]; let reloads=0;
 class Element {
   constructor(tag='div'){this.tag=tag;this.hidden=true;this.textContent='';this.listeners={};this.style={setProperty(){}};this.dataset={};this.classList={add(){},remove(){},contains(){return false}};}
   addEventListener(name,fn){this.listeners[name]=fn;}
   appendChild(el){if(el.tag==='script')scripts.push(el);}
   querySelector(sel){return elements[sel]??=new Element();}
   focus(){this.focused=true;}
   setAttribute(){}
   replaceChildren(){}
   dispatchEvent(){}
   getContext(type){assert.equal(type,'webgl2');return webgl?{getExtension(){return {loseContext(){}}}}:null;}
 }
 const document={querySelector(sel){return elements[sel]??=new Element();},getElementById(id){return elements[id]??=new Element();},createElement(tag){return new Element(tag);},body:new Element(),addEventListener(n,f){listeners[n]=f;}};
 const window={matchMedia:q=>({matches:q.includes('coarse')?coarse:false}),setTimeout(fn){timers.push(fn);return timers.length;},clearTimeout(){},location:{protocol,reload(){reloads++;}},addEventListener(){},createUnityInstance(canvas,config,progress){progress(.5);return mode==='reject'?Promise.reject(new Error('Runtime failed')):new Promise(r=>{window.finish=r;});}};
 if(mode==='missing') delete window.createUnityInstance;
 const ctx={window,document,console:{error(){},warn(){}},Error,Set,Math,KeyboardEvent:class{}};
 vm.runInNewContext(source,ctx);
 if(skip) elements['startup-skip'].listeners.click();
 return {elements,scripts,window,timers,reloads:()=>reloads};
}
const id=(s,n)=>s.elements['unity-'+n];
(async ()=>{
 let s=setup({skip:false});assert.equal(s.scripts.length,0);s.elements['[data-action="embark"]'].listeners.click();assert.equal(s.scripts.length,0);s.timers[0]();s.elements['[data-action="embark"]'].listeners.click();assert.equal(s.scripts.length,1);s.elements['startup-skip'].listeners.click();assert.equal(s.scripts.length,1);console.log('PASS title, arrival, continue and duplicate-start guard');
 s=setup({skip:false});s.elements['[data-action="embark"]'].listeners.click();s.timers[0]();assert.equal(s.scripts.length,0);s.timers[1]();assert.equal(s.scripts.length,1);console.log('PASS arrival auto-continues for exhibition pacing');
 s=setup({webgl:false}); assert.equal(s.scripts.length,0);assert.equal(id(s,'load-error').hidden,false);assert.equal(id(s,'joystick').hidden,true);assert.match(id(s,'error-detail').textContent,/WebGL 2/);id(s,'retry').listeners.click();assert.equal(s.reloads(),1);console.log('PASS unsupported WebGL + retry');
 s=setup({protocol:'file:'});assert.equal(s.scripts.length,0);assert.match(id(s,'error-detail').textContent,/HTTP/);console.log('PASS file protocol');
 s=setup();assert.equal(s.scripts.length,1);assert.equal(id(s,'joystick').hidden,true);s.scripts[0].listeners.error();assert.match(id(s,'error-detail').textContent,/downloaded/);console.log('PASS loader download failure');
 s=setup({mode:'missing'});s.scripts[0].listeners.load();assert.match(id(s,'error-detail').textContent,/initialize/);console.log('PASS missing loader function');
 s=setup({mode:'reject'});s.scripts[0].listeners.load();await new Promise(setImmediate);assert.match(id(s,'error-detail').textContent,/Runtime failed/);assert.equal(id(s,'joystick').hidden,true);console.log('PASS runtime rejection');
 s=setup();s.scripts[0].listeners.load();assert.match(id(s,'status').textContent,/50%/);assert.equal(id(s,'joystick').hidden,true);s.window.finish();await new Promise(setImmediate);assert.equal(id(s,'joystick').hidden,false);assert.equal(id(s,'status').textContent,'');assert.ok(id(s,'canvas').focused);console.log('PASS progress + successful initialization');
 id(s,'canvas').listeners.webglcontextlost();assert.equal(id(s,'joystick').hidden,true);assert.match(id(s,'error-detail').textContent,/context was lost/);console.log('PASS graphics context loss');
 s=setup({coarse:false});s.scripts[0].listeners.load();s.window.finish();await new Promise(setImmediate);assert.equal(id(s,'joystick').hidden,true);console.log('PASS desktop joystick hidden');
})().catch(e=>{console.error(e);process.exitCode=1});

