@echo off
setlocal
pushd "%~dp0" || exit /b 1
if not exist Shader39.exe (echo Build Shader39.exe first with python tools\build_shader.py & popd & exit /b 1)
powershell.exe -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; (Get-FileHash -LiteralPath '.\Shader39.exe' -Algorithm SHA256).Hash | Set-Content -LiteralPath '.\Shader39.sha256' -Encoding Ascii" || (popd & exit /b 1)
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /codepage:65001 /optimize+ /debug- /r:System.Web.Extensions.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Management.dll /resource:Shader39.sha256,Shader39.sha256 /win32icon:profil.ico /out:XeFG-Multi-Launcher-x4x6.exe Setup.cs Interface.cs Language.cs ShaderFix.cs ManualGame.cs Launchers.cs LarpMoreBetter.cs
set "result=%ERRORLEVEL%"
popd
exit /b %result%
