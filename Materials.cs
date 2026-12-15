using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

public class ResourceLink { public string name,url; }
public class Attachment { public string name,sha256,data; }
partial class Brightstep {
 static string Day(DateTime d){return d.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);}
 static DateTime ParseDay(string s){return DateTime.ParseExact(s,"yyyy-MM-dd",CultureInfo.InvariantCulture);}
 static DateTime Monday(DateTime d){return d.Date.AddDays(-(((int)d.DayOfWeek+6)%7));}
 static string DiskPdf(string hash){
 if(hash==null||!Regex.IsMatch(hash,@"\A[a-f0-9]{64}\z"))throw new Exception("Invalid PDF identifier.");
 return Path.Combine(folder,"pdf",hash+".pdf");}
 static string HashPdf(byte[] b){
 if(b.Length<5||System.Text.Encoding.ASCII.GetString(b,0,5)!="%PDF-")throw new Exception("Choose a PDF document.");
 using(var h=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(h.ComputeHash(b)).Replace("-","").ToLowerInvariant();}
 static Attachment AddPdf(string name,byte[] b,string expected=null){
 var id=HashPdf(b);
 if(expected!=null&&expected!=id)throw new Exception("PDF checksum mismatch.");
 if(String.IsNullOrWhiteSpace(name)||!name.EndsWith(".pdf",StringComparison.OrdinalIgnoreCase)||name.IndexOfAny(new[]{'/','\\','\0'})>=0)throw new Exception("Invalid PDF name.");
 Directory.CreateDirectory(Path.Combine(folder,"pdf"));
 var path=DiskPdf(id);
 if(!File.Exists(path)){var tmp=Path.Combine(folder,"pdf",Guid.NewGuid().ToString("N")+".tmp");File.WriteAllBytes(tmp,b);File.Move(tmp,path);}
 return new Attachment{name=name,sha256=id};}
 static byte[] ReadPdf(Attachment a){
 var b=File.ReadAllBytes(DiskPdf(a.sha256));if(HashPdf(b)!=a.sha256)throw new Exception("PDF checksum mismatch.");return b;}
 static void MaterialCheck(Course c,bool portable=false,bool store=true){
 var ids=new HashSet<string>();
 foreach(var l in c.lessons){
 if(String.IsNullOrEmpty(l.id))l.id=Guid.NewGuid().ToString("N");
 if(!Regex.IsMatch(l.id,@"\A[A-Za-z0-9_-]{1,100}\z")||!ids.Add(l.id))throw new Exception("Activity IDs must be unique.");
 if(!String.IsNullOrEmpty(l.planned))ParseDay(l.planned);
 if(l.links==null||l.attachments==null)throw new Exception("Use arrays for links and attachments.");
 foreach(var r in l.links)if(r==null||String.IsNullOrWhiteSpace(r.name)||!Link(r.url))throw new Exception("Check resource names and links in "+l.title);
 foreach(var a in l.attachments){
 if(a==null||String.IsNullOrWhiteSpace(a.name)||!a.name.EndsWith(".pdf",StringComparison.OrdinalIgnoreCase)||a.name.IndexOfAny(new[]{'/','\\','\0'})>=0)throw new Exception("Invalid PDF name.");
 DiskPdf(a.sha256);
 if(a.data!=null){
 var b=Convert.FromBase64String(a.data);
 if(HashPdf(b)!=a.sha256)throw new Exception("PDF checksum mismatch.");
 if(store)AddPdf(a.name,b,a.sha256);
 a.data=null;}
 else if(portable)throw new Exception("PDF missing from course. Export again with attachments.");}}}
 static Course ReadCourse(string text,bool store=true,Course prior=null){
 var c=json.Deserialize<Course>(text);
 if(c==null||c.lessons==null||c.lessons.Any(l=>l==null))throw new Exception("Invalid course.");
 if(prior!=null)foreach(var l in c.lessons.Where(x=>String.IsNullOrEmpty(x.id))){
 var matches=prior.lessons.Where(x=>x.title==l.title&&x.unit==l.unit).ToArray();
 if(matches.Length==1&&c.lessons.Count(x=>x.title==l.title&&x.unit==l.unit)==1)l.id=matches[0].id;}
 MaterialCheck(c,true,store);Check(c);return c;}
 static void Embed(Course c,bool files){
 foreach(var l in c.lessons){
 if(!files)l.attachments.Clear();
 else foreach(var a in l.attachments)a.data=Convert.ToBase64String(ReadPdf(a));}}
 static string Package(Course c,bool files,bool personal=false){
 var copy=Clone(c);Embed(copy,files);
 if(!personal)return json.Serialize(new {copy.title,copy.overview,lessons=copy.lessons.Select(l=>new{l.id,l.unit,l.title,l.type,l.instructions,l.minutes,l.rubric,l.url,l.links,l.attachments}).ToArray()});
 var output=json.Deserialize<Dictionary<string,object>>(json.Serialize(copy));output.Remove("resume");return json.Serialize(output);}
 static string Backup(Library source){
 var copy=Clone(source);foreach(var c in copy.courses.Concat(copy.archive))Embed(c,true);return json.Serialize(copy);}
 static string HistoryDir {get{return Path.Combine(folder,"versions");}}
 static string[] Versions(){return !Directory.Exists(HistoryDir)?new string[0]:Directory.GetFiles(HistoryDir,"*.json").Select(Path.GetFileName).Where(x=>Regex.IsMatch(x,@"^\d{8}-\d{6}-[a-f0-9]{8}\.json$")).OrderByDescending(x=>x).ToArray();}
 static void Snapshot(string old,bool force){
 if(old==null||testing)return;
 var list=Versions();var now=DateTime.UtcNow;
 if(!force&&list.Length>0&&list[0].StartsWith(now.ToString("yyyyMMdd-HH",CultureInfo.InvariantCulture)))return;
 Directory.CreateDirectory(HistoryDir);
 var path=Path.Combine(HistoryDir,now.ToString("yyyyMMdd-HHmmss",CultureInfo.InvariantCulture)+"-"+Guid.NewGuid().ToString("N").Substring(0,8)+".json");
 File.WriteAllText(path+".tmp",old);File.Move(path+".tmp",path);
 foreach(var id in list.Skip(29))File.Delete(Path.Combine(HistoryDir,id));}
 static string ReadVersion(string name){
 if(!Versions().Contains(name))throw new Exception("Choose a listed version.");
 return File.ReadAllText(Path.Combine(HistoryDir,name));}
 static Course Merge(Course old,Course incoming,out string report){
 var result=Clone(incoming);var kept=new HashSet<string>();var lines=new List<string>();
 var current=old.lessons.ElementAtOrDefault(old.resume);
 foreach(var l in result.lessons){
 var match=old.lessons.FirstOrDefault(x=>x.id==l.id);
 l.done=false;l.notes=l.feedback=l.work=l.planned="";l.steps=new List<string>();l.score=null;
 if(match==null){lines.Add("+  "+l.title);continue;}
 kept.Add(l.id);
 l.done=match.done;l.score=match.score;l.notes=match.notes;l.work=match.work;l.feedback=match.feedback;l.steps=match.steps;l.planned=match.planned;
 foreach(var pdf in match.attachments)if(!l.attachments.Any(a=>a.sha256==pdf.sha256))l.attachments.Add(pdf);
 lines.Add(match.title==l.title?"✓  "+l.title:match.title+" → "+l.title);}
 foreach(var l in old.lessons.Where(x=>!kept.Contains(x.id))){lines.Add("Keep  ·  "+l.title);result.lessons.Add(l);}
 result.resume=Math.Max(0,result.lessons.FindIndex(x=>current!=null&&x.id==current.id));
 report=kept.Count+" matched   ·   "+(incoming.lessons.Count-kept.Count)+" new   ·   "+(old.lessons.Count-kept.Count)+" retained\n"+String.Join("\n",lines);
 Check(result);return result;}
 static object ExtraCommand(string[] a,Library data,Course target,int ci){
 switch(a[0]){
 case "export":var output=Package(target,a.Contains("--pdfs"));using(var f=new StreamWriter(new FileStream(a[2],FileMode.CreateNew,FileAccess.Write)))f.Write(output);return new{saved=a[2]};
 case "preview":case "update":{
 string report;var updated=Merge(target,ReadCourse(File.ReadAllText(a[2]),a[0]=="update",target),out report);
 if(a[0]=="update"){data.courses[ci]=updated;if(data.current==ci)data.step=updated.resume;WriteDisk(data,true);}
 return new{report,applied=a[0]=="update"};}
 default:var l=target.lessons[int.Parse(a[2])-1];
 if(a[0]=="plan")l.planned=a[3]=="clear"?"":Day(ParseDay(a[3]));
 else if(a[0]=="link")l.links.Add(new ResourceLink{name=a[3],url=a[4]});
 else if(a[0]=="attach")l.attachments.Add(AddPdf(Path.GetFileName(a[3]),File.ReadAllBytes(a[3])));
 else throw new Exception("Unknown command");
 Check(target);WriteDisk(data);return new{l.id,l.links,l.attachments,l.planned};}}
 static object WeekItems(Library db,string date){
 var start=Monday(ParseDay(date));
 return db.courses.SelectMany((c,i)=>c.lessons.Select((l,j)=>new{course=i+1,position=j+1,l.id,l.title,l.minutes,l.planned,l.done})).Where(l=>!String.IsNullOrEmpty(l.planned)&&ParseDay(l.planned)>=start&&ParseDay(l.planned)<start.AddDays(7)).OrderBy(l=>l.planned).ToArray();}
}
