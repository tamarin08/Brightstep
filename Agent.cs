using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

partial class Brightstep {
 static string revision;
 static void RequireSlot(Library data){if(data.courses.Count>=6)throw new Exception("All six course slots are in use. Archive a course to make room.");}
 static string Guide(){using(var reader=new StreamReader(typeof(Brightstep).Assembly.GetManifestResourceStream("guide.md")))return reader.ReadToEnd();}

 static string ReadDisk(){return File.Exists(file)?File.ReadAllText(file):null;}
 static Library Load(){
 Directory.CreateDirectory(folder);revision=ReadDisk();
 var data=revision==null?new Library():json.Deserialize<Library>(revision);
 if(data.courses.Count>0 && json.Serialize(data.courses[0])==json.Serialize(Sample()) && data.courses[0].title=="Everyday algebra" && !data.initialized){
 data.courses.RemoveAt(0);if(data.current>0)data.current--;else data.step=0;}
 foreach(var c in data.courses.Concat(data.archive)){
 using(var hash=System.Security.Cryptography.SHA256.Create()){
 var prefix=BitConverter.ToString(hash.ComputeHash(System.Text.Encoding.UTF8.GetBytes(c.title??""))).Replace("-","").Substring(0,16).ToLowerInvariant();
 for(int i=0;i<c.lessons.Count;i++)if(String.IsNullOrEmpty(c.lessons[i].id))c.lessons[i].id="legacy-"+prefix+"-"+(i+1);}
 Check(c);}
 data.initialized=true;return data;}
 static void WriteDisk(Library data,bool force=false){
 using(var gate=new Mutex(false,"Local\\BrightstepWrite")){
 try{if(!gate.WaitOne(5000))throw new Exception("Library busy.");}catch(AbandonedMutexException){}
 try{
 if(revision!=ReadDisk())throw new Exception("The library changed. Copy any unsaved work, then reopen Brightstep and retry.");
 if(data.courses.Count>0)data.courses[data.current].resume=data.step;
 Snapshot(revision,force);var content=json.Serialize(data);
 File.WriteAllText(file+".tmp",content);
 if(File.Exists(file))File.Replace(file+".tmp",file,file+".bak");else File.Move(file+".tmp",file);
 revision=content;
 }finally{gate.ReleaseMutex();}}}
 static object Execute(string[] a){
 var cmd=a.Length==0?"help":a[0];
 if(cmd=="guide")return new{guide=Guide()};
 if(cmd=="help")return new {commands=new[]{"guide","list","show COURSE","next COURSE","validate FILE","import FILE","insert COURSE POSITION LESSON_FILE","done COURSE POSITION","undo COURSE POSITION","note COURSE POSITION TEXT_FILE","work COURSE POSITION TEXT_FILE","grade COURSE POSITION SCORE [FEEDBACK_FILE]","summary COURSE","link COURSE POSITION NAME URL","attach COURSE POSITION PDF","export COURSE FILE [--pdfs]","preview COURSE FILE","update COURSE FILE","plan COURSE POSITION DATE|clear","week DATE","versions","restore VERSION --confirm"},indices="1-based. Read list and show before edits.",example=Sample()};
 if(cmd=="validate"){ReadCourse(File.ReadAllText(a[1]),false);return new{valid=true};}
 var data=Load();
 if(cmd=="versions")return Versions();
 if(cmd=="restore"){
 var snapshot=json.Deserialize<Library>(ReadVersion(a[1]));
 if(!a.Contains("--confirm"))return new{courses=snapshot.courses.Select(c=>c.title).ToArray(),archived=snapshot.archive.Count};
 foreach(var c in snapshot.courses.Concat(snapshot.archive))Check(c);
 WriteDisk(snapshot,true);return new{restored=true};}
 if(cmd=="week")return WeekItems(data,a.Length>1?a[1]:Day(DateTime.Today));
 if(cmd=="list")return data.courses.Select((c,i)=>new{course=i+1,c.title,total=c.lessons.Count,completed=c.lessons.Count(x=>x.done)}).ToArray();
 if(cmd=="import"){
 RequireSlot(data);
 var input=ReadCourse(File.ReadAllText(a[1]));
 if(data.courses.Any(c=>String.Equals(c.title,input.title,StringComparison.OrdinalIgnoreCase)))throw new Exception("Title already exists. Choose a unique title.");
 data.current=data.courses.Count;data.courses.Add(input);data.step=0;WriteDisk(data);return new{course=data.current+1,input.title};}
 int ci=int.Parse(a[1])-1;
 var target=data.courses[ci];
 if(new[]{"plan","link","attach","export","preview","update"}.Contains(cmd))return ExtraCommand(a,data,target,ci);
 if(cmd=="show")return target;
 if(cmd=="summary")return new {target.title,average=target.lessons.Average(x=>(double?)x.score),activities=target.lessons.Select((x,i)=>new{position=i+1,x.id,x.planned,x.unit,x.type,x.title,x.done,x.score}).ToArray()};
 if(cmd=="next"){int n=target.lessons.FindIndex(l=>!l.done);return new{position=n+1,lesson=n<0?null:target.lessons[n]};}
 int pos=int.Parse(a[2])-1;
 switch(cmd){
 case "insert":
 var part=json.Deserialize<Lesson>(File.ReadAllText(a[3]));MaterialCheck(new Course{lessons={part}},true);target.lessons.Insert(pos,part);if(pos<=target.resume)target.resume++;Check(target);
 if(ci==data.current&&pos<=data.step)data.step++;break;
 case "work":target.lessons[pos].work=File.ReadAllText(a[3]);break;
 case "grade":
 target.lessons[pos].score=a[3]=="clear"?(int?)null:int.Parse(a[3]);
 if(a.Length>4)target.lessons[pos].feedback=File.ReadAllText(a[4]);Check(target);break;
 case "note":target.lessons[pos].notes=File.ReadAllText(a[3]);break;
 case "done":case "undo":
 target.lessons[pos].done=cmd=="done";
 if(ci==data.current)data.step=cmd=="undo"?pos:Math.Max(0,target.lessons.FindIndex(x=>!x.done));break;
 default:throw new Exception("Unknown command. Run help.");}
 WriteDisk(data);return new{course=ci+1,position=pos+1,lesson=target.lessons[pos]};}
 public static int AgentMain(string[] a){
 #if TEST
 folder=Path.Combine(Environment.CurrentDirectory,"testLibrary");file=Path.Combine(folder,"library.json");
 #endif
 Console.OutputEncoding=new UTF8Encoding(false);
 try{Console.WriteLine(json.Serialize(Execute(a)));return 0;}
 catch(Exception ex){Console.WriteLine(json.Serialize(new{error=ex.Message}));return 1;}}
}
class AgentCLI {
 [STAThread] static int Main(string[] args){return Brightstep.AgentMain(args);}
}
