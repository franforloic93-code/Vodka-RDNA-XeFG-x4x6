using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Management;
using System.Text.RegularExpressions;
namespace ProfilRadeon {
internal static class Stable {
    internal static readonly Package Shaders=new Package("vodka-win64.zip","skuza-oss/vodka/releases/download/v0.8.1","E12BD35AA927EF22825E6AE130B85F83DE66BAF06BF6E869C755F0D3662DE040",24866132);
    internal static string Adapter(){
        using(var query=new ManagementObjectSearcher("SELECT Name FROM Win32_VideoController"))
        using(var cards=query.Get()) {
            foreach(ManagementObject card in cards){
                string name=Convert.ToString(card["Name"]);
                if(Regex.IsMatch(name,@"\bRX\s+7(?:700\s*XT|800\s*XT|900\s*(?:GRE|XT|XTX))\b",RegexOptions.IgnoreCase))return name;
            }
        }
        throw new IOException("Carte non validée. Ce profil cible les RX 7700 XT, 7800 XT et 7900 avec 12 Go ou plus.\nUnsupported GPU. This preset requires a 7700 XT, 7800 XT or 7900 with at least 12 GB.");
    }
    internal static void Check(Target t){
        if(!VodkaClean.Supported(t))throw new IOException("Version requise / Required version: VODKA RDNA 1.5.0-pre.2");
        if(Util.Hash(Path.Combine(t.Dir,"vodka.exe"))!="30F30B8C2A250A1682B963D75BF9A4A56C0A51F18C4CC476C887C50C474CE65E" ||
           Util.Hash(Path.Combine(t.Dir,"vodka-launcher.exe"))!="202123522C4D0A07EBB236FA805FCEE40D6D366DF9DAD3405B69B22FD7D70E6E")
            throw new IOException("Exécutables différents de la version x64 testée. / Different executable build.");
        if(!File.Exists(t.Settings)||!Regex.IsMatch(Util.ReadText(t.Settings),@"(?im)^\s*\[picture\]"))
            throw new IOException("Démarrez une partie puis quittez VODKA. / Play once, then quit VODKA.");
        if(t.Dir.IndexOfAny(new[]{'#',';'})>=0)throw new IOException("Chemin incompatible avec INI / Invalid INI path.");
        VodkaClean.CheckLibraries(t);
    }
    internal static string Pack(Target t,string app,string data,Action<string> say) {
        string existing=VodkaClean.FindPack(t);
        return existing??BuildPack(t,app,data,say);
    }
    internal static string BuildPack(Target t,string app,string data,Action<string> say) {

        string folder=Path.Combine(data,"shaders-0.8.1");
        Util.Safe(folder);
        if(Directory.Exists(folder))return VodkaClean.ValidatePack(t,folder);
        Directory.CreateDirectory(data);
        string staging=Path.Combine(data,"RDNA-X4-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(staging);
        try {
            string zip=Shaders.Fetch(app,staging,say);
            string output=Path.Combine(staging,"pack"); Directory.CreateDirectory(output);
            using(var archive=ZipFile.OpenRead(zip)){
                foreach(var f in VodkaClean.PackManifest()){
                    var entry=archive.GetEntry("shader-replace/"+f.Key);
                    if(entry==null)throw new InvalidDataException(f.Key);
                    entry.ExtractToFile(Path.Combine(output,f.Key));
                }
            }
            VodkaClean.ValidatePack(t,output);
            Directory.Move(output,folder);
            return VodkaClean.ValidatePack(t,folder);
        } finally {Util.CleanTemp(staging,data);}
    }
}
}
