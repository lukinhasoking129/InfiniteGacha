# Validação v0.67.0 — 01/10/2026

## Resultados comprovados

- `guarded-suite-20261001-111442.json`: **31 métodos aprovados com exit 0**,
  **1 interrompido** (V056/P21). Execução sequencial com `-nographics`.
  Não representa aprovação de toda a suíte ou das telas.
- V067: **91 verificações**. Conta criada com inicializadores de produção
  em disco temporário; política de páginas/ações, skip sem recompensa/RNG,
  retomada, persistência, legado e PT-BR/EN.
- Principal legado: **505 verificações**. V066: 633; V065: 154; V064: 99;
  V062: 299; localização V047: 8.252. Valores dos logs, não estimativas.
- P02 golden antes `HostChecks/20261001-105712-V0454GoldenMasterChecks-RunBatch/`
  e depois `HostChecks/20261001-111728-V0454GoldenMasterChecks-RunBatch/`:
  **5 andares e replays (1, 2, 5, 10, 20)**, 10 entradas, 188 golpes.
  Hashes históricos preservados; não regravados para aprovar esta versão.
- Bot fresco `HostChecks/20261001-132521-V054HeadlessChecks-RunFreshBatch/`:
  **57 checks, exit 0**, abertura → invocação → construção → equipe →
  andares 1–4 → síntese/skill/social → gancho 5 → conclusão/reload.
  Inicialização real; sem fixture injetada ou atribuição direta de etapa.
  Seed 810, mortalidade real versão 1, **1.152 ticks** de combate.
- Bot atualizado `HostChecks/20261001-132732-V054HeadlessChecks-RunFreshBatch/`:
  **65 asserts passaram** (inclui criação/playback/checksum dos quatro
  replays), registro `headless-results.txt`, marcador `V054_HEADLESS_PASS 65`
  em `unity.log`. **Exit 125**: a saída da Unity foi interrompida pelo
  watchdog aos 32,25 s. Não é uma execução integral aprovada.
- Nenhum `error CS` ou `warning CS` encontrado nos dois logs finais (bot
  atualizado/build). Houve mensagens da licença e shader não suportado em
  headless; isso não é prova de build com 0 avisos.
- Save externo **46**, sem campo novo. Save e backup pessoais não alterados;
  SHA-256 de ambos: `00BFB02B578063CEE087C005D0965F25B3E28E107DD2D1AA44AB4ADF2AC35D2A`.
- Pastas de arte protegidas e dependências não modificadas.

## Bot: limites e tentativas preservadas

As três primeiras execuções frescas perderam a defesa do andar 4: dupla
original, dupla defendendo posição e grupo de quatro defendendo posição.
Isso é registrado, não descartado como flake. A execução aprovada usa
ordem automática e reforça a equipe com duas invocações comuns **pagas
com ouro de recompensas anteriores**. Nenhum ajuste de simulação ou
balanceamento foi feito para obter a vitória.

`fresh-floor-attempts.csv` usa colunas, nesta ordem (sem cabeçalho legado):
UTC, andar, ticks, fase, dificuldade do mundo, integridade do objetivo.
`fresh-defeat-*.json` preserva snapshots de duas derrotas; os logs das
três tentativas estão em HostChecks. Validação limitada à seed 810;
não certifica ausência de softlock em todos os mundos nem equilíbrio da
defesa. O bot confirma ações compartilhadas com a UI, não mede usabilidade,
tempo humano até o combate, FPS ou GC/frame.

## Não aprovados / não medidos

| Verificação | Estado | Evidência / motivo |
| --- | --- | --- |
| PlayMode gráfico PC | [pendente] | Watchdog encerrou primeira tentativa; dono pediu não repetir |
| Fluxo natural pelo botão Novo Jogo, mouse/toque | [parcial] | Runner preparado/compilado, não concluído graficamente |
| Capturas gate/skip, layout e truncamento | [pendente] | Nenhuma captura aprovada nesta versão |
| P21 integral / economia | [parcial] | `20261001-112803-V056DomainChecks-RunBatch`, exit 125 por memória |
| Build Windows | [pendente] | `20261001-133145-InfiniteGachaBuild-BuildWindowsBatch`, exit 125 aos 32,73 s, antes do BuildReport |
| DEMO exportada/rodada do zero | [pendente] | Mesma cena inicial auditada, sem artefato/execução interativa novos |
| Android/iOS | [não validado em dispositivo] | Sem aparelho disponível; sem Mac/Apple Developer |
| Desempenho do executável / FPS | [pendente] | Não medido nesta tarefa |

## Segurança

Guard sem relaxar: **2 workers**, BelowNormal, **4.096 MB** de RAM livre,
memória comprometida ≤**80%**, Unity privada ≤**5.120 MB**, tempo limitado.
CSV por execução em `HostChecks/*/host.csv`; resultado do processo em
`result.json`. Não inferir causa para a tela azul anterior. Não encerrar
aplicativos do dono ou iniciar novos jobs após os stops desta entrega.
Arquivos de build antigos não são apresentados como v0.67 funcional.

## Reproduzir depois

`Tools/ValidateTutorialFlow.ps1 -CoreOnly` roda os centrais/goldens e o bot
fresco. Sem `-CoreOnly`, roda todos os métodos de domínio e o P21. Somente
com autorização/margem para renderização, `-IncludeUI` executa os bots PC
e TouchSim e produz capturas reais; `-BuildWindows -BuildDemo` exporta os
players. `-NoGraphicsBuild` é uma opção explícita, não certificação visual.
Todos usam store temporário e a flag QA; a DEMO apresentada ao público
deve rodar **sem** `-infiniteGachaValidation`.
