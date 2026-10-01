# v0.66.0 — exigências compreensíveis e campanha contextual

01/10/2026 · branch `feat/exigencias-eventos-contextuais`.
Checkpoint recuperável: `checkpoint/demand-context-before-20261001`, v0.65.0.

## Mudanças

- Exigências de Descanso/Treino/Confiança/Rival mostram estado atual, alvo e
  ação concreta, inclusive antes de tentar preparar a equipe. Valores são
  recalculados; não dependem da frase antiga congelada no save.
- Heróis/Equipe recebem faixa de aviso. Preparar mostra progresso e ajuda.
  Botões de detalhes/ação são acessíveis por clique/toque; não consomem
  recursos ou executam ações destrutivas automaticamente.
- Fora de Controle reconstrói DemandSummary dos heróis associados, inclusive
  save antigo sem lista de rebeldes. Vários nomes/exigências são listados;
  dados ausentes recebem aviso honesto, não uma exigência inventada.
- Campanha, missão, diário do Nexus, tutorial e relato de necessidades passam
  por templates com variáveis semânticas/tom por contexto. Resolver comum
  estende o P17 existente; não há outro sistema paralelo de diálogo.
- Fonte histórica PT-BR permanece idêntica no estado/replay. Texto exibido é
  contextual/localizado; não altera RNG, regras, recompensas ou resultados.
  Schema externo **46**, sem reset. EN novo: revisão humana pendente.

## Arquivos

Novos:

- `Assets/Scripts/HeroDemandText.cs`, `NexusNavigationUI.Demands.cs`.
- `Assets/Scripts/Localization/{TemplateTextService,CampaignEventText}.cs`.
- `Assets/Resources/Localization/Campaign/{pt-BR,en}.json` e respectivos metas.
- `Assets/Editor/V066DomainChecks.cs`, `V066PlayModeChecks.cs`,
  `V066PlayModeChecks.Captures.cs` e respectivos metas.
- `Tools/ValidateDemandText.ps1`, `Tools/ExportCampaignTextInventory.ps1`.
- `Docs/0.66.0/`: checklist, texto/limites, galeria, inventário, antes/depois,
  testes, capturas e relatórios do guard. Logs brutos permanecem locais.

Modificados:

- `Assets/Scripts/{HeroDeploymentRules,CampaignRules,NexusRules,NexusBaseRules,
  NexusNamingRules,TowerRules,TutorialRules,DailyDungeonRules,DailyMissionRules,
  ExplorationDungeonRules,MissionObjectiveRules,MissionSimulation}.cs`.
- `MissionSimulation.{AI,Combat,Consequences,Navigation,Spawning}.cs`.
- `NexusNavigationUI.cs`, `NexusExpeditionUI.cs`, `NexusFacilitiesUI.cs`,
  `ExpeditionArenaView.cs`, `Localization/GameText.cs`,
  `Worlds/WorldIdentityRules.cs`, `GachaUI.cs`.
- `Assets/Editor/InfiniteGachaBuild.cs` (registro de evidência v0.66).
- `ProjectSettings/ProjectSettings.asset` (bundleVersion apenas), README,
  Docs/Architecture, Decisions, Localization/REVIEW, Visual-v044/CHECKLIST,
  Audit/CONFORMIDADE.md. Arte protegida e InputManager não editados.

## Validação

`Docs/0.66.0/SUITE.md` registra resultados finais, contagens e build.
Runners isolam o save e executam Unity sequencial com limites de RAM/tempo.
633 verificações novas de domínio; captura UI: 467 verificações/52 PNGs em
quatro proporções, PT-BR/EN/pseudo. 31 métodos de domínio aprovados, incluindo
505 verificações legadas e P21 (57.349). Goldens P02/v0.64 não regenerados.
Build Windows gráfico aprovado com 0 erros e 0 avisos. Save/backup pessoal
com SHA-256 inalterado. O guard interrompeu uma tentativa por memória; outra,
headless, não foi aceita pelos avisos gráficos. Evidências preservadas.

## Limitações / riscos

- Rival mantém regra antiga severa: separar equipes **não** encerra recusa;
  não foi implementada conciliação nova fora do escopo.
- Alguns fragmentos de recompensa/briefing/epitáfio, nomes de catálogo e
  mensagens de validação permanecem legados. EN não é globalmente certificado.
- Prose antiga sem marcador único mantém fonte original. “X usou Y” legado
  é apresentado como AÇÃO para não confundir poção/habilidade.
- Layout certificado somente no recorte dos avisos/controles novos; nenhuma
  nova medição de FPS/GC por frame. Android/iOS **[não validado em dispositivo]**.
- Não foi atribuída causa à tela azul anterior. Guard de memória não substitui
  diagnóstico de hardware/driver.

Como testar em cinco passos: `Docs/0.66.0/CHECKLIST.md`.
