@echo off
setlocal
cd /d "%~dp0"
set "FX=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
set "WPF=%FX%\WPF"
"%FX%\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /out:Controller_Layout.exe ^
 /r:"%WPF%\PresentationFramework.dll" /r:"%WPF%\PresentationCore.dll" /r:"%WPF%\WindowsBase.dll" /r:"%FX%\System.Xaml.dll" ^
 /resource:Layout.xaml,Layout.xaml /resource:..\portable\input_mapping.ini,defaults.ini ^
 Mapping.cs Controller.cs Diagram.cs Editor.cs
exit /b %errorlevel%
