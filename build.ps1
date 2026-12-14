$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$f="C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
& "$f\csc.exe" /nologo /target:winexe /out:Brightstep.exe /r:System.Web.Extensions.dll /r:"$f\WPF\PresentationCore.dll" /r:"$f\WPF\PresentationFramework.dll" /r:"$f\WPF\WindowsBase.dll" /r:System.Xaml.dll Brightstep.cs
if($LASTEXITCODE){throw "Build failed"}

