$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$f="C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
& "$f\csc.exe" /nologo /resource:AGENTS.md,guide.md /resource:course.schema.json,schema.json /target:winexe /win32manifest:app.manifest /out:Brightstep.exe /r:System.Web.Extensions.dll /r:"$f\WPF\PresentationCore.dll" /r:"$f\WPF\PresentationFramework.dll" /r:"$f\WPF\WindowsBase.dll" /r:System.Xaml.dll /main:Brightstep Brightstep.cs Agent.cs Themes.cs Appearance.cs Motion.cs Glass.cs Album.cs /r:System.Windows.Forms.dll
if($LASTEXITCODE){throw "Build failed"}
& "$f\csc.exe" /nologo /resource:AGENTS.md,guide.md /resource:course.schema.json,schema.json /target:exe /out:bright.exe /r:System.Web.Extensions.dll /r:"$f\WPF\PresentationCore.dll" /r:"$f\WPF\PresentationFramework.dll" /r:"$f\WPF\WindowsBase.dll" /r:System.Xaml.dll /main:AgentCLI Brightstep.cs Agent.cs Themes.cs Appearance.cs Motion.cs Glass.cs Album.cs /r:System.Windows.Forms.dll
if($LASTEXITCODE){throw "Build failed"}






