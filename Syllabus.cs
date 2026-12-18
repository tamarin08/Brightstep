using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

partial class Brightstep {
 static string Stats(Course c){
 long m=c.lessons.Sum(x=>(long)x.minutes);
 return c.lessons.Count+(c.lessons.Count==1?" activity":" activities")+"  ·  "+(m<60?m+" min":m/60+" hr "+m%60+" min");}
 static string Module(Lesson l){return String.IsNullOrWhiteSpace(l.unit)?"Activities":l.unit;}
 static string Encode(string text){return System.Net.WebUtility.HtmlEncode(text??"");}
 static string Html(Course c,bool files=false){
 Check(c);
 string css;
 using(var r=new StreamReader(typeof(Brightstep).Assembly.GetManifestResourceStream("syllabus.css")))css=r.ReadToEnd();
 var h=new StringBuilder("<!doctype html><html lang=\"en\"><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\"><title>");
 h.Append(Encode(c.title)+"</title><style>"+css+"</style><header><small>Brightstep   /   Syllabus</small><h1>"+Encode(c.title)+"</h1>"+Stats(c)+"<p>"+Encode(c.overview)+"</p></header>");
 string unit=null;int i=0;
 foreach(var l in c.lessons){
 if(unit!=Module(l)){unit=Module(l);h.Append("<h2>"+Encode(unit)+"</h2>");}
 h.Append("<article><small>"+(++i)+" · "+Encode(l.type)+" · "+l.minutes+" min</small><h3>"+Encode(l.title)+"</h3><p>"+Encode(l.instructions)+"</p>");
 if(!String.IsNullOrWhiteSpace(l.rubric))h.Append("<aside><b>Self-check</b>  "+Encode(l.rubric)+"</aside>");
 if(Link(l.url)){var u=new Uri(l.url);h.Append("<a rel=\"noreferrer\" href=\""+Encode(u.AbsoluteUri)+"\">Open "+Encode(u.Host)+" ↗</a>");}
 foreach(var r in l.links)h.Append("<br><a rel=\"noreferrer\" href=\""+Encode(r.url)+"\">"+Encode(r.name)+" ↗</a>");
 if(files)foreach(var a in l.attachments)h.Append("<br><a download=\""+Encode(a.name)+"\" href=\"data:application/pdf;base64,"+Convert.ToBase64String(ReadPdf(a))+"\">"+Encode(a.name)+" (PDF)</a>");
 h.Append("</article>");}
 return h.Append("</html>").ToString();}
 static string Shared(Course c){
 return Package(c,false);}
 void Export(){
 Start("Share & export");
 Btn(Row(page),"← Today",Home,"#EFEFF2",ink);
 Label(page,course.title,26,ink,14);
 Label(page,"Share the course outline, instructions, links and success criteria. Check your lesson text before sharing.",17,Muted,8);
 var row=Row(page);
 Btn(row,"Share course",()=>WriteCourse("brightstep"),pink);
 Btn(row,"Syllabus HTML",()=>WriteCourse("html"),"#EFEFF2",ink);
 Btn(row,"Course JSON",()=>WriteCourse("json"),"#EFEFF2",ink);
 Label(page,"Use .brightstep for another learner, HTML for a browser or printout, and JSON for an editor. Links need internet access.",15,Muted,5);
 Label(page,"Private copy",23,ink,26);
 Label(page,"Includes your work, notes, checklists, feedback, grades and progress for this course.",16,Muted,6);
 Btn(Row(page),"Save personal copy",()=>WriteCourse("personal"),"#EFEFF2",ink);}
 void WriteCourse(string mode){
 bool personal=mode=="personal";string ext=personal?"json":mode;
 var d=new SaveFileDialog{Filter=ext+" files|*."+ext,DefaultExt="."+ext,FileName=(personal?"private-course":mode=="html"?"syllabus":"course")+"."+ext};
 if(d.ShowDialog()!=true)return;
 bool files=false;
 var names=course.lessons.SelectMany(x=>x.attachments).Select(a=>a.name).Distinct().ToArray();
 if(names.Length>0){
 var answer=MessageBox.Show("Include these PDF files? Only share files you have permission to distribute.\n"+String.Join("\n",names),"Include PDFs",MessageBoxButton.YesNoCancel,MessageBoxImage.Question,MessageBoxResult.No);
 if(answer==MessageBoxResult.Cancel)return;files=answer==MessageBoxResult.Yes;}
 var data=mode=="html"?Html(course,files):Package(course,files,personal);
 File.WriteAllText(d.FileName,data);Notice("Saved "+Path.GetFileName(d.FileName));}
 static string Readiness(Lesson l){
 var gaps=new System.Collections.Generic.List<string>();
 if(String.IsNullOrWhiteSpace(l.instructions))gaps.Add("no instructions");
 if(l.type=="reading"&&String.IsNullOrWhiteSpace(l.url)&&l.links.Count==0&&l.attachments.Count==0)gaps.Add("no linked reading or PDF");
 if(new[]{"assignment","project","quiz"}.Contains(l.type)&&String.IsNullOrWhiteSpace(l.rubric))gaps.Add("no self-check");
 return String.Join(" · ",gaps);}
 void Syllabus(){Outline(course,false);}
 void Outline(Course c,bool incoming){
 Start(incoming?"Review course":"Syllabus");
 var row=Row(page);
 if(incoming){
 Btn(row,"Add course",()=>{RequireSlot(db);db.courses.Add(c);db.current=db.courses.Count-1;db.step=Math.Max(0,c.lessons.FindIndex(l=>!l.done));Save();Home();},pink);
 Btn(row,"Edit first",()=>Edit(null,c),"#EFEFF2",ink);
 Btn(row,"Cancel",LibraryView,"#EFEFF2",ink);}
 else{
 Btn(row,"← Today",Home,"#EFEFF2",ink);
 Btn(row,"Edit course",()=>Edit(c),"#EFEFF2",ink);
 Btn(row,"Update from file",ReviewUpdate,"#EFEFF2",ink);
 Btn(row,"Save HTML",()=>WriteCourse("html"),pink);
 Btn(row,"Share & export",Export,"#EFEFF2",ink);}
 Label(page,c.title,30,ink,16);
 Label(page,Stats(c)+"  ·  "+c.lessons.Count(l=>l.done)+" complete",16,Muted,6);
 if(!String.IsNullOrWhiteSpace(c.overview))Label(page,c.overview,18,ink,12);
 var gaps=c.lessons.Select(Readiness).ToArray();
 var units=c.lessons.GroupBy(Module).ToList();
 var uncheckedUnits=units.Where(group=>!group.Any(a=>a.type=="quiz"||a.type=="assignment"||a.type=="project"||a.type=="review"||!String.IsNullOrWhiteSpace(a.rubric))).Select(g=>g.Key).ToList();
 var hints=new StackPanel();int flagged=gaps.Count(g=>g.Length>0);

 var disclosure=new Expander{Header=new TextBlock{Text="Course check   ·   "+flagged+" flagged   ·   "+(units.Count-uncheckedUnits.Count)+"/"+units.Count+" units with practice",TextWrapping=TextWrapping.Wrap,Foreground=Paint(ink)},Foreground=Paint(ink),FontSize=15,Content=hints,Margin=Gap(12)};
 page.Children.Add(disclosure);
 Label(hints,"Suggestions only. Inline readings are fine. Links and academic accuracy have not been verified.",14,Muted,5);
 if(uncheckedUnits.Count>0)Label(hints,"No practice or self-check   ·   "+String.Join(", ",uncheckedUnits),15,ink,6);
 for(int j=0;j<gaps.Length;j++)if(gaps[j]!="")Label(hints,(j+1)+". "+c.lessons[j].title+"   ·   "+gaps[j],15,ink,5);
 string unit=null;int i=0;
 foreach(var l in c.lessons){
 if(unit!=Module(l)){unit=Module(l);Label(page,unit,24,pink,22);}
 int idx=i++;
 var block=Box(page,"#F6F6F8",16);var frame=(Border)block.Parent;frame.Margin=Gap(10);frame.CornerRadius=new CornerRadius(radius);
 Label(block,(l.done?"✓  ":"")+(idx+1)+"   /   "+l.type+"  ·  "+l.minutes+" min",14,Muted);
 Label(block,l.title,21,ink,3).FontWeight=FontWeights.SemiBold;
 if(!String.IsNullOrWhiteSpace(l.instructions))Label(block,l.instructions,16,ink,8);
 if(!String.IsNullOrWhiteSpace(l.rubric))Label(block,"Self-check   ·   "+l.rubric,15,Muted,8);
 if(Link(l.url))Label(block,l.url,14,Muted,6);
 if(incoming){foreach(var r in l.links)Label(block,r.name+" · "+r.url,14,Muted,4);foreach(var f in l.attachments)Label(block,f.name+"  (PDF)",14,Muted,4);}else MaterialButtons(block,l);
 if(!incoming)Btn(Row(block,9),l.done?"Review":"Open activity",()=>{db.step=idx;Save();FocusView();},pink, "White",14);}}
 void Import(){
 Start("Import course");
 Label(page,"Choose a Brightstep or JSON file. Review the syllabus before adding it to your library.",17,Muted,12);
 var row=Row(page);
 Btn(row,"Choose course file",()=>{
 var d=new OpenFileDialog{Filter="Courses|*.brightstep;*.json"};
 if(d.ShowDialog()==true)ReviewCourse(File.ReadAllText(d.FileName));},pink);
 Btn(row,"Cancel",LibraryView,"#EFEFF2",ink);
 Label(page,"Paste a course instead",22,ink,24);
 var t=Field(page,"Course JSON","",145);
 row=Row(page);
 Btn(row,"Review course",()=>ReviewCourse(t.Text),pink);
 Btn(row,"Copy AI prompt",()=>{Clipboard.SetText(prompt);Notice("Prompt copied");},"#EFEFF2",ink);
 Btn(row,"AI guide",Explain,"#EFEFF2",ink);}
 void ReviewCourse(string text){
 var raw=text.Trim().TrimStart('\uFEFF');
  if(raw.StartsWith("```")&&raw.EndsWith("```"))raw=raw.Substring(raw.IndexOf('\n')+1).TrimEnd('`').Trim();
 var c=ReadCourse(raw);Outline(c,true);}
}
