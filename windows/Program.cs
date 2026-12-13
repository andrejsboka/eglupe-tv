// EglupeNet TV Windows prototype. MIT. .NET Framework 4.8, x64.
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;
using System.Windows.Forms;
using System.Drawing;
using System.ComponentModel;
using System.Web;
using Microsoft.Win32;

static class Program {
    internal const string Account = "TV", TaskName = "EglupeNet TV";
    internal static readonly string Dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "EglupeNet TV");
    internal static readonly string Exe = Path.Combine(Dir, "EglupeNet-TV-Setup.exe");
    static readonly string SidFile = Path.Combine(Dir,"account.sid");
    static readonly string OwnerFile = Path.Combine(Dir,"autologon.owned");
    internal static readonly string UrlFile = Path.Combine(Dir,"jellyfin.url");
    static readonly string Winlogon = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon";
    internal static string Edge {
        get {
            foreach(var root in new[]{Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles)}) {
                string p=Path.Combine(root,@"Microsoft\Edge\Application\msedge.exe");
                if(File.Exists(p)) return p;
            }
            throw new InvalidOperationException("Microsoft Edge is not installed. Install the supported browser first.");
        }
    }
    [STAThread] static void Main(string[] args) {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        try {
            if(args.Length>0 && args[0]=="/tv") {
                if(!File.Exists(SidFile) || WindowsIdentity.GetCurrent().User.Value!=File.ReadAllText(SidFile).Trim())
                    throw new InvalidOperationException("TV mode is reserved for the installed TV account.");
                bool fresh; using(var mutex=new Mutex(true,@"Local\EglupeNetTVController",out fresh)) {
                    if(fresh) using(var controller=new Controller()) Application.Run(controller);
                }
                return;
            }
            if(!new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator)) {
                Process.Start(new ProcessStartInfo(Assembly.GetExecutingAssembly().Location,"/setup"){UseShellExecute=true,Verb="runas"});
                return;
            }
            Application.Run(new Setup());
        } catch(Exception e) { MessageBox.Show(e.Message,"EglupeNet TV",MessageBoxButtons.OK,MessageBoxIcon.Error); }
    }
    static string AccountSid() {
        try { return new NTAccount(Environment.MachineName,Account).Translate(typeof(SecurityIdentifier)).Value; }
        catch(IdentityNotMappedException) { return null; }
    }
    static bool OwnedAccount(string sid) { return sid!=null && File.Exists(SidFile) && File.ReadAllText(SidFile).Trim()==sid; }
    static RegistryKey LoginKey() { return Registry.LocalMachine.OpenSubKey(Winlogon,true); }
    static void Check(uint code,string action) { if(code!=0) throw new Win32Exception((int)code,action+" failed (Windows error "+code+")."); }
    static void RunTaskTool(string args) {
        using(var p=Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"schtasks.exe"),args) {
            UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true
        })) {
            var output=p.StandardOutput.ReadToEnd(); var error=p.StandardError.ReadToEnd(); p.WaitForExit();
            if(p.ExitCode!=0) throw new InvalidOperationException("Task Scheduler: "+output+" "+error);
        }
    }
    static bool TaskExists() {
        using(var p=Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"schtasks.exe"),"/Query /TN \""+TaskName+"\"") {
            UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true
        })) { p.StandardOutput.ReadToEnd();p.StandardError.ReadToEnd();p.WaitForExit();return p.ExitCode==0; }
    }
    static void RegisterTask(string sid) {
        string xml="<?xml version=\"1.0\" encoding=\"UTF-16\"?><Task version=\"1.2\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\">"+
          "<RegistrationInfo><Description>EglupeNet TV starts only in the dedicated TV account.</Description></RegistrationInfo>"+
          "<Triggers><LogonTrigger><Enabled>true</Enabled><UserId>"+sid+"</UserId></LogonTrigger></Triggers>"+
          "<Principals><Principal id=\"TV\"><UserId>"+sid+"</UserId><LogonType>InteractiveToken</LogonType><RunLevel>LeastPrivilege</RunLevel></Principal></Principals>"+
          "<Settings><MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy><DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries><StopIfGoingOnBatteries>false</StopIfGoingOnBatteries><AllowHardTerminate>true</AllowHardTerminate><StartWhenAvailable>true</StartWhenAvailable><Enabled>true</Enabled><ExecutionTimeLimit>PT0S</ExecutionTimeLimit></Settings>"+
          "<Actions Context=\"TV\"><Exec><Command>"+System.Security.SecurityElement.Escape(Exe)+"</Command><Arguments>/tv</Arguments><WorkingDirectory>"+System.Security.SecurityElement.Escape(Dir)+"</WorkingDirectory></Exec></Actions></Task>";
        string file=Path.Combine(Dir,"task.xml");File.WriteAllText(file,xml,Encoding.Unicode);
        RunTaskTool("/Create /TN \""+TaskName+"\" /XML \""+file+"\" /F");
    }
    static void WriteResource(string name,string path) {
        using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(name)) {
            if(s==null) throw new InvalidOperationException("Missing installer resource: "+name);
            using(var f=File.Create(path)) s.CopyTo(f);
        }
    }
    static void Configure(string url,string password,bool auto) {
        var edge=Edge; // preflight
        IntPtr joinName; int joinStatus;
        Check(NetGetJoinInformation(null,out joinName,out joinStatus),"Inspect Windows domain membership");
        if(joinName!=IntPtr.Zero) NetApiBufferFree(joinName);
        if(joinStatus==3) throw new InvalidOperationException("This preview is only for personally administered non-domain PCs.");
        if(!Environment.Is64BitOperatingSystem)
            throw new InvalidOperationException("Windows 10/11 x64 required.");
        if(!String.IsNullOrEmpty(url)) {
            Uri u;
            if(!Uri.TryCreate(url,UriKind.Absolute,out u) || (u.Scheme!="http" && u.Scheme!="https") || !String.IsNullOrEmpty(u.UserInfo))
                throw new InvalidOperationException("Jellyfin must be an HTTP(S) URL without embedded credentials.");
            url=u.AbsoluteUri;
        }
        if(password.Length<12 || password.Length>127) throw new InvalidOperationException("Use a unique TV account password of 12 to 127 characters.");
        string sid=AccountSid(); bool own=OwnedAccount(sid), created=false;
        if(sid!=null && !own) throw new InvalidOperationException("A TV account already exists and is not owned by this installer. No changes were made.");
        if(!own && (Directory.Exists(Dir) || TaskExists())) throw new InvalidOperationException("An installation directory or scheduled task already exists. Inspect it before continuing.");
        using(var k=LoginKey()) {
            if(auto && (Convert.ToString(k.GetValue("ForceAutoLogon"))=="1" || k.GetValue("DefaultPassword")!=null || (Convert.ToString(k.GetValue("AutoAdminLogon"))=="1" && (!File.Exists(OwnerFile) || !String.Equals(Convert.ToString(k.GetValue("DefaultUserName")),Account,StringComparison.OrdinalIgnoreCase))) || (!File.Exists(OwnerFile) && Secret.Exists())))
                throw new InvalidOperationException("Existing automatic logon credentials detected. Disable the previous configuration first.");
        }
        if(own) {
            IntPtr token;
            if(!LogonUser(Account,Environment.MachineName,password,2,0,out token))
                throw new InvalidOperationException("The existing TV password is incorrect, or interactive logon is restricted.");
            CloseHandle(token);
            // Do not configure automatic logon if an administrator has elevated TV.
            if(IsAdminAccount(sid)) throw new InvalidOperationException("TV is a member of Administrators. Remove that membership before enabling TV mode.");
        }
        try {
            if(!own) {
                var info=new USER_INFO_1 {name=Account,password=password,priv=1,flags=0x10201,comment="Dedicated EglupeNet TV standard user"};
                uint err; Check(NetUserAdd(null,1,ref info,out err),"Create local TV account");
                created=true; sid=AccountSid();
                if(sid==null) throw new InvalidOperationException("Cannot resolve the new TV account.");
                string group=new SecurityIdentifier("S-1-5-32-545").Translate(typeof(NTAccount)).Value.Split('\\').Last();
                var member=new LOCALGROUP_MEMBERS_INFO_3 {name=Environment.MachineName+"\\"+Account};
                uint rc=NetLocalGroupAddMembers(null,group,3,ref member,1);
                if(rc!=1378) Check(rc,"Add TV to local Users");
            }
            Directory.CreateDirectory(Dir);
            string self=Assembly.GetExecutingAssembly().Location;
            if(!String.Equals(self,Exe,StringComparison.OrdinalIgnoreCase)) File.Copy(self,Exe,true);
            File.WriteAllText(SidFile,sid);
            File.WriteAllText(UrlFile,url,new UTF8Encoding(false));
            string menu=Path.Combine(Dir,"menu");Directory.CreateDirectory(menu);
            foreach(string name in new[]{"index.html","style.css","menu.js"}) WriteResource(name,Path.Combine(menu,name));
            File.WriteAllText(Path.Combine(menu,"config.js"),"window.EGLUPE_TV = { jellyfin: \""+HttpUtility.JavaScriptStringEncode(url)+"\" };",new UTF8Encoding(false));
            RegisterTask(sid);
            if(auto) {
                // Marker is written before changing the machine's logon configuration, so recovery is possible.
                File.WriteAllText(OwnerFile,sid);
                using(var k=LoginKey()) {
                    k.SetValue("AutoAdminLogon","0",RegistryValueKind.String);
                    Secret.Set(password);
                    k.SetValue("DefaultUserName",Account,RegistryValueKind.String);
                    k.SetValue("DefaultDomainName",Environment.MachineName,RegistryValueKind.String);
                    k.DeleteValue("AutoLogonCount",false);
                    k.SetValue("AutoAdminLogon","1",RegistryValueKind.String);
                }
            } else if(File.Exists(OwnerFile)) DisableAuto();
        } catch {
            if(File.Exists(OwnerFile)) { try { DisableAuto(); } catch {} }
            if(created) {
                try { if(TaskExists()) RunTaskTool("/Delete /TN \""+TaskName+"\" /F"); } catch {}
                try { NetUserDel(null,Account); } catch {}
                // Keep installation files if rollback is incomplete, so an administrator can inspect them.
            }
            throw;
        }
    }
    static bool IsAdminAccount(string sid) {
        string admin=new SecurityIdentifier("S-1-5-32-544").Translate(typeof(NTAccount)).Value.Split('\\').Last();
        IntPtr buf; uint read,total; IntPtr resume=IntPtr.Zero;
        uint rc=NetLocalGroupGetMembers(null,admin,0,out buf,0xffffffff,out read,out total,ref resume);
        try {
            Check(rc,"Inspect local Administrators");
            for(int i=0;i<read;i++) {
                IntPtr p=Marshal.ReadIntPtr(buf,i*IntPtr.Size);
                if(p!=IntPtr.Zero && new SecurityIdentifier(p).Value==sid) return true;
            }
            return false;
        } finally { if(buf!=IntPtr.Zero) NetApiBufferFree(buf); }
    }
    static void DisableAuto() {
        if(!File.Exists(OwnerFile)) return;
        using(var k=LoginKey()) {
            // Refuse to remove someone else's newly configured automatic logon.
            if(Convert.ToString(k.GetValue("AutoAdminLogon"))=="1" &&
               !String.Equals(Convert.ToString(k.GetValue("DefaultUserName")),Account,StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Automatic logon now points to another user. Inspect it manually before removing the TV secret.");
            k.SetValue("AutoAdminLogon","0",RegistryValueKind.String);
            Secret.Set(null);
        }
        File.Delete(OwnerFile);
    }
    static void Disable() {
        if(!OwnedAccount(AccountSid())) throw new InvalidOperationException("No matching TV installation was found.");
        DisableAuto();
        if(TaskExists()) RunTaskTool("/Delete /TN \""+TaskName+"\" /F");
    }
    sealed class Setup : Form {
        TextBox url=new TextBox(), password=new TextBox();
        CheckBox auto=new CheckBox();
        public Setup() {
            Text="EglupeNet TV - Windows preview 0.1.0";ClientSize=new Size(650,390);StartPosition=FormStartPosition.CenterScreen;
            FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;
            var header=new Label {Text="EglupeNet TV | Setup",Font=new Font("Segoe UI",18,FontStyle.Bold),Location=new Point(20,15),AutoSize=true};
            var note=new Label {Text="Creates a standard local TV account and starts Edge on that account only.\r\nYour existing administrator and Windows desktop are preserved.",Location=new Point(22,58),Size=new Size(610,48)};
            var l1=new Label {Text="Jellyfin server URL (optional)",Location=new Point(22,115),AutoSize=true};
            url.SetBounds(22,136,600,26);if(File.Exists(UrlFile)) url.Text=File.ReadAllText(UrlFile);
            var l2=new Label {Text="TV Windows password (new or existing; at least 12 characters)",Location=new Point(22,174),AutoSize=true};
            password.SetBounds(22,195,600,26);password.UseSystemPasswordChar=true;
            auto.Text="Automatically sign in as TV at startup (physical access grants access to TV)";auto.SetBounds(22,232,610,35);auto.Checked=true;
            var warning=new Label {Text="Automatic sign-in stores the password as an LSA secret. Administrators can recover it.\r\nUse a unique password. Hold Shift during logoff/restart to bypass automatic sign-in.",Location=new Point(22,270),Size=new Size(610,48)};
            var install=new Button {Text="Install / update",Location=new Point(22,335),Size=new Size(160,34)};
            var disable=new Button {Text="Disable TV startup",Location=new Point(195,335),Size=new Size(180,34)};
            var close=new Button {Text="Close",Location=new Point(510,335),Size=new Size(110,34)};
            install.Click+=(s,e)=>{try {
                if(auto.Checked && MessageBox.Show("Enable automatic sign-in to the standard TV account? Anyone at this computer may access its streaming sessions.","Confirm automatic sign-in",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes) return;
                Configure(url.Text.Trim(),password.Text,auto.Checked);password.Clear();
                MessageBox.Show("Setup complete. Restart or sign in as TV. Sign into streaming services manually once. Use Ctrl+Alt+F12 to leave TV mode.","EglupeNet TV");
            } catch(Exception ex){password.Clear();MessageBox.Show(ex.Message,"Setup failed",MessageBoxButtons.OK,MessageBoxIcon.Error);} };
            disable.Click+=(s,e)=>{try {Disable();MessageBox.Show("TV automatic logon and scheduled startup disabled. Sign out of TV. Account and browser profile are preserved.");}catch(Exception ex){MessageBox.Show(ex.Message,"Could not disable");}};
            close.Click+=(s,e)=>Close();
            Controls.AddRange(new Control[]{header,note,l1,url,l2,password,auto,warning,install,disable,close});AcceptButton=install;
        }
    }
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct USER_INFO_1 {
        public string name,password;public uint passwordAge,priv;public string homeDir,comment;public uint flags;public string scriptPath;
    }
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)] struct LOCALGROUP_MEMBERS_INFO_3 {public string name;}
    [DllImport("netapi32.dll",CharSet=CharSet.Unicode)] static extern uint NetUserAdd(string server,uint level,ref USER_INFO_1 info,out uint parmError);
    [DllImport("netapi32.dll",CharSet=CharSet.Unicode)] static extern uint NetUserDel(string server,string name);
    [DllImport("netapi32.dll",CharSet=CharSet.Unicode)] static extern uint NetLocalGroupAddMembers(string server,string group,uint level,ref LOCALGROUP_MEMBERS_INFO_3 info,uint count);
    [DllImport("netapi32.dll",CharSet=CharSet.Unicode)] static extern uint NetLocalGroupGetMembers(string server,string group,uint level,out IntPtr buf,uint max,out uint read,out uint total,ref IntPtr resume);
    [DllImport("netapi32.dll",CharSet=CharSet.Unicode)] static extern uint NetGetJoinInformation(string server,out IntPtr name,out int status);
    [DllImport("netapi32.dll")] static extern uint NetApiBufferFree(IntPtr buf);
    [DllImport("advapi32.dll",CharSet=CharSet.Unicode,SetLastError=true)] static extern bool LogonUser(string user,string domain,string password,int type,int provider,out IntPtr token);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr handle);
    static class Secret {
        [StructLayout(LayoutKind.Sequential)] struct US {public ushort Length,MaximumLength;public IntPtr Buffer;}
        [StructLayout(LayoutKind.Sequential)] struct OA {public int Length;public IntPtr RootDirectory,ObjectName;public uint Attributes;public IntPtr SecurityDescriptor,SecurityQualityOfService;}
        [DllImport("advapi32.dll")] static extern uint LsaOpenPolicy(IntPtr system,ref OA attrs,uint access,out IntPtr handle);
        [DllImport("advapi32.dll")] static extern uint LsaStorePrivateData(IntPtr handle,ref US key,IntPtr data);
        [DllImport("advapi32.dll")] static extern uint LsaRetrievePrivateData(IntPtr handle,ref US key,out IntPtr data);
        [DllImport("advapi32.dll")] static extern uint LsaNtStatusToWinError(uint status);
        [DllImport("advapi32.dll")] static extern uint LsaClose(IntPtr handle);
        [DllImport("advapi32.dll")] static extern uint LsaFreeMemory(IntPtr buffer);
        static US Str(string s) {return new US{Length=(ushort)(s.Length*2),MaximumLength=(ushort)((s.Length+1)*2),Buffer=Marshal.StringToHGlobalUni(s)};}
        static IntPtr Open(uint access) {var a=new OA{Length=Marshal.SizeOf(typeof(OA))};IntPtr h;Check(LsaNtStatusToWinError(LsaOpenPolicy(IntPtr.Zero,ref a,access,out h)),"Open LSA");return h;}
        public static bool Exists() {
            IntPtr h=Open(4),data=IntPtr.Zero;var key=Str("DefaultPassword");
            try {uint rc=LsaNtStatusToWinError(LsaRetrievePrivateData(h,ref key,out data));if(rc==2) return false;Check(rc,"Check automatic logon secret");return true;}
            finally {if(data!=IntPtr.Zero)LsaFreeMemory(data);Marshal.FreeHGlobal(key.Buffer);LsaClose(h);}
        }
        public static void Set(string value) {
            IntPtr h=Open(0x20),ptr=IntPtr.Zero;var key=Str("DefaultPassword");US data=new US();
            try {
                if(value!=null) {data=Str(value);ptr=Marshal.AllocHGlobal(Marshal.SizeOf(typeof(US)));Marshal.StructureToPtr(data,ptr,false);}
                uint rc=LsaNtStatusToWinError(LsaStorePrivateData(h,ref key,ptr));if(value!=null || rc!=2)Check(rc,"Store automatic logon secret");
            } finally {if(data.Buffer!=IntPtr.Zero)Marshal.ZeroFreeGlobalAllocUnicode(data.Buffer);if(ptr!=IntPtr.Zero)Marshal.FreeHGlobal(ptr);Marshal.FreeHGlobal(key.Buffer);LsaClose(h);}
        }
    }
}
sealed class Controller : ApplicationContext {
    Hotkeys keys; NotifyIcon tray; System.Windows.Forms.Timer startup;
    readonly string home=new Uri(Path.Combine(Program.Dir,@"menu\index.html")).AbsoluteUri;
    public Controller() {
        tray=new NotifyIcon{Icon=SystemIcons.Application,Text="EglupeNet TV",Visible=true};
        var menu=new ContextMenuStrip();
        menu.Items.Add("Home (F4)",null,(s,e)=>Go(home));
        menu.Items.Add("Exit TV mode (Ctrl+Alt+F12)",null,(s,e)=>Leave());
        tray.ContextMenuStrip=menu;
        keys=new Hotkeys(this);
        startup=new System.Windows.Forms.Timer{Interval=800};
        startup.Tick+=(s,e)=>{startup.Stop();Go(home);};startup.Start();
    }
    internal void OnKey(int id) {
        if(id==5){Leave();return;}
        string url=id==1?home:id==2?"https://www.netflix.com/":id==3?"https://www.youtube.com/":File.ReadAllText(Program.UrlFile).Trim();
        if(url.Length==0){Notify("Jellyfin is not configured. Ask your helper to run Setup.");return;}
        Go(url);
    }
    internal void Notify(string msg) {tray.ShowBalloonTip(5000,"EglupeNet TV",msg,ToolTipIcon.Warning);}
    static IntPtr EdgeWindow() {
        var session=Process.GetCurrentProcess().SessionId;var current=GetForegroundWindow();
        var windows=Process.GetProcessesByName("msedge").Where(p=>p.SessionId==session).Select(p=>p.MainWindowHandle).Where(h=>h!=IntPtr.Zero).ToArray();
        return windows.Contains(current)?current:windows.FirstOrDefault();
    }
    static bool Full(IntPtr w) {
        RECT r; if(!GetWindowRect(w,out r))return false;
        var b=Screen.FromHandle(w).Bounds;
        return Math.Abs(r.Left-b.Left)<=2 && Math.Abs(r.Top-b.Top)<=2 && Math.Abs(r.Right-b.Right)<=2 && Math.Abs(r.Bottom-b.Bottom)<=2;
    }
    static void Key(string s,int delay=250) {SendKeys.SendWait(s);Thread.Sleep(delay);}
    static bool Focus(IntPtr w) {
        if(IsIconic(w))ShowWindow(w,9);
        SetForegroundWindow(w);Thread.Sleep(200);
        return GetForegroundWindow()==w;
    }
    void Go(string url) {
        try {
            IntPtr w=EdgeWindow();
            if(w==IntPtr.Zero) {
                Process.Start(new ProcessStartInfo(Program.Edge,"--no-first-run --new-window \""+url+"\""){UseShellExecute=false});
                for(int i=0;i<40 && w==IntPtr.Zero;i++){Thread.Sleep(250);w=EdgeWindow();}
            }
            if(w==IntPtr.Zero || !Focus(w)){Notify("Edge did not become active. Open Edge or press F4 again.");return;}
            Key("{ESC}");
            if(Full(w))Key("{F11}",450);
            if(GetForegroundWindow()!=w){Notify("Edge lost focus. Try again.");return;}
            var screen=Screen.AllScreens.FirstOrDefault(s=>!s.Primary)??Screen.PrimaryScreen;
            if(!Screen.FromHandle(w).DeviceName.Equals(screen.DeviceName,StringComparison.OrdinalIgnoreCase)) {
                ShowWindow(w,9);var b=screen.WorkingArea;SetWindowPos(w,IntPtr.Zero,b.X+20,b.Y+20,Math.Max(400,b.Width-40),Math.Max(300,b.Height-40),0x0044);
            }
            Key("^l");
            if(GetForegroundWindow()!=w){Notify("Edge lost focus. Try again.");return;}
            Clipboard.SetText(url);Key("^v");Key("{ENTER}",500);
            if(GetForegroundWindow()==w && !Full(w))Key("{F11}");
        } catch(Exception ex){Notify(ex.Message);}
    }
    void Leave() {var w=EdgeWindow();if(w!=IntPtr.Zero && Focus(w)){Key("{ESC}");if(Full(w))Key("{F11}");}ExitThread();}
    protected override void Dispose(bool disposing) {if(disposing){if(startup!=null)startup.Dispose();if(keys!=null)keys.Dispose();if(tray!=null){tray.Visible=false;tray.Dispose();}}base.Dispose(disposing);}
    sealed class Hotkeys : NativeWindow,IDisposable {
        Controller owner;
        public Hotkeys(Controller c) {
            owner=c;CreateHandle(new CreateParams());
            try {
                for(int i=1;i<=4;i++)if(!RegisterHotKey(Handle,i,0x4000,(uint)(0x72+i)))throw new InvalidOperationException("F"+(i+3)+" is already registered by another application.");
                if(!RegisterHotKey(Handle,5,0x4003,0x7B))throw new InvalidOperationException("Ctrl+Alt+F12 is already registered.");
            } catch{Dispose();throw;}
        }
        protected override void WndProc(ref Message m){if(m.Msg==0x312){try{owner.OnKey(m.WParam.ToInt32());}catch(Exception e){owner.Notify(e.Message);}}base.WndProc(ref m);}
        public void Dispose(){for(int i=1;i<=5;i++)UnregisterHotKey(Handle,i);DestroyHandle();}
    }
    [StructLayout(LayoutKind.Sequential)] struct RECT {public int Left,Top,Right,Bottom;}
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h,int id,uint mod,uint key);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h,int id);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h,int cmd);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h,out RECT r);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int cx,int cy,uint flags);
}
