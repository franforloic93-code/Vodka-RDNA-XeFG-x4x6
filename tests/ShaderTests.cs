using System;
using System.IO;
using System.Linq;
using ProfilRadeon;

internal class ShaderTests {
    static int checks;
    static void Check(bool ok,string text) {
        if(!ok)throw new Exception(text);
        checks++;Console.WriteLine("OK "+text);
    }
    static void Refuses(Action action,string expected) {
        try{action();}catch(IOException ex){if(ex.Message.Contains(expected)){Check(true,expected);return;}throw;}
        throw new Exception("Expected rejection "+expected);
    }
    [STAThread] public static void Main(string[] args) {
        var root=Path.Combine(Path.GetTempPath(),"Shader39 test "+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try {
            string cfg=Path.Combine(root,Target.AppKey), app=Path.Combine(root,"vodka.exe");
            string folder=Path.Combine(root,"shader-replace"), custom=Path.Combine(root,"custom");
            Directory.CreateDirectory(folder);Directory.CreateDirectory(custom);
            string data=Path.Combine(root,"data");Directory.CreateDirectory(data);
            File.WriteAllText(app,"fixture");File.WriteAllText(Path.Combine(root,"vodka-launcher.exe"),"fixture");
            File.WriteAllText(Path.Combine(root,"README.md"),"# vodka-rdna\n");
            Action<string> configure=path=>File.WriteAllText(cfg,Util.Json(new {paths=new {larpExe=app,dataDir=data,cacheDir=root,shaderReplace=path},launch=new {console="series-x"}}));
            configure("");
            var t=new Target(cfg,Path.Combine(root,"backups"));
            var fix=new ShaderFix(t);
            string dest=fix.FileName;
            Check(fix.State()=="Non installé"&&dest==Path.Combine(folder,ShaderFix.Name),"default folder");
            configure(custom);
            Check(new ShaderFix(t).FileName==Path.Combine(custom,ShaderFix.Name),"custom folder");
            configure("");
            string cache=Path.Combine(root,"dummy.bin"),result=Path.Combine(root,"check.dxil"),backup=Path.Combine(root,"backup.dxil");
            Refuses(()=>ShaderFix.Generate(cache,result),"Cache absent");
            File.WriteAllText(cache,"VICPSHD1");
            Refuses(()=>ShaderFix.Generate(cache,result),"Shader introuvable");
            File.WriteAllText(cache,"not-a-cache");
            Refuses(()=>ShaderFix.Generate(cache,result),"Cache illisible");
            Check(!File.Exists(result),"no output from invalid cache");
            File.WriteAllText(dest,"foreign");
            Refuses(()=>ShaderFix.Commit(cache,dest),"différent");
            Refuses(()=>ShaderFix.RemoveExact(dest,backup),"différent");
            Check(fix.State()=="Autre shader · protégé"&&File.ReadAllText(dest)=="foreign"&&!File.Exists(backup),"owner protection");
            string before=Util.Hash(cfg);
            if(args.Length==1) {
                ShaderFix.Generate(args[0],result);
                Check(ShaderFix.Valid(result),"production output matches verified DXIL");
                Refuses(()=>ShaderFix.Commit(result,dest),"changé");
                File.Delete(dest);
                ShaderFix.Commit(result,dest);
                Check(ShaderFix.Valid(dest)&&fix.State().Contains("vérifié"),"install and detect");
                ShaderFix.RemoveExact(dest,backup);
                Check(ShaderFix.Valid(backup)&&!File.Exists(dest),"remove with backup");
            }
            var language=new Language(root);language.Choose(true);
            Check(language.T("Ajouter le shader")=="Add shader","localization");
            using(var form=new Fenetre(cfg,Path.Combine(root,"backups"),language)) {
                Check(form.Controls.Count>0 && form.Text.Contains("1.3.0"),"setup form");
            }
            Check(before==Util.Hash(cfg)&&File.ReadAllText(app)=="fixture"&&!File.Exists(t.Settings),"profile untouched");
            ManualTests.Run(root,language);
            Console.WriteLine("PASS shader "+checks);
        } finally { Directory.Delete(root,true); }
    }
}
