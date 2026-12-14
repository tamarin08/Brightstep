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
 static Brush Paint(string color){return (Brush)new BrushConverter().ConvertFromString(color);}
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
 b.Click+=(o,e)=>Safe(click);p.Children.Add(b);return b;}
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
 Title="Brightstep";Width=1060;Height=790;MinWidth=620;MinHeight=510;Background=Paint(paper);FontFamily=new FontFamily("Segoe UI");WindowStartupLocation=WindowStartupLocation.CenterScreen;
 var dock=new DockPanel{Background=Paint(paper)};Content=dock;
 var stripe=new System.Windows.Controls.Primitives.UniformGrid{Rows=1,Height=7};
 foreach(string col in colors)stripe.Children.Add(new Border{Background=Paint(col)});
 DockPanel.SetDock(stripe,Dock.Top);dock.Children.Add(stripe);
 page=new StackPanel{Margin=new Thickness(44,18,44,50),MaxWidth=1120};
 scroll=new ScrollViewer{Content=page,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};dock.Children.Add(scroll);
 db=Load();
 if(!testing){
 var timer=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromSeconds(2)};
 timer.Tick+=(o,e)=>{if(dashboard)Safe(()=>{if(revision!=ReadDisk()){db=Load();Home();}});};timer.Start();}
 Home();}
 static bool testing;
 void Start(string title){
 dashboard=false;page.Children.Clear();scroll.ScrollToTop();
 Label(page,"B R I G H T S T E P",12,"#555555",6);
 if(title!="today"){Label(page,title,48,ink,1);return;}
 var grid=new Grid{Height=112,ClipToBounds=true};page.Children.Add(grid);
 var word=Label(grid,"today",87,ink);word.FontFamily=new FontFamily("Segoe UI Light");
 word.Inlines.Add(new System.Windows.Documents.Run("."){Foreground=Paint(pink)});
 var stats=new StackPanel{HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Bottom,Margin=new Thickness(0,0,8,12)};
 grid.Children.Add(stats);
 if(db.courses.Count>0){
 Label(stats,"C O M P L E T E",11,"#555555");
 Label(stats,course.lessons.Count(x=>x.done)+" / "+course.lessons.Count,38,pink);}
 }
 void Home(){
 Start("today");
 dashboard=true;var nav=Row(page,8);
 Btn(nav,"my courses",LibraryView,paper,ink,19);
 Btn(nav,"＋ new course",()=>Edit(null),paper,ink,19);
 Btn(nav,"↓ import / AI",Import,paper,ink,19);
 if(db.courses.Count==0){Label(page,"Start with a course or bring a plan from your AI.",24,ink,28);return;}
 var c=course;var l=lesson;
 if(c.lessons.All(a=>a.done))Label(page,"Course complete",24,pink);
 var hero=Box(page,pink,20);
 Label(hero,c.title+"   /   "+l.unit+"   /   "+l.type,17,"White");
 Label(hero,l.title,38,"White",5);
 var actions=Row(hero,19);
 Btn(actions,l.done?"review   →":"start   →   "+l.minutes+" min",()=>FocusView(), "White",ink,19);
 if(!l.done)Btn(actions,"mark done   ✓",()=>Toggle(l),ink);
 Btn(actions,"remind me",Schedule,pink);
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
 void LibraryView(){
 Start("my courses");var r=Row(page);Btn(r,"← today",Home);Btn(r,"＋ new",()=>Edit(null),pink);Btn(r,"import / AI",Import);
 foreach(var a in db.courses){
 var c=a;var row=Row(page);
 Btn(row,c.title+"    "+c.lessons.Count(l=>l.done)+"/"+c.lessons.Count,()=>{if(c!=course){db.current=db.courses.IndexOf(c);db.step=Math.Max(0,c.lessons.FindIndex(l=>!l.done));Save();}Home();},colors[db.courses.IndexOf(c)%5],(db.courses.IndexOf(c)%5==0||db.courses.IndexOf(c)%5==4)?"White":ink,22);
 Btn(row,"remove",()=>{if(MessageBox.Show("Delete "+c.title+" and its notes? Export first to keep a copy.","Brightstep",MessageBoxButton.YesNo)==MessageBoxResult.Yes){db.courses.Remove(c);db.current=db.step=0;Save();LibraryView();}},paper,ink);}}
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
 Btn(r,"save course",()=>{Check(draft);if(original==null){db.current=db.courses.Count;db.courses.Add(draft);}else db.courses[db.current]=draft;db.step=imported==null?index:Math.Max(0,draft.lessons.FindIndex(a=>!a.done));Save();Home();},pink);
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
 Start("bring a course");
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
 var w=new Brightstep();Check(Clone(w.course));bool rejected=false;try{Check(new Course{title="Test",lessons={new Lesson{title="Bad link",url="javascript:alert(1)"}}});}catch{rejected=true;}if(!rejected)return 3;w.Toggle(w.lesson);w.lesson.notes="saved";w.Save();var v=new Brightstep();
 if(!v.course.lessons[0].done||v.lesson.notes!="saved"||Link("file:///C:/"))return 2;
 v.Home();v.Grade(v.lesson);v.FocusView();v.LibraryView();v.Edit(v.course);v.Edit(null,Clone(v.course));v.Import();v.Schedule();v.db.step=0;v.lesson.done=false;v.Home();((UIElement)v.Content).Measure(new Size(1050,760));((UIElement)v.Content).Arrange(new Rect(0,0,1050,760));
 var bmp=new System.Windows.Media.Imaging.RenderTargetBitmap(1050,760,96,96,PixelFormats.Pbgra32);bmp.Render(v.Content as Visual);
 var png=new System.Windows.Media.Imaging.PngBitmapEncoder();png.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bmp));using(var f=File.Create(args[1]))png.Save(f);
 File.Delete(file);File.Delete(file+".bak");Directory.Delete(folder);return 0;}
 using(var mutex=new System.Threading.Mutex(false,"Local\\BrightstepDesktop")){
 if(!mutex.WaitOne(0)){MessageBox.Show("Brightstep is already open.");return 0;}
 new Application().Run(new Brightstep());}return 0;
 }catch(Exception e){if(args.Contains("--test"))File.WriteAllText(args[1]+".log",e.ToString());else MessageBox.Show(e.Message,"Brightstep");return 1;}}
}
