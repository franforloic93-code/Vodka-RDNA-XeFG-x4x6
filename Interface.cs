using System;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.Threading.Tasks;
using System.Management;
using System.Collections.Generic;

namespace ProfilRadeon {
internal sealed class Bouton : Button {
    protected override void OnPaint(PaintEventArgs e) {
        if(Enabled){base.OnPaint(e);return;}
        e.Graphics.Clear(Color.FromArgb(33,44,59));
        TextRenderer.DrawText(e.Graphics,Text,Font,ClientRectangle,Color.FromArgb(144,162,183),
            TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine);
    }
}
internal sealed class Fenetre : Form {
    static readonly Color bg=Color.FromArgb(15,21,30),card=Color.FromArgb(26,35,48),
      ink=Color.FromArgb(243,248,255),muted=Color.FromArgb(179,197,216),mint=Color.FromArgb(110,235,201),
      copper=Color.FromArgb(255,195,131),button=Color.FromArgb(42,56,74),faint=Color.FromArgb(49,64,82);
    readonly string store;
    readonly Language language;
    readonly Button french,english;
    readonly Dictionary<Control,string> captions=new Dictionary<Control,string>();
    readonly Dictionary<Control,string> tooltips=new Dictionary<Control,string>();
    string T(string raw){return language.T(raw);}
    void Caption(Control control,string raw){captions[control]=raw;control.Text=T(raw);}
    void Help(Control control,string raw){tooltips[control]=raw;hint.SetToolTip(control,T(raw));}
    void UpdateLanguage(){
        SuspendLayout();
        foreach(var c in captions)c.Key.Text=T(c.Value);
        foreach(var t in tooltips)hint.SetToolTip(t.Key,T(t.Value));
        foreach(Button b in new[]{french,english}){
            bool active=(b==english)==language.English;
            b.BackColor=active?mint:button;
            b.ForeColor=active?bg:ink;
            b.FlatAppearance.MouseOverBackColor=active?Color.FromArgb(156,248,222):Color.FromArgb(57,77,102);
            b.AccessibleDescription=active?(language.English?"Selected":"Sélectionné"):"";
        }
        ResumeLayout();
    }
    void Choose(bool en) {
        if(busy)return;
        bool saved=language.Choose(en);
        UpdateLanguage();
        if(!saved)MessageBox.Show(this,T("Impossible de mémoriser la langue. Ce choix reste actif jusqu’à la fermeture du programme."),Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);
    }
    string config;
    readonly Label folder,info,state,gpu;
    readonly Button install,check,restore,manual,addShader,removeShader;
    readonly List<Button> shortcuts=new List<Button>();
    string currentButton;
    bool manualReady;
    readonly Label imageMode,inputLabel,profileHint;
    readonly CheckBox consent;
    readonly Label shaderStatus;
    readonly CheckBox pause;
    readonly Panel activity;
    readonly ToolTip hint=new ToolTip();
    bool busy;
    Target selected;
    Label Line(Control parent,string text,int x,int y,int w,int h,float size,Color color,bool bold=false) {
        Label l=new Label{AutoSize=false,Bounds=new Rectangle(x,y,w,h),Text=text,UseMnemonic=false,
            Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular),BackColor=parent.BackColor,ForeColor=color,
            TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true};
        parent.Controls.Add(l);Caption(l,text);return l;
    }
    Panel Box(Control parent,int x,int y,int w,int h,Color color) {
        Panel p=new Panel{Bounds=new Rectangle(x,y,w,h),BackColor=color};parent.Controls.Add(p);return p;
    }
    Button ActionButton(Control parent,string title,int x,int y,int w,int h,bool primary=false) {
        Button b=new Bouton{Bounds=new Rectangle(x,y,w,h),Text=title,FlatStyle=FlatStyle.Flat,
            UseVisualStyleBackColor=false,BackColor=primary?mint:button,ForeColor=primary?bg:ink,Cursor=Cursors.Hand,
            Font=new Font("Segoe UI",10,FontStyle.Bold)};
        b.FlatAppearance.BorderSize=0;
        b.FlatAppearance.MouseOverBackColor=primary?Color.FromArgb(156,248,222):Color.FromArgb(57,77,102);
        parent.Controls.Add(b);Caption(b,title);return b;
    }
    public Fenetre(string cfg,string backupRoot,Language uiLanguage) {
        config=cfg;store=backupRoot;language=uiLanguage;
        Font=new Font("Segoe UI",10);BackColor=bg;ForeColor=ink;AutoScaleMode=AutoScaleMode.None;
        Caption(this,"XeFG ×4 / ×6 Multi-Launcher   •   1.3.0-preview.2"); ClientSize=new Size(650,674);
        StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedSingle;
        MaximizeBox=false;DoubleBuffered=true;
        try{Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);}catch{ShowIcon=false;}
        Box(this,0,0,650,4,mint);
        Line(this,"MULTI-LAUNCHER     /     RADEON     /     DX12",26,19,370,20,9,mint,true);
        Line(this,"XeFG   ×4 / ×6",24,39,360,48,23,ink,true);
        french=ActionButton(this,"Français",422,20,100,34);
        english=ActionButton(this,"English",524,20,100,34);
        french.Name="fr";english.Name="en";
        french.Click+=(s,e)=>Choose(false);
        english.Click+=(s,e)=>Choose(true);
        gpu=Line(this,"Profil expérimental",296,59,326,25,9.5f,muted);
        gpu.TextAlign=ContentAlignment.MiddleRight;
        var source=Box(this,26,91,598,126,card);
        for(int i=0;i<Launchers.Ids.Length;i++) {
            string key=Launchers.Ids[i];
            var quick=ActionButton(source,Launchers.Names[i],10+146*(i%4),9+39*(i/4),140,34);
            quick.Name=key;quick.Font=new Font("Segoe UI",9,FontStyle.Bold);
            Help(quick,"Détection automatique. Maj + clic pour changer d’installation.");
            quick.Click+=(s,e)=>Shortcut(key);shortcuts.Add(quick);
        }
        manual=ActionButton(source,"Parcourir…",448,87,140,31);
        manual.Name="manualTarget";
        Help(manual,"Choisir le .exe du jeu, larp-launcher.exe ou le fichier launcher-config.json de VODKA RDNA.");
        manual.Click+=(s,e)=>Browse(false);
        folder=Line(source,"",12,87,429,31,9.5f,ink);
        folder.Click+=(s,e)=>{if(selected!=null)MessageBox.Show(this,selected.Config,Text);};
        currentButton=Util.Same(config,Target.DefaultConfig)&&File.Exists(config)?"rdna":"";
        var profile=Box(this,26,226,598,137,card);
        Line(profile,"IMAGE",15,9,180,22,8.5f,muted,true);
        inputLabel=Line(profile,"ENTRÉE VODKA",226,9,164,22,8.5f,muted,true);
        Line(profile,"SORTIE OPTISCALER",409,9,178,22,8.5f,muted,true);
        imageMode=Line(profile,"FSR Ultra qualité",15,31,207,29,12,ink,true);
        Line(profile,"FSR FG ×2",226,31,145,29,12,ink,true);
        Line(profile,"→",365,29,39,29,13,muted,true);
        Line(profile,"XeFG ×4 fixe",409,31,172,29,12,mint,true);
        Box(profile,16,67,566,1,faint);
        pause=new CheckBox{Bounds=new Rectangle(16,74,568,32),Checked=true,ForeColor=ink,BackColor=card,
            Text="Garder la génération d’images active à grande vitesse",Font=new Font("Segoe UI",10,FontStyle.Bold)};
        profile.Controls.Add(pause);Caption(pause,pause.Text);
        Help(pause,"Coché = LARP_FG_PAUSE_SPEED à 0. Décoché = réglage actuel conservé.");
        consent=new CheckBox{Bounds=pause.Bounds,Checked=false,ForeColor=ink,BackColor=card,
            Text="Solo hors ligne sans anti-triche et FSR FG ×2 activé",Font=pause.Font,Visible=false,Name="offlineFsr"};
        profile.Controls.Add(consent);Caption(consent,consent.Text);
        consent.CheckedChanged+=(s,e)=>{if(!busy)Buttons(false);};
        profileHint=Line(profile,"Si des traînées réapparaissent, restaurez le profil puis décochez cette option.",33,103,558,24,9,muted);
        Line(this,"OptiScaler 10  +  MFG Unlocker 1.7.3     ·     78 Mo     ·     SHA-256     ·     Sauvegarde",26,367,598,25,9.5f,muted);
        install=ActionButton(this,"Installer le ×4",26,397,236,48,true);
        check=ActionButton(this,"Vérifier",274,397,169,48);
        restore=ActionButton(this,"Restaurer",455,397,169,48);
        Help(check,"Vérifier les fichiers et le dernier lancement dans le journal de Vodka.");
        Help(restore,"Annuler la dernière installation faite par cet outil.");
        install.Name="install";restore.Name="restore";check.Name="verify";
        install.Click+=(s,e)=>Run(0);
        check.Click+=(s,e)=>Run(1);
        restore.Click+=(s,e)=>Run(2);
        var fix=Box(this,26,460,598,76,card);
        Line(fix,"SHADER AMD   ·   39F0   ·   BÊTA",15,10,285,23,9,mint,true);
        shaderStatus=Line(fix,"",15,36,285,25,10,ink);
        addShader=ActionButton(fix,"Ajouter le shader",300,16,165,44);
        removeShader=ActionButton(fix,"Retirer",475,16,108,44);
        addShader.Name="shaderAdd";removeShader.Name="shaderRemove";
        addShader.Click+=(s,e)=>Run(3);
        removeShader.Click+=(s,e)=>Run(4);
        Help(addShader,"Générer le shader depuis le cache local sans modifier le profil ×4 ou ×6.");
        Help(removeShader,"Sauvegarder et retirer uniquement le shader corrigé.");
        var report=Box(this,26,551,598,104,card);
        activity=Box(report,0,0,4,104,mint);
        state=Line(report,"",16,7,566,22,9,mint,true);
        info=Line(report,"",15,28,568,70,10,ink);
        info.TextAlign=ContentAlignment.TopLeft;
        info.Click+=(s,e)=>MessageBox.Show(this,info.Text,Text,MessageBoxButtons.OK,MessageBoxIcon.Information);
        FormClosing+=(s,e)=>{if(busy && e.CloseReason==CloseReason.UserClosing)e.Cancel=true;};
        Shown+=(s,e)=>Hardware();
        Detect();UpdateLanguage();
    }
    void Hardware(){
        Task.Run(delegate {
            try {
                var names=new List<string>();
                using(var query=new ManagementObjectSearcher("SELECT Name FROM Win32_VideoController"))
                using(var result=query.Get())foreach(ManagementBaseObject item in result) {
                    using(item){var n=Convert.ToString(item["Name"]);if(!String.IsNullOrEmpty(n))names.Add(n);}
                }
                if(names.Count==0)return;
                string name=names.Find(n=>n.IndexOf("Radeon RX",StringComparison.OrdinalIgnoreCase)>=0)
                   ?? names.Find(n=>n.IndexOf("Radeon",StringComparison.OrdinalIgnoreCase)>=0) ?? names[0];
                BeginInvoke((Action)delegate{captions.Remove(gpu);gpu.Text=name;hint.SetToolTip(gpu,String.Join("\n",names));});
            }catch{}
        });
    }
    void Status(string title,string message,Color color) {
        activity.BackColor=state.ForeColor=color;Caption(state,title);Caption(info,message);
    }
    void Buttons(bool running) {
        busy=running;UseWaitCursor=busy;
        addShader.Enabled=removeShader.Enabled=false;
        if(!busy) {
            string status="Vérifiez le dossier RDNA";
            if(selected!=null && selected.Manual)status=ManualGame.Only;
            if(selected!=null && !selected.Manual)try {
                var shader=new ShaderFix(selected);
                status=shader.State();
                addShader.Enabled=status=="Non installé";
                removeShader.Enabled=status=="Présent · SHA-256 vérifié";
            } catch(IOException){} catch(UnauthorizedAccessException){}
            Caption(shaderStatus,status);
        }
        foreach(Button b in shortcuts)b.Enabled=!busy;
        french.Enabled=english.Enabled=manual.Enabled=pause.Enabled=consent.Enabled=!busy;
        check.Enabled=!busy && selected!=null;
        restore.Enabled=check.Enabled && new Engine(selected,null).Last()!=null;
        install.Enabled=check.Enabled && (!selected.Manual || (manualReady && consent.Checked && !restore.Enabled));
    }
    void Detect(){
        selected=null;manualReady=false;
        foreach(Button b in shortcuts){
            bool chosen=b.Name==currentButton;
            b.BackColor=chosen?mint:button;b.ForeColor=chosen?bg:ink;
            b.FlatAppearance.MouseOverBackColor=chosen?Color.FromArgb(156,248,222):Color.FromArgb(57,77,102);
        }
        bool initial=Util.Same(config,Target.DefaultConfig)&&!File.Exists(config);
        bool other=initial||Util.Same(Path.GetExtension(config),".exe");
        pause.Visible=!other;consent.Visible=other&&!initial;consent.Checked=false;
        Caption(inputLabel,other?"ENTRÉE DU JEU":"ENTRÉE VODKA");
        Caption(imageMode,other?"Réglages du jeu":"FSR Ultra qualité");
        Caption(profileHint,other?"Inser ouvre OptiScaler. Page ↑ affiche les FPS. Le jeu garde ses réglages.":
            "Si des traînées réapparaissent, restaurez le profil puis décochez cette option.");
        Help(check,other?"Vérifier les fichiers et le profil OptiScaler sur disque.":
            "Vérifier les fichiers et le dernier lancement dans le journal de Vodka.");
        try {
            var t=new Target(config,store);
            captions.Remove(folder);folder.Text=t.Manual?t.GameName+"   ·   "+t.Dir:t.Dir;hint.SetToolTip(folder,t.Dir+"\n"+t.Config);
            bool previous=new Engine(t,null).Last()!=null;
            if(t.Manual)Status(previous?"COPIE DE SECOURS DISPONIBLE":currentButton==""?"MODE MANUEL":"JEU DÉTECTÉ",previous?
                "Vérifiez les fichiers ou restaurez la copie de ce dossier avant de réinstaller.":
                "Fermez le jeu et le lanceur. Activez FSR FG ×2 dans leurs réglages. Le shader 39f0 et la correction à grande vitesse restent réservés à VODKA RDNA.",mint);
            else Status(previous?"COPIE DE SECOURS DISPONIBLE":"PRÊT À INSTALLER",previous?
                "Après une partie, cliquez sur Vérifier pour contrôler le ×4. Restaurer annule la dernière installation de ce profil.":
                "Fermez le jeu et le lanceur. Le profil est expérimental et peut provoquer des artefacts ou des plantages. Utilisez-le en mode solo hors ligne.",mint);
            selected=t;
            if(t.Manual && !previous) {
                try{t.Preflight();manualReady=true;}
                catch(Exception ex){Status("À VÉRIFIER",ex.Message,copper);}
            }
        }catch(Exception ex) {
            Caption(folder,other&&!initial?"Jeu à vérifier":"Choisir une installation");hint.SetToolTip(folder,config);
            Status("DÉTECTION",initial||(!other && !File.Exists(config))?
                "Choisissez un lanceur ci-dessus. Si le jeu reste introuvable, utilisez « Parcourir… » pour sélectionner son exécutable.":ex.Message,copper);
        }
        Buttons(false);
    }
    void Shortcut(string id){
        if(busy)return;
        try{
            bool reselect=(ModifierKeys&Keys.Shift)!=0;
            var finder=new Launchers();
            var candidates=finder.Choices(id,store,reselect);
            if(candidates.Count==0){
                Status("DÉTECTION","Installation introuvable. Utilisez « Parcourir… » ou choisissez un autre lanceur.",copper);
                Browse(id=="rdna",id,finder);
                return;
            }
            bool prompt=reselect||candidates.Count>1;
            string path=prompt?Pick(candidates):candidates[0];
            if(path==""){Browse(id=="rdna",id,finder);return;}
            if(path!=null)SelectPath(path,id,prompt?finder:null);
        }catch(Exception ex){Status("DÉTECTION",ex.Message,copper);}
    }
    void SelectPath(string path,string id,Launchers finder){
        if(id==LarpMoreBetter.Id)path=LarpMoreBetter.ForProfile(path,store)??path;
        if(id!=""&&!Launchers.Matches(id,path)){
            MessageBox.Show(this,T("Ce fichier ne correspond pas au lanceur choisi. Utilisez le bouton Parcourir pour un autre jeu."),Text,
                MessageBoxButtons.OK,MessageBoxIcon.Warning);
            Detect();return;
        }
        config=path;currentButton=id;Detect();
        if(finder!=null && selected!=null && (!selected.Manual||manualReady||restore.Enabled) &&
           !finder.Remember(id,path,store))
            MessageBox.Show(this,T("Ce choix est actif mais n’a pas pu être mémorisé."),Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);
    }
    string Pick(List<string> paths){
        using(var dialog=new Form()){
            dialog.Text=T("Choisir une installation");
            dialog.FormBorderStyle=FormBorderStyle.FixedDialog;dialog.ClientSize=new Size(650,270);
            dialog.BackColor=bg;dialog.ForeColor=ink;dialog.MaximizeBox=dialog.MinimizeBox=false;
            dialog.StartPosition=FormStartPosition.CenterParent;
            var options=new ListBox{Bounds=new Rectangle(16,16,618,181),Font=Font,BackColor=card,
                ForeColor=ink,HorizontalScrollbar=true,IntegralHeight=false};
            foreach(string path in paths)options.Items.Add(Launchers.Label(path)+"    ·    "+path);
            dialog.Controls.Add(options);
            var browse=ActionButton(dialog,"Parcourir…",16,215,146,38);
            browse.DialogResult=DialogResult.Retry;
            var accept=ActionButton(dialog,"Sélectionner",339,215,146,38,true);
            var cancel=ActionButton(dialog,"Annuler",492,215,142,38);
            accept.Enabled=false;
            options.SelectedIndexChanged+=(s,e)=>accept.Enabled=options.SelectedIndex>=0;
            options.DoubleClick+=(s,e)=>{if(accept.Enabled)dialog.DialogResult=DialogResult.OK;};
            accept.DialogResult=DialogResult.OK;cancel.DialogResult=DialogResult.Cancel;
            dialog.AcceptButton=accept;dialog.CancelButton=cancel;
            captions.Remove(accept);captions.Remove(cancel);captions.Remove(browse);
            var result=dialog.ShowDialog(this);
            return result==DialogResult.Retry?"":result==DialogResult.OK?paths[options.SelectedIndex]:null;
        }
    }
    void Browse(bool rdna,string id="",Launchers finder=null){
        using(var dialog=new OpenFileDialog()){
            dialog.Title=T(rdna?"Choisir le fichier launcher-config.json de Vodka RDNA":id==LarpMoreBetter.Id?"Choisir larp-launcher.exe ou le moteur du jeu dans bin":"Choisir une installation");
            dialog.Filter=T(rdna?"Configuration Vodka RDNA|launcher-config.json":"Jeu Windows x64|*.exe|Configuration Vodka RDNA|launcher-config.json");
            dialog.FileName=rdna?Target.AppKey:"";dialog.RestoreDirectory=true;
            string start=rdna?Path.GetDirectoryName(Target.DefaultConfig):Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            dialog.InitialDirectory=Directory.Exists(start)?start:Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            if(dialog.ShowDialog(this)==DialogResult.OK){
                string file=dialog.FileName;
                if(id==""){
                    if(Util.Same(Path.GetFileName(file),Target.AppKey))id="rdna";
                    else if(LarpMoreBetter.RootOf(file)!=null)id=LarpMoreBetter.Id;
                    else if(Launchers.Matches("revictory",file)&&file.IndexOf("revictory",StringComparison.OrdinalIgnoreCase)>=0)id="revictory";
                    else if(Launchers.Matches("vodka",file))id="vodka";
                    else id=Launchers.CnfEdition(file)??"";
                    if(id!="")finder=new Launchers(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                                  Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));
                }
                SelectPath(file,id,finder);
            }else if(selected!=null)Detect();
        }
    }
    void Progress(string message) {
        BeginInvoke((Action)delegate{if(busy)Status("EN COURS",message,muted);});
    }
    // Keep Yes / No in the selected language even when Windows uses another one.
    bool Confirm(string title,string body,bool undo) {
        using(var prompt=new Form()){
            prompt.Text=T(title);prompt.Font=Font;prompt.BackColor=bg;prompt.ForeColor=ink;
            prompt.FormBorderStyle=FormBorderStyle.FixedDialog;prompt.ShowInTaskbar=false;
            prompt.MinimizeBox=false;prompt.MaximizeBox=false;prompt.ShowIcon=false;
            prompt.StartPosition=FormStartPosition.CenterParent;prompt.AutoScaleMode=AutoScaleMode.None;
            var content=new Label{UseMnemonic=false,MaximumSize=new Size(500,0),AutoSize=true,Text=body,
                ForeColor=ink,BackColor=bg,Location=new Point(20,18),Font=Font};
            prompt.Controls.Add(content);
            int y=content.GetPreferredSize(new Size(500,0)).Height+42;
            prompt.ClientSize=new Size(540,y+56);
            var yes=ActionButton(prompt,T("Oui"),300,y,105,36,!undo);
            var no=ActionButton(prompt,T("Non"),415,y,105,36,undo);
            yes.DialogResult=DialogResult.Yes;no.DialogResult=DialogResult.No;
            prompt.CancelButton=no;prompt.AcceptButton=undo?no:yes;
            prompt.ActiveControl=undo?no:yes;
            captions.Remove(yes);captions.Remove(no);
            return prompt.ShowDialog(this)==DialogResult.Yes;
        }
    }
    async void Run(int action) {
        if(busy||selected==null)return;
        try {
            Target current=new Target(config,store);
            if(!Util.Same(current.Dir,selected.Dir)||!Util.Same(current.Settings,selected.Settings)){
                Detect();Status("PROFIL MODIFIÉ","Le dossier actif a changé. Vérifiez le chemin affiché et choisissez de nouveau votre action.",copper);return;
            }
            if(action==2 && !Confirm("Restaurer le profil",T("Revenir à la configuration précédant la dernière installation ?\n\nLes fichiers ajoutés seront retirés et les fichiers remplacés seront restaurés. Les copies de secours seront conservées."),true))return;
            if(action==0){
                if(current.Manual&&(!manualReady||!consent.Checked))throw new IOException(ManualGame.Confirm);
                string text=current.Manual?
                    T("Installer OptiScaler et MFG Unlocker pour ce jeu uniquement ?")+ "\n\n"+current.Config+"\n\n"+
                    T("Ce mode expérimental ajoute les modules à côté du jeu. Il conserve les réglages du lanceur et du jeu. Une copie de secours permettra de restaurer les fichiers. Le ×6 dépend du jeu et du pilote."):
                    T("Installer les modules tiers OptiScaler et MFG Unlocker dans ce dossier ?\n\n")+current.Dir+
                  T("\n\nLe profil règle l’image sur FSR Ultra qualité et utilise FSR ×2 pour alimenter XeFG ×4. Le module MFG de Vodka sera désactivé s’il est actif.")+
                  (pause.Checked?T(" La pause automatique à grande vitesse sera désactivée."):"")+
                  T("\n\nUne copie de secours sera créée avant les changements. L’outil ne lancera pas le jeu.");
                if(!Confirm("Confirmer l’installation",text,current.Manual))return;
            }
            if(action==3 || action==4) {
                var fix=new ShaderFix(current);
                string body=action==3?
                    T("Générer le shader AMD dans ce dossier à partir du cache local ?\n\nCe test cible un seul calcul. Il ne corrige pas la saturation de la mémoire vidéo en natif. Aucun réglage XeFG ne sera modifié."):
                    T("Sauvegarder et retirer ce shader ? Seul le fichier à l’empreinte vérifiée sera retiré, même si vous l’avez installé manuellement.");
                if(!Confirm("Shader AMD · 39f0",body+"\n\n"+fix.FileName,true))return;
                Buttons(true);
                Status("EN COURS",action==3?"Génération locale et vérification du shader…":"Sauvegarde du shader…",muted);
                string outcome=await Task.Run(()=>action==3?fix.Apply():fix.Remove());
                Status("Shader AMD · 39f0",outcome,mint);
                return;
            }
            Buttons(true);Status("EN COURS","Préparation…",muted);
            bool continuous=!current.Manual && pause.Checked,confirmed=consent.Checked;
            var engine=new Engine(current,Progress);
            string result=await Task.Run(()=>action==0?engine.Install(continuous,AppDomain.CurrentDomain.BaseDirectory,confirmed):action==1?engine.Verify():engine.Restore());
            bool ok=action!=1 || result.Contains("×4 détecté") || result==ManualGame.Verified;
            Status(action==0?"INSTALLATION":action==2?"RESTAURATION":ok?"VÉRIFICATION":"À VÉRIFIER",result,ok?mint:copper);
        }catch(Exception ex) {
            string message=ex.Message;
            if(ex is System.Net.WebException)message="Téléchargement impossible. Vérifiez Internet ou utilisez les archives locales indiquées dans le guide.\n"+message;
            if(ex is PathTooLongException)message="Chemin trop long pour Windows. Choisissez un dossier RDNA plus court depuis le lanceur et réessayez.";
            Status("OPÉRATION INTERROMPUE",message,copper);
            MessageBox.Show(this,T(message),T("XeFG ×4 / ×6 Multi-Launcher"),MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }finally{
            try{Buttons(false);}catch{restore.Enabled=false;}
        }
    }
}
internal static class Programme {
    [STAThread] public static void Main(){
        Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        string data=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"VodkaRDNA-X4");
        var language=new Language(data);
        bool first;
        using(var guard=new Mutex(true,@"Local\ProfilRadeon-RDNA-X4-Setup-10",out first)) {
            if(!first){MessageBox.Show(language.T("Le programme est déjà ouvert."),language.T("XeFG ×4 / ×6 Multi-Launcher"));return;}
            try{
                Application.Run(new Fenetre(Target.DefaultConfig,Path.Combine(data,"Sauvegardes"),language));
            } catch(Exception ex){MessageBox.Show(language.T(ex.Message),language.T("XeFG ×4 / ×6 Multi-Launcher"),MessageBoxButtons.OK,MessageBoxIcon.Error);}
        }
    }
}
}
