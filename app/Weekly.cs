namespace Dragon;
internal sealed partial class Pet {
 // A rolling 5-hour limit must never act as a proxy for the weekly window.
 bool lowWeek;
 const string FreshLine="新龙，别搞！";
 const int FreshLimit=10;
 // -1: normal. The tenth bounce still belongs to this pose; click eleven starts a new chain.
 int freshHits=-1;
 bool Fresh=>freshHits>=0;
 bool FreshTouch(){
   if(!Fresh)return false;
   if(freshHits==FreshLimit){
     freshHits=-1;quotaLine=null;ClearSequence();nextPoll=0;
     return false;
   }
   freshHits++;
   SetImage("fresh");
   quotaLine=null;
   Say(FreshLine,4200);
   if(opt.Motion!="减少动效"){
     WakeMotion();compressionLeft=0;
     press.v=Math.Clamp(press.v+5,4,15);speed=Math.Max(speed,.29);
     freq=30;damping=.36;
   }
   return true;
 }
 long quotaStamp,validUntil;
 bool hasReset;
 string? quotaLine;
 string ActiveStyle=>lowWeek?"gpt-onesie":opt.Style();
 static long UnixMs=>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
 void ReadWeek(JsonElement message,long now){
   if(!message.TryGetProperty("windows",out var items)||items.ValueKind!=JsonValueKind.Array||
      !message.TryGetProperty("at",out var stamp)||stamp.ValueKind!=JsonValueKind.Number||
      !stamp.TryGetInt64(out long at)||at<=0||at<quotaStamp||at>now+60000)return;
   foreach(var item in items.EnumerateArray()){
     if(item.ValueKind!=JsonValueKind.Object||!item.TryGetProperty("minutes",out var duration)||
        duration.ValueKind!=JsonValueKind.Number||!duration.TryGetDouble(out double minutes)||minutes!=10080)continue;
     if(!item.TryGetProperty("left",out var left)||left.ValueKind!=JsonValueKind.Number||
        !left.TryGetDouble(out double pct)||!(pct>=0&&pct<=100))return;
     long reset=0;
     if(item.TryGetProperty("reset",out var end)&&(end.ValueKind!=JsonValueKind.Number||!end.TryGetInt64(out reset)))return;
     if(reset<0||reset>(at+8*86400000L)/1000)return;
     long expiry=reset>0?reset*1000:at+300000;
     if(expiry<=now)return;
     quotaStamp=at;validUntil=expiry;hasReset=reset>0;
     ChangeWeek(pct<=25,true);return;
   }
 }
 void ExpireWeek(long now){
   if(validUntil==0||now<validUntil)return;
   quotaStamp=Math.Max(validUntil,quotaStamp);validUntil=0;
   ChangeWeek(false,hasReset);
 }
 void ChangeWeek(bool low,bool announce){
   if(lowWeek==low)return;
   lowWeek=low;
   ClearSequence();
   freshHits=!low&&announce?0:-1;
   nextPoll=0;
   if(Fresh){
     pose="fresh";UpdateParticles(long.MaxValue);
     SetImage(pose);
   }
   quotaLine=announce&&!opt.Silent&&opt.Talk!="安静"?
     (low?"我注意到您的剩余额度……阿巴？":FreshLine):null;
   if(work.Width>0&&!drag)Position();
 }
 void QuotaGreeting(long now){
   if(quotaLine==null||pressed||drag||showingHud||menu!=null||settings!=null||now<bubbleUntil||now<quietUntil)return;
   Say(quotaLine,3600);quotaLine=null;
 }
 string RestLook(string key,long now){
   if(Fresh)return "fresh";
   if(Holding)return revealAt!=0?"aba8":"blank";
   if(drag)return lowWeek?"aba1":"surprised";
   if(lowWeek&&now>=poseUntil)return "aba-idle";
   return EdgeLook(key,now);
 }
}
