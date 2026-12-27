'use strict';
// Do not read the hook input. Never pass a transcript to the child.
const fs=require('node:fs'),path=require('node:path'),{spawn}=require('node:child_process');
module.exports=function start(){
 if(process.platform!=='win32'||process.env.GPT_CHAN_NO_START==='1')return false;
 const dir=path.resolve(__dirname,'../runtime');
 try{
  const file=path.join(dir,'GPTChan.exe');
  if(!['GPTChan.exe','GPTChan.dll','assets/gpt-onesie/idle.png'].every(n=>fs.existsSync(path.join(dir,n))))return false;
  const dot=path.join(process.env.ProgramFiles||'C:\\Program Files','dotnet/shared/Microsoft.WindowsDesktop.App');
  if(!fs.existsSync(dot)||!fs.readdirSync(dot).some(v=>parseInt(v)>=8))return false;
  const env={};for(const name of ['USERPROFILE','HOMEDRIVE','HOMEPATH','APPDATA','LOCALAPPDATA','TEMP','TMP','ProgramFiles','SystemRoot','WINDIR','PATH','CODEX_HOME','LANG','COMSPEC','ProgramData'])if(process.env[name])env[name]=process.env[name];
  const child=spawn(file,['--plugin-start'],{cwd:dir,stdio:'ignore',windowsHide:true,detached:true,env});
  child.once('error',()=>{});child.unref();return true;
 }catch{return false}
};
