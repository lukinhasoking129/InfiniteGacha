# v0.67.0 — tutorial por padrão

Estado em 01/10/2026. Resultados de execução em `HostChecks/` e `SUITE.md`.

- [validado] Branch `feat/tutorial-fluxo-padrao`; checkpoint recuperável
  `checkpoint-pre-v067-tutorial` aponta para v0.66.0 (94b679a).
- [validado] Auditoria das entradas em `AUDITORIA-ENTRADAS.md`; identificada
  distinção entre TutorialStage legado e FTUE das contas novas.
- [validado] Testes de domínio: inicialização real de conta fresca, liberação
  por etapa, bloqueio anterior à equipe, skip sem RNG/recompensa, retomada,
  save/reload e tabelas PT-BR/EN. Não equivale a teste visual de UI.
- [parcial] Bloqueio suave implementado nas abas, atalhos da Base, funções
  independentes e entradas públicas de missão/invocação; indicadores são
  atualizados por mudança de etapa/ação, sem varrer hierarquia continuamente.
- [parcial] Pular tutorial com confirmação implementado na abertura, guia
  e modal de bloqueio. Cancelar não muda progresso. Runner de PlayMode
  usa raycast/pointer real, mas execução gráfica não foi concluída.
- [parcial] Bot de conta nova pelo botão real Novo Jogo preparado; execução
  PlayMode interrompida antes de prova completa. Não foi usado como PASS.
- [validado] Bot headless a partir da inicialização real de conta nova
  completou abertura, chamada, construção, equipe, andares 1–4, síntese,
  descoberta de habilidade, social e gancho do 5. A defesa usa duas
  invocações comuns pagas pelas recompensas; sem recursos/vitórias falsos.
  A tentativa inicial com dupla perdeu, preservada como evidência. Não
  modificar balanceamento para fazer a fixture passar.
- [parcial] Replays das quatro missões frescas: os oito asserts passaram
  (65 checks totais), mas o watchdog encerrou a Unity na saída. Não contar
  esse processo como execução integral aprovada; o bot anterior tem 57
  checks e exit 0. Ver distinção em `SUITE.md`.
- [validado] 31 métodos de domínio com exit 0, inclusive as 505 verificações
  legadas; V067: 91 verificações. P02 antes/depois: mesmos hashes históricos,
  sem regravar goldens. Nenhum erro/aviso de compilação C# nos logs finais.
- [parcial] Suíte integral: P21/V056 interrompido pelo limite de memória,
  sem resultado completo. Não há certificação global da suíte.
- [pendente] Build Windows v0.67: tentativa sem gráficos interrompida pelo
  watchdog antes do BuildReport. DEMO não gerada nesta entrega. Não foi
  certificada a condição de 0 erros/0 avisos no build.
- [pendente] Capturas do bloqueio e confirmação, teste visual PC/toque,
  layout/truncamento e sequência completa por interface.
- [pendente] Execução interativa da DEMO a partir de slot vazio. Ela não
  possui flag automática de skip; a flag DEMO só limita o conteúdo.
- [validado] Save externo continua em 46; a versão de conteúdo é 0.67.0.
  Não resetar/apagar o save pessoal para testar Novo Jogo.
- [validado] SHA-256 do save pessoal e backup permanece
  `00BFB02B578063CEE087C005D0965F25B3E28E107DD2D1AA44AB4ADF2AC35D2A`.
- [validado] Nenhum arquivo nas pastas de arte protegidas editado, nenhum
  pacote instalado. Capturas/checkpoints anteriores não substituídos.
- [pendente] Android/iOS [não validado em dispositivo]. Simulação de toque
  no Windows, quando rodada, não substitui esses dispositivos.

## Segurança e limite desta entrega

Primeira tentativa gráfica: `HostChecks/20261001-111039-V067PlayModeChecks-RunBatch/`.
Watchdog encerrou o processo Unity aos 37,84 s: memória comprometida 81%,
limite 80%. Não houve declaração de causa para a tela azul anterior, nem
relaxamento da proteção. O dono pediu **continuar sem testes gráficos**.
Nenhuma captura é inventada; a aprovação visual fica pendente.
P21 e build sem gráficos também ultrapassaram a margem. Nenhuma nova
Unity/Blender será iniciada nesta entrega depois dessas interrupções.

## Como testar em 5 passos (quando houver margem no PC)

1. Preserve seu slot atual; use uma cópia do projeto com save isolado ou
   o runner de validação. Não aperte Novo Jogo sobre sua campanha pessoal.
2. Execute `Tools/ValidateTutorialFlow.ps1 -CoreOnly` para domínio, goldens
   e bot fresco. Sem `-CoreOnly`, inclui o P21 e toda a suíte de domínio.
3. Execute `V067PlayModeChecks.RunBatch` pelo runner guardado: o bot clica
   Novo Jogo, testa bloqueio/continuação e completa os andares introdutórios.
4. Execute `V067PlayModeChecks.RunTouchBatch` nas mesmas condições; confira
   `PC/` e `TouchSim/` (quando existirem) e os resultados do raycast/layout.
5. Gere a DEMO com `InfiniteGachaBuild.BuildDemoWindowsBatch`, abra-a sem
   flag QA numa conta de teste/slot DEMO vazio, confirme abertura automática,
   Torre bloqueada, cancelar skip, confirmar skip e retomar pelo Códice.
