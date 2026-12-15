using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

partial class Brightstep {
 public class DraftState {
  public Course item;
  public int at;
  public string source,outline="";
 }
 static string DraftPath {get{return Path.Combine(folder,"studio.json");}}
 static string Fingerprint(Course c){
  if(c==null)return null;
  using(var sha=System.Security.Cryptography.SHA256.Create())
   return Convert.ToBase64String(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(json.Serialize(c))));}
 static List<Lesson> ParseLines(string text,string unit){
  var result=new List<Lesson>();
  foreach(var line in text.Split('\n')){
   string t=line.Trim();if(t.Length==0)continue;
   if(t.StartsWith("# ")){unit=t.Substring(2).Trim();continue;}
   var pair=t.Split(new[]{'|'},2);
   var title=pair[0].Trim();var url=pair.Length==2?pair[1].Trim():"";
   if(title==""||url!=""&&!Link(url))throw new Exception("Check the title or link on this line — "+t);
   result.Add(new Lesson{title=title,url=url,unit=unit});}
  if(result.Count==0)throw new Exception("Add at least one activity title.");
  return result;}
 static Lesson CopyActivity(Lesson x){
  return new Lesson{links=Clone(x.links),attachments=Clone(x.attachments),title=x.title+" (copy)",type=x.type,unit=x.unit,minutes=x.minutes,url=x.url,instructions=x.instructions,rubric=x.rubric};}
 static ComboBox Pick(Panel p,IEnumerable<string> options,int at){
  var box=new ComboBox{ItemsSource=options.ToArray(),SelectedIndex=at,Padding=new Thickness(8),FontSize=16,Margin=Gap(6)};
  p.Children.Add(box);return box;}
 void ResumeDraft(){
  var state=json.Deserialize<DraftState>(File.ReadAllText(DraftPath));
  var original=state.source==null?null:db.courses.FirstOrDefault(x=>Fingerprint(x)==state.source);
  if(original!=null){db.current=db.courses.IndexOf(original);db.step=Math.Min(original.resume,original.lessons.Count-1);}
  if(original==null&&state.source!=null)MessageBox.Show("The original changed or moved. Saving will create a separate course.","Recovered draft");
  Edit(original,null,state);}
 void Edit(Course original,Course imported=null,DraftState recovered=null){
  if(!testing&&recovered==null&&File.Exists(DraftPath)){
   var result=MessageBox.Show("Resume your saved draft? Choose No to discard it and start this edit.","Course studio",MessageBoxButton.YesNoCancel);
   if(result==MessageBoxResult.Yes){ResumeDraft();return;}
   if(result!=MessageBoxResult.No)return;
   File.Delete(DraftPath);}
  var state=recovered??new DraftState{item=imported??(original==null?new Course():Clone(original)),at=original==null?0:db.step,source=Fingerprint(original)};
  var draft=state.item;
  if(draft.lessons.Count==0)draft.lessons.Add(new Lesson());
  Lesson bookmark=original==null?null:draft.lessons[state.at];
  var history=new Stack<Tuple<List<Lesson>,int>>();
  Action remember=()=>history.Push(Tuple.Create(draft.lessons.ToList(),state.at));
  Start("Course studio");page.MaxWidth=1080;
  var toolbar=Row(page,10);
  var summary=Label(page,"",15,Muted,3);
  var layout=new Grid{Margin=Gap(10)};
  page.Children.Add(layout);
  layout.ColumnDefinitions.Add(new ColumnDefinition());layout.ColumnDefinitions.Add(new ColumnDefinition());
  layout.RowDefinitions.Add(new RowDefinition());layout.RowDefinitions.Add(new RowDefinition());
  var left=new StackPanel();var right=new StackPanel();
  layout.Children.Add(left);layout.Children.Add(right);
  Action<double> resize=w=>{
   bool wide=w>=720;
   layout.ColumnDefinitions[0].Width=wide?new GridLength(310):new GridLength(1,GridUnitType.Star);
   layout.ColumnDefinitions[1].Width=wide?new GridLength(1,GridUnitType.Star):new GridLength(0);
   Grid.SetRow(right,wide?0:1);Grid.SetColumn(right,wide?1:0);
   left.Margin=new Thickness(0,0,wide?26:0,0);};
  resize(Width-88);layout.SizeChanged+=(o,e)=>resize(e.NewSize.Width);
  var heading=Field(left,"Course title",draft.title);
  var overview=Field(left,"Goals & materials (optional)",draft.overview,75);
  var list=new ListBox{MaxHeight=245,Margin=Gap(10),Background=Paint("#F6F6F8"),Foreground=Paint(ink),BorderThickness=new Thickness(0),FontSize=15};
  ScrollViewer.SetHorizontalScrollBarVisibility(list,ScrollBarVisibility.Disabled);
  var tools=Row(left,14);left.Children.Add(list);
  bool selecting=false;bool bulk=state.outline.Length>0;
  Action<string> details=status=>summary.Text=Stats(draft)+"   ·   "+status;
  details(recovered==null?"Only the course and activity titles are required.":"Draft recovered");
  Action persist=()=>{
   if(testing&&!testStudio)return;
   try{
    File.WriteAllText(DraftPath+".tmp",json.Serialize(state));
    if(File.Exists(DraftPath))File.Replace(DraftPath+".tmp",DraftPath,null);else File.Move(DraftPath+".tmp",DraftPath);
    details("Draft saved on this device");}
   catch(Exception ex){details("Draft not saved — "+ex.Message);}};
  heading.TextChanged+=(o,e)=>{draft.title=heading.Text;persist();};
  overview.TextChanged+=(o,e)=>{draft.overview=overview.Text;persist();};
  Action draw=null;
  Func<int,string> caption=i=>(i+1).ToString("00")+"    "+(String.IsNullOrWhiteSpace(draft.lessons[i].title)?"Untitled activity":draft.lessons[i].title);
  Action refresh=()=>{
   selecting=true;list.Items.Clear();
   for(int i=0;i<draft.lessons.Count;i++)list.Items.Add(new ListBoxItem{Content=new TextBlock{Text=caption(i),TextTrimming=TextTrimming.CharacterEllipsis},ToolTip=draft.lessons[i].title,Padding=new Thickness(8),Foreground=Paint(ink),Background=Paint(i==state.at?"#FCE2F0":"#F6F6F8")});
   list.SelectedIndex=state.at;list.ScrollIntoView(list.SelectedItem);selecting=false;};
  Action reveal=()=>{if(layout.ActualWidth>0&&layout.ActualWidth<720)Dispatcher.BeginInvoke(new Action(()=>right.BringIntoView(new Rect(0,0,1,250))));};
  Action changed=()=>{persist();draw();reveal();};
  Action moveUp=()=>{var x=draft.lessons[state.at];remember();draft.lessons.RemoveAt(state.at);draft.lessons.Insert(--state.at,x);changed();};
  list.SelectionChanged+=(o,e)=>{if(selecting||list.SelectedIndex<0)return;state.at=list.SelectedIndex;bulk=false;draw();reveal();};
  Action applyLines=()=>{
   var lines=ParseLines(state.outline,draft.lessons[state.at].unit);
   remember();
   if(draft.lessons.Count==1&&json.Serialize(draft.lessons[0])==json.Serialize(new Lesson()))draft.lessons.Clear();
   state.at=draft.lessons.Count;draft.lessons.AddRange(lines);state.outline="";bulk=false;changed();};
  Btn(toolbar,"Save course",()=>{
   if(!String.IsNullOrWhiteSpace(state.outline)){bulk=true;draw();details("Add or clear the pending list first.");return;}
   if(String.IsNullOrWhiteSpace(draft.title)){details("Give the course a title.");heading.Focus();return;}
   for(int i=0;i<draft.lessons.Count;i++){
    var a=draft.lessons[i];
    if(String.IsNullOrWhiteSpace(a.title)||a.minutes<1||a.minutes>1440||(!String.IsNullOrWhiteSpace(a.url)&&!Link(a.url))){
     state.at=i;bulk=false;draw();details("Activity "+(i+1)+" needs "+(String.IsNullOrWhiteSpace(a.title)?"a title.":a.minutes<1||a.minutes>1440?"1–1440 whole minutes.":"an HTTP or HTTPS link."));return;}}
   Check(draft);var data=Clone(db);
   if(original==null){RequireSlot(data);data.current=data.courses.Count;data.courses.Add(draft);}
   else{data.current=db.courses.IndexOf(original);data.courses[data.current]=draft;}
   data.step=draft.lessons.IndexOf(bookmark);
   if(data.step<0)data.step=Math.Max(0,draft.lessons.FindIndex(a=>!a.done));
   draft.resume=data.step;WriteDisk(data,true);db=data;
   if(!testing||testStudio)File.Delete(DraftPath);Home();},pink);
  Btn(toolbar,"Back to courses",LibraryView,"#EFEFF2",ink);
  Btn(toolbar,"Discard changes",()=>{if(MessageBox.Show("Discard this draft? Your saved course will stay unchanged.","Course studio",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;File.Delete(DraftPath);LibraryView();},"#EFEFF2",ink);
  draw=()=>{
   right.Children.Clear();tools.Children.Clear();refresh();
   var x=draft.lessons[state.at];
   Btn(tools,"+ Activity",()=>{remember();draft.lessons.Insert(++state.at,new Lesson{unit=x.unit});bulk=false;changed();},pink,"White",14);
   Btn(tools,"Paste list",()=>{bulk=true;draw();reveal();},"#EFEFF2",ink,14);
   if(history.Count>0)Btn(tools,"Undo",()=>{var h=history.Pop();draft.lessons=h.Item1;state.at=h.Item2;bulk=false;changed();},"#EFEFF2",ink,14);
   if(bulk){
    Label(right,"Build from a list",23,ink,12);
    Label(right,"One activity per line. Start a module with # and a space. Add a link after | if you like.",16,Muted,8);
    Label(right,"# Week one\nRead the introduction | https://example.org\nSketch your first idea",15,Muted,10);
    var lines=Field(right,"Activities to append",state.outline,170);
    lines.TextChanged+=(o,e)=>{state.outline=lines.Text;persist();};
    var actions=Row(right);Btn(actions,"Add to outline",applyLines,pink);
    Btn(actions,"Clear & return",()=>{state.outline="";bulk=false;changed();},"#EFEFF2",ink);
    lines.Focus();return;}
   Label(right,"Activity "+(state.at+1)+" of "+draft.lessons.Count,21,ink,12);
   var controls=Row(right,8);
   if(state.at>0)Btn(controls,"↑ Move",moveUp,"#EFEFF2",ink,14);
   if(state.at<draft.lessons.Count-1)Btn(controls,"↓ Move",()=>{remember();draft.lessons.RemoveAt(state.at);draft.lessons.Insert(++state.at,x);changed();},"#EFEFF2",ink,14);
   Btn(controls,"Duplicate",()=>{remember();draft.lessons.Insert(++state.at,CopyActivity(x));changed();},"#EFEFF2",ink,14);
   if(draft.lessons.Count>1)Btn(controls,"Remove",()=>{remember();draft.lessons.RemoveAt(state.at);state.at=Math.Min(state.at,draft.lessons.Count-1);changed();},"#EFEFF2",ink,14);
   var title=Field(right,"Activity title",x.title);
   title.TextChanged+=(o,e)=>{x.title=title.Text;((TextBlock)((ListBoxItem)list.SelectedItem).Content).Text=caption(state.at);persist();};
   var meta=Row(right,0);
   var type=new StackPanel{Width=143,Margin=new Thickness(0,0,12,0)};meta.Children.Add(type);
   Label(type,"Type",15,Muted,16);var kind=Pick(type,Types,Array.IndexOf(Types,x.type));kind.SelectionChanged+=(o,e)=>{x.type=(string)kind.SelectedItem;persist();};
   var mins=new StackPanel{Width=84};meta.Children.Add(mins);
   var time=Field(mins,"Minutes",x.minutes.ToString());time.TextChanged+=(o,e)=>{Int32.TryParse(time.Text,out x.minutes);persist();};
   var unit=Field(right,"Module (optional)",x.unit);unit.TextChanged+=(o,e)=>{x.unit=unit.Text;persist();};
   var body=Field(right,"Instructions",x.instructions,90);body.TextChanged+=(o,e)=>{x.instructions=body.Text;persist();};
   var url=Field(right,"Resource link",x.url);url.TextChanged+=(o,e)=>{x.url=url.Text.Trim();persist();};
   EditMaterials(right,x,persist);
   var rubric=Field(right,"What does success look like?",x.rubric,65);rubric.TextChanged+=(o,e)=>{x.rubric=rubric.Text;persist();};
  };
  draw();}
 static bool testStudio;
 static IEnumerable<T> Children<T>(DependencyObject p) where T:DependencyObject{
  foreach(var item in LogicalTreeHelper.GetChildren(p).OfType<DependencyObject>()){
   if(item is T)yield return (T)item;
   else foreach(var t in Children<T>(item))yield return t;}}
 void StudioTest(){
  testStudio=true;
  Action<string> click=label=>Children<Button>(page).First(b=>b.Content is TextBlock&&((TextBlock)b.Content).Text==label).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  Edit(null);Children<TextBox>(page).First().Text="Test course";click("Paste list");
  Children<TextBox>(page).Last().Text="# Start\nFirst | https://example.org\nSecond";click("Add to outline");click("↓ Move");click("Duplicate");click("Undo");
  LibraryView();ResumeDraft();click("Save course");
  if(course.title!="Test course"||course.lessons.Count!=2||course.lessons[0].title!="Second"||course.lessons[1].unit!="Start"||File.Exists(DraftPath))throw new Exception("Draft recovery failed");
  db.step=1;lesson.notes="private";lesson.score=92;Save();Edit(course);click("↑ Move");click("Duplicate");click("Save course");
  if(db.step!=0||lesson.notes!="private"||course.lessons[1].score!=null||course.lessons[1].notes!="")throw new Exception("Move or duplicate failed");
  Archive(db.current,false);db=Load();Archives();Archive(0,true);
  if(lesson.score!=92||lesson.notes!="private"||db.archive.Count!=0)throw new Exception("Archive restore failed");
  testStudio=false;}
}
