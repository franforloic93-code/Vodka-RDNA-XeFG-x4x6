using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.Threading.Tasks;
namespace ProfilRadeon {
internal sealed class Fenetre:Form {
    readonly Language lang;
    readonly string data,store;
    string config;
    bool busy;
    readonly Color bg=Color.FromArgb(16,21,30),panel=Color.FromArgb(28,36,49),ink=Color.FromArgb(242,246,251),
        muted=Color.FromArgb(186,201,218),mint=Color.FromArgb(108,235,195),amber=Color.FromArgb(255,199,124);
    readonly TextBox path=new TextBox(),report=new TextBox();
    readonly Button browse=new Button(),install=new Button(),restore=new Button(),check=new Button(),language=new Button();
    readonly RadioButton six=new RadioButton(),four=new RadioButton();
    readonly CheckBox agree=new CheckBox();
    readonly Label caption=new Label(),mode=new Label(),note=new Label(),status=new Label();
    string T(string fr,string en){return lang.English?en:fr;}
    void Add(Control c,int x,int y,int w,int h,float size,Color color,bool bold=false){
        c.Bounds=new Rectangle(x,y,w,h);c.ForeColor=color;c.BackColor=bg;
        c.Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular);
        Controls.Add(c);
    }
    void Btn(Button b,int x,int y,int w,bool primary=false){
        Add(b,x,y,w,42,10,primary?bg:ink,true);b.BackColor=primary?mint:panel;
        b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.Cursor=Cursors.Hand;
    }
    public Fenetre(string cfg,string root) {
        data=root;store=Path.Combine(data,"Sauvegardes");lang=new Language(data);config=cfg;
        AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
        ClientSize=new Size(654,582);BackColor=bg;FormBorderStyle=FormBorderStyle.FixedSingle;
        StartPosition=FormStartPosition.CenterScreen;MaximizeBox=false;AutoScroll=true;
        Text="XeFG • VODKA RDNA   |   1.3.0-preview.8";
        Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        Add(new Label{Text="VODKA RDNA"},26,18,420,48,23,ink,true);
        Add(new Label{Text="1.5.0-pre.2    /    Radeon RDNA 3    /    12 GB+"},29,68,580,26,10,mint,true);
        Btn(language,548,24,76);language.Click+=(s,e)=>{lang.Choose(!lang.English);RefreshLabels();};
        Add(caption,29,111,580,25,10,muted,true);
        Add(path,30,142,454,34,10,ink);path.ReadOnly=true;path.BackColor=panel;path.BorderStyle=BorderStyle.FixedSingle;
        Btn(browse,495,134,129);browse.Click+=(s,e)=>Browse();
        Add(mode,29,199,595,26,11,ink,true);
        Add(six,30,231,345,33,11,mint,true);Add(four,390,231,218,33,11,ink,true);six.Checked=true;
        Add(note,29,270,599,48,10,muted);
        Add(agree,30,318,594,44,10,ink);agree.CheckedChanged+=(s,e)=>EnableActions();
        Btn(install,30,371,242,true);Btn(check,282,371,161);Btn(restore,453,371,171);
        install.Click+=(s,e)=>RunAction(0);check.Click+=(s,e)=>RunAction(1);restore.Click+=(s,e)=>RunAction(2);
        Add(status,29,438,590,25,10,muted,true);
        Add(report,30,468,594,92,10,ink);report.Multiline=true;report.ReadOnly=true;report.BackColor=panel;
        report.ScrollBars=ScrollBars.Vertical;report.BorderStyle=BorderStyle.None;
        FormClosing+=(s,e)=>{if(busy)e.Cancel=true;};
        RefreshLabels();
    }
    void RefreshLabels(){
        language.Text=T("EN","FR");caption.Text=T("CONFIGURATION DU LANCEUR","LAUNCHER CONFIGURATION");
        browse.Text=T("Parcourir","Browse");mode.Text=T("FSR 4 natif  /  FSR FG ×2  →  OptiScaler","Native FSR 4  /  FSR FG ×2  →  OptiScaler");
        six.Text=T("XeFG ×6   ·   expérimental","XeFG ×6   ·   experimental");four.Text=T("XeFG ×4","XeFG ×4");
        note.Text=T("Les 182 shaders 0.8.1 sont vérifiés et verrouillés. Le budget VRAM et les autres options graphiques sont conservés.","All 182 shaders from 0.8.1 are verified and pinned. Your VRAM budget and other graphics options are preserved.");
        agree.Text=T("Je joue en solo hors ligne, sans anti-triche, et j’ai fermé VODKA et son lanceur.","I play offline in single-player without anti-cheat and have closed VODKA and its launcher.");
        install.Text=T("Appliquer le profil","Apply profile");check.Text=T("Vérifier","Verify");restore.Text=T("Restaurer","Restore");
        status.Text=T("DIAGNOSTIC","DIAGNOSTICS");ShowTarget();
    }
    void ShowTarget(){
        path.Text=config;path.SelectionStart=path.TextLength;path.ScrollToCaret();EnableActions();
        try{
            var t=new Target(config,store);
            Write(t.Dir+"\r\n"+T("Vérifiez le chemin avant installation. Une sauvegarde sera créée pour chaque modification.","Check the path before installing. Each change will be backed up."),mint);
        }catch(Exception e){Write(lang.T(e.Message),amber);}
    }
    void Browse(){
        using(var d=new OpenFileDialog{Filter="VODKA RDNA|launcher-config.json",CheckFileExists=true}){
            if(d.ShowDialog(this)!=DialogResult.OK)return;
            config=d.FileName;agree.Checked=false;ShowTarget();
        }
    }
    void EnableActions(){
        language.Enabled=browse.Enabled=check.Enabled=six.Enabled=four.Enabled=agree.Enabled=!busy;
        install.Enabled=!busy&&agree.Checked;restore.Enabled=false;
        if(!busy)try{restore.Enabled=new Engine(new Target(config,store),null).Last()!=null;}catch{}
    }
    void Write(string text,Color color){
        report.ForeColor=color;report.Text=text.Replace("\r\n","\n").Replace("\n","\r\n");
    }
    void Progress(string s){BeginInvoke(new Action(()=>Write(lang.T(s),muted)));}
    async void RunAction(int action){
        if(busy)return;
        try{
            int m=six.Checked?6:4;
            var t=new Target(config,store);
            var engine=new Engine(t,Progress);
            if(action!=1){
                t.RequireClosed();
                string msg;
                if(action==0){
                    if(!agree.Checked)return;
                    msg=T("Installer XeFG ×","Install XeFG ×")+m+" ?\n\n"+t.Dir+"\n\n"+
                        T("Téléchargement des composants manquants depuis GitHub. Le profil impose FSR 4 natif, active la garde de rendu et désactive la pause à grande vitesse ainsi que le MFG interne. Le pack 0.8.1 restera fixe jusqu’à restauration. Testé sur RX 7700 XT. Risque de saccades ou de crash.","Missing components will be fetched from GitHub. This sets native FSR 4, enables the rendering guard, disables high-speed pause and built-in MFG, and pins shaders to 0.8.1 until restored. Tested on RX 7700 XT. Stuttering or crashes are possible.");
                }else msg=T("Restaurer la dernière sauvegarde du profil ?","Restore the last profile backup?")+"\n\n"+t.Dir;
                if(MessageBox.Show(this,msg,Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            }
            busy=true;EnableActions();UseWaitCursor=true;
            Write(T("Contrôle des fichiers…","Checking files…"),muted);
            string result=await Task.Run(()=>{
                if(action==2)return engine.Restore();
                Stable.Check(t);
                if(action==1)return engine.Verify();
                Stable.Adapter();
                t.Preflight(true);
                string beside=AppDomain.CurrentDomain.BaseDirectory;
                string pack=Stable.Pack(t,beside,data,Progress);
                return engine.Install(true,beside,pack,m);
            });
            bool ok=action!=1 || result.Contains("×6 détecté")||result.Contains("×4 détecté");
            Write(lang.T(result)+(action==0 && !result.StartsWith("Profil propre")?"\n"+T("Au premier lancement, utilisez « Prepare Shaders » puis vérifiez après une partie.","Use Prepare Shaders once, then verify after playing."):""),ok?mint:amber);
        }catch(Exception e){
            string msg=e is System.Net.WebException?T("Échec du téléchargement. Consultez le guide hors ligne.\n","Download failed. See the offline guide.\n"):"";
            Write(msg+lang.T(e.Message),amber);
        }finally{busy=false;UseWaitCursor=false;EnableActions();}
    }
}
internal static class Programme {
    [STAThread] public static void Main(){
        Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        string data=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"VodkaRDNA-X4");
        bool first;
        using(var guard=new Mutex(true,@"Local\ProfilRadeon-RDNA-X4-Setup-10",out first)) {
            if(!first){MessageBox.Show("Déjà ouvert / Already running");return;}
            try{Application.Run(new Fenetre(Target.DefaultConfig,data));}
            catch(Exception e){MessageBox.Show(e.Message,"XeFG VODKA RDNA",MessageBoxButtons.OK,MessageBoxIcon.Error);}
        }
    }
}
}
