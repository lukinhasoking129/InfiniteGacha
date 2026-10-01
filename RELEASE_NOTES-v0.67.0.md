# v0.67.0 — tutorial no fluxo normal

01/10/2026 · branch `feat/tutorial-fluxo-padrao`.
Checkpoint prévio: `checkpoint-pre-v067-tutorial` → v0.66.0 (`94b679a`).
**Entrega de código com validação visual/build pendente**, não release
certificada para publicação.

## Mudanças

- Contas novas usam o FTUE como fonte das liberações de navegação. O
  `TutorialStage` legado não pode mais liberar tudo por estar marcado
  concluído; o prólogo antigo não foi reativado nem substituído.
- Abas e atalhos continuam visíveis com indicação de bloqueio; tentativa
  prematura abre instrução atual com Continuar, Voltar e Pular tutorial.
  Também protegidas entradas públicas de missão, invocação e instalações.
- Pular tutorial é uma escolha explícita com confirmação, desde a
  abertura. Cancelar preserva progresso; confirmar não concede recursos,
  não consome RNG e mantém ponto de retomada no Códice.
- Story popups automáticos adiados durante a introdução, sem excluir fila.
- Cena inicial normal/DEMO preservada: Novo Jogo inicia a abertura por
  padrão. A flag DEMO limita conteúdo, não pula tutorial. Exceção QA de
  fixtures é explícita e não deve ser usada para demonstração pública.
- Bots de conta fresca usam inicialização real, store temporário e os
  mesmos comandos de confirmação da UI; sem mudar etapas diretamente.
- PT-BR e EN dos avisos; EN gerado com revisão humana pendente.
- Versão de conteúdo 0.67.0, formato de save **46**. Sem mudança de gameplay,
  balanceamento, pacote, arte protegida ou RNG da campanha.

## Arquivos criados

- `Assets/Scripts/Onboarding/TutorialNavigationRules.cs`,
  `FtuePlayerCommands.cs`, `FtueController.Navigation.cs`.
- `Assets/Scripts/NexusNavigationUI.TutorialGate.cs`.
- `Assets/Resources/Localization/TutorialGate/{pt-BR,en}.json`.
- `Assets/Editor/{V067DomainChecks,V067PlayModeChecks}.cs`.
- Metas correspondentes dos arquivos/pasta Unity.
- `Tools/ValidateTutorialFlow.ps1`.
- `Docs/0.67.0/{AUDITORIA-ENTRADAS,CHECKLIST,SUITE}.md`, relatórios de
  domínio/bot, tentativas de andares e snapshots de derrota, resultados e
  CSVs de memória em `HostChecks/` (logs brutos permanecem locais).
- `Docs/Localization/REVIEW-v067.csv` e estas release notes.

## Arquivos modificados

- `Assets/Scripts/{GachaUI,EquipmentSummonUI,GameSaveService,ExpeditionController}.cs`.
- `Assets/Scripts/NexusNavigationUI.cs`, `.Onboarding.cs`, `.Demands.cs`.
- `Assets/Scripts/NexusFacilitiesUI.cs`, `.BaseInteractions.cs`,
  `.Memorial.cs`, `.Settlement.cs`.
- `Assets/Scripts/{NexusCraftingUI,NexusExpeditionUI.Dungeons,NexusPotionUI,
  NexusReplayUI,NexusResearchUI,NexusStaffingUI,NexusTrainingUI}.cs`.
- `Assets/Scripts/Onboarding/FtueController.cs`, `.UI.cs`.
- `Assets/Scripts/Localization/GameText.cs`, `Worlds/WorldDialogueController.cs`.
- `Assets/Editor/{InfiniteGachaBuild,V054HeadlessChecks,V054PlayModeChecks,
  V054PlayModeChecks.Capture}.cs`.
- `ProjectSettings/ProjectSettings.asset` (bundleVersion), `README.md`,
  `Docs/Decisions.md`, `Docs/Visual-v044/CHECKLIST.md`.

## Testes e limites

Veja `Docs/0.67.0/SUITE.md`: **31 métodos de domínio aprovados**, incluindo
505 verificações legadas e **91 novas**; P02 hashes/replays preservados.
Bot fresco **57 checks com exit 0**. Bot atualizado atingiu **65 asserts**,
incluindo quatro replays, mas foi interrompido na saída pelo watchdog.
Save/backup pessoal têm SHA-256 inalterado. Compilação C# sem diagnósticos
CS de erro/aviso nos logs finais, mas não há BuildReport aprovado.

P21, primeira tentativa gráfica e build sem gráficos interrompidos quando
a memória comprometida excedeu **80%**. O dono pediu continuar sem testes
gráficos. Não repetidos nem relaxados os limites. **Capturas, PlayMode
integral PC/toque, build Windows/DEMO e layout ficam pendentes.**
Android/iOS **[não validado em dispositivo]**. Não medir/inventar FPS.

Risco observado: a dupla inicial perdeu a defesa do andar 4; o bot reforça
a equipe com duas invocações comuns pagas por recompensas e vence no modo
automático. Sem alteração de dificuldade. Uma seed não prova ausência de
softlock em todas as contas; usabilidade das novas indicações ainda precisa
de validação gráfica. Causa da tela azul anterior não diagnosticada.

## Como testar em cinco passos

1. Preserve o save pessoal. Use runners com store isolado ou conta de teste;
   não use Novo Jogo sobre sua campanha atual.
2. Com margem de memória, rode `Tools/ValidateTutorialFlow.ps1 -CoreOnly`;
   confira resultado de cada processo, não só o TXT PASS.
3. Quando autorizado testar gráficos, rode `V067PlayModeChecks.RunBatch`
   pelo guard: novo jogo, bloqueio suave, continuar, skip cancelado e FTUE.
4. Rode `V067PlayModeChecks.RunTouchBatch`; confira capturas e layout PC/
   TouchSim. Simulação de toque não equivale a aparelho Android/iOS.
5. Gere Windows/DEMO; numa conta de teste/slot DEMO vazio e sem flag QA,
   confira abertura automática, Torre bloqueada até a equipe, confirmação
   explícita de pular e retomada no Códice.
