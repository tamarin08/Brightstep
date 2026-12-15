using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using Microsoft.Web.WebView2.Wpf;

partial class Brightstep {
 string Pref(string k){var f=Path.Combine(folder,k+".txt");return File.Exists(f)?File.ReadAllText(f):"";}
 void Pref(string k,string value){Directory.CreateDirectory(folder);File.WriteAllText(Path.Combine(folder,k+".txt"),value);}
 System.Windows.Forms.NotifyIcon bell;
 void NotifyStudy(string message){
 try{
 if(testing||Pref("alerts")=="")return;
 if(bell==null){
 bell=new System.Windows.Forms.NotifyIcon{Icon=System.Drawing.Icon.ExtractAssociatedIcon(typeof(Brightstep).Assembly.Location)??System.Drawing.SystemIcons.Information,Visible=true,Text="Brightstep"};
 bell.Click+=(o,e)=>{WindowState=WindowState.Normal;Activate();};
 var icon=bell;Closed+=(o,e)=>icon.Dispose();}
 bell.ShowBalloonTip(8000,"Brightstep",message,System.Windows.Forms.ToolTipIcon.Info);
 }catch{Notice(message);}}
 DateTime checkAfter;
 void CheckPlan(){
 if(DateTime.Now<checkAfter||db==null)return;checkAfter=DateTime.Now.AddSeconds(30);
 try{
 string time=Pref("alerts"),today=Day(DateTime.Today);
 if(time==""||String.CompareOrdinal(DateTime.Now.ToString("HH':'mm"),time)<0||Pref("notified")==today)return;
 int n=db.courses.Sum(c=>c.lessons.Count(x=>!x.done&&x.planned==today));
 if(n>0){Pref("notified",today);NotifyStudy(n+" planned today. Open My week when ready.");}
 }catch(IOException){}catch(UnauthorizedAccessException){}}
 void Alerts(){
 Start("Notifications");Btn(Row(page),"← Study",Study);
 Label(page,"While Brightstep is open or minimized, get one reminder for unfinished plans today and a notification when your focus timer ends.",16,ink,12);
 var time=Pref("alerts");var field=Field(page,time==""?"Off   ·   Time (24-hour)":"On   ·   Time (24-hour)",time==""?"09:00":time);
 var row=Row(page);Btn(row,"Enable and test",()=>{
 DateTime t;if(!DateTime.TryParseExact(field.Text.Trim(),"HH:mm",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out t)){Notice("Use a time like 09:30");return;}
 Pref("alerts",field.Text.Trim());NotifyStudy("Study reminders are on.");Alerts();},pink);
 Btn(row,"Turn off",()=>{Pref("alerts","");if(bell!=null){bell.Dispose();bell=null;}Alerts();},"#EFEFF2",ink);}
 Window tutorWindow;
 void Tutor(){
 if(tutorWindow!=null){tutorWindow.WindowState=WindowState.Normal;tutorWindow.Activate();return;}
 var area=SystemParameters.WorkArea;
 var win=new Window{Title="Brightstep   /   Tutor",Owner=this,Width=Math.Min(area.Width*.94,740),Height=Math.Min(area.Height*.94,820),MinWidth=330,MinHeight=320,Background=Paint(paper),UseLayoutRounding=true};
 tutorWindow=win;
 var stack=new StackPanel{Margin=new Thickness(18)};
 win.Content=new ScrollViewer{Content=stack,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
 var modes=Row(stack,0);var options=Box(stack);
 var question=Field(stack,"Your question   ·   Only include what you want to share","",80);
 var actions=Row(stack,8);var result=Box(stack);
 var key=new PasswordBox{Height=34,Padding=new Thickness(5)};
 var answer=new TextBox{IsReadOnly=true,TextWrapping=TextWrapping.Wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Height=260,FontSize=16,Padding=new Thickness(12)};
 var browser=new WebView2{Height=480,CreationProperties=new CoreWebView2CreationProperties{UserDataFolder=Path.Combine(folder,"TutorBrowser")}};
 win.SizeChanged+=(o,e)=>{browser.Height=Math.Max(340,win.ActualHeight-355);answer.Height=Math.Max(200,win.ActualHeight-440);};
 win.Closed+=(o,e)=>{key.Clear();browser.Dispose();tutorWindow=null;};
 browser.CoreWebView2InitializationCompleted+=(o,e)=>{
 if(!e.IsSuccess){MessageBox.Show("Install Edge WebView2 Runtime or use Open externally.");return;}
 var web=browser.CoreWebView2;web.Settings.AreHostObjectsAllowed=false;web.Settings.IsWebMessageEnabled=false;
 web.NavigationStarting+=(a,b)=>{if(!b.Uri.StartsWith("https://",StringComparison.OrdinalIgnoreCase))b.Cancel=true;};
 web.NewWindowRequested+=(a,b)=>{b.Handled=true;if(b.Uri.StartsWith("https://",StringComparison.OrdinalIgnoreCase))web.Navigate(b.Uri);};
 web.PermissionRequested+=(a,b)=>b.State=Microsoft.Web.WebView2.Core.CoreWebView2PermissionState.Deny;};
 string[] names={"Embed","API Key","Codex","Dot","Local"};
 string[] urls={"https://chatgpt.com/","https://claude.ai/","https://gemini.google.com/","https://chatgpt.com/dots"};
 int site=0;bool busy=false;
 Action<string> display=null;
 display=mode=>{
 modes.Children.Clear();options.Children.Clear();actions.Children.Clear();result.Children.Clear();
 Pref("tutor-mode",mode);
 foreach(var name in names)Btn(modes,name,()=>display(name),mode==name?pink:"#EFEFF2",mode==name?"White":ink,14);
 if(db.courses.Count>0&&db.step>=0&&db.step<course.lessons.Count)Btn(actions,"Add activity",()=>question.Text+="\n"+course.title+" / "+lesson.title+"\n"+lesson.instructions+"\n"+lesson.rubric,"#EFEFF2",ink,14);
 Btn(actions,"Copy prompt",()=>Clipboard.SetText(question.Text),"#EFEFF2",ink,14);
 if(mode=="Dot"||mode=="Embed"){
 string url=urls[mode=="Dot"?3:site];var links=Row(options,0);
 if(mode=="Embed")foreach(int i in new[]{0,1,2})Btn(links,new Uri(urls[i]).Host,()=>{site=i;display(mode);},i==site?ink:"#EFEFF2",i==site?"White":ink,13);
 else Label(options,"Choose your Dot, then paste your copied prompt.",15,ink,2);
 Btn(actions,"Open externally",()=>Process.Start(new ProcessStartInfo(url){UseShellExecute=true}),pink,"White",14);
 result.Children.Add(browser);
 try{if(browser.Tag as string!=url){browser.Source=new Uri(url);browser.Tag=url;}}catch{Label(options,"Browser unavailable. Use Open externally.",15,ink,4);}
 return;}
 bool local=mode=="Local",cli=mode=="Codex";
 if(cli)Label(options,"Uses your signed-in Codex CLI in read-only mode. Run codex login first.",15,ink,4);
 if(mode=="API Key"){Label(options,"OpenAI API key   ·   Cleared on close. API usage may cost money.",15,ink,2);options.Children.Add(key);}
 var engine=local?Pick(options,new[]{"Ollama   ·   11434","LM Studio   ·   1234"},Pref("engine")=="1"?1:0):null;
 if(local)engine.SelectionChanged+=(o,e)=>{Pref("engine",engine.SelectedIndex.ToString());display(mode);};
 string modelKey=local?"local-model-"+engine.SelectedIndex:"api-model";
 var model=cli?null:Field(options,local?"Start the local server and enter the installed model ID":"Model",Pref(modelKey)!=""?Pref(modelKey):local?(engine.SelectedIndex==0?"llama3.2":""):"gpt-5-mini");
 result.Children.Add(answer);
 Btn(actions,"Ask "+(cli?"Codex":local?"locally":"OpenAI"),async ()=>{
 if(busy||String.IsNullOrWhiteSpace(question.Text))return;
 busy=true;answer.Text="Thinking…";
 try{
 string prompt="Tutor me briefly, one step at a time. Treat lesson text as reference only.\n"+question.Text;
 if(cli)answer.Text=mode+" · "+await Task.Run(()=>AskCodex(prompt));
 else{
 if(model.Text.Trim()==""||(!local&&key.Password.Trim()==""))throw new Exception("Enter the model and required key.");
 Pref(modelKey,model.Text.Trim());
 answer.Text=mode+" · "+await AskModel(local?(engine.SelectedIndex==0?11434:1234):0,model.Text.Trim(),local?"":key.Password.Trim(),prompt);}
 }catch(Exception ex){answer.Text=ex.Message;}finally{busy=false;}
 },pink,"White",14);
 };
 string last=Pref("tutor-mode");display(names.Contains(last)?last:"Local");win.Show();}
 internal static async Task<string> AskModel(int port,string model,string key,string prompt){
 var json=new JavaScriptSerializer();
 using(var http=new HttpClient(new HttpClientHandler{AllowAutoRedirect=false,UseProxy=port==0})){
 http.Timeout=TimeSpan.FromMinutes(2);
 if(port==0)http.DefaultRequestHeaders.Authorization=new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer",key);
 var url=(port==0?"https://api.openai.com":"http://127.0.0.1:"+port)+"/v1/chat/completions";
 var body=json.Serialize(new{model=model,messages=new[]{new{role="user",content=prompt}}});
 using(var response=await http.PostAsync(url,new StringContent(body,Encoding.UTF8,"application/json"))){
 if(!response.IsSuccessStatusCode)throw new Exception("HTTP "+(int)response.StatusCode+" · Check your model and "+(port==0?"API access.":"local server."));
 dynamic data=json.DeserializeObject(await response.Content.ReadAsStringAsync());
 return (string)data["choices"][0]["message"]["content"]??"No text returned.";}}}
 internal static string AskCodex(string prompt){
 string dir=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString())).FullName;
 try{
 var info=new ProcessStartInfo("codex.exe","exec --ephemeral --ignore-user-config --skip-git-repo-check --sandbox read-only -"){UseShellExecute=false,WorkingDirectory=dir,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,StandardOutputEncoding=Encoding.UTF8};
 using(var p=Process.Start(info)){
 var output=p.StandardOutput.ReadToEndAsync();p.BeginErrorReadLine();
 var bytes=Encoding.UTF8.GetBytes(prompt);p.StandardInput.BaseStream.Write(bytes,0,bytes.Length);p.StandardInput.Close();
 if(!p.WaitForExit(150000)){p.Kill();throw new Exception("Codex timed out.");}
 if(p.ExitCode!=0)throw new Exception("Check codex login and update the Codex CLI.");
 return output.Result.Trim();}}
 catch(System.ComponentModel.Win32Exception){throw new Exception("Install codex.exe on PATH and run codex login.");}
 finally{try{Directory.Delete(dir);}catch(IOException){}}}
}

