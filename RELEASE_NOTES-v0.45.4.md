# v0.45.4 — partial classes e GameEventBus

## Mudanças

Quatro classes grandes foram separadas por responsabilidade sem alterar o
corpo dos métodos. As regras agora publicam notificações tipadas para combate,
progressão, invocação, fabricação e base. Eventos são apenas observacionais;
nenhum assinante decide resultados. Não há mudança no formato de save nem nas
probabilidades ou no fluxo de jogo.

## Arquivos alterados

`Assets/Scripts/NexusWorldView*.cs`, `MissionSimulation*.cs`,
`ExpeditionArenaView*.cs`, `NexusFacilitiesUI*.cs`,
`GameEventBus.cs`, `CampaignRules.cs`, `EquipmentCraftingRules.cs`,
`GachaSystem.cs`, `HeroSkillRules.cs`, `MagicFacilityRules.cs`, `NexusBaseRules.cs`,
`NexusCraftingUI.cs`, `NexusNavigationUI.cs`, `TutorialRules.cs`,
`GachaUI.cs`; `Assets/Editor/V0454GoldenMasterChecks.cs`,
`V0454EventBusChecks.cs`; `Tools/SplitArchitecturePartials.ps1`,
`Tools/ValidateVisualSlice.ps1`; `ProjectSettings/ProjectSettings.asset`,
`README.md`, `Docs/Architecture.md`, `Docs/0.45.4/*`,
`Docs/Requests/v0454-visual-factory.md`, `Docs/Decisions.md`.

## Testes

Golden master de andares 1, 2, 5, 10, 20 e replays igual antes/depois da
refatoração. Listeners observaram 10 entradas e 188 golpes sem mudar hashes.
10.000 disparos com listener: 0 B alocados no caminho medido. A suíte final
completa passou em 25 execuções Unity, incluindo 697 verificações históricas
de domínio; build Windows: 0 erros/0 avisos. Evidência em
`Docs/0.45.4/TESTES.md`.

## Limitações conhecidas

`ProceduralAvatarFactory` continua acima de 60 KB porque sua divisão é
inteiramente visual e pertence ao agente de gráficos. O contrato
`AchievementUnlocked` não tem origem até existir regra de conquista aprovada.
Tutorial, áudio, VFX e telemetria ainda não foram migrados como assinantes;
esta versão entrega a interface de desacoplamento sem trocar seu comportamento.
O perfil de alocação não inclui consumidores futuros nem certificação do
executável no hardware-alvo.
