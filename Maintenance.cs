using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

partial class Brightstep {
 const string AppVersion="0.6.5";
 const string Releases="https://github.com/tamarin08/Brightstep/releases/";
 const string SetupName="Brightstep-Setup.exe";
 sealed class ReleaseAsset {
 public string name {get;set;}
 public string digest {get;set;}
 public long size {get;set;}
 }
 sealed class ReleaseInfo {
 public string tag_name {get;set;}
 public ReleaseAsset[] assets {get;set;}
 public bool prerelease {get;set;}
 public bool draft {get;set;}
 public ReleaseAsset Setup(){
 if(draft||prerelease||!Regex.IsMatch(tag_name??"",@"\Av\d+\.\d+\.\d+\z"))throw new Exception("No valid stable release found.");
 if(new Version(tag_name.Substring(1))<=new Version(AppVersion))return null;
 var a=assets==null?null:assets.FirstOrDefault(x=>x.name==SetupName);
 if(a==null||a.size<=0||a.size>100000000||!Regex.IsMatch(a.digest??"",@"\Asha256:[0-9a-f]{64}\z"))throw new Exception("This release has no verifiable Windows installer.");
 return a;}
 }
 static HttpClient UpdateClient(){
 var client=new HttpClient{Timeout=TimeSpan.FromSeconds(90),MaxResponseContentBufferSize=100000000};
 client.DefaultRequestHeaders.UserAgent.ParseAdd("Brightstep/"+AppVersion);
 return client;}
 static void VerifyInstaller(Stream stream,ReleaseAsset asset){
 using(var hash=SHA256.Create()){
 var digest="sha256:"+BitConverter.ToString(hash.ComputeHash(stream)).Replace("-","").ToLowerInvariant();
 if(stream.Length!=asset.size||asset.digest!=digest)throw new Exception("Installer verification failed. Nothing was launched.");}}
 static string InstallFolder {get{return AppDomain.CurrentDomain.BaseDirectory;}}
 static string Remover {get{return Path.Combine(InstallFolder,"unins000.exe");}}
 static void WriteArchive(string path,Library data){
 if(Path.GetFullPath(path).StartsWith(Path.GetFullPath(InstallFolder),StringComparison.OrdinalIgnoreCase))throw new Exception("Save outside the program folder.");
 var payload=Backup(data);
 using(var f=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None))
 using(var w=new StreamWriter(f)){w.Write(payload);w.Flush();f.Flush(true);}
 if(File.ReadAllText(path)!=payload)throw new Exception("Archive verification failed.");
 }
 static void MaintenanceTests(Library data){
 var archive=Path.Combine(folder,"test-archive.json");
 WriteArchive(archive,data);
 var restored=json.Deserialize<Library>(File.ReadAllText(archive));
 if(restored.courses.Count!=data.courses.Count||restored.courses[0].lessons[data.step].notes!="saved")throw new Exception("Archive test failed.");
 bool protectedFile=false;
 try{WriteArchive(archive,data);}catch(IOException){protectedFile=true;}
 if(!protectedFile)throw new Exception("Overwrote archive.");
 File.Delete(archive);
 var asset=new ReleaseAsset{name=SetupName,size=3,digest="sha256:ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad"};
 var info=new ReleaseInfo{tag_name="v99.1.0",assets=new[]{asset}};
 if(info.Setup()!=asset)throw new Exception("Update not found.");
 info.tag_name="v"+AppVersion;
 if(info.Setup()!=null)throw new Exception("Update comparison failed.");
 VerifyInstaller(new MemoryStream(new byte[]{97,98,99}),asset);
 try{VerifyInstaller(new MemoryStream(new byte[]{97,98,100}),asset);}
 catch{return;}
 throw new Exception("Bad installer accepted.");}
 void CheckCurrent(){
 FlushWriting();
 if(ReadDisk()!=revision)throw new Exception("Library changed. Reopen Brightstep before continuing.");}
 static bool ConfirmMaintenance(string text){
 return MessageBox.Show(text,"Brightstep",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes;}
 void UninstallApp(bool archive){
 CheckCurrent();
 var installed=File.Exists(Remover)&&File.Exists(Path.ChangeExtension(Remover,"dat"));
 if(!ConfirmMaintenance((archive?"Save a private library archive, then ":"")+(installed?"open the Brightstep uninstaller?":"show the portable program in Explorer and exit? Remove only the program files manually.")+"\nYour local library will stay on this device."))return;
 if(archive){
 var dialog=new SaveFileDialog{FileName="Brightstep-library-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".json",Filter="Brightstep backup|*.json"};
 if(dialog.ShowDialog(this)!=true)return;
 CheckCurrent();WriteArchive(dialog.FileName,db);CheckCurrent();}
 if(installed)Process.Start(new ProcessStartInfo(Remover){UseShellExecute=true});
 else Process.Start("explorer.exe","/select,\""+Path.Combine(InstallFolder,"Brightstep.exe")+"\"");
 Application.Current.Shutdown();}
 void Maintenance(){
 Start("Updates & uninstall");
 var head=Row(page);Btn(head,"← Study",Study,"#EFEFF2",ink);
 Label(page,"Brightstep   ·   "+AppVersion,23,ink,16);
 var status=Label(page,"Check GitHub for a stable release. Your courses stay on this device.",16,Muted,9);
 var actions=Row(page);
 ReleaseInfo update=null;
 Button check=null,install=null;
 check=Btn(actions,"Check for updates",async ()=>{
 check.IsEnabled=false;install.Visibility=Visibility.Collapsed;
 status.Text="Checking GitHub…";
 try{
 using(var client=UpdateClient()){
 var text=await client.GetStringAsync("https://api.github.com/repos/tamarin08/Brightstep/releases/latest");
 update=new JavaScriptSerializer().Deserialize<ReleaseInfo>(text);
 if(update.Setup()==null)status.Text="No newer stable version available.";
 else{status.Text=update.tag_name+" available. Brightstep will verify the download and back up your library before opening Setup.";
 install.Visibility=Visibility.Visible;}}}
 catch(Exception ex){status.Text="Could not check for updates. "+ex.Message;}
 finally{check.IsEnabled=true;}} ,pink);
 install=Btn(actions,"Download & install",async ()=>{
 if(!ConfirmMaintenance("Download "+update.tag_name+" from GitHub, save a library backup and close Brightstep to start the unsigned Windows installer?"))return;
 var item=update.Setup();
 install.IsEnabled=check.IsEnabled=false;
 try{
 status.Text="Downloading and checking installer…";
 var dir=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"Brightstep-"+Guid.NewGuid().ToString("N")));
 var target=Path.Combine(dir.FullName,SetupName);
 using(var client=UpdateClient()){
 var bytes=await client.GetByteArrayAsync(Releases+"download/"+update.tag_name+"/"+SetupName);
 using(var stream=new FileStream(target,FileMode.CreateNew,FileAccess.Write,FileShare.None))stream.Write(bytes,0,bytes.Length);}
 if(!install.IsVisible)return;
 using(var stream=new FileStream(target,FileMode.Open,FileAccess.Read,FileShare.Read)){
 VerifyInstaller(stream,item);CheckCurrent();
 var backups=Directory.CreateDirectory(Path.Combine(folder,"updates"));
 WriteArchive(Path.Combine(backups.FullName,"before-"+update.tag_name+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".json"),db);
 CheckCurrent();
 Process.Start(new ProcessStartInfo(target,"/NORESTART"){UseShellExecute=true});}
 Application.Current.Shutdown();}
 catch(Exception ex){status.Text="Update stopped. "+ex.Message;}
 finally{install.IsEnabled=check.IsEnabled=true;}},pink);
 install.Visibility=Visibility.Collapsed;
 Btn(actions,"Release notes",()=>Process.Start(new ProcessStartInfo(Releases+"latest"){UseShellExecute=true}),"#EFEFF2",ink);
 Btn(actions,"Update backups",()=>Process.Start(new ProcessStartInfo(Directory.CreateDirectory(Path.Combine(folder,"updates")).FullName){UseShellExecute=true}),"#EFEFF2",ink);
 Label(page,"Remove Brightstep",22,ink,24);
 Label(page,"Both choices keep your local data. An archive adds a separate JSON copy of courses, archived courses, work, grades, notes and PDFs. Restore it from Study → Restore backup. Settings, drafts and sign-ins stay local.",16,Muted,8);
 var remove=Row(page);
 Btn(remove,"Uninstall with archive",()=>UninstallApp(true),"#EFEFF2",ink);
 Btn(remove,"Uninstall",()=>UninstallApp(false),"#EFEFF2",ink);}
}
