using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.IO;

partial class Brightstep {
 static bool desk {get{return style==2||style==4;}}
 static bool aqua {get{return style==4;}}
 static bool calm;
 static bool motionTest; static bool motion {get{return !calm&&(motionTest||(!testing&&SystemParameters.ClientAreaAnimation));}}
 static DoubleAnimation Ease(double from,double to,int ms,int delay=0){
 return new DoubleAnimation(from,to,TimeSpan.FromMilliseconds(ms)){
 BeginTime=TimeSpan.FromMilliseconds(delay),EasingFunction=new CubicEase{EasingMode=EasingMode.EaseOut},FillBehavior=FillBehavior.Stop};}
 static void AquaSpring(Button b,ScaleTransform zoom){
 bool pressed=false;
 Action update=()=>{
 if(!motion)return;
 bool over=b.IsMouseOver||b.IsKeyboardFocusWithin;
 double target=pressed?.958:over?1.023:1;
 var tween=new DoubleAnimation(target,TimeSpan.FromMilliseconds(pressed?85:over?410:270)){
 EasingFunction=pressed?(IEasingFunction)new QuadraticEase{EasingMode=EasingMode.EaseOut}:
 new ElasticEase{Oscillations=1,Springiness=4.2,EasingMode=EasingMode.EaseOut}};
 zoom.BeginAnimation(ScaleTransform.ScaleXProperty,tween);
 zoom.BeginAnimation(ScaleTransform.ScaleYProperty,tween);};
 b.MouseEnter+=(o,e)=>update();b.MouseLeave+=(o,e)=>{pressed=false;update();};
 b.IsKeyboardFocusWithinChanged+=(o,e)=>{pressed=false;update();};
 b.PreviewMouseLeftButtonDown+=(o,e)=>{pressed=true;update();};
 b.PreviewMouseLeftButtonUp+=(o,e)=>{pressed=false;update();};
 b.PreviewKeyDown+=(o,e)=>{if(e.Key==System.Windows.Input.Key.Space&&!e.IsRepeat){pressed=true;update();}};
 b.PreviewKeyUp+=(o,e)=>{if(e.Key==System.Windows.Input.Key.Space){pressed=false;update();}};}
 static void Reveal(FrameworkElement e,int order=0){
 if(!motion)return;
 int delay=order*29;
 var movement=new TranslateTransform();e.RenderTransform=movement;
 e.Opacity=0;
 var fade=Ease(0,1,210,delay);fade.FillBehavior=FillBehavior.HoldEnd;
 e.BeginAnimation(UIElement.OpacityProperty,fade);
 bool horizontal=style==0||style==3;
 var slide=Ease(new double[]{22,13,8,-10,16,12,10}[style],0,style==3?150:aqua?445:340,delay);
 if(aqua)slide.EasingFunction=new BackEase{Amplitude=.65,EasingMode=EasingMode.EaseOut};
 movement.BeginAnimation(horizontal?TranslateTransform.XProperty:TranslateTransform.YProperty,slide);}
 static void Grow(FrameworkElement e,double percent){
 e.RenderTransformOrigin=new Point(0,.5);
 var t=new ScaleTransform(percent,1);e.RenderTransform=t;
 if(motion)t.BeginAnimation(ScaleTransform.ScaleXProperty,Ease(0,percent,550,80));}
 void Notice(string message){
 var note=new Border{Background=Raw(inks[style]),Padding=new Thickness(20,11,20,11),CornerRadius=new CornerRadius(9),IsHitTestVisible=false,
 VerticalAlignment=VerticalAlignment.Bottom,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(20,0,20,28)};
 note.Child=new TextBlock{Text=message,Foreground=Raw(sheets[style]),TextWrapping=TextWrapping.Wrap,FontSize=16};
 root.Children.Add(note);Reveal(note);
 var clock=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromMilliseconds(1550)};
 clock.Tick+=(o,e)=>{clock.Stop();if(!motion){root.Children.Remove(note);return;}
 var end=Ease(1,0,180);end.Completed+=(a,b)=>root.Children.Remove(note);note.BeginAnimation(OpacityProperty,end);};clock.Start();}
 static Brush DeskBg(){
 var g=Glass(aqua?"#EDF9FD":"#F7F4ED",aqua?"#DFF6EA":"#F1ECE2");
 g.EndPoint=new Point(1,.8);g.GradientStops.Add(new GradientStop(aqua?Color.FromRgb(216,240,248):Color.FromRgb(244,239,230),.68));return g;}
 static TextBlock Small(Panel p,string value,int gap=0){
 var t=Label(p,value,12,pink,gap);t.FontFamily=new FontFamily("Consolas");return t;}
 static void Wordmark(Panel p,int size){
 var t=Label(p,"Bright",size,ink);
 t.FontFamily=new FontFamily(aqua?"Segoe UI":"Georgia");
 t.Inlines.Add(new System.Windows.Documents.Run("step"){Foreground=Paint(pink),FontStyle=aqua?FontStyles.Normal:FontStyles.Italic,FontWeight=aqua?FontWeights.SemiBold:FontWeights.Normal});}
 void DeskTop(string title){
 var bar=new DockPanel();page.Children.Add(bar);
 if(title=="my courses"||title=="today"){
 var r=Row(bar,0);DockPanel.SetDock(r,Dock.Right);Theme(r);}
 var left=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};
 bar.Children.Add(left);
 Brand(left);
 page.Children.Add(new Border{Height=aqua?2:1,Background=aqua?(Brush)new LinearGradientBrush(Color.FromRgb(12,152,202),Color.FromRgb(127,198,128),0):Raw("#D9CCBA"),Margin=Gap(8)});
 if(title!="my courses")Label(page,title=="today"?"Today":title,36,ink,14);}
 void StartNext(){
 var next=lesson.done?(course.lessons.FirstOrDefault(z=>!z.done)??lesson):lesson;
 db.step=course.lessons.IndexOf(next);Save();FocusView();} bool compactList;
 void StudyDesk(int count){
 var intro=new DockPanel{Margin=Gap(15)};page.Children.Add(intro);
 var title=new StackPanel{VerticalAlignment=VerticalAlignment.Center};intro.Children.Add(title);
 var mark=new Viewbox{StretchDirection=StretchDirection.DownOnly,HorizontalAlignment=HorizontalAlignment.Left};
 var branding=new StackPanel();Label(branding,"My courses",39,ink);mark.Child=branding;title.Children.Add(mark);
 Label(title,count==0?"Choose a subject to begin.":course.title+"   ·   "+course.lessons.Count(x=>x.done)+" of "+course.lessons.Count+" complete",17,Muted,4);
 var actions=Row(title,14);
 if(count>0)Btn(actions,aqua?"Today":"Continue   →",Home,pink);
 if(count<6){Btn(actions,"＋ New course",()=>Edit(null),count==0?pink:"#EFEFF2",count==0?"White":ink);
 Btn(actions,"Import",Import,"#EFEFF2",ink);}
 Btn(actions,"AI guide",Explain,"#EFEFF2",ink);
 if(count==0)Btn(actions,"Try demo",()=>Edit(null,Sample()),"#EFEFF2",ink);
 var strip=new Border{Margin=new Thickness(0,18,0,20),Padding=new Thickness(17,12,17,13),CornerRadius=new CornerRadius(aqua?14:5),
 Background=aqua?Glass("#C9FFFFFF","#BFE2FAF7"):Raw("#FFFCF6"),BorderThickness=new Thickness(aqua?1:3,1,1,1),BorderBrush=Raw(aqua?"#8CD5E4":"#B87553")};
 page.Children.Add(strip);var inner=new StackPanel();strip.Child=inner;if(aqua)Frost(strip);
 if(count==0){Small(inner,"F I R S T   S T E P");Label(inner,"Start with one lesson, or paste a course from your AI assistant.",17,Muted,4);return;}
 var next=lesson.done?(course.lessons.FirstOrDefault(z=>!z.done)??lesson):lesson;
 Small(inner,next.done?"R E V I E W":"U P   N E X T");
 var link=Btn(inner,next.title+"    ·    "+next.minutes+" min    →",()=>{db.step=course.lessons.IndexOf(next);Save();FocusView();},"Transparent",ink,18);
 link.FontFamily=new FontFamily(typefaces[style]);link.HorizontalContentAlignment=HorizontalAlignment.Left;link.Margin=new Thickness();link.Padding=new Thickness(0,4,0,0);
 var nav=Row(page,0);Label(nav,aqua?count+" of 6 courses    ":"Your courses   ",aqua?18:25,ink,3);
 Btn(nav,compactList?"Grid":"List",()=>{compactList=!compactList;LibraryView();},"#EFEFF2",ink,14);
 Btn(nav,managing?"Finish":"Manage",()=>{managing=!managing;LibraryView();},"#EFEFF2",ink,14);
 if(count<6)Btn(nav,"Try demo",()=>Edit(null,Sample()),"#EFEFF2",ink,14);}
 void DeskCourse(Button tile,int i,Course c,int done){
 var next=c.lessons.FirstOrDefault(l=>!l.done);
 tile.Background=Raw(aqua?"#E7FFFFFF":"#FFFCF7");tile.Padding=new Thickness(17,12,17,16);
 var body=new StackPanel();tile.Content=body;
 var meta=new DockPanel();body.Children.Add(meta);Small(meta,"0"+(i+1)+"   /   "+(next==null?"COMPLETE":next.type.ToUpperInvariant()));
 var score=Small(meta,done+" / "+c.lessons.Count);score.HorizontalAlignment=HorizontalAlignment.Right;
 var name=Label(body,c.title,23,ink,8);
 name.FontFamily=new FontFamily(typefaces[style]);name.TextWrapping=TextWrapping.NoWrap;name.TextTrimming=TextTrimming.CharacterEllipsis;
 var sub=Label(body,next==null?"All activities complete":next.title,15,Muted,3);
 sub.TextWrapping=TextWrapping.NoWrap;sub.TextTrimming=TextTrimming.CharacterEllipsis;
 Progress(body,done,c.lessons.Count,aqua?"#079AB1":"#A34730",aqua?"#DAEEF3":"#EEE3D1");
 var slide=new TranslateTransform();body.RenderTransform=slide;tile.MouseEnter+=(o,e)=>{if(motion)slide.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(-3,TimeSpan.FromMilliseconds(165)));};tile.MouseLeave+=(o,e)=>slide.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(0,TimeSpan.FromMilliseconds(motion?140:0)));tile.ToolTip=c.title;System.Windows.Automation.AutomationProperties.SetName(tile,c.title);}
}



