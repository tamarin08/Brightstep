$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$f="C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
& "$f\csc.exe" /nologo /resource:desktop/aqua.svg,aqua.svg /resource:desktop/landscape.jpg,landscape.jpg /resource:desktop/syllabus.css,syllabus.css /codepage:65001 /resource:desktop/brightstep.svg,brightstep.svg /resource:AGENTS.md,guide.md /resource:course.schema.json,schema.json /resource:desktop/album/clock.jpg,clock.jpg /resource:desktop/album/08.jpg,08.jpg /resource:desktop/album/03.jpg,03.jpg /resource:desktop/album/05.jpg,05.jpg /resource:desktop/album/06.jpg,06.jpg /resource:desktop/album/CREDITS.txt,credits.txt /target:winexe /win32manifest:app.manifest /out:Brightstep.exe /r:System.Web.Extensions.dll /r:"$f\WPF\PresentationCore.dll" /r:"$f\WPF\PresentationFramework.dll" /r:"$f\WPF\WindowsBase.dll" /r:System.Xaml.dll /main:Brightstep Brightstep.cs Agent.cs Themes.cs Appearance.cs Motion.cs Glass.cs Study.cs Syllabus.cs Studio.cs /r:System.Windows.Forms.dll
if($LASTEXITCODE){throw "Build failed"}
& "$f\csc.exe" /nologo /resource:desktop/aqua.svg,aqua.svg /resource:desktop/landscape.jpg,landscape.jpg /resource:desktop/syllabus.css,syllabus.css /codepage:65001 /resource:desktop/brightstep.svg,brightstep.svg /resource:AGENTS.md,guide.md /resource:course.schema.json,schema.json /target:exe /out:bright.exe /r:System.Web.Extensions.dll /r:"$f\WPF\PresentationCore.dll" /r:"$f\WPF\PresentationFramework.dll" /r:"$f\WPF\WindowsBase.dll" /r:System.Xaml.dll /main:AgentCLI Brightstep.cs Agent.cs Themes.cs Appearance.cs Motion.cs Glass.cs Study.cs Syllabus.cs Studio.cs /r:System.Windows.Forms.dll
if($LASTEXITCODE){throw "Build failed"}







