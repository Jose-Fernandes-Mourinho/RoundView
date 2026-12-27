# RoundView

Painel de consulta para VALORANT em Windows 10 e 11 com .NET Framework 4.8.

## Instalação manual

A partir da versão 1.2.0 o RoundView não pesquisa, descarrega ou instala novas versões do programa. O painel dispensa o GitHub CLI e a autenticação no GitHub. O catálogo de agentes e os minimapas continuam a ser obtidos da Valorant API.

Se o Windows apresentar um alerta, mantém o ficheiro em quarentena. Não autorizes a execução nem adiciones exclusões. Desativa o arranque da versão antiga e verifica o dispositivo antes de instalar.

Para instalar ou mudar de versão, fecha o jogo e o painel. Usa o ficheiro RoundView.exe da [versão escolhida](https://github.com/Jose-Fernandes-Mourinho/RoundView/releases). O instalador guarda uma cópia da memória e aponta os atalhos RoundView Auto do ambiente de trabalho e do arranque diretamente para o painel. F11 alterna o ecrã inteiro e Esc fecha a aplicação.

O instalador não executa nem apaga o gestor antigo. Os ficheiros anteriores, incluindo os registos, podem permanecer no disco. O instalador não desinstala programas de terceiros.

## Quando usar a smoke

A linha colorida de cada site indica o sinal para agir. São sugestões de leitura da ronda. O programa não escuta o jogo, não deteta adversários e não controla a contagem decrescente.

- **Barreira** significa lançar assim que a barreira cair, apenas na jogada combinada. Em Lotus A, com duas cargas ou mais e um plano para disputar Rubble, A1 fecha Root no início. Sem essa jogada, ignora A1. A2 fecha Main quando os atacantes avançam.
- **Contacto** significa esperar por pressão real na entrada indicada. Se vierem só de um lado, cobre apenas esse lado. Prepara estrelas, jaulas ou o orbe antes de os ativares.
- **Entrada** significa sincronizar a smoke com o avanço da equipa. A visão já deve estar cortada quando o primeiro aliado se expõe.
- **Retake e desarme** distinguem a travessia em grupo da cobertura do toque na Spike.
- **Rotação** significa guardar a carga até aparecer pressão pela rota marcada após o plant.

## Smokes e cobertura

Cada linha A, B ou C é uma jogada alternativa. Usa Todos para consultar o mapa completo ou escolhe um site para filtrar os quatro painéis. A1 e A2 são as duas prioridades para A. O contador indica quantas cargas a jogada usa face ao limite selecionado. Limpa e Vigia assinalam ângulos para a equipa, sem gastar uma smoke.

O painel aplica o máximo da habilidade base do agente reconhecido. Os botões de cargas permitem indicar um valor inferior. A escolha manual mantém-se até mudares o agente, mapa ou limite. Não há leitura das cargas atuais, combustível, posição da Spike, alcance ou tempo de recarga. As quatro situações são alternativas, sem soma de cargas entre elas.

| Agente | Habilidade | Máximo |
| --- | --- | --- |
| Clove | Ruse | 2 |
| Omen | Dark Cover | 2 |
| Brimstone | Sky Smoke | 3 |
| Astra | Nebula | 2, requer estrelas |
| Miks | Waveform | 2 |
| Viper | Poison Cloud | 1 orbe reutilizável onde foi colocado |
| Harbor | Cove | 1 |
| Jett | Cloudburst | 2 |
| Cypher | Cyber Cage | 2 jaulas |
| Neon | Fast Lane | 1 corredor |
| Phoenix | Blaze | 1 parede |

## Posição e orientação

As miras usam pontos próprios por mapa, site e fase na imagem sem rotação, em milésimos da largura e da altura. Os nomes do catálogo servem de legenda. A vista por fase põe o lado defensor em baixo na defesa e retake, e o atacante em baixo no ataque e pós-plant. Em Fracture a referência atacante é a entrada sul. O botão de vista fixa um lado nos quatro mapas. Girar 90° roda a imagem, as miras e as legendas em conjunto, mantendo o texto horizontal. Não há leitura da direção da câmara.

Seleciona A, B ou C para ampliar. A cruz branca marca o centro sugerido. O disco usa o raio máximo aproximado da habilidade e a escala do minimapa. Os quadrados marcam referências de passagem para paredes. O disco de Cyber Cage mostra a base do cilindro. Para habilidades de lançamento, a mira marca o destino pretendido. A trajetória depende da tua posição. O plano de retake tenta cortar a linha do atacante que ficou recuado. O pós-plant atrasa o reforço antes da entrada. Não tapes a linha da tua equipa para a Spike. Em situações dependentes da posição real do plant ou do orbe já colocado, aparece uma indicação sem mira fixa.

Para ajustar após um teste em personalizada, segura Shift e arrasta a cruz. Ctrl + clique na cruz repõe o ponto. Um sinal + identifica ajustes locais. As alterações ficam em Data/view-v1.txt, separadas por mapa, agente, site, fase e alvo. Não afetam a memória dos agentes.

Nas portas medidas, o traço marca a abertura. A mira avança para o lado da ameaça até o disco cobrir os dois extremos com uma pequena margem. Com Ruse, uma abertura estreita permite colocar o centro mais para dentro do corredor do que uma abertura larga. Um traço laranja indica que o diâmetro não chega para cobrir a abertura com essa margem. Vigia a folga. Ângulos sem porta medida têm uma referência fixa, sem traço. Ajustar uma mira manualmente também oculta o traço.

Exemplos para Clove

- Em Bind A, defende Short ou Bath quando houver pressão. Ao entrar, fecha Heaven e Lamps. No retake, isola o cruzamento de Short apenas se o atacante estiver recuado. Após plantar, corta o reforço de CT se vier para Lamps.
- Em Ascent B, bloqueia Main na defesa. No ataque, fecha Market e CT antes do primeiro duelo. Se o adversário segurar de longe, corta a linha das escadas de Main no retake. Com a Spike plantada, atrasa a rotação na curva de CT.

O cálculo usa os minimapas em planta. Não modela altura, chão inclinado, caixas, portas abertas ou fechadas e colisões da habilidade. Verifica a altura antes de confirmar Heaven ou Rafters. A posição e eficácia das smokes não foram verificadas em partidas.

### Referências de jogo

- [Minimapa de Bind](https://valkd.com/en/maps/bind), [jogadas em Bind](https://road2radiant.pro/en/guides/maps/bind) e [entradas de Ascent](https://playerassist.com/valorant-best-smoke-spots-ascent/)
- [Fracture](https://road2radiant.pro/en/guides/maps/fracture), [Breeze](https://road2radiant.pro/en/guides/maps/breeze), [Haven](https://road2radiant.pro/en/guides/maps/haven), [Lotus](https://road2radiant.pro/en/guides/maps/lotus), [Sunset](https://road2radiant.pro/en/guides/maps/sunset) e [Corrode](https://road2radiant.pro/en/guides/maps/corrode)
- [Raio de Ruse](https://wiki.playvalorant.com/en-us/Ruse), [Dark Cover](https://wiki.playvalorant.com/en-us/Dark_Cover), [Sky Smoke](https://wiki.playvalorant.com/en-us/Sky_Smoke) e [Cyber Cage](https://wiki.playvalorant.com/en-us/Cyber_Cage)

- [Abertura em Lotus](https://www.oneesports.gg/valorant/best-smokes-on-valorant-map-lotus/) e [timing da equipa](https://upforge.gg/blog/valorant-smoke-timing-team-action)

- [Tipos de cobertura e cargas](https://wiki.playvalorant.com/en-us/Smokes)
- [Guias de ataque e defesa nos 13 mapas](https://turbosmurfs.gg/article/valorant-essential-tips-and-tricks-to-place-smokes)
- [Função do controlador](https://mobalytics.gg/blog/valorant/controller-guide-tips-tricks-responsibilities/) e [jogo após plantar](https://bo3.gg/valorant/articles/how-to-play-post-plant-in-valorant-positioning-and-utility-after-the-spike)
- [Viper](https://mobalytics.gg/valorant/agent/viper/guide/7), [Harbor](https://playvalorant.com/en-us/agents/harbor/) e [Cypher](https://playvalorant.com/en-gb/agents/cypher/)
- [Zonas e coordenadas](https://valorant-api.com/v1/maps)

As prioridades são sugestões adaptadas para o painel. A eficácia depende das posições, da composição e do plano da equipa.

## Desbloqueios

Com o jogo em primeiro plano e fora da partida, o painel tenta ler a confirmação de desbloqueio e o nome do agente em zonas centrais do ecrã. Reconhece mensagens em português e inglês. A deteção depende da disposição do jogo, do idioma instalado para o OCR do Windows e do tempo visível. Não consulta o inventário da conta. Uma compra anterior ou uma notificação que desapareça depressa pode passar despercebida. Para corrigir, usa o botão direito no painel e seleciona o agente. As escolhas manuais bloqueadas prevalecem.

## Memória e privacidade

- `%LOCALAPPDATA%\RoundView\Data\memory.txt` guarda os identificadores dos agentes e respetivos estados.
- `PLAYED` indica um agente encontrado nos registos de jogo. `VISION` indica reconhecimento visual de desbloqueio, seleção de agentes ou confirmação manual. `BLOCKED` impede que a aprendizagem automática volte a sugerir esse agente.
- A primeira instalação importa `%LOCALAPPDATA%\RoundViewV7\memory.txt` se a nova pasta ainda não tiver memória. O original fica intacto. A memória pertence ao utilizador do Windows e pode misturar contas de jogo.
- `Backups` contém cópias anteriores à migração e às instalações manuais. Estes dados ficam fora do repositório.
- O programa consulta o registo local do jogo. Durante a procura da seleção e de desbloqueios, lê pequenas regiões do ecrã quando o jogo está em primeiro plano. Não guarda nem envia capturas. Consulta a [Valorant API](https://valorant-api.com/) para obter o catálogo e os minimapas.
- O reconhecimento depende do idioma, resolução, disposição e versão do cliente. A memória é uma estimativa. As marcações representam zonas aproximadas. Os mapas novos podem ainda não ter guias.

## Verificação dos minimapas

O teste opcional em `tests/MapGeometry.cs` verifica os centros e as extremidades das aberturas nos 13 PNG originais, sem rotação. Aceita nomes como `Bind.png` ou o identificador sem hífen usado na pasta Cache. A verificação usa a cor e a transparência dos píxeis. Um mapa redesenhado requer revisão visual. Para executar numa consola de desenvolvimento com o compilador C# do .NET Framework, usa uma pasta de minimapas completa.

```powershell
csc.exe /nologo /codepage:65001 /r:System.Drawing.dll /out:MapGeometry.exe src\Tactics.cs tests\MapGeometry.cs
.\MapGeometry.exe "$env:LOCALAPPDATA\RoundView\Cache"
```

## Compilação e publicação

Executa `.\Build.ps1` com Windows PowerShell 5.1. Os testes usam pastas temporárias com dados fictícios. Para publicar uma alteração, aumenta o número em `VERSION` no formato `1.2.1` e envia a alteração com o código para `main`. O [processo Windows](https://github.com/Jose-Fernandes-Mourinho/RoundView/actions) compila e testa antes de criar a versão. As etiquetas já existentes não são substituídas.

RoundView é um projeto independente. VALORANT e os respetivos elementos gráficos pertencem à Riot Games. Não existe patrocínio nem aprovação da Riot Games.
