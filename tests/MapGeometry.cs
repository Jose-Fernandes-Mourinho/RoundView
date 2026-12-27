using System;
using System.IO;
using System.Drawing;
using System.Linq;

namespace RoundView {
    // Offline check against the unrotated displayIcon images. This checks 2D
    // alignment, not elevation, ability range or whether a play wins a duel.
    internal static class MapGeometry {
        static int gates,targets,centers,sites,maps;
        static readonly string[] profiles={"Clove","Omen","Brimstone","Astra","Miks","Viper","Harbor","Cypher","Jett","Neon","Phoenix"};
        static bool Floor(Bitmap image,int x,int y){
            if(x<0||y<0||x>=1000||y>=1000)return false;
            var pixel=image.GetPixel(x*image.Width/1000,y*image.Height/1000);
            return pixel.A>100&&pixel.R>32&&pixel.R<200;
        }
        static void Check(string dir,string map,string cacheName,float scale){
            string path=Path.Combine(dir,map+".png");
            if(!File.Exists(path))path=Path.Combine(dir,cacheName+".png");
            using(var image=new Bitmap(path)){
                if(image.Width!=image.Height)throw new Exception("Formato do mapa "+map);
                maps++;
                foreach(var site in Tactics.For(map)){
                    sites++;
                    foreach(string name in site.pins.Keys){
                        string label=map+" "+site.letter+" "+name;
                        var p=site.pins[name];
                        if(name!="Plant")targets++;
                        foreach(string agent in profiles){
                            var kit=Tactics.Get(agent);
                            var aim=site.Center(kit,name,scale);
                            if(!Floor(image,(int)Math.Round(aim.X),(int)Math.Round(aim.Y)))
                                throw new Exception("Rever centro "+label+" / "+agent+" "+aim);
                            if(name!="Plant")centers++;
                        }
                        Tactics.Site.Gate gate;
                        if(!site.gates.TryGetValue(name,out gate))continue;
                        gates++;
                        foreach(int sign in new[]{-1,1}){
                            int n=0;
                            while(n<=100&&Floor(image,(int)(p.X+sign*n*gate.dy),(int)(p.Y+sign*n*gate.dx)))n++;
                            if(Math.Abs(n-(int)gate.width/2)>3)
                                throw new Exception("Rever abertura "+label+" / "+sign+" / "+n);
                        }
                    }
                }
            }
        }
        public static void Main(string[] args){
            if(args.Length!=1)throw new ArgumentException("Indica o diretório de minimapas");
            Tactics.Test();
            Check(args[0],"Ascent","7eaecc1b4337bbf66ab904b8f06b3319",0.000070f);
            Check(args[0],"Split","d960549e485ce8618d71aa9d1aed12a2",0.000078f);
            Check(args[0],"Fracture","b529448b4d60346ee89e00a4c527a405",0.000078f);
            Check(args[0],"Bind","2c9d57ec44319c5e29398f9ef6dd5cba",0.000059f);
            Check(args[0],"Breeze","2fb9a4fd47b84e7da96974b4046ebd53",0.000070f);
            Check(args[0],"Abyss","224b0a9548b9f7031bd867aca101a61f",0.000081f);
            Check(args[0],"Lotus","2fe4ed3a450a948b6d6be89a78e680a9",0.000072f);
            Check(args[0],"Sunset","92584fbe486ab1b29faa39b0f486b498",0.000078f);
            Check(args[0],"Pearl","fd2673784d1d484fff5277821ed10dc2",0.000078f);
            Check(args[0],"Summit","756da597416bc0f2f47bafbdf28670bc",0.000075f);
            Check(args[0],"Icebox","e2ad5c544114a87096418ea21279579a",0.000072f);
            Check(args[0],"Corrode","1c18ab1f420d0d8b71d077ad3c439115",0.000070f);
            Check(args[0],"Haven","2bee0dc94ffe519b1cbd7fbe763a6047",0.000075f);
            if(maps!=13||sites!=28)throw new Exception("Mapas incompletos");
            Console.WriteLine("{0} mapas, {1} sites, {2} alvos, {3} aberturas, {4} centros verificados.",maps,sites,targets,gates,centers);
        }
    }
}
