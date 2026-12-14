using System.IO;using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Controls.Primitives;

partial class Brightstep {
 Grid root,shade;
 Button previousFocus;
 bool studying;
 void KeyboardNavigationHandler(object sender,KeyEventArgs e){
 if(shade!=null){
 if(e.Key==Key.Escape){e.Handled=true;Dismiss();}
 return;}
 if(e.Key==Key.T&&Keyboard.Modifiers==ModifierKeys.Control&&dashboard){
 e.Handled=true;Gallery();return;}
 if(studying&&e.Key==Key.Escape){e.Handled=true;Home();}
 }
 void Dismiss(){
 if(shade==null)return;
 root.Children.Remove(shade);shade=null;
 if(previousFocus!=null)previousFocus.Focus();previousFocus=null;}
 void Theme(Panel row){
 var choose=Btn(row,"Theme   ▾",Gallery,"#EFEFF2",ink,16);
 choose.ToolTip="Choose appearance  ·  Ctrl+T";}
 void Gallery(){
 if(shade!=null)return;
 previousFocus=Keyboard.FocusedElement as Button;
 shade=new Grid{Background=Raw("#77101A2B")};
 root.Children.Add(shade);
 KeyboardNavigation.SetTabNavigation(shade,KeyboardNavigationMode.Cycle);
 var shell=new Border{Background=Raw(sheets[style]),MaxWidth=854,CornerRadius=new CornerRadius(14),Margin=new Thickness(13),VerticalAlignment=VerticalAlignment.Center,Padding=new Thickness(19)};
 shade.Children.Add(shell);Reveal(shell);
 shade.MouseDown+=(o,e)=>{if(e.OriginalSource==shade)Dismiss();};
 var stack=new StackPanel();
 shell.Child=new ScrollViewer{Content=stack,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
 var head=new DockPanel();stack.Children.Add(head);
 var close=Btn(head,"Close",Dismiss,"#EFEFF2",ink,14);DockPanel.SetDock(close,Dock.Right);
 Label(head,"Appearance",27);
 Label(stack,"Choose a theme for this device.",15,Muted);
 var choices=new UniformGrid{Columns=3,Margin=Gap(14)};
 stack.Children.Add(choices);var reduce=new CheckBox{Content="Reduce motion",IsChecked=calm,Foreground=Paint(ink),FontSize=15,Margin=Gap(15)};stack.Children.Add(reduce);reduce.Click+=(o,e)=>Safe(()=>{calm=reduce.IsChecked==true;var path=Path.Combine(folder,"reduced-motion");if(calm)File.WriteAllText(path,"on");else if(File.Exists(path))File.Delete(path);});
 choices.SizeChanged+=(o,e)=>choices.Columns=e.NewSize.Width<415?1:e.NewSize.Width<665?2:3;
 var details=new[]{"Colour & motion","Water & glass","Paper & ink","Phosphor & code","Quiet channels","Dusk & starlight"};
 for(int i=0;i<names.Length;i++){
 int n=i;
 var btn=Btn(choices,"",()=>{Dismiss();Switch(n);},"#F6F6F8",ink);
 btn.Padding=new Thickness(0);btn.HorizontalContentAlignment=HorizontalAlignment.Stretch;
 btn.Margin=new Thickness(4,6,4,6);
 System.Windows.Automation.AutomationProperties.SetName(btn,names[i]+(i==style?", selected":""));
 var outline=new Border{BorderBrush=i==style?Raw(tones[style]):Raw(night?"#48504C":"#CED3D7"),BorderThickness=new Thickness(i==style?2:1),Background=Raw(panels[style]),CornerRadius=new CornerRadius(5)};
 btn.Content=outline;var inside=new StackPanel();outline.Child=inside;
 var art=new Grid{Height=108,ClipToBounds=true,Background=Artwork(i)};inside.Children.Add(art);
 if(i==4){var deck=Deck(true);art.Children.Add(new Viewbox{Child=deck,Height=107});} if(i==0||i==2||i==3){
 var mark=Label(art,i==3?">_":"Aa",i==0?40:25,i==3?"#80E9AA":"#28212A");
 mark.FontFamily=new FontFamily(typefaces[i]);mark.VerticalAlignment=VerticalAlignment.Center;mark.HorizontalAlignment=i==0?HorizontalAlignment.Left:HorizontalAlignment.Center;
 if(i==0){mark.FontWeight=FontWeights.Bold;mark.Margin=new Thickness(20,0,0,12);}}
 var radio=new Border{HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Top,Margin=new Thickness(8),Width=22,Height=22,CornerRadius=new CornerRadius(11),Background=i==style?Raw(tones[style]):Raw("#CCFFFFFF"),BorderBrush=Raw("#88929BA0"),BorderThickness=new Thickness(1)};
 if(i==style)radio.Child=new TextBlock{Text="✓",FontSize=14,TextAlignment=TextAlignment.Center,Foreground=night?Brushes.Black:Brushes.White};
 art.Children.Add(radio);
 var copy=Box(inside,null,11);Label(copy,names[i],16).FontWeight=FontWeights.SemiBold;Label(copy,details[i],13,Muted,3);
 var lift=new TranslateTransform();btn.RenderTransform=lift;
 btn.MouseEnter+=(o,e)=>{if(motion)lift.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(-2,TimeSpan.FromMilliseconds(160)));outline.BorderBrush=Paint(pink);};
 btn.MouseLeave+=(o,e)=>{if(motion)lift.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(0,TimeSpan.FromMilliseconds(160)));outline.BorderBrush=n==style?Raw(tones[style]):Raw(night?"#48504C":"#CED3D7");};
 if(i==style&&!testing)btn.Loaded+=(o,e)=>btn.Focus();}
 }
 static Brush Artwork(int n){
 if(n==1)return Water();if(n==5)return Landscape(n,true,n);
 var g=new DrawingGroup();using(var d=g.Open()){
 var bounds=new Rect(0,0,260,114);d.PushClip(new RectangleGeometry(bounds));
 d.DrawRectangle(Raw(new[]{"#FFFCF5","#FFFFFF","#E8DAC4","#0A1B12","#E7F1F7","#FFFFFF"}[n]),null,bounds);
 if(n==0){
 d.DrawGeometry(null,new Pen(Raw("#E73992"),21),Geometry.Parse("M-20 105 C52 50 90 139 148 64 S240 28 280 35"));
 d.DrawGeometry(null,new Pen(Raw("#A7D832"),9),Geometry.Parse("M-20 124 C52 69 90 158 148 83 S240 47 280 54"));
 foreach(int r in new[]{40,26,17})d.DrawEllipse(Raw(r==40?"#20B8D2":r==26?"#FFFCF5":"#EC4193"),null,new Point(181,61),r,r);
 d.DrawEllipse(Raw("#F2B92F"),null,new Point(226,18),10,10);
 }else if(n==4){d.DrawRectangle(Glass("#DAF5FF","#D7F7E6"),null,bounds);}else{
 if(n==3)for(int i=0;i<260;i+=13){var pen=new Pen(Raw("#234833"),.7);d.DrawLine(pen,new Point(i,0),new Point(i,114));d.DrawLine(pen,new Point(0,i),new Point(260,i));}
 foreach(int k in new[]{-1,1,0}){
 d.PushTransform(new RotateTransform(k*16,130,93));double left=97+k*18;var pen=new Pen(Raw(n==3?"#4C9776":"#BA965E"),1);
 d.DrawRectangle(Raw(n==3?"#112F23":"#FFFAEE"),pen,new Rect(left,16,66,84));
 foreach(int y in new[]{25,30,81,86,91})d.DrawLine(pen,new Point(left+9,y),new Point(left+54,y));d.Pop();}}
 d.Pop();}
 return new DrawingBrush(g);}
 void SaveWriting(TextBlock status,TextBox box){
 status.Text="Saving…";
 try{Save();status.Text=Words(box.Text)+"   ·   Saved on this device";}
 catch(Exception ex){status.Text="Unsaved   ·   "+ex.Message;}}
 static string Words(string s){int count=System.Text.RegularExpressions.Regex.Matches(s??"",@"\S+").Count;return count+(count==1?" word":" words");}
}






