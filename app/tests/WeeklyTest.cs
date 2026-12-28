namespace Dragon;
internal sealed partial class Pet{
 void CheckWeek(string dir){
   long time=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
   long reset=time/1000+3600;
   void Quota(double left,int minutes=10080,long? at=null,long? until=null){
     var r=JsonSerializer.SerializeToElement(new {type="quota",at=at??time,windows=new[]{new {left,minutes,reset=until??reset}}});
     ReadWeek(r,time);
   }
   void Check(bool state,string key){if(!state)throw new Exception(key);}
   var box=(Grid)Content;
   opt=new Options{Ai=false,Outfit="gpt-astra",X=.5,Y=1,Size=125,Gaze=false};
   dpi=1;work=new Rect(0,0,1040,720);ArrangePet();
   count=patCount=secretIndex=0;reconnecting=pressed=drag=false;
   patRoll=()=>96;poseUntil=0;settleAt=0;current="";
   press=lean=rock=default;speed=lift=edgeTilt=edgeHop=0;
   scale.ScaleX=scale.ScaleY=1;slide.X=slide.Y=turn.Angle=0;
   void Snap(string name){
    scale.ScaleX=Facing;UpdateDrops(1d/60);
    cloud.Opacity=1;
    int w=(int)Math.Ceiling(baseWidth),h=(int)Math.Ceiling(baseHeight);
    box.Measure(new Size(w,h));box.Arrange(new Rect(0,0,w,h));box.UpdateLayout();
    var frame=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);frame.Render(box);
    var output=new PngBitmapEncoder();output.Frames.Add(BitmapFrame.Create(frame));
    using var stream=File.Create(Path.Combine(dir,"aba-"+name+".png"));output.Save(stream);
   }
   Quota(1,300);Quota(26);Check(!lowWeek,"five-hour misfire");
   Quota(0,until:time/1000-1);Check(!lowWeek,"expired misfire");
   thread="offline-test";matched=true;
   Receive(JsonSerializer.SerializeToElement(new {type="quota",at=time,windows=new[]{
    new {left=1,minutes=300,reset},new {left=25,minutes=10080,reset}}}));
   Check(lowWeek&&ActiveStyle=="gpt-onesie"&&opt.Outfit=="gpt-astra","25% threshold");
   settings=null;HideBubble();quietUntil=0;QuotaGreeting(Now);
   SetImage(RestLook("thinking",Now));Snap("idle");Check(drops.Kind==0,"low idle");
   Quota(0);Check(lowWeek&&quotaLine==null,"transition replayed");
   Quota(95,at:time-2000);Check(lowWeek,"old data");
   Touch(false);Snap("poke");Check(drops.Kind==1&&speech.Text=="阿巴？","poke");
   turn.Angle=6;slide.Y=-size*.06;Snap("lag");
   Check(drops.Lag is >.005 and <.019,"subtle lag");
   turn.Angle=slide.Y=0;
   for(int i=0;i<110;i++)UpdateDrops(1d/60);
   Check(drops.Lag<.001,"did not settle");
   Touch(true);Snap("pat");Check(drops.Kind==9&&patCount==1&&speech.Text==gentle[0],"pat");
   patRoll=()=>throw new Exception("rare joke in low mode");
   for(int i=1;i<=8;i++){
     Touch(false);Snap("stage"+i);
     Check(drops.Kind==i&&current==ArtKey("gpt-onesie","aba"+i)&&speech.Text==requests[i],"lost stage "+i);
   }
   Touch(false);long deadline=holdUntil, reveal=revealAt;
   Check(reveal>0&&deadline-reveal==15000&&pose=="aba8","anticipation");
   AdvanceAnswer(reveal);
   Snap("stage9");Check(current=="gpt-onesie/blank.png"&&speech.Text=="我不知道。"&&drops.Kind<0,"final line");
   for(int i=0;i<18;i++)Touch(i%2==0);
   Check(holdUntil==deadline&&speech.Text==requests[9]&&ask==9&&bubbleUntil>=deadline-200,"fixed deadline");
   AdvanceAnswer(deadline);Check(ask==0&&!Holding&&current.EndsWith("aba-idle.png"),"exit");
   for(int i=0;i<7;i++)Touch(false);
   foreach(var line in comfort){
     Touch(true);Check(ask==0&&speech.Text==line,"comfort after 7");
   }
   Touch(false);lastPoke=Now-14500;Touch(false);Check(ask==1,"timeout");
   opt.Motion="减少动效";
   for(int i=0;i<8;i++)Touch(false);
   Check(Holding&&pose=="blank"&&revealAt==0,"reduced final");
   AdvanceAnswer(holdUntil);
   Console.WriteLine("PASS: 9 stages, 15s fixed hold, quiet repeat, comfort and reduced motion");
   poseUntil=0;SetImage(RestLook("writing",Now));UpdateDrops(1d/60);
   Check(drops.Kind==0,"return from interaction");
   opt.Motion="减少动效";Frame();Check(drops.Lag==0,"reduce motion");
   ExpireWeek(reset*1000);Check(!lowWeek&&ActiveStyle=="gpt-astra"&&quotaLine!=null,"reset");
   Check(Fresh&&freshHits==0&&current=="fresh.png","reset did not select the new dragon");
   QuotaGreeting(Now);Snap("fresh");
   Check(speech.Text=="新龙，别搞！"&&drops.Kind==-1,"reset line and clean face");
   for(int j=1;j<=10;j++){
     Touch(j%2==0);Say("should not interrupt");
     Check(freshHits==j&&count==0&&patCount==0&&current=="fresh.png"&&speech.Text==FreshLine,"tap "+j);
     Check(RestLook("running",Now+60000)=="fresh","idle overrode new dragon");
   }
   Touch(false);Check(!Fresh&&count==1&&pose=="surprised"&&speech.Text==lines[1],"poke eleven");
   quotaStamp=0;Quota(90);Check(!Fresh,"ordinary high reading");
   Quota(23);Quota(26);Check(Fresh,"threshold reset");
   opt.Motion="流畅";patRoll=()=>99;
   for(int j=1;j<=10;j++){
     Touch(true);Quota(64);Check(freshHits==j&&Fresh&&count==0&&patCount==0,"repeat refresh");
   }
   Touch(true);Check(!Fresh&&patCount==1&&speech.Text==patLoop[0].Line,"pat eleven");
   Quota(23);Quota(100);Touch(false);Quota(25);
   Check(!Fresh&&lowWeek&&count==0,"back to low quota");
   Touch(false);Check(ask==1,"fresh to low poke");
   Console.WriteLine("PASS: reset, 10 fixed taps, normal poke/pat eleven, repeated high and low, outfit, reduced motion");
   quotaStamp=0;Quota(24,until:0);Check(lowWeek,"fallback");
   ExpireWeek(time+300001);Check(!lowWeek&&!Fresh&&quotaLine==null,"stale");
   quotaStamp=0;Quota(2);Quota(81);Check(!lowWeek&&Fresh&&freshHits==0,"balance recovered");
   Console.WriteLine("PASS: weekly 26/25/0, 5h ignored, stale and reset, normal outfit restored, nine expressions, lag, recovery, reduced motion");
 }
}
