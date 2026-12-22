using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Map = System.Collections.Generic.Dictionary<string,object>;
using Pairs = System.Collections.Generic.Dictionary<string,string>;

namespace ProfilRadeon {
internal static class VodkaClean {
    public const string Guard="LARP_GUARD_MESH_INDIRECT", Unlock="LARP_XESS_MFG_UNLOCK";
    public static readonly string[] RemovedOverrides={"LARP_FRAME_GENERATOR","LARP_FRAME_GENERATION","LARP_XESS_FG","LARP_MFG_UNLOCKER"};
    public static readonly string[] EnvKeys=RemovedOverrides.Concat(new[]{Target.Pause,Guard,Unlock}).ToArray();
    public static readonly Pairs Picture=new Pairs{{"upscaler","fsr"},{"upscaler_mode","native"},{"fsr_version","4"},{"frame_generator","fsr"},{"frame_generation","2x"}};
    public static readonly Pairs Opti=new Pairs{{"FSR.UpscalerIndex","0"},{"FSR.Fsr4GpuSupport","2"},{"FSR.Fsr4Model","1"}};
    public static readonly Pairs Libraries=new Pairs{{"Libraries.XeSSPath","libxess.dll"},{"Libraries.XeFGPath","libxess_fg.dll"},{"Libraries.XeLLPath","libxell.dll"}};

    public static bool Supported(Target t) {
        if(t==null)return false;
        try {
            string changelog=Path.Combine(t.Dir,"CHANGELOG.md");
            Util.Safe(changelog);
            string release=File.ReadLines(changelog).FirstOrDefault(s=>s.StartsWith("## ",StringComparison.Ordinal));
            return release!=null && Regex.IsMatch(release,@"^## 1\.5\.0-pre\.2(?:\s|$)");
        } catch {return false;}
    }
    internal static Pairs PackManifest() {
        var entries=new Pairs(StringComparer.OrdinalIgnoreCase);
        using(var stream=typeof(VodkaClean).Assembly.GetManifestResourceStream("vodka-shaders-081.sha256")) {
            if(stream==null)throw new IOException("Le manifeste des shaders 0.8.1 manque.");
            using(var reader=new StreamReader(stream)) {
                string line;
                while((line=reader.ReadLine())!=null) {
                    var m=Regex.Match(line,@"^([0-9A-Fa-f]{64})  ([A-Za-z0-9_.-]+)$");
                    if(!m.Success || m.Groups[2].Value=="." || m.Groups[2].Value=="..")
                        throw new IOException("Manifeste de shaders invalide.");
                    entries.Add(m.Groups[2].Value,m.Groups[1].Value.ToUpperInvariant());
                }
            }
        }
        if(entries.Count!=182)throw new IOException("Manifeste de shaders incomplet.");
        return entries;
    }
    public static string ValidatePack(Target t,string folder) {
        string full=Util.Full(folder); Util.Safe(full);
        if(Util.Same(full,t.Dir)||full.StartsWith(t.Dir+"\\",StringComparison.OrdinalIgnoreCase))
            throw new IOException("Placez les shaders 0.8.1 dans un dossier externe à Vodka.");
        if(!Directory.Exists(full)||Directory.GetDirectories(full).Length!=0)
            throw new IOException("Sélectionnez le dossier shader-replace 0.8.1 (182 fichiers).");
        var expected=PackManifest();
        var files=Directory.GetFiles(full);
        if(files.Length!=expected.Count)throw new IOException("Le pack 0.8.1 doit contenir exactement 182 fichiers.");
        foreach(string file in files) {
            Util.Safe(file);
            string digest;
            if(!expected.TryGetValue(Path.GetFileName(file),out digest)||Util.Hash(file)!=digest)
                throw new IOException("Shader 0.8.1 différent ou inconnu : "+Path.GetFileName(file));
        }
        return full;
    }
    public static bool Pinned(Target t) {
        if(!Supported(t))return false;
        try {
            var paths=Util.Sub(Util.Read(Util.ReadText(t.Config)),"paths");
            ValidatePack(t,Util.Str(paths,"shaderReplace"));return true;
        }catch(Exception){return false;}
    }
    public static string FindPack(Target t) {
        var paths=Util.Sub(Util.Read(Util.ReadText(t.Config)),"paths");
        foreach(string folder in new[]{Util.Str(paths,"shaderReplace"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"Vodka-shaders-v0.8.1")}) {
            if(String.IsNullOrEmpty(folder))continue;
            try{return ValidatePack(t,folder);}catch(IOException){}catch(UnauthorizedAccessException){}
        }
        return null;
    }
    public static void CheckLibraries(Target t) {
        foreach(var x in Libraries) {
            string local=Path.Combine(t.Dir,"xess",x.Value);
            Util.Safe(local);
            if(Util.Hash(local)!=Package.Files[@"OptiScaler\"+x.Value])
                throw new IOException("Runtime XeSS de Vodka non conforme au profil testé : "+x.Value);
        }
    }
    public static void Configure(Map doc,string pack,bool noPause) {
        var launch=Util.Sub(doc,"launch");
        var env=Util.Sub(launch,"customEnv",true);
        foreach(string key in RemovedOverrides)RemoveIgnoreCase(env,key);
        foreach(string key in new[]{Guard,Unlock})RemoveAliases(env,key);
        env[Guard]="1";env[Unlock]="0";
        if(noPause){RemoveAliases(env,Target.Pause);env[Target.Pause]="0";}
        launch["useMfgUnlocker"]=false;
        Util.Sub(doc,"paths")["shaderReplace"]=pack;
    }
    static void RemoveAliases(Map env,string key) {foreach(string k in env.Keys.Where(x=>x!=key&&Util.Same(x,key)).ToArray())env.Remove(k);}
    static void RemoveIgnoreCase(Map env,string key) {
        foreach(string k in env.Keys.Where(x=>Util.Same(x,key)).ToArray())env.Remove(k);
    }
    public static IEnumerable<string> Problems(Target t,Map doc) {
        var issues=new List<string>();
        var launch=Util.Sub(doc,"launch");var env=Util.Sub(launch,"customEnv",true);
        if(!Supported(t))issues.Add("VODKA 1.5.0-pre.2");
        if(Util.Str(env,Guard)!="1")issues.Add(Guard);
        if(Util.Str(env,Unlock)!="0")issues.Add(Unlock);
        foreach(string key in RemovedOverrides)if(env.Keys.Any(x=>Util.Same(key,x)))issues.Add(key);
        try{ValidatePack(t,Util.Str(Util.Sub(doc,"paths"),"shaderReplace"));}catch(Exception){issues.Add("shader-replace 0.8.1");}
        try{CheckLibraries(t);}catch(Exception){issues.Add("XeSS runtime");}
        return issues;
    }
}
}
