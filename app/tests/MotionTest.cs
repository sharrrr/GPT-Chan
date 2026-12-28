using System.Collections.Generic;
namespace Dragon;
internal sealed partial class Pet {
 Action? frameProbe;
 // Exercise the actual WPF transforms on an isolated, non-interactive window.
 // No focus watcher, user settings writes, CLI or session reader in this path.
 public void MotionTest(bool rapid,bool weekly){
   lowWeek=weekly;
   opt=new Options{Size=105,Bubble=110,Ai=false,Gaze=false,Outfit="gpt-onesie"};
   work=new Rect(0,0,1100,800);
   Opacity=.01;IsHitTestVisible=false;
   new WindowInteropHelper(this).EnsureHandle();
   CodexFocus.SetWindowLongW(handle,-20,CodexFocus.GetWindowLongW(handle,-20)|0x20);
   EnableArtCache();ArrangePet();SetImage("idle");Show();
   var watch=Stopwatch.StartNew();
   var marks=new List<double>();var latency=new List<double>();
   int clicks=0;
   int start=900, period=rapid?75:212, total=rapid?54:18, end=start+period*total+550;
   bool badImage=false;double maxLag=0;
   frameProbe=()=>{
     maxLag=Math.Max(maxLag,drops.Lag);
     double t=watch.Elapsed.TotalMilliseconds;
     if(t>=start&&t<end)marks.Add(t);
   };
   timer.Interval=TimeSpan.FromMilliseconds(33);
   timer.Tick+=(s,e)=>IdleFrame();
   timer.Start();
   var actionTimer=new DispatcherTimer(DispatcherPriority.Input){Interval=TimeSpan.FromMilliseconds(10)};
   actionTimer.Tick+=(s,e)=>{
    var t=watch.Elapsed.TotalMilliseconds;
    if(clicks<total&&t>=start+clicks*period){
     var stamp=Stopwatch.GetTimestamp();
     sign=-sign;Touch(!weekly&&clicks%9>=7);
     latency.Add(Stopwatch.GetElapsedTime(stamp).TotalMilliseconds);
     if(wanted!=current||sprite.Source==null)badImage=true;
     clicks++;
    }
    if(t<end+1100)return;
    actionTimer.Stop();timer.Stop();
    bool returnedToIdle=!rendering&&pool.All(p=>!p.active)&&Math.Abs(lift)<.0001;
    StopMotion();
    var deltas=marks.Skip(1).Zip(marks,(b,a)=>b-a).OrderBy(x=>x).ToArray();
    if(deltas.Length<5){Application.Current.Shutdown(2);return;}
    Console.WriteLine(JsonSerializer.Serialize(new{
      clicks,returnedToIdle,badImage,weekly,maxLag,cached=pictures.Count,updatesPerSec=Math.Round(1000/deltas.Average(),1),
      medianMs=Math.Round(deltas[deltas.Length/2],2),
      p95Ms=Math.Round(deltas[(int)(deltas.Length*.95)],2),
      worstMs=Math.Round(deltas.Last(),2),gapsOver25=deltas.Count(x=>x>25),
      coldMs=latency.Take(9).Select(x=>Math.Round(x,2)),
      warmMs=latency.Skip(9).Select(x=>Math.Round(x,2)),tier=RenderCapability.Tier>>16
    }));
    Application.Current.Shutdown(returnedToIdle&&!badImage&&clicks==total&&(!weekly||maxLag>.005)?0:3);
   };actionTimer.Start();
 }
}
