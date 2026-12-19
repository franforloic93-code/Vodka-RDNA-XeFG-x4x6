@echo off
setlocal
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:exe /define:TEST /main:ShaderTests /platform:x64 /codepage:65001 /optimize+ /debug- /r:System.Web.Extensions.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Management.dll /resource:Shader39.sha256,Shader39.sha256 /win32icon:profil.ico /out:ShaderTests.exe Setup.cs Interface.cs Language.cs ShaderFix.cs ManualGame.cs Launchers.cs LarpMoreBetter.cs tests\ShaderTests.cs tests\ManualTests.cs
if errorlevel 1 exit /b 1
ShaderTests.exe %*
exit /b %errorlevel%
