using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.Management.Automation;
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
        PowerShell ps;
        HashSet<Guid> previous=new HashSet<Guid>(), earlier=new HashSet<Guid>();
        Agent[] last=new Agent[5],slots=new Agent[5];
        DateTime seen;
        Arena candidate;
        readonly string ocrCode=@"$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Runtime.WindowsRuntime
$null=[Windows.Media.Ocr.OcrEngine, Windows.Foundation, ContentType=WindowsRuntime]
$null=[Windows.Media.Ocr.OcrResult, Windows.Foundation, ContentType=WindowsRuntime]
$null=[Windows.Graphics.Imaging.BitmapDecoder, Windows.Graphics.Imaging, ContentType=WindowsRuntime]
$null=[Windows.Graphics.Imaging.SoftwareBitmap, Windows.Graphics.Imaging, ContentType=WindowsRuntime]
$engine=[Windows.Media.Ocr.OcrEngine]::TryCreateFromUserProfileLanguages()
if(!$engine){throw 'OCR indisponivel'}
$method=[System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object {
 $_.Name -eq 'AsTask' -and $_.IsGenericMethod -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq ('IAsyncOperation'+[char]96+'1')
} | Select-Object -First 1
function ReadAsync($op,$t){
 $task=$method.MakeGenericMethod($t).Invoke($null,@($op))
 return $task.GetAwaiter().GetResult()
}
function ReadFrame([byte[]]$bytes){
 $m=[IO.MemoryStream]::new($bytes)
 $s=$null
 $b=$null
 try{
  $s=[IO.WindowsRuntimeStreamExtensions]::AsRandomAccessStream($m)
  $d=ReadAsync ([Windows.Graphics.Imaging.BitmapDecoder]::CreateAsync($s)) ([Windows.Graphics.Imaging.BitmapDecoder])
  $b=ReadAsync ($d.GetSoftwareBitmapAsync()) ([Windows.Graphics.Imaging.SoftwareBitmap])
  $r=ReadAsync ($engine.RecognizeAsync($b)) ([Windows.Media.Ocr.OcrResult])
  return $r.Text
 }finally{
  if($b){$b.Dispose()}
  if($s){$s.Dispose()}
  $m.Dispose()
 }
}";
        public Selection(AgentMemory memory){this.memory=memory;}
        public void Dispose(){if(ps!=null)ps.Dispose();}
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
        string Text(Bitmap b) {
            using(b)using(var scaled=new Bitmap(b,b.Width*3,b.Height*3))using(var ms=new MemoryStream()){
                scaled.Save(ms,ImageFormat.Png);
                ps.Commands.Clear();ps.Streams.Error.Clear();
                var result=ps.AddCommand("ReadFrame").AddParameter("bytes",ms.ToArray()).Invoke();
                if(ps.HadErrors)throw new Exception("Leitura OCR indisponivel");
                return result.Count==0?"":Normal(result[0].ToString());
            }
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
            if(ps==null){
                ps=PowerShell.Create();ps.AddScript(ocrCode,false).Invoke();
                if(ps.HadErrors){ps.Dispose();ps=null;throw new Exception("Verifica o OCR do Windows");}
            }
            var b=Screen.FromHandle(h).Bounds;
            string label=Text(Region(h,b,.05,.088,.18,.08));
            var map=c.Maps.FirstOrDefault(m=>label.Contains(Normal(m.displayName)));
            if(map==null){candidate=null;return;}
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