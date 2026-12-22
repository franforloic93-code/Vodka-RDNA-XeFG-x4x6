XeFG for VODKA RDNA  |  1.3.0-preview.8
Windows x64 • FR / EN • Unsigned test build

REQUIREMENTS
VODKA RDNA 1.5.0-pre.2, matching standard x64 vodka.exe and launcher.
Designed on an RX 7700 XT 12 GB. The installer also recognizes RX 7800 XT
and RX 7900 GRE / XT / XTX. Those cards have not been tested here.
Offline single-player only, without anti-cheat. Stability is not guaranteed.
Do not disable Windows security features to use this tool.

INSTALLATION
1. Install AMD FidelityFX and XeSS through VODKA. Play once, then close
   the game and launcher.
2. Extract the ZIP and open XeFG-VODKA-RDNA.exe. Check the detected folder.
   Browse selects a different launcher-config.json if necessary.
3. Choose ×6 (experimental) or ×4. Confirm offline play and apply the profile.
   Keep the game and launcher closed until the operation finishes.
4. Use Prepare Shaders once in VODKA, then play. Use Verify afterwards.

CHANGES
Native FSR 4, FSR FG ×2 input, XeFG ×6 or ×4 output through OptiScaler.
Disables internal MFG, enables the indirect mesh guard and disables
high-speed FG pause. Keeps your VRAM budget, intro and other graphics options.
Pins 182 verified upstream shaders from 0.8.1. Automatic shader updates
remain off while this folder is selected. No custom shadow or reflection fixes.

TROUBLESHOOTING
Close VODKA. Verify checks the profile and launcher log for GPU crashes
and safe starts. The requested multiplier does not measure displayed FPS.
Try ×4 for stuttering. After a crash, use Restore to undo the last change.
Repeat if several profiles were applied. If a restore fails, keep the error
message and backups. Never delete DLLs by hand.
Backup folder: %LOCALAPPDATA%\VodkaRDNA-X4\Sauvegardes
Game saves are untouched. Downloaded shader folders remain on disk.
A setup created outside this installer may have no previous backup.

OFFLINE
Required archives are fetched from GitHub and verified. For offline use,
put all three original archives beside the executable. DEPENDENCIES.txt
lists their URLs and SHA-256 hashes. The setup stops on a mismatch.
