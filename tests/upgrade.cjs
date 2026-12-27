const fs=require('node:fs'),path=require('node:path'),os=require('node:os'),assert=require('node:assert/strict');
const {DatabaseSync}=require('node:sqlite');
const {lookup,quota}=require('../plugins/gpt-chan/runtime/host/watch.cjs');
const dir=fs.mkdtempSync(path.join(os.tmpdir(),'gpt-chan-fixture-')),id='00000000-0000-0000-0000-000000000111';
const f=path.join(dir,'sessions','rollout-'+id+'.jsonl');
fs.mkdirSync(path.dirname(f));fs.writeFileSync(f,'');
assert.equal(lookup('demo',dir),null);
for(const [v,column] of [[5,'name'],[12,'title'],[13,'renamed']]){
 const file=path.join(dir,'state_'+v+'.sqlite'),db=new DatabaseSync(file);
 db.exec("CREATE TABLE threads(id,archived,originator,thread_source,rollout_path,"+column+")");
 db.prepare("INSERT INTO threads VALUES(?,0,'Codex Desktop','user',?,'demo')").run(id,f);db.close();
 assert.equal(lookup('demo',dir),v===13?null:f);
 fs.unlinkSync(file);
}
assert.equal(quota({type:'event_msg',payload:{type:'token_count',rate_limits:{unknown:1}}}),undefined);
fs.unlinkSync(f);fs.rmdirSync(path.dirname(f));fs.rmdirSync(dir);
console.log('PASS: missing database, two supported schemas, incompatible schema, missing quota.');
