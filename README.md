# RoundView

Painel de consulta para VALORANT em Windows 10 e 11, pensado para um segundo monitor vertical.

## Primeira instalação pelo código

Fecha o Valorant e o RoundView. Descarrega o [ZIP do projeto](https://github.com/Jose-Fernandes-Mourinho/RoundView/archive/refs/heads/main.zip), extrai e abre o Windows PowerShell na pasta onde está `Setup.ps1`. Depois de reveres os scripts, executa o comando abaixo. A opção RemoteSigned só se aplica a este processo. Se o Windows impedir a execução de ficheiros transferidos, verifica a origem e desbloqueia o ZIP nas Propriedades antes de extrair.

```powershell
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File .\Setup.ps1
```

O instalador procura o GitHub CLI, pede a instalação pelo WinGet se necessário e abre a autenticação caso não tenhas sessão iniciada. Compila o código localmente, testa o pacote e instala a aplicação. Funciona mesmo antes da primeira publicação.

## Instalação alternativa por versão publicada

1. Fecha o jogo. Instala o [GitHub CLI](https://cli.github.com/) e inicia sessão com `gh auth login --hostname github.com --web --git-protocol https`. O computador precisa de acesso de leitura ao repositório privado.
2. Descarrega [RoundView.zip](https://github.com/Jose-Fernandes-Mourinho/RoundView/releases/latest/download/RoundView.zip) e [SHA256SUMS.txt](https://github.com/Jose-Fernandes-Mourinho/RoundView/releases/latest/download/SHA256SUMS.txt). Verifica a soma de verificação com `Get-FileHash .\RoundView.zip` e extrai o ZIP.
3. Na pasta extraída, abre o Windows PowerShell 5.1 e executa `.\Install.ps1`. Não são necessários privilégios de administrador.

O instalador cria atalhos no ambiente de trabalho e no arranque da tua sessão. Usa **RoundView Auto** para abrir o painel. O botão direito permite corrigir a lista de agentes. F11 alterna o ecrã inteiro e Esc fecha a aplicação.

## Atualizações

O gestor consulta a última versão estável do repositório ao abrir e de quatro em quatro horas, adiando a instalação enquanto o Valorant estiver a correr. Confirma o identificador do repositório, compara a versão e a soma SHA-256, testa o novo executável e guarda uma cópia da memória antes de mudar de versão. Sem acesso ao GitHub, mantém o programa local e volta a tentar mais tarde.

As somas verificam a integridade dos downloads. Não substituem uma assinatura independente. Restringe a publicação de versões a pessoas de confiança. O gestor de arranque é separado da aplicação. Para atualizar o próprio gestor, volta a executar o instalador da última versão.

Para recuperar a versão anterior, fecha a aplicação e o Valorant e executa:

```powershell
& "$env:LOCALAPPDATA\RoundView\RoundViewLauncher.exe" --rollback
```

O gestor ignora a versão revertida até haver uma versão superior.

## Memória e privacidade

- `%LOCALAPPDATA%\RoundView\Data\memory.txt` guarda os identificadores dos agentes e respetivos estados.
- `PLAYED` indica um agente encontrado nos registos de jogo. `VISION` indica reconhecimento visual ou seleção manual. `BLOCKED` impede que a aprendizagem automática volte a sugerir esse agente.
- A primeira instalação importa `%LOCALAPPDATA%\RoundViewV7\memory.txt` se a nova pasta ainda não tiver memória. O original fica intacto. A memória pertence ao utilizador do Windows e pode misturar contas de jogo.
- `Backups` contém cópias anteriores à migração e às atualizações. `Versions` guarda os executáveis e `updates.log` regista o resultado das atualizações. Estes dados ficam fora do repositório.
- O programa consulta o registo local do jogo. Durante a procura da seleção, lê pequenas regiões do ecrã quando o jogo está em primeiro plano. Não guarda nem envia capturas. Consulta a [Valorant API](https://valorant-api.com/) para obter o catálogo e os minimapas.
- O reconhecimento depende do idioma, resolução, disposição e versão do cliente. A memória é uma estimativa. As marcações representam zonas aproximadas. Os mapas novos podem ainda não ter guias.

## Compilação e publicação

Executa `.\Build.ps1` com Windows PowerShell 5.1. Os testes usam pastas temporárias com dados fictícios. Para publicar uma alteração, aumenta o número em `VERSION` no formato `1.0.1` e envia a alteração com o código para `main`. O [processo Windows](https://github.com/Jose-Fernandes-Mourinho/RoundView/actions) compila e testa antes de criar a versão. As etiquetas já existentes não são substituídas.

RoundView é um projeto independente. VALORANT e os respetivos elementos gráficos pertencem à Riot Games. Não existe patrocínio nem aprovação da Riot Games.
