using System.Windows.Controls.Primitives;
namespace Dragon;
internal sealed partial class Pet {
 Window? menu;
 Window? settings;
 static FontFamily FontUI=new("Microsoft YaHei UI");
 static readonly string[] outfitNames=Options.Names;
 static TextBlock Label(string t,int size=14,string color="#EEF4FA")=>new(){Text=t,FontFamily=FontUI,FontSize=size,Foreground=Brush(color),VerticalAlignment=VerticalAlignment.Center,TextWrapping=TextWrapping.Wrap};
 static Button Btn(string s,Action action,bool on=false){
  var b=new Button{Content=s,FontSize=13,FontFamily=FontUI,Padding=new Thickness(10,6,10,6),Margin=new Thickness(3),
   Background=Brush(on?"#89E9D3":"#293C51"),BorderBrush=Brush(on?"#ABEEDC":"#415970"),Foreground=Brush(on?"#122937":"#E3F0F9"),Cursor=Cursors.Hand};
  b.Click+=(o,e)=>action();return b;
 }
 void Settings(bool testing=false){
  if(settings!=null){settings.Activate();return;}
  var draft=opt.Copy();
  var w=settings=new Window{Title="GPT Chan 设置",Width=438,Height=690,MinWidth=365,MinHeight=330,
   ShowInTaskbar=false,Background=Brush("#152133"),FontFamily=FontUI,WindowStartupLocation=WindowStartupLocation.Manual,Topmost=true};
  w.Width=Math.Min(w.Width,work.Width/dpi-14);w.Height=Math.Min(w.Height,work.Height/dpi-16);
  w.Left=work.X/dpi+(work.Width/dpi-w.Width)/2;w.Top=work.Y/dpi+(work.Height/dpi-w.Height)/2;
  var layout=new DockPanel{Margin=new Thickness(17,12,17,14)};
  var tabs=new UniformGrid{Columns=4,Margin=new Thickness(0,0,0,12)};DockPanel.SetDock(tabs,Dock.Top);layout.Children.Add(tabs);
  var actions=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,12,0,0)};
  actions.Children.Add(Btn("取消",w.Close));actions.Children.Add(Btn("保存设置",()=>{opt=draft;Refresh();w.Close();},true));
  DockPanel.SetDock(actions,Dock.Bottom);layout.Children.Add(actions);
  var fields=new StackPanel();
  var scroll=new ScrollViewer{Content=fields,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
  layout.Children.Add(scroll);
  void Hint(string s){var l=Label(s,12,"#ABC1D3");l.Margin=new Thickness(4,6,5,9);fields.Children.Add(l);}
  void TitleText(string s){var l=Label(s,15,"#9AF1DA");l.FontWeight=FontWeights.SemiBold;l.Margin=new Thickness(4,8,4,7);fields.Children.Add(l);}
  void Row(string name,FrameworkElement input){
    var grid=new Grid{Margin=new Thickness(4,4,7,5),MinHeight=30};
    grid.ColumnDefinitions.Add(new ColumnDefinition());grid.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
    grid.Children.Add(Label(name,13));Grid.SetColumn(input,1);grid.Children.Add(input);fields.Children.Add(grid);
  }
  void Check(string n,bool init,Action<bool> save){
    var box=new CheckBox{IsChecked=init,VerticalAlignment=VerticalAlignment.Center,Cursor=Cursors.Hand};
    box.Click+=(s,e)=>save(box.IsChecked==true);Row(n,box);
  }
  void Pick(string n,string[] choices,int start,Action<int> save){
    var c=new ComboBox{ItemsSource=choices,SelectedIndex=Math.Max(start,0),MinWidth=144,VerticalContentAlignment=VerticalAlignment.Center,Padding=new Thickness(7,3,7,3),FontSize=13};
    c.SelectionChanged+=(s,e)=>save(c.SelectedIndex);Row(n,c);
  }
  void Number(string n,int init,int min,int max,Action<int> save){
    var box=new TextBox{Text=init.ToString(),Width=87,FontSize=14,Padding=new Thickness(6,3,6,3),Background=Brush("#203348"),Foreground=Brush("#EFF8FF"),CaretBrush=Brush("#FFFFFF"),BorderBrush=Brush("#486078")};
    box.TextChanged+=(s,e)=>{if(int.TryParse(box.Text,out int i))save(Math.Clamp(i,min,max));};
    box.LostFocus+=(s,e)=>{box.Text=(int.TryParse(box.Text,out int i)?Math.Clamp(i,min,max):init).ToString();};Row(n,box);
  }
  void Adjust(string n,int init,int lo,int hi,Action<int> save){
   var panel=new StackPanel{Orientation=Orientation.Horizontal};
   var scaleLabel=Label(init+"%",12,"#9FEBDA");scaleLabel.Width=42;
   var slider=new Slider{Style=(Style)Application.Current.FindResource("MintSlider"),Width=118,Minimum=lo,Maximum=hi,Value=init,TickFrequency=5,IsSnapToTickEnabled=true,VerticalAlignment=VerticalAlignment.Center};
   slider.ValueChanged+=(s,e)=>{save((int)slider.Value);scaleLabel.Text=(int)slider.Value+"%";};
   panel.Children.Add(scaleLabel);panel.Children.Add(slider);Row(n,panel);
  }
  void Page(int page){
   fields.Children.Clear();tabs.Children.Clear();scroll.ScrollToTop();
   string[] names={"宠物","AI","外观","关于"};
   for(int j=0;j<4;j++){int i=j;tabs.Children.Add(Btn(names[i],()=>Page(i),i==page));}
   if(page==0){
    TitleText("GPT Chan · 防御龙");
    Adjust("桌宠大小",draft.Size,55,160,i=>draft.Size=i);
    Adjust("气泡大小",draft.Bubble,65,140,i=>draft.Bubble=i);
    Hint("按住 Ctrl 滚动滚轮也能调整大小。拖动龙崽可以换位置。");
    Pick("动画",new[]{"流畅","减少动效"},draft.Motion=="流畅"?0:1,i=>draft.Motion=i==0?"流畅":"减少动效");
    Pick("话量",new[]{"安静","普通","话痨"},Array.IndexOf(new[]{"安静","普通","话痨"},draft.Talk),i=>draft.Talk=new[]{"安静","普通","话痨"}[i]);
    Check("跟着鼠标偏头",draft.Gaze,v=>draft.Gaze=v);
    Pick("服装",outfitNames,Array.IndexOf(Options.Keys,draft.Outfit),i=>draft.Outfit=Options.Keys[i]);
    Number("状态卡悬停延迟（毫秒）",draft.Hover,0,10000,i=>draft.Hover=i);
    Pick("护眼提醒",new[]{"关闭","每 20 分钟","每 30 分钟","每 60 分钟"},Array.IndexOf(new[]{0,20,30,60},draft.Rest),i=>draft.Rest=new[]{0,20,30,60}[i]);
    Check("不要说话",draft.Silent,v=>draft.Silent=v);
   }else if(page==1){
    Check("使用 AI 生成吐槽",draft.Ai,v=>draft.Ai=v);
    TitleText("Codex · ChatGPT 订阅");
    Pick("模型",new[]{"GPT-6.2 Sol","GPT-6.1 Sol"},draft.Model=="gpt-6.2-sol"?0:1,i=>draft.Model=i==0?"gpt-6.2-sol":"gpt-6.1-sol");
    Pick("推理",new[]{"低","中"},draft.Effort=="low"?0:1,i=>draft.Effort=i==0?"low":"medium");
    Pick("她能看到什么",new[]{"仅发言事件","再加上简短摘录"},draft.Excerpt?1:0,i=>draft.Excerpt=i==1);
    Number("AI 吐槽最短间隔（秒）",draft.IntervalSeconds,1,86400,i=>draft.IntervalSeconds=i);
    Number("每小时上限",draft.Hour,0,360,i=>draft.Hour=i);
    Number("每日上限",draft.Day,0,3000,i=>draft.Day=i);
    Number("每日 Token 预算（估算）",draft.Tokens,0,2000000,i=>draft.Tokens=i);
    Number("剩余额度暂停阈值（%）",draft.PausePercent,0,100,i=>draft.PausePercent=i);
    Hint("发言结束时按频率判断，跳过的消息不补发。摘录经简单脱敏后交给本机登录的 Codex CLI，消耗共享额度。阈值参考当前会话的用量快照。");
    Hint(reason!=""?reason:matched?"已匹配当前会话":"切回 Codex 后重新匹配会话。");
   }else if(page==2){
    TitleText("只在 Codex 里出现");
    Pick("气泡配色",new[]{"深色","浅色"},draft.Theme=="深色"?0:1,i=>draft.Theme=i==0?"深色":"浅色");
    Hint("选择一套衣服。只有降智龙崽有专属的盾牌、头盔和抱尾巴立绘。节日模式平时穿龙崽连体服，12 月 24 至 26 日换圣诞奇迹。");
    var cards=new UniformGrid{Columns=2};fields.Children.Add(cards);
    for(int j=1;j<Options.Keys.Length;j++){
     int idx=j;var panel=new StackPanel();
     var art=new Image{Source=new BitmapImage(new Uri(Program.Asset(Options.Keys[j]+"/idle.png"))),Height=108};
     RenderOptions.SetBitmapScalingMode(art,BitmapScalingMode.HighQuality);
     panel.Children.Add(art);
     panel.Children.Add(Label(outfitNames[j],13,draft.Outfit==Options.Keys[j]?"#122638":"#FFFFFF"));
     var c=Btn("",()=>{draft.Outfit=Options.Keys[idx];Page(2);},draft.Outfit==Options.Keys[j]);c.Content=panel;cards.Children.Add(c);
    }
   }else{
    TitleText("GPT Chan   0.1.0");
    Hint("摸头点帽子，戳脸点眼睛下方。连戳七下，再摸两次。她会在前台 Codex 窗口里出现，切到别的应用时留在 Codex 里。");
    Hint("没有长期记忆。仅在本机保存设置、时间和估算用量。当前窗口无法唯一匹配时不读取会话。关闭 AI 后，点击反馈仍可正常使用。");
    Hint("原设 ZipZipPipe。立绘来自 CrossPet / lokicorvus 及贡献者，含三张非商业二创，CC BY-NC-SA 4.0。交互参考 Hagemi Pet。本项目为非官方社区版。");
    Hint(Compatibility.Summary);fields.Children.Add(Btn("查看素材许可",()=>Process.Start(new ProcessStartInfo("explorer.exe","/select,\""+Program.Asset("CREDITS.md")+"\""){UseShellExecute=true})));
   }
  }
  Page(0);w.Content=layout;w.Closed+=(s,e)=>{settings=null;nextPoll=0;};
  if(testing)return;
  w.Deactivated+=(s,e)=>Dispatcher.BeginInvoke(new Action(()=>{if(w.IsVisible&&!CodexFocus.Own(CodexFocus.GetForegroundWindow()))w.Close();}));
  w.Show();w.Activate();
 }
}
