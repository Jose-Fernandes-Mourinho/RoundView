using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Diagnostics;
using System.Windows.Forms;
using System.Threading;

namespace RoundView {
    static class Setup {
        static string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        static string home=Path.Combine(local,"RoundView");
        static string version=FileVersionInfo.GetVersionInfo(Application.ExecutablePath).ProductVersion;
        static string target {get{return Path.Combine(home,"Versions",version,"RoundView.exe");}}
        public static bool Installed {get{return String.Equals(Application.ExecutablePath,target,StringComparison.OrdinalIgnoreCase);}}
        static string FindCli(){
            foreach(var dir in new[]{Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),Environment.GetEnvironmentVariable("ProgramW6432"),Path.Combine(local,"Programs")}){
                if(String.IsNullOrEmpty(dir))continue;
                string file=Path.Combine(dir,"GitHub CLI","gh.exe");
                if(File.Exists(file))return file;
            }
            return null;
        }
        static bool Call(string file,string args,bool visible){
            using(var p=Process.Start(new ProcessStartInfo(file,args){UseShellExecute=visible,CreateNoWindow=!visible,WorkingDirectory=home})){
                p.WaitForExit();return p.ExitCode==0;
            }
        }
        static string Updates(){
            string gh=FindCli();
            if(gh==null){
                string winget=Path.Combine(local,@"Microsoft\WindowsApps\winget.exe");
                if(File.Exists(winget))Call(winget,"install --id GitHub.cli --exact --source winget",true);
                gh=FindCli();
            }
            if(gh==null)throw new Exception("Instala o GitHub CLI em https://cli.github.com/ e volta a abrir este instalador.");
            const string verify="api --hostname github.com repos/Jose-Fernandes-Mourinho/RoundView --silent";
            if(!Call(gh,verify,false)){
                if(!Call(gh,"auth login --hostname github.com --web --git-protocol https",true)||!Call(gh,verify,false))
                    throw new Exception("A conta precisa de acesso ao repositório privado RoundView.");
            }
            return gh;
        }
        static void Save(string path,Action<string> write){
            string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
            try{
                write(temp);
                if(File.Exists(path))File.Replace(temp,path,null);
                else File.Move(temp,path);
            }finally{if(File.Exists(temp))File.Delete(temp);}
        }
        static void Link(string folder,string launcher){
            dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
            dynamic link=shell.CreateShortcut(Path.Combine(folder,"RoundView Auto.lnk"));
            link.TargetPath=launcher;link.WorkingDirectory=home;link.Arguments="";link.IconLocation=launcher+",0";link.Save();
        }
        static string Deploy(string gh,string desktop,string startup){
            string active=Path.Combine(home,"active.txt");
            if(File.Exists(active)&&new Version(File.ReadAllText(active).Trim())>new Version(version))throw new Exception("Já existe uma versão mais recente.");
            var mem=new AgentMemory(home,Path.Combine(local,"RoundViewV7","memory.txt"));
            mem.Backup();
            Directory.CreateDirectory(Path.GetDirectoryName(target));
            string launcher=Path.Combine(home,"RoundViewLauncher.exe");
            Save(launcher,path=>{
                using(var data=Assembly.GetExecutingAssembly().GetManifestResourceStream("Launcher"))
                using(var output=File.Create(path))data.CopyTo(output);
            });
            Save(target,path=>File.Copy(Application.ExecutablePath,path));
            Save(Path.Combine(home,"gh.path"),path=>File.WriteAllText(path,gh));
            if(!File.Exists(active)||File.ReadAllText(active).Trim()!=version){
                if(File.Exists(active))File.Copy(active,Path.Combine(home,"previous.txt"),true);
                Save(active,path=>File.WriteAllText(path,version));
            }
            Link(desktop,launcher);Link(startup,launcher);
            return launcher;
        }
        internal static int Install(){
            bool first;
            using(var mutex=new Mutex(true,@"Local\RoundViewInstall",out first)){
                if(!first)return 0;
                foreach(var name in new[]{"VALORANT","VALORANT-Win64-Shipping","RoundViewLauncher","RoundView"}){
                    foreach(var p in Process.GetProcessesByName(name))using(p){
                        if(p.Id!=Process.GetCurrentProcess().Id)throw new Exception("Fecha o VALORANT e o RoundView antes de instalar.");
                    }
                }
                if(MessageBox.Show("Instalar o RoundView "+version+" com arranque automático e atualizações privadas?\n\nSe necessário, será instalado o GitHub CLI pelo WinGet e pedida a sessão do GitHub. A memória local será mantida.\n\nO painel lê localmente pequenas zonas do VALORANT durante a seleção e nas confirmações de desbloqueio. Não guarda imagens.","RoundView",MessageBoxButtons.OKCancel,MessageBoxIcon.Information)!=DialogResult.OK)return 0;
                Directory.CreateDirectory(home);
                var gh=Updates();
                var exe=Deploy(gh,Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),Environment.GetFolderPath(Environment.SpecialFolder.Startup));
                Process.Start(exe);return 0;
            }
        }
        internal static void Test(){
            string root=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"rv-setup-"+Guid.NewGuid().ToString("N"))).FullName;
            try{
                local=root;home=Path.Combine(root,"RoundView");
                string old=Directory.CreateDirectory(Path.Combine(local,"RoundViewV7")).FullName;
                string record=Guid.NewGuid()+"|BLOCKED";
                File.WriteAllText(Path.Combine(old,"memory.txt"),record);
                var exe=Deploy("gh.exe",old,root);
                string memory=Path.Combine(home,"Data","memory.txt");
                if(File.ReadAllText(memory)!=record||!File.Exists(target)||!File.Exists(exe)||!File.Exists(Path.Combine(root,"RoundView Auto.lnk")))throw new Exception("Instalação");
                record=Guid.NewGuid()+"|PLAYED";
                File.WriteAllText(memory,record);
                Deploy("gh.exe",old,root);
                if(File.ReadAllText(memory)!=record)throw new Exception("Reinstalação");
            }finally{Directory.Delete(root,true);}
        }
    }
}