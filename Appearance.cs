using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

partial class Brightstep {
 Grid root,shade;
 bool studying;
 Image wall,fog;
 Border plate;
 void PositionGlass(){
 if(plate==null||!album)return;
 double w=Math.Min(Math.Max(0,root.ActualWidth-(root.ActualWidth<640?16:40)),page.MaxWidth+56);
 double h=Math.Min(Math.Max(0,root.ActualHeight-16),page.ActualHeight+28);
 var rect=new Rect((root.ActualWidth-w)/2,8,w,h);
 fog.Clip=new RectangleGeometry(rect,24,24);
 plate.Width=w;plate.Height=h;}

 string personal,art="08.jpg",selected;
 int original;
 string priorArt,priorFolder,priorFile;
 static string[] works={"08.jpg","clock.jpg","03.jpg","05.jpg","06.jpg"};
 static string ArtFolder {get{return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"desktop","album");}}
 static string AlbumFile {get{return Path.Combine(folder,"album-path.txt");}}
 static string ArtFile {get{return Path.Combine(folder,"aero-photo.txt");}}
 void AlbumInit(){
 wall=new Image{Stretch=Stretch.UniformToFill,IsHitTestVisible=false};
 root.Children.Insert(0,wall);
 fog=new Image{Stretch=Stretch.UniformToFill,IsHitTestVisible=false,Effect=new System.Windows.Media.Effects.BlurEffect{Radius=23}};
 plate=new Border{CornerRadius=new CornerRadius(24),Margin=Gap(8),VerticalAlignment=VerticalAlignment.Top,Background=Vertical("#B9221F20","#9C191719"),BorderBrush=Vertical("#8AFFFFFF","#30FFFFFF"),BorderThickness=new Thickness(1,2,1,1),IsHitTestVisible=false,Effect=Cast(true,true)};
 root.Children.Insert(1,fog);root.Children.Insert(2,plate);
 root.SizeChanged+=(o,e)=>PositionGlass();page.SizeChanged+=(o,e)=>PositionGlass();
 if(File.Exists(ArtFile)&&works.Contains(File.ReadAllText(ArtFile)))art=File.ReadAllText(ArtFile);
 if(File.Exists(AlbumFile)){
 var a=File.ReadAllLines(AlbumFile);
 if(a.Length>0&&!String.Equals(a[0],ArtFolder,StringComparison.OrdinalIgnoreCase)){personal=a[0];selected=a.ElementAtOrDefault(1);}}
 RefreshWall(0);}
 void RefreshWall(int delta){
 wall.Source=null;
 if(aero||album){
 try{
 var files=album?(String.IsNullOrEmpty(personal)?new string[0]:Directory.GetFiles(personal).Where(f=>new[]{".jpg",".jpeg",".png",".bmp"}.Contains(Path.GetExtension(f).ToLowerInvariant())).OrderBy(f=>f).ToArray()):works;
 int i=Math.Max(0,Array.IndexOf(files,album?selected:art));
 for(int k=0;k<files.Length;k++){
 string f=files[(i+delta+(delta<0?-k:k)+files.Length*2)%files.Length];
 try{
 var bitmap=new BitmapImage();bitmap.BeginInit();bitmap.CacheOption=BitmapCacheOption.OnLoad;bitmap.DecodePixelWidth=1920;
 if(album)bitmap.UriSource=new Uri(f);else bitmap.StreamSource=typeof(Brightstep).Assembly.GetManifestResourceStream(f);
 bitmap.EndInit();bitmap.Freeze();if(bitmap.StreamSource!=null)bitmap.StreamSource.Dispose();
 wall.Source=bitmap;if(album)selected=f;else art=f;break;
 }catch{}}
 }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 if(album&&wall.Source==null){
 var bitmap=new BitmapImage();bitmap.BeginInit();bitmap.CacheOption=BitmapCacheOption.OnLoad;
 using(var src=typeof(Brightstep).Assembly.GetManifestResourceStream("landscape.jpg")){bitmap.StreamSource=src;bitmap.EndInit();bitmap.Freeze();}wall.Source=bitmap;selected=null;}
 fog.Source=album?wall.Source:null;
 fog.Visibility=plate.Visibility=album?Visibility.Visible:Visibility.Collapsed;
 PositionGlass();ApplyTheme();}
 void Remember(){
 File.WriteAllText(Path.Combine(folder,"theme.txt"),album?"Album":names[style]);
 File.WriteAllText(ArtFile,art);
 if(album&&String.IsNullOrEmpty(personal))File.WriteAllText(AlbumFile,"");else if(!String.IsNullOrEmpty(personal))File.WriteAllLines(AlbumFile,new[]{personal,selected??""});}
 void KeyboardNavigationHandler(object sender,KeyEventArgs e){
 if(Keyboard.Modifiers==ModifierKeys.Control){
 bool plus=e.Key==Key.OemPlus||e.Key==Key.Add,minus=e.Key==Key.OemMinus||e.Key==Key.Subtract;
 if(plus||minus||e.Key==Key.D0||e.Key==Key.NumPad0){
 e.Handled=true;var current=root.LayoutTransform.Value.M11;
 var factor=plus?Math.Min(1.6,current+.1):minus?Math.Max(.8,current-.1):1;
 root.LayoutTransform=new System.Windows.Media.ScaleTransform(factor,factor);return;}}
 if(shade!=null){if(e.Key==Key.Escape){e.Handled=true;Dismiss();}else if(!shade.IsKeyboardFocusWithin){e.Handled=true;shade.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));}return;}
 if(e.Key==Key.T&&Keyboard.Modifiers==ModifierKeys.Control&&dashboard){e.Handled=true;Gallery();return;}
 if(e.Key==Key.F11||(fullscreen&&e.Key==Key.Escape)){e.Handled=true;if(!e.IsRepeat)FocusScreen();return;}
 if(studying&&e.Key==Key.Escape){e.Handled=true;Home();}}
 void Navigation(DockPanel parent){
 var r=Row(parent,0);Theme(r);
 Action<double> arrange=w=>{var side=w>=740?Dock.Right:Dock.Top;if(DockPanel.GetDock(r)!=side)DockPanel.SetDock(r,side);};
 arrange(page.ActualWidth);parent.SizeChanged+=(o,e)=>arrange(e.NewSize.Width);}
 void ToggleBrightness(){bool dark=preferredDark??night;Pref("brightness",dark?"light":"dark");preferredDark=!dark;mist=null;ApplyTheme();Redraw();}
 void Theme(Panel row){
 bool dark=preferredDark??night;
 var toggle=Btn(row,dark?"☾":"☀",ToggleBrightness,"#EFEFF2",ink,19);
 toggle.FontFamily=new FontFamily("Segoe UI Symbol");toggle.Padding=new Thickness(12,6,12,7);
 toggle.ToolTip=dark?"Switch to light mode":"Switch to dark mode";
 System.Windows.Automation.AutomationProperties.SetName(toggle,(string)toggle.ToolTip);
 Btn(row,"Tutor",Tutor,"#EFEFF2",ink,15);Btn(row,"Study",Study,"#EFEFF2",ink,15);
 if(aero||album){
 if(!album||selected!=null)foreach(int delta in new[]{-1,1}){
 int step=delta;Btn(row,step<0?"‹":"›",()=>{RefreshWall(step);Remember();Reveal(wall);},"#EFEFF2",ink,16).ToolTip=delta<0?"Previous photo":"Next photo";}}
 Btn(row,"Theme   ▾",Gallery,"#EFEFF2",ink,15).ToolTip="Preview themes  ·  Ctrl+T";}
 void Redraw(){if(browsing)LibraryView();else Home();}
 void Preview(int n){
 style=n;RefreshWall(0);Redraw();Bar();}
 void Dismiss(bool keep=false){
 if(shade==null)return;
 if(keep)Remember();
 else{art=priorArt;personal=priorFolder;selected=priorFile;style=original;RefreshWall(0);}
 root.Children.Remove(shade);shade=null;surface.IsHitTestVisible=true;surface.Margin=new Thickness();Redraw();}
 void Gallery(){
 if(shade!=null)return;
 original=album?6:style;priorArt=art;priorFile=selected;priorFolder=personal;
 shade=new Grid{VerticalAlignment=VerticalAlignment.Bottom,Background=Raw("#F8F9FCFF")};
 root.Children.Add(shade);KeyboardNavigation.SetTabNavigation(shade,KeyboardNavigationMode.Cycle);surface.IsHitTestVisible=false;
 shade.SizeChanged+=(o,e)=>surface.Margin=new Thickness(0,0,0,e.NewSize.Height);
 Bar();Reveal(shade);}
 void Bar(){
 shade.Children.Clear();
 var p=new StackPanel{Margin=new Thickness(12,4,12,8)};shade.Children.Add(p);
 var r=Row(p,0);int active=album?6:style;
 for(int i=0;i<7;i++){
 int n=i;var b=Choice(r,(n==active?"✓  ":"")+(i==6?"Album":names[i]),()=>Preview(n),n==active);
 if(n==active&&!testing)b.Loaded+=(o,e)=>b.Focus();}
 var actions=Row(p,0);
 if(aero||album){
 if(album)Choice(actions,"Choose folder",()=>{
 using(var d=new System.Windows.Forms.FolderBrowserDialog{ShowNewFolderButton=false,Description="Choose an image folder"}){
 if(d.ShowDialog()!=System.Windows.Forms.DialogResult.OK)return;
 personal=d.SelectedPath;selected=null;RefreshWall(0);Bar();if(selected==null)MessageBox.Show("Choose a folder with readable JPEG, PNG or BMP images.");}});
 else Choice(actions,"Credits",()=>{using(var sr=new StreamReader(typeof(Brightstep).Assembly.GetManifestResourceStream("credits.txt")))MessageBox.Show(sr.ReadToEnd(),"Aero");});
 if(album)Choice(actions,"Use landscape",()=>{personal=selected=null;RefreshWall(0);Bar();});
 if(!album||selected!=null)foreach(int step in new[]{-1,1}){int d=step;Choice(actions,d<0?"‹ Photo":"Photo ›",()=>{RefreshWall(d);Reveal(wall);Bar();});}}
 var reduce=new CheckBox{Content="Reduce motion",IsChecked=calm,Foreground=Raw("#254157"),FontFamily=new FontFamily("Segoe UI"),FontSize=14,Margin=new Thickness(7,9,12,0)};actions.Children.Add(reduce);
 reduce.Click+=(o,e)=>Safe(()=>{calm=reduce.IsChecked==true;var path=Path.Combine(folder,"reduced-motion");if(calm)File.WriteAllText(path,"on");else if(File.Exists(path))File.Delete(path);});
 Choice(actions,"Cancel",()=>Dismiss());
 Choice(actions,"Apply",()=>Dismiss(true),true).IsEnabled=!album||wall.Source!=null;}
 Button Choice(Panel p,string s,Action a,bool primary=false){
 var b=new Button{Content=s,Background=Raw(primary?"#006690":"#FFFFFF"),Foreground=Raw(primary?"#FFFFFF":"#12364E"),FontFamily=new FontFamily("Segoe UI"),FontSize=14,BorderBrush=Raw("#CEDCE2"),Padding=new Thickness(10,6,10,6),Margin=new Thickness(3),Cursor=Cursors.Hand};
 b.Click+=(o,e)=>Safe(a);p.Children.Add(b);return b;}
 readonly System.Windows.Threading.DispatcherTimer writeDelay=new System.Windows.Threading.DispatcherTimer();
 readonly System.Collections.Generic.Dictionary<TextBlock,TextBox> edits=new System.Collections.Generic.Dictionary<TextBlock,TextBox>();
 DateTime dirtySince;
 void TrackWrites(){
 writeDelay.Tick+=(o,e)=>{writeDelay.Stop();try{FlushWriting();}catch(Exception ex){
 foreach(var p in edits)p.Key.Text="Unsaved   ·   "+ex.Message;}};
 Closing+=(o,e)=>{try{FlushWriting();}catch(Exception ex){
 e.Cancel=MessageBox.Show(ex.Message+"\nClose and discard unsaved edits?","Brightstep",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes;}};
 }
 void FlushWriting(){if(edits.Count>0)Save();}
 void SavedWriting(){
 writeDelay.Stop();
 foreach(var p in edits)p.Key.Text=Words(p.Value.Text)+"   ·   Saved on this device";
 edits.Clear();}
 void SaveWriting(TextBlock status,TextBox box){
 if(edits.Count==0)dirtySince=DateTime.UtcNow;
 edits[status]=box;status.Text="Saving…";
 writeDelay.Stop();
 writeDelay.Interval=TimeSpan.FromMilliseconds(Math.Max(1,Math.Min(350,2000-(DateTime.UtcNow-dirtySince).TotalMilliseconds)));
 writeDelay.Start();}
 static string Words(string s){int count=System.Text.RegularExpressions.Regex.Matches(s??"",@"\S+").Count;return count+(count==1?" word":" words");}
}










