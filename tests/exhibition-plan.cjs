const assert = require('node:assert/strict');
const fs = require('node:fs');
const source = fs.readFileSync('UnityDesktop/Assets/Scripts/JourneyOfDustExhibition.cs','utf8');
const scene = fs.readFileSync('UnityDesktop/Assets/Scripts/JourneyOfDustScene.cs','utf8');
const num = (name, input=source) => Number(input.match(new RegExp(name+' = (\\d+)f'))[1]);
const prep = num('ExhibitionPrepSeconds'), spacing=num('ExhibitionEventSpacing'), end=num('ExhibitionResultsSeconds'), duration=num('EventDuration',scene);
const events = Array.from(source.match(/ExhibitionEvents\s*=\s*\{([^}]+)\}/)[1].matchAll(/WeatherEvent\.(\w+)/g), m=>m[1]);
assert.deepEqual(events,['Heatwave','Sandstorm','Drought','SaltyWater','Goat','PumpBroke','Rain','MorningDew']);
assert.equal(new Set(events).size,8);
assert.ok(spacing > duration && prep + spacing * 7 + duration < end && end < 480);
console.log('PASS eight distinct, non-overlapping event windows; final window ends at', prep+spacing*7+duration, 'seconds; results at',end);
const visible = [], skipped = []; let completed=0, active=null;
const tick=elapsed=>{
  if(active!==null && elapsed>=prep+spacing*active+duration){visible.push(events[active]);completed++;active=null;}
  if(active===null) while(completed<events.length){
    const start=prep+spacing*completed;
    if(elapsed<start)break;
    if(elapsed>=start+duration){skipped.push(events[completed++]);continue;}
    active=completed;break;
  }
};
for(let sec=0;sec<=end;sec++)tick(sec);
assert.deepEqual(visible,events);assert.deepEqual(skipped,[]);
console.log('PASS uninterrupted model witnesses all eight in order');
visible.length=0;skipped.length=0;completed=0;active=null;
tick(0);tick(prep+spacing*3+1);tick(prep+spacing*3+duration);
assert.deepEqual(skipped,events.slice(0,3));assert.deepEqual(visible,[events[3]]);
console.log('PASS skipped windows are identified, not fabricated');
assert.ok(scene.includes('UpdateExhibitionSession();'));
assert.ok(scene.includes('exhibitionCompletedEvents < ExhibitionEvents.Length'));
assert.ok(scene.includes('exhibitionCropLosses++'));
assert.ok(source.includes('PrepareDemonstrationCrop()'));
assert.ok(source.includes('Time.realtimeSinceStartup'));
console.log('PASS source integration markers (not a Unity runtime test)');
