# RoundView

Painel de consulta para VALORANT em Windows 10 e 11 com .NET Framework 4.8.

## Instalar

1. Fecha o VALORANT e o RoundView. Transfere [RoundView.exe](https://github.com/Jose-Fernandes-Mourinho/RoundView/releases/latest/download/RoundView.exe) com sessão iniciada no GitHub.
2. Abre o executável e confirma a instalação. O instalador integra o painel e o gestor de arranque. Se necessário, pede ao WinGet para instalar o GitHub CLI. Segue a autenticação no navegador para permitir o acesso às versões privadas.
3. O painel abre no segundo monitor e arranca com o Windows. Para o reabrir, usa o atalho **RoundView Auto**. F11 alterna o ecrã inteiro. Esc fecha a aplicação.

O ZIP da versão contém o mesmo executável e este guia. O ZIP do código é para desenvolvimento. A instalação e o funcionamento do painel dispensam scripts. Se faltar o WinGet, instala [GitHub CLI](https://cli.github.com/) e volta a abrir o executável.

## Desbloqueios

Com o jogo em primeiro plano e fora da partida, o painel tenta ler a confirmação de desbloqueio e o nome do agente em zonas centrais do ecrã. Reconhece mensagens em português e inglês. A deteção depende da disposição do jogo, do idioma instalado para o OCR do Windows e do tempo visível. Não consulta o inventário da conta. Uma compra anterior ou uma notificação que desapareça depressa pode passar despercebida. Para corrigir, usa o botão direito no painel e seleciona o agente. As escolhas manuais bloqueadas prevalecem.

## Atualizações

O gestor consulta a última versão estável do repositório ao abrir e de quatro em quatro horas, adiando a instalação enquanto o Valorant estiver a correr. Confirma o identificador do repositório, compara a versão e a soma SHA-256, testa o novo executável e guarda uma cópia da memória antes de mudar de versão. Sem acesso ao GitHub, mantém o programa local e volta a tentar mais tarde.

As somas verificam a integridade dos downloads. Não substituem uma assinatura independente. Restringe a publicação de versões a pessoas de confiança. O gestor de arranque é separado da aplicação. Para atualizar o próprio gestor, volta a abrir o executável transferido da versão mais recente.

Para recuperar a versão anterior, fecha a aplicação e o Valorant e executa:

```powershell
& "$env:LOCALAPPDATA\RoundView\RoundViewLauncher.exe" --rollback
```

O gestor ignora a versão revertida até haver uma versão superior.

## Memória e privacidade

- `%LOCALAPPDATA%\RoundView\Data\memory.txt` guarda os identificadores dos agentes e respetivos estados.
- `PLAYED` indica um agente encontrado nos registos de jogo. `VISION` indica reconhecimento visual de desbloqueio, seleção de agentes ou confirmação manual. `BLOCKED` impede que a aprendizagem automática volte a sugerir esse agente.
- A primeira instalação importa `%LOCALAPPDATA%\RoundViewV7\memory.txt` se a nova pasta ainda não tiver memória. O original fica intacto. A memória pertence ao utilizador do Windows e pode misturar contas de jogo.
- `Backups` contém cópias anteriores à migração e às atualizações. `Versions` guarda os executáveis e `updates.log` regista o resultado das atualizações. Estes dados ficam fora do repositório.
- O programa consulta o registo local do jogo. Durante a procura da seleção e de desbloqueios, lê pequenas regiões do ecrã quando o jogo está em primeiro plano. Não guarda nem envia capturas. Consulta a [Valorant API](https://valorant-api.com/) para obter o catálogo e os minimapas.
- O reconhecimento depende do idioma, resolução, disposição e versão do cliente. A memória é uma estimativa. As marcações representam zonas aproximadas. Os mapas novos podem ainda não ter guias.

## Compilação e publicação

Executa `.\Build.ps1` com Windows PowerShell 5.1. Os testes usam pastas temporárias com dados fictícios. Para publicar uma alteração, aumenta o número em `VERSION` no formato `1.0.1` e envia a alteração com o código para `main`. O [processo Windows](https://github.com/Jose-Fernandes-Mourinho/RoundView/actions) compila e testa antes de criar a versão. As etiquetas já existentes não são substituídas.

RoundView é um projeto independente. VALORANT e os respetivos elementos gráficos pertencem à Riot Games. Não existe patrocínio nem aprovação da Riot Games.
