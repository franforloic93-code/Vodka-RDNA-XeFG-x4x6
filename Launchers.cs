using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Map=System.Collections.Generic.Dictionary<string,object>;

namespace ProfilRadeon {
// Discovery is read-only. No whole-disk scans and no executable is launched.
// Paths from a launcher configuration still need local path, filename,
// runtime and conflict checks. Only the VODKA RDNA button selects a JSON.
internal sealed class Launchers {
    public static readonly string[] Ids={"rdna","revictory","vodka","americas","cnf-amd","cnf-community","cnf-original"};
    public static readonly string[] Names={"VODKA RDNA","ReVIctory","VODKA","Americas","CNF AMD","CNF Community","CNF Original"};
    readonly string local,roaming,home;
    readonly Map settings;
    public Launchers():this(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)){}
    internal Launchers(string local,string roaming) {
        this.local=local;this.roaming=roaming;
        home=Path.Combine(local,"AmericasLauncher");
        settings=Json(Path.Combine(home,"config.json"));
    }
    static string ReadSmall(string file) {
        try {
            Util.Safe(file);
            if(File.Exists(file)&&new FileInfo(file).Length<=1048576)return Util.ReadText(file);
        } catch(IOException){}catch(UnauthorizedAccessException){}catch(ArgumentException){}
        return "";
    }
    static Map Json(string path){
        var raw=ReadSmall(path);
        if(String.IsNullOrWhiteSpace(raw))return new Map();
        try{return Util.Read(raw);}
        catch(InvalidDataException){}
        catch(ArgumentException){}catch(InvalidOperationException){}catch(IOException){}catch(FormatException){}
        return new Map();
    }
    static string Field(Map obj,string key) {
        object value;
        return obj!=null && obj.TryGetValue(key,out value) && value is string?((string)value).Trim():"";
    }
    static Map Child(Map obj,string key){
        object value;
        return obj!=null && obj.TryGetValue(key,out value)?value as Map:null;
    }
    static string Local(string raw) {
        if(String.IsNullOrWhiteSpace(raw))return null;
        try {
            string path=Util.Full(raw);
            if(path.Length<=3||path.Length>255)return null;
            Util.Safe(path);return path;
        }catch(IOException){}catch(ArgumentException){}catch(NotSupportedException){}catch(UnauthorizedAccessException){}
        return null;
    }
    static void Add(List<string> result,string path,string expected){
        string safe=Local(path);
        if(safe!=null && Util.Same(Path.GetFileName(safe),expected)&&File.Exists(safe)&&
           !result.Contains(safe,StringComparer.OrdinalIgnoreCase))result.Add(safe);
    }
    static string Marked(string folder,string rel){
        if(String.IsNullOrWhiteSpace(rel)||rel.Contains("..")||rel.IndexOfAny(Path.GetInvalidPathChars())>=0||
           rel.Contains(":")||rel.StartsWith("\\")||rel.StartsWith("/"))return null;
        return Local(Path.Combine(folder,rel));
    }
    void Runner(List<string> result,string id,string name) {
        string linked=Field(Child(settings,"LinkedRunners"),id);
        Add(result,linked,name);
        string root=Local(Field(settings,"CustomRunnersDir"))??home;
        string rel=Path.Combine(root,"releases",id);
        var state=ReadSmall(Path.Combine(rel,".al-release.txt")).Split('\n').Select(x=>x.Trim()).ToArray();
        if(!state.Contains("active=0",StringComparer.OrdinalIgnoreCase)) {
            var line=state.FirstOrDefault(x=>x.StartsWith("exe=",StringComparison.OrdinalIgnoreCase));
            if(line!=null)Add(result,Marked(rel,line.Substring(4)),name);
        }
        string src=Path.Combine(root,"sources",id);
        string marker=ReadSmall(Path.Combine(src,".al-exe.txt")).Trim();
        Add(result,Marked(src,marker.Length==0?Path.Combine("target","release",name):marker),name);
    }
    public List<string> Find(string id) {
        var result=new List<string>();
        if(id=="rdna")Add(result,Path.Combine(roaming,@"app.vglalala.vodka-rdna\launcher-config.json"),Target.AppKey);
        else if(id=="americas"){
            foreach(var key in new[]{"revictory","vodka","cnf-amd","cnf-community","cnf-original"})
                foreach(var path in Find(key))if(!result.Contains(path,StringComparer.OrdinalIgnoreCase))result.Add(path);
        } else if(id=="revictory") {
            string folder=Local(Field(settings,"ReVIctoryFolder"));
            if(folder!=null)Add(result,Path.Combine(folder,"victory.exe"),"victory.exe");
            Add(result,Field(settings,"LauncherInstalledReVIctoryExe"),"victory.exe");
            Runner(result,id,"victory.exe");
            Add(result,Path.Combine(local,@"revictory\victory.exe"),"victory.exe");
        } else if(id=="vodka"){
            Runner(result,id,"vodka.exe");
            string cfg=Path.Combine(roaming,@"app.skuza.vodka\launcher-config.json");
            Add(result,Field(Child(Json(cfg),"paths"),"larpExe"),"vodka.exe");
        } else if(id=="cnf-amd"||id=="cnf-community"||id=="cnf-original"){
            string kind=id=="cnf-amd"?"Amd":id=="cnf-community"?"Community":"";
            string suffix=kind=="Amd"?"-AMD":kind==""?"":"-Community";
            string d=Local(Field(settings,"Cnf"+kind+"Folder"))??Path.Combine(local,"CNF-Larp"+suffix);
            Add(result,Path.Combine(d,"bin","larp.exe"),"larp.exe");
        }
        return result;
    }
}
}
