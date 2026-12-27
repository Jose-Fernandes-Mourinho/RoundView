using System;
using System.Linq;
using System.Collections.Generic;

namespace RoundView {
    // Each target is measured on the unrotated image, in thousandths.
    // Map and site | hold | execute | isolate | delay | entry | defensive trigger | site label
    internal static class Tactics {
        internal class Site {
            internal string map,letter,area,retake,delay,signal;
            internal string[] contact,execute;
            internal Dictionary<string,System.Drawing.PointF> pins=new Dictionary<string,System.Drawing.PointF>();
            // The threshold spans the two jambs. Direction points away from the held area.
            // Fixed positions are used when the target is an angle instead of a doorway.
            internal struct Gate {
                internal float dx,dy,width;
                internal Gate(string direction,int size){
                    dx=direction=="R"?1:direction=="L"?-1:0;
                    dy=direction=="D"?1:direction=="U"?-1:0;
                    width=size;
                    if(size<=0||Math.Abs(dx)+Math.Abs(dy)!=1)throw new FormatException("Abertura inválida");
                }
            }
            internal readonly Dictionary<string,Gate> gates=new Dictionary<string,Gate>();
            string Pin(string spec){
                var v=spec.Split(':');var pos=v[1].Split(',');
                if(pos.Length!=2&&pos.Length!=4)throw new FormatException(spec);
                var pt=new System.Drawing.PointF(int.Parse(pos[0]),int.Parse(pos[1]));
                if(pins.ContainsKey(v[0])&&pins[v[0]]!=pt)throw new Exception("Ponto ambíguo "+spec);
                pins[v[0]]=pt;
                if(pos.Length==4)gates[v[0]]=new Gate(pos[2],int.Parse(pos[3]));
                return v[0];
            }
            internal System.Drawing.PointF Center(Kit kit,string zone,float multiplier){
                var p=pins[zone];
                Gate g;
                if(!gates.TryGetValue(zone,out g))return p;
                // Keep both jambs just inside the circle. Wide passages need support.
                double r=MapRadius(kit,multiplier),half=g.width/2.0+1.5;
                float depth=(float)Math.Sqrt(Math.Max(0,r*r-half*half));
                p.X+=g.dx*depth;p.Y+=g.dy*depth;
                return p;
            }
            internal Site(string row){
                var p=row.Split('|');var id=p[0].Split(' ');
                map=id[0];letter=id[1];signal=p[6];Pin("Plant:"+p[7]);
                contact=p[1].Split(';').Select(Pin).ToArray();
                execute=p[2].Split(';').Select(Pin).ToArray();
                retake=Pin(p[3]);delay=Pin(p[4]);area=Pin("Entry:"+p[5]);
                if(map=="Lotus"&&letter=="A")Pin("Root:708,602");
            }
        }
        static readonly Site[] sites=new[]{
            "Ascent A|Main:431,147,R,34|Heaven:250,136;Tree door:395,231,D,26|Main corner:484,165,D,42|Garden:267,283,R,14|367,175|passos a sair de Main ou drone na entrada|315,148",
            "Ascent B|Main:367,656,R,29|Market:288,601,U,21;CT stairs:206,656,L,29|Main stairs:398,691,D,48|CT bend:161,601,U,34|346,688|corrida em Main ou flash pela entrada|275,791",
            "Split A|Main:413,213,R,32;Ramps:495,261,D,34|Screens:186,213,L,26;Heaven:305,278,D,52|Ramps top:385,348,R,77|Screens turn:201,345,D,33|366,193|avanço em Main ou subida pelas Ramps|318,197",
            "Split B|Garage:444,916,R,46|Heaven:403,709,U,54;CT Alley:286,805,L,29|Garage turn:540,868,U,71|CT stairs:260,636,U,40|391,912|passos a sair de Garage|324,848",
            "Fracture A|Main:836,593,D,36;Drop:768,479,U,47|CT Link:682,508,L,33;Rope:643,565|Dish:786,417|CT corner:603,439,L,61|857,557|avanço em Main ou salto de Drop|880,506",
            "Fracture B|Main:135,616,D,46;Arcade:233,469,U,39|Canteen:228,593,R,43;Generator:283,506|Tower:118,444|Canteen turn:297,601,R,60|142,569|pressão em Main ou avanço de Arcade|94,506",
            "Bind A|Short:626,432,D,42;Bath:766,403,D,24|Heaven:772,240;Lamps:580,345,U,18|Short cross:612,475,D,60|CT to Lamps:611,231,U,29|654,400|avanço em Short ou saída de Bath|698,350",
            "Bind B|Hookah:316,364,D,24;Garden:244,390,D,27|CT Hall:340,222,U,22;Elbow:195,325,L,30|Long:191,465,D,36|Hall bend:286,203,L,36|280,343|saída de Window ou passos em Garden|291,311",
            "Breeze A|Shop:852,590,D,42;Doors:678,461,L,40|Pyramids:831,459;Left gap:779,459;Doors:678,461,L,40|Shop turn:851,633|Hall:639,330,U,29|824,525|avanço pela Shop ou abertura das Doors|897,514",
            "Breeze B|Main:140,408,D,42;Tunnel:284,292,R,50|Arches:264,267,U,38;Tunnel:284,292,R,50|Main turn:141,509|CT arches:286,107,R,56|151,374|avanço em Main ou saída de Tunnel|122,323",
            "Abyss A|Main:581,117,R,57;Vent:499,387,D,18|Tower:500,217,D,49;Security:320,105,L,50|Bridge:437,40,R,20|Link:355,241,L,34|538,121|pressão em Main ou passagem por Vent|420,142",
            "Abyss B|Main:600,862,R,52;Danger:628,888,D,50|Tower:313,799,L,47;Link:426,820,U,52|Nest:693,804,R,30|Link bend:402,694,L,33|563,861|avanço em Main ou salto para Danger|370,911",
            "Lotus A|Main:742,432,D,61;Tree:910,421,D,38|Stairs:745,360,U,57;Drop:918,263,U,23|Tree turn:867,470,R,80|Top:797,264,U,51|864,397|avanço em Main ou porta de Tree a abrir|891,295",
            "Lotus B|Main:437,508,D,37;A Link:655,453,R,18|Upper:523,395,U,22;C Link:421,370,L,27;A Link:655,453,R,18|Pillars:507,552,D,53|C Link turn:388,345,U,34|459,483|corrida em Main ou pressão em Link|478,424",
            "Lotus C|Main:188,541,R,48|Waterfall:217,456,R,42;Hall:133,439,U,38|Mound:276,563|Hall bend:149,333,L,56|133,549|avanço de Mound para Main|110,468",
            "Sunset A|Main:796,533,D,63;Elbow:905,499,R,63|Link:703,374,U,64;Alley:812,249,U,56|Main turn:764,625,L,64|Alley turn:812,192|793,407|corrida em Main ou avanço por Elbow|819,369",
            "Sunset B|Main:110,564,D,49|Boba:172,343,U,49;Market:235,510,R,42|Main turn:203,617,R,48|Market turn:266,405,U,32|111,514|passos a sair de Main|167,401",
            "Pearl A|Main:829,419,D,46;Link:781,351,L,46|Secret:898,228,U,62;Link:781,351,L,46;Flowers:780,258,L,48|Main turn:870,484,R,85|Secret turn:812,142,U,61|859,386|avanço em Main ou pressão de Link|855,307",
            "Pearl B|Main:82,490,D,77;Link:258,513,R,47|Tower:286,350;Link:258,513,R,47;Hall:115,329,U,43|Ramp:118,561,D,36|Tunnel:286,276,U,41|134,421|avanço pela rampa ou entrada de Link|188,393",
            "Summit A|Main:812,535,D,47;Link:722,340,L,32|Art:806,317,U,47;Cave:925,340,U,77|Garden:753,441|Hall:697,280,U,46|801,471|avanço em Main ou saída de Link|917,428",
            "Summit B|Main:122,439,D,46;Link:281,378,R,32|Tower:137,243,U,46;Link:281,378,R,32|Main turn:167,508,R,69|Gym:199,216,R,38|135,401|avanço em Main ou pressão de Link|119,307",
            "Icebox A|Belt:591,822,L,47;Pipes:566,770,L,57|Screen:698,705;Rafters:751,721|Nest:523,788|Screen turn:725,627|631,820|avanço em Belt ou salto para Pipes|688,789",
            "Icebox B|Green:472,212,D,26|Snowman:687,165;Orange:581,306,D,40|Yellow:499,179|Snowman turn:779,193,U,66|532,183|passos de Green a caminho de Yellow|578,194",
            "Corrode A|Main:527,193,R,44|Pocket:470,161,U,56;Link:442,333,D,28|Yard:470,195|Crane:295,194,D,42|463,230|avanço de Main para Yard|395,189",
            "Corrode B|Main:472,807,R,44|Tower:330,737,L,30;Link:400,666,U,28|Main turn:533,785,U,72|Arch:274,818,U,58|441,796|corrida em Main ou flash na entrada|400,776",
            "Haven A|Long:463,137,R,34;Sewer:476,231,D,33|Heaven:310,144;CT:297,244,D,31|Long turn:529,136,R,34|A Link:253,319,R,46|432,199|avanço por Long ou saída de Sewer|366,125",
            "Haven B|Front:469,507,R,32|A Link:395,423,U,30;C Link:366,575,D,30|Window:651,505,R,44|A Link turn:364,319,L,46|441,482|avanço de Courtyard para B|396,493",
            "Haven C|Long:508,841,R,42;Garage:470,746,U,28|CT:290,747;Garage:470,746,U,28|Long turn:573,841,R,40|C Link:293,723,U,38|470,821|corrida em Long ou saída de Garage|356,853",
        }.Select(r=>new Site(r)).ToArray();
        internal static Site[] For(string map){return sites.Where(s=>s.map==map).OrderBy(s=>s.letter).ToArray();}
        internal class Kit {
            internal string agent,skill;
            internal int count;
            internal string[] hints;
            internal Kit(string name,string ability,int n,params string[] tips){agent=name;skill=ability;count=n;hints=tips;}
        }
        static readonly Kit[] kits={
            new Kit("Clove","Ruse",2,"Sem jogada combinada, espera pelo avanço. Um peek isolado não chega.","Ativa ao entrar. Confirma o alcance antes de avançar.","Mesmo após morrer, confirma o alcance e espera pela equipa.","Renova só ao ouvir a rotação. Deixa a Spike visível."),
            new Kit("Omen","Dark Cover",2,"Sem plano de início, espera pelo avanço. Fecha só a entrada sob pressão.","Lança primeiro a mais distante. Espera que abra.","Isola uma linha antes do Paranoia e entra com a equipa.","Espera pela recarga e corta o reforço na rotação."),
            new Kit("Brimstone","Sky Smoke",3,"Sem plano de início, guarda até ao avanço. Não há recarga.","Confirma as zonas juntas ao entrar. Poupa a terceira se der.","Espera pelo grupo. Usa só se sobrou uma carga.","Se sobrou uma, atrasa a rotação e guarda a molly para o toque."),
            new Kit("Astra","Nebula",2,"Põe a estrela antes do contacto. Ativa ao ouvir a entrada.","Prepara as estrelas e ativa antes da entrada.","Ativa a estrela quando a equipa estiver pronta para retomar.","Reserva uma estrela para Gravity Well no desarme."),
            new Kit("Miks","Waveform",2,"Sem plano de início, espera por pressão. Cobre só o lado atacado.","Sincroniza a abertura das smokes com o primeiro duelo.","Fecha a linha ao reagrupar e acompanha quem entra.","Corta a rotação ao primeiro contacto. Mantém visão da Spike."),
            new Kit("Viper","Poison Cloud",1,"Prepara o orbe na entrada. Ativa ao contacto e gere o combustível.","Orbe no primeiro ângulo. Usa Toxic Screen para cortar o outro.","Só reativa se o orbe já estiver útil ou ainda o puderes lançar.","Reativa o orbe na rotação se já estiver lá. Vigia o combustível."),
            new Kit("Harbor","Cove",1,"Corta a entrada. Guarda o escudo para uma travessia.","High Tide nas linhas longas. Cove e escudo para plantar.","Usa o escudo no desarme depois de limpar o espaço próximo.","Corta a rotação. Evita oferecer um escudo a quem desarma."),
            new Kit("Jett","Cloudburst",2,"Usa para sair após o primeiro tiro. Não segura um rush.","Smoke na aterragem e dash com apoio. Guarda a segunda para sair.","Cobre a travessia para entrar. Dura pouco para desarmar.","Corta a visão só para reposicionar e volta a ver a Spike."),
            new Kit("Cypher","Cyber Cage",2,"Prepara na entrada e ativa com o fio ou o som.","Atira a jaula para atravessar a entrada com a equipa.","Ativa ao cruzar a linha. Só conta se a jaula estiver ao alcance.","Prepara a jaula na rotação. Ativa ao ouvir a aproximação."),
            new Kit("Phoenix","Blaze",1,"Curva a parede sobre a entrada ao recuar.","Curva a parede para separar o primeiro duelo.","Corta uma linha enquanto a equipa avança.","Divide a rotação sem tapar a Spike."),
            new Kit("Neon","Fast Lane",1,"Reserva o corredor para atravessar a zona exposta.","Alinha o corredor com a entrada e avança com apoio.","Abre caminho até ao site quando a equipa chegar.","Usa o corredor só para mudar de posição.")
        };
        internal static Kit Get(string name){return kits.FirstOrDefault(k=>k.agent==name);}
        internal static float Radius(Kit k){
            switch(k.agent){
                case "Clove":return 4f;
                case "Omen":return 4.1f;
                case "Brimstone":return 4.15f;
                case "Miks":return 4.72f;
                case "Astra":return 4.75f;
                case "Viper":return 4.5f;
                case "Harbor":return 4.6f;
                case "Jett":return 3.35f;
                case "Cypher":return 3.72f;
                default:return 0;
            }
        }
        internal static float MapRadius(Kit k,float multiplier){return Radius(k)*Math.Abs(multiplier)*100000f;}
        internal static bool Wall(Kit k){return k.agent=="Phoenix"||k.agent=="Neon";}
        internal class Play {
            internal string[] zones;
            internal string note;
            internal bool spike,early;
            internal Play(string[] points,string caption="",bool actual=false){zones=points;note=caption;spike=actual;}
        }
        internal static string Timing(Site s,Kit k,int phase,Play play){
            if(play.zones.Length==0&&play.note=="Sem cargas")return "GUARDA  ·  Sem cargas disponíveis";
            string a=k.agent;
            if(phase==0){
                if(a=="Jett")return "RECUO  ·  Após o primeiro tiro, antes de sair";
                if(a=="Neon"||a=="Phoenix")return "RECUO  ·  Antes de atravessares a linha exposta";
                if(a=="Cypher")return "ATIVA  ·  Ao disparar o fio ou ouvires a passagem";
                if(a=="Viper")return "ATIVA  ·  Quando avançarem por "+play.zones[0];
                if(play.zones.Length==1&&s.contact.Length>1)return "CONTACTO  ·  Ao confirmar avanço por "+play.zones[0];
                if(a=="Astra")return "ATIVA  ·  Ao confirmar "+s.signal;
                if(play.early)return "BARREIRA  ·  A1 só se forem disputar Rubble";
                return "CONTACTO  ·  "+s.signal;
            }
            if(phase==1){
                if(a=="Jett")return "DASH  ·  Lança antes de arrancar e entra na smoke";
                if(a=="Harbor")return "PLANT  ·  Cove antes de começar a plantar";
                if(a=="Cypher")return "CRUZAR  ·  Ativa antes do primeiro aliado passar";
                if(a=="Omen")return "ENTRADA  ·  Antecipa a viagem antes do peek";
                if(a=="Viper")return "ENTRADA  ·  Liga o orbe antes do primeiro peek";
                if(a=="Astra")return "ENTRADA  ·  Ativa as estrelas ao sinal da equipa";
                if(Wall(k))return "ENTRADA  ·  Parede antes de avançarem juntos";
                return "ENTRADA  ·  Ao sinal, antes do duelista aparecer";
            }
            if(phase==2){
                if(play.spike)return a=="Harbor"?"DESARME  ·  Escudo antes de tocar na Spike":"DESARME  ·  Antes do toque, só se estiveres exposto";
                if(a=="Jett"||Wall(k))return "CRUZAR  ·  Antes de atravessar com a equipa";
                return "RETAKE  ·  Equipa junta, antes do primeiro peek";
            }
            if(a=="Jett"||Wall(k))return "REPOSICIONAR  ·  Só quando precisares de cruzar";
            if(a=="Cypher")return "ATIVA  ·  Ao ouvires a aproximação à jaula";
            if(a=="Viper")return "ROTAÇÃO  ·  Só se cruzarem o teu orbe";
            return "ROTAÇÃO  ·  Ao confirmar avanço por "+play.zones[0];
        }
        internal static Play Plan(Site s,Kit k,int phase,int budget){
            int n=Math.Min(k.count,budget);
            if(n<=0)return new Play(new string[0],"Sem cargas");
            string a=k.agent;
            if(Wall(k))return new Play(new[]{phase==0?s.contact[0]:phase==1?s.area:phase==2?s.retake:s.delay},"Parede");
            if(phase==0){
                if(a=="Jett")return new Play(new string[0],"Cobre a tua saída após o duelo");
                if(s.map=="Lotus"&&s.letter=="A"&&n>=2&&(a=="Omen"||a=="Clove"||a=="Brimstone"||a=="Miks"))
                    return new Play(new[]{"Root",s.contact[0]},"A2 só ao avanço em Main"){early=true};
                int limit=(a=="Harbor"||a=="Viper")?1:n;
                return new Play(s.contact.Take(limit).ToArray(),s.contact.Length>limit?"Vigia "+s.contact[limit]:"");
            }
            if(phase==1){
                if(a=="Jett")return new Play(new[]{s.area},"Dash");
                if(a=="Cypher")return new Play(new[]{s.contact[0]},"Travessia");
                if(a=="Harbor")return new Play(new string[0],"Cove no plant escolhido");
                return new Play(s.execute.Take(n).ToArray(),s.execute.Length>n?(a=="Viper"?"Parede em ":"Limpa ")+s.execute[n]:"");
            }
            if(phase==2){
                if(a=="Harbor")return new Play(new string[0],"Cove na Spike real",true);
                if(a=="Jett")return new Play(new string[0],"Cobre a tua travessia");
                return new Play(new[]{s.retake},"Só se jogarem daí");
            }
            if(a=="Jett")return new Play(new string[0],"Cobre a tua saída, longe da Spike");
            if(a=="Viper")return new Play(new string[0],"Reativa onde ficou o orbe");
            return new Play(new[]{s.delay},"Mantém a Spike visível");
        }
        internal static void Test(){
            if(kits.Length!=11||sites.Length!=28||sites.Select(s=>s.map).Distinct().Count()!=13||Get("Clove").count!=2||Get("Sage")!=null)throw new Exception("Catálogo tático");
            foreach(var s in sites)foreach(var k in kits)for(int n=0;n<=k.count;n++)for(int phase=0;phase<4;phase++){
                var p=Plan(s,k,phase,n);
                var cue=Timing(s,k,phase,p);
                if(String.IsNullOrWhiteSpace(cue)||String.IsNullOrWhiteSpace(s.signal)||cue.Length>80||(p.early&&n<2))throw new Exception("Momento da smoke");
                if(p.zones.Any(z=>!s.pins.ContainsKey(z))||p.zones.Length>n||p.zones.Distinct().Count()!=p.zones.Length||k.hints.Length!=4)throw new Exception("Limite de cargas");
            }
            foreach(var s in sites){
                foreach(var pt in s.pins.Values)if(pt.X<1||pt.X>999||pt.Y<1||pt.Y>999)throw new Exception("Coordenadas");
                if(s.contact.Contains(s.retake)||s.execute.Contains(s.delay))throw new Exception("Fase repetida");
                foreach(var pair in s.gates)foreach(var k in kits)foreach(float scale in new[]{.000059f,.000070f,.000081f}){
                    var origin=s.pins[pair.Key];var g=pair.Value;
                    var aim=s.Center(k,pair.Key,scale);var r=MapRadius(k,scale);
                    float dx=aim.X-origin.X,dy=aim.Y-origin.Y;
                    if(aim.X<0||aim.X>1000||aim.Y<0||aim.Y>1000||dx*g.dx+dy*g.dy<0)throw new Exception("Lado da passagem");
                    if(g.width>=2*r){
                        if(aim!=origin)throw new Exception("Centro da passagem larga");
                        continue;
                    }
                    foreach(int side in new[]{-1,1}){
                        var d=Math.Sqrt(Math.Pow(dx+side*g.dy*g.width/2,2)+Math.Pow(dy-side*g.dx*g.width/2,2));
                        if(d>r+.001||d<r-1.501)throw new Exception("Cobertura "+s.map+" "+pair.Key);
                    }
                }
            }
            var bind=For("Bind")[0];var clove=Get("Clove");
            var shortAim=bind.Center(clove,"Short",.000059f);
            if(shortAim.X!=626||shortAim.Y<=432||shortAim.Y>450||bind.Center(Get("Astra"),"Short",.000059f).Y<=shortAim.Y)throw new Exception("Bind Short");
            var lotus=For("Lotus")[0];
            if(!Plan(lotus,Get("Clove"),0,2).early||Plan(lotus,Get("Clove"),0,1).early||Plan(lotus,Get("Cypher"),0,2).early)throw new Exception("Início de ronda");
            var b=For("Lotus")[1];
            if(Plan(b,Get("Clove"),1,3).zones.Length!=2||Plan(b,Get("Brimstone"),1,3).zones.Length!=3)throw new Exception("Lotus B");
        }
    }
}