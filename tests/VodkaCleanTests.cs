using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using ProfilRadeon;

internal class VodkaCleanTests {
    static int checks;
    static void Check(bool success,string label) {if(!success)throw new Exception(label);Console.WriteLine("OK "+label);checks++;}
    static void Refuses(Action f,string label) {try{f();}catch(IOException){Check(true,label);return;}throw new Exception("Expected refusal: "+label);}
    [STAThread] public static void Main(string[] args) {
        string root=Path.Combine(Path.GetTempPath(),"XeFG-clean-tests-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try {
            string game=Path.Combine(root,"engine"), data=Path.Combine(root,"data"), cfg=Path.Combine(root,Target.AppKey);
            Directory.CreateDirectory(game);Directory.CreateDirectory(data);
            File.WriteAllText(Path.Combine(game,"vodka.exe"),"fixture");
            File.WriteAllText(Path.Combine(game,"vodka-launcher.exe"),"fixture");
            File.WriteAllText(Path.Combine(game,"README.md"),"# vodka-rdna\n");
            string changelog=Path.Combine(game,"CHANGELOG.md");
            File.WriteAllText(changelog,"# Changelog\n\n## 1.5.0-pre.2 - test\n");
            string pack=args.Length==1?args[0]:Path.Combine(root,"missing");
            var before=Util.Json(new {paths=new {larpExe=Path.Combine(game,"vodka.exe"),dataDir=data,shaderReplace="original"},launch=new {cardBudget=11000,useMfgUnlocker=true,customEnv=new Dictionary<string,string>{{"LARP_FRAME_GENERATION","6x"},{"LARP_XESS_FG","6"},{"LARP_SKIP_INTRO","1"},{"LARP_FG_PAUSE_SPEED","10"}}}});
            File.WriteAllText(cfg,before);
            var t=new Target(cfg,Path.Combine(root,"backup"));
            Check(VodkaClean.Supported(t),"version exactly pre.2");
            File.WriteAllText(changelog,"# Changelog\n## 1.5.0-pre.3 - newer\n## 1.5.0-pre.2 - older\n");
            Check(!VodkaClean.Supported(t),"future version not matched by old history");
            File.WriteAllText(changelog,"# Changelog\n## 1.5.0-pre.2 - test\n");
            string final=Target.Launcher(before,true,pack);
            var doc=Util.Read(final);var launch=Util.Sub(doc,"launch");var env=Util.Sub(launch,"customEnv");
            Check(Util.Str(launch,"cardBudget")=="11000","Existing VRAM budget preserved");
            var noCap=Util.Read(before); Util.Sub(noCap,"launch")["cardBudget"]=null; VodkaClean.Configure(noCap,pack,true); Check(Util.Sub(noCap,"launch")["cardBudget"]==null,"Uncapped VRAM preserved");
            Check(Util.Str(env,Target.Pause)=="0"&&Util.Str(env,VodkaClean.Guard)=="1"&&Util.Str(env,VodkaClean.Unlock)=="0","speed guard and native MFG flags");
            Check(!env.ContainsKey("LARP_FRAME_GENERATION")&&!env.ContainsKey("LARP_XESS_FG")&&Util.Str(env,"LARP_SKIP_INTRO")=="1","only conflicting generation overrides removed");
            Check(Util.Str(Util.Sub(doc,"paths"),"shaderReplace")==pack,"external pack pinned");
            launch["cardBudget"]=8000;env["LARP_OTHER"]="keep";
            string merged=Target.Merge(Target.AppKey,before,final,Util.Json(doc));
            var restored=Util.Read(merged);var rl=Util.Sub(restored,"launch");var re=Util.Sub(rl,"customEnv");
            Check(Util.Str(rl,"cardBudget")=="8000"&&Util.Str(re,"LARP_OTHER")=="keep","restore keeps personal edits after install");
            Check(Util.Str(re,"LARP_FRAME_GENERATION")=="6x"&&Util.Str(re,Target.Pause)=="10"&&!re.ContainsKey(VodkaClean.Guard),"restore reverses managed flags");
            Check(Util.Str(Util.Sub(restored,"paths"),"shaderReplace")=="original","restore previous shader path");
            string picture="[picture]\nupscaler = dlss\nupscaler_mode = quality\nframe_generation = off\nray_reconstruction = on\nupscaler_sharpening = 0.6\n";
            var pic=new Ini(Target.PictureProfile(picture,true));
            Check(pic.Get("picture","fsr_version")=="4"&&pic.Get("picture","upscaler_mode")=="native"&&pic.Get("picture","frame_generation")=="2x","tested native FSR4 plus FSR FG2x");
            Check(pic.Get("picture","ray_reconstruction")=="on"&&pic.Get("picture","upscaler_sharpening")=="0.6","unrelated graphics settings untouched");
            var prior=new Ini(Target.PictureProfile(picture,false));
            Check(prior.Get("picture","upscaler_mode")=="ultra quality"&&prior.Get("picture","fsr_version")==null,"legacy x4 remains unchanged");
            var opti=t.OptiSettings(true,6);
            Check(opti["XeFG.InterpolationCount"]=="5"&&opti["FSR.Fsr4Model"]=="1"&&opti["Libraries.XeFGPath"]==Path.Combine(game,"xess","libxess_fg.dll"),"external x6 input and matched runtime");
            Check(t.OptiSettings()["XeFG.InterpolationCount"]=="3"&&t.OptiSettings(true,4)["XeFG.InterpolationCount"]=="3","x4 still selectable");
            string log=Path.Combine(root,"launcher.log");
            string session="[launcher] ==================== SESSION START (unix=1797947298) ====================\n[launcher] Play -> "+Path.Combine(game,"vodka.exe")+"\n[stdout] LoadAsiPlugins Loaded: MFGUnlocker.asi\n[stdout] XeFG_Dx12::Activate SetEnabled: true, result: XEFG_SWAPCHAIN_RESULT_SUCCESS (0)\n[stdout] XeFG_Dx12::Dispatch Interpolation count changed -1 -> 5\n";
            File.WriteAllText(log,session);
            Check(Engine.CheckLog(log,0,Path.Combine(game,"vodka.exe"),6).Contains("×6 détecté"),"x6 detected from current log");
            File.WriteAllText(log,session+"[stdout] XeFG_Dx12::Deactivate SetEnabled: false, result: XEFG_SWAPCHAIN_RESULT_SUCCESS (0)\n");
            Check(Engine.CheckLog(log,0,Path.Combine(game,"vodka.exe"),6).Contains("paused"),"pause never reported as success");
            File.WriteAllText(log,session+"[stdout] DXGI_ERROR_DEVICE_REMOVED\n");
            Check(Engine.CheckLog(log,0,Path.Combine(game,"vodka.exe"),6).Contains("Crash GPU"),"device removed detected");
            File.WriteAllText(log,session+"[stdout] DXGI_ERROR_DEVICE_HUNG\n");
            Check(Engine.CheckLog(log,0,Path.Combine(game,"vodka.exe"),6).Contains("Crash GPU détecté"),"crash not reported as success");
            File.WriteAllText(log,session+"[launcher] Safe start runs once with frame generation and Anti-Lag off.\n");
            Check(Engine.CheckLog(log,0,Path.Combine(game,"vodka.exe"),6).Contains("Mode de secours"),"safe start not reported as success");
            Refuses(()=>VodkaClean.ValidatePack(t,game),"internal shader path refused");
            if(args.Length==1) {
                Check(VodkaClean.ValidatePack(t,pack)==Util.Full(pack),"all 182 real shader hashes verified");
                var corrupt=Path.Combine(root,"bad-pack");Directory.CreateDirectory(corrupt);
                foreach(string file in Directory.GetFiles(pack)) File.Copy(file,Path.Combine(corrupt,Path.GetFileName(file)));
                File.AppendAllText(Directory.GetFiles(corrupt).First(),"changed");
                Refuses(()=>VodkaClean.ValidatePack(t,corrupt),"modified shader rejected");
                if(File.Exists(Target.DefaultConfig)) {
                    var live=new Target(Target.DefaultConfig,Path.Combine(root,"read-only-backup"));
                    VodkaClean.CheckLibraries(live);Check(true,"real XeSS runtime hashes match");
                    Console.WriteLine("LIVE READ-ONLY: "+new Engine(live,delegate(string msg){}).Verify());
                }
            }
            Console.WriteLine("PASS clean "+checks);
        } finally {Directory.Delete(root,true);}
    }
}
