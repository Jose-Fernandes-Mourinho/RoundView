using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

namespace RoundView {
    // The launcher is installed once. Only the versioned panel is replaced.
    static class Launcher {
        const string Repo="Jose-Fernandes-Mourinho/RoundView";
        static string Home=AppDomain.CurrentDomain.BaseDirectory;
        static string Local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        static string PathTo(string name){return Path.Combine(Home,name);}
        static string Read(string name){return File.Exists(PathTo(name))?File.ReadAllText(PathTo(name)).Trim():"";}
        static void Note(string line){File.AppendAllText(PathTo("updates.log"),DateTime.UtcNow.ToString("s")+"Z "+line+Environment.NewLine);}
        static bool Gaming(){
            foreach(var name in new[]{"VALORANT","VALORANT-Win64-Shipping"}){
                var p=Process.GetProcessesByName(name);
                foreach(var x in p)x.Dispose();
                if(p.Length>0)return true;
            }
            return false;
        }
        static string Run(string exe,string args,string cwd,int timeout){
            var info=new ProcessStartInfo(exe,args){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,WorkingDirectory=cwd};
            info.EnvironmentVariables["GH_PROMPT_DISABLED"]="1";
            info.EnvironmentVariables["GH_NO_UPDATE_NOTIFIER"]="1";
            info.EnvironmentVariables["GH_HOST"]="github.com";
            using(var p=Process.Start(info)){
                var output=p.StandardOutput.ReadToEndAsync();
                var error=p.StandardError.ReadToEndAsync();
                if(!p.WaitForExit(timeout)){try{p.Kill();}catch{} throw new TimeoutException(Path.GetFileName(exe));}
                if(p.ExitCode!=0) throw new Exception(Path.GetFileName(exe)+" ("+p.ExitCode+")");
                error.Wait();return output.Result.Trim();
            }
        }
        static string GitHub(string args,string cwd){
            string gh=Read("gh.path");
            if(!File.Exists(gh)||!Path.IsPathRooted(gh))throw new Exception("GitHub CLI indisponivel");
            return Run(gh,args,cwd,90000);
        }
        static string Exe(string v){
            if(!Regex.IsMatch(v,@"^\d{1,5}\.\d{1,5}\.\d{1,5}$"))throw new Exception("Versao invalida");
            return Path.Combine(Home,"Versions",v,"RoundView.exe");
        }
        static void Verify(string file,string expected){
            using(var stream=File.OpenRead(file))using(var digest=SHA256.Create()){
                var actual=BitConverter.ToString(digest.ComputeHash(stream)).Replace("-","");
                if(!String.Equals(actual,expected,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("SHA-256 incorreto");
            }
        }
        static void Probe(string file){Run(file,"--test",Path.GetDirectoryName(file),30000);}
        static void Activate(string version){
            new AgentMemory(Home,Path.Combine(Local,"RoundViewV7","memory.txt")).Backup();
            File.WriteAllText(PathTo("active.tmp"),version);
            if(File.Exists(PathTo("active.txt")))File.Replace(PathTo("active.tmp"),PathTo("active.txt"),PathTo("previous.txt"));
            else File.Move(PathTo("active.tmp"),PathTo("active.txt"));
            Note("Versao ativa "+version);
        }
        static string Stage(string old){
            if(GitHub("api repos/"+Repo+" --jq .id",Home)!="1513068888")throw new Exception("Repositorio inesperado");
            string tag=GitHub("api repos/"+Repo+"/releases/latest --jq .tag_name",Home);
            if(!tag.StartsWith("v"))throw new Exception("Etiqueta de versao invalida");
            string v=tag.Substring(1),exe=Exe(v);
            if(new Version(v)<=new Version(old)||Read("hold.txt")==v)return old;
            string dest=Path.GetDirectoryName(exe);
            string stage=Directory.CreateDirectory(PathTo("Versions/stage-"+Guid.NewGuid().ToString("N"))).FullName;
            try {
                GitHub("release download "+tag+" -R "+Repo+" -p SHA256SUMS.txt -p RoundView.exe",stage);
                string expected=File.ReadAllLines(Path.Combine(stage,"SHA256SUMS.txt")).Single(l=>Regex.IsMatch(l,@"^[A-Fa-f0-9]{64}  RoundView\.exe$")).Substring(0,64);
                string binary=Path.Combine(stage,"RoundView.exe");
                Verify(binary,expected);
                if(FileVersionInfo.GetVersionInfo(binary).ProductVersion!=v)throw new InvalidDataException("Versao incorreta");
                if(Gaming())return old;
                Probe(binary);
                if(Directory.Exists(dest)){Verify(exe,expected);return v;}
                Directory.Move(stage,dest);
                return v;
            }finally{if(Directory.Exists(stage))Directory.Delete(stage,true);}
        }
        static Process Start(string v){
            var exe=Exe(v);
            return Process.Start(new ProcessStartInfo(exe){WorkingDirectory=Path.GetDirectoryName(exe),UseShellExecute=false});
        }
        static void Test(){
            string original=Home;
            Home=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"rv-check-"+Guid.NewGuid().ToString("N"))).FullName;
            try {
                Directory.CreateDirectory(PathTo("Data"));
                string record=Guid.NewGuid()+"|BLOCKED";
                File.WriteAllText(PathTo("Data/memory.txt"),record);
                Activate("1.0.0");Activate("1.0.1");
                if(Read("previous.txt")!="1.0.0"||Read("active.txt")!="1.0.1"||Read("Data/memory.txt")!=record)throw new Exception("Atualizacao");
                Activate(Read("previous.txt"));
                if(Read("active.txt")!="1.0.0"||Read("Data/memory.txt")!=record)throw new Exception("Restauro");
                bool rejected=false;try{Verify(PathTo("active.txt"),new string('0',64));}catch(InvalidDataException){rejected=true;}
                if(!rejected)throw new Exception("Integridade");
            }finally{Directory.Delete(Home,true);Home=original;}
        }
        [STAThread] static int Main(string[] args){
            if(args.Contains("--test")){try{Test();return 0;}catch(Exception e){Console.Error.WriteLine(e);return 1;}}
            bool first;
            using(var mutex=new Mutex(true,@"Local\RoundViewLauncher",out first)){
                if(!first)return 0;
                try{
                    string v=Read("active.txt");
                    if(args.Contains("--rollback")){
                        string back=Read("previous.txt");
                        if(back==""||Gaming())throw new Exception("Fecha o jogo e confirma que existe uma versao anterior.");
                        Probe(Exe(back)); File.WriteAllText(PathTo("hold.txt"),v);
                        Activate(back); v=back;
                    }
                    Process child=Start(v);
                    DateTime check=DateTime.UtcNow;
                    string pending="";
                    while(!child.WaitForExit(5000)){
                        if(Gaming())continue;
                        try{
                            if(DateTime.UtcNow>=check){
                                check=DateTime.UtcNow.AddHours(4);
                                pending=Stage(v);
                            }
                            if(pending==""||pending==v||Gaming()||child.HasExited)continue;
                            if(!child.CloseMainWindow()||!child.WaitForExit(15000))continue;
                            child.Dispose();
                            if(Gaming()){child=Start(v);continue;}
                            try{
                                Activate(pending);child=Start(pending);
                                if(child.WaitForExit(4000)&&child.ExitCode!=0)throw new Exception("Arranque");
                                v=pending;
                            }catch{
                                File.WriteAllText(PathTo("hold.txt"),pending);
                                if(Read("active.txt")!=v)Activate(v);
                                child=Start(v);
                            }
                            pending="";
                        }catch(Exception e){Note(e.Message);check=DateTime.UtcNow.AddMinutes(30);}
                    }
                    return child.ExitCode;
                }catch(Exception e){
                    Note(e.Message);
                    MessageBox.Show(e.Message+"\n"+PathTo("updates.log"),"RoundView");
                    return 1;
                }
            }
        }
    }
}