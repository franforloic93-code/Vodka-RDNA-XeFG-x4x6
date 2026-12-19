using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using Microsoft.Win32;

namespace ProfilRadeon {
// Only inspect the launcher layout and settings. The target for OptiScaler
// is always one of the two game processes under bin, never the launcher.
internal static class LarpMoreBetter {
    public const string Id="larp-more-better", Title="LARP More Better";
    internal const string Host="larp-launcher.exe", BaseExe="larp.exe", ZenExe="larp-znver5.exe";
    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    static extern bool IsProcessorFeaturePresent(uint feature);

    // Mirror the Windows desktop launcher's prefer_zen / zen selection in
    // launcher/apps/larp-launcher/src/discover.rs. 41 = PF_AVX512F_INSTRUCTIONS_AVAILABLE.
    static bool HostZen5(){
        try{
            using(var key=Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0",false)){
                return key!=null && Util.Same(key.GetValue("VendorIdentifier") as string,"AuthenticAMD") &&
                   Regex.IsMatch(key.GetValue("Identifier") as string??"", @"\bFamily\s+26\b",RegexOptions.IgnoreCase) &&
                   IsProcessorFeaturePresent(41);
            }
        }catch(UnauthorizedAccessException){}catch(System.Security.SecurityException){}catch(IOException){}
        return false;
    }
    internal static bool PreferZen(string ini,string process,bool detected){
        string variant=process??"";
        foreach(string line in ini.Split('\n')){
            var match=Regex.Match(line.Split('#')[0],@"^\s*LARP_CPU_VARIANT\s*=\s*(.*)$");
            if(match.Success)variant=match.Groups[1].Value;
        }
        switch(variant.Trim().ToLowerInvariant()){
            case "znver5":return true;
            case "x86-64-v3":case "alderlake":return false;
            default:return detected;
        }
    }
    internal static bool EngineName(string name){
        return Util.Same(name,BaseExe)||Util.Same(name,ZenExe);
    }
    internal static string RootOf(string hint){
        string file=Launchers.Local(hint);
        if(file==null)return null;
        string name=Path.GetFileName(file),root=Path.GetDirectoryName(file);
        if(EngineName(name)){
            if(!Util.Same(Path.GetFileName(root),"bin"))return null;
            root=Path.GetDirectoryName(root);
        }else if(!Util.Same(name,Host)&&!Util.Same(name,"launcher.cmd")&&
                 !Util.Same(name,"series-s.cmd")&&!Util.Same(name,"series-x.cmd"))return null;
        if(String.IsNullOrEmpty(root)||root.Length<=3)return null;
        string host=Launchers.Local(Path.Combine(root,Host));
        string engine=Launchers.Local(Path.Combine(root,"bin",BaseExe));
        if(host==null||engine==null||!File.Exists(host)||!File.Exists(engine))return null;
        string build=Launchers.ReadSmall(Path.Combine(root,"BUILD.txt")).TrimStart();
        if(Regex.IsMatch(build,@"^larp[-_ ]more[-_ ]better\b",RegexOptions.IgnoreCase))return root;
        if(build.StartsWith("LarpCity",StringComparison.OrdinalIgnoreCase)||
           build.IndexOf("iceboerg00",StringComparison.OrdinalIgnoreCase)>=0)return null;
        // A renamed portable release can also carry a launcher manifest.
        string manifest=Launchers.Local(Path.Combine(root,"launcher-manifest.json"));
        string version=Launchers.Local(Path.Combine(root,@"bin\version.json"));
        string zen=Launchers.Local(Path.Combine(root,"bin",ZenExe));
        if(File.Exists(zen) && (File.Exists(manifest)||File.Exists(version)))return root;
        return null;
    }
    internal static string Resolve(string hint){
        string root=RootOf(hint);
        if(root==null)return null;
        string zen=Launchers.Local(Path.Combine(root,"bin",ZenExe));
        if(File.Exists(zen)&&PreferZen(Launchers.ReadSmall(Path.Combine(root,"env.ini")),
                                       Environment.GetEnvironmentVariable("LARP_CPU_VARIANT"),HostZen5()))return zen;
        return Path.Combine(root,"bin",BaseExe);
    }
    // A CPU setting can change between installation and restore. The backed
    // up executable remains the owner until that profile is restored.
    internal static string ForProfile(string hint,string store){
        string path=Resolve(hint);
        if(path==null)return null;
        try{
            var t=new Target(path,store);
            string backup=new Engine(t,null).Last();
            if(backup!=null){
                string file=Path.Combine(backup,"actif.json");
                Util.Safe(file);
                string owner=Launchers.Local(Util.Str(Util.Read(Util.ReadText(file)),"config"));
                if(owner!=null && EngineName(Path.GetFileName(owner)) &&
                   Util.Same(Path.GetDirectoryName(owner),t.Dir) && File.Exists(owner))return owner;
            }
        }catch(IOException){}catch(InvalidDataException){}catch(ArgumentException){}
         catch(InvalidOperationException){}catch(UnauthorizedAccessException){}
        return path;
    }
    internal static IEnumerable<string> Locations(string local,IEnumerable<string> hints,bool desktop){
        var candidates=new List<string>(hints);
        candidates.Add(Path.Combine(local,Id,Host));
        candidates.Add(Path.Combine(local,"Programs",Id,Host));
        candidates.Add(Path.Combine(local,"Programs",Title,Host));
        if(desktop){
            // Search only named application directories, never an entire drive.
            foreach(string parent in new[]{Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Downloads"),
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles)}){
                string folder=Launchers.Local(parent);
                if(folder==null)continue;
                try{
                    int count=0;
                    foreach(string d in Directory.EnumerateDirectories(folder,"larp*more*better*")){
                        if(++count>24)break;
                        candidates.Add(Path.Combine(d,Host));
                    }
                }catch(IOException){}catch(UnauthorizedAccessException){}
            }
        }
        foreach(string hint in candidates){
            string path=Resolve(hint);
            if(path!=null)yield return path;
        }
    }
}
}
