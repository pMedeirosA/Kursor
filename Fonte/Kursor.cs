using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

public class Kursor : Form {
    const string KeyPath = @"Control Panel\Cursors";
    static readonly string[] Roles = "Arrow Help AppStarting Wait Crosshair IBeam NWPen No SizeNS SizeWE SizeNWSE SizeNESW SizeAll UpArrow Hand Pin Person".Split();
    static readonly string[] Themes = {"Kursor Pixel","Pixel Neve","Pixel Grafite","Pixel Aurora","Pixel Matcha","Pixel Sakura"};
    static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength=32000000 };
    static readonly string Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Kursor","v1");
    readonly WebView2 browser = new WebView2();
    [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern IntPtr LoadCursorFromFile(string file);
    [DllImport("user32.dll")] static extern bool DestroyCursor(IntPtr handle);
    [DllImport("user32.dll")] static extern bool SystemParametersInfoW(uint eventId,uint param,IntPtr data,uint flags);
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    public class Request {
        public string op, title;
        public int theme, size;
        public string[] files;
        public string prefs;
    }
    public class Snapshot {
        public string[] paths = new string[18];
        public int[] types = new int[18];
        public int? size, source;
        public string Name { get {return paths[17]??"";} }
    }
    static string FileFor(string name){return Path.Combine(Root,name+".json");}
    static void Write(string name,string contents){
        string path=FileFor(name),temp=path+".tmp";
        File.WriteAllText(temp,contents,new UTF8Encoding(false));
        if(File.Exists(path)) File.Replace(temp,path,null); else File.Move(temp,path);
    }
    static Snapshot Read(RegistryKey k){
        Snapshot snap=new Snapshot();
        for(int i=0;i<18;i++){
            string name=i==17?"":Roles[i];
            snap.paths[i]=k.GetValue(name,null,RegistryValueOptions.DoNotExpandEnvironmentNames) as string;
            if(snap.paths[i]!=null)snap.types[i]=(int)k.GetValueKind(name);
        }
        snap.size=k.GetValue("CursorBaseSize") as int?;
        snap.source=k.GetValue("Scheme Source") as int?;
        return snap;
    }
    static void SetNumber(RegistryKey k,string name,int? value){
        if(value.HasValue)k.SetValue(name,value.Value);else k.DeleteValue(name,false);
    }
    static void Apply(RegistryKey k,Snapshot snap){
        for(int i=0;i<18;i++){
            string name=i==17?"":Roles[i];
            if(snap.paths[i]==null)k.DeleteValue(name,false);
            else k.SetValue(name,snap.paths[i],(RegistryValueKind)snap.types[i]);
        }
        SetNumber(k,"CursorBaseSize",snap.size);
        SetNumber(k,"Scheme Source",snap.source);
        #if !TEST
        if(!SystemParametersInfoW(87,0,IntPtr.Zero,0)) throw new IOException("O Windows não atualizou os ponteiros.");
        #endif
        var check=Read(k);
        for(int i=0;i<18;i++)if(check.paths[i]!=snap.paths[i])throw new IOException("Falha ao verificar os ponteiros.");
    }
    static void Validate(string path){
        if(String.IsNullOrEmpty(path))return;
        IntPtr h=LoadCursorFromFile(Environment.ExpandEnvironmentVariables(path));
        if(h==IntPtr.Zero)throw new IOException("Não foi possível carregar "+Path.GetFileName(path));
        DestroyCursor(h);
    }
    static void Change(RegistryKey k,Request req){
        Snapshot old=Read(k),next;
        bool install=req.op=="apply";
        if(install){
            if(req.size<12||req.size>64||req.theme<0||req.theme>9999||req.files==null||req.files.Length!=17)throw new ArgumentException();
            next=new Snapshot{size=Math.Max(32,req.size),source=1};
            string name=req.theme<Themes.Length?Themes[req.theme]:req.title;
            if(String.IsNullOrWhiteSpace(name)||!System.Text.RegularExpressions.Regex.IsMatch(name,@"\A[\p{L}\p{N} _().-]{1,28}\z"))throw new ArgumentException("Nome inválido.");
            next.paths[17]=name+" "+req.size+" px · Kursor";
            next.types[17]=1;
            string hash;
            using(var sha=System.Security.Cryptography.SHA256.Create())
                hash=BitConverter.ToString(sha.ComputeHash(Encoding.ASCII.GetBytes(String.Join("|",req.files)))).Replace("-","").Substring(0,24);
            string dir=Path.Combine(Root,"themes",hash);
            Directory.CreateDirectory(dir);
            for(int i=0;i<17;i++){
                bool ani=i==2||i==3;
                byte[] b=Convert.FromBase64String(req.files[i]);
                if(b.Length<24||b.Length>512000||(ani?Encoding.ASCII.GetString(b,0,4)!="RIFF":BitConverter.ToUInt32(b,0)!=131072))throw new InvalidDataException();
                string path=Path.Combine(dir,Roles[i]+(ani?".ani":".cur"));
                if(!File.Exists(path)||!Convert.ToBase64String(File.ReadAllBytes(path)).Equals(req.files[i]))File.WriteAllBytes(path,b);
                Validate(path);
                next.types[i]=2;next.paths[i]=path;
            }
        }else{
            next=Json.Deserialize<Snapshot>(File.ReadAllText(FileFor(req.op)));
            for(int i=0;i<17;i++) Validate(next.paths[i]);
        }
        if(!File.Exists(FileFor("original")))Write("original",Json.Serialize(old));
        using(var schemes=k.CreateSubKey("Schemes")){
            object prior=schemes.GetValue(next.Name);
            try{
                if(install)schemes.SetValue(next.Name,string.Join(",",next.paths,0,17));
                Apply(k,next);
                Write("previous",Json.Serialize(old));
            }catch{
                if(install){
                    if(prior==null)schemes.DeleteValue(next.Name,false);
                    else schemes.SetValue(next.Name,prior);
                }
                Apply(k,old);throw;
            }
        }
    }
    static string Saved(string name){
        if(!File.Exists(FileFor(name)))return null;
        return Json.Deserialize<Snapshot>(File.ReadAllText(FileFor(name))).Name;
    }
    static object Run(Request req){
        if(req.op=="prefs"){
            if(req.prefs==null||req.prefs.Length>15000000)throw new ArgumentException();
            Write("studio",req.prefs);return new {op="saved"};
        }
        using(var k=Registry.CurrentUser.OpenSubKey(KeyPath,req.op!="init")){
            if(req.op=="apply"||req.op=="previous"||req.op=="original")Change(k,req);
            return new {op=req.op,active=Read(k).Name.Replace(" · Kursor",""),previous=Saved("previous"),original=Saved("original"),prefs=req.op!="init"?null:File.Exists(FileFor("studio"))?File.ReadAllText(FileFor("studio")):File.Exists(FileFor("prefs"))?File.ReadAllText(FileFor("prefs")):null};
        }
    }
    async void StartApp(object sender,EventArgs args){
        try{
            Directory.CreateDirectory(Root);
            var env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(Root,"WebView4"));
            await browser.EnsureCoreWebView2Async(env);
            var core=browser.CoreWebView2;
            core.Settings.AreDevToolsEnabled=false;
            core.Settings.AreDefaultContextMenusEnabled=false;
            core.Settings.AreHostObjectsAllowed=false;
            core.Settings.IsZoomControlEnabled=false;
            core.NewWindowRequested+=(o,e)=>e.Handled=true;
            core.NavigationStarting+=(o,e)=>{if(e.Uri!="about:blank"&&!e.Uri.StartsWith("data:text/html"))e.Cancel=true;};
            core.WebMessageReceived+=(o,e)=>{
                try{
                    var req=Json.Deserialize<Request>(e.TryGetWebMessageAsString());
                    var result=Run(req);
                    if(result!=null)core.PostWebMessageAsJson(Json.Serialize(result));
                }catch(Exception ex){core.PostWebMessageAsJson(Json.Serialize(new {error=ex.Message}));}
            };
            using(var stream=typeof(Kursor).Assembly.GetManifestResourceStream("ui"))
            using(var reader=new StreamReader(stream))core.NavigateToString(reader.ReadToEnd());
        }catch(Exception ex){MessageBox.Show("Verifique o Microsoft Edge WebView2 Runtime.\n"+ex.Message,"Kursor");Close();}
    }
    Kursor(){
        Text="Kursor · 0.4.0";StartPosition=FormStartPosition.CenterScreen;
        Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        var area=Screen.PrimaryScreen.WorkingArea;
        float dpi;using(var g=CreateGraphics())dpi=g.DpiX/96f;
        ClientSize=new System.Drawing.Size(Math.Min(area.Width-32,(int)(1000*dpi)),Math.Min(area.Height-58,(int)(720*dpi)));
        MinimumSize=new System.Drawing.Size(480,480);
        browser.Dock=DockStyle.Fill;Controls.Add(browser);Shown+=StartApp;
    }
    [STAThread] static void Main(){
        bool first;
        using(var mutex=new System.Threading.Mutex(true,@"Local\Kursor.App.v4",out first)){
            if(!first){MessageBox.Show("O Kursor já está aberto.","Kursor");return;}
            SetProcessDPIAware();Application.EnableVisualStyles();
            Application.Run(new Kursor());
        }
    }
}

