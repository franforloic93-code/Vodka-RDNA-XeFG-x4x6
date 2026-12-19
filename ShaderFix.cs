using System;
using System.IO;
using System.Diagnostics;
using System.Reflection;
using System.Linq;

namespace ProfilRadeon {
// Separate from the profile transaction. Only the exact, known DXIL can be
// installed or removed. Never replace a different pack or touch user INIs.
internal sealed class ShaderFix {
    internal const string Name="39f0e9aeb156a61c.compute.dxil";
    internal const string Digest="7245F1808F009CAF1526CE5A31C1540D014DD1340256F67825D6F139A1115CF3";
    const string Supported="EB6D651CC7D143D6420E2B1487920E1D69DBB4756CDF1F1B13DD6AC4CC1ED27F";
    readonly Target t;
    readonly string folder, cache;
    internal readonly string FileName;
    public ShaderFix(Target target) {
        if(target.Manual)throw new IOException(ManualGame.Only);
        t=target;
        var paths=Util.Sub(Util.Read(Util.ReadText(t.Config)),"paths");
        if(!Util.Same(Util.Full(Util.Str(paths,"larpExe")),Path.Combine(t.Dir,"vodka.exe")))
            throw new IOException("Le dossier actif a changé. Relancez le programme.");
        string custom=Util.Str(paths,"shaderReplace");
        folder=String.IsNullOrEmpty(custom)?Path.Combine(t.Dir,"shader-replace"):Util.Full(custom);
        FileName=Path.Combine(folder,Name);
        cache=Util.Str(paths,"cacheDir");
        Util.Safe(FileName);
    }
    public string State() {
        if(!Directory.Exists(folder))return "Dossier de shaders absent";
        if(!File.Exists(FileName))return "Non installé";
        return Valid(FileName)?"Présent · SHA-256 vérifié":"Autre shader · protégé";
    }
    internal static bool Valid(string path) {
        Util.Safe(path);
        return File.Exists(path) && new FileInfo(path).Length==77796 && Util.Hash(path)==Digest;
    }
    void Recheck() {
        Target.CheckClosed();
        var now=new ShaderFix(t);
        if(!Util.Same(FileName,now.FileName)||!Util.Same(cache,now.cache))
            throw new IOException("Le dossier actif a changé. Relancez le programme.");
        if(!Directory.Exists(folder))
            throw new IOException("Installez les shaders dans le lanceur RDNA avant de continuer.");
        string manifest=Path.Combine(t.Dir,"shader-pack-manifest.json");
        Util.Safe(manifest);
        if(Util.ReadText(manifest).IndexOf(Name,StringComparison.OrdinalIgnoreCase)>=0)
            throw new IOException("Le pack officiel gère déjà ce shader. Aucune modification.");
    }
    internal static void Commit(string source,string destination) {
        if(!Valid(source))throw new IOException("Le shader généré est différent du shader validé. Installation annulée.");
        Util.Atomic(source,destination,"-");
        if(!Valid(destination))throw new IOException("Échec du contrôle du shader installé.");
    }
    internal static void RemoveExact(string path,string backup) {
        if(!Valid(path))throw new IOException("Shader absent ou différent. Aucun fichier supprimé.");
        Util.Safe(backup);
        Util.Atomic(path,backup,"-");
        if(!Valid(backup))throw new IOException("Échec de la copie de secours du shader.");
        Util.Atomic(null,path,Digest);
    }
    public string Remove() {
        Recheck();
        string backup=Path.Combine(t.Backup,"shader39",Guid.NewGuid().ToString("N"),Name);
        RemoveExact(FileName,backup);
        return "Shader retiré et sauvegardé. Le profil XeFG est inchangé.";
    }
    static string HelperHash() {
        using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Shader39.sha256")) {
            if(stream==null)throw new IOException("Générateur manquant ou modifié. Extrayez le ZIP complet.");
            using(var reader=new StreamReader(stream))return reader.ReadToEnd().Trim();
        }
    }
    internal static void Generate(string input,string output) {
        string helper=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Shader39.exe");
        Util.Safe(helper);Util.Safe(input);Util.Safe(output);
        if(!File.Exists(input))throw new IOException("Cache absent. Jouez une partie, quittez le jeu et réessayez.");
        string expected=HelperHash();
        if(!File.Exists(helper)||expected.Length!=64||!Util.Same(Util.Hash(helper),expected))
            throw new IOException("Générateur manquant ou modifié. Extrayez le ZIP complet.");
        var start=new ProcessStartInfo(helper,"\""+input+"\" \""+output+"\""){
            UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=Path.GetDirectoryName(output)
        };
        foreach(string key in start.EnvironmentVariables.Keys.Cast<string>().ToArray())
            if(key.StartsWith("LARP_",StringComparison.OrdinalIgnoreCase))start.EnvironmentVariables.Remove(key);
        start.EnvironmentVariables["PROBE39_OPT"]="39f0e9aeb156a61c";
        using(var child=Process.Start(start)) {
            if(!child.WaitForExit(180000)){
                if(!child.HasExited)child.Kill();
                child.WaitForExit();
                throw new IOException("Le générateur a dépassé le délai de trois minutes.");
            }
            switch(child.ExitCode) {
                case 0: break;
                case 12: throw new IOException("Shader introuvable. Jouez une partie, quittez le jeu et réessayez.");
                case 10: case 11: throw new IOException("Cache illisible ou incompatible. Aucune modification.");
                default: throw new IOException("Échec de la génération du shader. Aucune modification.");
            }
        }
        if(!Valid(output))throw new IOException("Le shader généré est différent du shader validé. Installation annulée.");
    }
    public string Apply() {
        Recheck();
        if(Valid(FileName))return "Le shader corrigé est déjà présent. SHA-256 vérifié.";
        if(File.Exists(FileName)||Directory.Exists(FileName))
            throw new IOException("Un autre shader occupe cet emplacement. Il sera conservé.");
        if(Util.Hash(Path.Combine(t.Dir,"vodka.exe"))!=Supported)
            throw new IOException("Version non validée. Utilisez la version x64 standard de RDNA 1.4.2-pre.3.");
        string input=Path.Combine(Util.Full(cache),@"pipelines\created-shaders.bin");
        string tmp=Path.GetTempPath(),work=Path.Combine(tmp,"RDNA-X4-"+Guid.NewGuid().ToString("N"));
        Util.Safe(work);
        Directory.CreateDirectory(work);
        try {
            string result=Path.Combine(work,Name);
            Generate(input,result);
            Recheck();
            if(Util.Hash(Path.Combine(t.Dir,"vodka.exe"))!=Supported)
                throw new IOException("Le dossier actif a changé. Relancez le programme.");
            Commit(result,FileName);
            return "Shader installé. Relancez le jeu. Les réglages graphiques et XeFG sont inchangés.";
        } finally {Util.CleanTemp(work,tmp);}
    }
}
}
