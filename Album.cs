using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
partial class Brightstep {
 Image wall;
 string albumPath,albumName;
 bool album;
 string AlbumFile {get{return Path.Combine(folder,"album-path.txt");}}
 void AlbumInit(){
 wall=new Image{Stretch=Stretch.UniformToFill,Margin=new Thickness(-9),Effect=new System.Windows.Media.Effects.BlurEffect{Radius=6},IsHitTestVisible=false};
 root.Children.Insert(0,wall);
 if(File.Exists(AlbumFile)&&File.ReadAllText(Path.Combine(folder,"theme.txt"))=="Album"){
 var a=File.ReadAllLines(AlbumFile);
 if(a.Length>0){albumPath=a[0];albumName=a.ElementAtOrDefault(1);Safe(()=>Photo(0));}}}
 void Photo(int delta){
 string dir=albumPath;
 var files=Directory.GetFiles(dir).Where(f=>new[]{".jpg",".jpeg",".png",".bmp"}.Contains(Path.GetExtension(f).ToLowerInvariant())).OrderBy(x=>x).ToArray();
 int start=Math.Max(0,Array.IndexOf(files,albumName));
 for(int k=0;k<files.Length;k++){
 var f=files[(start+delta+(delta<0?-k:k)+files.Length*2)%files.Length];
 BitmapImage bitmap;
 try{bitmap=new BitmapImage();bitmap.BeginInit();bitmap.CacheOption=BitmapCacheOption.OnLoad;bitmap.DecodePixelWidth=1680;bitmap.UriSource=new Uri(f);bitmap.EndInit();bitmap.Freeze();}catch{continue;}
 wall.Source=bitmap;albumName=f;album=true;style=1;
 File.WriteAllLines(AlbumFile,new[]{dir,f});File.WriteAllText(Path.Combine(folder,"theme.txt"),"Album");
 ApplyTheme();Reveal(wall);return;}
 throw new Exception("Choose a folder containing readable JPEG, PNG or BMP images.");}
 void PickAlbum(bool starter){
 string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"desktop","album");
 if(!starter)using(var picker=new System.Windows.Forms.FolderBrowserDialog()){
 picker.Description="Choose your Album image folder";picker.ShowNewFolderButton=false;
 if(picker.ShowDialog()!=System.Windows.Forms.DialogResult.OK)return;path=picker.SelectedPath;}
 var old=albumPath;albumPath=path;
 try{Photo(0);}catch{albumPath=old;throw;}
 Dismiss();if(browsing)LibraryView();else Home();}
 void AlbumControls(Panel box){
 var r=Row(box,10);
 Btn(r,"Album  ·  Choose folder",()=>PickAlbum(false),pink);
 Btn(r,"Starter album",()=>PickAlbum(true),"#EFEFF2",ink);
 Btn(r,"Credits",()=>MessageBox.Show(File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"desktop","album","CREDITS.txt")),"Album"));}
}