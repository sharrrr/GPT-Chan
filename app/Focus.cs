using System;
using System.IO;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Automation;
using System.Windows;

namespace Dragon;
internal record ScreenInfo(nint Handle, string Title, Rect Area, long Time, bool Running);
internal static class CodexFocus {
 [DllImport("user32")] internal static extern nint GetForegroundWindow();
 [DllImport("user32")] internal static extern uint GetWindowThreadProcessId(nint window,out int pid);
 [DllImport("user32")] internal static extern bool IsIconic(nint hwnd);
 [DllImport("user32")] internal static extern bool IsWindowVisible(nint hwnd);
 [DllImport("user32")] internal static extern uint GetDpiForWindow(nint hwnd);
 [DllImport("user32")] internal static extern bool GetClientRect(nint hwnd,out Box box);
 [DllImport("user32")] internal static extern bool ClientToScreen(nint hwnd,ref Pt p);
 [DllImport("user32")] internal static extern bool GetCursorPos(out Pt p);
 [DllImport("user32")] internal static extern bool SetWindowPos(nint hwnd,nint after,int x,int y,int w,int h,uint flags);
 [DllImport("user32")] internal static extern int GetWindowLongW(nint h,int i);
 [DllImport("user32")] internal static extern int SetWindowLongW(nint h,int i,int v);
 internal struct Box{public int x,y,r,b;}
 internal struct Pt{public int x,y;}
 [DllImport("user32")] static extern nint GetWindow(nint h,uint cmd);
 [DllImport("user32")] static extern bool IsWindow(nint h);
 internal static nint Attached;
 internal static void KeepWithHost(nint pet,nint host){
  // Follow host z-order, never promote a background pet into the topmost band.
  var above=GetWindow(host,3);
  if(above==pet||Own(above))return;
  if(above!=0&&(GetWindowLongW(above,-20)&8)!=0)above=0;
  SetWindowPos(pet,above,0,0,0,0,0x0213);
 }
 internal static int ProcessId(nint h){GetWindowThreadProcessId(h,out var pid);return pid;}
 internal static bool ValidHost(nint h,int pid)=>h!=0&&IsWindow(h)&&ProcessId(h)==pid;
 internal static volatile ScreenInfo? Latest;
 internal static bool Own(nint h){GetWindowThreadProcessId(h,out int id);return id==Environment.ProcessId;}
 internal static Rect Bounds(nint h){
  var p=new Pt();
  if(h==0||IsIconic(h)||!IsWindowVisible(h)||!GetClientRect(h,out Box b)||!ClientToScreen(h,ref p))return Rect.Empty;
  return new Rect(p.x,p.y,b.r,b.b);
 }
 static bool CodexProcess(nint h){
  GetWindowThreadProcessId(h,out int id);
  try{
   using var p=Process.GetProcessById(id); return Compatibility.Detect(p);
  }catch{return false;}
 }
 // Query the host document title and toolbar controls only, never typed input or chat text.
 internal static ScreenInfo? Inspect(nint h,bool diagnostic=false){
  if(!CodexProcess(h))return null;
  var bounds=Bounds(h);
  if(bounds.IsEmpty||bounds.Width<380||bounds.Height<350)return null;
  var root=AutomationElement.FromHandle(h);
  var doc=root.FindFirst(TreeScope.Descendants,new PropertyCondition(AutomationElement.AutomationIdProperty,"RootWebArea"));
  if(doc==null)return null;
  string title=doc.Current.Name.Trim();
  var cache=new CacheRequest{AutomationElementMode=AutomationElementMode.None};
  cache.Add(AutomationElement.NameProperty);cache.Add(AutomationElement.BoundingRectangleProperty);cache.Add(AutomationElement.ClassNameProperty);
  bool permissions=false,model=false,running=false,toolbar=false;
  double composer=0;
  using(cache.Activate()){
   var cond=new AndCondition(new PropertyCondition(AutomationElement.ControlTypeProperty,ControlType.Button),new PropertyCondition(AutomationElement.IsOffscreenProperty,false));
   foreach(AutomationElement e in doc.FindAll(TreeScope.Descendants,cond)){
    var b=e.Cached.BoundingRectangle;
    if(b.IsEmpty||b.Width<=0)continue;
    var n=e.Cached.Name;
    if(n==title&&b.Top<bounds.Top+150&&b.Left>=bounds.Left+20)toolbar=true;
    if(b.Top<bounds.Top+bounds.Height*.47)continue;
    if(n is "更改权限" or "权限" or "Change permissions" or "Permissions" or "选择权限模式"){permissions=true;composer=b.Y;}
    if(n.StartsWith("GPT-",StringComparison.OrdinalIgnoreCase)||n.Contains("推理强度")||n.Contains("reasoning effort",StringComparison.OrdinalIgnoreCase))model=true;
    if(n is "停止" or "停止生成" or "Stop" or "Stop generating" or "Stop response")running=true;
   }
  }
  if(!permissions||!model||(!diagnostic&&GetForegroundWindow()!=h))return null;
  return new ScreenInfo(h,toolbar?title:"",bounds,Stopwatch.GetElapsedTime(0).Ticks/TimeSpan.TicksPerMillisecond,running);
 }
 internal static void Watch(){
  var thread=new Thread(()=>{
    while(true){
     try{
      var h=GetForegroundWindow();
      if(!Own(h)){
       if(CodexProcess(h)){
        var found=Inspect(h);
        Attached=h;
        Latest=found;
       }else{
        Latest=null;
        if(Attached==0||!IsWindow(Attached)){
         Attached=0;
         foreach(var p in Compatibility.Processes.SelectMany(n=>Process.GetProcessesByName(n)))using(p){
           var candidate=p.MainWindowHandle;
           if(candidate!=0&&CodexProcess(candidate)){Attached=candidate;break;}
         }
        }
       }
      }
     }
     catch{Latest=null;}
     Thread.Sleep(620);
    }
  }){IsBackground=true,Name="Codex focus"};
  thread.SetApartmentState(ApartmentState.MTA);thread.Start();
 }
}
