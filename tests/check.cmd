@echo off
setlocal
pushd "%~dp0.." || exit /b 1
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:exe /define:TEST /main:Integration /platform:x64 /codepage:65001 /optimize+ /debug- /r:System.Web.Extensions.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Management.dll /resource:vodka-shaders-081.sha256,vodka-shaders-081.sha256 /win32icon:profil.ico /out:Integration.exe Setup.cs VodkaClean.cs Stable.cs Interface.cs Language.cs tests\Integration.cs tests\VodkaCleanTests.cs
if errorlevel 1 exit /b 1
Integration.exe deps
if errorlevel 1 exit /b 1
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:exe /define:TEST /main:VodkaCleanTests /platform:x64 /codepage:65001 /optimize+ /debug- /r:System.Web.Extensions.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Management.dll /resource:vodka-shaders-081.sha256,vodka-shaders-081.sha256 /win32icon:profil.ico /out:VodkaCleanTests.exe Setup.cs VodkaClean.cs Stable.cs Interface.cs Language.cs tests\Integration.cs tests\VodkaCleanTests.cs
if errorlevel 1 exit /b 1
VodkaCleanTests.exe %*
exit /b %errorlevel%
