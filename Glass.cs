using System.Linq;using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Animation;
using System.Windows.Data;
partial class Brightstep {
 static Brush Pane(bool cool,bool strong=false){
 var g=new LinearGradientBrush{EndPoint=new Point(.14,1)};
 var stops=cool?new[]{"#FAFFFFFF","#CFF9FFFF","#C3E4F6FD","#EDF6FEFF"}:new[]{"#FCFFFFFF","#CCEBF9FF","#A9D9F0FA","#EBF6FFFF"};
 if(strong)stops=new[]{"#FF50C6E4","#FF008ABC","#FF00689E","#FF028BBC"};
 double[] positions={0,cool?.34:.29,cool?.9:.59,1};
 for(int i=0;i<4;i++)g.GradientStops.Add(new GradientStop(((SolidColorBrush)Raw(stops[i])).Color,positions[i]));
 return g;}
 static DropShadowEffect Cast(bool soft,bool large){
 return new DropShadowEffect{Color=Color.FromRgb(3,67,100),Direction=soft?270:283,
 BlurRadius=large?(soft?22:14):7,ShadowDepth=large?(soft?6:5):2,Opacity=soft?.17:.31,RenderingBias=RenderingBias.Quality};}
 static FrameworkElementFactory OpticalFrame(FrameworkElementFactory shell,Button b){
 var layout=new FrameworkElementFactory(typeof(Grid));
 var shade=new FrameworkElementFactory(typeof(Border));
 bool channel=aqua&&b.Content is TextBlock&&((TextBlock)b.Content).Text.Length==0;
 var round=new CornerRadius(channel?24:aqua?18:12);
 shade.SetValue(Border.CornerRadiusProperty,round);
 shade.SetValue(Border.BackgroundProperty,Raw(frosted?"#18FFFFFF":"#F6FCFF"));
 shade.SetValue(UIElement.EffectProperty,Cast(aqua,b.ToolTip==null&&((TextBlock)b.Content).Text.Length==0));
 layout.AppendChild(shade);
 shell.SetValue(Border.CornerRadiusProperty,round);
 shell.SetValue(Border.BorderBrushProperty,Raw(frosted?"#E5FFFFFF":aqua?"#8BBDD1":"#3983A4"));
 layout.AppendChild(shell);
 var rim=new FrameworkElementFactory(typeof(Border));
 rim.SetValue(UIElement.IsHitTestVisibleProperty,false);
 rim.SetValue(FrameworkElement.MarginProperty,new Thickness(1));
 rim.SetValue(Border.CornerRadiusProperty,new CornerRadius(channel?23:aqua?17:11));
 rim.SetValue(Border.BorderThicknessProperty,new Thickness(1,2,1,1));
 rim.SetValue(Border.BorderBrushProperty,Vertical("#FFFFFFFF",aqua?"#5DD2EEF5":"#9DE4FAFF"));
 layout.AppendChild(rim);
 var halo=new FrameworkElementFactory(typeof(Border));halo.Name="halo";
 halo.SetValue(Border.CornerRadiusProperty,round);halo.SetValue(UIElement.IsHitTestVisibleProperty,false);
 halo.SetValue(Border.BorderThicknessProperty,new Thickness(2));halo.SetValue(Border.BorderBrushProperty,Raw(aqua?"#10B6EB":"#FFFFFF"));
 halo.SetValue(UIElement.OpacityProperty,0.0);halo.SetValue(UIElement.EffectProperty,new DropShadowEffect{Color=Color.FromRgb(0,169,239),ShadowDepth=0,Opacity=.8,BlurRadius=8});
 layout.AppendChild(halo);
 Action update=()=>{
 var target=b.Template.FindName("halo",b) as Border;if(target==null)return;
 double level=b.IsMouseOver||b.IsKeyboardFocusWithin?1:0;
 target.BeginAnimation(OpacityProperty,new DoubleAnimation(level,TimeSpan.FromMilliseconds(motion?140:0)));};
 b.MouseEnter+=(o,e)=>update();b.MouseLeave+=(o,e)=>update();b.IsKeyboardFocusWithinChanged+=(o,e)=>update();
 return layout;}
 static void Frost(Border edge){
 edge.Background=Pane(aqua);edge.BorderThickness=new Thickness(1);edge.BorderBrush=Raw(aqua?"#9ACADD":"#4E9FBE");
 edge.CornerRadius=new CornerRadius(aqua?18:13);
 var body=edge.Child;edge.Child=null;
 var layers=new Grid();
 layers.Children.Add(new Border{Background=Pane(aqua),CornerRadius=new CornerRadius(aqua?17:12),BorderBrush=Vertical("#FFFFFF","#40FFFFFF"),BorderThickness=new Thickness(1,2,1,1),Effect=Cast(aqua,true)});
 var inside=new Border{Child=body,Padding=edge.Padding};edge.Padding=new Thickness(0);
 layers.Children.Add(inside);edge.Child=layers;}
 static Brush Mist(){
 var g=new LinearGradientBrush{StartPoint=new Point(0,.15),EndPoint=new Point(.9,.87)};
 g.GradientStops.Add(new GradientStop(Color.FromRgb(245,252,255),0));g.GradientStops.Add(new GradientStop(Color.FromRgb(190,232,244),.38));
 g.GradientStops.Add(new GradientStop(Color.FromRgb(238,248,250),.63));g.GradientStops.Add(new GradientStop(Color.FromRgb(195,237,210),1));return g;}
 void Channel(Button tile,int i,Course c,int done){
 bool current=c==course;
 var next=c.lessons.FirstOrDefault(l=>!l.done);
 tile.Background=current?Vertical("#55E1FF","#0086AE"):Vertical("#FFFFFF","#C6D6DA");tile.Padding=new Thickness(7);
 var dock=new StackPanel();tile.Content=dock;
 var pane=new Border{CornerRadius=new CornerRadius(17),BorderThickness=new Thickness(1),BorderBrush=Raw("#FFFFFF"),Background=Vertical("#F2F6F8","#FFFFFF"),Padding=new Thickness(12,12,12,9)};
 dock.Children.Add(pane);
 var inner=new StackPanel();pane.Child=inner;
 var face=new Grid{Width=86,Height=76,Margin=Gap(1)};
 inner.Children.Add(face);
 var tone=new[]{"#0084BE","#379723","#007BA5","#007C7C","#408E13","#126ECB"}[i];
 var light=new[]{"#59DEFD","#A4E958","#52DAF1","#49D4BE","#BAE84C","#65DBFF"}[i];
 face.Children.Add(new Border{Background=Vertical(light,tone),CornerRadius=new CornerRadius(17),Effect=Cast(true,false),BorderBrush=Brushes.White,BorderThickness=new Thickness(2)});
 var icon=Glyph(face,CourseIcon(c.title),42,"White");
 icon.HorizontalAlignment=HorizontalAlignment.Center;icon.VerticalAlignment=VerticalAlignment.Center;
 icon.Effect=new DropShadowEffect{BlurRadius=2,ShadowDepth=2,Opacity=.38,Color=Color.FromRgb(0,76,65)};
 face.Children.Add(new Border{Background=Vertical("#8FFFFFFF","#08FFFFFF"),CornerRadius=new CornerRadius(15,15,28,7),Height=32,Margin=new Thickness(3),VerticalAlignment=VerticalAlignment.Top});
 var name=Label(inner,c.title,20,ink,9);name.FontWeight=FontWeights.SemiBold;name.TextAlignment=TextAlignment.Center;
 var detail=Label(inner,next==null?"Complete  ✓":next.title,14,Muted,4);detail.TextAlignment=TextAlignment.Center;
 foreach(var label in new[]{name,detail}){label.TextWrapping=TextWrapping.NoWrap;label.TextTrimming=TextTrimming.CharacterEllipsis;}
 Progress(inner,done,c.lessons.Count,"#6DBB40","#C5DEDD");
 var bottom=Label(dock,current?(next==null?"Review":"Open course   →"):done+" of "+c.lessons.Count+" complete",15,current?"White":"#356474",4);
 bottom.FontWeight=FontWeights.SemiBold;bottom.TextAlignment=TextAlignment.Center;
 tile.ToolTip=c.title;System.Windows.Automation.AutomationProperties.SetName(tile,c.title);
 }
}

