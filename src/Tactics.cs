using System;
using System.Linq;
using System.Collections.Generic;

namespace RoundView {
    // Each line is a separate play. English names match the minimap catalog.
    // Map | contact | execute | isolate on retake | delay after plant | site | confirmation on defense
    internal static class Tactics {
        internal class Site {
            internal string map,letter,area,retake,delay,signal;
            internal string[] contact,execute;
            internal Site(string row){
                var p=row.Split('|');
                map=p[0];contact=p[1].Split(',');execute=p[2].Split(',');
                retake=p[3];delay=p[4];area=p[5];letter=area.Substring(0,1);signal=p[6];
            }
        }
        static readonly Site[] sites=new[]{
            "Ascent|A Main|A Rafters,A Tree|A Wine|A Tree|A Site|passos a sair de Main ou drone a entrar",
            "Ascent|B Main|Mid Market,Defender Side Spawn|B Main|Mid Market|B Site|corrida em Main ou flash pela entrada",
            "Split|A Main,A Ramps|A Screens,A Tower|A Ramps|A Screens|A Site|avanço em Main ou subida pelas Ramps",
            "Split|B Garage|B Tower,B Alley|B Garage|B Alley|B Site|passos a sair de Garage",
            "Fracture|A Main,A Drop|A Rope,A Link|A Drop|A Link|A Site|avanço em Main ou salto de Drop",
            "Fracture|B Main,B Arcade|B Canteen,B Generator|B Arcade|B Canteen|B Site|pressão em Main ou avanço de Arcade",
            "Bind|A Short,A Bath|A Tower,A Lamps|A Bath|A Tower|A Site|avanço em Short ou saída de Bath",
            "Bind|B Window,B Garden|B Hall,B Elbow|B Window|B Hall|B Site|saída de Window ou passos em Garden",
            "Breeze|A Shop,Mid Wood Doors|A Bridge,Mid Wood Doors,A Ramp|A Shop|A Bridge|A Pyramids|avanço pela Shop ou abertura das Doors",
            "Breeze|B Main,B Tunnel|B Window,B Elbow|B Main|B Tunnel|B Site|avanço em Main ou saída de Tunnel",
            "Abyss|A Main,A Vent|A Tower,A Security|A Main|A Security|A Site|pressão em Main ou passagem por Vent",
            "Abyss|B Main,B Danger|B Tower,B Link|B Danger|B Link|B Site|avanço em Main ou salto para Danger",
            "Lotus|A Main,A Tree|A Stairs,A Top|A Tree|A Stairs|A Site|avanço em Main ou porta de Tree a abrir",
            "Lotus|B Main,A Link|B Upper,C Link,A Link|B Main|C Link|B Site|corrida em Main ou pressão em Link",
            "Lotus|C Main|C Waterfall,C Hall|C Mound|C Waterfall|C Site|avanço de Mound para Main",
            "Sunset|A Main,A Elbow|A Link,A Alley|A Elbow|A Alley|A Site|corrida em Main ou avanço por Elbow",
            "Sunset|B Main|B Boba,B Market|B Main|B Boba|B Site|passos a sair de Main",
            "Pearl|A Main,A Link|A Secret,A Link,A Dugout|A Main|A Link|A Site|avanço em Main ou pressão de Link",
            "Pearl|B Main,B Link|B Tower,B Link,B Hall|B Ramp|B Tower|B Site|avanço pela rampa ou entrada de Link",
            "Summit|A Main,A Link|A Art,A Cave|A Main|A Cave|A Site|avanço em Main ou saída de Link",
            "Summit|B Main,B Link|B Tower,B Link|B Main|B Tower|B Site|avanço em Main ou pressão de Link",
            "Icebox|A Belt,A Pipes|A Screen,A Rafters|A Nest|A Screen|A Site|avanço em Belt ou salto para Pipes",
            "Icebox|B Green|B Snowman,B Orange|B Yellow|B Snowman|B Site|passos de Green a caminho de Yellow",
            "Corrode|A Main|A Crane,A Link|A Yard|A Crane|A Site|avanço de Main para Yard",
            "Corrode|B Main|B Tower,B Link|B Main|B Tower|B Site|corrida em Main ou flash na entrada",
            "Haven|A Long,A Sewer|A Tower,A Link|A Long|A Link|A Site|avanço por Long ou saída de Sewer",
            "Haven|Mid Courtyard|A Link,C Link|Mid Window|C Link|B Site|avanço de Courtyard para B",
            "Haven|C Long,C Garage|C Link,C Garage|C Long|C Link|C Site|corrida em Long ou saída de Garage",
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
        internal static bool Wall(Kit k){return k.agent=="Phoenix"||k.agent=="Neon";}
        internal class Play {
            internal string[] zones;
            internal string note;
            internal bool spike,early;
            internal Play(string[] points,string caption="",bool actual=false){zones=points;note=caption;spike=actual;}
        }
        internal static string Timing(Site s,Kit k,int phase,Play play){
            if(play.zones.Length==0)return "GUARDA  ·  Sem cargas disponíveis";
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
            return "ROTAÇÃO  ·  Ao confirmar avanço por "+play.zones[0];
        }
        internal static Play Plan(Site s,Kit k,int phase,int budget){
            int n=Math.Min(k.count,budget);
            if(n<=0)return new Play(new string[0],"Sem cargas");
            string a=k.agent;
            if(Wall(k))return new Play(new[]{phase==0?s.contact[0]:phase==1?s.area:phase==2?s.retake:s.delay},"Parede");
            if(phase==0){
                if(s.map=="Lotus"&&s.letter=="A"&&n>=2&&(a=="Omen"||a=="Clove"||a=="Brimstone"||a=="Miks"))
                    return new Play(new[]{"A Root","A Main"},"A2 só ao avanço em Main"){early=true};
                int limit=(a=="Jett"||a=="Harbor"||a=="Viper")?1:n;
                return new Play(s.contact.Take(limit).ToArray(),s.contact.Length>limit?"Vigia "+s.contact[limit]:"");
            }
            if(phase==1){
                if(a=="Jett")return new Play(new[]{s.area},"Dash");
                if(a=="Cypher")return new Play(new[]{s.contact[0]},"Travessia");
                if(a=="Harbor")return new Play(new[]{s.area},"Plant real");
                return new Play(s.execute.Take(n).ToArray(),s.execute.Length>n?(a=="Viper"?"Parede em ":"Limpa ")+s.execute[n]:"");
            }
            if(phase==2){
                if(a=="Harbor"||((s.contact.Length==1&&s.retake==s.contact[0])&&a!="Jett"&&a!="Cypher"&&a!="Viper"))
                    return new Play(new[]{s.area},"Só se exposto",true);
                if(a=="Jett")return new Play(new[]{s.area},"Travessia");
                return new Play(new[]{s.retake},"Isola a linha");
            }
            string lane=s.delay;
            if(n==1&&lane==s.execute[0]&&s.execute.Length>1&&a!="Viper")lane=s.execute[1];
            if(a=="Viper")return new Play(new[]{s.execute[0]},"Reativa se colocado");
            return new Play(new[]{lane},"Se ainda disponível");
        }
        internal static void Test(){
            if(kits.Length!=11||sites.Length!=28||sites.Select(s=>s.map).Distinct().Count()!=13||Get("Clove").count!=2||Get("Sage")!=null)throw new Exception("Catálogo tático");
            foreach(var s in sites)foreach(var k in kits)for(int n=0;n<=k.count;n++)for(int phase=0;phase<4;phase++){
                var p=Plan(s,k,phase,n);
                var cue=Timing(s,k,phase,p);
                if(String.IsNullOrWhiteSpace(cue)||String.IsNullOrWhiteSpace(s.signal)||cue.Length>80||(p.early&&n<2))throw new Exception("Momento da smoke");
                if(p.zones.Length>n||p.zones.Distinct().Count()!=p.zones.Length||k.hints.Length!=4)throw new Exception("Limite de cargas");
            }
            foreach(var s in sites)foreach(var k in kits.Where(x=>new[]{"Clove","Omen","Brimstone","Astra","Miks"}.Contains(x.agent))){
                foreach(int i in new[]{0,1})if(Plan(s,k,i,k.count).zones.SequenceEqual(Plan(s,k,i+2,k.count).zones))
                    throw new Exception("Fase repetida "+s.map+s.letter);
            }
            var lotus=For("Lotus")[0];
            if(!Plan(lotus,Get("Clove"),0,2).early||Plan(lotus,Get("Clove"),0,1).early||Plan(lotus,Get("Cypher"),0,2).early)throw new Exception("Início de ronda");
            var b=For("Lotus")[1];
            if(Plan(b,Get("Clove"),1,3).zones.Length!=2||Plan(b,Get("Brimstone"),1,3).zones.Length!=3)throw new Exception("Lotus B");
        }
    }
}