using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Diagnostics;
using Microsoft.Win32;

partial class Brightstep {
 static void MaterialButtons(Panel p,Lesson l){
 if(!String.IsNullOrEmpty(l.planned)&&!l.done)Label(p,"Planned for "+ParseDay(l.planned).ToString("ddd, d MMM"),15,Muted,8);
 if(l.links.Count+l.attachments.Count==0)return;
 var row=Row(p,8);
 foreach(var r in l.links)Btn(row,r.name+" ↗",()=>Process.Start(new ProcessStartInfo(new Uri(r.url).AbsoluteUri){UseShellExecute=true}),"#EFEFF2",ink,14).ToolTip=r.url;
 foreach(var f in l.attachments)Btn(row,"PDF  ·  "+f.name,()=>{
 ReadPdf(f);Process.Start(new ProcessStartInfo(DiskPdf(f.sha256)){UseShellExecute=true});},"#EFEFF2",ink,14);}
 static void EditMaterials(Panel p,Lesson x,Action persist){
 var row=Row(p,8);var list=Box(p);
 Action draw=null;
 draw=()=>{
 list.Children.Clear();
 foreach(var r in x.links){
 var line=Row(list,4);Btn(line,"Remove",()=>{x.links.Remove(r);persist();draw();},"#EFEFF2",ink,13);
 var name=Field(list,"Link name",r.name);name.TextChanged+=(o,e)=>{r.name=name.Text;persist();};
 var url=Field(list,"Link URL",r.url);url.TextChanged+=(o,e)=>{r.url=url.Text.Trim();persist();};}
 foreach(var f in x.attachments){
 var line=Row(list,4);Btn(line,"Remove",()=>{x.attachments.Remove(f);persist();draw();},"#EFEFF2",ink,13);
 Label(line,"PDF   ·   "+f.name,14,Muted,6);}};
 Btn(row,"+ Named link",()=>{x.links.Add(new ResourceLink{name="",url=""});persist();draw();},"#EFEFF2",ink,14);
 Btn(row,"+ Attach PDFs",()=>{
 var d=new OpenFileDialog{Filter="PDF documents|*.pdf",Multiselect=true};
 if(d.ShowDialog()!=true)return;
 var additions=d.FileNames.Select(path=>AddPdf(Path.GetFileName(path),File.ReadAllBytes(path))).ToList();
 foreach(var a in additions)if(!x.attachments.Any(f=>f.sha256==a.sha256))x.attachments.Add(a);
 persist();draw();},"#EFEFF2",ink,14);
 draw();}
 void ReviewUpdate(){
 var d=new OpenFileDialog{Filter="Courses|*.brightstep;*.json"};if(d.ShowDialog()!=true)return;
 string report;var updated=Merge(course,ReadCourse(File.ReadAllText(d.FileName),true,course),out report);
 Start("Review update");
 Label(page,course.title+"   →   "+updated.title,24,ink,12);
 Label(page,"Matching IDs keep work, grades, plans and PDFs. Unmatched old activities stay at the end. A version is saved first.",16,Muted,8);
 Label(page,report,17,ink,16);
 var row=Row(page);Btn(row,"Apply update",()=>{
 var next=Clone(db);next.courses[next.current]=updated;next.step=updated.resume;WriteDisk(next,true);db=next;Syllabus();},pink);
 Btn(row,"Cancel",Syllabus,"#EFEFF2",ink);}
 void VersionList(){
 Start("Backup history");Btn(Row(page),"← Study",Study,"#EFEFF2",ink);
 Label(page,"Up to 30 local versions. Restore replaces the library and saves the current version first. Use Back up library for a portable copy with PDFs.",16,Muted,14);
 if(Versions().Length==0)Label(page,"No earlier saves yet.",18,ink,18);
 foreach(var id in Versions()){
 var stamp=DateTime.ParseExact(id.Substring(0,15),"yyyyMMdd-HHmmss",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.AssumeUniversal);
 Btn(Row(page,6),"Review   ·   "+stamp.ToString("ddd, d MMM yyyy   HH:mm:ss"),()=>RestoreLibrary(ReadVersion(id)),"#EFEFF2",ink);}}
 void ScheduleDay(Lesson x,Action back){
 Start("Plan a day");Label(page,x.title,22,ink,16);
 var pick=new DatePicker{SelectedDate=String.IsNullOrEmpty(x.planned)?DateTime.Today:ParseDay(x.planned),FontSize=18,Margin=Gap(14)};
 page.Children.Add(pick);var row=Row(page);
 Action<string> set=day=>{x.planned=day;Save();back();};
 Btn(row,"Save day",()=>set(Day(pick.SelectedDate.Value)),pink);
 Btn(row,"Clear",()=>set(""),"#EFEFF2",ink);Btn(row,"Cancel",back,"#EFEFF2",ink);}
 void Week(DateTime date){
 var start=Monday(date);Start("My week");var row=Row(page);
 Btn(row,"← Study",Study,"#EFEFF2",ink);
 Btn(row,"‹ Previous",()=>Week(start.AddDays(-7)),"#EFEFF2",ink);
 Btn(row,"This week",()=>Week(DateTime.Today),pink);
 Btn(row,"Next ›",()=>Week(start.AddDays(7)),"#EFEFF2",ink);
 Label(page,"Choose a day for any unfinished activity. No deadlines or overdue alerts.",16,Muted,12);
 var all=db.courses.SelectMany(c=>c.lessons.Select(l=>new{c,l})).ToList();
 var available=all.Where(x=>!x.l.done).ToList();
 if(available.Count>0){
 var pick=Pick(page,available.Select(t=>t.c.title+"  /  "+t.l.title),0);
 var days=Row(page,8);
 for(int k=0;k<7;k++){var day=start.AddDays(k);
 Btn(days,day.ToString("ddd d"),()=>{available[pick.SelectedIndex].l.planned=Day(day);Save();Week(day);},"#EFEFF2",ink,14);}}
 for(int i=0;i<7;i++){
 var day=start.AddDays(i);var items=all.Where(t=>t.l.planned==Day(day)).ToList();
 Label(page,day.ToString("dddd, d MMM")+"   ·   "+items.Sum(t=>(long)t.l.minutes)+" min",19,day==DateTime.Today?pink:ink,14);
 foreach(var t in items){
 var line=Row(page,6);
 Btn(line,(t.l.done?"✓  ":"")+t.c.title+" / "+t.l.title,()=>{db.current=db.courses.IndexOf(t.c);db.step=t.c.lessons.IndexOf(t.l);Save();FocusView();},"#EFEFF2",ink);
 Btn(line,"Move or clear",()=>ScheduleDay(t.l,()=>Week(day)),"#EFEFF2",ink,14);}}}
}
