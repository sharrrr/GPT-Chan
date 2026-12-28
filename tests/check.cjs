const assert=require('node:assert/strict'),fs=require('node:fs'),os=require('node:os'),path=require('node:path');
const {DatabaseSync}=require('node:sqlite');
const {lookup,read,quota,message,pose}=require('../plugins/gpt-chan/runtime/host/watch.cjs'),Gate=require('../plugins/gpt-chan/runtime/host/gate.cjs');
const d=fs.mkdtempSync(path.join(os.tmpdir(),'GPTChan-evt-'));
const id='00000000-aaaa-aaaa-aaaa-000000000001',folder=path.join(d,'sessions'),file=path.join(folder,'rollout-'+id+'.jsonl');
const dbPath=path.join(d,'state_5.sqlite');fs.mkdirSync(folder);
const db=new DatabaseSync(dbPath);
db.exec('CREATE TABLE threads(id,name,title,archived,originator,thread_source,rollout_path)');
const add=db.prepare("INSERT INTO threads VALUES(?,?,'',0,'Codex Desktop','user',?)");
add.run(id,'test',file);
const user={type:'response_item',payload:{type:'message',role:'user',id:'u',content:[{type:'input_text',text:'这是报价单 C:\\secret\\test.xlsx 13800000000'}]}};
const emit=r=>fs.appendFileSync(file,JSON.stringify(r)+'\n');
emit(user);
const usage={type:'event_msg',timestamp:new Date().toISOString(),payload:{type:'token_count',rate_limits:{primary:{used_percent:18,window_minutes:10080}}}};
emit(usage);
const record=secondary=>({type:'event_msg',timestamp:usage.timestamp,payload:{type:'token_count',
  rate_limits:{primary:{used_percent:99,window_minutes:300},secondary}}});
assert.deepEqual(quota(record({used_percent:75,window_minutes:10080,resets_at:2000000000})).windows,
 [{minutes:300,left:1,reset:0},{minutes:10080,left:25,reset:2000000000}]);
assert.equal(quota(record({used_percent:110,window_minutes:10080})).windows.length,1);
assert.equal(lookup('test',d),file);
assert.equal(lookup('other',d),null);
const initial=read(file);assert.equal(initial.rows.length,1);assert.equal(quota(initial.rows[0]).windows[0].left,82);
fs.appendFileSync(file,JSON.stringify(user));const first=read(file,initial.pos);assert.equal(first.pos,initial.pos);
fs.appendFileSync(file,'\n');const next=read(file,first.pos);
assert.equal(next.rows.length,1);assert.equal(read(file,next.pos).rows.length,0);
assert.equal(message(user,false).text,'');
assert(!message(user,true).text.match(/secret|138/));
assert.equal(message({type:'event_msg',payload:{type:'agent_message'}},true),undefined);
for(const phase of ['commentary','final_answer']){
 const reply={type:'response_item',payload:{type:'message',phase,status:'completed',role:'assistant',id:phase,content:[{type:'output_text',text:'已经完成'}]}};
 assert.equal(message(reply,true).text,'已经完成');
 reply.payload.status='streaming';assert.equal(message(reply,true),undefined);
}
assert.equal(pose({type:'response_item',payload:{type:'custom_tool_call',name:'apply_patch'}}),'writing');
const snapshot=require('../plugins/gpt-chan/runtime/host/watch.cjs').snapshot;
assert.equal(snapshot(file).windows.length,1);
assert.equal(snapshot(file).steps,undefined);
const event=(type,props)=>emit({type:'event_msg',payload:{type,turn_id:'last',...props}});
event('task_started');
emit({type:'turn_context',payload:{cwd:'C:\\work\\demo',model:'gpt-6.2-sol',effort:'low'}});
for(const response_id of ['one','one','two']){
 emit({type:'token_usage_record',payload:{turn_id:'last',response_id,turn_token_usage:{output_tokens:1234}}});
}
event('task_complete',{time_to_first_token_ms:1250,duration_ms:10000});
emit({type:'event_msg',payload:{type:'task_started',turn_id:'new'}});
emit({type:'token_usage_record',payload:{turn_id:'new',response_id:'new-only',turn_token_usage:{output_tokens:50}}});
event('token_count',{info:{model_context_window:512000,last_token_usage:{input_tokens:12300,cached_input_tokens:10900,total_tokens:15000}}});
const card=snapshot(file);
assert.equal(card.firstMs,1250);assert.equal(card.steps,2);assert.equal(card.rate,123.4);
assert.equal(card.workspace,'demo');assert.equal(card.used,15000);assert.equal(card.capacity,512000);
assert.equal(card.input,12300);assert.equal(card.cached,10900);assert.equal(card.windows[0].left,82);
assert(!JSON.stringify(card).includes('secret'));
console.log('PASS: previous turn, deduplicated steps, context, cache, quota, no text');
add.run(id,'test',file);assert.equal(lookup('test',d),null);db.close();
const e={enabled:true,focused:true,current:true,visibleText:true,estimate:1400,remainingPercent:88,role:'user',id:'a'};
let g=new Gate(),now=Date.now();assert.equal(g.consider(e,now),'request');g.finish();
let a={...e,role:'assistant',phase:'commentary',id:'b'};assert.equal(g.consider(a,now+119999),'cooldown');
assert.equal(g.consider(a,now+120000),'duplicate');assert.equal(g.consider({...a,id:'c'},now+120000),'request');g.finish();
assert.equal(g.consider({...a,id:'d',remainingPercent:10},now+240001),'low');
for(const f of [file,dbPath])fs.unlinkSync(f);fs.rmdirSync(folder);fs.rmdirSync(d);
console.log('offline events, quota, partial write, ambiguity, scrub, cooldown: PASS');
