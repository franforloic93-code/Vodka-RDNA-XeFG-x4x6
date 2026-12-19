using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Map=System.Collections.Generic.Dictionary<string,object>;

namespace ProfilRadeon {
// Discovery is read-only. Only Remember writes a local preference. No whole-disk scans and no executable is launched.
// Paths from a launcher configuration still need local path, filename,
// runtime and conflict checks. Only the VODKA RDNA button selects a JSON.
internal sealed class Launchers {
    public static readonly string[] Ids={"rdna","revictory","vodka","americas","cnf-amd","cnf-community","cnf-original",LarpMoreBetter.Id};
    public static readonly string[] Names={"VODKA RDNA","ReVIctory","VODKA","Americas","CNF AMD","CNF Community","CNF Original",LarpMoreBetter.Title};
    readonly string local,roaming;
    readonly bool desktop;
    readonly List<string> hints=new List<string>();
    readonly Dictionary<string,Map> homes=new Dictionary<string,Map>(StringComparer.OrdinalIgnoreCase);
    public Launchers():this(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),WindowsHints.Get()){desktop=true;}
    // Tests supply isolated Windows locations and synthetic launcher paths.
    internal Launchers(string local,string roaming, IEnumerable<string> shortcuts=null) {
        this.local=local;this.roaming=roaming;
        string home=Path.Combine(local,"AmericasLauncher");
        Map primary=Json(Path.Combine(home,"config.json"));
        homes.Add(home,primary);
        var targets=new List<string>(shortcuts??new string[0]);
        string gameFolder=Local(Field(primary,"GameFolder")),game=Local(Field(primary,"GameExe"));
        if(gameFolder!=null)targets.Add(Path.Combine(gameFolder,"AmericasLauncher.exe"));
        if(game!=null)targets.Add(Path.Combine(Path.GetDirectoryName(game),"AmericasLauncher.exe"));
        foreach(string raw in targets) {
            string exe=Local(raw);
            if(exe==null||!File.Exists(exe)||hints.Contains(exe,StringComparer.OrdinalIgnoreCase))continue;
            hints.Add(exe);
            if(!Util.Same(Path.GetFileName(exe),"AmericasLauncher.exe"))continue;
            string folder=Path.GetDirectoryName(exe);
            string marker=Local(Path.Combine(folder,"portable.txt"));
            if(marker==null||!File.Exists(marker))continue;
            string alt=Local(Path.Combine(folder,@"LauncherData\AmericasLauncher"));
            if(alt!=null&&!homes.ContainsKey(alt))homes.Add(alt,Json(Path.Combine(alt,"config.json")));
        }
    }
    internal static string ReadSmall(string file) {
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
    internal static string Local(string raw) {
        if(String.IsNullOrWhiteSpace(raw))return null;
        try {
            string path=Util.Full(raw);
            var drive=new DriveInfo(Path.GetPathRoot(path));
            if(drive.DriveType!=DriveType.Fixed&&drive.DriveType!=DriveType.Removable)return null;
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
    static void Runner(List<string> result,string id,string name,string home,Map settings) {
        string linked=Field(Child(settings,"LinkedRunners"),id);
        Add(result,linked,name);
        string root=Local(Field(settings,"CustomRunnersDir"));
        if(root==null||!Directory.Exists(root))root=home;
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
    static string CnfSuffix(string id) {
        return id=="cnf-amd"?"-AMD":id=="cnf-community"?"-Community":"";
    }
    // Same executable in three editions. Match Americas' BUILD.txt markers
    // before using conventional folder names, including on renamed installs.
    internal static string CnfEdition(string path) {
        if(!Util.Same(Path.GetFileName(path),"larp.exe")||LarpMoreBetter.RootOf(path)!=null)return null;
        string safe=Local(path);
        if(safe==null)return null;
        string bin=Path.GetDirectoryName(safe);
        if(!Util.Same(Path.GetFileName(bin),"bin"))return null;
        string root=Path.GetDirectoryName(bin);
        if(String.IsNullOrEmpty(root)||root.Length<=3)return null;
        string build=ReadSmall(Path.Combine(root,"BUILD.txt")).TrimStart();
        if(build.StartsWith("LarpCity",StringComparison.OrdinalIgnoreCase))return "cnf-community";
        if(build.IndexOf("iceboerg00/larp-amd",StringComparison.OrdinalIgnoreCase)>=0 ||
           build.IndexOf("iceboerg00--larp-amd",StringComparison.OrdinalIgnoreCase)>=0)return "cnf-amd";
        foreach(string variant in new[]{"cnf-original","cnf-community","cnf-amd"})
            if(Util.Same(Path.GetFileName(root),"CNF-Larp"+CnfSuffix(variant)))return variant;
        return null;
    }
    internal static string Label(string path) {
        string name=Path.GetFileName(path);
        if(LarpMoreBetter.RootOf(path)!=null)return LarpMoreBetter.Title;
        if(Util.Same(name,"larp.exe")){
            int index=Array.IndexOf(Ids,CnfEdition(path));
            return index<0?"CNF":Names[index];
        }
        if(Util.Same(name,"victory.exe"))return "ReVIctory";
        return Util.Same(name,Target.AppKey)?"VODKA RDNA":"VODKA";
    }
    static void FromAmericas(List<string> result,string id,string home,Map settings) {
        string data=Path.GetDirectoryName(home);
        if(id=="revictory") {
            string folder=Local(Field(settings,"ReVIctoryFolder"));
            if(folder!=null)Add(result,Path.Combine(folder,"victory.exe"),"victory.exe");
            Add(result,Field(settings,"LauncherInstalledReVIctoryExe"),"victory.exe");
            Runner(result,id,"victory.exe",home,settings);
            Add(result,Path.Combine(data,@"revictory\victory.exe"),"victory.exe");
        } else if(id=="vodka"){
            Runner(result,id,"vodka.exe",home,settings);
        } else if(id=="cnf-amd"||id=="cnf-community"||id=="cnf-original"){
            string kind=id=="cnf-amd"?"Amd":id=="cnf-community"?"Community":"";
            string d=Local(Field(settings,"Cnf"+kind+"Folder"));
            if(d==null||Local(Path.Combine(d,@"bin\larp.exe"))==null||!File.Exists(Path.Combine(d,@"bin\larp.exe")))
                d=Path.Combine(data,"CNF-Larp"+CnfSuffix(id));
            string candidate=Path.Combine(d,"bin","larp.exe");
            string edition=CnfEdition(candidate);
            if((edition==null||edition==id)&&LarpMoreBetter.RootOf(candidate)==null)Add(result,candidate,"larp.exe");
        }
    }
    public List<string> Find(string id) {
        var result=new List<string>();
        if(id==LarpMoreBetter.Id){
            foreach(string path in LarpMoreBetter.Locations(local,hints,desktop))
                Add(result,path,Path.GetFileName(path));
            return result;
        }
        if(id=="rdna"){
            Add(result,Path.Combine(roaming,@"app.vglalala.vodka-rdna\launcher-config.json"),Target.AppKey);
            return result;
        }
        foreach(var item in homes){
            if(id=="americas"){
                foreach(string key in new[]{"revictory","vodka","cnf-amd","cnf-community","cnf-original"})
                    FromAmericas(result,key,item.Key,item.Value);
            }else FromAmericas(result,id,item.Key,item.Value);
        }
        if(id=="vodka"){
            string cfg=Path.Combine(roaming,@"app.skuza.vodka\launcher-config.json");
            Add(result,Field(Child(Json(cfg),"paths"),"larpExe"),"vodka.exe");
        }
        foreach(string exe in hints){
            if(id=="revictory")Add(result,exe,"victory.exe");
            if(id=="vodka"){
                Add(result,exe,"vodka.exe");
                if(Util.Same(Path.GetFileName(exe),"vodka-launcher.exe"))
                    Add(result,Path.Combine(Path.GetDirectoryName(exe),"vodka.exe"),"vodka.exe");
            }
            if(id.StartsWith("cnf-",StringComparison.Ordinal)){
                string path=exe;
                if(Util.Same(Path.GetFileName(exe),"series-s.cmd")||Util.Same(Path.GetFileName(exe),"series-x.cmd"))
                    path=Path.Combine(Path.GetDirectoryName(exe),@"bin\larp.exe");
                if(CnfEdition(path)==id)Add(result,path,"larp.exe");
            }
        }
        return result;
    }
    internal static bool Matches(string id,string path) {
        if(!Ids.Contains(id))return false;
        string name=Path.GetFileName(path);
        if(id==LarpMoreBetter.Id)return LarpMoreBetter.EngineName(name)&&LarpMoreBetter.RootOf(path)!=null;
        if(LarpMoreBetter.EngineName(name)&&LarpMoreBetter.RootOf(path)!=null)return false;
        if(id=="americas")return new[]{"larp.exe","vodka.exe","victory.exe"}.Contains(name,StringComparer.OrdinalIgnoreCase);
        if(id.StartsWith("cnf-",StringComparison.Ordinal)){
            string edition=CnfEdition(path);
            return Util.Same(name,"larp.exe")&&(edition==null||id==edition);
        }
        return Util.Same(name,id=="rdna"?Target.AppKey:id=="revictory"?"victory.exe":"vodka.exe");
    }
    // Distinguish a valid location that needs attention from an unrelated
    // file (notably the RDNA edition, which also uses vodka.exe).
    enum State { Invalid, Blocked, Ready }
    static State Assess(string path,string store) {
        Target t=null;
        try {
            t=new Target(path,store);
            // Keep a managed installation accessible for verification and
            // restore. The installer repeats all checks before writing.
            if(t.Manual&&new Engine(t,null).Last()==null)t.Preflight();
            return State.Ready;
        }catch(IOException){}catch(InvalidDataException){}catch(UnauthorizedAccessException){}
         catch(ArgumentException){}catch(InvalidOperationException){}catch(NotSupportedException){}catch(FormatException){}
        return t==null?State.Invalid:State.Blocked;
    }
    string Preference(string id) {return Path.Combine(local,@"VodkaRDNA-X4\Launchers",id+".txt");}
    // Only explicit choices are stored. No machine paths travel in the ZIP.
    public bool Remember(string id,string chosen,string store) {
        string path=Local(chosen);
        if(path==null||!Matches(id,path)||Assess(path,store)!=State.Ready)return false;
        string target=Preference(id),tmp=null;
        try{
            Util.Safe(target);
            string parent=Path.GetDirectoryName(target);
            Directory.CreateDirectory(parent);
            tmp=Path.Combine(parent,Guid.NewGuid().ToString("N")+".tmp");
            using(var file=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write))
            using(var writer=new StreamWriter(file,Util.Utf))writer.Write(path);
            if(File.Exists(target))File.Replace(tmp,target,null);else File.Move(tmp,target);
            return true;
        }catch(IOException){}catch(UnauthorizedAccessException){}
        finally{if(tmp!=null)try{File.Delete(tmp);}catch(IOException){}catch(UnauthorizedAccessException){}}
        return false;
    }
    internal List<string> Choices(string id,string store,bool reselect=false) {
        if(!Ids.Contains(id))return new List<string>();
        string saved=Local(ReadSmall(Preference(id)).Trim());
        if(id==LarpMoreBetter.Id&&saved!=null)saved=LarpMoreBetter.ForProfile(saved,store);
        if(saved!=null&&(!Matches(id,saved)||Assess(saved,store)==State.Invalid))saved=null;
        if(!reselect&&saved!=null)return new List<string>{saved};
        var all=Find(id);
        if(id==LarpMoreBetter.Id){
            all=all.Select(x=>LarpMoreBetter.ForProfile(x,store)).Where(x=>x!=null)
                   .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }
        if(saved!=null)Add(all,saved,Path.GetFileName(saved));
        var usable=new List<string>();
        var blocked=new List<string>();
        foreach(string path in all){
            State state=Assess(path,store);
            if(state==State.Ready)usable.Add(path);
            if(state==State.Blocked)blocked.Add(path);
        }
        // Keep diagnostics available when all candidates are blocked.
        return usable.Count==0?blocked:usable;
    }
}
// Only read the target of an existing local shortcut. Never resolve a
// missing target, follow a network path, save the shortcut or run it.
internal static class WindowsHints {
    [System.Runtime.InteropServices.ComImport,
     System.Runtime.InteropServices.Guid("000214F9-0000-0000-C000-000000000046"),
     System.Runtime.InteropServices.InterfaceType(System.Runtime.InteropServices.ComInterfaceType.InterfaceIsIUnknown)]
    interface IShellLinkW {
        void GetPath([System.Runtime.InteropServices.Out,System.Runtime.InteropServices.MarshalAs(
            System.Runtime.InteropServices.UnmanagedType.LPWStr)] System.Text.StringBuilder path,
            int count,IntPtr data,uint flags);
    }
    internal static string ReadLink(string file) {
        object link=null;
        try {
            Util.Safe(file);
            if(!Util.Same(Path.GetExtension(file),".lnk")||new FileInfo(file).Length>262144)return null;
            link=Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("00021401-0000-0000-C000-000000000046")));
            ((System.Runtime.InteropServices.ComTypes.IPersistFile)link).Load(file,0);
            var buffer=new System.Text.StringBuilder(1024);
            ((IShellLinkW)link).GetPath(buffer,buffer.Capacity,IntPtr.Zero,4);
            return Environment.ExpandEnvironmentVariables(buffer.ToString());
        } catch(IOException){}catch(UnauthorizedAccessException){}catch(ArgumentException){}
          catch(System.Runtime.InteropServices.COMException){}catch(InvalidCastException){}
        finally { if(link!=null)System.Runtime.InteropServices.Marshal.FinalReleaseComObject(link); }
        return null;
    }
    static bool Relevant(string path){
        return System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(path),
            @"americas|revictory|vodka|cnf|larpcity|larp[-_ ]amd|larp.*more.*better|larp[-_ ]launcher|^larp\.lnk$",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    }
    // Several unrelated builds are named victory.exe. A process name
    // alone does not identify a standalone ReVIctory installation.
    static void Hint(List<string> result,string path,string label=""){
        if(String.IsNullOrWhiteSpace(path))return;
        if(path.EndsWith(@"\victory.exe",StringComparison.OrdinalIgnoreCase) &&
           label.IndexOf("revictory",StringComparison.OrdinalIgnoreCase)<0 &&
           path.IndexOf("revictory",StringComparison.OrdinalIgnoreCase)<0)return;
        result.Add(path);
    }
    static void Shortcuts(List<string> result,string dir,int depth) {
        if(String.IsNullOrEmpty(dir))return;
        try {
            Util.Safe(dir);
            if(!Directory.Exists(dir))return;
            foreach(string lnk in Directory.EnumerateFiles(dir,"*.lnk").Where(Relevant).Take(20)) {
                string exe=ReadLink(lnk);
                Hint(result,exe,Path.GetFileName(lnk));
            }
            if(depth>0)foreach(string sub in Directory.EnumerateDirectories(dir).Where(Relevant).Take(15))
                Shortcuts(result,sub,depth-1);
        } catch(IOException){}catch(UnauthorizedAccessException){}catch(ArgumentException){}
    }
    public static IEnumerable<string> Get() {
        var result=new List<string>();
        foreach(var folder in new[]{Environment.SpecialFolder.DesktopDirectory,Environment.SpecialFolder.CommonDesktopDirectory,
                                   Environment.SpecialFolder.Programs,Environment.SpecialFolder.CommonPrograms})
            Shortcuts(result,Environment.GetFolderPath(folder),1);
        int session;
        using(var current=System.Diagnostics.Process.GetCurrentProcess())session=current.SessionId;
        foreach(string name in new[]{"AmericasLauncher","victory","vodka","vodka-launcher","larp","larp-launcher","larp-znver5"}){
            foreach(var hive in new[]{Microsoft.Win32.Registry.CurrentUser,Microsoft.Win32.Registry.LocalMachine}){
                try{
                    using(var key=hive.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\App Paths\"+name+".exe",false)){
                        string entry=key==null?null:key.GetValue("") as string;
                        if(!String.IsNullOrWhiteSpace(entry))Hint(result,entry.Trim().Trim('"'));
                    }
                }catch(IOException){}catch(System.Security.SecurityException){}catch(UnauthorizedAccessException){}
            }
            foreach(var p in System.Diagnostics.Process.GetProcessesByName(name))
                using(p)try{
                    if(p.SessionId==session){
                        var module=p.MainModule;
                        if(module!=null)Hint(result,module.FileName);
                    }
                }catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){}catch(NotSupportedException){}
        }
        result.Add(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"AmericasLauncher.exe"));
        foreach(var folder in new[]{Environment.SpecialFolder.LocalApplicationData,Environment.SpecialFolder.ProgramFiles,
                                     Environment.SpecialFolder.ProgramFilesX86}) {
            string root=Environment.GetFolderPath(folder);
            result.Add(Path.Combine(root,"AmericasLauncher","AmericasLauncher.exe"));
            result.Add(Path.Combine(root,"Programs","AmericasLauncher","AmericasLauncher.exe"));
        }
        return result;
    }
}
}
