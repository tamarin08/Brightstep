using System.Linq;using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Animation;
using System.Windows.Data;
partial class Brightstep {
 static Brush VerticalAlt(string a,string b){return new LinearGradientBrush(((SolidColorBrush)Solid(a)).Color,((SolidColorBrush)Solid(b)).Color,90);}
 static Brush Pane(bool cool,bool strong=false){
 var g=new LinearGradientBrush{EndPoint=new Point(cool?0:.14,1)};
 var stops=cool?new[]{"#DCFFFFFF","#83FFFFFF","#66E3F8FF","#B8FFFFFF"}:new[]{"#FCFFFFFF","#CCEBF9FF","#A9D9F0FA","#EBF6FFFF"};
 if(alternate&&!strong)return VerticalAlt(cool?"#EC245669":"#F82A5269",cool?"#D0113441":"#DE102F48");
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
 var round=new CornerRadius(channel?31:aqua?21:12);
 shade.SetValue(Border.CornerRadiusProperty,round);
 shade.SetValue(Border.BackgroundProperty,Raw(channel?"#0AFFFFFF":aqua?"#30F6FCFF":"#F6FCFF"));
 shade.SetValue(UIElement.EffectProperty,aqua?new DropShadowEffect{Color=Color.FromRgb(15,119,154),BlurRadius=channel?24:10,ShadowDepth=channel?8:3,Direction=270,Opacity=.32}:Cast(aqua,b.ToolTip==null&&((TextBlock)b.Content).Text.Length==0));
 if(channel){
 shade.SetValue(Border.BorderThicknessProperty,new Thickness(5));
 shade.SetValue(Border.BorderBrushProperty,Raw("#63FFFFFF"));
 shade.SetValue(UIElement.EffectProperty,new DropShadowEffect{Color=Color.FromRgb(20,64,77),BlurRadius=12,ShadowDepth=5,Direction=275,Opacity=.62});}
 layout.AppendChild(shade);
 shell.SetValue(Border.CornerRadiusProperty,round);
 shell.SetValue(Border.BorderBrushProperty,Raw(aqua?"#7094C6D2":"#3983A4"));
 layout.AppendChild(shell);
 var rim=new FrameworkElementFactory(typeof(Border));
 rim.SetValue(UIElement.IsHitTestVisibleProperty,false);
 rim.SetValue(FrameworkElement.MarginProperty,new Thickness(1));
 rim.SetValue(Border.CornerRadiusProperty,new CornerRadius(channel?30:aqua?20:11));
 rim.SetValue(Border.BorderThicknessProperty,new Thickness(1,2,1,1));
 rim.SetValue(Border.BorderBrushProperty,Vertical("#FFFFFFFF",aqua?"#BEFFFFFF":"#9DE4FAFF"));
 if(channel){
 var bevel=new LinearGradientBrush{StartPoint=new Point(0,0),EndPoint=new Point(.48,1)};
 string[] glints={"#FFFFFFFF","#30CEEDF4","#99FFFFFF","#1C74A9B4","#09FFFFFF","#B8F8FFFF","#55C2E4EA","#9FFFFFFF"};
 double[] offsets={0,.07,.16,.25,.69,.84,.93,1};
 for(int k=0;k<glints.Length;k++)bevel.GradientStops.Add(new GradientStop(((SolidColorBrush)Raw(glints[k])).Color,offsets[k]));
 rim.SetValue(Border.BorderBrushProperty,bevel);
 rim.SetValue(Border.BorderThicknessProperty,new Thickness(7,7,7,7));}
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
 edge.Background=aqua?Brushes.Transparent:Pane(false);edge.BorderThickness=new Thickness(1);edge.BorderBrush=Raw(aqua?"#9FFFFFFF":"#4E9FBE");
 edge.CornerRadius=new CornerRadius(aqua?18:13);
 var body=edge.Child;edge.Child=null;
 var layers=new Grid();
 layers.Children.Add(new Border{Background=Pane(aqua),CornerRadius=new CornerRadius(aqua?17:12),BorderBrush=Vertical("#FFFFFF","#40FFFFFF"),BorderThickness=new Thickness(1,2,1,1),Effect=Cast(aqua,true)});
 var inside=new Border{Child=body,Padding=edge.Padding};edge.Padding=new Thickness(0);
 layers.Children.Add(inside);edge.Child=layers;}
 static Brush mist;static bool mistDark;
 static Brush Mist(){
 if(mist!=null&&mistDark==alternate)return mist;mistDark=alternate;
 var group=new DrawingGroup();
 var area=new Rect(0,0,1120,960);
 using(var d=group.Open()){
 var sky=new LinearGradientBrush{StartPoint=new Point(.15,0),EndPoint=new Point(.72,1)};
 sky.GradientStops.Add(new GradientStop(Color.FromRgb(233,252,253),0));
 sky.GradientStops.Add(new GradientStop(Color.FromRgb(164,230,247),.36));
 sky.GradientStops.Add(new GradientStop(Color.FromRgb(217,248,250),.64));
 sky.GradientStops.Add(new GradientStop(Color.FromRgb(167,236,207),1));
 if(alternate){sky.GradientStops.Clear();sky.GradientStops.Add(new GradientStop(Color.FromRgb(9,32,53),0));sky.GradientStops.Add(new GradientStop(Color.FromRgb(12,69,79),.48));sky.GradientStops.Add(new GradientStop(Color.FromRgb(10,49,44),1));}d.DrawRectangle(sky,null,area);
 using(var stream=typeof(Brightstep).Assembly.GetManifestResourceStream("aqua.svg")){
 var svg=new System.Xml.XmlDocument();svg.Load(stream);
 foreach(System.Xml.XmlElement layer in svg.GetElementsByTagName("path")){
 var shape=Geometry.Parse(layer.GetAttribute("d")).Clone();
 var brush=Solid(layer.GetAttribute("fill")).Clone();
 brush.Opacity=Double.Parse(layer.GetAttribute("opacity"),System.Globalization.CultureInfo.InvariantCulture);
 if(layer.HasAttribute("transform")){
 var parts=layer.GetAttribute("transform").Split(new[]{'(',')',' '},StringSplitOptions.RemoveEmptyEntries);
 var matrix=Matrix.Identity;matrix.Rotate(Int32.Parse(parts[4]));matrix.Translate(Int32.Parse(parts[1]),Int32.Parse(parts[2]));
 shape.Transform=new MatrixTransform(matrix);}
 d.DrawGeometry(brush,null,shape);
 }}}
 mist=new DrawingBrush(group){ViewboxUnits=BrushMappingMode.Absolute,Viewbox=area,Stretch=Stretch.UniformToFill};mist.Freeze();return mist;}
 void Channel(Button tile,int i,Course c,int done){
 bool current=c==course;
 var next=c.lessons.FirstOrDefault(l=>!l.done);
 tile.Background=current?Vertical("#9800C2E9","#E0007DA5"):Vertical("#22FFFFFF","#23C0E4E9");tile.Padding=new Thickness(9,9,9,15);
 var dock=new StackPanel();tile.Content=dock;
 var pane=new Border{CornerRadius=new CornerRadius(21),BorderThickness=new Thickness(1,2,1,1),BorderBrush=Vertical("#809DC2CB","#EFFFFFFF"),Background=current?Vertical("#F2FFFFFF","#B0F3FFFF"):Vertical("#CCFFFFFF","#76FFFFFF"),Padding=new Thickness(12,12,12,9)};
 dock.Children.Add(pane);
 var inner=new StackPanel();pane.Child=inner;
 var face=new Grid{Width=82,Height=78,Margin=Gap(1)};
 inner.Children.Add(face);
 var tone=new[]{"#0084BE","#379723","#007BA5","#007C7C","#408E13","#126ECB"}[i];
 var light=new[]{"#59DEFD","#A4E958","#52DAF1","#49D4BE","#BAE84C","#65DBFF"}[i];
 face.Children.Add(new Border{Background=VerticalAlt(light,tone),CornerRadius=new CornerRadius(19),Effect=Cast(true,false),BorderBrush=Vertical("#FFFFFFFF","#7DFFFFFF"),BorderThickness=new Thickness(2)});
 var icon=Glyph(face,CourseIcon(c.title),42,"White");
 if(alternate)icon.Foreground=Brushes.White;icon.HorizontalAlignment=HorizontalAlignment.Center;icon.VerticalAlignment=VerticalAlignment.Center;
 icon.Effect=new DropShadowEffect{BlurRadius=2,ShadowDepth=2,Opacity=.38,Color=Color.FromRgb(0,76,65)};
 face.Children.Add(new Border{Background=Vertical("#B0FFFFFF","#0FFFFFFF"),CornerRadius=new CornerRadius(21,21,28,12),Height=32,Margin=new Thickness(3),VerticalAlignment=VerticalAlignment.Top});
 var name=Label(inner,c.title,20,ink,9);name.FontWeight=FontWeights.SemiBold;name.TextAlignment=TextAlignment.Center;
 var detail=Label(inner,next==null?"Complete  ✓":next.title,14,Muted,4);detail.TextAlignment=TextAlignment.Center;
 foreach(var label in new[]{name,detail}){label.TextWrapping=TextWrapping.NoWrap;label.TextTrimming=TextTrimming.CharacterEllipsis;}
 Progress(inner,done,c.lessons.Count,"#6DBB40","#C5DEDD");
 var bottom=Label(dock,current?(next==null?"Review":"Open course   →"):done+" of "+c.lessons.Count+" complete",15,current?"White":"#356474",4);
 if(alternate)bottom.Foreground=Paint(ink);bottom.FontWeight=FontWeights.SemiBold;bottom.TextAlignment=TextAlignment.Center;
 tile.ToolTip=c.title;System.Windows.Automation.AutomationProperties.SetName(tile,c.title);
 }
}

