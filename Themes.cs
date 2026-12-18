using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Linq;
using System.Windows.Media.Animation;

partial class Brightstep {
 static string[] metro={"#D40074","#007AB7","#568108","#773CB4","#BF4600","#007D77"};
 static string[] covers={"#743836","#235D59","#324C69","#674461","#74512F","#495637"};
 static string[] accents={"#077FBF","#19A789","#BD5F29","#9657B2","#CD4D79","#5078C7"};
 static string[] glyph={"\uE8EF","\uE790","\uE774","\uE8C1","\uE909","\uE768"};
 static string CourseIcon(string title){
 var sets=new[]{"math|algebra|geometry|calculus|statistics","art|design|draw|paint","history|geography|world","language|spanish|french|german|english","ecology|biology|nature|environment","film|cinema|video"};
 for(int i=0;i<sets.Length;i++)if(System.Text.RegularExpressions.Regex.IsMatch(title,@"\b("+sets[i]+@")\b",System.Text.RegularExpressions.RegexOptions.IgnoreCase))return glyph[i];
 return "\uE70F";}
 static int radius {get{return new[]{0,14,3,0,22,15,16}[style];}}
 static string Muted {get{return new[]{"#505364","#285B70","#735D48","#9ABDA8","#536C81","#C8BEDF","#E8E1D9"}[style];}}
 static TextBlock Glyph(Panel p,string s,int size,string col){
 var t=Label(p,s,size,col);t.FontFamily=new FontFamily("Segoe MDL2 Assets");t.FontWeight=FontWeights.Normal;return t;}
 static Brush Water(){
 var g=new LinearGradientBrush{StartPoint=new Point(.18,0),EndPoint=new Point(.74,1)};
 g.GradientStops.Add(new GradientStop(Color.FromRgb(123,207,250),0));
 g.GradientStops.Add(new GradientStop(Color.FromRgb(222,250,255),.34));
 g.GradientStops.Add(new GradientStop(Color.FromRgb(123,222,226),.72));
 g.GradientStops.Add(new GradientStop(Color.FromRgb(20,164,185),1));return g;}
 static Brush Vertical(string a,string b){var g=Glass(a,b);g.EndPoint=new Point(0,1);return g;} static Brush Crystal(bool primary){
 var g=Glass(primary?"#39B4DE":"#F7FFFFFF",primary?"#008DB7":"#D2ECFAFF");
 g.EndPoint=new Point(0,1);
 g.GradientStops.Add(new GradientStop(primary?Color.FromRgb(0,119,166):Color.FromArgb(217,232,248,255),.48));
 g.GradientStops.Add(new GradientStop(primary?Color.FromRgb(0,80,129):Color.FromArgb(195,201,232,248),.5));return g;}
 void GlassCard(Button tile,int i,string title,string detail,int done,int total,string symbol){
 tile.Background=Pane(false);
 tile.HorizontalContentAlignment=HorizontalAlignment.Stretch;
 tile.Padding=new Thickness(16,15,16,17);
 var stack=new StackPanel();tile.Content=stack;
 var top=new DockPanel();stack.Children.Add(top);
 var orb=new Grid{Width=46,Height=46};
 var hue=new[]{"#0087C8","#16A778","#DE6F16","#7358C0","#C64985","#1583A2"}[i];
 var gel=new RadialGradientBrush{GradientOrigin=new Point(.5,.86),Center=new Point(.5,.75),RadiusX=.6,RadiusY=.72};
 gel.GradientStops.Add(new GradientStop(Colors.White,-.5));gel.GradientStops.Add(new GradientStop(((SolidColorBrush)Raw(hue)).Color,.64));gel.GradientStops.Add(new GradientStop(Color.FromArgb(240,0,75,120),1));
 orb.Effect=Cast(false,false);orb.RenderTransformOrigin=new Point(.5,.5);var shine=new TranslateTransform();orb.RenderTransform=shine;tile.MouseEnter+=(o,e)=>{if(motion)shine.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(0,-4,TimeSpan.FromMilliseconds(210)){AutoReverse=true});};orb.Children.Add(new System.Windows.Shapes.Ellipse{Fill=gel,Stroke=Brushes.White,StrokeThickness=1});
 orb.Children.Add(new System.Windows.Shapes.Ellipse{Fill=Glass("#DFFFFFFF","#0AFFFFFF"),Height=18,Width=34,Margin=Gap(3),VerticalAlignment=VerticalAlignment.Top});
 var icon=Glyph(orb,symbol,22,"White");icon.HorizontalAlignment=HorizontalAlignment.Center;icon.VerticalAlignment=VerticalAlignment.Center;top.Children.Add(orb);
 var meta=Label(top,total==0?"":done==total?"Complete  ✓":done+" of "+total+" done",14,"#285973");
 meta.VerticalAlignment=VerticalAlignment.Center;meta.HorizontalAlignment=HorizontalAlignment.Right;
 var name=Label(stack,title,23,ink,10);name.FontWeight=FontWeights.SemiBold;
 var next=Label(stack,total>0&&done==total?"Review course  →":detail,15,"#285573",4);
 foreach(var text in new[]{name,next}){text.TextWrapping=TextWrapping.NoWrap;text.TextTrimming=TextTrimming.CharacterEllipsis;}
 if(total>0){
 var track=new Grid{Height=10,Margin=Gap(16)};
 stack.Children.Add(track);
 track.Children.Add(new Border{Background=Vertical("#85B2BE","#E0F6FA"),CornerRadius=new CornerRadius(5)});
 var fill=new Border{Background=Vertical("#BDF555","#368507"),HorizontalAlignment=HorizontalAlignment.Left,CornerRadius=new CornerRadius(5)};
 fill.HorizontalAlignment=HorizontalAlignment.Stretch;Grow(fill,(double)done/total);track.Children.Add(fill);}
 tile.ToolTip=title+"  ·  "+detail;System.Windows.Automation.AutomationProperties.SetName(tile,title+" "+detail);}
 ScaleTransform skyDisc;
 void ScaleSky(double width,double height){
 if(style!=5||skyDisc==null||width<=0||height<=0)return;
 double aspect=400*height/(230*width);
 skyDisc.ScaleX=Math.Min(1,aspect);
 skyDisc.ScaleY=Math.Min(1,1/aspect);}
 Brush Landscape(int i,bool backdrop){bool dusk=style==5;
 var group=new DrawingGroup();var rand=new Random(384+i);
 using(var d=group.Open()){
 var frame=new Rect(0,0,400,230);d.PushClip(new RectangleGeometry(frame));
 bool dawn=dusk&&alternate&&style==5;
 if(dusk){
 var sky=Glass(new[]{"#191435","#171E45","#291F48","#191934","#251938","#151F43"}[i%6],new[]{"#F68472","#A184E8","#ECA067","#CF638C","#E97751","#788CD9"}[i%6]);
 if(dawn){
 sky=(LinearGradientBrush)VerticalAlt(backdrop?"#D9D3F8":new[]{"#F6EDFF","#E9EDFF","#FFEDE8"}[i%3],"#F5A6A2");
 sky.GradientStops.Add(new GradientStop(Color.FromRgb(255,216,184),.57));}d.DrawRectangle(sky,null,frame);
 for(int j=0;j<93;j++) {double r=rand.NextDouble()*.9+.2;d.DrawEllipse(Solid("#ADFFF5D4"),null,new Point(rand.Next(400),rand.Next(175)),r,r);}
 if(backdrop){
 var sun=new Point(320,56);
 skyDisc=new ScaleTransform(1,1,sun.X,sun.Y);
 ScaleSky(surface.ActualWidth,surface.ActualHeight);
 d.PushTransform(skyDisc);
 d.DrawEllipse(new RadialGradientBrush(Color.FromArgb(140,255,162,112),Colors.Transparent),null,sun,82,82);
 if(dawn||i%2==0)d.DrawEllipse(VerticalAlt("#FFF9D1","#FF9751"),null,sun,23,23);
 else {var moon=new CombinedGeometry(GeometryCombineMode.Exclude,new EllipseGeometry(sun,24,24),new EllipseGeometry(new Point(sun.X+10,sun.Y-7),21,21));d.DrawGeometry(Solid(dawn?"#FFF9DB":"#FFDEBE"),null,moon);}
 d.Pop();}
 for(int j=0;j<4;j++){
 var mountain=new StreamGeometry();using(var path=mountain.Open()){
 path.BeginFigure(new Point(0,231),true,true);
 for(int n=0;n<=42;n++)path.LineTo(new Point(n*10,(backdrop?126:150)+j*(backdrop?25:18)+Math.Sin(n*.27+i+j*2)*14+rand.Next(8)),true,false);
 path.LineTo(new Point(420,231),true,false);}
 d.DrawGeometry(dawn?Solid(new[]{"#F4B4AC","#E8A5BF","#D29DC5","#B990BB"}[j]):Raw(new[]{"#70507D","#49376A","#30264C","#181831"}[j]),null,mountain);}
 }
 if(dusk&&!backdrop)d.DrawRectangle(new LinearGradientBrush(dawn?Color.FromArgb(186,255,249,245):Color.FromArgb(160,21,12,47),Colors.Transparent,0),null,frame);
 d.Pop();}
 var brush=new DrawingBrush(group){Stretch=Stretch.Fill};
 if(!backdrop)brush.Freeze();return brush;}
 Brush Backdrop(){
 if(alternate&&style==2)return VerticalAlt("#241F1C","#30241D");if(aqua)return Mist();if(desk)return DeskBg();if(aero)return Water();if(style==5)return Landscape(1,true);
 return Raw(sheets[style]);}
 static void Progress(Panel p,int done,int total,string col,string track){
 var grid=new Grid{Height=style==3?10:5,Margin=Gap(10)};p.Children.Add(grid);
 for(int k=0;k<(style==3?24:1);k++)grid.ColumnDefinitions.Add(new ColumnDefinition());
 for(int k=0;k<grid.ColumnDefinitions.Count;k++){
 double fraction=Math.Max(0,Math.Min(1,(double)done/total*grid.ColumnDefinitions.Count-k));
 var segment=new Grid{Background=alternate&&style==5?Solid("#E4CADB"):Raw(track),Margin=new Thickness(0,0,style==3?3:0,0)};
 Grid.SetColumn(segment,k);grid.Children.Add(segment);
 var bar=new Border{Background=Raw(col),RenderTransform=new ScaleTransform(fraction,1)};
 Grow(bar,fraction);segment.Children.Add(bar);}}
 void DrawCard(Button tile,int i,string title,string detail,int done,int total,string symbol){
 if(album){
 tile.Background=Vertical("#362C2927","#651B1818");tile.Padding=new Thickness(19,15,19,17);
 tile.HorizontalContentAlignment=HorizontalAlignment.Stretch;var row=new StackPanel();tile.Content=row;
 var heading=new DockPanel();row.Children.Add(heading);
 Label(heading,total==0?"+":(i+1).ToString("00"),15,pink);
 var status=Label(heading,total==0?"":done+" / "+total,14,Muted);status.HorizontalAlignment=HorizontalAlignment.Right;
 var titleText=Label(row,title,25,ink,5);titleText.FontFamily=new FontFamily("Georgia");
 var nextText=Label(row,detail,15,Muted,5);
 foreach(var text in new[]{titleText,nextText}){text.TextWrapping=TextWrapping.NoWrap;text.TextTrimming=TextTrimming.CharacterEllipsis;}
 if(total>0)Progress(row,done,total,"#FFCE7C","#48FFFFFF");
 tile.ToolTip=title+" · "+detail;System.Windows.Automation.AutomationProperties.SetName(tile,title);return;}
 if(aero){GlassCard(tile,i,title,detail,done,total,symbol);return;}bool add=total==0;bool light=style==4;
 string fg=light?ink:style==3?"#A8F4BD":style==2?"#FFF2CE":"White";
 if(alternate&&style==5)fg=ink;var content=new Grid();tile.Content=content;
 tile.Padding=new Thickness(0);tile.HorizontalContentAlignment=HorizontalAlignment.Stretch;
 tile.Background=style==0?Solid(metro[i]):style==2?Raw(covers[i]):style==3?Raw("#10231C"):style==4?Finish("",""):Landscape(i,false);
 var body=new StackPanel{Margin=new Thickness(style==2?32:19,17,19,18)};
 content.Children.Add(body);
 if(style==2){
 content.Children.Add(new Border{BorderBrush=Raw("#8FEED19C"),BorderThickness=new Thickness(1),Margin=new Thickness(16,7,7,7)});
 content.Children.Add(new Border{BorderBrush=Raw("#A3EED19C"),BorderThickness=new Thickness(1,0,1,0),Width=5,HorizontalAlignment=HorizontalAlignment.Left,Margin=new Thickness(6,0,0,0)});}
 var line=new Grid();body.Children.Add(line);
 var icon=Glyph(line,symbol,style==4?30:22,light?accents[i]:fg);
 icon.HorizontalAlignment=style==2?HorizontalAlignment.Center:HorizontalAlignment.Left;
 var index=Label(line,style==3?"[ "+(i+1).ToString("00")+" ]":style==2?"VOL.  "+new[]{"I","II","III","IV","V","VI"}[i]:style==0?(i+1).ToString("00"):add?"":done+" / "+total,style==0?24:13,fg);
 if(add)index.Text="";index.HorizontalAlignment=HorizontalAlignment.Right;
 if(style==2)index.HorizontalAlignment=HorizontalAlignment.Left;
 if(style==2)icon.HorizontalAlignment=HorizontalAlignment.Right;
 var name=Label(body,title,style==3?21:style==5?22:26,fg,style==3?7:13);
 name.TextTrimming=TextTrimming.CharacterEllipsis;name.TextWrapping=TextWrapping.NoWrap;
 if(style==2)name.FontStyle=FontStyles.Italic;
 if(style==2||light)name.TextAlignment=TextAlignment.Center;
 if(style==5){
 var disc=new System.Windows.Shapes.Path{Data=i%2==0?(Geometry)new EllipseGeometry(new Point(13,13),12,12):new CombinedGeometry(GeometryCombineMode.Exclude,new EllipseGeometry(new Point(13,13),12,12),new EllipseGeometry(new Point(19,9),11,11)),Width=26,Height=26,HorizontalAlignment=HorizontalAlignment.Center,Fill=VerticalAlt(alternate?"#FFFFEF":"#FFF6CC",alternate?"#FFAD54":"#FF9476")};
 line.Children.Add(disc);
 }
 if(style==5||aero)name.FontWeight=FontWeights.SemiBold;
 if(style==4)name.FontWeight=FontWeights.Normal;
 if(alternate&&style==0){name.Foreground=Brushes.White;index.Foreground=Brushes.White;}var foot=Label(body,detail,14,fg,style==3?6:25);
 if(alternate&&style==0)foot.Foreground=Brushes.White;foot.TextWrapping=TextWrapping.NoWrap;foot.TextTrimming=TextTrimming.CharacterEllipsis;
 if(style==2||light)foot.TextAlignment=TextAlignment.Center;
 if(aero||style==5){
 var b=new Border{Background=style==5&&alternate?Solid("#EDFFF8F4"):Raw(aero?"#CE003E54":"#D51E1635"),CornerRadius=new CornerRadius(6),Margin=new Thickness(-7,19,-7,-7),Padding=new Thickness(8,5,8,8)};
 var inner=new StackPanel();body.Children.Remove(foot);body.Children.Add(b);b.Child=inner;inner.Children.Add(foot);foot.Margin=new Thickness();body=inner;}
 if(!add)Progress(body,done,total,light?accents[i]:style==3?"#78EFA4":style==2?"#F0CA86":style==5?(alternate?tones[5]:"#FFBD78"):"#FFFFFF",light?"#DBE6EA":"#47FFFFFF");
 else body.Children.Add(new Border{Height=15});
 tile.ToolTip=title+"  ·  "+detail;
 System.Windows.Automation.AutomationProperties.SetName(tile,title+" "+detail);}

 static readonly Geometry runner=LoadRunner();
 static Geometry LoadRunner(){
 using(var source=typeof(Brightstep).Assembly.GetManifestResourceStream("brightstep.svg")){
 var svg=new System.Xml.XmlDocument();svg.Load(source);
 var g=Geometry.Parse(svg.GetElementsByTagName("path")[0].Attributes["d"].Value);g.Freeze();return g;}}
 void Brand(Panel parent){
 var row=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};
 parent.Children.Add(new Viewbox{Child=row,StretchDirection=StretchDirection.DownOnly,HorizontalAlignment=HorizontalAlignment.Left,Height=36});
 Brush fill=Raw(new[]{"#D40074","#007DB3","#A34428","#80EDAB","#009DC4","#FFB45F","#FFCE7C"}[style]);
 if(alternate||album)fill=Paint(pink);
 else if(style==1)fill=Vertical("#00ABE4","#004875");
 else if(aqua)fill=Vertical("#008FC3","#289D67");
 else if(style==5)fill=Vertical("#FFD476","#FF8398");
 row.Children.Add(new System.Windows.Shapes.Path{Data=runner,Stretch=Stretch.Uniform,Width=30,Height=33,Fill=fill,Margin=new Thickness(0,0,9,0)});
 var word=new StackPanel{VerticalAlignment=VerticalAlignment.Center};row.Children.Add(word);
 if(desk)Wordmark(word,22);
 else Label(word,"Brightstep",21,ink).FontWeight=FontWeights.SemiBold;}
 void Masthead(string title){
 bool library=title=="my courses",home=title=="today";
 var line=new DockPanel{Margin=Gap(3)};page.Children.Add(line);
 if(library||home){
 Navigation(line);}
 Brand(line);
 if(library||home){
 string label=home?new[]{"today","Today","Today’s study","~/today","Today","Today","Today"}[style]:new[]{"my courses","My courses","My library","~/courses","Course channels","My courses","My library"}[style];
 var h=Label(page,label,style==0?57:style==3?34:40,ink);
 if(style==2)h.FontStyle=FontStyles.Italic;
 if(style==2||style==4)h.TextAlignment=TextAlignment.Center;
 if(style==0)h.Inlines.Add(new System.Windows.Documents.Run("."){Foreground=Paint(pink)});
 if(style==3)h.Inlines.Add(new System.Windows.Documents.Run(" ▌"){Foreground=Raw("#E6BF77")});
 }else Label(page,title,style==3?30:36,ink,9);
 if(style==2||style==3)page.Children.Add(new Border{Height=1,Background=Raw(style==2?"#C8AD79":"#427057"),Margin=Gap(10)});}
 void LibraryHeader(int count){
 var r=Row(page,15);
 if(style==4||style==2)r.HorizontalAlignment=HorizontalAlignment.Center;
 if(count>0)Btn(r,"Resume  →",Home,pink);
 if(count>0)Btn(r,managing?"Finish":"Manage",()=>{managing=!managing;LibraryView();},"#EFEFF2",ink);
 Btn(r,"AI guide",Explain,"#EFEFF2",ink);
 if(count<6)Btn(r,"Try demo",()=>Edit(null,Sample()),"#EFEFF2",ink);
 var caption=Label(page,count==0?"Start your first course":style==3?"LIST   "+count+"/6   ·   SELECT A COURSE":count+" of 6 courses",16,Muted,9);
 if(style==2||style==4)caption.TextAlignment=TextAlignment.Center;}
 void Feature(){
 var x=lesson;var c=course;
 var panel=Box(page,null,19);var edge=(Border)panel.Parent;
 edge.Margin=Gap(9);edge.CornerRadius=new CornerRadius(radius);
 edge.Background=album?Raw("#60242120"):aero?Glass("#F9FFFFFF","#D9ECFAFF"):style==0?Solid(metro[db.current%6]):style==2?Raw("#FFFCF7"):style==3?Raw("#132A20"):style==4?Finish("",""):Landscape(db.current,false);
 if(style==5){panel.Background=alternate?Solid("#BCFFF8F3"):Raw("#D6221838");panel.Margin=new Thickness(-9);var inside=Box(panel,null,12);panel=inside;}
 if(desk){edge.BorderBrush=Raw(aqua?"#78C9E5":"#A34830");edge.BorderThickness=new Thickness(aqua?1:3,1,1,1);}if(aqua||aero)Frost(edge);string fg=alternate?ink:desk||aero?ink:style==3?"#9AF5BB":"White";
 int done=c.lessons.Count(a=>a.done);
 Label(panel,c.title+"    /    "+done+" of "+c.lessons.Count+" complete",16,fg);
 Label(panel,x.title,style==3?27:32,fg,7);
 Label(panel,x.type+"    ·    "+x.minutes+" min"+(String.IsNullOrWhiteSpace(x.unit)?"":"    ·    "+x.unit),15,fg,3);
 var r=Row(panel,16);
 string actionColor=new[]{"#22152D","#075983","#4B251E","#204936","#315872","#4B3566","#35FFFFFF"}[style];
 Btn(r,x.done?"Review  →":"Start  →",FocusView,desk||aero?pink:"White",desk||aero?"White":ink,17);
 if(!x.done)Btn(r,"Mark done",()=>Toggle(x),desk?"#EFEFF2":actionColor,desk||aero?ink:"White");
 Btn(r,"Remind me",Schedule,desk?"#EFEFF2":actionColor,desk||aero?ink:"White");
 Progress(panel,done,c.lessons.Count,style==2?"#A34830":style==4||aero?"#068CBA":style==3?"#80E9AA":style==5&&alternate?tones[5]:"#FFFFFF",desk||aero?"#C4DDE8":"#55FFFFFF");}
 void TerminalRow(Button tile,int i,Course c,int done){
 var wrap=new DockPanel{Margin=new Thickness(12,4,12,4)};tile.Content=wrap;
 var code=Label(wrap,(i+1).ToString("00")+"  ",17,"#E6BF77");code.VerticalAlignment=VerticalAlignment.Center;
 var stat=Label(wrap,done+"/"+c.lessons.Count,16,"#91EAA6");DockPanel.SetDock(stat,Dock.Right);stat.VerticalAlignment=VerticalAlignment.Center;
 var body=new StackPanel{Margin=new Thickness(0,0,14,0)};wrap.Children.Add(body);
 Label(body,c.title,18,"#D6E9DD");Progress(body,done,c.lessons.Count,"#80E9AA","#294837");}
}





