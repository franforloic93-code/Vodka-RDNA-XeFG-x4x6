// VODKA RDNA only. Windows x64, .NET Framework 4.8.
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Net;
using System.IO.Compression;
using System.Web.Script.Serialization;
using System.Threading;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
using System.Reflection;
using Map = System.Collections.Generic.Dictionary<string,object>;
using Pairs = System.Collections.Generic.Dictionary<string,string>;

[assembly: AssemblyTitle("XeFG VODKA")]
[assembly: AssemblyProduct("XeFG VODKA")]
[assembly: AssemblyDescription("Profils OptiScaler XeFG pour VODKA RDNA sur Radeon")]
[assembly: AssemblyVersion("1.3.0.8")]
[assembly: AssemblyInformationalVersion("1.3.0-preview.8")]

namespace ProfilRadeon {
internal sealed class Package {
    public readonly string Name, Url, Digest;
    public readonly long Size;
    public Package(string name,string folder,string hash,long length) {
        Name=name; Url="https://github.com/"+folder+"/"+name; Digest=hash; Size=length;
    }
    public static readonly Package Opti=new Package("OptiScaler_v10.0.0-pre1_20261217_ce7aba6e.7z",
      "optiscaler/OptiScaler-nightly/releases/download/nightly-20261217",
      "05FBBBF55AA8DC65725246DA984630FF318C25083FB79634090ADD4B899975DF",72954575);
    public static readonly Package Mfg=new Package("MFGUnlocker-v1.7.3.zip",
      "dashdogy/MFG-Unlocker/releases/download/v1.7.3",
      "004A22747FD00AA0EA906B5D9A6F2F7EF35578631B7F3849DA73CBA811CD1222",5365303);
    public static readonly Pairs Files=new Pairs(StringComparer.OrdinalIgnoreCase) {
        {@"dxgi.dll", "C47E0325D4E684D175DBC25AA3870E959A3BF54FA8154F9FB5E031C3FD244DC2"},
        {@"OptiScaler.ini", "97F5420B8C1BFEB26828E3244F9BEC547FDDC95D646A951A9E7B8197E5D64865"},
        {@"Licenses\DirectX_LICENSE.txt", "5239850894610071566F7ECEE0B751FDE43C862032D92B99D7D0F596B3433EBD"},
        {@"Licenses\FidelityFX_v1_LICENSE.md", "A335C2BB2BD28184B9A30B6E35B0C7E4AA7826ABD1C388FC2AA02405E9D04F03"},
        {@"Licenses\FidelityFX_v2_LICENSE.md", "FAEB8EF30681785235183E6393C920AD070955C2D2CAE6C4B3A91B6A712767B7"},
        {@"Licenses\XeSS_LICENSE.txt", "784BE42C39A4A4D03CF85D88E15E59D75828FCA773CE45B8DBFFFBD7EAF208DF"},
        {@"OptiScaler\amd_fidelityfx_framegeneration_dx12.dll", "E6843252F58B0341A0D80F6A20BC0D840643EE95BC48C22CAC08745344577BB6"},
        {@"OptiScaler\amd_fidelityfx_framegeneration_vk.dll", "D002DABFF8C5E71EAA715FC99438CD4DC81230262A7897B16BC402EFEC3498B4"},
        {@"OptiScaler\amd_fidelityfx_loader_dx12.dll", "E2191D3C0828BE45EB8AFFD4E3EC0378F2293ADC345B772A7170EDCF3B021ECB"},
        {@"OptiScaler\amd_fidelityfx_loader_vk.dll", "38A56A01FB3565C0757D9F5C1E4E69DE4B65E5F2E5769B323B200DC1F142BAB9"},
        {@"OptiScaler\amd_fidelityfx_upscaler_dx12.dll", "AAD4FCCCCB29084A655F9A4F9F613BD22C8C03FB4A0F8840148CC6543B4CCACE"},
        {@"OptiScaler\amd_fidelityfx_upscaler_vk.dll", "4A7E895AF6E0B615D40A84D59EB8C2B1054AD91CDD0C739567940270D51BDAB7"},
        {@"OptiScaler\dlssg_to_fsr3_amd_is_better.dll", "14E83096F4E7648B89A724208C6219508B44563CE8C44967C60A5FA46A9221E2"},
        {@"OptiScaler\libxell.dll", "D2030DCD694FDA8F2EC7E044B13E6DB8F0B56D4BA9113A5EFAD334E3F3DED8C7"},
        {@"OptiScaler\libxess_dx11.dll", "C7CFE86F0C9D94E4FB3696D3CD5035E2BBB6A8B1B0572F8B7395A4CDFD0C625E"},
        {@"OptiScaler\libxess_fg.dll", "EC5E0C65E075570C6EDE72618BB666D0BE0C2E10B2EA9762C0FE8CB8E375AB27"},
        {@"OptiScaler\libxess.dll", "251659DD84A3E84DE67C886A4186E01F3ECA49B00641906FE38BB6B807E5D5B7"},
        {@"OptiScaler\D3D12_OptiScaler\D3D12Core.dll", "07D286C306F8117321422AFFD9E6388C12D0FB4BE1C7FC689D9E899324FEEB24"},
        {@"OptiScaler\plugins\MFGUnlocker.asi", "AE31D1D40AD47C017E7A61C94B40EE828475EBC544BF4A84711C70B7FA46DB7C"},
    };
    public static readonly Pairs Legacy=new Pairs(StringComparer.OrdinalIgnoreCase) {
        {@"amd_fidelityfx_dx12.dll", "E2191D3C0828BE45EB8AFFD4E3EC0378F2293ADC345B772A7170EDCF3B021ECB"},
        {@"amd_fidelityfx_framegeneration_dx12.dll", "E6843252F58B0341A0D80F6A20BC0D840643EE95BC48C22CAC08745344577BB6"},
        {@"amd_fidelityfx_framegeneration_vk.dll", "D002DABFF8C5E71EAA715FC99438CD4DC81230262A7897B16BC402EFEC3498B4"},
        {@"amd_fidelityfx_upscaler_dx12.dll", "AAD4FCCCCB29084A655F9A4F9F613BD22C8C03FB4A0F8840148CC6543B4CCACE"},
        {@"amd_fidelityfx_upscaler_vk.dll", "4A7E895AF6E0B615D40A84D59EB8C2B1054AD91CDD0C739567940270D51BDAB7"},
        {@"amd_fidelityfx_vk.dll", "38A56A01FB3565C0757D9F5C1E4E69DE4B65E5F2E5769B323B200DC1F142BAB9"},
        {@"dlssg_to_fsr3_amd_is_better.dll", "806020C0444F7841A3A9F661295C16FC482E981E0666D0B9624BF6CCD19C4B5E"},
        {@"fakenvapi.dll", "373E73DC06E2D66E90083FDE3BC99EF5C1ED0BEF98D1F7EDA56C8B073269C3F1"},
        {@"fakenvapi.ini", "A4BFA3EC7B4BADD93AE5E1AD74A582238082D871F54F38F68E7D9FB6384CE772"},
        {@"libxell.dll", "D2030DCD694FDA8F2EC7E044B13E6DB8F0B56D4BA9113A5EFAD334E3F3DED8C7"},
        {@"libxess_dx11.dll", "C7CFE86F0C9D94E4FB3696D3CD5035E2BBB6A8B1B0572F8B7395A4CDFD0C625E"},
        {@"libxess_fg.dll", "EC5E0C65E075570C6EDE72618BB666D0BE0C2E10B2EA9762C0FE8CB8E375AB27"},
        {@"libxess.dll", "251659DD84A3E84DE67C886A4186E01F3ECA49B00641906FE38BB6B807E5D5B7"},
        {@"dxgi.dll", "E2300905B2B7E6E14C8C4B02C0C555C4582FAFC92A2E36E117CE027B7E259D59"},
        {@"OptiScaler.ini", "845FA1782BACD929ABA519506A314FCAE0621BE7F1855FD6712826F42C0A339C"},
        {@"D3D12_Optiscaler\D3D12Core.dll", "07D286C306F8117321422AFFD9E6388C12D0FB4BE1C7FC689D9E899324FEEB24"},
        {@"Licenses\DirectX_LICENSE.txt", "5239850894610071566F7ECEE0B751FDE43C862032D92B99D7D0F596B3433EBD"},
        {@"Licenses\FidelityFX_v1_LICENSE.md", "A335C2BB2BD28184B9A30B6E35B0C7E4AA7826ABD1C388FC2AA02405E9D04F03"},
        {@"Licenses\FidelityFX_v2_LICENSE.md", "F0DA09D71AD5C82759A179E774535D4A829E5C96C49294167C1152402B2CB400"},
        {@"Licenses\XeSS_LICENSE.txt", "784BE42C39A4A4D03CF85D88E15E59D75828FCA773CE45B8DBFFFBD7EAF208DF"},
    };
    public const string Plugin=@"OptiScaler\plugins\MFGUnlocker.asi";
    public const string Ini="OptiScaler.ini", Main="dxgi.dll";
    public string Fetch(string beside,string work,Action<string> say) {
        string src=Path.Combine(beside,Name), target=Path.Combine(work,Name);
        if(File.Exists(src)) {
            say("Vérification de l’archive locale "+Name);
            File.Copy(src,target,false);
        } else {
            say("Téléchargement depuis GitHub · "+Name);
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            Uri uri=new Uri(Url);
            for(int hop=0;hop<6;hop++) {
                if(uri.Scheme!="https" || !(uri.Host=="github.com" || uri.Host.EndsWith(".githubusercontent.com",StringComparison.OrdinalIgnoreCase)))
                    throw new IOException("Adresse de téléchargement inattendue.");
                HttpWebRequest req=(HttpWebRequest)WebRequest.Create(uri);
                req.UserAgent="Profil-RDNA-X4/1.0"; req.AllowAutoRedirect=false;
                req.Timeout=60000; req.ReadWriteTimeout=60000;
                using(HttpWebResponse res=(HttpWebResponse)req.GetResponse()) {
                    if((int)res.StatusCode>=300 && (int)res.StatusCode<400) {
                        uri=new Uri(uri,res.Headers["Location"]);continue;
                    }
                    if(res.StatusCode!=HttpStatusCode.OK) throw new IOException("Téléchargement interrompu.");
                    using(Stream input=res.GetResponseStream())
                    using(FileStream output=new FileStream(target,FileMode.CreateNew,FileAccess.Write)) {
                        byte[] block=new byte[131072]; int n;
                        while((n=input.Read(block,0,block.Length))>0) {
                            if(output.Length+n>Size)throw new IOException("La taille reçue est incorrecte.");
                            output.Write(block,0,n);
                        }
                    }
                    break;
                }
            }
        }
        if(!File.Exists(target) || new FileInfo(target).Length!=Size || Util.Hash(target)!=Digest)
            throw new InvalidDataException("Archive manquante ou empreinte SHA-256 incorrecte. Vérifiez le fichier "+Name);
        return target;
    }
    static bool Extract(string tool,string args,string cwd) {
        if(!File.Exists(tool)) return false;
        ProcessStartInfo p=new ProcessStartInfo(tool,args);
        p.WorkingDirectory=cwd; p.CreateNoWindow=true; p.UseShellExecute=false;
        using(Process proc=Process.Start(p)) {
            if(!proc.WaitForExit(180000)){proc.Kill();proc.WaitForExit();throw new IOException("Délai dépassé pendant l’extraction.");}
            return proc.ExitCode==0;
        }
    }
    public static string Prepare(string beside,string work,Action<string> say) {
        string archive=Opti.Fetch(beside,work,say), second=Mfg.Fetch(beside,work,say);
        say("Extraction des deux archives vérifiées…");
        string dest=Path.Combine(work,"archive");
        Directory.CreateDirectory(dest);
        if(!Extract(Path.Combine(Environment.SystemDirectory,"tar.exe"),"-xf \""+archive+"\"",dest)) {
            string seven=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),@"7-Zip\7z.exe");
            if(!Extract(seven,"x -y \""+archive+"\"",dest))
                throw new IOException("Windows ne peut pas extraire le .7z. Installez 7-Zip x64 depuis 7-zip.org puis réessayez.");
        }
        File.Move(Path.Combine(dest,"OptiScaler.dll"),Path.Combine(dest,Main));
        string plug=Path.Combine(dest,Plugin);
        Directory.CreateDirectory(Path.GetDirectoryName(plug));
        using(ZipArchive z=ZipFile.OpenRead(second)) {
            var e=z.GetEntry("MFGUnlocker.dll");
            if(e==null || e.Length!=15880704)throw new InvalidDataException("Module MFG inattendu.");
            e.ExtractToFile(plug);
        }
        foreach(var f in Files) if(Util.Hash(Path.Combine(dest,f.Key))!=f.Value)
            throw new IOException("Contrôle du fichier impossible · "+f.Key);
        say("Les 19 fichiers extraits sont conformes.");
        return dest;
    }
}
internal static class Util {
    public static readonly UTF8Encoding Utf=new UTF8Encoding(false,true);
    public static string Hex(byte[] b){return BitConverter.ToString(b).Replace("-","");}
    public static string Digest(byte[] bytes){using(var h=SHA256.Create())return Hex(h.ComputeHash(bytes));}
    public static string Hash(string file) {
        if(!File.Exists(file))return "-";
        using(var h=SHA256.Create())using(var stream=File.OpenRead(file))return Hex(h.ComputeHash(stream));
    }
    public static bool Same(string a,string b){return String.Equals(a,b,StringComparison.OrdinalIgnoreCase);}
    public static string Full(string path) {
        if(String.IsNullOrWhiteSpace(path)||!Regex.IsMatch(path,@"^[A-Za-z]:[\\/]")||path.IndexOf(':',2)>=0)
            throw new IOException("Chemin Windows local attendu. Vérifiez les chemins dans Vodka RDNA.");
        string full=Path.GetFullPath(path);
        return full.Length>3?full.TrimEnd('\\'):full;
    }
    public static void Safe(string path) {
        string p=Full(path);
        while(!String.IsNullOrEmpty(p) && p.Length>3) {
            if((File.Exists(p)||Directory.Exists(p)) && (File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0)
                throw new IOException("Lien ou jonction détecté. Choisissez un dossier local classique.\n"+p);
            p=Path.GetDirectoryName(p);
        }
    }
    public static Map Read(string text){
        var m=new JavaScriptSerializer().DeserializeObject(text) as Map;
        if(m==null)throw new InvalidDataException("Configuration JSON invalide.");
        return m;
    }
    public static Map Sub(Map m,string key,bool create=false) {
        if(create && (!m.ContainsKey(key)||m[key]==null))m[key]=new Map();
        if(!m.ContainsKey(key)||!(m[key] is Map))throw new InvalidDataException("Champ de configuration absent ou invalide · "+key);
        return (Map)m[key];
    }
    public static string Str(Map m,string key){return m.ContainsKey(key) ? Convert.ToString(m[key],CultureInfo.InvariantCulture) : "";}
    public static string Json(object o){return new JavaScriptSerializer().Serialize(o);}
    public static string ReadText(string path) {
        if(!File.Exists(path))return "";
        if(new FileInfo(path).Length>4194304)throw new IOException("Fichier de réglages trop volumineux · "+path);
        return File.ReadAllText(path,Utf);
    }
    public static void Write(string path,string text) {File.WriteAllText(path,text,Utf);}
    public static void Atomic(string source,string target,string expected) {
        Safe(target);
        string parent=Path.GetDirectoryName(target);
        if(source==null) {
            if(Hash(target)!=expected)throw new IOException("Fichier modifié pendant l’opération · "+target);
            if(expected!="-")File.Delete(target);
            return;
        }
        Directory.CreateDirectory(parent);
        string tmp=Path.Combine(parent,".rdna-"+Guid.NewGuid().ToString("N")+".tmp");
        try {
            File.Copy(source,tmp,false);
            if(Hash(tmp)!=Hash(source))throw new IOException("Copie incomplète · "+target);
            if(Hash(target)!=expected)throw new IOException("Le fichier a changé · "+target);
            if(expected=="-")File.Move(tmp,target);else File.Replace(tmp,target,null);
        }finally{if(File.Exists(tmp))File.Delete(tmp);}
    }
    public static string Output(string folder,string key) {
        string p=Path.Combine(folder,key);
        Directory.CreateDirectory(Path.GetDirectoryName(p));return p;
    }
    public static void CleanTemp(string folder,string parent){
        try {
            if(!Same(Path.GetDirectoryName(Full(folder)),Full(parent)) ||
               !Regex.IsMatch(Path.GetFileName(folder),@"^RDNA-X4-[0-9a-f]{32}$"))return;
            Safe(folder);
            if(Directory.Exists(folder))Directory.Delete(folder,true);
        }catch{}
    }
}
// Édition section par section pour préserver les commentaires, l'ordre et les clés homonymes.
internal sealed class Ini {
    readonly List<string> lines;
    readonly string nl;
    bool finalNl;
    public Ini(string input) {
        nl=input.Contains("\r\n")?"\r\n":input.Contains("\n")?"\n":Environment.NewLine;
        finalNl=input.Length==0||input.EndsWith("\n",StringComparison.Ordinal);
        lines=Regex.Split(input,@"\r?\n").ToList();
        if(lines.Count>0 && lines.Last()=="")lines.RemoveAt(lines.Count-1);
    }
    int Find(string section,string name,out int end) {
        int found=-1; end=-1;bool inSection=false,seen=false;
        for(int i=0;i<lines.Count;i++) {
            var m=Regex.Match(lines[i],@"^\s*\[([^\]]+)\]");
            if(m.Success) {
                inSection=Util.Same(m.Groups[1].Value.Trim(),section);
                if(inSection && seen)throw new IOException("Section en double · "+section);
                if(inSection){seen=true;end=i+1;}
            } else if(inSection) {
                end=i+1;
                if(Regex.IsMatch(lines[i],@"^\s*"+Regex.Escape(name)+@"\s*=",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant)) {
                    if(found>=0)throw new IOException("Réglage en double · "+name);
                    found=i;
                }
            }
        }
        return found;
    }
    public string Get(string section,string key){
        int end;int index=Find(section,key,out end);if(index<0)return null;
        string row=lines[index];return row.Substring(row.IndexOf('=')+1).Split(';','#')[0].Trim();
    }
    public void Set(string section,string key,string value) {
        int end;int index=Find(section,key,out end);
        if(value==null) {if(index>=0)lines.RemoveAt(index);return;}
        if(index<0) {
            if(end<0){if(lines.Count>0)lines.Add("");lines.Add("["+section+"]");end=lines.Count;}
            lines.Insert(end,key+" = "+value);return;
        }
        var m=Regex.Match(lines[index],@"^([^=]+=[ \t]*)(.*?)([ \t]*(?:[;#].*)?)$");
        lines[index]=m.Groups[1].Value+value+m.Groups[3].Value;
    }
    public override string ToString(){return String.Join(nl,lines)+(finalNl&&lines.Count>0?nl:"");}
}
internal sealed class Target {
    public readonly string Config, Dir, Settings, Backup, Log;
    public void RequireClosed(){CheckClosed();}
    public const string AppKey="launcher-config.json", GameKey="settings.ini", Pause="LARP_FG_PAUSE_SPEED";
    public static string DefaultConfig {get {return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),@"app.vglalala.vodka-rdna\launcher-config.json");}}
    public Target(string cfg,string store) {
        Config=Util.Full(cfg);
        if(!Util.Same(Path.GetFileName(Config),AppKey)||!File.Exists(Config))
            throw new IOException("Ouvrez Vodka RDNA une première fois, configurez le jeu puis fermez le lanceur. Sélectionnez son launcher-config.json si nécessaire.");
        Util.Safe(Config);
        Map doc=Util.Read(Util.ReadText(Config)), paths=Util.Sub(doc,"paths");
        Util.Sub(doc,"launch");
        string exe=Util.Full(Util.Str(paths,"larpExe"));
        Dir=Path.GetDirectoryName(exe);
        string launcher=Path.Combine(Dir,"vodka-launcher.exe");
        if(!Util.Same(Path.GetFileName(exe),"vodka.exe")||!File.Exists(exe)||!File.Exists(launcher))
            throw new IOException("Ce profil ne pointe pas vers vodka.exe et vodka-launcher.exe. Configurez d’abord le lanceur RDNA.");
        Util.Safe(Dir);Util.Safe(launcher);Util.Safe(exe);
        string marker=Path.Combine(Dir,"README.md");
        Util.Safe(marker);
        if(!File.Exists(marker) || !File.ReadLines(marker).Take(5).Any(s=>Util.Same(s.Trim(),"# vodka-rdna")))
            throw new IOException("Impossible de confirmer Vodka RDNA avec son README.md. Utilisez le dossier RDNA complet. Les autres versions, dont Americas, sont exclues.");
        string data=Util.Full(Util.Str(paths,"dataDir"));
        if(!Directory.Exists(data))throw new IOException("Dossier de données introuvable. Vérifiez le chemin des données dans Vodka RDNA.");
        Settings=Path.Combine(data,@"7952987A\settings.ini");Util.Safe(Settings);
        if(Util.Same(Dir,data)||Util.Same(Config,Settings))throw new IOException("Chemins de données incohérents.");
        Log=Path.Combine(Path.GetDirectoryName(Config),@"logs\launcher.log");
        Backup=Path.Combine(store,Util.Digest(Util.Utf.GetBytes(Config.ToUpperInvariant()+"|"+Dir.ToUpperInvariant())).Substring(0,16));
        Util.Safe(Backup);
    }
    public string Resolve(string key) {
        if(key==AppKey)return Config;
        if(key==GameKey)return Settings;
        if(!Package.Files.ContainsKey(key)&&!Package.Legacy.ContainsKey(key))throw new IOException("Entrée de sauvegarde inconnue.");
        return Path.Combine(Dir,key);
    }
    public static void CheckClosed() {
#if TEST
        if(Integration.Isolated)return;
#endif
        foreach(string name in new[]{"vodka","vodka-znver5","vodka-launcher"}) {
            var active=Process.GetProcessesByName(name);
            foreach(Process p in active)p.Dispose();
            if(active.Length!=0)throw new IOException("Fermez le jeu et le lanceur Vodka, puis réessayez. Aucune application ne sera fermée automatiquement.");
        }
    }
    public bool Legacy {get {return Util.Hash(Resolve(Package.Main))==Package.Legacy[Package.Main];}}
    public void Preflight(bool clean=false) {
        RequireClosed(); Stable.Check(this);
        foreach(string n in new[]{"amd_fidelityfx_loader_dx12.dll","amd_fidelityfx_framegeneration_dx12.dll","amd_fidelityfx_upscaler_dx12.dll"}) {
            var file=Path.Combine(Dir,"fsr",n);Util.Safe(file);if(Util.Hash(file)!=Package.Files[@"OptiScaler\"+n])throw new IOException("FSR DX12 incompatible / incompatible FSR DX12: "+n);
        }
        foreach(string n in new[]{"OptiScaler.dll","OptiScaler.asi","winmm.dll","version.dll","dbghelp.dll","wininet.dll","winhttp.dll","d3d12.dll","MFGUnlocker.asi","MFGUnlocker.dll","nvngx.dll","nvapi64.dll"}) {
            if(File.Exists(Path.Combine(Dir,n)))throw new IOException("Autre module détecté · "+n+". Vérifiez son rôle avant de continuer. Ce fichier sera conservé.");
        }
        foreach(string rel in new[]{@"OptiScaler\plugins","plugins","mods"}) {
            string d=Path.Combine(Dir,rel);Util.Safe(d);
            if(!Directory.Exists(d))continue;
            foreach(string item in Directory.GetFiles(d)) {
                if(Util.Same(item,Resolve(Package.Plugin)))continue;
                if((rel==@"OptiScaler\plugins" && (Util.Same(Path.GetExtension(item),".asi")||Util.Same(Path.GetExtension(item),".dll")))||
                    Regex.IsMatch(Path.GetFileName(item),"(mfg.*unlock|optiscaler)",RegexOptions.IgnoreCase))
                    throw new IOException("Un autre plugin est présent. Vérifiez le conflit possible.\n"+item);
            }
        }
        bool legacy=Legacy;
        IEnumerable<string> moduleKeys=Package.Files.Keys;
        moduleKeys=moduleKeys.Union(Package.Legacy.Keys);
        foreach(string k in moduleKeys) {
            var path=Resolve(k);Util.Safe(path);
            if(Directory.Exists(path))throw new IOException("Un dossier occupe un emplacement requis.\n"+path);
            if(!File.Exists(path))continue;
            if(k==Package.Ini){
                if(!File.Exists(Resolve(Package.Main)))throw new IOException("OptiScaler.ini est déjà présent sans dxgi.dll. Vérifiez l’installation existante.");
                continue;
            }
            string h=Util.Hash(path);
            if(Package.Files.ContainsKey(k) && h==Package.Files[k])continue;
            if(legacy && Package.Legacy.ContainsKey(k) && h==Package.Legacy[k])continue;
            if(!Package.Files.ContainsKey(k)&&!legacy)continue;
            throw new IOException("Conflit avec un fichier différent. Il ne sera pas remplacé.\n"+path);
        }
        var launch=Util.Sub(Util.Read(Util.ReadText(Config)),"launch");
        var env=Util.Sub(launch,"customEnv",true);
        foreach(var x in env) if(!(clean && VodkaClean.RemovedOverrides.Contains(x.Key,StringComparer.OrdinalIgnoreCase)) && !String.IsNullOrEmpty(Convert.ToString(x.Value)) &&
           new[]{"LARP_MFG_UNLOCKER","LARP_FRAME_GENERATOR","LARP_FRAME_GENERATION","LARP_UPSCALER","LARP_UPSCALER_MODE","LARP_FSR_PATH","LARP_DATA_DIR"}.Contains(x.Key,StringComparer.OrdinalIgnoreCase))
             throw new IOException("Une option personnalisée de Vodka peut prendre la priorité · "+x.Key+". Vérifiez-la avant d’installer.");
        if(Util.Str(launch,"dlssInt8")!="" && Util.Str(launch,"dlssInt8")!="off")throw new IOException("Désactivez DLSS INT8 dans Vodka avant de continuer.");
        if(!legacy && File.Exists(Resolve(Package.Ini))) {
            var ini=new Ini(Util.ReadText(Resolve(Package.Ini)));
            string plugins=ini.Get("Plugins","Path");
            if(!String.IsNullOrEmpty(plugins)&&!Util.Same(plugins,"auto"))throw new IOException("Chemin de plugins personnalisé dans OptiScaler. Vérifiez ce réglage.");
        }
    }
    public static readonly Pairs Picture=new Pairs{{"upscaler","fsr"},{"upscaler_mode","ultra quality"},{"frame_generator","fsr"},{"frame_generation","2x"}};
    public static readonly Pairs OptiKeys=new Pairs{
        {"Upscalers.Dx12Upscaler","ffx"},{"FrameGen.Enabled","true"},{"FrameGen.FGInput","fsrfg"},{"FrameGen.FGOutput","xefg"},
        {"XeFG.InterpolationCount","3"},{"XeFG.DynamicMFG","false"},{"Spoofing.Dxgi","false"},{"Plugins.LoadAsiPlugins","true"},
        {"ProcessFilter.TargetProcessName","vodka.exe"}
    };
    public Pairs OptiSettings(bool clean=false,int multiplier=4) {
        var settings=new Pairs(OptiKeys);
        if(clean) {
            settings["XeFG.InterpolationCount"]=(multiplier-1).ToString(CultureInfo.InvariantCulture);
            foreach(var x in VodkaClean.Opti)settings[x.Key]=x.Value;
            foreach(var x in VodkaClean.Libraries)settings[x.Key]=Path.Combine(Dir,"xess",x.Value);
        }
        return settings;
    }
    public string OptiProfile(string from,bool clean=false,int multiplier=4) {
        var ini=new Ini(from);
        foreach(var x in OptiSettings(clean,multiplier)){var pair=x.Key.Split('.');ini.Set(pair[0],pair[1],x.Value);}
        return ini.ToString();
    }
    public static string PictureProfile(string from,bool clean=false) {
        var ini=new Ini(from);
        foreach(var x in clean?VodkaClean.Picture:Picture)ini.Set("picture",x.Key,x.Value);
        return ini.ToString();
    }
    public static string Launcher(string before,bool noPause,string cleanPack=null) {
        var doc=Util.Read(before);var launch=Util.Sub(doc,"launch");
        string was=Util.Json(doc);
        if(cleanPack!=null)VodkaClean.Configure(doc,cleanPack,noPause);
        else if(noPause){var env=Util.Sub(launch,"customEnv",true);env[Pause]="0";}
        if(Util.Str(launch,"useMfgUnlocker").ToLowerInvariant()=="true")launch["useMfgUnlocker"]=false;
        string after=Util.Json(doc);return was==after ? before:after+Environment.NewLine;
    }
    public static void RestoreKey(Map old,Map installed,Map current,string key) {
        if(Util.Str(current,key)!=Util.Str(installed,key) || current.ContainsKey(key)!=installed.ContainsKey(key))return;
        if(old.ContainsKey(key))current[key]=old[key];else current.Remove(key);
    }
    static void RestoreChanged(Map old,Map installed,Map current,string key) {
        if(old.ContainsKey(key)!=installed.ContainsKey(key) ||
            Util.Json(old.ContainsKey(key)?old[key]:null)!=Util.Json(installed.ContainsKey(key)?installed[key]:null))
            RestoreKey(old,installed,current,key);
    }
    public static string Merge(string key,string was,string installed,string now) {
        if(key==AppKey) {
            var o=Util.Sub(Util.Read(was),"launch");var i=Util.Sub(Util.Read(installed),"launch");
            var doc=Util.Read(now);var c=Util.Sub(doc,"launch");
            RestoreChanged(o,i,c,"useMfgUnlocker");
            RestoreChanged(o,i,c,"cardBudget");
            var oldDoc=Util.Read(was);var installedDoc=Util.Read(installed);
            if(oldDoc.ContainsKey("paths")&&installedDoc.ContainsKey("paths")&&doc.ContainsKey("paths"))
                RestoreChanged(Util.Sub(oldDoc,"paths"),Util.Sub(installedDoc,"paths"),Util.Sub(doc,"paths"),"shaderReplace");
            if(c.ContainsKey("customEnv") && c["customEnv"] is Map && i.ContainsKey("customEnv") && i["customEnv"] is Map) {
                bool had=o.ContainsKey("customEnv") && o["customEnv"] is Map;
                var original=Util.Sub(o,"customEnv",true);var added=Util.Sub(i,"customEnv");var live=Util.Sub(c,"customEnv");
                foreach(string k in original.Keys.Union(added.Keys).Where(k=>VodkaClean.EnvKeys.Contains(k,StringComparer.OrdinalIgnoreCase)).ToArray())
                    RestoreChanged(original,added,live,k);
                if(!had&&live.Count==0)c.Remove("customEnv");
            }
            return Util.Json(doc)+Environment.NewLine;
        }
        var a=new Ini(was);var b=new Ini(installed);var d=new Ini(now);
        var keys=key==GameKey?Picture.Keys.Union(VodkaClean.Picture.Keys):OptiKeys.Keys.Union(VodkaClean.Opti.Keys).Union(VodkaClean.Libraries.Keys);
        foreach(string item in keys) {
            var pair=item.Split('.');string s=key==GameKey?"picture":pair[0],k=pair.Last();
            if(a.Get(s,k)!=b.Get(s,k) && d.Get(s,k)==b.Get(s,k)) d.Set(s,k,a.Get(s,k));
        }
        return d.ToString();
    }
}
internal sealed class Engine {
    readonly Target t;
    readonly Action<string> say;
    public Engine(Target target,Action<string> progress){t=target;say=progress;}
    public string Last() {
        if(!Directory.Exists(t.Backup))return null;
        return Directory.GetDirectories(t.Backup).Where(p=>File.Exists(Path.Combine(p,"actif.json"))).OrderByDescending(p=>p,StringComparer.Ordinal).FirstOrDefault();
    }
    static bool TextFile(string k){return k==Target.GameKey||k==Target.AppKey||k==Package.Ini;}
    static bool Known(string key,string h){
        return h=="-" || TextFile(key) || (Package.Files.ContainsKey(key)&&Package.Files[key]==h) ||
            (Package.Legacy.ContainsKey(key)&&Package.Legacy[key]==h);
    }
    sealed class Change {
        public string Key, Old, New, Source;
    }
    void Add(List<Change> list,string key,string src){
        string path=t.Resolve(key);Util.Safe(path);
        string before=Util.Hash(path),after=src==null?"-":Util.Hash(src);
        if(src!=null && after=="-")throw new IOException("Fichier manquant · "+key);
        if(!Known(key,before)||!Known(key,after))throw new IOException("Un autre logiciel a modifié "+key);
        if(before!=after)list.Add(new Change{Key=key,Source=src,Old=before,New=after});
    }
    string WriteIn(string root,string key,string text) {
        string p=Util.Output(root,key);Util.Write(p,text);return p;
    }
    void Apply(List<Change> list,string backup,Action publish) {
        t.RequireClosed();
        foreach(var c in list) {
            string target=t.Resolve(c.Key);
            if(Util.Hash(target)!=c.Old)throw new IOException("Le fichier a changé · "+c.Key);
            if(c.Old!="-") {
                string p=Util.Output(backup,c.Key);
                File.Copy(target,p,false);
                if(Util.Hash(p)!=c.Old)throw new IOException("Échec de la copie de secours · "+c.Key);
            }
        }
        t.RequireClosed();
        List<Change> done=new List<Change>();
        try {
            foreach(var c in list) {
                Util.Atomic(c.Source,t.Resolve(c.Key),c.Old);
                done.Add(c);
                if(Util.Hash(t.Resolve(c.Key))!=c.New)throw new IOException("Échec du contrôle · "+c.Key);
#if TEST
                if(FaultAfter==done.Count)throw new IOException("Simulation d’interruption.");
#endif
            }
            publish();
        }catch(Exception ex) {
            var manual=new List<string>();
            done.Reverse();
            foreach(var c in done) {
                try{Util.Atomic(c.Old=="-"?null:Path.Combine(backup,c.Key),t.Resolve(c.Key),c.New);}
                catch{manual.Add(c.Key);}
            }
            if(manual.Count>0)throw new IOException("Restauration à terminer pour "+String.Join(", ",manual)+".\nCopie de secours : "+backup,ex);
            throw new IOException(ex.Message+"\nLes écritures effectuées ont été annulées.",ex);
        }
    }
#if TEST
    public static int FaultAfter=-1;
#endif
    public string Install(bool noPause,string beside,string cleanPack,int multiplier) {
        bool clean=true;
        if(clean) {
            if(!VodkaClean.Supported(t)||!(multiplier==4||multiplier==6))
                throw new IOException("Le profil propre est réservé à VODKA 1.5.0-pre.2.");
            cleanPack=VodkaClean.ValidatePack(t,cleanPack);
            VodkaClean.CheckLibraries(t);
        }
        say("Vérification du profil, de FSR et des modules présents…");t.Preflight(clean);
        string tmp=Path.GetTempPath(),work=Path.Combine(tmp,"RDNA-X4-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(work);
        try {
            bool reuse=File.Exists(t.Resolve(Package.Ini)) && Package.Files.All(x=>x.Key==Package.Ini||Util.Hash(t.Resolve(x.Key))==x.Value);
            string extracted=reuse?t.Dir:Package.Prepare(beside,work,say);
            t.Preflight(clean);
            if(clean){VodkaClean.ValidatePack(t,cleanPack);VodkaClean.CheckLibraries(t);}
            var reread=new Target(t.Config,Path.GetDirectoryName(t.Backup));
            if(!Util.Same(reread.Dir,t.Dir)||!Util.Same(reread.Settings,t.Settings))throw new IOException("Le dossier actif a changé. Relancez le programme.");
            bool legacy=t.Legacy;
            var list=new List<Change>();
            string optipath=t.Resolve(Package.Ini);
            string ini=Util.ReadText(!legacy && File.Exists(optipath)?optipath:Path.Combine(extracted,Package.Ini));
            if(legacy)foreach(string k in Package.Legacy.Keys) {
                if(!Package.Files.ContainsKey(k) && File.Exists(t.Resolve(k)))Add(list,k,null);
            }
            foreach(var kv in Package.Files) {
                if(kv.Key!=Package.Ini && kv.Key!=Package.Main)Add(list,kv.Key,Path.Combine(extracted,kv.Key));
            }
            string draft=Path.Combine(work,"profil");
            Add(list,Package.Ini,WriteIn(draft,Package.Ini,t.OptiProfile(ini,clean,multiplier)));
            {
                Add(list,Target.GameKey,WriteIn(draft,Target.GameKey,Target.PictureProfile(Util.ReadText(t.Settings),clean)));
                string initial=Util.ReadText(t.Config),final=Target.Launcher(initial,noPause,cleanPack);
                if(initial!=final)Add(list,Target.AppKey,WriteIn(draft,Target.AppKey,final));
            }
            Add(list,Package.Main,Path.Combine(extracted,Package.Main));
            if(list.Count==0)return "Tout est déjà en place. Aucun fichier modifié.";
            string folder=Path.Combine(t.Backup,DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-ffff", CultureInfo.InvariantCulture));
            if(Directory.Exists(folder))throw new IOException("Le dossier de sauvegarde existe déjà. Réessayez.");
            Util.Safe(folder);Directory.CreateDirectory(folder);
            say("Sauvegarde des fichiers concernés…");
            Map before=new Map(),after=new Map();
            foreach(var c in list) {
                before[c.Key]=c.Old;after[c.Key]=c.New;
                if(TextFile(c.Key)&&c.Source!=null)File.Copy(c.Source,Util.Output(Path.Combine(folder,"apres"),c.Key),false);
            }
            Map meta=new Map{{"config",t.Config},{"exeDir",t.Dir},{"settings",t.Settings},{"before",before},{"after",after},
              {"startUtc",DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture)},{"pauseOff",noPause},{"cleanVodka",clean},{"multiplier",multiplier}};
            string pending=WriteIn(folder,"preparation.json",Util.Json(meta));
            say("Installation du profil XeFG ×"+multiplier.ToString(CultureInfo.InvariantCulture)+" et contrôle des copies…");
            Apply(list,Path.Combine(folder,"avant"),delegate{
                foreach(var pair in Package.Files)if(pair.Key!=Package.Ini && Util.Hash(t.Resolve(pair.Key))!=pair.Value)throw new IOException("SHA-256: "+pair.Key);
                VodkaClean.ValidatePack(t,cleanPack);
                File.Move(pending,Path.Combine(folder,"actif.json"));
            });
            return "Profil propre appliqué. Lancez Prepare Shaders une fois, puis jouez. Le ×6 reste expérimental. Vérifier contrôle le dernier lancement.";
        }finally{Util.CleanTemp(work,tmp);}
    }
    public string Restore() {
        t.RequireClosed();string folder=Last();
        if(folder==null)throw new IOException("Aucune installation à restaurer pour ce profil.");
        Util.Safe(folder);
        string manifest=Path.Combine(folder,"actif.json");
        var meta=Util.Read(Util.ReadText(manifest));
        if(!Util.Same(t.Config,Util.Str(meta,"config"))||!Util.Same(t.Dir,Util.Str(meta,"exeDir"))||!Util.Same(t.Settings,Util.Str(meta,"settings")))
            throw new IOException("Le chemin de Vodka a changé depuis cette sauvegarde.");
        Map before=Util.Sub(meta,"before"), after=Util.Sub(meta,"after");
        string work=Path.Combine(folder,"r-"+Guid.NewGuid().ToString("N").Substring(0,8));
        var list=new List<Change>();
        foreach(var key in before.Keys.OrderBy(k=>k==Package.Main?0:1)) {
            string path=t.Resolve(key); Util.Safe(path);
            string was=Util.Str(before,key), put=Util.Str(after,key), current=Util.Hash(path);
            if(!Known(key,was)||!Known(key,put))throw new IOException("Historique non conforme · "+key);
            if(current==was)continue;
            string source=was=="-"?null:Path.Combine(folder,"avant",key);
            if(source!=null) {
                Util.Safe(source);
                if(Util.Hash(source)!=was)throw new IOException("Copie de secours absente ou modifiée · "+key);
            }
            if(current!=put) {
                if(!TextFile(key))throw new IOException("Le fichier a changé depuis l’installation. Restauration interrompue pour le protéger.\n"+key);
                string installed=Path.Combine(folder,"apres",key);
                Util.Safe(installed);
                if(Util.Hash(installed)!=put)throw new IOException("État installé non vérifiable.");
                if(current=="-")throw new IOException("Réglages déplacés · "+key);
                if(key!=Package.Ini || (source!=null && Util.Str(before,Package.Main)!=Package.Legacy[Package.Main])) {
                    string merged=Target.Merge(key,source==null?"":Util.ReadText(source),Util.ReadText(installed),Util.ReadText(path));
                    if(source==null && String.IsNullOrWhiteSpace(Regex.Replace(merged,@"(?im)^\s*\[picture\]\s*$","")))source=null;
                    else source=WriteIn(Path.Combine(work,"fusion"),key,merged);
                }
            }
            Add(list,key,source);
        }
        say("Restauration du profil précédent…");
        Apply(list,Path.Combine(work,"copie"),delegate{File.Move(manifest,Path.Combine(folder,"restaure.json"));});
        return "Profil précédent restauré. Les copies de secours restent disponibles. Les journaux, les caches et les sauvegardes de jeu sont conservés.";
    }
    public string Verify() {
        say("Contrôle des fichiers et du dernier lancement de Vodka…");
        var checks=new List<string>();
        foreach(var f in Package.Files)if(f.Key!=Package.Ini && Util.Hash(t.Resolve(f.Key))!=f.Value)checks.Add(f.Key);
        Ini opti=new Ini(Util.ReadText(t.Resolve(Package.Ini))),game=new Ini(Util.ReadText(t.Settings));
        string last=Last();
        var meta=last==null?new Map():Util.Read(Util.ReadText(Path.Combine(last,"actif.json")));
        var doc=Util.Read(Util.ReadText(t.Config));
        bool clean=Util.Same(Util.Str(meta,"cleanVodka"),"true") ||
            (last==null && VodkaClean.Supported(t) && opti.Get("FSR","Fsr4GpuSupport")=="2");
        int multiplier=4;
        if(clean) {
            int m;
            if(Int32.TryParse(Util.Str(meta,"multiplier"),out m)&&(m==4||m==6))multiplier=m;
            else if(last==null && opti.Get("XeFG","InterpolationCount")=="5")multiplier=6;
            checks.AddRange(VodkaClean.Problems(t,doc));
        }
        foreach(var x in t.OptiSettings(clean,multiplier)) {
            var k=x.Key.Split('.');
            string actual=opti.Get(k[0],k[1]);
            if(!Util.Same(actual,x.Value) && !(x.Key=="XeFG.DynamicMFG" && x.Value=="false" && Util.Same(actual,"auto")))checks.Add(k[1]);
        }
        foreach(var x in clean?VodkaClean.Picture:Target.Picture)if(!Util.Same(game.Get("picture",x.Key),x.Value))checks.Add(x.Key);
        var launch=Util.Sub(doc,"launch");
        if(Util.Same(Util.Str(launch,"useMfgUnlocker"),"true"))checks.Add("MFG chargé par Vodka");
        if((Util.Same(Util.Str(meta,"pauseOff"),"true") || (clean&&last==null)) && Util.Str(Util.Sub(launch,"customEnv",true),Target.Pause)!="0")checks.Add(Target.Pause);
        if(checks.Count>0)return (multiplier==6?"Profil différent du ×6 attendu. À vérifier : ":"Profil différent du ×4 attendu. À vérifier : ")+String.Join(", ",checks.Take(5))+(checks.Count>5?"…":"")+".";
        if(!File.Exists(t.Log))return multiplier==6?"Fichiers conformes. Aucun journal de jeu trouvé. Le ×6 reste à confirmer.":"Fichiers conformes. Aucun journal de jeu trouvé. Le ×4 reste à confirmer.";
        long when=0;long.TryParse(Util.Str(meta,"startUtc"),out when);
        if(File.GetLastWriteTimeUtc(t.Log).Ticks<when)return multiplier==6?"Fichiers conformes. Lancez une partie pour vérifier le ×6.":"Fichiers conformes. Lancez une partie pour vérifier le ×4.";
        return CheckLog(t.Log,when,Path.Combine(t.Dir,"vodka.exe"),multiplier);
    }
    internal static string CheckLog(string file,long since,string exe,int multiplier=4) {
        bool play=false,loaded=false,on=false,activated=false,activeAt4=false,old=false,crashed=false,safe=false;
        int count=-1;
        string time="";
        Regex change=new Regex(@"Interpolation count changed\s+-?\d+\s*->\s*(\d+)",RegexOptions.CultureInvariant);
        using(var s=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete,65536,FileOptions.SequentialScan))
        using(var reader=new StreamReader(s,Encoding.UTF8,false,65536)) {
            string row;
            while((row=reader.ReadLine())!=null) {
                if(row.Contains("SESSION START (unix=")) {
                    var stamp=Regex.Match(row,@"SESSION START \(unix=(\d+)");
                    long unix;old=true;
                    if(stamp.Success&&long.TryParse(stamp.Groups[1].Value,out unix)&&unix>0 && unix<32503680000L){
                        var start=new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc).AddSeconds(unix);
                        old=start.Ticks+TimeSpan.TicksPerSecond<since;
                        time=start.ToLocalTime().ToString("dd/MM HH:mm");
                    }
                    play=loaded=on=activated=activeAt4=crashed=safe=false;count=-1;
                }
                if(row.Contains("[launcher] Play ") && row.IndexOf("vodka.exe",StringComparison.OrdinalIgnoreCase)>=0){
                    play=row.IndexOf(exe,StringComparison.OrdinalIgnoreCase)>=0&&!old&&time.Length>0;
                    loaded=on=activated=activeAt4=false;count=-1;
                }
                if(!play)continue;
                if(row.Contains("DXGI_ERROR_DEVICE_REMOVED")||row.Contains("DXGI_ERROR_DEVICE_RESET")||row.Contains("GPU failure (0x887A0005)")||row.Contains("DXGI_ERROR_DEVICE_HUNG")||row.Contains("Failed to present Interpolated frame"))crashed=true;
                if(row.Contains("Safe start runs once"))safe=true;
                if(row.Contains("LoadAsiPlugins Loaded:") && row.IndexOf("MFGUnlocker.asi",StringComparison.OrdinalIgnoreCase)>=0) {
                    loaded=true;on=activated=activeAt4=false;count=-1;
                }
                if(row.Contains("XeFG_Dx12::")) {
                    if(row.Contains("::Activate SetEnabled: true")&&row.Contains("RESULT_SUCCESS")){on=true;activated=true;}
                    if(row.Contains("::Deactivate SetEnabled: false")&&row.Contains("RESULT_SUCCESS"))on=false;
                    if(row.Contains("Interpolation count changed")) {
                        var m=change.Match(row);if(m.Success)count=Int32.Parse(m.Groups[1].Value,CultureInfo.InvariantCulture);
                    }
                    if(on&&count==multiplier-1&&loaded)activeAt4=true;
                }
            }
        }
        if(!play)return multiplier==6?"Fichiers conformes. Il manque une session récente de ce Vodka dans le journal. Le ×6 reste à confirmer.":"Fichiers conformes. Il manque une session récente de ce Vodka dans le journal. Le ×4 reste à confirmer.";
        if(crashed)return "Session du "+time+" · Crash GPU détecté. Vodka peut désactiver la génération au prochain lancement (mode de secours).";
        if(safe)return "Session du "+time+" · Mode de secours : génération désactivée pour ce lancement.";
        if(loaded && activated && !on)return "XeFG en pause / XeFG paused ("+time+").";
        if(loaded && activated && count==multiplier-1 && activeAt4)
            return "Session du "+time+(multiplier==6?" · XeFG ×6 détecté. Cinq images interpolées demandées. ":" · XeFG ×4 détecté. MFG Unlocker chargé, XeFG activé et trois images interpolées demandées. ")+(on?"":"Dernier état enregistré en pause.");
        if(loaded && activated && count>0)return "Session du "+time+" · Dernier réglage XeFG détecté : ×"+(count+1)+(multiplier==6?". Le ×6 fixe reste à vérifier.":". Le ×4 fixe reste à vérifier.");
        return "Session du "+time+(multiplier==6?" · ×6 non confirmé. ":" · ×4 non confirmé. ")+(!loaded?"Chargement de MFG Unlocker non retrouvé.":!activated?"Activation de XeFG non retrouvée.":(multiplier==6?"Le journal ne confirme pas cinq images interpolées.":"Le journal ne confirme pas trois images interpolées."))+" Contrôlez avec Inser en jeu.";
    }
}

}
