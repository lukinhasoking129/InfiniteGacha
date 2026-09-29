# Arquivos da v0.61.0

Inventário de fontes/dados: `M` modificado, `+` criado. Inclui metadados da Unity.
Não inclui alterações preexistentes em InputManager, GEMAS, CSV da auditoria
ou capturas históricas regeneradas pela suíte. Nenhum caminho gráfico protegido
foi editado. Capturas e relatórios desta versão: `Docs/0.61.0/`;
amostra econômica: `Docs/Economy/v0.61.0/`.

| Tipo | Arquivo |
| --- | --- |
| M | `Assets/Editor/InfiniteGachaBuild.cs` |
| M | `Assets/Editor/V046ContentValidation.cs` |
| M | `Assets/Editor/V060DomainChecks.Edges.cs` |
| M | `Assets/Resources/Content/v1/materials.json` |
| M | `Assets/Scripts/AnimeUiPolish.cs` |
| M | `Assets/Scripts/CampaignRules.cs` |
| M | `Assets/Scripts/DailyDungeonRules.cs` |
| M | `Assets/Scripts/EquipmentCraftingRules.cs` |
| M | `Assets/Scripts/GachaUI.cs` |
| M | `Assets/Scripts/GameSaveData.cs` |
| M | `Assets/Scripts/GameSaveService.cs` |
| M | `Assets/Scripts/HeroDeploymentRules.cs` |
| M | `Assets/Scripts/Localization/GameText.cs` |
| M | `Assets/Scripts/MagicFacilityRules.cs` |
| M | `Assets/Scripts/MissionReplayRules.cs` |
| M | `Assets/Scripts/MissionSimulation.cs` |
| M | `Assets/Scripts/MissionSimulation.Navigation.cs` |
| M | `Assets/Scripts/Mortality/MortalityRules.cs` |
| M | `Assets/Scripts/NexusExpeditionUI.cs` |
| M | `Assets/Scripts/NexusNavigationUI.cs` |
| M | `Assets/Scripts/NexusTrainingRules.cs` |
| M | `Assets/Scripts/RankedMaterialRules.cs` |
| M | `Assets/Scripts/TowerRules.cs` |
| M | `Docs/Audit/CONFORMIDADE.md` |
| M | `Docs/Decisions.md` |
| M | `ProjectSettings/ProjectSettings.asset` |
| M | `README.md` |
| M | `Tools/ValidateVisualSlice.ps1` |
| + | `Assets/Editor/V061ContentBuildGate.cs` |
| + | `Assets/Editor/V061ContentBuildGate.cs.meta` |
| + | `Assets/Editor/V061DomainChecks.Playability.cs` |
| + | `Assets/Editor/V061DomainChecks.Playability.cs.meta` |
| + | `Assets/Editor/V061DomainChecks.cs` |
| + | `Assets/Editor/V061DomainChecks.cs.meta` |
| + | `Assets/Editor/V061PlayModeChecks.Capture.cs` |
| + | `Assets/Editor/V061PlayModeChecks.Capture.cs.meta` |
| + | `Assets/Editor/V061PlayModeChecks.cs` |
| + | `Assets/Editor/V061PlayModeChecks.cs.meta` |
| + | `Assets/Resources/Content/v1/dungeons.json` |
| + | `Assets/Resources/Content/v1/dungeons.json.meta` |
| + | `Assets/Resources/Localization/Dungeons.meta` |
| + | `Assets/Resources/Localization/Dungeons/en.json` |
| + | `Assets/Resources/Localization/Dungeons/en.json.meta` |
| + | `Assets/Resources/Localization/Dungeons/pt-BR.json` |
| + | `Assets/Resources/Localization/Dungeons/pt-BR.json.meta` |
| + | `Assets/Scripts/Dungeons.meta` |
| + | `Assets/Scripts/Dungeons/DailyFarmRules.cs` |
| + | `Assets/Scripts/Dungeons/DailyFarmRules.cs.meta` |
| + | `Assets/Scripts/Dungeons/DungeonActivityRules.cs` |
| + | `Assets/Scripts/Dungeons/DungeonActivityRules.cs.meta` |
| + | `Assets/Scripts/Dungeons/DungeonActivityRunner.cs` |
| + | `Assets/Scripts/Dungeons/DungeonActivityRunner.cs.meta` |
| + | `Assets/Scripts/Dungeons/DungeonData.cs` |
| + | `Assets/Scripts/Dungeons/DungeonData.cs.meta` |
| + | `Assets/Scripts/Dungeons/DungeonGatheringLayout.cs` |
| + | `Assets/Scripts/Dungeons/DungeonGatheringLayout.cs.meta` |
| + | `Assets/Scripts/Dungeons/DungeonGatheringMovement.cs` |
| + | `Assets/Scripts/Dungeons/DungeonGatheringMovement.cs.meta` |
| + | `Assets/Scripts/Dungeons/DungeonManagementView.Layout.cs` |
| + | `Assets/Scripts/Dungeons/DungeonManagementView.Layout.cs.meta` |
| + | `Assets/Scripts/Dungeons/DungeonManagementView.cs` |
| + | `Assets/Scripts/Dungeons/DungeonManagementView.cs.meta` |
| + | `Assets/Scripts/Dungeons/ExplorationDelegationRules.cs` |
| + | `Assets/Scripts/Dungeons/ExplorationDelegationRules.cs.meta` |
| + | `Assets/Scripts/NexusExpeditionUI.Dungeons.cs` |
| + | `Assets/Scripts/NexusExpeditionUI.Dungeons.cs.meta` |
| + | `Docs/Localization/REVIEW-v061.csv` |
| + | `RELEASE_NOTES-v0.61.0.md` |

Documentação adicional criada: `Docs/0.61.0/CHECKLIST.md`, `REVIEW.html`,
`VALIDATION.md`, `FILES.md`, `capture-index.txt` e
`SAVE_SAFETY.md`, mais `Docs/Economy/DUNGEONS-v0.61.0.md`. Os relatórios de teste incluem migração,
rotação, bots de coleta, UI, áudio (inclusive `audio-executable.csv` no player),
eventos e suíte consolidada.

Novos módulos separados por dados/rotação, farm, exploração, runner e UI.
O maior novo módulo é menor que 12 KB. Regras e tabelas históricas receberam
somente integração cirúrgica, sem reformatar arquivos grandes.
