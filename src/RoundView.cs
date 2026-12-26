using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace RoundView {
    sealed class Panel : Form {
        static readonly string Local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        static readonly string Root=Path.Combine(Local,"RoundView");
        static readonly string Logs=Path.Combine(Local,"VALORANT","Saved","Logs");
        static readonly string Legacy=Path.Combine(Local,"RoundViewV7","memory.txt");
        static readonly Regex MatchMap=new Regex(@"Map Name:\s*([A-Za-z0-9_]+)",RegexOptions.IgnoreCase);
        static readonly Regex MatchAgent=new Regex(@"Current character:\s*Default__([A-Za-z0-9]+)_PC_C",RegexOptions.IgnoreCase);
        readonly AgentMemory memory=new AgentMemory(Root,Legacy);
        volatile bool run=true;
        Catalog catalog;
        Agent player;
        Arena arena,selection;
        Agent[] team=new Agent[0];
        bool locked;
        string status="A carregar o catalogo local";
        static Color Coral=Color.FromArgb(255,70,85),Mint=Color.FromArgb(78,241,191),Ink=Color.FromArgb(9,18,30),White=Color.FromArgb(242,239,231),Muted=Color.FromArgb(164,184,205);
        static Color[] Colors={Mint,Coral,Color.Goldenrod,Color.Plum};
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
        protected override bool ShowWithoutActivation {get{return true;}}
        Panel(){
            Text="RoundView";BackColor=Ink;DoubleBuffered=ResizeRedraw=true;KeyPreview=true;
            var target=Screen.AllScreens.OrderBy(s=>s.Primary).ThenByDescending(s=>s.Bounds.Height>s.Bounds.Width).First();
            StartPosition=FormStartPosition.Manual;
            FormBorderStyle=target.Primary?FormBorderStyle.Sizable:FormBorderStyle.None;
            Bounds=target.WorkingArea;
            KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)Close();if(e.KeyCode==Keys.F11){FormBorderStyle=FormBorderStyle==FormBorderStyle.None?FormBorderStyle.Sizable:FormBorderStyle.None;Bounds=target.Bounds;}};
            MouseUp+=(s,e)=>{if(e.Button==MouseButtons.Right)Manage(e.Location);};
            FormClosing+=(s,e)=>run=false;
            Shown+=(s,e)=>new Thread(Work){IsBackground=true}.Start();
        }
        void Manage(Point p){
            var menu=new ContextMenuStrip();
            if(catalog!=null)foreach(var a in catalog.Agents.OrderBy(x=>x.displayName)){
                Agent item=a;
                var entry=new ToolStripMenuItem(a.displayName+"  /  "+memory.Read(a.uuid)){Checked=memory.Available(a.uuid)};
                entry.Click+=(s,e)=>{memory.Set(item.uuid,memory.Available(item.uuid)?"BLOCKED":"VISION",true);Invalidate();};
                menu.Items.Add(entry);
            }
            menu.Items.Add("Fechar",null,(s,e)=>Close());menu.Closed+=(s,e)=>menu.Dispose();menu.Show(this,p);
        }
        static bool Active(){
            var p=Process.GetProcessesByName("VALORANT-Win64-Shipping");
            foreach(var x in p)x.Dispose();return p.Length>0;
        }
        static StreamReader Reader(string file){
            return new StreamReader(new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete),Encoding.UTF8,true);
        }
        void Import(Catalog c){
            if(!Directory.Exists(Logs))return;
            foreach(string path in Directory.GetFiles(Logs,"ShooterGame*.log")){
                try{
                    using(var r=Reader(path)){
                        bool match=false;string line;
                        while(run&&(line=r.ReadLine())!=null){
                            if(line.Contains("current state: MainMenu"))match=false;
                            if(line.Contains("current state: InGame"))match=true;
                            if(!match)continue;
                            Agent a;var m=MatchAgent.Match(line);
                            if(m.Success&&c.ByCode.TryGetValue(m.Groups[1].Value,out a)){memory.Set(a.uuid,"PLAYED");match=false;}
                        }
                    }
                }catch(IOException){}catch(UnauthorizedAccessException){}
            }
        }
        void Work(){
            Catalog c=null;
            Arena map=null;Agent me=null;
            bool match=false;
            string file=Path.Combine(Logs,"ShooterGame.log");
            long offset=0;string partial="";
            DateTime born=DateTime.MinValue,next=DateTime.MinValue;
            using(var vision=new Selection(memory)){
                while(run){
                    string info="";
                    try{
                        bool game=Active();
                        if(c==null||(!game&&DateTime.UtcNow>=next)){
                            bool first=c==null;
                            next=DateTime.UtcNow.AddHours(24);
                            c=new Catalog(Root,true);
                            if(first)new Thread(()=>{try{Import(c);}catch(IOException){}catch(UnauthorizedAccessException){}}){IsBackground=true}.Start();
                        }
                        if(!game){map=null;me=null;match=false;offset=0;partial="";vision.Reset();info="A aguardar Valorant";}
                        else {
                            var fi=new FileInfo(file);
                            if(fi.Exists){
                                if(fi.Length<offset||fi.CreationTimeUtc!=born){
                                    map=null;me=null;match=false;offset=0;partial="";born=fi.CreationTimeUtc;vision.Reset();
                                }
                                if(fi.Length>offset)using(var r=Reader(file)){
                                    r.BaseStream.Seek(offset,SeekOrigin.Begin);
                                    string[] lines=(partial+r.ReadToEnd()).Split('\n');offset=r.BaseStream.Position;partial=lines.Last();
                                    foreach(var line in lines.Take(lines.Length-1)){
                                        if(line.Contains("current state: MainMenu")||line.Contains("Map Name: MainMenu")){
                                            map=null;me=null;match=false;vision.Reset();continue;
                                        }
                                        if(line.Contains("current state: InGame"))match=true;
                                        var record=MatchMap.Match(line);
                                        Arena found;
                                        if(record.Success&&c.ByMap.TryGetValue(record.Groups[1].Value,out found)){
                                            if(map!=null&&map!=found)me=null;
                                            map=found;
                                        }
                                        var ch=MatchAgent.Match(line);Agent a;
                                        if(me==null&&ch.Success&&c.ByCode.TryGetValue(ch.Groups[1].Value,out a))me=a;
                                        if(match&&map!=null&&me!=null)memory.Set(me.uuid,"PLAYED");
                                    }
                                }
                            }
                            if(!match)vision.Poll(c);
                            info=match?"Partida em curso":vision.Status;
                        }
                    }catch(OperationCanceledException){info="A aguardar Valorant";}
                    catch(Exception ex){info=ex.Message;}
                    if(!run)break;
                    var snap=c;var level=map;var unit=me;var pickMap=match?null:vision.Map;
                    var players=vision.Team;var selected=vision.Locked;
                    try{Invoke(new Action(()=>{
                        catalog=snap;arena=level;selection=pickMap;player=unit;team=players;locked=selected;status=info;Invalidate();
                    }));}catch(InvalidOperationException){break;}
                    Thread.Sleep(c==null?15000:1400);
                }
            }
        }
        static Agent[] Picks(IEnumerable<Agent> pool,Agent[] members,AgentMemory mem,string name){
            string fav="Haven:Omen Bind:Brimstone Ascent:Omen Split:Omen Lotus:Omen Pearl:Astra Breeze:Viper Icebox:Viper Fracture:Brimstone Sunset:Omen Corrode:Omen Abyss:Omen Summit:Omen";
            var weights=new Dictionary<string,int>{{"Controller",100},{"Initiator",85},{"Sentinel",75},{"Duelist",70}};
            return pool.Where(a=>mem.Available(a.uuid)&&!members.Any(t=>t.uuid==a.uuid)).OrderByDescending(a=>{
                int n=members.Count(t=>t.role.displayName==a.role.displayName);
                int w;if(!weights.TryGetValue(a.role.displayName,out w))w=60;
                return (n==0?w:-30*n)+(fav.Contains(name+":"+a.displayName)?15:0)+(mem.Read(a.uuid)=="PLAYED"?4:0);
            }).Take(3).ToArray();
        }
        static void T(Graphics g,string value,float x,float y,float size,Color color){
            using(var f=new Font("Bahnschrift",Math.Max(9,size),FontStyle.Bold,GraphicsUnit.Pixel))
            using(var brush=new SolidBrush(color))g.DrawString(value??"",f,brush,x,y);
        }
        static void Fill(Graphics g,Color c,float x,float y,float w,float h){using(var b=new SolidBrush(c))g.FillRectangle(b,x,y,w,h);}
        static void Logo(Graphics g){
            using(var white=new SolidBrush(White))using(var red=new SolidBrush(Coral)){
                g.FillPolygon(white,new[]{new Point(11,58),new Point(28,16),new Point(58,16),new Point(52,35),new Point(42,38),new Point(56,58),new Point(44,58),new Point(31,40),new Point(22,58)});
                Fill(g,Ink,34,24,12,6);
                g.FillPolygon(red,new[]{new Point(52,38),new Point(63,38),new Point(66,43),new Point(80,13),new Point(93,13),new Point(67,63)});
            }
        }
        void Board(Graphics g,int index,Rectangle r){
            var c=Colors[index];Fill(g,Color.FromArgb(15,29,44),r.X,r.Y,r.Width,r.Height);Fill(g,c,r.X,r.Y,r.Width-16,3);
            var clip=g.Save();g.SetClip(r);
            T(g,new[]{"DEFENSE   /   CONTACT","ATTACK   /   EXECUTE","RETAKE   /   REGROUP","POST-PLANT   /   DELAY"}[index],r.X+12,r.Y+10,Math.Min(21,r.Width/16f),c);
            int size=Math.Min(r.Width-6,r.Height-131);
            if(size<50){g.Restore(clip);return;}
            int left=r.X+(r.Width-size)/2,top=r.Y+39;
            g.DrawImage(arena.image,left,top,size,size);
            Func<Arena.Call,PointF> point=p=>new PointF(left+(p.location.y*arena.xMultiplier+arena.xScalarToAdd)*size,top+(p.location.x*arena.yMultiplier+arena.yScalarToAdd)*size);
            List<RectangleF> used=new List<RectangleF>();
            using(var f=new Font("Segoe UI",Math.Max(9,Math.Min(16,size/38f)),FontStyle.Bold,GraphicsUnit.Pixel)){
                foreach(var q in arena.callouts.Where(p=>p.location!=null).OrderByDescending(p=>p.regionName=="Site")){
                    var xy=point(q);var d=g.MeasureString(q.Name,f);
                    var box=new RectangleF(xy.X-d.Width/2,xy.Y-d.Height/2,d.Width,d.Height);
                    if(used.Any(z=>z.IntersectsWith(box)))continue;
                    used.Add(box);Fill(g,Color.FromArgb(175,4,10,19),box.X,box.Y,box.Width,box.Height);
                    g.DrawString(q.Name,f,q.regionName=="Site"?Brushes.Gold:Brushes.White,box.Location);
                }
            }
            int y=top+size+4;
            if(arena.plan==null)T(g,"Sem guia para este mapa",left,y,14,Muted);
            else {
                int s=0,n=0;
                foreach(var site in arena.plan[index%2].Split(';')){
                    var names=new List<string>();
                    foreach(var name in site.Split(',')){
                        var q=arena.callouts.FirstOrDefault(p=>p.location!=null&&p.Name==name);
                        if(q==null){names.Add(name+"*");continue;}
                        var pos=point(q);float radius=Math.Max(11,size*.034f);
                        using(var ink=new SolidBrush(Color.FromArgb(165,c)))using(var pen=new Pen(c,2)){
                            g.FillEllipse(ink,pos.X-radius,pos.Y-radius,radius*2,radius*2);
                            g.DrawEllipse(pen,pos.X-radius,pos.Y-radius,radius*2,radius*2);
                        }
                        n++;T(g,n.ToString(),pos.X-6,pos.Y-10,16,White);names.Add(n+". "+name);
                    }
                    T(g,((char)('A'+s++)).ToString(),r.X+10,y,17,c);
                    T(g,String.Join(" / ",names),r.X+34,y,Math.Min(16,r.Width/32f),White);y+=25;
                }
            }
            g.Restore(clip);
        }
        protected override void OnPaint(PaintEventArgs e){
            base.OnPaint(e);var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int w=ClientSize.Width,h=ClientSize.Height;
            Logo(g);T(g,"ROUNDVIEW",102,17,29,White);
            T(g,Application.ProductVersion+"    /    "+(catalog==null?"...":catalog.Agents.Count(a=>memory.Available(a.uuid))+" MEMORIZADOS"),104,50,12,Mint);
            T(g,status,14,h-30,14,Muted);
            if(catalog==null)return;
            if(selection!=null&&!locked){
                T(g,selection.displayName.ToUpperInvariant()+"   /   AGENT SELECT",20,94,30,Coral);
                var choices=team.Length==0?new Agent[0]:Picks(catalog.Agents,team,memory,selection.displayName);
                if(choices.Length==0)T(g,"A aguardar escolhas e agentes disponiveis",22,154,18,White);
                int y=156;
                foreach(var a in choices){
                    Fill(g,Color.FromArgb(16,31,49),16,y,w-32,124);
                    g.DrawImage(a.image,22,y,120,120);
                    T(g,a.displayName,155,y+18,33,White);
                    T(g,a.role.displayName.ToUpperInvariant(),157,y+70,17,Mint);
                    y+=138;
                }
                y=Math.Max(y,224);T(g,"EQUIPA",22,y,18,Coral);y+=35;
                foreach(var a in team){g.DrawImage(a.image,22,y,60,60);T(g,a.displayName+"   /   "+a.role.displayName,96,y+14,21,White);y+=70;}
            }else if(arena!=null){
                T(g,arena.displayName+"   /   "+(player==null?"A identificar":player.displayName),15,85,25,White);
                int cw=(w-27)/2,ch=(h-180)/2;
                for(int i=0;i<4;i++)Board(g,i,new Rectangle(9+i%2*(cw+9),124+i/2*(ch+9),cw,ch));
                T(g,"Zonas aproximadas   /   * Sem coordenada",15,h-48,12,Muted);
            }else{
                T(g,"AGENTES MEMORIZADOS",18,108,22,Coral);int x=18,y=156;
                foreach(var a in catalog.Agents.Where(item=>memory.Available(item.uuid))){
                    if(x+80>w){x=18;y+=88;}g.DrawImage(a.image,x,y,76,76);x+=84;
                }
                T(g,"Botao direito para gerir agentes",18,h-65,17,White);
            }
        }
        [STAThread] static int Main(string[] args){
            try{
                if(args.Contains("--test")){
                    AgentMemory.Test(); Selection.Test();
                    if(!MatchAgent.IsMatch("Current character: Default__Sarge_PC_C")||!MatchMap.IsMatch("Map Name: Ascent |"))throw new Exception("Leitura dos registos");
                    return 0;
                }
                if(args.Contains("--setup-test")){Setup.Test();return 0;}
                SetProcessDPIAware();Application.EnableVisualStyles();
                if(!Setup.Installed)return Setup.Install();
                bool created;
                using(var mutex=new Mutex(true,@"Local\RoundViewApp",out created)){
                    if(created)Application.Run(new Panel());
                }
                return 0;
            }catch(Exception e){if(!args.Contains("--test")&&!args.Contains("--setup-test"))MessageBox.Show(e.Message,"RoundView");else Console.Error.WriteLine(e);return 1;}
        }
    }
}