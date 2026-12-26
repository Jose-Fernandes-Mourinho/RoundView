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
            string Pin(string spec){
                var v=spec.Split(':');var pos=v[1].Split(',');
                var pt=new System.Drawing.PointF(int.Parse(pos[0]),int.Parse(pos[1]));
                if(pins.ContainsKey(v[0])&&pins[v[0]]!=pt)throw new Exception("Ponto ambíguo "+spec);
                pins[v[0]]=pt;return v[0];
            }
            internal Site(string row){
                var p=row.Split('|');var id=p[0].Split(' ');
                map=id[0];letter=id[1];signal=p[6];Pin("Plant:"+p[7]);
                contact=p[1].Split(';').Select(Pin).ToArray();
                execute=p[2].Split(';').Select(Pin).ToArray();
                retake=Pin(p[3]);delay=Pin(p[4]);area=Pin("Entry:"+p[5]);
                if(map=="Lotus"&&letter=="A")Pin("Root:715,596");
            }
        }
        static readonly Site[] sites=new[]{
            "Ascent A|Main exit:456,147|Heaven:248,165;Tree door:395,258|Wine cross:485,79|Garden door:323,286|364,177|passos a sair de Main ou drone a entrar|315,148",
            "Ascent B|Main exit:395,652|Market door:289,578;CT stairs:179,655|Main arch:411,752|CT bend:172,569|350,697|corrida em Main ou flash pela entrada|275,791",
            "Split A|Main exit:440,212;Ramps:495,282|Screens:170,213;Heaven:307,313|Ramps top:411,352|Screens bend:201,380|366,193|avanço em Main ou subida pelas Ramps|318,95",
            "Split B|Garage exit:471,920|Heaven:417,709;Alley:264,805|Garage bend:539,872|CT stairs:259,668|392,915|passos a sair de Garage|324,839",
            "Fracture A|Main exit:836,615;Drop edge:783,438|Rope mouth:646,560;Link door:668,509|Dish bend:787,365|Link bend:604,445|864,561|avanço em Main ou salto de Drop|889,502",
            "Fracture B|Main exit:135,636;Arcade:315,374|Canteen:237,590;Generator:257,488|Tower door:232,457|Canteen bend:241,678|139,566|pressão em Main ou avanço de Arcade|94,506",
            "Bind A|Short exit:592,464;Bath door:715,439|Heaven:728,276;Lamps door:580,366|Showers bend:787,447|CT to Lamps:580,294|654,418|avanço em Short ou saída de Bath|698,353",
            "Bind B|Window lip:314,410;Garden gate:249,426|Hall door:333,276;Elbow:207,361|Long arch:218,462|Hall bend:271,251|280,369|saída de Window ou passos em Garden|291,311",
            "Breeze A|Shop exit:851,602;Wood Doors:668,462|Bridge:737,251;Doors:665,459;Ramp:702,334|Pyramids gap:782,460|Hall cross:639,278|823,529|avanço pela Shop ou abertura das Doors|886,439",
            "Breeze B|Main exit:140,433;Tunnel:270,293|Arches:264,217;Tunnel:270,293|Main bend:141,505|CT arches:347,125|150,369|avanço em Main ou saída de Tunnel|131,282",
            "Abyss A|Main exit:609,111;Vent:499,393|Tower:501,237;Security:291,112|Bridge:468,40|Link stairs:337,281|542,122|pressão em Main ou passagem por Vent|420,142",
            "Abyss B|Main exit:628,811;Danger:629,909|Tower:282,761;Link:390,694|Nest cross:688,802|Link bend:284,670|557,861|avanço em Main ou salto para Danger|370,911",
            "Lotus A|Main exit:748,445;Tree door:911,451|Stairs:743,323;Top:793,278|Tree bend:864,484|Top cross:721,231|871,402|avanço em Main ou porta de Tree a abrir|891,291",
            "Lotus B|Main door:437,531;Link door:603,470|Upper:527,374;C Link:396,381;A Link:608,470|Pillars:508,564|C Link bend:385,317|459,483|corrida em Main ou pressão em Link|478,424",
            "Lotus C|Main exit:211,542|Waterfall:257,457;Hall:132,379|Mound:276,563|Gravel:232,332|129,545|avanço de Mound para Main|108,468",
            "Sunset A|Main exit:786,551;Elbow:931,493|Link:699,362;Alley:812,277|Main bend:790,608|Alley turn:813,228|793,407|corrida em Main ou avanço por Elbow|819,369",
            "Sunset B|Main exit:110,586|Boba:172,311;Market door:265,463|Main bend:187,618|Market cross:267,380|111,514|passos a sair de Main|167,401",
            "Pearl A|Main exit:829,440;Link:754,350|Secret:902,223;Link:754,350;Flowers:749,233|Main bend:883,480|Secret bend:809,143|859,386|avanço em Main ou pressão de Link|855,307",
            "Pearl B|Main cross:105,516;Link:283,513|Tower:287,350;Link:283,513;Hall:114,314|Ramp:117,625|Tunnel:287,274|134,421|avanço pela rampa ou entrada de Link|188,393",
            "Summit A|Main exit:812,551;Link:698,340|Art:803,280;Cave:942,344|Garden:753,441|Hall:699,278|801,471|avanço em Main ou saída de Link|917,456",
            "Summit B|Main exit:121,464;Link:299,377|Tower:136,216;Link:299,377|Main bend:174,500|Gym:231,207|134,401|avanço em Main ou pressão de Link|119,307",
            "Icebox A|Belt edge:550,820;Pipes:509,748|Screen:703,679;Rafters:760,747|Nest rope:600,821|Screen bend:730,620|630,824|avanço em Belt ou salto para Pipes|688,789",
            "Icebox B|Green exit:458,263|Snowman:704,167;Orange:580,320|Yellow side:499,177|Snowman bend:777,209|529,183|passos de Green a caminho de Yellow|578,194",
            "Corrode A|Main exit:551,193|Crane:302,220;Link:442,344|Pocket:466,159|Crane bend:239,302|463,230|avanço de Main para Yard|395,189",
            "Corrode B|Main exit:516,808|Tower:314,736;Link:401,655|Main bend:525,730|Arch:263,823|441,796|corrida em Main ou flash na entrada|400,771",
            "Haven A|Long exit:486,137;Sewer exit:477,268|Heaven:306,152;CT door:296,268|Long bend:563,152|Link bend:249,319|432,199|avanço por Long ou saída de Sewer|366,125",
            "Haven B|Front:502,507|A Link:394,390;C Link:366,606|Window:652,503|A Link bend:345,316|441,482|avanço de Courtyard para B|396,493",
            "Haven C|Long exit:532,842;Garage:470,705|CT door:294,747;Garage:470,705|Long cubby:602,821|Window:416,638|470,821|corrida em Long ou saída de Garage|356,853",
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
                default:return 0;
            }
        }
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
                if(s.map=="Lotus"&&s.letter=="A"&&n>=2&&(a=="Omen"||a=="Clove"||a=="Brimstone"||a=="Miks"))
                    return new Play(new[]{"Root",s.contact[0]},"A2 só ao avanço em Main"){early=true};
                int limit=(a=="Jett"||a=="Harbor"||a=="Viper")?1:n;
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
                return new Play(new[]{s.retake},a=="Jett"?"Corta a travessia":"Só se jogarem daí");
            }
            if(a=="Viper")return new Play(new string[0],"Reativa onde ficou o orbe");
            return new Play(new[]{s.delay},"Se ainda disponível");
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
                foreach(var k in kits)for(int n=1;n<=k.count;n++)for(int i=0;i<2;i++){
                    var before=Plan(s,k,i,n);var after=Plan(s,k,i+2,n);
                    foreach(var u in before.zones)foreach(var v in after.zones){
                        var a=s.pins[u];var other=s.pins[v];
                        if(Math.Pow(a.X-other.X,2)+Math.Pow(a.Y-other.Y,2)<1600)throw new Exception("Sobreposição "+s.map+s.letter);
                    }
                }
            }
            var lotus=For("Lotus")[0];
            if(!Plan(lotus,Get("Clove"),0,2).early||Plan(lotus,Get("Clove"),0,1).early||Plan(lotus,Get("Cypher"),0,2).early)throw new Exception("Início de ronda");
            var b=For("Lotus")[1];
            if(Plan(b,Get("Clove"),1,3).zones.Length!=2||Plan(b,Get("Brimstone"),1,3).zones.Length!=3)throw new Exception("Lotus B");
        }
    }
}