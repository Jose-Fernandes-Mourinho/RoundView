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
            MouseUp+=(s,e)=>{
                if(e.Button==MouseButtons.Right)Manage(e.Location);
                if(e.Button==MouseButtons.Left)foreach(var hit in controls.ToArray())if(hit.Key.Contains(e.Location)){hit.Value();Invalidate();break;}
            };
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
                        if(arena!=level||player!=unit){focus="";available=-1;}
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
        string focus="";
        int available=-1;
        Dictionary<Rectangle,Action> controls=new Dictionary<Rectangle,Action>();
        void Button(Graphics g,int x,int y,int width,string label,bool active,Action fire){
            var box=new Rectangle(x,y,width,30);controls[box]=fire;
            Fill(g,active?Mint:Color.FromArgb(30,48,66),x,y,width,30);
            T(g,label,x+7,y+6,14,active?Ink:White);
        }
        static void Line(Graphics g,string value,int x,int y,int w,int h,float size,Color color){
            using(var b=new SolidBrush(color))using(var format=new StringFormat{Trimming=StringTrimming.EllipsisWord,FormatFlags=StringFormatFlags.LineLimit}){
                for(float n=size;n>=10;n--){
                    using(var f=new Font("Segoe UI",n,FontStyle.Bold,GraphicsUnit.Pixel)){
                        if(n>10&&g.MeasureString(value,f,w).Height>h)continue;
                        g.DrawString(value,f,b,new RectangleF(x,y,w,h),format);break;
                    }
                }
            }
        }
        void Board(Graphics g,int index,Rectangle r){
            var c=Colors[index];Fill(g,Color.FromArgb(15,29,44),r.X,r.Y,r.Width,r.Height);Fill(g,c,r.X,r.Y,r.Width-16,3);
            var clip=g.Save();g.SetClip(r);
            T(g,new[]{"DEFENSE   /   SEGURAR","ATTACK   /   EXECUTE","RETAKE   /   REGROUP","POST-PLANT   /   DELAY"}[index],r.X+12,r.Y+10,Math.Min(21,r.Width/16f),c);
            int count=focus==""?Math.Max(1,arena.plan.Length):1;
            int footer=Math.Min(80+count*67,Math.Max(56+count*44,r.Height*2/5));
            int size=Math.Min(r.Width-6,r.Height-42-footer);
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
            var kit=Tactics.Get(player==null?null:player.displayName);
            if(kit==null||arena.plan.Length==0){
                Line(g,player==null?"A identificar o agente":kit==null?"Sem perfil de smoke para este agente.":"Sem guia para este mapa.",r.X+12,y,r.Width-24,60,16,Muted);
                g.Restore(clip);return;
            }
            int budget=available<0?kit.count:available;
            int space=r.Bottom-y;
            int row=Math.Max(40,Math.Min(72,(space-48)/count));
            int hint=Math.Max(0,Math.Min(76,space-count*row-6));
            if(hint>=16)Line(g,budget==0?"Sem cargas indicadas. Repõe o limite no topo quando tiveres utilidade.":kit.hints[index],r.X+12,y,r.Width-24,hint,17,White);
            y+=hint+4;
            foreach(var site in arena.plan.Where(s=>focus==""||s.letter==focus)){
                var play=Tactics.Plan(site,kit,index,budget);
                var names=new List<string>();
                int n=0;
                foreach(string name in play.zones){
                    n++;
                    string code=site.letter+n;
                    var q=arena.callouts.FirstOrDefault(p=>p.location!=null&&p.Name==name);
                    names.Add(code+"  "+(play.spike?"Spike real*":name)+(q==null?" ?":""));
                    if(q==null)continue;
                    var pos=point(q);float radius=Math.Max(12,Math.Min(20,size*.033f));
                    using(var pen=new Pen(c,2)){
                        if(play.spike)pen.DashStyle=System.Drawing.Drawing2D.DashStyle.Dot;
                        Fill(g,Ink,pos.X-radius,pos.Y-radius,radius*2,radius*2);
                        if(Tactics.Wall(kit))g.DrawRectangle(pen,pos.X-radius,pos.Y-radius,radius*2,radius*2);
                        else g.DrawEllipse(pen,pos.X-radius,pos.Y-radius,radius*2,radius*2);
                    }
                    T(g,code,pos.X-10,pos.Y-9,14,c);
                }
                int x=r.X+10;
                Fill(g,Color.FromArgb(27,45,60),x,y,r.Width-20,row-3);
                Fill(g,c,x,y,3,row-3);
                T(g,site.letter,x+9,y+3,17,c);
                string usage=play.zones.Length+"/"+budget;
                T(g,usage,r.Right-48,y+4,14,c);
                string words=String.Join("   ·   ",names);
                if(play.note!="")words+=(words==""?"":"   /   ")+play.note;
                int cueHeight=Math.Min(26,(row-4)/2);
                Line(g,Tactics.Timing(site,kit,index,play),x+32,y+2,r.Width-95,cueHeight,16,c);
                Line(g,words,x+32,y+cueHeight+1,r.Width-61,row-cueHeight-5,16,White);
                y+=row;
            }
            g.Restore(clip);
        }
        protected override void OnPaint(PaintEventArgs e){
            controls.Clear();base.OnPaint(e);var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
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
                var kit=Tactics.Get(player==null?null:player.displayName);
                int left=12;
                if(kit!=null){
                    Line(g,kit.skill+"   /   MÁX. "+kit.count,Math.Max(310,w-255),22,240,40,18,Mint);
                    Button(g,left,123,65,"Todos",focus=="",()=>focus="");left+=70;
                    foreach(var site in arena.plan){
                        string key=site.letter;
                        Button(g,left,123,33,key,focus==key,()=>focus=key);left+=38;
                    }
                    left+=12;
                    T(g,"CARGAS",left,130,13,Muted);left+=65;
                    Button(g,left,123,51,"Máx.",available<0,()=>available=-1);left+=56;
                    for(int i=0;i<=kit.count;i++){
                        int value=i;Button(g,left,123,30,i.ToString(),available==i,()=>available=value);left+=35;
                    }
                    if(w>left+235)T(g,"Cada site é uma alternativa",left+12,129,15,Mint);
                }
                int cw=(w-27)/2,ch=(h-222)/2;
                for(int i=0;i<4;i++)Board(g,i,new Rectangle(9+i%2*(cw+9),164+i/2*(ch+9),cw,ch));
                Line(g,"Alternativas por site · Cargas manuais · Zonas aproximadas · * Ajusta à Spike real · ? Sem coordenada",14,h-54,w-28,24,14,Muted);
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
                    AgentMemory.Test(); Selection.Test(); Tactics.Test();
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