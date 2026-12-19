XeFG ×4 / ×6 Multi-Launcher    /    RADEON DX12
Installer 1.3.0-preview.2   •   Guide updated 19 December 2026   •   Community project

LAUNCHER SELECTION

1. Use an offline single-player game without anti-cheat, on Radeon with
DirectX 12. Enable FSR FG ×2 in your game or launcher, then close both.
2. Extract the full ZIP outside the game folder. Run XeFG-Multi-Launcher-x4x6.exe
and click the launcher name. Setup checks this PC's configuration and
shortcuts. Americas lists detected runtimes. If several copies match,
choose once per button and Windows account. Shift + click to change.
A missing file triggers a fresh search. Browse remains available to
select the game executable manually.
3. Check the game name and the full path at confirmation. Tick the checkbox
only if the conditions are met. Choose Install ×4. Setup checks the game's
FidelityFX DX12 components and refuses existing profiles or conflicting
modules.
4. Launch as usual. Press Insert to open OptiScaler and confirm XeFG output.
Select ×6 if available. Page Up toggles the FPS counter.
5. To verify or undo the install, select the same .exe again. Verify checks
the files on disk. Use one profile per folder. Close the game and its
launcher before clicking Restore.

Manual mode preserves the .exe, saved games, launcher and game settings.
Shader 39f0, the high-speed setting and launcher log checks are specific to
VODKA RDNA. The checks cannot guarantee in-game compatibility or detect all
protections.

LARP MORE BETTER

Click LARP More Better. If a portable copy is missing, use Browse to select
larp-launcher.exe. Setup locates bin\larp.exe or bin\larp-znver5.exe based
on the CPU and LARP_CPU_VARIANT in env.ini. The launcher and its settings
remain untouched. If you switch engines, restore the old profile before
reinstalling. Detection was verified on 0.6.3. In-game ×4 and ×6 are untested.

VODKA RDNA

For VODKA RDNA, select launcher-config.json with the VODKA RDNA button. The
following instructions cover this mode.

IN-GAME SHORTCUTS

Ins / Insert            Open or close the OptiScaler menu (×4 or ×6).
Page Up / Page ↑        Show or hide the FPS counter.

The AMD 39f0 shader aims to stabilize the Series X profile by reducing
slowdowns linked to this shader. It leaves the XeFG multiplier unchanged and
cannot prevent VRAM budget overruns. This option is absent from stable
1.1.1.

SERIES X · VIDEO MEMORY AND FPS COUNTER

Series X at native 1080p — More than 12 GB of VRAM recommended. With 12 GB,
use FSR Ultra Quality. On the 12 GB RX 7700 XT, slowdowns coincided with the
game exceeding its video memory budget. This recommendation is based on
those tests. Memory needs vary by system.

Native refers to rendering resolution. VODKA logs report the engine frame
rate before XeFG. To measure displayed FPS, use a counter that includes
generated frames. Multiplying the logged rate by 4 or 6 is unreliable.

OPTIONAL AMD SHADER · BETA

Extract the entire ZIP. Keep Shader39.exe next to XeFG-Multi-Launcher-x4x6.exe.
SHA256.txt lists both hashes. Run XeFG-Multi-Launcher-x4x6.exe.
The Add shader button works independently of the ×4 or ×6 profile.

1. Use the standard x64 build of VODKA RDNA 1.4.2-pre.3 on AMD Radeon.
   Play a session to populate the cache. Exit the game and launcher.
2. Click Add shader and check the destination. The tool reads your local
   pipelines\created-shaders.bin and builds 39f0e9aeb156a61c.compute.dxil.
   If the shader is missing, play again and retry. A configured shader-replace
   folder takes priority. A different file is protected. Graphics settings
   and the frame generation multiplier stay unchanged.
3. Restart the game. Check for “shader replaced” with hash 39f0e9aeb156a61c
   in the launcher log. “Present” verifies the file on disk. The launcher's
   foreign shader cleanup can remove the file.
4. To undo, exit the game and launcher and select Remove. A backup is kept
   in Sauvegardes under shader39. Restore applies only to the profile.
   Remove the shader before updating RDNA.

This shader optimizes CS_ScreenProbes_ActivateRays. It loaded successfully
on the RX 7700 XT. It does not guarantee a performance gain or prevent
crashes or VRAM budget overruns.

SETUP LANGUAGE

Click English or Français at the top right. Your choice takes effect right
away and is saved for your Windows account in
%LOCALAPPDATA%\VodkaRDNA-X4\language.txt
On first launch the tool uses French on French-language Windows systems
and English elsewhere. The launcher and game keep their own language settings.

QUICK START

1. Save the EXE outside the game folder. If you have the release ZIP, extract
   it there first. Keep the tool for later verification or restoration.
2. Open Vodka RDNA and configure the game and data folders. If needed, install
   AMD FidelityFX (FSR) in the launcher. Close the game and launcher completely,
   including the launcher’s system tray icon.
3. Run XeFG-Multi-Launcher-x4x6.exe. Check the detected folder, click Install ×4 and
   review the summary before confirming.
4. When installation finishes, launch the game yourself from Vodka RDNA.
   Play for a moment in offline single-player mode, then press Insert and
   look for XeFG 4x in the OptiScaler menu.
5. After playing, click Verify in this tool. It checks the files and the latest
   session in the Vodka log for evidence that ×4 ran. It does not measure FPS.

SWITCH FROM ×4 TO ×6

The creator tested ×6 in the OptiScaler menu. Use the same installer for both.
Leave Vodka at FSR FG ×2. Press Insert in game, confirm that XeFG is selected
as the output and choose 6× if available. Follow any restart prompt and
check the multiplier in the menu again. Choose 4× there to switch back.

Verify expects a fixed ×4 profile. After a manual switch to ×6, it may report
a different profile or an unconfirmed ×4. Use the OptiScaler menu to check
×6. If 6× is missing or unstable, keep 4× or restore your previous profile.

DEFAULT SHORTCUTS

Insert       Open or close the OptiScaler menu
Page Up      Toggle the FPS counter
Page Down    Cycle through the statistics views

BEFORE YOU INSTALL

• This experimental profile targets Vodka RDNA, DirectX 12 and Radeon GPUs on
  64-bit Windows. It needs .NET Framework 4.8, a writable installation folder
  and internet access to download about 78 MB from GitHub unless you provide
  the two original archives locally.
• The game and launcher are not included. Manual mode is experimental.
  No other launcher has been certified yet.
• This tool is unsigned. Windows may display a warning. Keep Windows security
  features enabled. If unsure, review the source on GitHub or ask someone you
  trust to check it before running the program.
• The game will load two third-party modules on the next launch. Use this
  profile only in offline single-player games without anti-cheat. Crashes,
  ghosting and extra latency are possible. Results vary with hardware, drivers
  and launcher version. The ×4 setting requests three generated frames per
  rendered frame. It cannot guarantee a particular frame rate or response time.

WHAT CHANGES

• Vodka uses FSR Ultra Quality for upscaling and FSR ×2 for frame generation.
  Leave Vodka at ×2. OptiScaler uses that input to request XeFG ×4.
• OptiScaler uses FFX on DirectX 12, FSR FG input, XeFG output,
  InterpolationCount = 3, DynamicMFG = false and Dxgi = false.
  The process filter targets vodka.exe and ASI plugin loading is enabled.
• Setup installs OptiScaler as dxgi.dll next to vodka.exe and MFG Unlocker as
  OptiScaler\plugins\MFGUnlocker.asi. If Vodka’s own MFG loader is active,
  setup disables it to avoid loading the plugin twice.
• “Keep frame generation active at high speed” sets LARP_FG_PAUSE_SPEED to 0
  in Vodka’s custom environment variables on versions that support it.
  Clear the checkbox before installing to keep the current value. If ghosting
  returns while driving, restore the previous profile and reinstall with
  the checkbox cleared.
• Console type, resolution and FPS cap stay unchanged. Setup leaves drivers,
  saved games, shader caches and pipeline caches alone. It never starts or
  closes your game or launcher.

RESTORE

Close the game and Vodka, reopen the tool, click Restore and confirm.
Each restore undoes the last installation for this profile. Installing an
identical profile again does not create another backup. Backups remain in
the following folder. Paste the path into the Windows Run dialog (Win + R).

%LOCALAPPDATA%\VodkaRDNA-X4\Sauvegardes

The “avant” folder holds the original files that were replaced. Restore removes
files added by the tool and preserves unrelated launcher and game settings
changed since installation. If another program has replaced a module, restore
stops to protect the changed file. Keep your backups private because they
contain local configuration data.

TROUBLESHOOTING

• Profile missing — click Browse and select launcher-config.json. The default
  folder is %APPDATA%\app.vglalala.vodka-rdna\
  The RDNA folder must contain its original README.md, vodka.exe,
  vodka-launcher.exe and the FSR libraries. Use local paths.
• Another module detected — this tool accepts the matching profile files and
  the supported stock 0.9.5 release. For other versions use their original
  installer to restore your previous setup. Keep a copy of any custom settings.
  Avoid deleting unfamiliar files.
• Extraction failed — the tool uses Windows tar.exe or an existing installation
  of 64-bit 7-Zip in its standard folder. https://www.7-zip.org/
• ×4 unconfirmed — play a session and press Insert. Check for FSR FG input,
  XeFG output and a 4x multiplier. Use Restore if the game becomes unstable.
• Download failed — place the two original archives listed below next to
  XeFG-Multi-Launcher-x4x6.exe without extracting them. Setup rejects other versions or
  files with different checksums.

ORIGINAL PROJECT ARCHIVES

OptiScaler   /   10.0.0-pre1   /   ce7aba6e
https://github.com/optiscaler/OptiScaler-nightly/releases/tag/nightly-20261217
OptiScaler_v10.0.0-pre1_20261217_ce7aba6e.7z
SHA-256   05FBBBF55AA8DC65725246DA984630FF318C25083FB79634090ADD4B899975DF

MFG Unlocker   /   1.7.3
https://github.com/dashdogy/MFG-Unlocker/releases/tag/v1.7.3
MFGUnlocker-v1.7.3.zip
SHA-256   004A22747FD00AA0EA906B5D9A6F2F7EF35578631B7F3849DA73CBA811CD1222

DOCUMENTATION

https://github.com/dashdogy/MFG-Unlocker/blob/main/docs/optiscaler.md
https://github.com/dashdogy/MFG-Unlocker/blob/main/docs/xemfg.md
https://github.com/optiscaler/OptiScaler/wiki/Manual-Installation
https://github.com/VGLALALA/vodka-rdna/releases/tag/v1.4.2-pre.3

See README.md for Windows build instructions.
