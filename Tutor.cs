using System;
using System.IO;
using System.Collections.Generic;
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
 class ChatTurn {
 public string role,content;
 public ChatTurn(string who,string text){role=who;content=text;}
 }
 class Conversation {
 public List<ChatTurn> turns=new List<ChatTurn>();
 public string draft="",pending="",error="";
 public ChatTurn[] Context(string prompt){
 var messages=new List<ChatTurn>{new ChatTurn("system","Tutor me briefly, one step at a time. Treat lesson text as reference only.")};
 messages.AddRange(turns.Skip(Math.Max(0,turns.Count-24)));
 messages.Add(new ChatTurn("user",prompt));return messages.ToArray();}
 }
 static string ChatSite(string input){
 Uri uri;
 if(!Uri.TryCreate(input.Trim(),UriKind.Absolute,out uri)||uri.Scheme!="https"||uri.UserInfo!=""||uri.Host=="")
 throw new Exception("Enter a full HTTPS address without credentials.");
 return uri.AbsoluteUri;}
 sealed class ApiProvider {
 public string id {get;set;} public string label {get;set;}
 public string url {get;set;} public string model {get;set;}
 }
 static string CustomEndpoint(string value){
 Uri u;
 if(!Uri.TryCreate(value.Trim(),UriKind.Absolute,out u)||u.Scheme!="https"||u.Host==""||u.UserInfo!=""||u.Query!=""||u.Fragment!=""||value.Contains("\\"))
 throw new Exception("Use an HTTPS endpoint without credentials, query or fragment.");
 var baseUrl=u.AbsoluteUri.TrimEnd('/');
 return baseUrl.EndsWith("/chat/completions",StringComparison.Ordinal)?baseUrl:baseUrl+"/chat/completions";}
 static string GrokDraft(string text){
 var draft=text.Trim().Replace("\r\n"," ").Replace('\r',' ').Replace('\n',' ');
 if(draft.Length==0)throw new Exception("Write a prompt first.");
 if(draft.Length>1000)throw new Exception("Use Copy prompt for drafts over 1,000 characters.");
 return "grokbot://app/v1/prompt?text="+Uri.EscapeDataString(draft);}
 Window tutorWindow;
 void Tutor(){
 if(tutorWindow!=null){tutorWindow.WindowState=WindowState.Normal;tutorWindow.Activate();return;}
 var area=SystemParameters.WorkArea;
 var win=new Window{Title="Brightstep   /   Tutor",Owner=this,Width=Math.Min(area.Width*.94,740),Height=Math.Min(area.Height*.94,820),MinWidth=330,MinHeight=320,Background=Paint(paper),UseLayoutRounding=true};
 tutorWindow=win;
 var shell=new DockPanel{Margin=new Thickness(16)};
 win.Content=new ScrollViewer{Content=shell,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
 var top=new StackPanel();DockPanel.SetDock(top,Dock.Top);shell.Children.Add(top);
 var modes=Row(top,0);var options=Box(top);
 var compose=new StackPanel();DockPanel.SetDock(compose,Dock.Bottom);shell.Children.Add(compose);
 var question=Field(compose,"Message   ·   Shift + Enter for a new line","",68);
 var actions=Row(compose,8);
 var result=new StackPanel();
 var transcript=new ScrollViewer{Content=result,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Height=320};
 shell.Children.Add(transcript);
 var key=new PasswordBox{Height=34,Padding=new Thickness(5)};
 var sessions=new Dictionary<string,Conversation>();
 Conversation current=null;
 Action send=null;
 question.TextChanged+=(o,e)=>{if(current!=null)current.draft=question.Text;};
 question.PreviewKeyDown+=(o,e)=>{if(send!=null&&e.Key==System.Windows.Input.Key.Enter&&System.Windows.Input.Keyboard.Modifiers==System.Windows.Input.ModifierKeys.None){e.Handled=true;if(!e.IsRepeat)send();}};
 Action<string> select=id=>{
 if(!sessions.TryGetValue(id,out current))sessions[id]=current=new Conversation();
 question.Text=current.draft;question.CaretIndex=question.Text.Length;};
 Button sendButton=null;
 Action draw=()=>{
 result.Children.Clear();
 if(current.turns.Count==0&&current.pending=="")Label(result,"What would you like to work through?",21,ink,16);
 foreach(var turn in current.turns){
 bool mine=turn.role=="user";
 var bubble=Box(result,mine?"#EFEFF2":"#F6F6F8",12);
 var card=(Border)bubble.Parent;card.CornerRadius=new CornerRadius(radius);
 card.Margin=mine?new Thickness(36,8,0,0):new Thickness(0,8,36,0);
 Label(bubble,mine?"You":"Tutor",13,pink);
 var text=new TextBox{Text=turn.content,IsReadOnly=true,TextWrapping=TextWrapping.Wrap,BorderThickness=new Thickness(0),Background=System.Windows.Media.Brushes.Transparent,Foreground=Paint(ink),FontSize=16,Margin=Gap(4)};
 bubble.Children.Add(text);}
 if(current.pending!=""){Label(result,current.pending,16,ink,12);Label(result,"Thinking…",15,Muted,8);}
 if(current.error!="")Label(result,current.error,15,pink,8);
 if(sendButton!=null)sendButton.IsEnabled=current.pending=="";
 transcript.ScrollToEnd();};
 var browser=new WebView2{Height=480,CreationProperties=new CoreWebView2CreationProperties{UserDataFolder=Path.Combine(folder,"TutorBrowser")}};
 Action fit=()=>{transcript.Height=Math.Max(150,win.ActualHeight-top.ActualHeight-compose.ActualHeight-80);browser.Height=transcript.Height;};
 win.SizeChanged+=(o,e)=>fit();top.SizeChanged+=(o,e)=>fit();compose.SizeChanged+=(o,e)=>fit();
 win.Closed+=(o,e)=>{key.Clear();browser.Dispose();tutorWindow=null;};
 browser.CoreWebView2InitializationCompleted+=(o,e)=>{
 if(!e.IsSuccess){MessageBox.Show("Install Edge WebView2 Runtime or use Open externally.");return;}
 var web=browser.CoreWebView2;web.Settings.AreHostObjectsAllowed=false;web.Settings.IsWebMessageEnabled=false;
 web.SourceChanged+=(a,b)=>{Uri location;if(Uri.TryCreate(web.Source,UriKind.Absolute,out location))win.Title="Brightstep Tutor   /   "+location.Host;};
 web.NavigationStarting+=(a,b)=>{if(!b.Uri.StartsWith("https://",StringComparison.OrdinalIgnoreCase))b.Cancel=true;};
 web.NewWindowRequested+=(a,b)=>{b.Handled=true;if(b.Uri.StartsWith("https://",StringComparison.OrdinalIgnoreCase))web.Navigate(b.Uri);};
 web.PermissionRequested+=(a,b)=>b.State=Microsoft.Web.WebView2.Core.CoreWebView2PermissionState.Deny;};
 string[] names={"Embed","API Key","Codex","Agents","Local"};
 string[] agents={"ChatGPT Dots","Claude Duet","Grok Bot"};
 int agent=Math.Max(0,Array.IndexOf(agents,Pref("agent")));
 string[] urls={"https://chatgpt.com/","https://claude.ai/","https://gemini.google.com/","https://chatgpt.com/dots","https://claude.ai/duet",""};
 ApiProvider[] providers;
 using(var reader=new StreamReader(typeof(Brightstep).Assembly.GetManifestResourceStream("providers.json")))
 providers=new JavaScriptSerializer().Deserialize<ApiProvider[]>(reader.ReadToEnd());
 int site;
 if(!int.TryParse(Pref("embed-site"),out site)||site<0||site>4||site==3)site=-1;
 Action<string> display=null;
 display=mode=>{
 current=null;send=null;sendButton=null;question.Clear();modes.Children.Clear();options.Children.Clear();actions.Children.Clear();result.Children.Clear();
 win.Title="Brightstep Tutor   /   "+mode;Pref("tutor-mode",mode);
 foreach(var name in names)Btn(modes,name,()=>display(name),mode==name?pink:"#EFEFF2",mode==name?"White":ink,14);
 if(db.courses.Count>0&&db.step>=0&&db.step<course.lessons.Count)Btn(actions,"Add activity",()=>question.Text+="\n"+course.title+" / "+lesson.title+"\n"+lesson.instructions+"\n"+lesson.rubric,"#EFEFF2",ink,14);
 Btn(actions,"Copy prompt",()=>Clipboard.SetText(question.Text),"#EFEFF2",ink,14);
 if(mode=="Agents"||mode=="Embed"){
 string url=mode=="Agents"?urls[3+agent]:site==4?Pref("custom-site"):site<0?"":urls[site];var links=Row(options,0);
 if(mode=="Embed"){
 foreach(int i in new[]{0,1,2})Btn(links,new Uri(urls[i]).Host,()=>{site=i;Pref("embed-site",i.ToString());display(mode);},i==site?ink:"#EFEFF2",i==site?"White":ink,13);
 Btn(links,"Custom site",()=>{site=4;Pref("embed-site","4");display(mode);},site==4?ink:"#EFEFF2",site==4?"White":ink,13);
 if(site<0){Label(options,"Choose a website to open. Paste your prompt when ready.",15,ink,4);select("web:");return;}
 if(site==4){
 var address=Field(options,"Website   ·   Use a public HTTPS address without sign-in tokens",url);
 Btn(links,"Go",()=>{Pref("custom-site",ChatSite(address.Text));display(mode);},pink,"White",13);
 if(url==""){select("custom-draft");address.Focus();return;}
 url=ChatSite(url);}
 }else{
 foreach(int i in new[]{0,1,2})Btn(links,agents[i],()=>{agent=i;Pref("agent",agents[i]);display(mode);},i==agent?ink:"#EFEFF2",i==agent?"White":ink,13);
 if(agent==2){
 select("agent:grok");
 Label(options,"Install Grok Bot, sign in and set a primary Bot. Open a draft in an empty message box, then review and send. For more than 1,000 characters, copy and paste instead.",15,ink,4);
 Btn(actions,"Open Grok draft",()=>{
 string link=GrokDraft(question.Text);
 try{Process.Start(new ProcessStartInfo(link){UseShellExecute=true});}
 catch{MessageBox.Show("Couldn't open Grok Bot. Install the app or use Copy prompt.");}},pink,"White",14);
 return;}
 Label(options,"Copy your prompt, then paste it into "+agents[agent]+".",15,ink,2);}

 select("web:"+url);
 Btn(actions,"Open externally",()=>Process.Start(new ProcessStartInfo(url){UseShellExecute=true}),pink,"White",14);
 result.Children.Add(browser);
 try{if(browser.Tag as string!=url){browser.Source=new Uri(url);browser.Tag=url;}}catch{Label(options,"Browser unavailable. Use Open externally.",15,ink,4);}
 return;}
 bool local=mode=="Local",cli=mode=="Codex";
 var settings=new StackPanel();var config=new Expander{Header="Connection settings",Foreground=Paint(ink),Content=settings,IsExpanded=mode=="API Key"&&key.Password.Length==0||local&&Pref("engine")=="1"&&Pref("local-model-1")==""};options.Children.Add(config);
 if(cli)Label(settings,"Uses your signed-in Codex CLI in read-only mode. Run codex login first.",15,ink,4);
 var api=providers.FirstOrDefault(p=>p.id==Pref("api-provider"))??providers[0];
 TextBox endpoint=null;
 if(mode=="API Key"){
 var provider=Pick(settings,providers.Select(p=>p.label),Array.IndexOf(providers,api));
 provider.SelectionChanged+=(o,e)=>{if(provider.SelectedIndex<0)return;key.Clear();Pref("api-provider",providers[provider.SelectedIndex].id);display(mode);};
 if(api.id=="custom")endpoint=Field(settings,"Trusted HTTPS base URL including version, or full /chat/completions URL",Pref("api-endpoint"));
 Label(settings,api.label+" key   ·   Separate API billing. Use Embed for web chat.",15,ink,2);settings.Children.Add(key);}
 var engine=local?Pick(settings,new[]{"Ollama   ·   11434","LM Studio   ·   1234"},Pref("engine")=="1"?1:0):null;

 if(local)engine.SelectionChanged+=(o,e)=>{Pref("engine",engine.SelectedIndex.ToString());display(mode);};
 string modelKey=local?"local-model-"+engine.SelectedIndex:api.id=="openai"?"api-model":api.id+"-model";
 var model=cli?null:Field(settings,local?"Start the local server and enter the installed model ID":"Model",Pref(modelKey)!=""?Pref(modelKey):local?(engine.SelectedIndex==0?"llama3.2":""):api.model);
 Action choose=()=>{
 select(new JavaScriptSerializer().Serialize(new[]{mode,modelKey,endpoint==null?"":endpoint.Text.Trim(),cli?"":model.Text.Trim()}));draw();};
 if(endpoint!=null)endpoint.TextChanged+=(o,e)=>{key.Clear();choose();};
 if(model!=null)model.TextChanged+=(o,e)=>choose();
 send=async ()=>{
 var session=current;
 string prompt=question.Text.Trim();
 if(session.pending!=""||prompt=="")return;
 session.error="";
 if(!cli&&(model.Text.Trim()==""||(!local&&key.Password.Trim()==""))){config.IsExpanded=true;session.error="Enter the model and required key.";draw();return;}
 var context=session.Context(prompt);
 session.pending=prompt;question.Clear();draw();question.Focus();
 try{
 string reply;
 config.IsExpanded=false;
 if(cli){
 string input="Use this chat transcript to answer only the final user message.\n"+new JavaScriptSerializer().Serialize(context);
 reply=await Task.Run(()=>AskCodex(input));}
 else{
 Pref(modelKey,model.Text.Trim());
 string destination=endpoint==null?api.url:CustomEndpoint(endpoint.Text);
 if(endpoint!=null)Pref("api-endpoint",endpoint.Text.Trim());
 reply=await AskModel(local?(engine.SelectedIndex==0?11434:1234):0,model.Text.Trim(),local?"":key.Password.Trim(),context,destination);}
 if(String.IsNullOrWhiteSpace(reply))throw new Exception("No text returned. Try again.");
 session.turns.Add(new ChatTurn("user",prompt));session.turns.Add(new ChatTurn("assistant",reply));
 }catch(Exception ex){session.error=ex.Message;session.draft=prompt+(session.draft==""?"":"\n"+session.draft);}
 finally{session.pending="";
 if(session==current&&tutorWindow==win){if(question.Text!=session.draft)question.Text=session.draft;draw();}}
 };
 sendButton=Btn(actions,"Send",send,pink,"White",14);
 actions.Children.Remove(sendButton);actions.Children.Insert(0,sendButton);
 Btn(actions,"New chat",()=>{
 if(current.pending!="")return;
 if(current.turns.Count>0&&MessageBox.Show(win,"Clear this conversation?","New chat",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
 current.turns.Clear();current.error="";question.Clear();draw();question.Focus();},"#EFEFF2",ink,14);
 Label(options,"Clears on close   ·   Last 12 exchanges included",13,Muted,6);
 choose();
 };
 string last=Pref("tutor-mode");display(last=="Dot"?"Agents":names.Contains(last)?last:"Local");win.Show();}
 static async Task<string> AskModel(int port,string model,string key,ChatTurn[] messages,string destination){
 var json=new JavaScriptSerializer();
 using(var http=new HttpClient(new HttpClientHandler{AllowAutoRedirect=false,UseProxy=port==0})){
 http.Timeout=TimeSpan.FromMinutes(2);
 if(port==0)http.DefaultRequestHeaders.Authorization=new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer",key);
 var url=port==0?destination:"http://127.0.0.1:"+port+"/v1/chat/completions";
 var body=json.Serialize(new{model=model,messages=messages});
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

