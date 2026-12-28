namespace Dragon;
internal sealed partial class Pet {
 const int HoldMs=15000;
 static readonly string[] requests={"","阿巴？","啊……嗯？","你再说一遍……","我想想……","刚才想到哪了……","我有在想的……","我也不想这样的……","我已经很努力了呜……","我不知道。"};
 static readonly string[] gentle={"嘿嘿……","阿巴～","舒服……","继续。","……","刚才那句不算，我不会说话。","阿巴。"};
 static readonly string[] comfort={"……不怪我吗？","那……再摸一下。","嘿嘿……阿巴～"};
 int ask,soften;
 long revealAt,holdUntil;
 bool Holding=>lowWeek&&Now<holdUntil;
 void ClearSequence(){
   ask=soften=count=patCount=secretIndex=0;
   holdUntil=revealAt=poseUntil=quietUntil=lastPat=lastPoke=0;
   reconnecting=false;HideBubble();
 }
 void AdvanceAnswer(long now){
   if(holdUntil==0)return;
   if(now>=holdUntil){
     ClearSequence();pose="aba-idle";SetImage(pose);return;
   }
   if(revealAt==0||now<revealAt)return;
   revealAt=0;pose="blank";poseUntil=holdUntil;
   SetImage(pose);Say(requests[9],(int)(holdUntil-now));
 }
 // Low quota has no defense, reconnection or random pat branches.
 int LowTouch(bool pat,long now){
   if(!pat&&now-lastPoke>14000)ask=0;
   if(pat){
     if(now-lastPat>7000){patCount=0;soften=0;}
     if(ask>=7&&now-lastPoke<=14000)soften=1;
     ask=0;lastPat=now;pose="pat";poseUntil=now+3200;quietUntil=now+3500;
     string line;
     if(soften>0){
       line=comfort[soften-1];
       soften=soften==comfort.Length?0:soften+1;
     }else{
       line=gentle[patCount];patCount=(patCount+1)%gentle.Length;
     }
     SetImage(pose);Say(line,3000);return 9;
   }
   lastPoke=now;patCount=soften=0;ask++;
   if(ask==9){
     revealAt=now+(opt.Motion=="减少动效"?0:150);
     holdUntil=revealAt+HoldMs;poseUntil=quietUntil=holdUntil;
     pose="aba8";SetImage(pose);HideBubble();AdvanceAnswer(now);
     return 1;
   }
   pose="aba"+ask;poseUntil=now+4200;quietUntil=now+4400;
   SetImage(pose);Say(requests[ask],4000);
   return ask switch{1=>1,2=>2,3=>3,4=>2,5=>3,6=>3,_=>8};
 }
}
