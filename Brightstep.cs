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

public class Lesson { public List<string> steps=new List<string>();
 public string title="", unit="", instructions="", url="", notes="";
 public string type="lesson",rubric="",work="",feedback="";
 public int? score=null;
 public int minutes=10;
 public bool done;
}
public class Course { public int resume; public string overview="";
 public string title="";
 public List<Lesson> lessons=new List<Lesson>();
}
public class Library {
 public List<Course> courses=new List<Course>();
 public string scratch=""; public bool initialized;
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
 if(style==2&&size<17)x.FontFamily=new FontFamily("Segoe UI");if(style==3||style==2||aqua||aero||size<32)x.FontWeight=FontWeights.Normal;if(style==3&&size>30)x.FontSize=30;if(aqua&&size>=22)x.FontWeight=FontWeights.SemiBold;p.Children.Add(x);return x;}
 static StackPanel Box(Panel p,string color=null,int pad=0){
 var b=new StackPanel(); p.Children.Add(new Border{Child=b,Background=color==null?null:Paint(color),Padding=new Thickness(pad)});return b;}
 static WrapPanel Row(Panel p,int gap=14){
 var r=new WrapPanel{Margin=Gap(gap)};p.Children.Add(r);return r;}
 static Button Btn(Panel p,string s,Action click,string bg=ink,string fg="White",int size=16){
 var b=new Button{Content=new TextBlock{Text=s,TextWrapping=TextWrapping.Wrap},Padding=new Thickness(17,10,17,11),Margin=new Thickness(0,0,7,7),BorderThickness=new Thickness(0),Background=Paint(bg),Foreground=Paint(fg),FontSize=size,Cursor=System.Windows.Input.Cursors.Hand};
 if(night&&(bg==ink||bg==pink||bg=="White"))b.Foreground=Raw("#151625");
 if(album){bool primary=bg==pink||bg==ink||bg=="White";b.Background=primary?Paint(pink):Paint(bg);b.Foreground=primary?Raw("#241A10"):Paint(ink);} if(aero){b.Background=Crystal(fg=="White");b.Foreground=fg=="White"?Brushes.White:Raw("#093D53");} if(desk){b.FontFamily=new FontFamily("Segoe UI");if(bg==pink)b.Background=Glass(aqua?"#169FBE":"#AB5035",aqua?"#007096":"#903A25");} if(aqua&&bg!="Transparent")b.Background=Pane(true,fg=="White");StyleButton(b);b.Click+=(o,e)=>Safe(click);p.Children.Add(b);return b;}
 static void Safe(Action a){try{a();}catch(Exception e){MessageBox.Show(e.Message,"Brightstep");}}
 static TextBox Field(Panel p,string name,string value,int height=38){
 Label(p,name,15,Muted,16);
 var x=new TextBox{Text=value,FontSize=16,Height=height,Padding=new Thickness(7),AcceptsReturn=height>40,TextWrapping=height>40?TextWrapping.Wrap:TextWrapping.NoWrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
 x.Background=Raw(night?panels[style]:"#FFFFFF");x.Foreground=Raw(inks[style]);x.CaretBrush=Raw(tones[style]);
 x.BorderBrush=Raw(night?"#867E94":"#93A8B6");x.Padding=new Thickness(9,5,9,5);
 x.BorderThickness=new Thickness(0);x.Background=Brushes.Transparent;
 var frame=new Border{Child=x,CornerRadius=new CornerRadius(radius*.65),Background=Raw(night?panels[style]:"#FFFFFF"),BorderBrush=Raw(night?"#786D92":style==2?"#BFA887":"#9CB6C6"),BorderThickness=new Thickness(1),Margin=Gap(6),Padding=new Thickness(2)};
 var line=frame.BorderBrush;x.GotKeyboardFocus+=(o,e)=>frame.BorderBrush=Paint(pink);x.LostKeyboardFocus+=(o,e)=>frame.BorderBrush=line;
 p.Children.Add(frame);return x;}
 static T Clone<T>(T x){return json.Deserialize<T>(json.Serialize(x));}
 static bool Link(string s){Uri u;return Uri.TryCreate(s,UriKind.Absolute,out u)&&(u.Scheme=="https"||u.Scheme=="http")&&u.Host.Length>0;}
 static void Check(Course c){
 if(c==null||String.IsNullOrWhiteSpace(c.title)||c.lessons==null||c.lessons.Count==0)throw new Exception("Give your course a title and add at least one lesson.");
 foreach(var l in c.lessons){
 if(l==null||String.IsNullOrWhiteSpace(l.title)||l.minutes<1||l.minutes>1440)throw new Exception("Each lesson needs a title and 1–1440 minutes.");
 if(!Types.Contains(l.type)||l.score<0||l.score>100)throw new Exception("Use a supported type and a score from 0 to 100.");
 if(!String.IsNullOrWhiteSpace(l.url)&&!Link(l.url))throw new Exception("Use an http or https link for "+l.title);
 }}
 void Save(){if(db.courses.Count>0)course.resume=db.step;WriteDisk(db);}
 bool dashboard;
  static Course Sample(){
 return new Course{title="Everyday algebra",overview="Build equations from everyday patterns. Bring a pencil and paper. Finish by planning a bike rental.",lessons=new List<Lesson>{
 new Lesson{unit="Patterns",type="assignment",rubric="Show the equation and check your result.",title="Find the missing number",minutes=5,instructions="A box and 3 pencils make 11 pencils altogether. How many are in the box? Write one equation below.\n\nCheck your answer by adding 3 back. You should get 11.",url="https://www.khanacademy.org/math/algebra"},
 new Lesson{unit="Patterns",type="reading",title="Turn a pattern into a rule",instructions="Write the next two terms of 4, 7, 10, 13. Describe the change, then try writing term n as 3n + 1. Test it for n = 1 and n = 5."},
 new Lesson{unit="Equations",type="quiz",title="Undo two operations",instructions="Solve 2x + 3 = 15. Subtract 3 from both sides, then divide by 2. Substitute your answer to check it."},
 new Lesson{unit="Equations",type="project",title="Plan a bike rental",minutes=15,instructions="A bike costs $5 to unlock and $3 per hour. How long can you ride for $20? Write an equation and explain your answer to a friend."}}};}
 Brightstep(){
 Title="Brightstep";UseLayoutRounding=true;var area=SystemParameters.WorkArea;Width=Math.Min(1060,area.Width*.94);Height=Math.Min(830,area.Height*.94);MinWidth=390;MinHeight=365;Background=Paint(paper);FontFamily=new FontFamily("Segoe UI");WindowStartupLocation=WindowStartupLocation.CenterScreen;
 var dock=new DockPanel{Background=Paint(paper)};surface=dock;root=new Grid();root.Children.Add(dock);Content=root;PreviewKeyDown+=KeyboardNavigationHandler;var pref=Path.Combine(folder,"theme.txt");style=File.Exists(pref)?ThemeIndex(File.ReadAllText(pref)):0;
 var stripe=new System.Windows.Controls.Primitives.UniformGrid{Rows=1,Height=7};
 ribbon=stripe;calm=File.Exists(Path.Combine(folder,"reduced-motion"));
 DockPanel.SetDock(stripe,Dock.Top);dock.Children.Add(stripe);
 page=new StackPanel{VerticalAlignment=VerticalAlignment.Top,Margin=new Thickness(44,18,44,50),MaxWidth=1120};
 scroll=new ScrollViewer{Content=page,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};dock.Children.Add(scroll);ApplyTheme();AlbumInit();
 dock.SizeChanged+=(o,e)=>Adapt(e.NewSize.Width);
 db=Load();
 if(!testing){
 var timer=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromSeconds(2)};
 timer.Tick+=(o,e)=>{if(dashboard&&shade==null)Safe(()=>{if(revision!=ReadDisk()){db=Load();if(browsing)LibraryView();else Home();}});};timer.Start();}
 Home();}
 void Adapt(double width){double margin=width<640?(album?24:14):width<890?26:44;page.Margin=new Thickness(margin,16,margin,40);}
 static bool testing;
 void Start(string title){
 studying=dashboard=browsing=false;page.Background=null;Adapt(surface.ActualWidth>0?surface.ActualWidth:Width);if(album)scroll.Background=Brushes.Transparent;else if(aero&&title!="my courses")scroll.Background=Raw("#CAEFF9FC");else if(aero)scroll.Background=Brushes.Transparent;page.Children.Clear();scroll.ScrollToTop();
 page.MaxWidth=title=="my courses"?1120:title=="today"?990:795;
 if(desk)DeskTop(title);else Masthead(title);Reveal(page);}
 void Home(){
 if(db.courses.Count==0){LibraryView();return;}
 Start("today");
 dashboard=true;var nav=Row(page,8);
 Btn(nav,"← Courses",LibraryView,"#EFEFF2",ink,16);
 Btn(nav,"Syllabus",Syllabus,"#EFEFF2",ink,16);
 Btn(nav,"Edit course",()=>Edit(course),"#EFEFF2",ink,16);
 Btn(nav,"Share & export",Export,"#EFEFF2",ink,16);

 var c=course;
 if(c.lessons.All(a=>a.done))Label(page,"Course complete",24,pink);
 Feature();
 var bar=Row(page,16);
 
 Label(bar,style==3?"ACTIVITIES":"Course outline",21,ink,2);
 var graded=c.lessons.Where(a=>a.score.HasValue).ToList();
 if(graded.Count>0)Label(bar,"    "+graded.Average(a=>a.score.Value).ToString("0.#")+"% average   ·   "+graded.Count+" graded",15,Muted,8);
 string unit=null;
 foreach(var item in c.lessons){
 var x=item;int i=c.lessons.IndexOf(x);
 if(unit!=x.unit||i==0){unit=x.unit;Label(page,String.IsNullOrEmpty(unit)?"Lessons":unit,23,ink,12);}
 var row=new DockPanel{Margin=Gap(4)};page.Children.Add(row);
 var mark=Btn(row,x.done?"✓":"○",()=>Toggle(x),x.done?"#50760B":"#F2F2F4",x.done?"White":ink,18);
 mark.ToolTip=x.done?"Reopen lesson":"Mark done";mark.Width=47;mark.Padding=new Thickness(7,11,7,11);
 var score=Btn(row,x.score.HasValue?x.score+"%":"grade",()=>Grade(x),"#F2F2F4",ink);
 score.Width=76;score.Padding=new Thickness(7,12,7,12);DockPanel.SetDock(score,Dock.Right);
 var open=Btn(row,x.title,()=>{db.step=i;Save();FocusView();},x==lesson?"#FCE2F0":"#F6F6F8",ink);
 open.HorizontalContentAlignment=HorizontalAlignment.Stretch;
 var info=new StackPanel();open.Content=info;Label(info,x.title,17,ink);Label(info,x.type+"   ·   "+x.minutes+" min",13,Muted,2);
 System.Windows.Automation.AutomationProperties.SetName(open,x.title);
 if(x==lesson)open.BorderBrush=Paint(pink);}
 }
 void Toggle(Lesson x){
 x.done=!x.done;
 if(!x.done)db.step=course.lessons.IndexOf(x);
 else if(x==lesson){int i=course.lessons.FindIndex(a=>!a.done);if(i>=0)db.step=i;}
 Save();Home();Notice(x.done?"✓   Activity complete":"Activity reopened");}
 void FocusView(){
 Start(lesson.title);studying=true;var x=lesson;
 Btn(Row(page),"← Today",Home,"#EFEFF2",ink).ToolTip="Return to outline   ·   Esc";
 Label(page,course.title+"   ·   "+x.type+"   ·   "+x.minutes+" min",18,pink,12);
 var sheet=Box(page,"#F6F6F8",20);var frame=(Border)sheet.Parent;frame.Margin=Gap(16);frame.CornerRadius=new CornerRadius(desk?(aqua?12:6):radius);if(aqua||aero)Frost(frame);
 var reading=Label(sheet,x.instructions,style==2?21:19,ink);reading.LineHeight=30;
 if(Link(x.url))Btn(Row(page),"open "+new Uri(x.url).Host+"  ↗",()=>Process.Start(new ProcessStartInfo(new Uri(x.url).AbsoluteUri){UseShellExecute=true}),pink).ToolTip=x.url;
 if(!String.IsNullOrWhiteSpace(x.rubric))Label(sheet,"Self-check   /   "+x.rubric,16,Muted,16);
 var work=Field(page,x.type=="reading"?"Reading response":"Your work",x.work,110);
 var saved=Label(page,Words(x.work)+"   ·   Autosave on",13,Muted,4);work.TextChanged+=(o,e)=>{x.work=work.Text;SaveWriting(saved,work);};
 if(x.score.HasValue||!String.IsNullOrEmpty(x.feedback))Label(page,(x.score.HasValue?x.score+"%   ":"")+x.feedback,18,pink,12);
 var notes=Field(page,"Notes & where to pick up",x.notes,75);
 var noteSaved=Label(page,Words(x.notes)+"   ·   Autosave on",13,Muted,4);notes.TextChanged+=(o,e)=>{x.notes=notes.Text;SaveWriting(noteSaved,notes);};
 FocusTools(Row(page));var r=Row(page);Btn(r,x.done?"reopen lesson":"done   ✓",()=>Toggle(x),pink);Btn(r,"remind me",Schedule);Btn(r,"grade / feedback",()=>Grade(x));}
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
 static bool night {get{return style==3||style==5||album;}}
 static int ThemeIndex(string name){int n=Array.IndexOf(names,name);return n>=0?n:Math.Max(0,Array.IndexOf(new[]{"Frutiger Metro","Frutiger Aero","Literary Chic","Digital Terminal","Aqua Lab · Technozen","Afterglow"},name));}
 static string[] names={"Chromatic","Aero","Literary","Terminal","Aqua","Afterglow","Album"};
 static string[] sheets={"#FFFFFF","#D6F3FF","#F4F0E7","#0B130F","#EFF4F7","#171631","#1E1A19"};
 static string[] tones={"#CE006E","#006492","#984631","#80E9AA","#007BAE","#FFBC73","#FFCE7C"};
 static string[] typefaces={"Segoe UI","Segoe UI","Georgia","Consolas","Segoe UI","Segoe UI","Segoe UI Variable Text, Segoe UI"};
 static string[] inks={"#14141B","#073A52","#302B25","#D6E9DD","#284B60","#FFF3E8","#FFFDF8"};
 static string[] panels={"#F4F4F6","#ECFAFF","#FFFDF8","#20362A","#FFFFFF","#302D51","#87302C29"};
 static Brush Raw(string c){return (Brush)new BrushConverter().ConvertFromString(c);}
 static Brush Paint(string c){
 if(c==paper)return Raw(sheets[style]);
 if(c==ink)return Raw(inks[style]);
 if(c==pink)return Raw(tones[style]);
 if(c=="#FCE2F0")return Raw(new[]{"#FCE2F0","#C2EAF3","#ECDCCA","#254C36","#D1F4FF","#4E3960","#60503B"}[style]);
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
 static bool album {get{return style==6;}}
 void ApplyTheme(){

 surface.Background=album?Brushes.Transparent:aero&&wall!=null&&wall.Source!=null?Vertical("#DDF2FAFF","#12F2FAFF"):Backdrop();scroll.Background=style==5?Raw("#94120E29"):Brushes.Transparent;
 FontFamily=new FontFamily(typefaces[style]);
 TextOptions.SetTextFormattingMode(this,TextFormattingMode.Display);
 ribbon.Children.Clear();ribbon.Height=desk||album?0:style==0?6:3;
 foreach(var c in style==0?colors:new[]{tones[style]})ribbon.Children.Add(new Border{Background=Raw(c)});}
 void Switch(int n){
 File.WriteAllText(Path.Combine(folder,"theme.txt"),names[n]);
 style=n;RefreshWall(0);if(browsing)LibraryView();else Home();}
 static void StyleButton(Button b){
 var border=new FrameworkElementFactory(typeof(Border));
 border.SetBinding(Border.BackgroundProperty,new System.Windows.Data.Binding("Background"){RelativeSource=System.Windows.Data.RelativeSource.TemplatedParent});
 border.SetBinding(Border.PaddingProperty,new System.Windows.Data.Binding("Padding"){RelativeSource=System.Windows.Data.RelativeSource.TemplatedParent});
 border.SetValue(Border.CornerRadiusProperty,new CornerRadius(desk?(aqua?12:6):radius));
 {
 border.SetValue(Border.BorderThicknessProperty,new Thickness((b.Background==Brushes.Transparent||b.Background.ToString()=="#00FFFFFF")?0:1));
 border.SetValue(Border.BorderBrushProperty,album?Raw("#48FFFFFF"):aero?Raw("#F0FFFFFF"):desk?Raw(aqua?"#AACFDC":"#DECFBD"):Brushes.Transparent);
 border.Name="shell";}
 var content=new FrameworkElementFactory(typeof(ContentPresenter));
 content.SetBinding(FrameworkElement.HorizontalAlignmentProperty,new System.Windows.Data.Binding("HorizontalContentAlignment"){RelativeSource=System.Windows.Data.RelativeSource.TemplatedParent});
 border.AppendChild(content);
 var optical=(aqua||aero)&&b.Background.ToString()!="#00FFFFFF";var template=new ControlTemplate(typeof(Button)){VisualTree=optical?OpticalFrame(border,b):border};
 {
 foreach(var prop in new[]{UIElement.IsMouseOverProperty,UIElement.IsKeyboardFocusWithinProperty}){
 var trigger=new Trigger{Property=prop,Value=true};
 trigger.Setters.Add(new Setter(Border.BorderBrushProperty,Raw(style==2?"#AD5737":style==3?"#92FFBF":style==5?"#FFD196":"#00B4F1"),"shell"));template.Triggers.Add(trigger);}} b.Template=template;
 b.RenderTransformOrigin=new Point(.5,.5);
 var zoom=new ScaleTransform();b.RenderTransform=zoom;
 if(aqua){AquaSpring(b,zoom);return;}
 Action<double> scale=value=>{if(!motion)return;
 var tween=new System.Windows.Media.Animation.DoubleAnimation(value,TimeSpan.FromMilliseconds(105));
 zoom.BeginAnimation(ScaleTransform.ScaleXProperty,tween);zoom.BeginAnimation(ScaleTransform.ScaleYProperty,tween);};
 b.MouseEnter+=(o,e)=>scale(1.012);b.MouseLeave+=(o,e)=>scale(1);
 b.PreviewMouseDown+=(o,e)=>scale(.974);b.PreviewMouseUp+=(o,e)=>scale(1);}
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
 if(desk)StudyDesk(count);else LibraryHeader(count);
 var grid=new System.Windows.Controls.Primitives.UniformGrid{Columns=3,Margin=Gap(16)};
 page.Children.Add(grid);
 page.SizeChanged-=ResizeCards;cards=grid;page.SizeChanged+=ResizeCards;SetColumns(page.ActualWidth);
 for(int i=0;i<count;i++){
 int idx=i;var c=db.courses[i];int done=c.lessons.Count(l=>l.done);
 var slot=new StackPanel{Margin=new Thickness(0,0,12,16)};grid.Children.Add(slot);
 var tile=Btn(slot,"",()=>{if(c!=course){db.current=idx;db.step=c.resume>=0&&c.resume<c.lessons.Count?c.resume:0;Save();}Home();});
 tile.Margin=new Thickness();tile.HorizontalContentAlignment=HorizontalAlignment.Stretch;
 var next=c.lessons.FirstOrDefault(z=>!z.done);
 string detail=next==null?"Complete   ✓":(aero||album||style==5?"Next  ·  "+next.title:done+" of "+c.lessons.Count+" complete");
 Reveal(slot,i+1);if(aqua&&!compactList)Channel(tile,i,c,done);else if(desk)DeskCourse(tile,i,c,done);else DrawCard(tile,i%6,c.title,detail,done,c.lessons.Count,CourseIcon(c.title));
 if(style==3)TerminalRow(tile,i,c,done);
 var tools=Row(slot,2);tools.Visibility=managing?Visibility.Visible:Visibility.Collapsed;
 Btn(tools,"remove",()=>{if(MessageBox.Show("Remove "+c.title+" and its notes? Export first to keep a copy.","Brightstep",MessageBoxButton.YesNo)==MessageBoxResult.Yes){removed=c;db.courses.Remove(c);db.current=0;db.step=db.courses.Count==0?0:Math.Max(0,Math.Min(course.resume,course.lessons.Count-1));Save();LibraryView();Notice("Undo removal in Study");}},paper,"#606570",14);}
 if(!desk&&count<6){
 AddCard(grid,"create","Build a course by hand",()=>Edit(null),"#0087BD","#00539A");
 AddCard(grid,"import","Open a course file or paste JSON",Import,"#D81280","#9B0053");}
 }
 System.Windows.Controls.Primitives.UniformGrid cards;
 void SetColumns(double w){
 int n=db.courses.Count;
 cards.Columns=album?(w<540?1:2):aqua&&!compactList?(w<470?1:w<745?2:3):desk?(compactList||w<605?1:2):w<535||style==3&&n>0?1:n==0||w<820?2:3;}
 void ResizeCards(object o,SizeChangedEventArgs e){SetColumns(e.NewSize.Width);}
 void AddCard(Panel grid,string title,string detail,Action action,string a,string b){
 bool create=title=="create";
 var btn=Btn(grid,"",action);Reveal(btn,create?1:2);btn.Margin=new Thickness(0,0,12,16);btn.VerticalAlignment=VerticalAlignment.Top;
 if(style==3&&db.courses.Count>0){btn.Content=create?"+  NEW COURSE":"↓  IMPORT COURSE";return;}
 DrawCard(btn,create?1:0,create?"Create a course":"Import a course",create?"Write your own lessons":"Open a course file or paste JSON",0,0,create?"\uE710":"\uE896");}
 void Edit(Course original,Course imported=null){
 var draft=imported??(original==null?new Course():Clone(original));
 if(draft.lessons.Count==0)draft.lessons.Add(new Lesson());
 int index=original==null?0:db.step;
 Action draw=null;
 draw=()=>{
 Start("course studio");
 var title=Field(page,"Course title",draft.title);
 title.TextChanged+=(o,e)=>draft.title=title.Text;
 var overview=Field(page,"Syllabus overview · goals, prerequisites and materials (optional)",draft.overview,75);overview.TextChanged+=(o,e)=>draft.overview=overview.Text;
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
 const string prompt=@"Ask me for my topic, level, goal and time budget. Prefer an established free curriculum such as Khan Academy, OpenStax, CS50x or The Odin Project. Follow its sequence. Link directly to verified official lessons and quizzes in url, name the provider and task, and include a short offline alternative. Do not invent URLs or write replacement quizzes unless asked. Then design a self-study course as a single raw JSON object for Brightstep. Use this shape:
{""title"":""Course name"",""overview"":""Goals, prerequisites and materials"",""lessons"":[{""unit"":""Module name"",""type"":""assignment"",""rubric"":""What success looks like"",""title"":""One concrete task"",""minutes"":5,""instructions"":""A short offline explanation, exercise and self-check."",""url"":""""}]}
Choose type from lesson, reading, assignment, quiz, project or review. Use short, manageable lessons, start with an easy win and end with a project. Use only known relevant HTTPS links or leave url empty. No markdown.";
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
 var testCourse=Clone(v.course);testCourse.overview="<script>";testCourse.lessons[0].work="PRIVATE_FIELD";testCourse.lessons[0].steps.Add("PRIVATE_FIELD");
 var shared=Shared(testCourse);var html=Html(testCourse);v.ReviewCourse(shared);v.Export();v.Syllabus();
 if(shared.Contains("PRIVATE_FIELD")||html.Contains("PRIVATE_FIELD")||html.Contains("<script>")||!html.Contains("&lt;script&gt;")||json.Deserialize<Course>(shared).lessons[0].done)return 17;
 v.Home();for(int theme=0;theme<7;theme++){v.Gallery();v.Dismiss();if(v.shade!=null)return 6;v.Switch(theme);if(style!=theme||File.ReadAllText(Path.Combine(folder,"theme.txt"))!=names[theme])return 7;}v.Grade(v.lesson);v.FocusView();v.LibraryView();v.Edit(v.course);v.Edit(null,Clone(v.course));v.Import();v.Schedule();v.db.step=0;v.lesson.done=false;v.Home();v.Explain();
 int width=args.Length>2?int.Parse(args[2]):1050;int height=args.Length>3?int.Parse(args[3]):760;
 style=args.Length>5?int.Parse(args[5]):0;v.RefreshWall(0);v.Adapt(width);
 if(args.Contains("empty"))v.db.courses.Clear();
 if(args.Contains("six")){foreach(var name in new[]{"Visual design","World history","Spanish","Ecology","Creative writing"}){var extra=Sample();extra.title=name;string[] topics={"Balance a layout","Trace a trade route","Introduce yourself","Map a food web","Write an opening line"};foreach(var item in extra.lessons)item.title=topics[v.db.courses.Count-1];v.db.courses.Add(extra);}}
 if(args.Contains("six")){for(int k=0;k<6;k++)for(int j=0;j<new[]{1,3,2,0,4,1}[k];j++)v.db.courses[k].lessons[j].done=true;v.LibraryView();}else if(args.Contains("focus"))v.FocusView();else v.Home();
 if(args.Contains("album")){style=6;v.RefreshWall(0);v.Redraw();}if(args.Contains("syllabus"))v.Syllabus();if(args.Contains("study"))v.Study();if(args.Contains("gallery"))v.Gallery();((UIElement)v.Content).Measure(new Size(width,height));((UIElement)v.Content).Arrange(new Rect(0,0,width,height));
 ((UIElement)v.Content).UpdateLayout();((UIElement)v.Content).Measure(new Size(width,height));((UIElement)v.Content).Arrange(new Rect(0,0,width,height));var bmp=new System.Windows.Media.Imaging.RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);bmp.Render(v.Content as Visual);
 var png=new System.Windows.Media.Imaging.PngBitmapEncoder();png.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bmp));using(var f=File.Create(args[1]))png.Save(f);
 if(args.Contains("animation")){motionTest=true;calm=false;for(int n=0;n<7;n++){style=n;v.ApplyTheme();v.LibraryView();if(!v.page.HasAnimatedProperties)throw new Exception("Missing page animation");v.Home();v.Gallery();v.Dismiss();v.FocusView();}calm=true;var b=new Border();Reveal(b);if(b.HasAnimatedProperties||b.Opacity!=1)throw new Exception("Reduced motion failed");motionTest=false;}if(args.Contains("quality")){v.Study();v.Notebook();v.RestoreLibrary(json.Serialize(v.db));v.Gallery();v.Preview(1);if(v.wall.Source==null)return 12;v.Dismiss();if(style!=0)return 13;}File.Delete(Path.Combine(folder,"theme.txt"));File.Delete(file);File.Delete(file+".bak");Directory.Delete(folder);return 0;}
 using(var mutex=new System.Threading.Mutex(false,"Local\\BrightstepDesktop")){
 if(!mutex.WaitOne(0)){MessageBox.Show("Brightstep is already open.");return 0;}
 new Application().Run(new Brightstep());}return 0;
 }catch(Exception e){if(args.Contains("--test"))File.WriteAllText(args[1]+".log",e.ToString());else MessageBox.Show(e.Message,"Brightstep");return 1;}}
}















