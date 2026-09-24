# Inventário de arquivos — v0.46.0

Os quatro commits de fase são `29733ca`, `7555cce`, `d27e572` e `4050419`. Arquivos `.meta` correspondentes aos novos scripts/dados também foram adicionados para preservar GUIDs da Unity.

## Criados

- `Assets/Resources/Content/v1/`: `buildings.json`, `skill-combinations.json`, `skill-tags.json`, `materials.json`, `equipment-taxonomy.json`, `hero-classes.json`, `mission-content.json`, `balance.json`.
- `Assets/Scripts/Content/`: `ContentCatalogDocuments.cs`, `MissionContentCatalog.cs`, `BalanceCatalog.cs`.
- `Assets/Editor/`: `V046ContentValidation.cs`, `V0460DomainChecks.cs`, `V0461DomainChecks.cs`, `V0462DomainChecks.cs`, `V0463DomainChecks.cs`, `V046ContentPlayModeChecks.cs`.
- `Docs/0.46.0/`: `CHECKLIST.md`, `CONTENT_AUTHORING.md`, `HARDCODED_REPORT.md`, `FILES.md`, `TESTES.md`, capturas e resultados de validação/build; `RELEASE_NOTES-v0.46.0.md`.

## Modificados

- Regras e consumidores: `Assets/Scripts/BattlefieldRules.cs`, `CampaignRules.cs`, `EquipmentGachaRules.cs`, `EquipmentTaxonomyRules.cs`, `GameSaveData.cs`, `GameSaveService.cs`, `HeroBalanceRules.cs`, `HeroClassRules.cs`, `MissionObjectiveRules.cs`, `NexusBaseRules.cs`, `NexusBuildingCatalog.cs`, `NexusEconomyRules.cs`, `NexusStaffingRules.cs`, `RankedMaterialRules.cs`, `SkillCombinationRules.cs`, `SummonRarityRules.cs`, `TowerRules.cs`.
- Apresentação/integração dos dados existentes: `Assets/Scripts/GachaUI.cs`, `NexusFacilitiesUI.cs`, `NexusFacilitiesUI.BaseInteractions.cs`, `NexusStaffingUI.cs`, `NexusWorldView.cs`, `NexusWorldView.Buildings.cs`, `NexusWorldView.EditingCamera.cs`, `NexusWorldView.Residents.cs`.
- Build e documentação: `Assets/Editor/InfiniteGachaBuild.cs`, `Tools/ValidateVisualSlice.ps1`, `ProjectSettings/ProjectSettings.asset`, `README.md`, `Docs/Decisions.md`.

`Docs/Audit/CONFORMIDADE.csv` já estava modificado antes desta tarefa; não pertence aos commits nem a esta entrega. Capturas geradas na antiga galeria v0.44 pela suíte são copiadas para v0.46.0 e a galeria é restaurada ao estado de entrada.
