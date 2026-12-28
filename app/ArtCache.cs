using System.Collections.Generic;
using System.Threading.Tasks;
namespace Dragon;
internal sealed partial class Pet {
 // Keep the decoded surfaces of one outfit. A new pose takes priority over
 // work not yet started, and stale completions cannot replace today's pose.
 readonly Dictionary<string,BitmapSource> pictures=new();
 readonly LinkedList<string> waiting=new();
 readonly HashSet<string> missing=new();
 string wanted="",loading="";
 bool asynchronous;
 int rasterHeight=336;
 static string ArtKey(string style,string pose)=>pose is "fresh" or "shield" or "helmet" or "reject"
   ? pose+".png" : style+"/"+pose+".png";
 // Each painted strip has square cells. Decode once and share the frozen surface.
 static (BitmapSource[] frames,int first) LoadGroup(string rel,int height){
  const string prefix="gpt-onesie/aba";
  if(rel.Length!=prefix.Length+5||!rel.StartsWith(prefix,StringComparison.Ordinal)||rel[prefix.Length] is <'1' or >'8')
    return (new[]{DecodeArt(rel,height)},0);
  int number=rel[prefix.Length]-'0';
  var strip=number<=3?"123":number<=5?"45":"678";int first=strip[0]-'0';
  var atlas=DecodeArt("gpt-onesie/aba-"+strip+".png",height);
  var cells=new BitmapSource[strip.Length];
  for(int i=0;i<cells.Length;i++){
    int left=atlas.PixelWidth*i/cells.Length,right=atlas.PixelWidth*(i+1)/cells.Length;
    var crop=new CroppedBitmap(atlas,new Int32Rect(left,0,right-left,atlas.PixelHeight));crop.Freeze();
    cells[i]=crop;
  }
  return (cells,first);
 }
 void CacheGroup(string key,(BitmapSource[] frames,int first) group){
   for(int i=0;i<group.frames.Length;i++){
    string id=group.first==0?key:ArtKey("gpt-onesie","aba"+(group.first+i));
    pictures[id]=group.frames[i];
    waiting.Remove(id);
    if(wanted==id){sprite.Source=group.frames[i];current=id;}
   }
 }
 static BitmapSource DecodeArt(string rel,int height){
  using var stream=System.IO.File.OpenRead(Program.Asset(rel));
  var image=new BitmapImage();
  image.BeginInit();image.CacheOption=BitmapCacheOption.OnLoad;
  image.StreamSource=stream;image.DecodePixelHeight=height;image.EndInit();
  // Materialise premultiplied pixels here, not on the first WPF render.
  var converted=new FormatConvertedBitmap(image,PixelFormats.Pbgra32,null,0);
  int stride=converted.PixelWidth*4;
  var bytes=new byte[stride*converted.PixelHeight];
  converted.CopyPixels(bytes,stride,0);
  var safe=BitmapSource.Create(converted.PixelWidth,converted.PixelHeight,96,96,
     PixelFormats.Pbgra32,null,bytes,stride);
  safe.Freeze();return safe;
 }
 void EnableArtCache(){
  asynchronous=true;
  Warm(ActiveStyle);
  // Prime WPF's CJK shaping and glyph caches while the bubble is hidden.
  if(!opt.Silent){
   speech.Text=lines[2];
   speech.Measure(new Size(220,100));
   speech.Text="";
  }
 }
 void Warm(string style){
  var height=(int)Math.Clamp(Math.Ceiling(336*dpi),336,600);
  if(style==outfit&&height==rasterHeight)return;
  outfit=style;rasterHeight=height;
  pictures.Clear();waiting.Clear();missing.Clear();current="";
  foreach(var key in new[]{"idle","fresh","aba-idle","aba1","aba2","aba3","aba4","aba5","aba6","aba7","aba8","pat","blank","surprised","dizzy","annoyed","puffed","coaxed","shield","helmet","reject","sleeping","redhot","sulk","idle-blink","thinking","running","happy","writing","reading","searching","drawing","listening","asking","oops","delegating","compact","idle-2","idle-3","drink","stretch","yawn"}){
    if(style!="gpt-onesie"&&(key.StartsWith("aba",StringComparison.Ordinal)||key is "blank" or "shield" or "helmet" or "reject"))continue;
    waiting.AddLast(ArtKey(style,key));
  }
  foreach(var item in patLoop){
    string rel=ArtKey(style,item.Image);
    if(!waiting.Contains(rel))waiting.AddLast(rel);
  }
  Dispatcher.InvokeAsync(PumpArt,DispatcherPriority.Background);
 }
 async void PumpArt(){
  if(loading.Length>0)return;
  while(waiting.First!=null){
   var key=loading=waiting.First.Value;waiting.RemoveFirst();
   string style=outfit;int pixels=rasterHeight;
   try{
    var ready=await Task.Run(()=>LoadGroup(key,pixels));
    if(style==outfit&&rasterHeight==pixels){
     CacheGroup(key,ready);
    }
   }catch(OperationCanceledException){return;}
   catch(Exception ex){missing.Add(key);Note("art "+key+" "+ex.GetType().Name);}
   loading="";
  }
 }
 void SetImage(string key){
  var style=ActiveStyle;
  if(asynchronous)Warm(style);
  string rel=wanted=ArtKey(style,key);
  if(current==rel)return;
  if(!pictures.TryGetValue(rel,out var image)){
   if(asynchronous){
    if(loading!=rel&&waiting.First?.Value!=rel&&!missing.Contains(rel)){
      waiting.Remove(rel);waiting.AddFirst(rel);Dispatcher.InvokeAsync(PumpArt);
    }
    return;
   }
   CacheGroup(rel,LoadGroup(rel,rasterHeight));return;
  }
  current=rel;sprite.Source=image;
 }
}
