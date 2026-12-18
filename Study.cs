using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Microsoft.Win32;
partial class Brightstep {
 Course removed;
 DateTime until;
 DispatcherTimer timerClock;
 Button timerButton;
 void Clock(){
 if(timerClock==null){
 timerClock=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};
 timerClock.Tick+=(o,e)=>{if(DateTime.Now>=until){timerClock.Stop();NotifyStudy("Ten minutes complete. Take a break.");Notice("Ten minutes complete. Take a break.");}Clock();};}
 if(timerButton!=null)((TextBlock)timerButton.Content).Text=timerClock.IsEnabled?(until-DateTime.Now).ToString(@"mm\:ss")+" · Stop":"10 min timer";}
 void FocusTools(Panel row){
 Btn(row,"Plan a day",()=>ScheduleDay(lesson,FocusView),"#EFEFF2",ink);
 Btn(row,"Skip for now",()=>{
 for(int d=1;d<course.lessons.Count;d++){int k=(db.step+d)%course.lessons.Count;
 if(!course.lessons[k].done){db.step=k;Save();FocusView();return;}}
 Notice("No other unfinished activities in this course.");},"#EFEFF2",ink);
 Btn(row,"Scratchpad & steps",Notebook,"#EFEFF2",ink);
 timerButton=Btn(row,"10 min timer",()=>{if(timerClock.IsEnabled)timerClock.Stop();else{until=DateTime.Now.AddMinutes(10);timerClock.Start();}Clock();},"#EFEFF2",ink);Clock();}
 void Notebook(){
 var x=lesson;
 Start("Scratchpad & steps");Btn(Row(page),"← Lesson",FocusView);
 var pad=Field(page,"Scratchpad · shared across courses",db.scratch,130);
 var status=Label(page,"Autosave on",14,Muted,5);pad.TextChanged+=(o,e)=>{db.scratch=pad.Text;SaveWriting(status,pad);};
 if(x.steps==null)x.steps=new System.Collections.Generic.List<string>();
 var edit=Field(page,"One step per line",String.Join(Environment.NewLine,x.steps),115);
 var marks=Box(page);bool setting=false;
 Action show=()=>{marks.Children.Clear();for(int j=0;j<x.steps.Count;j++){
 int i=j;string line=x.steps[i];if(String.IsNullOrWhiteSpace(line))continue;
 bool yes=line.StartsWith("[x] ");
 var b=new CheckBox{IsChecked=yes,Content=new TextBlock{Text=yes?line.Substring(4):line,TextWrapping=TextWrapping.Wrap},Foreground=Paint(ink),FontSize=17,Margin=Gap(8)};
 b.Click+=(o,e)=>{var s=x.steps[i];x.steps[i]=s.StartsWith("[x] ")?s.Substring(4):"[x] "+s;setting=true;edit.Text=String.Join(Environment.NewLine,x.steps);setting=false;SaveWriting(status,edit);};
 marks.Children.Add(b);}};
 edit.TextChanged+=(o,e)=>{if(setting)return;x.steps=edit.Text.Replace("\r","").Split('\n').ToList();show();SaveWriting(status,edit);};show();}
 void Archives(){
 Start("Archive");Btn(Row(page),"← Courses",LibraryView,"#EFEFF2",ink);
 Label(page,db.courses.Count==6?"Archive an active course to make space first.":"Restore a course with its notes, work and progress.",16,Muted,12);
 for(int k=0;k<db.archive.Count;k++){
 int i=k;var c=db.archive[i];var row=Row(page);
 Btn(row,"Restore",()=>Archive(i,true),pink).IsEnabled=db.courses.Count<6;
 Label(row,c.title+"   ·   "+c.lessons.Count(a=>a.done)+" / "+c.lessons.Count,17,ink,8);}}
 void Archive(int i,bool restore){
 var data=Clone(db);
 if(restore){
 RequireSlot(data);data.current=data.courses.Count;data.courses.Add(data.archive[i]);data.archive.RemoveAt(i);}
 else{
 data.archive.Add(data.courses[i]);data.courses.RemoveAt(i);
 if(i<data.current)data.current--;data.current=Math.Max(0,Math.Min(data.current,data.courses.Count-1));}
 data.step=data.courses.Count==0?0:Math.Max(0,Math.Min(data.courses[data.current].resume,data.courses[data.current].lessons.Count-1));
 WriteDisk(data,true);db=data;managing=false;LibraryView();Notice(restore?"Course restored":"Course archived");}
 void RestoreLibrary(string text,bool portable=false){
 var data=json.Deserialize<Library>(text);
 if(data==null||data.courses==null||data.courses.Count>6||text.IndexOf("\"courses\"",StringComparison.Ordinal)<0)throw new Exception("Choose a Brightstep library backup.");
 foreach(var item in data.courses.Concat(data.archive)){if(portable)MaterialCheck(item,true);Check(item);}
 if(data.current<0||data.current>=Math.Max(1,data.courses.Count)||data.step<0||data.step>=(data.courses.Count==0?1:data.courses[data.current].lessons.Count))throw new Exception("Invalid backup position.");
 if(!testing&&MessageBox.Show("Replace your library with "+data.courses.Count+" active courses and "+data.archive.Count+" archived?\n"+String.Join("\n",data.courses.Select(c=>c.title))+"\nBack up current work first.","Restore",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
 WriteDisk(data,true);db=data;removed=null;LibraryView();}
 void Study(){
 Start("Across courses");
 var tools=Row(page);Btn(tools,"← Courses",LibraryView);
 Btn(tools,"Updates & uninstall",Maintenance,"#EFEFF2",ink);
 Btn(tools,"Notifications",Alerts,"#EFEFF2",ink);Btn(tools,"Week",()=>Week(DateTime.Today),pink);Btn(tools,"Versions",VersionList,"#EFEFF2",ink);
 Btn(tools,"Back up library",()=>{var d=new SaveFileDialog{FileName="Brightstep-backup.json",Filter="JSON|*.json"};if(d.ShowDialog()==true){File.WriteAllText(d.FileName,Backup(db));Notice("Backup saved");}},"#EFEFF2",ink);
 Btn(tools,"Restore backup",()=>{var d=new OpenFileDialog{Filter="JSON|*.json"};if(d.ShowDialog()==true)RestoreLibrary(File.ReadAllText(d.FileName),true);},"#EFEFF2",ink);
 if(removed!=null)Btn(tools,"Undo course removal",()=>{RequireSlot(db);db.courses.Add(removed);Save();removed=null;LibraryView();},pink);
 var q=Field(page,"Search courses, activities, notes and work","");
 var row=Row(page);var budget=new ComboBox{ItemsSource=new[]{"Any time","5 min","10 min","20 min","45 min"},SelectedIndex=0,FontSize=16,Padding=new Thickness(9),Margin=new Thickness(0,0,12,0)};row.Children.Add(budget);
 var all=new CheckBox{Content="Include done",Foreground=Paint(ink),Margin=new Thickness(0,11,12,0),FontSize=16};row.Children.Add(all);
 var one=new CheckBox{Content="One per course",IsChecked=true,Foreground=Paint(ink),Margin=new Thickness(0,11,12,0),FontSize=16};row.Children.Add(one);
 var matches=Box(page);
 Action first=null;
 Btn(row,"Pick one",()=>{if(first!=null)first();else Notice("No unfinished activities match.");},pink);
 Action refresh=()=>{matches.Children.Clear();first=null;int limit=new[]{1440,5,10,20,45}[budget.SelectedIndex];
 foreach(var entry in db.courses){var target=entry;
 var arranged=target.lessons.OrderBy(a=>a.done).ThenBy(a=>target.lessons.ElementAtOrDefault(target.resume)==a?0:1);
 foreach(var item in arranged){var activity=item;
 if(activity.minutes>limit||(activity.done&&all.IsChecked!=true)||String.Join(" ",target.title,activity.unit,activity.title,activity.notes,activity.work,activity.instructions,activity.url,activity.type).IndexOf(q.Text.Trim(),StringComparison.OrdinalIgnoreCase)<0)continue;
 Action open=()=>{db.current=db.courses.IndexOf(target);db.step=target.lessons.IndexOf(activity);Save();FocusView();};
 if(first==null&&!activity.done)first=open;
 Btn(matches,(activity.done?"✓  ":"")+target.title+"   /   "+activity.title+"    ·    "+activity.minutes+" min",open,"#F6F6F8",ink).HorizontalContentAlignment=HorizontalAlignment.Left;if(one.IsChecked==true)break;}}
 if(matches.Children.Count==0)Label(matches,"No matches. Try another filter.",17,Muted);};
 q.TextChanged+=(o,e)=>refresh();one.Click+=(o,e)=>refresh();all.Click+=(o,e)=>refresh();budget.SelectionChanged+=(o,e)=>refresh();refresh();}
}

