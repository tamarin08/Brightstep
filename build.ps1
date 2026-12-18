$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
if(!(Test-Path build-webview/lib/net462/Microsoft.Web.WebView2.Core.dll)){
 Invoke-WebRequest https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/1.0.3405.78/microsoft.web.webview2.1.0.3405.78.nupkg -OutFile webview.zip
 if((Get-FileHash webview.zip).Hash -ne 'D035807B2AABA871E8C014759626F566E96934E6CE6F0587056EE81D5228C373'){throw 'Unexpected WebView2 SDK checksum'}
 Expand-Archive webview.zip build-webview -Force
}
Copy-Item build-webview/lib/net462/Microsoft.Web.WebView2.Core.dll,build-webview/lib/net462/Microsoft.Web.WebView2.Wpf.dll,build-webview/runtimes/win-x64/native/WebView2Loader.dll . -Force
$f="C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
& "$f\csc.exe" /nologo /resource:desktop/aqua.svg,aqua.svg /resource:desktop/landscape.jpg,landscape.jpg /resource:desktop/syllabus.css,syllabus.css /codepage:65001 /resource:desktop/brightstep.svg,brightstep.svg /resource:desktop/providers.json,providers.json /resource:AGENTS.md,guide.md /resource:course.schema.json,schema.json /resource:desktop/album/clock.jpg,clock.jpg /resource:desktop/album/08.jpg,08.jpg /resource:desktop/album/03.jpg,03.jpg /resource:desktop/album/05.jpg,05.jpg /resource:desktop/album/06.jpg,06.jpg /resource:desktop/album/CREDITS.txt,credits.txt /win32icon:desktop/brightstep.ico /target:winexe /win32manifest:app.manifest /out:Brightstep.exe /r:System.Web.Extensions.dll /r:"$f\WPF\PresentationCore.dll" /r:"$f\WPF\PresentationFramework.dll" /r:"$f\WPF\WindowsBase.dll" /r:System.Xaml.dll /main:Brightstep Brightstep.cs Agent.cs Themes.cs Appearance.cs Motion.cs Glass.cs Study.cs Syllabus.cs Studio.cs Materials.cs Planner.cs Maintenance.cs Tutor.cs /platform:x64 /r:System.Net.Http.dll /r:System.Drawing.dll /r:Microsoft.Web.WebView2.Core.dll /r:Microsoft.Web.WebView2.Wpf.dll /r:System.Windows.Forms.dll
if($LASTEXITCODE){throw "Build failed"}
& "$f\csc.exe" /nologo /resource:desktop/aqua.svg,aqua.svg /resource:desktop/landscape.jpg,landscape.jpg /resource:desktop/syllabus.css,syllabus.css /codepage:65001 /resource:desktop/brightstep.svg,brightstep.svg /resource:desktop/providers.json,providers.json /resource:AGENTS.md,guide.md /resource:course.schema.json,schema.json /win32icon:desktop/brightstep.ico /target:exe /out:bright.exe /r:System.Web.Extensions.dll /r:"$f\WPF\PresentationCore.dll" /r:"$f\WPF\PresentationFramework.dll" /r:"$f\WPF\WindowsBase.dll" /r:System.Xaml.dll /main:AgentCLI Brightstep.cs Agent.cs Themes.cs Appearance.cs Motion.cs Glass.cs Study.cs Syllabus.cs Studio.cs Materials.cs Planner.cs Maintenance.cs Tutor.cs /platform:x64 /r:System.Net.Http.dll /r:System.Drawing.dll /r:Microsoft.Web.WebView2.Core.dll /r:Microsoft.Web.WebView2.Wpf.dll /r:System.Windows.Forms.dll
if($LASTEXITCODE){throw "Build failed"}







