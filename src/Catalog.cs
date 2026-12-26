using System;
using System.IO;
using System.Text;
using System.Net;
using System.Drawing;
using System.Linq;
using System.Web.Script.Serialization;
using System.Collections.Generic;

namespace RoundView {
    internal class Agent {
        public Guid uuid;
        public string displayName,developerName,displayIcon;
        public class Role { public string displayName; }
        public Role role;
        public Color[] sample;
        public Bitmap image;
    }
    internal class Arena {
        public string displayName,mapUrl,displayIcon;
        public float xMultiplier,yMultiplier,xScalarToAdd,yScalarToAdd;
        public class XY {public float x,y;}
        public class Call {public XY location;public string regionName,superRegionName;public string Name{get{return (superRegionName+" "+regionName).Trim();}}}
        public Call[] callouts;
        public Bitmap image;
        public string[] plan;
    }
    internal sealed class Catalog {
        public Dictionary<string,Agent> ByCode=new Dictionary<string,Agent>(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string,Arena> ByMap=new Dictionary<string,Arena>(StringComparer.OrdinalIgnoreCase);
        public List<Agent> Agents=new List<Agent>();
        public List<Arena> Maps=new List<Arena>();
        class ListResponse<T> { public T[] data; }
        readonly string dir;
        sealed class Client:WebClient {
            protected override WebRequest GetWebRequest(Uri uri){
                var r=base.GetWebRequest(uri);
                r.Timeout=15000;
                return r;
            }
        }
        byte[] Get(string name,string address,bool refresh,Action<byte[]> validate){
            var uri=new Uri(address);
            if(uri.Scheme!="https" || (uri.Host!="valorant-api.com" && uri.Host!="media.valorant-api.com"))throw new InvalidDataException();
            var path=Path.Combine(dir,name);
            if(!File.Exists(path) || (refresh && File.GetLastWriteTimeUtc(path)<DateTime.UtcNow.AddDays(-1))){
                try {
                    byte[] data;
                    using(var c=new Client()) data=c.DownloadData(uri);
                    validate(data);
                    var tmp=path+".tmp";
                    File.WriteAllBytes(tmp,data);
                    if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
                    return data;
                }catch{if(!File.Exists(path))throw;}
            }
            return File.ReadAllBytes(path);
        }
        static Bitmap Decode(byte[] data){
            using(var stream=new MemoryStream(data))
            using(var im=Image.FromStream(stream)) return new Bitmap(im);
        }
        Bitmap Picture(string url){
            string key=new Uri(url).Segments.Reverse().Skip(1).First().Trim('/');
            return Decode(Get(Guid.Parse(key).ToString("N")+".png",url,false,bytes=>{using(var b=Decode(bytes)){} }));
        }
        T[] List<T>(string name,string query,bool refresh) {
            var json=new JavaScriptSerializer {MaxJsonLength=16000000};
            Func<byte[],T[]> parse=bytes=>json.Deserialize<ListResponse<T>>(Encoding.UTF8.GetString(bytes)).data;
            return parse(Get(name+".json","https://valorant-api.com/v1/"+name+"?language=en-US"+query,refresh,
                bytes=>{if(parse(bytes).Length==0) throw new InvalidDataException();}));
        }
        public Catalog(string home,bool refresh){
            ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
            dir=Directory.CreateDirectory(Path.Combine(home,"Cache")).FullName;
            foreach(var m in List<Arena>("maps","",refresh)){
                if(m.displayIcon==null||m.callouts==null||m.callouts.Count(p=>p.regionName=="Site")<2)continue;
                try{m.image=Picture(m.displayIcon);}catch{continue;}
                Maps.Add(m);
                ByMap[m.displayName]=m;
                if(m.mapUrl!=null)ByMap[m.mapUrl.TrimEnd('/').Split('/').Last()]=m;
            }
            foreach(var a in List<Agent>("agents","&isPlayableCharacter=true",refresh)){
                if(a.role==null||a.uuid==Guid.Empty)continue;
                try{a.image=Picture(a.displayIcon);a.sample=Selection.Sample(a.image);}catch{continue;}
                Agents.Add(a);ByCode[a.displayName]=a;
                if(!String.IsNullOrEmpty(a.developerName))ByCode[a.developerName]=a;
            }
            foreach(var pair in "Clay:Raze Pandemic:Viper Wraith:Omen Hunter:Sova Thorne:Sage Wushu:Jett Gumshoe:Cypher Sarge:Brimstone Vampire:Reyna Guide:Skye Stealth:Yoru Rift:Astra Grenadier:KAY/O Deadeye:Chamber Sprinter:Neon BountyHunter:Fade Mage:Harbor AggroBot:Gekko Cable:Deadlock Sequoia:Iso Smonk:Clove Nox:Vyse Cashew:Tejo Terra:Waylay".Split(' ')){
                var parts=pair.Split(':');Agent a;if(ByCode.TryGetValue(parts[1],out a))ByCode[parts[0]]=a;
            }
            foreach(var row in new[]{
                "Haven|A Long,A Short;Mid Courtyard;C Long,C Garage|A Tower,A Link;A Link,C Link;C Link,C Garage",
                "Ascent|A Main,A Tree;B Main,Mid Market|A Rafters,A Tree;Mid Market,Defender Side Spawn",
                "Bind|A Short,A Bath;B Window,B Garden|A Tower,A Lamps;B Elbow,B Hall",
                "Split|A Main,A Ramps;B Main,B Tower|A Tower,A Screens;B Tower,B Alley",
                "Lotus|A Main,A Tree;B Main,A Link;C Main,C Mound|A Stairs,A Top;A Link,C Link,B Upper;C Waterfall,C Hall",
                "Sunset|A Main,A Elbow;B Main,Mid Market|A Link,A Alley;B Boba,Mid Market",
                "Pearl|A Main,A Art;B Main,B Link|A Flowers,A Secret;B Tower,B Hall",
                "Breeze|A Cave,A Shop;B Main,B Tunnel|A Bridge,A Switch;B Tunnel,B Wall",
                "Icebox|A Belt,A Nest;B Green,B Yellow|A Rafters,A Screen;B Snowman,B Orange",
                "Fracture|A Main,A Drop;B Main,B Arcade|A Rope,A Tower;B Canteen,B Generator",
                "Abyss|A Main,A Bridge;B Main,B Danger|A Tower,A Link;B Tower,B Link",
                "Corrode|A Main,A Link;B Main,B Link|A Link,A Crane;B Tower,B Link",
                "Summit|A Main,A Link;B Main,B Link|A Art,A Cave;B Tower,B Link"}){
                var p=row.Split('|');Arena m;if(ByMap.TryGetValue(p[0],out m))m.plan=p.Skip(1).ToArray();
            }
            if(Maps.Count==0||Agents.Count==0)throw new IOException("Catalogo incompleto");
        }
    }
}