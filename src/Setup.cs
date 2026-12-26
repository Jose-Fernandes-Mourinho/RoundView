using System;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
using System.Threading;

namespace RoundView {
    static class Setup {
        static string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        static string home=Path.Combine(local,"RoundView");
        static string version=FileVersionInfo.GetVersionInfo(Application.ExecutablePath).ProductVersion;
        static string target {get{return Path.Combine(home,"RoundView.exe");}}
        public static bool Installed {get{return String.Equals(Application.ExecutablePath,target,StringComparison.OrdinalIgnoreCase);}}
        static void Save(string path,Action<string> write){
            string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
            try{
                write(temp);
                if(File.Exists(path))File.Replace(temp,path,null);
                else File.Move(temp,path);
            }finally{if(File.Exists(temp))File.Delete(temp);}
        }
        static void Link(string folder,string panel){
            dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
            dynamic link=shell.CreateShortcut(Path.Combine(folder,"RoundView Auto.lnk"));
            link.TargetPath=panel;link.WorkingDirectory=home;link.Arguments="";link.IconLocation=panel+",0";link.Save();
        }
        static string Deploy(string desktop,string startup){
            if(File.Exists(target)&&new Version(FileVersionInfo.GetVersionInfo(target).ProductVersion)>new Version(version))
                throw new Exception("Já existe uma versão mais recente.");
            var mem=new AgentMemory(home,Path.Combine(local,"RoundViewV7","memory.txt"));
            mem.Backup();
            Save(target,path=>File.Copy(Application.ExecutablePath,path));
            Link(startup,target);
            Link(desktop,target);
            return target;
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
                if(MessageBox.Show("Instalar o RoundView "+version+" com arranque automático e atualizações apenas manuais?\n\nA memória local será mantida.\n\nO painel lê localmente pequenas zonas do VALORANT durante a seleção e nas confirmações de desbloqueio. Não guarda imagens.","RoundView",MessageBoxButtons.OKCancel,MessageBoxIcon.Information)!=DialogResult.OK)return 0;
                Directory.CreateDirectory(home);
                var exe=Deploy(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),Environment.GetFolderPath(Environment.SpecialFolder.Startup));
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
                Directory.CreateDirectory(home);
                string legacy=Path.Combine(home,"RoundViewLauncher.exe");
                Link(root,legacy);Link(old,legacy);
                var exe=Deploy(old,root);
                string memory=Path.Combine(home,"Data","memory.txt");
                if(File.ReadAllText(memory)!=record||!File.Exists(target)||!File.Exists(exe)||!File.Exists(Path.Combine(root,"RoundView Auto.lnk")))throw new Exception("Instalação");
                record=Guid.NewGuid()+"|PLAYED";
                File.WriteAllText(memory,record);
                Deploy(old,root);
                dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
                foreach(string folder in new[]{root,old}){
                    dynamic shortcut=shell.CreateShortcut(Path.Combine(folder,"RoundView Auto.lnk"));
                    if(!String.Equals((string)shortcut.TargetPath,target,StringComparison.OrdinalIgnoreCase))throw new Exception("Atalho incorreto");
                }
                foreach(string name in new[]{"RoundViewLauncher.exe","updates.log","gh.path","active.txt"})
                    if(File.Exists(Path.Combine(home,name)))throw new Exception("Componente obsoleto "+name);
                if(File.ReadAllText(memory)!=record)throw new Exception("Reinstalação");
            }finally{Directory.Delete(root,true);}
        }
    }
}