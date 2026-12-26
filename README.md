# RoundView

Painel de consulta para VALORANT em Windows 10 e 11 com .NET Framework 4.8.

## Instalação manual

A partir da versão 1.2.0 o RoundView não pesquisa, descarrega ou instala novas versões do programa. O painel dispensa o GitHub CLI e a autenticação no GitHub. O catálogo de agentes e os minimapas continuam a ser obtidos da Valorant API.

Se o Windows apresentar um alerta, mantém o ficheiro em quarentena. Não autorizes a execução nem adiciones exclusões. Desativa o arranque da versão antiga e verifica o dispositivo antes de instalar.

Para instalar ou mudar de versão, fecha o jogo e o painel. Usa o ficheiro RoundView.exe da [versão escolhida](https://github.com/Jose-Fernandes-Mourinho/RoundView/releases). O instalador guarda uma cópia da memória e aponta os atalhos RoundView Auto do ambiente de trabalho e do arranque diretamente para o painel. F11 alterna o ecrã inteiro e Esc fecha a aplicação.

O instalador não executa nem apaga o gestor antigo. Os ficheiros anteriores, incluindo os registos, podem permanecer no disco. O instalador não desinstala programas de terceiros.

## Desbloqueios

Com o jogo em primeiro plano e fora da partida, o painel tenta ler a confirmação de desbloqueio e o nome do agente em zonas centrais do ecrã. Reconhece mensagens em português e inglês. A deteção depende da disposição do jogo, do idioma instalado para o OCR do Windows e do tempo visível. Não consulta o inventário da conta. Uma compra anterior ou uma notificação que desapareça depressa pode passar despercebida. Para corrigir, usa o botão direito no painel e seleciona o agente. As escolhas manuais bloqueadas prevalecem.

## Memória e privacidade

- `%LOCALAPPDATA%\RoundView\Data\memory.txt` guarda os identificadores dos agentes e respetivos estados.
- `PLAYED` indica um agente encontrado nos registos de jogo. `VISION` indica reconhecimento visual de desbloqueio, seleção de agentes ou confirmação manual. `BLOCKED` impede que a aprendizagem automática volte a sugerir esse agente.
- A primeira instalação importa `%LOCALAPPDATA%\RoundViewV7\memory.txt` se a nova pasta ainda não tiver memória. O original fica intacto. A memória pertence ao utilizador do Windows e pode misturar contas de jogo.
- `Backups` contém cópias anteriores à migração e às instalações manuais. Estes dados ficam fora do repositório.
- O programa consulta o registo local do jogo. Durante a procura da seleção e de desbloqueios, lê pequenas regiões do ecrã quando o jogo está em primeiro plano. Não guarda nem envia capturas. Consulta a [Valorant API](https://valorant-api.com/) para obter o catálogo e os minimapas.
- O reconhecimento depende do idioma, resolução, disposição e versão do cliente. A memória é uma estimativa. As marcações representam zonas aproximadas. Os mapas novos podem ainda não ter guias.

## Compilação e publicação

Executa `.\Build.ps1` com Windows PowerShell 5.1. Os testes usam pastas temporárias com dados fictícios. Para publicar uma alteração, aumenta o número em `VERSION` no formato `1.2.1` e envia a alteração com o código para `main`. O [processo Windows](https://github.com/Jose-Fernandes-Mourinho/RoundView/actions) compila e testa antes de criar a versão. As etiquetas já existentes não são substituídas.

RoundView é um projeto independente. VALORANT e os respetivos elementos gráficos pertencem à Riot Games. Não existe patrocínio nem aprovação da Riot Games.
