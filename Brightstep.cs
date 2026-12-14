using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Web.Script.Serialization;
using Microsoft.Win32;
using Path=System.IO.Path;

public class Lesson {
 public string title="", unit="", instructions="", url="", notes="";
 public string type="lesson",rubric="",work="",feedback="";
 public int? score=null;
 public int minutes=10;
 public bool done;
}
public class Course {
 public string title="";
 public List<Lesson> lessons=new List<Lesson>();
}
public class Library {
 public List<Course> courses=new List<Course>();
 public bool initialized;
 public int current, step;
}
partial class Brightstep:Window {
 static string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Brightstep");
 static string file=Path.Combine(folder,"library.json");
 static JavaScriptSerializer json=new JavaScriptSerializer(){MaxJsonLength=16000000};
 static string[] colors={"#D40074","#F26522","#8CBF26","#00AEEF","#7B2E9E"};
 const string ink="#14141B",paper="#FFFFFF",pink="#CF0878";
 Library db;
 StackPanel page;
 ScrollViewer scroll;
 Course course {get{return db.courses[db.current];}}
 Lesson lesson {get{return course.lessons[db.step];}}
 static Thickness Gap(double t){return new Thickness(0,t,0,0);}
 static TextBlock Label(Panel p,string s,double size=16,string color=ink,double gap=0){
 var x=new TextBlock{Text=s,FontSize=size,Foreground=Paint(color),TextWrapping=TextWrapping.Wrap,FontWeight=size>=28?FontWeights.Light:FontWeights.Normal,Margin=Gap(gap)};
 p.Children.Add(x);return x;}
 static StackPanel Box(Panel p,string color=null,int pad=0){
 var b=new StackPanel(); p.Children.Add(new Border{Child=b,Background=color==null?null:Paint(color),Padding=new Thickness(pad)});return b;}
 static WrapPanel Row(Panel p,int gap=14){
 var r=new WrapPanel{Margin=Gap(gap)};p.Children.Add(r);return r;}
 static Button Btn(Panel p,string s,Action click,string bg=ink,string fg="White",int size=16){
 var b=new Button{Content=new TextBlock{Text=s,TextWrapping=TextWrapping.Wrap},Padding=new Thickness(17,10,17,11),Margin=new Thickness(0,0,7,7),BorderThickness=new Thickness(0),Background=Paint(bg),Foreground=Paint(fg),FontSize=size,Cursor=System.Windows.Input.Cursors.Hand};
 if(night&&(bg==ink||bg==pink||bg=="White"))b.Foreground=Raw("#151625");
 StyleButton(b);b.Click+=(o,e)=>Safe(click);p.Children.Add(b);return b;}
 static void Safe(Action a){try{a();}catch(Exception e){MessageBox.Show(e.Message,"Brightstep");}}
 static TextBox Field(Panel p,string name,string value,int height=38){
 Label(p,name,14,"#555555",12);
 var x=new TextBox{Text=value,FontSize=16,Height=height,Padding=new Thickness(7),AcceptsReturn=height>40,TextWrapping=height>40?TextWrapping.Wrap:TextWrapping.NoWrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
 p.Children.Add(x);return x;}
 static T Clone<T>(T x){return json.Deserialize<T>(json.Serialize(x));}
 static bool Link(string s){Uri u;return Uri.TryCreate(s,UriKind.Absolute,out u)&&(u.Scheme=="https"||u.Scheme=="http")&&u.Host.Length>0;}
 static void Check(Course c){
 if(c==null||String.IsNullOrWhiteSpace(c.title)||c.lessons==null||c.lessons.Count==0)throw new Exception("Give your course a title and add at least one lesson.");
 foreach(var l in c.lessons){
 if(l==null||String.IsNullOrWhiteSpace(l.title)||l.minutes<1||l.minutes>1440)throw new Exception("Each lesson needs a title and 1–1440 minutes.");
 if(!Types.Contains(l.type)||l.score<0||l.score>100)throw new Exception("Use a supported type and a score from 0 to 100.");
 if(!String.IsNullOrWhiteSpace(l.url)&&!Link(l.url))throw new Exception("Use an http or https link for "+l.title);
 }}
 void Save(){WriteDisk(db);}
 bool dashboard;
  static Course Sample(){
 return new Course{title="Everyday algebra",lessons=new List<Lesson>{
 new Lesson{unit="Patterns",type="assignment",rubric="Show the equation and check your result.",title="Find the missing number",minutes=5,instructions="A box and 3 pencils make 11 pencils altogether. How many are in the box? Write one equation below.\n\nCheck your answer by adding 3 back. You should get 11.",url="https://www.khanacademy.org/math/algebra"},
 new Lesson{unit="Patterns",type="reading",title="Turn a pattern into a rule",instructions="Write the next two terms of 4, 7, 10, 13. Describe the change, then try writing term n as 3n + 1. Test it for n = 1 and n = 5."},
 new Lesson{unit="Equations",type="quiz",title="Undo two operations",instructions="Solve 2x + 3 = 15. Subtract 3 from both sides, then divide by 2. Substitute your answer to check it."},
 new Lesson{unit="Equations",type="project",title="Plan a bike rental",minutes=15,instructions="A bike costs $5 to unlock and $3 per hour. How long can you ride for $20? Write an equation and explain your answer to a friend."}}};}
 Brightstep(){
 Title="Brightstep";UseLayoutRounding=true;var area=SystemParameters.WorkArea;Width=Math.Min(1060,area.Width*.94);Height=Math.Min(830,area.Height*.94);MinWidth=390;MinHeight=365;Background=Paint(paper);FontFamily=new FontFamily("Segoe UI");WindowStartupLocation=WindowStartupLocation.CenterScreen;
 var dock=new DockPanel{Background=Paint(paper)};Content=surface=dock;var pref=Path.Combine(folder,"theme.txt");style=File.Exists(pref)?Math.Max(0,Array.IndexOf(names,File.ReadAllText(pref))):0;
 var stripe=new System.Windows.Controls.Primitives.UniformGrid{Rows=1,Height=7};
 ribbon=stripe;ApplyTheme();
 DockPanel.SetDock(stripe,Dock.Top);dock.Children.Add(stripe);
 page=new StackPanel{Margin=new Thickness(44,18,44,50),MaxWidth=1120};
 scroll=new ScrollViewer{Content=page,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};dock.Children.Add(scroll);
 dock.SizeChanged+=(o,e)=>Adapt(e.NewSize.Width);
 db=Load();
 if(!testing){
 var timer=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromSeconds(2)};
 timer.Tick+=(o,e)=>{if(dashboard)Safe(()=>{if(revision!=ReadDisk()){db=Load();if(browsing)LibraryView();else Home();}});};timer.Start();}
 Home();}
 void Adapt(double width){double margin=width<640?14:width<890?26:44;page.Margin=new Thickness(margin,16,margin,40);}
 static bool testing;
 void Start(string title){
 dashboard=browsing=false;page.Children.Clear();scroll.ScrollToTop();
 Label(page,"B R I G H T S T E P",12,"#555555",6);
 if(title!="today"){Label(page,title,48,ink,1);return;}
 var grid=new Grid{Height=100,ClipToBounds=true};page.Children.Add(grid);
 var word=Label(grid,"today",87,ink);if(style==0)word.FontFamily=new FontFamily("Segoe UI Light");
 word.Inlines.Add(new System.Windows.Documents.Run("."){Foreground=Paint(pink)});
 var stats=new StackPanel{HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Bottom,Margin=new Thickness(0,0,8,12)};
 grid.Children.Add(stats);word.FontSize=style==3?52:65;word.VerticalAlignment=VerticalAlignment.Center;word.TextWrapping=TextWrapping.NoWrap;
 if(db.courses.Count>0){
 Label(stats,"complete",11,"#555555");
 Label(stats,course.lessons.Count(x=>x.done)+" / "+course.lessons.Count,38,pink);}
 }
 void Home(){
 if(db.courses.Count==0){LibraryView();return;}
 Start("today");
 dashboard=true;var nav=Row(page,8);
 Btn(nav,"my courses",LibraryView,paper,ink,19);
 if(db.courses.Count<6)Btn(nav,"＋ new course",()=>Edit(null),paper,ink,19);
 if(db.courses.Count<6)Btn(nav,"↓ import / AI",Import,paper,ink,19);
 Theme(nav);
 var c=course;var l=lesson;
 if(c.lessons.All(a=>a.done))Label(page,"Course complete",24,pink);
 var hero=Box(page,pink,20);var tile=(Border)hero.Parent;
 if(style!=0){tile.Background=Finish("#007EAC","#004678");tile.CornerRadius=new CornerRadius(style==4?24:style==3||style==2?0:14);}
 var front=style==4?ink:style==3?"#80E9AA":"White";
 Label(hero,c.title+"   /   "+l.unit+"   /   "+l.type,17,front);
 Label(hero,l.title,38,front,5);
 var actions=Row(hero,19);
 Btn(actions,l.done?"review   →":"start   →   "+l.minutes+" min",()=>FocusView(), "White",ink,19);
 if(!l.done)Btn(actions,"mark done   ✓",()=>Toggle(l),ink);
 Btn(actions,"remind me",Schedule,aero?"#005B89":pink);
 var bar=Row(page,16);
 
 Btn(bar,"edit",()=>Edit(c),"#EFEFF2",ink);
 Btn(bar,"export",Export,"#EFEFF2",ink);
 var graded=c.lessons.Where(a=>a.score.HasValue).ToList();
 Label(bar,graded.Count==0?"   Scores   /   ungraded":"   Average   "+graded.Average(a=>a.score.Value).ToString("0.#")+"%   ·   "+graded.Count+" graded",16,"#555555",10);
 string unit=null;
 foreach(var item in c.lessons){
 var x=item;int i=c.lessons.IndexOf(x);
 if(unit!=x.unit||i==0){unit=x.unit;Label(page,String.IsNullOrEmpty(unit)?"Lessons":unit,23,ink,12);}
 var row=new DockPanel{Margin=Gap(4)};page.Children.Add(row);
 var mark=Btn(row,x.done?"✓":"○",()=>Toggle(x),x.done?"#50760B":"#F2F2F4",x.done?"White":ink,18);
 mark.ToolTip=x.done?"Reopen lesson":"Mark done";mark.Width=54;
 var score=Btn(row,x.score.HasValue?x.score+"%":"grade",()=>Grade(x),"#F2F2F4",ink);
 score.Width=92;DockPanel.SetDock(score,Dock.Right);
 var open=Btn(row,x.title+"     ·     "+x.type+"     ·     "+x.minutes+" min",()=>{db.step=i;Save();FocusView();},x==l?"#FCE2F0":"#F6F6F8",ink);
 open.HorizontalContentAlignment=HorizontalAlignment.Left;}
 }
 void Toggle(Lesson x){
 x.done=!x.done;
 if(!x.done)db.step=course.lessons.IndexOf(x);
 else if(x==lesson){int i=course.lessons.FindIndex(a=>!a.done);if(i>=0)db.step=i;}
 Save();Home();}
 void FocusView(){
 Start(lesson.title);var x=lesson;
 Btn(Row(page),"← today",Home);
 Label(page,course.title+"   /   "+x.unit+"    ·    "+x.minutes+" min",18,pink,12);
 Label(page,x.instructions,22,ink,16);
 if(Link(x.url))Btn(Row(page),"open "+new Uri(x.url).Host+"  ↗",()=>Process.Start(new ProcessStartInfo(new Uri(x.url).AbsoluteUri){UseShellExecute=true}),"#006C97").ToolTip=x.url;
 if(!String.IsNullOrWhiteSpace(x.rubric))Label(page,x.rubric,17,"#545454",14);
 var work=Field(page,x.type=="reading"?"Reading response":"Your work",x.work,110);
 work.TextChanged+=(o,e)=>{x.work=work.Text;Safe(Save);};
 if(x.score.HasValue||!String.IsNullOrEmpty(x.feedback))Label(page,(x.score.HasValue?x.score+"%   ":"")+x.feedback,18,pink,12);
 var notes=Field(page,"Notes & where to pick up  ·  saved on this device",x.notes,75);
 notes.TextChanged+=(o,e)=>{x.notes=notes.Text;Safe(Save);};
 var r=Row(page);Btn(r,x.done?"reopen lesson":"done   ✓",()=>Toggle(x),pink);Btn(r,"remind me",Schedule);Btn(r,"grade / feedback",()=>Grade(x));}
 static string[] Types={"lesson","reading","assignment","quiz","project","review"};
 void Grade(Lesson x){
 Start("assessment");Label(page,x.title,24);
 Label(page,x.rubric,18,pink,12);Label(page,x.work,18,ink,14);
 var score=Field(page,"Score out of 100 (blank for ungraded)",x.score.ToString());
 var feedback=Field(page,"Feedback",x.feedback,125);
 var row=Row(page);
 Btn(row,"save",()=>{int n=0;if(score.Text.Trim()!=""&&(!int.TryParse(score.Text,out n)||n<0||n>100))throw new Exception("Enter a whole number from 0 to 100.");
 x.score=score.Text.Trim()==""?(int?)null:n;x.feedback=feedback.Text;Save();Home();},pink);
 Btn(row,"cancel",Home);}
 static int style;
 static bool aero {get{return style==1;}}
 static bool night {get{return style==3||style==5;}}
 static string[] names={"Frutiger Metro","Frutiger Aero","Literary Chic","Digital Terminal","Aqua Lab · Technozen","Afterglow"};
 static string[] sheets={"#FFFFFF","#D6F3FF","#F4F0E7","#0B130F","#EFF4F7","#171631"};
 static string[] tones={"#CE006E","#006492","#984631","#80E9AA","#007BAE","#FFBC73"};
 static string[] typefaces={"Segoe UI","Segoe UI","Georgia","Consolas","Segoe UI","Segoe UI"};
 static string[] inks={"#14141B","#073A52","#302B25","#D6E9DD","#284B60","#FFF3E8"};
 static string[] panels={"#F4F4F6","#ECFAFF","#FFFDF8","#20362A","#FFFFFF","#302D51"};
 static Brush Raw(string c){return (Brush)new BrushConverter().ConvertFromString(c);}
 static Brush Paint(string c){
 if(c==paper)return Raw(sheets[style]);
 if(c==ink)return Raw(inks[style]);
 if(c==pink)return Raw(tones[style]);
 if(c=="#FCE2F0")return Raw(new[]{"#FCE2F0","#C2EAF3","#ECDCCA","#254C36","#D1F4FF","#4E3960"}[style]);
 if(c=="#F2F2F4"||c=="#EFEFF2"||c=="#F6F6F8"||c=="#F2F3F5")return Raw(panels[style]);
 if(night && (c=="#555555"||c=="#505B68"||c=="#545454"||c=="#606570"))return Raw(style==3?"#AFCEBC":"#CBC4E3");
 return Raw(c);}
 static Brush Finish(string a,string b){
 switch(style){
 case 1:var g=Glass("#19A4CA","#004570");
 g.GradientStops.Add(new GradientStop(Color.FromRgb(25,135,173),.45));
 g.GradientStops.Add(new GradientStop(Color.FromRgb(0,100,148),.46));return g;
 case 2:return Raw("#803F31");
 case 3:return Raw("#183727");

 case 4:var channel=Glass("#FFFFFF","#E0ECF3");channel.GradientStops.Add(new GradientStop(Colors.White,.64));return channel;
 case 5:return Glass("#50347C","#302645");
 default:return Raw(a);}}
 DockPanel surface;
 System.Windows.Controls.Primitives.UniformGrid ribbon;
 void ApplyTheme(){
 surface.Background=aero?(Brush)Glass("#B3E6FD","#E9FFCB"):style==5?Glass("#14142E","#342243"):Raw(sheets[style]);
 FontFamily=new FontFamily(typefaces[style]);
 TextOptions.SetTextFormattingMode(this,TextFormattingMode.Display);
 ribbon.Children.Clear();ribbon.Height=style==0?6:3;
 foreach(var c in style==0?colors:new[]{tones[style]})ribbon.Children.Add(new Border{Background=Raw(c)});}
 void Theme(Panel row){
 var choose=Btn(row,"theme   ▾",()=>{},"#EFEFF2",ink,16);
 var menu=new ContextMenu{PlacementTarget=choose,Placement=System.Windows.Controls.Primitives.PlacementMode.Bottom};
 for(int i=0;i<names.Length;i++){
 int n=i;
 var sample=new StackPanel{Orientation=Orientation.Horizontal,Background=Raw(sheets[n]),Width=237};
 sample.Children.Add(new Border{Width=9,Background=Raw(tones[n])});
 sample.Children.Add(new TextBlock{Text=names[n]+(n==style?"   ✓":""),FontSize=17,FontFamily=new FontFamily(typefaces[n]),Foreground=Raw(inks[n]),Padding=new Thickness(12,9,4,9)});
 var item=new MenuItem{Header=sample};
 item.Click+=(o,e)=>Switch(n);menu.Items.Add(item);}
 choose.Click+=(o,e)=>menu.IsOpen=true;}
 void Switch(int n){
 if(!testing)File.WriteAllText(Path.Combine(folder,"theme.txt"),names[n]);
 style=n;ApplyTheme();if(browsing)LibraryView();else Home();}
 static void StyleButton(Button b){
 var border=new FrameworkElementFactory(typeof(Border));
 border.SetBinding(Border.BackgroundProperty,new System.Windows.Data.Binding("Background"){RelativeSource=System.Windows.Data.RelativeSource.TemplatedParent});
 border.SetBinding(Border.PaddingProperty,new System.Windows.Data.Binding("Padding"){RelativeSource=System.Windows.Data.RelativeSource.TemplatedParent});
 border.SetValue(Border.CornerRadiusProperty,new CornerRadius(style==4?19:aero||style==5?10:0));
 if(style==4){
 border.SetValue(Border.BorderThicknessProperty,new Thickness(2));
 border.SetValue(Border.BorderBrushProperty,Raw("#B2CEDB"));
 border.Name="shell";}
 var content=new FrameworkElementFactory(typeof(ContentPresenter));
 content.SetBinding(FrameworkElement.HorizontalAlignmentProperty,new System.Windows.Data.Binding("HorizontalContentAlignment"){RelativeSource=System.Windows.Data.RelativeSource.TemplatedParent});
 border.AppendChild(content);
 var template=new ControlTemplate(typeof(Button)){VisualTree=border};
 if(style==4){
 foreach(var prop in new[]{UIElement.IsMouseOverProperty,UIElement.IsKeyboardFocusWithinProperty}){
 var trigger=new Trigger{Property=prop,Value=true};
 trigger.Setters.Add(new Setter(Border.BorderBrushProperty,Raw("#00B4F1"),"shell"));template.Triggers.Add(trigger);}} b.Template=template;
 b.MouseEnter+=(o,e)=>b.Opacity=.86;b.MouseLeave+=(o,e)=>b.Opacity=1;
 b.PreviewMouseDown+=(o,e)=>b.Opacity=.65;b.PreviewMouseUp+=(o,e)=>b.Opacity=.9;}
 bool browsing,managing;
 static LinearGradientBrush Glass(string top,string bottom){
 var b=new LinearGradientBrush();b.StartPoint=new Point(0,0);b.EndPoint=new Point(0.08,1);
 b.GradientStops.Add(new GradientStop(((SolidColorBrush)Paint(top)).Color,0));
 b.GradientStops.Add(new GradientStop(((SolidColorBrush)Paint(bottom)).Color,1));return b;}
 void Explain(){
 Start("AI guide");
 var r=Row(page);Btn(r,"← courses",LibraryView);
 var status=Label(page,"Give this guide to your assistant. Local agents can run bright.exe guide.",17,ink,14);
 Btn(r,"copy guide",()=>{Clipboard.SetText(Guide());status.Text="Guide copied  ✓";},pink);
 var text=Field(page,"Agent instructions",Guide(),380);text.IsReadOnly=true;}
 void LibraryView(){
 Start("my courses");dashboard=browsing=true;
 var count=db.courses.Count;
 var r=Row(page,12);
 if(count>0)Btn(r,"← today",Home);
 if(count>0)Btn(r,managing?"finish":"manage",()=>{managing=!managing;LibraryView();},"#EFEFF2",ink);Theme(r);Btn(r,"AI guide",Explain,"#E7F5FC","#07537E");
 if(count<6)Btn(r,"try demo",()=>Edit(null,Sample()),"#F2F3F5",ink);
 Label(page,count==0?"Choose how to start your first course.":count+" of 6 courses",18,"#505B68",18);
 var grid=new System.Windows.Controls.Primitives.UniformGrid{Columns=3,Margin=Gap(16)};
 page.Children.Add(grid);
 Action resize=()=>grid.Columns=page.ActualWidth<530?1:page.ActualWidth<794?2:3;
 page.SizeChanged-=ResizeCards;cards=grid;page.SizeChanged+=ResizeCards;resize();
 string[] light={"#028CC7","#D7157F","#659416","#874EC7","#D85B10","#008C88"};
 string[] dark={"#004E9C","#9D0057","#316907","#512398","#A33402","#005761"};
 for(int i=0;i<count;i++){
 int idx=i;var c=db.courses[i];int done=c.lessons.Count(l=>l.done);
 var slot=new StackPanel{Margin=new Thickness(0,0,12,16)};grid.Children.Add(slot);
 var tile=Btn(slot,"",()=>{if(c!=course){db.current=idx;db.step=Math.Max(0,c.lessons.FindIndex(l=>!l.done));Save();}Home();});
 tile.Background=Finish(light[i],dark[i]);tile.Margin=new Thickness();tile.HorizontalContentAlignment=HorizontalAlignment.Stretch;
 var body=new StackPanel{MinHeight=124};tile.Content=body;
 Label(body,done==c.lessons.Count?"COMPLETE  ✓":"COURSE   0"+(i+1),12,style==4?ink:style==3?"#80E9AA":"White",4);
 var name=Label(body,c.title,26,style==4?ink:style==3?"#80E9AA":"White",6);name.TextWrapping=TextWrapping.NoWrap;name.TextTrimming=TextTrimming.CharacterEllipsis;tile.ToolTip=c.title;
 Label(body,done+" / "+c.lessons.Count+" finished     →",15,style==4?ink:style==3?"#80E9AA":"White",14);
 var track=new Grid{Height=5,Background=Raw(style==4?"#B4D1DE":"#55FFFFFF"),Margin=Gap(10)};body.Children.Add(track);
 var fill=new Border{Background=style==4?Raw("#008DC7"):Brushes.White,HorizontalAlignment=HorizontalAlignment.Left};track.Children.Add(fill);
 track.SizeChanged+=(o,e)=>fill.Width=track.ActualWidth*done/c.lessons.Count;
 var tools=Row(slot,2);tools.Visibility=managing?Visibility.Visible:Visibility.Collapsed;
 Btn(tools,"remove",()=>{if(MessageBox.Show("Remove "+c.title+" and its notes? Export first to keep a copy.","Brightstep",MessageBoxButton.YesNo)==MessageBoxResult.Yes){db.courses.Remove(c);db.current=db.step=0;Save();LibraryView();}},paper,"#606570",14);}
 if(count<6){
 AddCard(grid,"create","Build a course by hand",()=>Edit(null),"#0087BD","#00539A");
 AddCard(grid,"import","Paste AI output or load JSON",Import,"#D81280","#9B0053");}
 }
 System.Windows.Controls.Primitives.UniformGrid cards;
 void ResizeCards(object o,SizeChangedEventArgs e){cards.Columns=e.NewSize.Width<530?1:e.NewSize.Width<794?2:3;}
 void AddCard(Panel grid,string title,string detail,Action action,string a,string b){
 var btn=Btn(grid,"",action);btn.Background=Finish(a,b);btn.Margin=new Thickness(0,0,12,16);btn.VerticalAlignment=VerticalAlignment.Top;
 btn.HorizontalContentAlignment=HorizontalAlignment.Stretch;
 var box=new StackPanel{MinHeight=124};btn.Content=box;
 Label(box,title+"  →",34,style==4?ink:style==3?"#80E9AA":"White",10);Label(box,detail,16,style==4?ink:style==3?"#80E9AA":"White",12);}
 void Edit(Course original,Course imported=null){
 var draft=imported??(original==null?new Course():Clone(original));
 if(draft.lessons.Count==0)draft.lessons.Add(new Lesson());
 int index=original==null?0:db.step;
 Action draw=null;
 draw=()=>{
 Start("course studio");
 var title=Field(page,"Course title",draft.title);
 title.TextChanged+=(o,e)=>draft.title=title.Text;
 var r=Row(page);
 Btn(r,"save course",()=>{Check(draft);if(original==null){RequireSlot(db);db.current=db.courses.Count;db.courses.Add(draft);}else db.courses[db.current]=draft;db.step=imported==null?index:Math.Max(0,draft.lessons.FindIndex(a=>!a.done));Save();Home();},pink);
 Btn(r,"cancel",Home,paper,ink);
 var select=new ComboBox{ItemsSource=draft.lessons.Select((a,i)=>(i+1)+"   "+a.title).ToList(),SelectedIndex=index,FontSize=17,Padding=new Thickness(6)};
 page.Children.Add(select);
 select.SelectionChanged+=(o,e)=>{if(select.SelectedIndex>=0){index=select.SelectedIndex;draw();}};
 var x=draft.lessons[index];
 var row=Row(page);
 Btn(row,"＋ lesson",()=>{index=draft.lessons.Count;draft.lessons.Add(new Lesson{unit=x.unit});draw();});
 if(index>0)Btn(row,"move up",()=>{draft.lessons.RemoveAt(index);draft.lessons.Insert(--index,x);draw();});
 if(draft.lessons.Count>1)Btn(row,"remove lesson",()=>{draft.lessons.RemoveAt(index);index=Math.Max(0,index-1);draw();},paper,ink);
 Label(page,"Activity type",14,ink,8);
 var kind=new ComboBox{ItemsSource=Types,SelectedItem=x.type,FontSize=17,Padding=new Thickness(5)};
 page.Children.Add(kind);kind.SelectionChanged+=(o,e)=>x.type=(string)kind.SelectedItem;
 var unit=Field(page,"Module",x.unit);unit.TextChanged+=(o,e)=>x.unit=unit.Text;
 var name=Field(page,"Lesson title",x.title);name.TextChanged+=(o,e)=>x.title=name.Text;
 var body=Field(page,"Offline instructions",x.instructions,95);body.TextChanged+=(o,e)=>x.instructions=body.Text;
 var rubric=Field(page,"Success criteria (optional)",x.rubric,66);rubric.TextChanged+=(o,e)=>x.rubric=rubric.Text;
 var url=Field(page,"Resource link (optional)",x.url);url.TextChanged+=(o,e)=>x.url=url.Text.Trim();
 var m=Field(page,"Minutes",x.minutes.ToString());m.TextChanged+=(o,e)=>int.TryParse(m.Text,out x.minutes);
 };draw();}
 const string prompt=@"Ask me for my topic, level, goal and time budget. Then design a self-study course as a single raw JSON object for Brightstep. Use this shape:
{""title"":""Course name"",""lessons"":[{""unit"":""Module name"",""type"":""assignment"",""rubric"":""What success looks like"",""title"":""One concrete task"",""minutes"":5,""instructions"":""A short offline explanation, exercise and self-check."",""url"":""""}]}
Choose type from lesson, reading, assignment, quiz, project or review. Use short, manageable lessons, start with an easy win and end with a project. Use only known relevant HTTPS links or leave url empty. No markdown.";
 void Import(){
 Start("bring a course");Btn(Row(page),"AI guide",Explain);
 Label(page,"Copy this prompt into ChatGPT, Dot or another assistant. Paste the JSON reply below, then review the lessons.",19);
 var r=Row(page);Btn(r,"copy AI prompt",()=>{Clipboard.SetText(prompt);MessageBox.Show("Prompt copied.");},pink);
 Btn(r,"← today",Home);
 var t=Field(page,"Course JSON","",240);
 var row=Row(page);
 Btn(row,"review   →",()=>{var raw=t.Text.Trim();if(raw.StartsWith("```")&&raw.EndsWith("```"))raw=raw.Substring(raw.IndexOf('\n')+1).TrimEnd('`').Trim();var c=json.Deserialize<Course>(raw);Check(c);Edit(null,c);},pink);
 Btn(row,"load file",()=>{var d=new OpenFileDialog{Filter="JSON|*.json"};if(d.ShowDialog()==true)t.Text=File.ReadAllText(d.FileName);});}
 void Export(){
 var d=new SaveFileDialog{Filter="JSON|*.json",FileName="course.json"};
 if(d.ShowDialog()!=true)return;
 var c=Clone(course);
 if(MessageBox.Show("Include notes, work, feedback, scores and progress?","Export",MessageBoxButton.YesNo)==MessageBoxResult.No)foreach(var l in c.lessons){l.notes=l.work=l.feedback="";l.score=null;l.done=false;}
 File.WriteAllText(d.FileName,json.Serialize(c));}
 static string Agent=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"FoulImp\agents\FoulImpAgent.exe");
 static string RunImp(string args){
 using(var p=Process.Start(new ProcessStartInfo(Agent,args){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true})){
 var task=p.StandardOutput.ReadToEndAsync();if(!p.WaitForExit(6000))throw new Exception("No response. Check Foul Imp before retrying.");return task.Result;}}
 void Schedule(){
 var x=lesson;
 Start("remind me");
 var name=Field(page,"Task",course.title+" — "+x.title);
 var date=Field(page,"Date (YYYY-MM-DD)",DateTime.Today.ToString("yyyy-MM-dd"));
 Label(page,"Enable add_task in Foul Imp’s AI agents settings to send a one-time task. You can also copy it into any calendar.",16,ink,15);
 var r=Row(page);
 Btn(r,"add to Foul Imp",()=>{
 DateTime day;if(!DateTime.TryParseExact(date.Text,"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out day))throw new Exception("Use YYYY-MM-DD.");
 if(!File.Exists(Agent))throw new Exception("Foul Imp helper unavailable. Use copy instead.");
 var status=json.Deserialize<Dictionary<string,object>>(RunImp("status"));
 if(!((object[])status["tools"]).Contains("add_task"))throw new Exception("Foul Imp has add_task disabled. Enable it or copy the task.");
 string title=name.Text.Replace('"','’').Replace('\\','/').Trim();
 if(title.Length==0)throw new Exception("Enter a title.");
 MessageBox.Show(RunImp("add_task --title \""+title+"\" --day "+date.Text+" --repeat Once"),"Foul Imp");},pink);
 Btn(r,"copy task",()=>{Clipboard.SetText(date.Text+"  "+name.Text);Home();});Btn(r,"cancel",Home,paper,ink);}
 [STAThread] static int Main(string[] args){
 try{
 if(args.Contains("--test")){
 testing=true;folder=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());file=Path.Combine(folder,"library.json");
 var w=new Brightstep();if(w.db.courses.Count!=0)return 4;w.db.courses.Add(Sample());w.Home();Check(Clone(w.course));bool rejected=false;try{Check(new Course{title="Test",lessons={new Lesson{title="Bad link",url="javascript:alert(1)"}}});}catch{rejected=true;}if(!rejected)return 3;w.Toggle(w.lesson);w.lesson.notes="saved";w.Save();var v=new Brightstep();
 if(!v.course.lessons[0].done||v.lesson.notes!="saved"||Link("file:///C:/"))return 2;
 v.Home();v.Grade(v.lesson);v.FocusView();v.LibraryView();v.Edit(v.course);v.Edit(null,Clone(v.course));v.Import();v.Schedule();v.db.step=0;v.lesson.done=false;v.Home();v.Explain();
 int width=args.Length>2?int.Parse(args[2]):1050;int height=args.Length>3?int.Parse(args[3]):760;
 style=args.Length>5?int.Parse(args[5]):0;v.ApplyTheme();v.Adapt(width);
 if(args.Contains("empty"))v.db.courses.Clear();
 if(args.Contains("six")){foreach(var name in new[]{"Visual design","World history","Spanish","Ecology","Creative writing"}){var extra=Sample();extra.title=name;v.db.courses.Add(extra);}}
 if(args.Contains("six"))v.LibraryView();else v.Home();
 ((UIElement)v.Content).Measure(new Size(width,height));((UIElement)v.Content).Arrange(new Rect(0,0,width,height));
 ((UIElement)v.Content).UpdateLayout();((UIElement)v.Content).Measure(new Size(width,height));((UIElement)v.Content).Arrange(new Rect(0,0,width,height));var bmp=new System.Windows.Media.Imaging.RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);bmp.Render(v.Content as Visual);
 var png=new System.Windows.Media.Imaging.PngBitmapEncoder();png.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bmp));using(var f=File.Create(args[1]))png.Save(f);
 File.Delete(file);File.Delete(file+".bak");Directory.Delete(folder);return 0;}
 using(var mutex=new System.Threading.Mutex(false,"Local\\BrightstepDesktop")){
 if(!mutex.WaitOne(0)){MessageBox.Show("Brightstep is already open.");return 0;}
 new Application().Run(new Brightstep());}return 0;
 }catch(Exception e){if(args.Contains("--test"))File.WriteAllText(args[1]+".log",e.ToString());else MessageBox.Show(e.Message,"Brightstep");return 1;}}
}


