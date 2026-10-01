# Auditoria de entradas — tutorial padrão

01/10/2026. Escopo: navegação e inicialização, sem novas mecânicas ou alteração de balanceamento.

## Causa raiz

`TutorialRules.Stage` cobre o prólogo legado. `FtueRules.InitializeNew` marca esse prólogo como concluído **para não executar dois tutoriais**. Uma conta nova usa `FtueState`; considerar apenas `tutorialCompleted`/`Stage` libera tudo antes da abertura. A correção é uma política de navegação que consulta o FTUE ativo primeiro e conserva o prólogo para saves legados, não reativar o combate antigo.

## Portas verificadas

| Entrada | Comportamento anterior | Tratamento |
| --- | --- | --- |
| Abas `NexusNavigationUI.Initialize` → `Show` | Livre para todas as páginas | Gate central antes de esconder/mudar qualquer página; rótulo de bloqueio, abas ainda clicáveis |
| Base `QuickBar`: Invocar, Heróis, Itens, Preparar, Torre, Loja | Direto para `Show` | Mesma política + indicação no botão |
| Base `QuickBar`: Construir e Síntese | Não passavam por `Show` | Gate de ação; durante construção guiada somente a Câmara pode consumir o presente |
| Clique em construção → `OpenSelectedBuilding` | Funções diretas (treino, avanço, pesquisa, etc.) | Gate por função/destino antes de executar qualquer ramo |
| Staff, coletar, melhorar, mover, demolir | Atalhos diretos com gastos/alterações | Gate de função; selecionar e olhar a base continua permitido |
| Gerência de base, Memórias e dungeons públicas | Podiam abrir sem navegação | Revalidação na entrada pública |
| Artesanato, alquimia, pesquisa, replay | Modais independentes | Revalidação na abertura |
| `ExpeditionController.StartOrResume` e variantes diária/exploração/replay inicial | Não dependiam da página atual | Revalidação antes de criar missão; retomar missão existente não fica bloqueado |
| Invocação paga de heróis e itens / seletor de altar | Podiam gastar o acolhimento antes da cerimônia guiada | Gate antes de gastar ou mudar para itens; a primeira chamada continua pelo comando FTUE já existente |
| Resultados da invocação / seleção de morador → detalhes 3D | Inspeção de um herói | Mantida: leitura não avança tutorial nem abre Torre |
| Preparar → Montar equipe, escolher heróis / recomendações | Atalhos de páginas | Passam por `Show`; permitido a partir da etapa de equipe |
| `NexusStartupUI.NewGame` → reload → AutoEnter | Já cria FTUE, mas navegação ignorava | Preservado e testado pelo botão real, sem trocar fixture/stage no bot novo |
| `GachaDemo` (cena 0 do build normal e DEMO) | Mesmo fluxo acima | Tutorial obrigatório por padrão; define DEMO só limita o teto de andares, não pula FTUE |
| `CharacterVisualSlice` (cena 1) | Laboratório de arte, não front-end de campanha | Não modificado; não há navegação do menu normal para começar campanha ali |
| `-infiniteGachaValidation`, probes/capturas/benchmark | Criam fixtures concluídas para QA | Exceção explícita de validação, fora do caminho normal; mantida para goldens antigos |
| `FtueDemoSmokeProbe -p14DemoSmoke` | Testa apenas teto/CTA usando fixture | Não é prova de tutorial; novo smoke de conta fresca separado |
| Diálogos automáticos do mundo | Podiam sobrepor a abertura em contas procedurais | Adiados na apresentação durante FTUE; fila/conteúdo não descartados |

## Liberação monotônica

- Base acessível sempre; abertura aparece automaticamente após Novo Jogo.
- Altar a partir da primeira chamada; invocações pagas somente depois da cerimônia de acolhimento.
- Heróis, Preparar e equipe a partir da etapa de equipe.
- Torre após confirmar equipe; permanece acessível para obter suprimentos se treino não revelar habilidade.
- Itens após o primeiro andar; Loja/funções avançadas na etapa de subida.
- Concluir ou **confirmar** Pular tutorial libera todos. Cancelar não muda estado. Ajuda permite retomar do ponto salvo.

Não há flag de produção/trailer para pular automaticamente. `INFINITE_GACHA_DEMO` **não é** tal flag. A flag de QA `-infiniteGachaValidation` não deve ser usada para apresentar o primeiro contato ao público.
