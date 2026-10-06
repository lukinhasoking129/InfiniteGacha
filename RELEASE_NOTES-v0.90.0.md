# v0.90.0 — navegação, integridade e estabilidade (parcial)

06/10/2026. Branch `feat/production-stability-v090`; segurança em
`checkpoint-pre-v0900-production-stability`. Save 46, campos aditivos.
**Não há build v090 certificado nesta entrega.** O dono autorizou validação
parcial após o host ultrapassar o guard. Arte/playtest humano excluídos.

## Mudanças, na ordem pedida

1. Navegação lógica geométrica sem cena, relógio ou RNG; política v1 para
   missões futuras de produção, v0 em snapshots/ativos antigos. Correções de
   separação não atravessam bloqueadores v1. NavMesh nativo fica como diagnóstico.
2. Replay com classificação explícita de integridade e snapshot final em novas
   gravações. Checksum original preservado; divergência antiga NÃO restaurada.
3. Porta/caminho à Praça validados antes de colocação, movimento, complexo ou
   fusão. Bases antigas não são deslocadas silenciosamente.
4. Saída vazia de dungeon sem ouro/EXP/prática grátis; cargo/vitória mantidos.
   Separação de rivais satisfaz exigência; confiança não exige mais de 100.
   Orientação para retomar campanha na Torre, sem resgates ou saldo gratuito.
5. Menos alocação em rotinas/BFS/visibilidade dos moradores, ocupação aritmética,
   sem animar residentes ocultos. Broad phase conservadora no solver.

## Arquivos de jogo alterados/criados

- Criados em Assets/Scripts: `DeterministicNavigation.cs`, `ReplayIntegrityRules.cs`,
  `NexusDoorAccessRules.cs`, `DungeonSettlementRewards.cs`, `CampaignRecoveryRules.cs`,
  `ResidentGridPathfinder.cs`, `NexusWorldView.ResidentPathCache.cs` (+ metadados).
- Modificados: `MissionSimulation.cs`, `.Navigation.cs`, `.Consequences.cs`,
  `TacticalNavMeshRuntime.cs`, `MissionReplayRules.cs`, `ExpeditionController.cs`,
  `GameSaveData.cs`, `GameSaveService.cs`, `NexusBaseRules.cs`, `.Settlement.cs`,
  `NexusWorldView.cs`, `.Residents.cs`, `CampaignRules.cs`, `HeroDeploymentRules.cs`,
  `HeroDemandText.cs`, `NexusExpeditionUI.cs`, `GachaUI.cs`.
- Localização: `Assets/Resources/Localization/{pt-BR,en}.json` e
  `Campaign/{pt-BR,en}.json`; review humano pendente. Versão em ProjectSettings.

## Testes, ferramentas e documentação

- Novos `Assets/Editor/V090DomainChecks*.cs` (navegação, cena, replay, portas,
  economia/recusas), `V090NavigationProbe.cs`, `V090ResidentPathProbe.cs` e metadados.
- Fixtures v066 ajustadas à nova solução de rival; guard do probe v089 corrigido
  para não produzir CS0162 por comparar duas constantes de versão distintas.
- `Tools/CheckProductionNavigation.ps1`, `CheckResidentPaths.ps1`,
  `ValidateProductionStability.ps1` (sem gráficos/human playtest por padrão).
- README, Decisions, Architecture, Backlog, Localization/REVIEW e checklist
  visual recebem referência ao estado parcial; evidências em Docs/0.90.0.

## O que foi executado

- P02 nativo inicial aprovado; duas compilações gerenciadas intermediárias aprovadas.
- Solver em .NET com matemática Unity real: 1.630 verificações, GC aquecido zero,
  medições locais antes/depois em JSON. Não equivale a gameplay/rendering Unity.
- Save/backup/golden original preservados por hash. Revisão estática e diff-check.
- Nova tentativa nativa interrompida por segurança. Não executados depois dos
  últimos ajustes: compile final, suíte completa, P21, build Windows, P03 player,
  capturas. Testes de BFS novos ainda aguardam execução.

## Limitações e riscos

Históricos incompatíveis continuam não certificados. Não há prova universal de
saída dos softlocks sociais/catalisadores nem campanha adaptativa 1–100. Navegação
v1 altera trajetos em novas missões e exige QA de spawn/obstáculos/IL2CPP. Nenhum
golden foi rebaselined para ocultar diferenças. Budget de 60 FPS, Android/iOS e
sessão longa permanecem não certificados. Fontes finais não recompiladas: não
tratar este commit como release pronto para distribuição.

Estado item a item e teste em cinco passos: `Docs/0.90.0/CHECKLIST.md`.
