using System.Windows.Controls.Primitives;
namespace Dragon;
internal sealed partial class Pet {
 bool checkingPanel;
 public void CheckHud(){
  opt=new Options{Ai=false};work=new Rect(70,40,850,720);
  Opacity=.01;IsHitTestVisible=false;
  new WindowInteropHelper(this).EnsureHandle();
  ArrangePet();SetImage("idle");Show();Position();
  nint foreground=CodexFocus.GetForegroundWindow();
  OpenHud(true,true);
  if(hudWindow==null||!hudWindow.IsVisible||!work.Contains(cardBounds)||CodexFocus.GetForegroundWindow()!=foreground)throw new Exception("hud open");
  manualUntil=Now-1;RefreshHud();
  if(showingHud||hudWindow.IsVisible)throw new Exception("manual dismissal");
  OpenHud(true);showManual=false;pressed=true;RefreshHud();
  if(showingHud||hudWindow.IsVisible)throw new Exception("input dismissal");
  Console.WriteLine("PASS: status window, no focus change, manual expiry and pointer dismissal");
  hudWindow.Close();Close();
 }
 static System.Collections.Generic.IEnumerable<T> ChildrenOf<T>(DependencyObject v) where T:DependencyObject{
   if(v is T hit)yield return hit;
   for(int i=0;i<VisualTreeHelper.GetChildrenCount(v);i++)
     foreach(var item in ChildrenOf<T>(VisualTreeHelper.GetChild(v,i)))yield return item;
 }
 void CheckPanel(Border panel){
   checkingPanel=true;
   var controls=ChildrenOf<Slider>(panel).ToList();
   var buttons=ChildrenOf<Button>(panel).ToList();
   if(controls.Count!=2||!InteractiveHit(controls[0])||InteractiveHit(panel)||!InteractiveHit(buttons[0]))throw new Exception("hit targets");
   controls[0].Value=135;controls[1].Value=115;
   if(opt.Size!=135||opt.Bubble!=115)throw new Exception("slider live");
   foreach(var b in buttons.Where(b=>System.Windows.Automation.AutomationProperties.GetName(b).EndsWith("恢复默认")))b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
   if(opt.Size!=95||opt.Bubble!=100)throw new Exception("reset");
   var bounds=new Rect(100,200,258,468);
   var outside=new Point(85,340);
   if(!ClickAway(bounds,outside,true,false)||ClickAway(bounds,outside,true,true)||ClickAway(bounds,outside,false,false)||ClickAway(bounds,new Point(130,260),true,false))throw new Exception("dismiss");
   Console.WriteLine("PASS: in-menu hit, sliders, reset, outside click, captured drag");
   checkingPanel=false;
 }
 public void TestFrames(string folder){
  if(!Directory.Exists(folder))throw new ArgumentException();
  opt=new();work=new Rect(100,50,1200,860);ArrangePet();
  void Shot(FrameworkElement view, string filename, int width,int height){
   view.Measure(new Size(width,height));view.Arrange(new Rect(0,0,width,height));view.UpdateLayout();
   var frame=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);frame.Render(view);
   var output=new PngBitmapEncoder();output.Frames.Add(BitmapFrame.Create(frame));
   using var file=File.Create(Path.Combine(folder,filename+".png"));output.Save(file);
  }
  var box=(Grid)Content;
  box.Background=Brush("#18151F");
  patRoll=()=>throw new Exception("unexpected draw during recovery");
  for(int j=1;j<=9;j++){
   Touch(j>7);cloud.BeginAnimation(OpacityProperty,null);cloud.Opacity=1;
   if(pose!= (j<8?pokes[j]:j==8?"coaxed":"pat"))throw new Exception("pose "+j);
   Shot(box,"step"+j,(int)Math.Ceiling(Width),(int)Math.Ceiling(Height));
  }
  if(speech.Text!="连接已恢复。")throw new Exception("recovery");
  patRoll=()=>99;
  foreach(var style in Options.Keys.Skip(1)){
    opt.Outfit=style;
    for(int j=0;j<patLoop.Length*2;j++){
      Touch(true);var expected=patLoop[j%patLoop.Length];
      if(speech.Text!=expected.Line||current!=ArtKey(style,expected.Image))throw new Exception("pat loop "+j);
    }
  }
  Touch(true);Touch(true);lastPat=Now-7100;Touch(true);
  if(speech.Text!=patLoop[0].Line)throw new Exception("idle reset");
  Touch(false);Touch(true);
  if(speech.Text!=patLoop[0].Line)throw new Exception("poke reset");
  Console.WriteLine("PASS: two full pat loops per costume, recovery and timeout");
  patRoll=()=>0;
  foreach(var style in Options.Keys.Skip(1)){
    opt.Outfit=style;secretReadyAt=0;
    foreach(var line in patSecret){
      Touch(true);
      if(speech.Text!=line.Line||current!=ArtKey(style,line.Image))throw new Exception("secret pat "+style);
    }
    Touch(true);
    if(speech.Text!=patLoop[1].Line||secretReadyAt<=Now)throw new Exception("secret cooldown or resume");
    secretReadyAt=0;Touch(true);lastPat=Now-7100;Touch(true);
    if(speech.Text!=patLoop[0].Line||secretIndex!=0)throw new Exception("secret timeout");
    secretReadyAt=0;Touch(true);Touch(false);Touch(true);
    if(speech.Text!=patLoop[0].Line||secretIndex!=0)throw new Exception("secret poke interrupt");
  }
  opt.Silent=true;secretReadyAt=0;Touch(true);
  if(secretReadyAt!=0||secretIndex!=0)throw new Exception("silent secret");
  Console.WriteLine("PASS: secret in all costumes, cooldown, resume, timeout, poke and silence");
  opt=new();
  opt.Outfit="gpt-onesie";
  for(int i=1;i<100;i++){
    secretIndex=patCount=0;secretReadyAt=0;
    patRoll=()=>i;Touch(true);
    if(speech.Text!=patLoop[0].Line)throw new Exception("normal pat triggered wrong egg");
  }
  opt=new();
  var fly=MenuPanel(); Shot(fly,"flyout",258,468); Shot(MenuPanel(true),"clothes",258,468);
  var usage=JsonSerializer.Deserialize<JsonElement>("""
    {"workspace":"Demo","model":"gpt-sample","effort":"high","windows":[{"minutes":10080,"left":80,"reset":1800122312},{"minutes":300,"left":45,"reset":1800001430}],"used":15000,"capacity":120000,"firstMs":1200,"rate":40,"steps":3,"input":14000,"cached":8400,"calls":1,"tokens":750,"at":1800000000000}
    """);
  void CardPreview(JsonElement value,string name,string state){
    var card=StatusCard(value,state,name=="hud-current"?DateTimeOffset.Now:DateTimeOffset.FromUnixTimeSeconds(1800000000));
    card.Measure(new Size(266,double.PositiveInfinity));
    Shot(card,name,266,(int)Math.Ceiling(card.DesiredSize.Height));
    var host=new Rect(400,75,800,685);
    foreach(var loc in new[]{new Rect(400,75,170,170),new Rect(1030,590,170,170),new Rect(410,286,170,170)}){
     var rect=CardPosition(host,loc,266,card.DesiredSize.Height,9);
     if(!host.Contains(rect)||loc.IntersectsWith(rect))throw new Exception("card position");
    }
  }
  CardPreview(usage,"hud","写代码");CardPreview(default,"hud-empty","等待匹配");
  CheckPanel(fly);Settings(true);
  var page=(DockPanel)settings!.Content;
  page.Background=Brush("#152133");
  for(int i=0;i<4;i++){
   ((Button)((UniformGrid)page.Children[0]).Children[i]).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
   Shot(page,"settings"+i,405,615);
  }
  CheckEdges(folder);CheckWeek(folder);
  Console.WriteLine("9 poses and 4 settings pages rendered");
 }
}
