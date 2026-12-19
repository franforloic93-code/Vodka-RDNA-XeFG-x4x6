using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ProfilRadeon {
// A launcher can start the renderer from a different directory. Only the
// selected offline game owns this manual profile. Never open it as JSON.
internal static class ManualGame {
    internal const string VariantChanged="Le moteur LARP More Better a changé. Cliquez à nouveau sur son bouton avant d’installer.";
    internal const string InvalidExe="Choisissez le jeu Windows x64, pas le lanceur, un outil ou un installateur.";
    internal const string Missing="Composant FSR FG DX12 x64 introuvable. Installez FidelityFX depuis votre lanceur et vérifiez le dossier du jeu.";
    internal const string Shared="Le jeu partage ce dossier avec un lanceur. Choisissez une installation séparée du moteur de jeu.";
    internal const string Reserved="Cette installation VODKA RDNA utilise le bouton « VODKA RDNA » et son fichier launcher-config.json.";
    internal const string Conflict="Un profil ou un module existe déjà dans ce dossier. Restaurez-le depuis son outil d’origine avant toute nouvelle installation.";
    internal const string Offline="Jeu protégé détecté. Ce mode est réservé au solo hors ligne sans anti-triche.";
    internal const string Closed="Fermez le jeu sélectionné et son lanceur avant de modifier les fichiers.";
    internal const string Confirm="Confirmez le mode solo hors ligne et FSR FG ×2 dans le jeu.";
    internal const string Wrong="Cette sauvegarde appartient à un autre exécutable. Sélectionnez le jeu d’origine.";
    internal const string Only="Option réservée à VODKA RDNA.";
    internal const string Installed="Profil ×4 installé. Activez FSR FG ×2 dans votre lanceur ou en jeu. Inser ouvre OptiScaler, Page ↑ affiche les FPS.";
    internal const string Verified="Fichiers et profil ×4 conformes. Vérifiez la sortie XeFG en jeu avec Inser. Ce contrôle ne mesure pas les FPS.";
    internal const string Changed="Le profil OptiScaler diffère du ×4. Si vous avez choisi ×6, vérifiez la sortie dans le menu Inser.";
    internal const string Incomplete="Fichiers OptiScaler ou MFG absents ou modifiés. Vérifiez le dossier du jeu.";
    // Read the file header only. The installer never loads or runs the game.
    static bool IsX64(string path,bool dll) {
        Util.Safe(path);
        if(!File.Exists(path))return false;
        using(var file=File.OpenRead(path))
        using(var input=new BinaryReader(file)) {
            if(file.Length<64 || input.ReadUInt16()!=0x5a4d)return false;
            file.Position=60;int offset=input.ReadInt32();
            if(offset<64||offset>file.Length-26)return false;
            file.Position=offset;
            if(input.ReadUInt32()!=0x4550||input.ReadUInt16()!=0x8664||input.ReadUInt16()==0)return false;
            file.Position=offset+20;
            int size=input.ReadUInt16(), flags=input.ReadUInt16();
            return size>=112 && file.Length-offset-24>=size && (flags&2)!=0 &&
                ((flags&0x2000)!=0)==dll && input.ReadUInt16()==0x20b;
        }
    }
    internal static void Validate(string exe) {
        string dir=Path.GetDirectoryName(exe),name=Path.GetFileName(exe);
        if(String.IsNullOrEmpty(dir)||dir.Length<=3||
           !Regex.IsMatch(name,@"^[\p{L}\p{N}_][\p{L}\p{N} _.()+'-]*\.exe$",RegexOptions.IgnoreCase)||
           Regex.IsMatch(name,@"launch(er)?|installer|setup|unins|crashreport|updater|anticheat|^shader39\.|^vodka-rdna-x4\.",RegexOptions.IgnoreCase)||
           !IsX64(exe,false))throw new IOException(InvalidExe);
        string windows=Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        if(Util.Same(windows,dir)||dir.StartsWith(windows+"\\",StringComparison.OrdinalIgnoreCase)||
           Util.Same(dir,Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles))||
           Util.Same(dir,Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)))
            throw new IOException(InvalidExe);
        string readme=Path.Combine(dir,"README.md");Util.Safe(readme);
        if(File.Exists(readme)&&File.ReadLines(readme).Take(5).Any(s=>Util.Same(s.Trim(),"# vodka-rdna")))
            throw new IOException(Reserved);
    }
    static IEnumerable<string> RuntimeDirs(string dir){
        foreach(var sub in new[]{"","fsr","ffx","FidelityFX","AMD_FidelityFX","bin",@"bin\fsr",@"bin\x64",@"plugins\fsr",@"plugins\FidelityFX",@"runtime\fsr",@"runtimes\fsr"}) {
            yield return Path.Combine(dir,sub);
        }
        // Americas Launcher also builds ReVIctory under target/release, with
        // a versioned FidelityFX runtime in the same runner's bin directory.
        var root=new DirectoryInfo(dir);
        var bins=new List<string>{Path.Combine(dir,"bin"),dir};
        if(Util.Same(root.Name,"release") && root.Parent!=null && Util.Same(root.Parent.Name,"target") &&
           root.Parent.Parent!=null)bins.Add(Path.Combine(root.Parent.Parent.FullName,"bin"));
        foreach(var bin in bins) {
            Util.Safe(bin);
            if(!Directory.Exists(bin))continue;
            foreach(string d in Directory.EnumerateDirectories(bin,"fidelityfx-*").Take(32))
                if(Regex.IsMatch(Path.GetFileName(d),@"^fidelityfx-[0-9.]+$",RegexOptions.IgnoreCase))yield return d;
        }
    }
    static bool HasFsr(string dir){
        foreach(var d in RuntimeDirs(dir)){
            if(!Directory.Exists(d))continue;
            if(IsX64(Path.Combine(d,"amd_fidelityfx_dx12.dll"),true))return true;
            if(new[]{"loader","framegeneration","upscaler"}.All(x=>
                IsX64(Path.Combine(d,"amd_fidelityfx_"+x+"_dx12.dll"),true)))return true;
        }
        return false;
    }
    internal static void CheckInstall(Target t) {
        Validate(t.Config);
        string current=LarpMoreBetter.Resolve(t.Config);
        if(current!=null&&!Util.Same(current,t.Config))throw new IOException(VariantChanged);
        foreach(var rel in new[]{"EasyAntiCheat","EasyAntiCheat_EOS","BattlEye","BEService.exe","start_protected_game.exe","EasyAntiCheat_EOS_Setup.exe"}){
            string path=Path.Combine(t.Dir,rel);
            if(Directory.Exists(path)||File.Exists(path))throw new IOException(Offline);
        }
        foreach(var host in new[]{"AmericasLauncher.exe","Foxhound.exe","vodka-launcher.exe"})
            if(File.Exists(Path.Combine(t.Dir,host)))throw new IOException(Shared);
        if(!HasFsr(t.Dir))throw new IOException(Missing);
        if(new Engine(t,null).Last()!=null||File.Exists(t.Resolve(Package.Main))||
           File.Exists(t.Resolve(Package.Ini))||File.Exists(t.Resolve(Package.Plugin)))
            throw new IOException(Conflict);
    }
    internal static void CheckClosed(string exe) {
        string root=LarpMoreBetter.RootOf(exe);
        string stem=Path.GetFileNameWithoutExtension(exe);
        string[] names=root==null?new[]{stem,"launcher",stem+"-launcher"}:
            new[]{"larp","larp-znver5","larp-launcher","launcher"};
        foreach(var name in names){
            var procs=Process.GetProcessesByName(name);
            try{
                foreach(var p in procs) {
                    string file;
                    try{file=p.MainModule.FileName;}
                    catch(InvalidOperationException){continue;}
                    catch(System.ComponentModel.Win32Exception){if(Util.Same(name,"launcher"))continue;throw new IOException(Closed);}
                    if(Util.Same(Path.GetDirectoryName(file),Path.GetDirectoryName(exe))||
                       (root!=null&&Util.Same(name,"larp-launcher")&&Util.Same(Path.GetDirectoryName(file),root)))
                        throw new IOException(Closed);
                }
            }finally{foreach(var p in procs)p.Dispose();}
        }
    }
    internal static string Verify(Target t) {
        foreach(var f in Package.Files) {
            string path=t.Resolve(f.Key);Util.Safe(path);
            if(f.Key!=Package.Ini && Util.Hash(path)!=f.Value)return Incomplete;
        }
        var ini=new Ini(Util.ReadText(t.Resolve(Package.Ini)));
        foreach(var item in t.OptiSettings()) {
            var k=item.Key.Split('.');
            if(!Util.Same(ini.Get(k[0],k[1]),item.Value))return Changed;
        }
        if(!HasFsr(t.Dir))return Missing;
        return Verified;
    }
}
}
