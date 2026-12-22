using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using ProfilRadeon;
internal static class Integration {
    internal static bool Isolated=false;
    static int checks;
    static void Check(bool ok,string msg){if(!ok)throw new Exception(msg);Console.WriteLine("OK "+msg);checks++;}
    static void Refuses(Action f,string msg){try{f();}catch(IOException){Check(true,msg);return;}throw new Exception(msg);}
    [STAThread] public static void Main(string[] args){
        string root=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"vodka-test-"+Guid.NewGuid().ToString("N"))).FullName;
        try{
            Application.EnableVisualStyles();
            var lang=new Language(root);lang.Choose(true);
            Check(lang.T("Session du 10/01 12:00 · XeFG ×6 détecté. Cinq images interpolées demandées. ").Contains("XeFG"),"English");
            var live=new Target(Target.DefaultConfig,Path.Combine(root,"live-readonly"));
            Stable.Check(live);Console.WriteLine("Live read-only: "+Stable.Adapter());
            var d=Directory.CreateDirectory(Path.Combine(root,"test engine")).FullName;
            var data=Directory.CreateDirectory(Path.Combine(root,"test data")).FullName;
            Directory.CreateDirectory(Path.Combine(data,"7952987A"));
            var config=Path.Combine(root,Target.AppKey);
            var app=Path.GetFullPath(args[0]);
            foreach(var file in new[]{"vodka.exe","vodka-launcher.exe","CHANGELOG.md","README.md"})File.Copy(Path.Combine(live.Dir,file),Path.Combine(d,file));
            foreach(var f in new[]{"fsr","xess"}){
                Directory.CreateDirectory(Path.Combine(d,f));
                foreach(var path in Directory.GetFiles(Path.Combine(live.Dir,f),"*.dll"))
                    File.Copy(path,Path.Combine(d,f,Path.GetFileName(path)));
            }
            var json=Util.Json(new {paths=new {larpExe=Path.Combine(d,"vodka.exe"),dataDir=data,shaderReplace=""},launch=new {cardBudget=(object)null,useMfgUnlocker=true,customEnv=new Dictionary<string,string>{{"LARP_SKIP_INTRO","1"}}}});
            File.WriteAllText(config,json);
            var t=new Target(config,Path.Combine(root,"Sauvegardes"));
            var ini="[picture]\r\nframe_generation = off\r\nray_reconstruction = on\r\n";
            File.WriteAllText(t.Settings,ini);
            var saves=Path.Combine(data,"7952987A","saves");Directory.CreateDirectory(saves);
            var save=Path.Combine(saves,"test");File.WriteAllText(save,"unchanged");
            using(var form=new Fenetre(config,root)){
                form.Show(); Application.DoEvents();
                Check(form.Controls.OfType<Button>().Count()==5,"UI loads, single target");
                form.Controls.OfType<Button>().First(b=>b.Text=="FR").PerformClick();
                Check(form.Controls.OfType<Button>().Any(b=>b.Text=="Vérifier"),"language switch");
                form.Close();
            }
            var engine=new Engine(t,delegate(string s){});
            var bad=Directory.CreateDirectory(Path.Combine(root,"bad")).FullName; File.WriteAllText(Path.Combine(bad,"vodka-win64.zip"),"corrupt"); try {Stable.BuildPack(t,bad,bad,delegate(string s){});throw new Exception("Archive not rejected");}catch(InvalidDataException){Check(!Directory.Exists(Path.Combine(bad,"shaders-0.8.1")),"corrupt archive rejected");}
            if(System.Diagnostics.Process.GetProcessesByName("vodka").Length!=0)
                Refuses(()=>t.Preflight(true),"running game blocked");
            Isolated=true;
            var pack=Stable.BuildPack(t,app,root,delegate(string s){});
            Check(Directory.GetFiles(pack).Length==182,"182 matching shaders");
            var foreign=Path.Combine(t.Dir,"dxgi.dll");File.WriteAllText(foreign,"foreign");
            Refuses(()=>t.Preflight(true),"unknown DLL refused");File.Delete(foreign);
            var ch=Path.Combine(t.Dir,"CHANGELOG.md");
            string old=File.ReadAllText(ch);File.WriteAllText(ch,"## 1.5.0-pre.3");
            Refuses(()=>t.Preflight(true),"unsupported version refused");File.WriteAllText(ch,old);
            t.Preflight(true);
            Engine.FaultAfter=19;
            Refuses(()=>engine.Install(true,app,pack,6),"simulated interruption");
            Engine.FaultAfter=-1;
            Check(!File.Exists(foreign)&&File.ReadAllText(config)==json&&File.ReadAllText(t.Settings)==ini&&!File.Exists(t.Resolve(Package.Ini))&&engine.Last()==null,"rollback");
            engine.Install(true,app,pack,6);
            Check(File.Exists(t.Resolve(Package.Main)) && Util.Hash(t.Resolve(Package.Plugin))==Package.Files[Package.Plugin],"verified proxy and plugin");
            Check(engine.Verify().StartsWith("Fichiers conformes"),"x6 installed + verified");
            string last=engine.Last();
            engine.Install(true,root,pack,6);
            if(last!=engine.Last()){Console.WriteLine(File.ReadAllText(Path.Combine(engine.Last(),"actif.json")));}
            Check(last==engine.Last(),"idempotent");
            engine.Install(true,root,pack,4);
            Check(engine.Verify().Contains("×4"),"x4 verified");
            Check(new Ini(Util.ReadText(t.Resolve(Package.Ini))).Get("XeFG","InterpolationCount")=="3","x4 uses three interpolations");
            engine.Restore();Check(engine.Verify().Contains("×6"),"restore x6");
            engine.Restore();
            Check(!File.Exists(foreign)&&File.ReadAllText(config)==json&&File.ReadAllText(t.Settings)==ini&&File.ReadAllText(save)=="unchanged","original files and save intact");
            Console.WriteLine("PASS integration "+checks);
        }finally{Isolated=false;Directory.Delete(root,true);}
    }
}
