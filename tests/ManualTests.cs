using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ProfilRadeon;

internal static class ManualTests {
    static int checks;
    static void Check(bool value,string label) {
        if(!value)throw new Exception("FAILED "+label);
        Console.WriteLine("OK "+label);checks++;
    }
    static void Refuses(Action f,string text) {
        try{f();}catch(IOException e){if(e.Message.Contains(text)){Check(true,"blocked: "+text);return;}throw;}
        throw new Exception("Should refuse: "+text);
    }
    // A header fixture for the format check. Nothing under the test game is run.
    static void Header(string path,bool dll) {
        using(var s=File.Create(path))
        using(var w=new BinaryWriter(s)){
            s.SetLength(512);w.Write((ushort)0x5a4d);s.Position=60;w.Write(128);
            s.Position=128;w.Write(0x4550);w.Write((ushort)0x8664);w.Write((ushort)2);
            s.Position=148;w.Write((ushort)240);w.Write((ushort)(dll?0x2022:0x22));w.Write((ushort)0x20b);
        }
    }
    // Exercise the real read-only IShellLinkW path with a local fixture.
    static void MakeShortcut(string file,string target) {
        object wsh=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        object link=null;
        try{
            link=wsh.GetType().InvokeMember("CreateShortcut",System.Reflection.BindingFlags.InvokeMethod,null,wsh,new object[]{file});
            link.GetType().InvokeMember("TargetPath",System.Reflection.BindingFlags.SetProperty,null,link,new object[]{target});
            link.GetType().InvokeMember("Save",System.Reflection.BindingFlags.InvokeMethod,null,link,null);
        }finally{
            if(link!=null)System.Runtime.InteropServices.Marshal.FinalReleaseComObject(link);
            System.Runtime.InteropServices.Marshal.FinalReleaseComObject(wsh);
        }
    }
    static void CheckLarp(string root,string store,string packages) {
        string local=Path.Combine(root,"Account LMB","Local");
        string folder=Path.Combine(local,"larp-more-better");
        string bin=Directory.CreateDirectory(Path.Combine(folder,"bin")).FullName;
        string host=Path.Combine(folder,"larp-launcher.exe"),standard=Path.Combine(bin,"larp.exe");
        string zen=Path.Combine(bin,"larp-znver5.exe"),ini=Path.Combine(folder,"env.ini");
        string build=Path.Combine(folder,"BUILD.txt");
        Header(host,false);Header(standard,false);Header(zen,false);
        string fsr=Directory.CreateDirectory(Path.Combine(bin,"fsr")).FullName;
        foreach(string role in new[]{"loader","framegeneration","upscaler"})
            Header(Path.Combine(fsr,"amd_fidelityfx_"+role+"_dx12.dll"),true);
        var finder=new Launchers(local,root,new[]{host,standard,zen});
        string id=LarpMoreBetter.Id;
        Check(finder.Find(id).Count==0,"ambiguous larp.exe alone is not LARP More Better");
        File.WriteAllText(build,"larp-more-better v0.6.3 for Windows x64\n");
        File.WriteAllText(ini,"LARP_CPU_VARIANT = x86-64-v3 # override\n");
        Check(new Launchers(local,root).Choices(id,store).Single()==standard,"More Better in local app data");
        Check(finder.Choices(id,store).Single()==standard && Launchers.Label(standard)=="LARP More Better","More Better engine and shortcuts deduplicated");
        Check(LarpMoreBetter.Resolve(host)==standard && !Launchers.Matches(id,host),"launcher resolves to game only");
        Check(!Launchers.Matches("cnf-original",standard)&&!Launchers.Matches("cnf-amd",standard)&&
              !Launchers.Matches("cnf-community",standard)&&!Launchers.Matches("americas",standard),"no confusion with CNF or Americas");
        Check(!LarpMoreBetter.PreferZen("",null,false)&&LarpMoreBetter.PreferZen("",null,true),"automatic CPU choice");
        Check(LarpMoreBetter.PreferZen("","znver5",false)&&!LarpMoreBetter.PreferZen("LARP_CPU_VARIANT=x86-64-v3","znver5",true),
            "CPU setting takes priority over environment");
        Check(finder.Remember(id,standard,store),"remember LARP folder");
        File.WriteAllText(ini,"# comment\nLARP_CPU_VARIANT = znver5 # prefer zen\n");
        Check(finder.Choices(id,store).Single()==zen,"saved folder follows CPU change");
        Refuses(()=>new Target(standard,store).Preflight(),ManualGame.VariantChanged);
        File.Delete(zen);
        Check(finder.Choices(id,store).Single()==standard,"universal fallback without Zen binary");
        Header(zen,false);
        string portable=Path.Combine(root,"Jeux","Portable renommé");
        Directory.CreateDirectory(Path.GetDirectoryName(portable));
        Directory.Move(folder,portable);
        host=Path.Combine(portable,"larp-launcher.exe");
        zen=Path.Combine(portable,@"bin\larp-znver5.exe");
        standard=Path.Combine(portable,@"bin\larp.exe");
        ini=Path.Combine(portable,"env.ini");
        string shortcut=Path.Combine(root,"LARP More Better.lnk");
        MakeShortcut(shortcut,host);
        var moved=new Launchers(local,root,new[]{WindowsHints.ReadLink(shortcut)});
        Check(moved.Choices(id,store).Single()==zen,"moved LARP folder via Windows shortcut");
        var target=new Target(zen,store);
        Check(target.OptiSettings()["ProcessFilter.TargetProcessName"]=="larp-znver5.exe","filter uses active LARP engine");
        Refuses(()=>new ShaderFix(target),ManualGame.Only);
        if(!String.IsNullOrEmpty(packages)){
            var engine=new Engine(target,Console.WriteLine);
            string original=Util.Hash(host),before=Util.Hash(ini);
            Check(engine.Install(false,packages,true)==ManualGame.Installed&&engine.Verify()==ManualGame.Verified,"LARP installation with split FSR");
            Check(Util.Hash(host)==original&&Util.Hash(ini)==before&&!File.Exists(Path.Combine(portable,Package.Main)),
                  "launcher, env.ini and launcher directory untouched");
            File.WriteAllText(ini,"LARP_CPU_VARIANT=x86-64-v3");
            string owner=moved.Choices(id,store).Single();
            Check(owner==zen,"existing LARP profile remains restorable after CPU change");
            new Engine(new Target(owner,store),Console.WriteLine).Restore();
            Check(moved.Choices(id,store).Single()==standard&&Package.Files.Keys.All(k=>!File.Exists(target.Resolve(k))),
                  "LARP restore releases previous engine");
        }
    }
    public static void Run(string root,Language lang){
        string store=Path.Combine(root,"save"),dir=Path.Combine(root,"other"),other=Path.Combine(root,"more");
        Directory.CreateDirectory(dir);Directory.CreateDirectory(other);
        string name="Sample Render-64.exe",game=Path.Combine(dir,name),alt=Path.Combine(dir,"Game2.exe");
        string settings=Path.Combine(dir,"settings.ini"),json=Path.Combine(dir,Target.AppKey);
        File.WriteAllText(json,"untouched json");File.WriteAllText(settings,"untouched ini");
        File.WriteAllText(game,"not pe");Refuses(()=>new Target(game,store),ManualGame.InvalidExe);
        Header(game,true);Refuses(()=>new Target(game,store),ManualGame.InvalidExe);
        Header(game,false);Header(alt,false);
        string launcher=Path.Combine(dir,"other-Launcher.exe");Header(launcher,false);
        Refuses(()=>new Target(launcher,store),ManualGame.InvalidExe);
        var t=new Target(game,store);
        string second=Path.Combine(other,name);Header(second,false);
        var g2=new Target(second,store);
        Check(t.Manual&&t.Settings==""&&t.Log==""&&t.GameName==name,"independent target");
        Check(t.Backup!=g2.Backup && t.Backup==new Target(alt,store).Backup,"one owner per directory");
        Refuses(()=>t.Resolve(Target.AppKey),ManualGame.Only);
        Refuses(()=>t.Resolve(Target.GameKey),ManualGame.Only);
        Refuses(()=>t.Resolve(@"..\other.ini"),ManualGame.Only);
        Refuses(()=>new ShaderFix(t),ManualGame.Only);
        string ini=t.OptiProfile("[ProcessFilter]\nTargetProcessName=vodka.exe\nKeep=yes\n");
        var profile=new Ini(ini);
        Check(profile.Get("ProcessFilter","TargetProcessName")==name && profile.Get("ProcessFilter","Keep")=="yes","game filter");
        Check(profile.Get("FrameGen","FGOutput")=="xefg"&&profile.Get("XeFG","InterpolationCount")=="3"&&
            Target.OptiKeys["ProcessFilter.TargetProcessName"]=="vodka.exe","fixed x4 and isolated settings");
        // Layouts from AmericasLauncher. The discovery fixtures are isolated from the real AppData.
        string local=Path.Combine(root,"Local"),am=Directory.CreateDirectory(Path.Combine(local,"AmericasLauncher")).FullName;
        string rev=Directory.CreateDirectory(Path.Combine(am,@"sources\revictory\target\release")).FullName;
        string revExe=Path.Combine(rev,"victory.exe");Header(revExe,false);
        string lib=Directory.CreateDirectory(Path.Combine(am,@"sources\revictory\bin\fidelityfx-2.4.0")).FullName;
        Header(Path.Combine(lib,"amd_fidelityfx_dx12.dll"),true);
        new Target(revExe,store).Preflight();
        string cnf=Directory.CreateDirectory(Path.Combine(local,@"CNF-Larp-AMD\bin")).FullName;
        string cnfExe=Path.Combine(cnf,"larp.exe");Header(cnfExe,false);
        string config=Path.Combine(am,"config.json");
        var list=new Launchers(local,root);
        Check(list.Find("revictory").Single()==revExe && list.Find("cnf-amd").Single()==cnfExe,"default locations and versioned FSR");
        string user=Directory.CreateDirectory(Path.Combine(root,"personal")).FullName;
        string copy=Path.Combine(user,"victory.exe");Header(copy,false);
        File.WriteAllText(config,Util.Json(new {CnfAmdFolder=Path.GetDirectoryName(cnf),ReVIctoryFolder=user,LauncherInstalledReVIctoryExe=copy}));
        list=new Launchers(local,root);
        Check(list.Find("revictory").Count==2 && list.Find("americas").Count==3,"distinct copies and deduplication");
        Check(list.Find("cnf-amd").Single()==cnfExe,"custom CNF location");
        // A preexisting launcher next to a second copy must not cause a prompt.
        string host=Path.Combine(user,"AmericasLauncher.exe");
        Header(host,false);
        Header(Path.Combine(user,"amd_fidelityfx_dx12.dll"),true);
        Check(list.Choices("revictory",store).Single()==revExe,"automatic pick skips shared launcher directory");
        Check(!list.Remember("revictory",copy,store),"blocked choice not stored");
        File.Delete(host);
        Check(list.Choices("revictory",store).Count==2,"two usable copies require user choice");
        Check(list.Remember("revictory",copy,store),"remember explicit choice");
        Check(new Launchers(local,root).Choices("revictory",store).Single()==copy,"choice survives a new session");
        Check(list.Choices("revictory",store,true).Count==2,"Shift opens all usable copies");
        Check(list.Choices("americas",store).Count==2,"no preference leak between buttons");
        Check(!list.Remember("vodka",copy,store)&&!list.Remember("../escape",copy,store),"button identity enforced");
        Check(list.Remember("americas",revExe,store)&&list.Choices("revictory",store).Single()==copy,"independent saved buttons");
        string secondLocal=Path.Combine(root,"other-account","Local"),secondRoaming=Path.Combine(root,"other-account","Roaming");
        var secondAccount=new Launchers(secondLocal,secondRoaming);
        Check(secondAccount.Choices("revictory",store).Count==0,"preferences isolated per Windows account");
        var linkedAccount=new Launchers(secondLocal,secondRoaming,new[]{revExe,revExe,cnfExe});
        Check(linkedAccount.Choices("revictory",store).Single()==revExe,"standalone shortcut target deduplicated");
        Check(linkedAccount.Find("cnf-amd").Single()==cnfExe&&!linkedAccount.Find("cnf-original").Any(),"CNF editions separated");
        string renamed=Directory.CreateDirectory(Path.Combine(root,"Jeux","Installation personnalisée")).FullName;
        string renamedExe=Path.Combine(Directory.CreateDirectory(Path.Combine(renamed,"bin")).FullName,"larp.exe");
        Header(renamedExe,false);
        Header(Path.Combine(renamed,"bin","amd_fidelityfx_dx12.dll"),true);
        string script=Path.Combine(renamed,"series-x.cmd"),build=Path.Combine(renamed,"BUILD.txt");
        File.WriteAllText(script,"never execute");
        File.WriteAllText(build,"LarpCity v1.3.1");
        var renamedList=new Launchers(secondLocal,secondRoaming,new[]{script});
        Check(renamedList.Choices("cnf-community",store).Single()==renamedExe &&
              Launchers.Label(renamedExe)=="CNF Community","renamed CNF via shortcut and build identity");
        Check(!renamedList.Remember("cnf-amd",renamedExe,store),"mismatched edition not remembered");
        Check(renamedList.Remember("cnf-community",renamedExe,store),"remember matching CNF edition");
        File.WriteAllText(build,"larp.exe built from github.com/iceboerg00/larp-amd");
        Check(!renamedList.Choices("cnf-community",store).Any() &&
              renamedList.Choices("cnf-amd",store).Single()==renamedExe,"recheck edition after a folder is reused");
        File.Delete(copy);
        Check(new Launchers(local,root).Choices("revictory",store).Single()==revExe,"missing saved copy rediscovered");
        // Portable installs use LauncherData and can use a separate runner volume.
        string portable=Directory.CreateDirectory(Path.Combine(root,"Apps & Jeux","Americas")).FullName;
        string hostExe=Path.Combine(portable,"AmericasLauncher.exe");Header(hostExe,false);
        string launcherData=Directory.CreateDirectory(Path.Combine(portable,@"LauncherData\AmericasLauncher")).FullName;
        string runnerRoot=Path.Combine(root,"Mes moteurs");
        string customDir=Directory.CreateDirectory(Path.Combine(runnerRoot,@"releases\revictory")).FullName;
        string customExe=Path.Combine(customDir,"victory.exe");Header(customExe,false);
        Header(Path.Combine(customDir,"amd_fidelityfx_dx12.dll"),true);
        File.WriteAllText(Path.Combine(customDir,".al-release.txt"),"active=1\nexe=victory.exe\n");
        File.WriteAllText(Path.Combine(launcherData,"config.json"),Util.Json(new {CustomRunnersDir=runnerRoot}));
        Check(!new Launchers(secondLocal,secondRoaming,new[]{hostExe}).Find("revictory").Any(),"portable marker required");
        File.WriteAllText(Path.Combine(portable,"portable.txt"),"");
        string shortcut=Path.Combine(root,"AmericasLauncher.lnk");
        MakeShortcut(shortcut,hostExe);
        string beforeLink=Util.Hash(shortcut),resolved=WindowsHints.ReadLink(shortcut);
        Check(Util.Same(resolved,hostExe)&&Util.Hash(shortcut)==beforeLink,"read a real Windows shortcut without modification");
        var portableUser=new Launchers(secondLocal,secondRoaming,new[]{resolved});
        Check(portableUser.Choices("revictory",store).Single()==customExe,"portable Americas and custom releases");
        File.WriteAllText(Path.Combine(customDir,".al-release.txt"),"active=0\nexe=victory.exe\n");
        Check(!portableUser.Find("revictory").Any(),"inactive releases ignored");
        string rdnaExe=Path.Combine(portable,"vodka.exe");Header(rdnaExe,false);
        File.WriteAllText(Path.Combine(portable,"README.md"),"# vodka-rdna\n");
        var mixed=new Launchers(secondLocal,secondRoaming,new[]{rdnaExe});
        Check(!mixed.Choices("vodka",store).Any(),"VODKA shortcut excludes RDNA edition");
        Check(lang.T("JEU DÉTECTÉ")=="GAME DETECTED","detected mode localized");
        File.WriteAllText(config,"{malformed");
        Check(new Launchers(local,root).Find("cnf-amd").Single()==cnfExe,"malformed launcher config ignored");
        File.WriteAllText(Path.Combine(am,@"sources\revictory\.al-exe.txt"),@"..\..\victory.exe");
        Check(new Launchers(local,root).Find("revictory").Count==0,"reject unsafe relative marker");
        var engine=new Engine(t,Console.WriteLine);
        Refuses(()=>engine.Install(false,root),ManualGame.Confirm);
        Refuses(()=>t.Preflight(),ManualGame.Missing);
        string fsr=Directory.CreateDirectory(Path.Combine(dir,"fsr")).FullName;
        foreach(string role in new[]{"loader","framegeneration","upscaler"})
            Header(Path.Combine(fsr,"amd_fidelityfx_"+role+"_dx12.dll"),true);
        Header(Path.Combine(other,"amd_fidelityfx_dx12.dll"),true);
        t.Preflight();g2.Preflight();
        Check(engine.Verify()==ManualGame.Incomplete,"missing profile not reported active");
        string protectedDir=Path.Combine(dir,"BattlEye");
        Directory.CreateDirectory(protectedDir);Refuses(()=>t.Preflight(),ManualGame.Offline);Directory.Delete(protectedDir);
        string proxy=t.Resolve(Package.Main);
        File.WriteAllText(proxy,"different");Refuses(()=>t.Preflight(),ManualGame.Conflict);
        Check(File.ReadAllText(proxy)=="different","existing module kept");File.Delete(proxy);
        Check(lang.T(ManualGame.Only)=="VODKA RDNA only.","localized manual messages");
        using(var form=new Fenetre(game,store,lang)){
            Check(Launchers.Ids.All(k=>form.Controls.Find(k,true).Length==1) && form.Controls.Find("manualTarget",true).Length==1,"all shortcuts and browse visible");
            var buttons=Launchers.Ids.Concat(new[]{"manualTarget"}).Select(k=>form.Controls.Find(k,true).Single()).ToList();
            Check(buttons.Count==9&&buttons.All(x=>x.Parent.ClientRectangle.Contains(x.Bounds)&&
                buttons.All(y=>x==y||!x.Bounds.IntersectsWith(y.Bounds))),"eight launcher buttons and Browse do not overlap");
            Check(form.Text.Contains("Multi-Launcher")&&buttons.Any(x=>x.Text=="LARP More Better"),"multi-launcher branding and LARP button");
            var box=(CheckBox)form.Controls.Find("offlineFsr",true).Single();
            var install=form.Controls.Find("install",true).Single();
            Check(!install.Enabled&&!form.Controls.Find("shaderAdd",true).Single().Enabled&&
                !form.Controls.Find("shaderRemove",true).Single().Enabled,"manual UI protection");
            box.Checked=true;Check(install.Enabled,"manual opt-in");
        }
        // Optional integration test with real archives, never loaded as libraries.
        string packages=Environment.GetEnvironmentVariable("XE_TEST_PACKAGES");
        if(!String.IsNullOrEmpty(packages)){
            Engine.FaultAfter=3;
            try{Refuses(()=>engine.Install(false,packages,true),"Simulation");}
            finally{Engine.FaultAfter=-1;}
            Check(engine.Last()==null&&!File.Exists(proxy)&&Package.Files.Keys.All(k=>!File.Exists(t.Resolve(k))),"rollback after three changes");
            Check(engine.Install(false,packages,true)==ManualGame.Installed,"install verified packages");
            Check(engine.Verify()==ManualGame.Verified && engine.Last()!=null,"profile verified on disk");
            Check(g2.Manual && new Engine(g2,null).Last()==null,"other directory unchanged");
            Refuses(()=>new Engine(new Target(alt,store),Console.WriteLine).Restore(),ManualGame.Wrong);
            Refuses(()=>t.Preflight(),ManualGame.Conflict);
            string opt=t.Resolve(Package.Ini);
            var custom=new Ini(Util.ReadText(opt));custom.Set("XeFG","InterpolationCount","5");Util.Write(opt,custom.ToString());
            Check(engine.Verify()==ManualGame.Changed,"manual x6 not reported as fixed x4");
            engine.Restore();
            Check(engine.Last()==null&&Package.Files.Keys.All(k=>!File.Exists(t.Resolve(k))),"restore after changing multiplier");
        }
        Check(Util.ReadText(settings)=="untouched ini"&&Util.ReadText(json)=="untouched json"&&new FileInfo(game).Length==512,"game and launcher files intact");
        CheckLarp(root,store,packages);
        Console.WriteLine("PASS manual "+checks);
    }
}
