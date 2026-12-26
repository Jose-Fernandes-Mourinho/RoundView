using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;

namespace RoundView {
    // All versions use the same local, per-Windows-user data directory.
    internal sealed class AgentMemory {
        readonly string file, backups;
        readonly object sync = new object();
        readonly Dictionary<Guid,string> records = new Dictionary<Guid,string>();
        internal AgentMemory(string home, string legacy) {
            var data = Directory.CreateDirectory(Path.Combine(home, "Data")).FullName;
            file = Path.Combine(data,"memory.txt");
            backups = Directory.CreateDirectory(Path.Combine(home,"Backups")).FullName;
            if (!File.Exists(file) && !File.Exists(file + ".bak") && File.Exists(legacy)) {
                File.Copy(legacy, NextBackup("V7"));
                File.Copy(legacy,file);
            }
            if (!File.Exists(file) && File.Exists(file + ".bak")) File.Copy(file+".bak",file);
            if (!File.Exists(file)) return;
            foreach (string line in File.ReadAllLines(file)) {
                if (String.IsNullOrWhiteSpace(line)) continue;
                var p=line.Trim().Split('|');
                Guid id;
                if (p.Length!=2 || !Guid.TryParse(p[0],out id) ||
                    !(p[1]=="PLAYED" || p[1]=="VISION" || p[1]=="BLOCKED"))
                    throw new InvalidDataException("Registo desconhecido em "+file+". O ficheiro foi preservado.");
                records[id]=p[1];
            }
        }
        string NextBackup(string prefix) {
            return Path.Combine(backups, prefix+"-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N")+".txt");
        }
        internal void Backup() {
            lock(sync) if(File.Exists(file)) File.Copy(file, NextBackup("memory"));
        }
        internal string Read(Guid id) {
            lock(sync) {
                string v;
                return records.TryGetValue(id,out v)?v:"UNKNOWN";
            }
        }
        internal bool Available(Guid id) {
            var status=Read(id);
            return status=="PLAYED" || status=="VISION";
        }
        internal void Set(Guid id, string source, bool manual=false) {
            if(source!="BLOCKED" && source!="PLAYED" && source!="VISION") throw new ArgumentException("source");
            lock(sync) {
                string old=Read(id);
                if (old==source || (!manual && (old=="BLOCKED" || old=="PLAYED"))) return;
                var next=new Dictionary<Guid,string>(records);
                next[id]=source;
                string tmp=file+"."+Guid.NewGuid().ToString("N")+".tmp";
                try {
                    File.WriteAllLines(tmp,next.OrderBy(e=>e.Key).Select(e=>e.Key+"|"+e.Value).ToArray(),new UTF8Encoding(false));
                    if(File.Exists(file)) File.Replace(tmp,file,file+".bak"); else File.Move(tmp,file);
                    records[id]=source;
                } finally { if(File.Exists(tmp)) File.Delete(tmp); }
            }
        }
        internal static void Test() {
            string root=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"rv-test-"+Guid.NewGuid().ToString("N"))).FullName;
            try {
                string old=Path.Combine(root,"legacy.txt");
                Guid a=Guid.NewGuid(), b=Guid.NewGuid(), c=Guid.NewGuid();
                File.WriteAllText(old,a+"|PLAYED\n"+b+"|BLOCKED\n");
                var first=new AgentMemory(root,old);
                first.Set(b,"VISION"); first.Set(a,"VISION"); first.Set(c,"VISION"); first.Backup();
                var second=new AgentMemory(root,old);
                if(second.Read(a)!="PLAYED" || second.Available(b) || !second.Available(c) || File.ReadAllText(old).Contains(c.ToString())) throw new Exception("Falhou a migracao");
                second.Set(c,"BLOCKED",true);
                if(new AgentMemory(root,old).Available(c)) throw new Exception("Falhou o bloqueio");
                if(Directory.GetFiles(Path.Combine(root,"Backups")).Length!=2)throw new Exception("Backup");
            } finally { Directory.Delete(root,true); }
        }
    }
}
