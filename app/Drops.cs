namespace Dragon;
internal sealed partial class Pet {
 readonly Drops drops=new(){IsHitTestVisible=false,VerticalAlignment=VerticalAlignment.Bottom,RenderTransformOrigin=new Point(.5,.99)};
 sealed class Drops:FrameworkElement {
   // Coordinates relative to the centre line, in thousandths of picture height.
   static readonly (Point a,Point b,double lenA,double lenB)[] lips={
    (new(-16,428),new(35,419),22,29),
    (new(-10,423),new(28,412),20,27),
    (new(9,421),new(50,404),21,27),
    (new(-22,434),new(32,433),19,25),
    (new(2,408),new(41,403),18,24),
    (new(-3,440),new(39,434),19,25),
    (new(14,418),new(57,412),18,24),
    (new(12,435),new(62,428),17,22),
    (new(5,481),new(55,474),14,18),
    (new(-27,427),new(11,418),17,22)
   };
   static readonly Pen rim=new(Brush("#A16698B8"),1.8);
   static readonly Brush water=new LinearGradientBrush{
     StartPoint=new(0,0),EndPoint=new(1,0),Opacity=.76,
     GradientStops=new GradientStopCollection{
       new(Color.FromRgb(172,224,238),0),new(Color.FromRgb(226,248,255),.39),new(Color.FromRgb(145,205,230),1)
     }
   };
   Spring ax,ay,bx,by;
   int kind=-1;
   double dxA,dyA,dxB,dyB;
   internal int Kind=>kind;
   internal double Lag=>kind<0?0:Math.Max(Math.Abs(dxA)+Math.Abs(dyA),Math.Abs(dxB)+Math.Abs(dyB))/1000;
   internal void Step(string key,bool low,double angle,double lift,double dt,bool still){
     int next=!low?-1:key switch{
       "gpt-onesie/aba-idle.png"=>0,"gpt-onesie/pat.png"=>9,
       "gpt-onesie/aba1.png"=>1,
       "gpt-onesie/aba2.png"=>2,
       "gpt-onesie/aba3.png"=>3,
       "gpt-onesie/aba4.png"=>4,
       "gpt-onesie/aba5.png"=>5,
       "gpt-onesie/aba6.png"=>6,
       "gpt-onesie/aba7.png"=>7,
       "gpt-onesie/aba8.png"=>8,_=>-1};
     if(next<0){if(kind>=0){kind=-1;InvalidateVisual();}return;}
     double tilt=Math.Sin(angle*Math.PI/180),x=.56*tilt,y=lift;
     if(kind<0||still){ax=bx=new Spring{x=x};ay=by=new Spring{x=y};}
     kind=next;
     for(double remain=dt;remain>0;){
       double h=Math.Min(1d/240,remain);remain-=h;
       ax.Step(x,19,.49,h);ay.Step(y,23,.52,h);
       bx.Step(x,15,.46,h);by.Step(y,18,.49,h);
     }
     var (_,_,a,b)=lips[kind];
     dxA=Math.Clamp((ax.x-x)*175+a*tilt,-.46*a,.46*a);
     dxB=Math.Clamp((bx.x-x)*225+b*tilt,-.46*b,.46*b);
     dyA=Math.Clamp((ay.x-y)*80,-.19*a,.24*a);
     dyB=Math.Clamp((by.x-y)*115,-.19*b,.24*b);
     InvalidateVisual();
   }
   protected override void OnRender(DrawingContext dc){
     if(kind<0||ActualHeight<=0)return;
     dc.PushTransform(new TranslateTransform(ActualWidth/2,0));
     dc.PushTransform(new ScaleTransform(ActualHeight/1000,ActualHeight/1000));
     var (a,b,lenA,lenB)=lips[kind];
     double r=kind is 8 or 9?.85:1;
     Strand(dc,a,dxA-1.3,lenA+dyA,.86*r);
     Strand(dc,b,dxB+1.3,lenB+dyB,r);
     dc.Pop();dc.Pop();
   }
   static void Strand(DrawingContext dc,Point p,double x,double y,double r){
     var shape=new StreamGeometry();
     Point P(double dx,double dy)=>new(p.X+dx,p.Y+dy);
     using(var c=shape.Open()){
       c.BeginFigure(P(-10*r,0),true,true);
       c.BezierTo(P(-4*r,-3.8*r),P(6*r,-3.2*r),P(10*r,0),true,true);
       c.BezierTo(P(8*r,y*.21),P(x+5*r,y*.33),P(x+5.3*r,y-5*r),true,true);
       c.BezierTo(P(x+5.3*r,y+1.9*r),P(x-5.3*r,y+1.9*r),P(x-5.3*r,y-5*r),true,true);
       c.BezierTo(P(x-5*r,y*.33),P(-7*r,y*.27),P(-10*r,0),true,true);
     }
     dc.DrawGeometry(water,rim,shape);
   }
 }
 void UpdateDrops(double dt)=>drops.Step(current,lowWeek,turn.Angle,
  slide.Y/Math.Max(1,size)+.56*(1-scale.ScaleY),dt,opt.Motion=="减少动效");
}
