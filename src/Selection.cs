using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using Windows.Media.Ocr;
using Windows.Graphics.Imaging;
using System.Text;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace RoundView {
    internal sealed class Selection:IDisposable {
        [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr handle,out uint pid);
        public Arena Map;
        public Agent[] Team=new Agent[0];
        public bool Locked;
        public string Status="A aguardar selecao";
        readonly AgentMemory memory;
        OcrEngine engine;
        HashSet<Guid> previous=new HashSet<Guid>(), earlier=new HashSet<Guid>();
        Agent[] last=new Agent[5],slots=new Agent[5];
        DateTime seen;
        Arena candidate;
        public Selection(AgentMemory memory){this.memory=memory;}
        public void Dispose(){engine=null;}
        public void Reset(){
            Team=new Agent[0];Map=candidate=null;Locked=false;
            previous.Clear();earlier.Clear();slots=new Agent[5];last=new Agent[5];Status="A aguardar selecao";
        }
        static string Normal(string text){return Regex.Replace(text.ToLowerInvariant(),"[^a-z0-9]","");}
        static Bitmap Region(IntPtr h,Rectangle screen,double x,double y,double w,double height) {
            if(GetForegroundWindow()!=h)throw new OperationCanceledException();
            Rectangle r=new Rectangle(screen.X+(int)(x*screen.Width),screen.Y+(int)(y*screen.Height),(int)(w*screen.Width),(int)(height*screen.Height));
            if(!screen.Contains(r))throw new OperationCanceledException();
            Bitmap b=new Bitmap(r.Width,r.Height);
            try{using(Graphics g=Graphics.FromImage(b))g.CopyFromScreen(r.Location,Point.Empty,b.Size);return b;}
            catch{b.Dispose();throw;}
        }
        string Scan(Bitmap b,int scale) {
            using(b)using(var scaled=new Bitmap(b,Math.Min(3800,b.Width*scale),Math.Min(3800,b.Height*scale)))
            using(var ms=new MemoryStream()){
                scaled.Save(ms,ImageFormat.Png);ms.Position=0;
                using(var stream=ms.AsRandomAccessStream()){
                    var decoder=BitmapDecoder.CreateAsync(stream).AsTask().GetAwaiter().GetResult();
                    using(var bitmap=decoder.GetSoftwareBitmapAsync().AsTask().GetAwaiter().GetResult()){
                        var result=engine.RecognizeAsync(bitmap).AsTask().GetAwaiter().GetResult();
                        return String.Join("\n",result.Lines.Select(line=>line.Text));
                    }
                }
            }
        }
        string Text(Bitmap b){return Normal(Scan(b,3));}
        static string Fold(string s){
            return Regex.Replace(s.Normalize(NormalizationForm.FormD),@"\p{Mn}","").ToLowerInvariant();
        }
        static bool Receipt(string title){
            string t=Normal(Fold(title));
            return Regex.IsMatch(t,"(agentunlocked|agentrecruited|agentacquired|agentedesbloquead[oa]|agenterecrutad[oa]|agenteadquirid[oa]|agenteliberad[oa])")
                && !Regex.IsMatch(t,"(notunlocked|naodesbloqueado|confirm|cancel|failed|falhou|error|erro|refund|reembolso)");
        }
        static Agent Purchased(IEnumerable<Agent> agents,string text){
            if(!Receipt(text))return null;
            var lines=Fold(text).Split('\n').Select(x=>Normal(x)).ToArray();
            var matches=agents.Where(a=>lines.Any(l=>l==Normal(Fold(a.displayName))||
                l=="agent"+Normal(Fold(a.displayName))||l=="agente"+Normal(Fold(a.displayName))||
                l=="agentunlocked"+Normal(Fold(a.displayName))||l=="agentedesbloqueado"+Normal(Fold(a.displayName)))).ToArray();
            return matches.Length==1?matches[0]:null;
        }
        DateTime notice;
        void CheckReceipt(IntPtr h,Rectangle b,Catalog c){
            if(notice>DateTime.UtcNow)return;
            Status="A aguardar seleção ou desbloqueio";
            string title=Scan(Region(h,b,.29,.055,.42,.245),1);
            if(!Receipt(title))return;
            string name=Scan(Region(h,b,.30,.62,.40,.265),1);
            Agent a=Purchased(c.Agents,title+"\n"+name);
            if(a==null)a=Purchased(c.Agents,title+"\n"+name+"\n"+Scan(Region(h,b,.345,.33,.31,.23),1));
            if(a==null){Status="Desbloqueio sem nome confirmado";return;}
            memory.Set(a.uuid,"VISION");
            Status=a.displayName+(memory.Available(a.uuid)?"  /  Desbloqueio memorizado":"  /  Bloqueio manual mantido");
            notice=DateTime.UtcNow.AddSeconds(12);
        }
        internal static void Test(){
            Agent a=new Agent{displayName="KAY/O"},b=new Agent{displayName="Viper"};
            var all=new[]{a,b};
            if(Purchased(all,"AGENT UNLOCKED\nKAY/O")!=a||Purchased(all,"Agente desbloqueado\nVIPER")!=b||
                Purchased(all,"UNLOCK AGENT\nVIPER")!=null||Purchased(all,"AGENT UNLOCKED\nKAY/O\nVIPER")!=null||
                Purchased(all,"AGENT UNLOCKED\nUnknown")!=null||Purchased(all,"Compra falhou\nVIPER")!=null)
                throw new Exception("Reconhecimento de compra");
        }
        internal static Color[] Sample(Bitmap b) {
            using(var small=new Bitmap(b,16,16))return Enumerable.Range(0,256).Select(i=>small.GetPixel(i%16,i/16)).ToArray();
        }
        static Agent Identify(Catalog c,Color[] tile) {
            Agent found=null;double first=999,second=999;
            foreach(var agent in c.Agents){
                double err=0,luma=0,light=0,chroma=0;int count=0;
                for(int y=2;y<14;y++)for(int x=2;x<14;x++){
                    int i=y*16+x;var a=agent.sample[i];var b=tile[i];if(a.A<220)continue;
                    err+=Math.Abs(a.R-b.R)+Math.Abs(a.G-b.G)+Math.Abs(a.B-b.B);
                    luma+=a.R+a.G+a.B;light+=b.R+b.G+b.B;
                    chroma+=Math.Max(b.R,Math.Max(b.G,b.B))-Math.Min(b.R,Math.Min(b.G,b.B));count++;
                }
                if(count<35||light<luma*.76||chroma<count*14)continue;
                err/=3*count;
                if(err<first){second=first;first=err;found=agent;}else second=Math.Min(second,err);
            }
            return first<35&&second-first>8?found:null;
        }
        internal void Poll(Catalog c){
            if((DateTime.UtcNow-seen).TotalSeconds>14&&Map!=null)Reset();
            IntPtr h=GetForegroundWindow();uint pid;GetWindowThreadProcessId(h,out pid);
            if(pid==0)return;
            using(var p=Process.GetProcessById((int)pid)){
                if(!new[]{"VALORANT","VALORANT-Win64-Shipping"}.Contains(p.ProcessName,StringComparer.OrdinalIgnoreCase))return;
            }
            if(engine==null)engine=OcrEngine.TryCreateFromUserProfileLanguages();
            if(engine==null)throw new Exception("Verifica o OCR do Windows");
            var b=Screen.FromHandle(h).Bounds;
            string label=Text(Region(h,b,.05,.088,.18,.08));
            var map=c.Maps.FirstOrDefault(m=>label.Contains(Normal(m.displayName)));
            if(map==null){candidate=null;CheckReceipt(h,b,c);return;}
            if(candidate!=map){candidate=map;return;}
            if(Map!=map){Reset();candidate=Map=map;}
            seen=DateTime.UtcNow;
            double aspect=b.Width/(double)b.Height;
            for(int i=0;i<5;i++){
                string name=Text(Region(h,b,.46+(i-2)*.08,.488+.231*aspect,.074,.026));
                var agent=c.Agents.FirstOrDefault(a=>Normal(a.displayName)==name);
                if(agent!=null&&agent==last[i])slots[i]=agent;
                last[i]=agent;
            }
            Team=slots.Where((a,i)=>i!=2&&a!=null).Distinct().ToArray();
            Locked=slots[2]!=null;
            Status=Team.Length+"/4 colegas reconhecidos";
            if(Locked)return;
            HashSet<Guid> grid=new HashSet<Guid>();
            for(int row=0;row<6;row++)for(int col=0;col<4;col++){
                using(var tile=Region(h,b,.02175+col*.0515,.5+(-.12325+row*.0515)*aspect,.0455,.0455*aspect)){
                    Agent a=Identify(c,Sample(tile));
                    if(a!=null&&!Team.Contains(a)){
                        grid.Add(a.uuid);
                        if(previous.Contains(a.uuid)&&earlier.Contains(a.uuid))memory.Set(a.uuid,"VISION");
                    }
                }
            }
            earlier=previous;previous=grid;
        }
    }
}