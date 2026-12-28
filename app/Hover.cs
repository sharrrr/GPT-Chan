using System.Collections.Generic;
using System.Windows.Controls.Primitives;
using System.Windows.Media.Effects;
namespace Dragon;
internal sealed partial class Pet {
 Window? hudWindow;
 long hudTicket,manualUntil,hudNext;
 bool showingHud,showManual;
 JsonElement hudData;
 Rect cardBounds;
 string hudPainted="";
 static string NiceCount(double? v){
  if(v is not double x||x<0)return "—";
  return x>=1000000?$"{x/1000000:0.##}M":x>=10000?$"{x/1000:0.#}k":x>=1000?$"{x/1000:0.##}k":$"{x:0}";
 }
 static string ClockLeft(long reset,long seconds){
   if(reset<=0)return "";
   long m=(long)Math.Ceiling((reset-seconds)/60d);
   if(m<=0)return "待刷新";
   if(m>=1440)return $"{m/1440}天 {(m%1440)/60}时";
   if(m>=60)return $"{m/60}时 {m%60}分";
   return $"{m}分钟";
 }
 static string ModelName(string model,string effort){
   var pieces=model.Split('-',StringSplitOptions.RemoveEmptyEntries);
   var title=string.Join(" ",pieces.Select(p=>p=="gpt"?"GPT":char.ToUpperInvariant(p[0])+p.Substring(1)));
   string level=effort switch{"low"=>"低","medium"=>"中","high"=>"高","xhigh"=>"极高","max"=>"最高","ultra"=>"超高","persistent"=>"持久",_=>""};
   return title==""?"当前会话":title+(level!=""?"  ·  "+level:"");
 }
 string ActivityText(){
   if(!matched)return "等待匹配";
   if(drag)return "搬家中";
   if(pressed)return "被戳中";
   if(Now-lastWork<7000)return task switch{
    "thinking"=>"思考中","writing"=>"写代码","running"=>"运行命令","searching"=>"搜索中","reading"=>"阅读中",
    "delegating"=>"分派中","compact"=>"整理上下文","drawing"=>"画画中","oops"=>"出错了","happy"=>"已完成",_=>previousWorking?"工作中":"空闲"
   };
   return previousWorking?"工作中":"空闲";
 }
 Border StatusCard(JsonElement data,string activity,DateTimeOffset now){
  bool Has(string field,out JsonElement value){
   value=default;return data.ValueKind==JsonValueKind.Object&&data.TryGetProperty(field,out value);
  }
  double? N(string field)=>Has(field,out var v)&&v.ValueKind==JsonValueKind.Number&&v.TryGetDouble(out var n)&&double.IsFinite(n)?n:null;
  string S(string field)=>Has(field,out var v)&&v.ValueKind==JsonValueKind.String?v.GetString()??"":"";
  var panel=new StackPanel();
  TextBlock T(string text,int pt=12,string color=White,bool strong=false){
    var b=Label(text,pt,color);b.TextWrapping=TextWrapping.NoWrap;b.TextTrimming=TextTrimming.CharacterEllipsis;
    if(strong)b.FontWeight=FontWeights.SemiBold;
    return b;
  }
  void Rule()=>panel.Children.Add(new Border{Height=1,Background=Brush("#36495B"),Margin=new Thickness(0,7,0,7)});
  void Pair(string key,string value,string color=White,bool heading=false){
    var row=new Grid{Height=heading?20:21};
    row.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
    row.ColumnDefinitions.Add(new ColumnDefinition());
    var label=T(key,heading?11:12,heading?Mint:"#B6CADC",heading);
    label.Margin=new Thickness(0,0,7,0);row.Children.Add(label);
    var right=T(value,heading?11:12,color,!heading);right.TextAlignment=TextAlignment.Right;
    Grid.SetColumn(right,1);row.Children.Add(right);panel.Children.Add(row);
  }
  void Bar(string name,double? filled,string value,string color){
   var row=new Grid{Height=22};
   row.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
   row.ColumnDefinitions.Add(new ColumnDefinition());
   row.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
   row.Children.Add(T(name,12,"#D1DDEA"));
   var rail=new Grid{Margin=new Thickness(8,0,8,0),VerticalAlignment=VerticalAlignment.Center,Height=5};
   double pct=Math.Clamp(filled??0,0,1);
   rail.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(pct,GridUnitType.Star)});
   rail.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1-pct,GridUnitType.Star)});
   var bg=new Border{CornerRadius=new CornerRadius(3),Background=Brush("#3B5064")};
   Grid.SetColumnSpan(bg,2);rail.Children.Add(bg);
   rail.Children.Add(new Border{CornerRadius=new CornerRadius(3),Background=Brush(color)});
   Grid.SetColumn(rail,1);row.Children.Add(rail);
   var text=T(value,12,White,true);Grid.SetColumn(text,2);row.Children.Add(text);panel.Children.Add(row);
  }
  void Tiles(params (string value,string caption)[] items){
    var line=new UniformGrid{Rows=1,Columns=items.Length,Margin=new Thickness(-2,1,-2,2)};
    foreach(var (value,caption) in items){
      var stack=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
      var n=T(value,15,"#F4F9FF",true);n.TextAlignment=TextAlignment.Center;
      var c=T(caption,11,"#ADC6DA");c.TextAlignment=TextAlignment.Center;
      stack.Children.Add(n);stack.Children.Add(c);
      line.Children.Add(new Border{Child=stack,Margin=new Thickness(2,0,2,0),CornerRadius=new CornerRadius(7),Height=46,Background=Brush("#263B4F")});
    }
    panel.Children.Add(line);
  }
  var stamp=N("at") is double ms&&ms>0&&ms<253402300799000?DateTimeOffset.FromUnixTimeMilliseconds((long)ms).ToLocalTime().ToString("MM/dd HH:mm"):"";
  Pair("CODEX   /   剩余额度",stamp==""?"暂无快照":"快照 "+stamp,Muted,true);
  bool any=false;
  if(Has("windows",out var windows)&&windows.ValueKind==JsonValueKind.Array){
    foreach(var w in windows.EnumerateArray().OrderByDescending(x=>x.GetProperty("minutes").GetDouble()).Take(2)){
      var minutes=w.GetProperty("minutes").GetDouble();
      var left=Math.Clamp(w.GetProperty("left").GetDouble(),0,100);
      string time=ClockLeft((long)w.GetProperty("reset").GetDouble(),now.ToUnixTimeSeconds());
      string key=minutes==10080?"每周口粮":minutes==300?"5 小时口粮":minutes>0?$"{minutes/60:0.#} 小时":"可用额度";
      bool expired=time=="待刷新";
      Bar(key,expired?null:left/100,expired?"等待新快照":$"{left:0.#}%"+(time!=""?" · "+time:""),left<=10?"#FF8C91":"#FFCE75");
      any=true;
    }
  }
  if(!any)Pair("额度",matched?"暂无用量记录":"等待当前会话",Muted);
  Rule();
  var model=T(ModelName(S("model"),S("effort")),13,Mint,true);
  model.Height=22;panel.Children.Add(model);
  Pair("工作区",S("workspace") is {Length:>0} workspace?workspace:"—");
  var used=N("used");var cap=N("capacity");
  Bar("上下文",cap>0&&used>=0?used/cap:null,NiceCount(used)+" / "+NiceCount(cap),"#B8A1FF");
  var rate=N("rate");var first=N("firstMs");var inputs=N("input");var cached=N("cached");
  Tiles((rate>=0?$"{rate:0.#}":"—","整轮 T/s"),(first>=0?$"{first/1000:0.##} 秒":"—","首字延迟"),(NiceCount(N("steps")),"模型步数"));
  Tiles((inputs>0&&cached>=0&&cached<=inputs?$"{100*cached/inputs:0.#}%":"—","缓存命中"),(NiceCount(cached),"已缓存 Token"));
  Rule();
  Pair("代理",activity,Mint);
  var calls=N("calls");string summary=calls==null?"—":$"{calls:0}/{opt.Day} · 约 {NiceCount(N("tokens"))} T";
  if(opt.Silent)summary="静音  "+summary;
  else if(!opt.Ai)summary="关闭  "+summary;
  Pair("今日吐槽",summary);
  return new Border{Width=266,Padding=new Thickness(12,9,12,10),Background=Brush("#172538"),
    BorderBrush=Brush("#59768C"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(14),
    UseLayoutRounding=true,SnapsToDevicePixels=true,Child=panel};
 }
 static Rect CardPosition(Rect box,Rect anchor,double width,double height,double gap){
   double top=anchor.Top-gap-height,bottom=anchor.Bottom+gap;
   double x=anchor.X+(anchor.Width-width)*.5,y=top;
   if(y<box.Top){
    if(bottom+height<=box.Bottom)y=bottom;
    else{
      y=anchor.Y+(anchor.Height-height)*.5;
      x=anchor.Left-box.Left>=box.Right-anchor.Right?anchor.Left-gap-width:anchor.Right+gap;
    }
   }
   return new Rect(Math.Clamp(x,box.X,Math.Max(box.X,box.Right-width)),Math.Clamp(y,box.Y,Math.Max(box.Y,box.Bottom-height)),width,height);
 }
 void OpenHud(bool manual,bool test=false){
   if(!IsVisible||drag||pressed||menu!=null||settings!=null)return;
   HideBubble();hoverAt=0;showingHud=true;showManual=manual;
   hudTicket++;hudNext=0;nextPoll=0;manualUntil=manual?Now+8000:0;
   hudPainted="";
   if(hudWindow==null){
     var popup=hudWindow=new Window{
       Title="小肥龙 · 状态",WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,
       ShowActivated=false,ShowInTaskbar=false,Focusable=false,IsHitTestVisible=false,AllowsTransparency=true,
       Background=null,Topmost=false,Owner=this,WindowStartupLocation=WindowStartupLocation.Manual
     };
     if(test)popup.Opacity=.01;
     var hwnd=new WindowInteropHelper(popup).EnsureHandle();
     CodexFocus.SetWindowLongW(hwnd,-20,CodexFocus.GetWindowLongW(hwnd,-20)|0x08000000|0x80|0x20);
   }
   RefreshHud();
 }
 void CloseHud(){
   showingHud=showManual=false;hoverAt=0;
   if(hudWindow?.IsVisible==true)hudWindow.Hide();
 }
 void RefreshHud(){
  if(!showingHud||hudWindow==null)return;
  if((showManual&&Now>=manualUntil)||(!showManual&&!body.IsMouseOver)||drag||pressed||menu!=null||settings!=null){
    CloseHud();return;
  }
  if(Now<hudNext)return;
  hudNext=Now+200;
  var pet=CodexFocus.Bounds(handle);
  if(pet.IsEmpty){CloseHud();return;}
  var now=DateTimeOffset.Now;
  var status=ActivityText();
  string paint=status+"|"+now.ToUnixTimeSeconds()/60+"|"+dpi+"|"+work.Size;
  if(hudPainted!=paint){
    var card=StatusCard(hudData,status,now);
    card.Measure(new Size(266,double.PositiveInfinity));
    var fit=Math.Min(1,Math.Min((work.Width/dpi-10)/266,(work.Height/dpi-54)/card.DesiredSize.Height));
    hudWindow.Width=Math.Ceiling(266*fit);hudWindow.Height=Math.Ceiling(card.DesiredSize.Height*fit);
    hudWindow.Content=new Viewbox{Stretch=Stretch.Uniform,Child=card};
    hudPainted=paint;
  }
  var safe=work;safe.Inflate(-4*dpi,-4*dpi);safe.Y+=38*dpi;safe.Height-=38*dpi;
  double side=size*dpi;
  var anchor=new Rect(pet.X+pet.Width/2+bodyShift.X*dpi-side/2,pet.Bottom-side,side,side);
  var rect=CardPosition(safe,anchor,hudWindow.Width*dpi,hudWindow.Height*dpi,9*dpi);
  if(!hudWindow.IsVisible||cardBounds!=rect){
    if(!hudWindow.IsVisible){hudWindow.Left=rect.X/dpi;hudWindow.Top=rect.Y/dpi;hudWindow.Show();}
    CodexFocus.SetWindowPos(new WindowInteropHelper(hudWindow).Handle,0,(int)Math.Round(rect.X),(int)Math.Round(rect.Y),
       (int)Math.Ceiling(rect.Width),(int)Math.Ceiling(rect.Height),0x14);
    cardBounds=rect;
  }
 }
}
