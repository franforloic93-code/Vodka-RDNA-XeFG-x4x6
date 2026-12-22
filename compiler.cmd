@echo off
setlocal
pushd "%~dp0" || exit /b 1
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /codepage:65001 /optimize+ /debug- /r:System.Web.Extensions.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Management.dll /resource:vodka-shaders-081.sha256,vodka-shaders-081.sha256 /win32icon:profil.ico /out:XeFG-VODKA-RDNA.exe Setup.cs VodkaClean.cs Stable.cs Interface.cs Language.cs
set "result=%ERRORLEVEL%"
popd
exit /b %result%
