# Arquivos — v0.60.0

Código, conteúdo, integração, testes e metadados Unity abaixo. Mudanças de
capturas históricas/InputManager/Economy/GEMAS/CSV de auditoria preexistentes
não pertencem a este pacote e não entram no commit da implementação.
Índice integral de caminhos/status do commit: `FILE_INDEX.txt` (A novo, M alterado).

- `Assets/Editor/InfiniteGachaBuild.cs`
- `Assets/Editor/V046ContentValidation.cs`
- `Assets/Editor/V054HeadlessChecks.cs`
- `Assets/Editor/V058DomainChecks.cs`
- `Assets/Editor/V058PersonalSaveChecks.cs`
- `Assets/Editor/V060ContentBuildGate.cs`
- `Assets/Editor/V060ContentBuildGate.cs.meta`
- `Assets/Editor/V060DomainChecks.cs`
- `Assets/Editor/V060DomainChecks.cs.meta`
- `Assets/Editor/V060DomainChecks.Edges.cs`
- `Assets/Editor/V060DomainChecks.Edges.cs.meta`
- `Assets/Editor/V060DomainChecks.Training.cs`
- `Assets/Editor/V060DomainChecks.Training.cs.meta`
- `Assets/Editor/V060PlayModeChecks.Capture.cs`
- `Assets/Editor/V060PlayModeChecks.Capture.cs.meta`
- `Assets/Editor/V060PlayModeChecks.cs`
- `Assets/Editor/V060PlayModeChecks.cs.meta`
- `Assets/Resources/Content/v1/buildings.json`
- `Assets/Resources/Content/v1/materials.json`
- `Assets/Resources/Content/v1/progression.json`
- `Assets/Resources/Content/v1/progression.json.meta`
- `Assets/Resources/Localization/Progression.meta`
- `Assets/Resources/Localization/Progression/en.json`
- `Assets/Resources/Localization/Progression/en.json.meta`
- `Assets/Resources/Localization/Progression/pt-BR.json`
- `Assets/Resources/Localization/Progression/pt-BR.json.meta`
- `Assets/Scripts/AdvancementRules.cs`
- `Assets/Scripts/AnimeUiPolish.cs`
- `Assets/Scripts/CampaignRules.cs`
- `Assets/Scripts/GachaUI.cs`
- `Assets/Scripts/GameEventBus.cs`
- `Assets/Scripts/GameSaveData.cs`
- `Assets/Scripts/GameSaveService.cs`
- `Assets/Scripts/HeroClassRules.cs`
- `Assets/Scripts/HeroDevelopmentRules.cs`
- `Assets/Scripts/HeroInstance.cs`
- `Assets/Scripts/HeroRelationshipRules.cs`
- `Assets/Scripts/HeroSkillRules.cs`
- `Assets/Scripts/InventoryManager.cs`
- `Assets/Scripts/Localization/GameText.cs`
- `Assets/Scripts/MagicFacilityRules.cs`
- `Assets/Scripts/NexusBaseRules.cs`
- `Assets/Scripts/NexusFacilitiesUI.BaseInteractions.cs`
- `Assets/Scripts/NexusFacilitiesUI.cs`
- `Assets/Scripts/NexusFacilitiesUI.Progression.cs`
- `Assets/Scripts/NexusFacilitiesUI.Progression.cs.meta`
- `Assets/Scripts/NexusRules.cs`
- `Assets/Scripts/NexusTrainingRules.cs`
- `Assets/Scripts/Progression.meta`
- `Assets/Scripts/Progression/ConversionRules.cs`
- `Assets/Scripts/Progression/ConversionRules.cs.meta`
- `Assets/Scripts/Progression/HeroProgressionRules.cs`
- `Assets/Scripts/Progression/HeroProgressionRules.cs.meta`
- `Assets/Scripts/Progression/HeroSkillNoticeView.cs`
- `Assets/Scripts/Progression/HeroSkillNoticeView.cs.meta`
- `Assets/Scripts/Progression/ProgressionData.cs`
- `Assets/Scripts/Progression/ProgressionData.cs.meta`
- `Assets/Scripts/Progression/ProgressionManagementView.cs`
- `Assets/Scripts/Progression/ProgressionManagementView.cs.meta`
- `Assets/Scripts/Progression/ProgressionManagementView.Layout.cs`
- `Assets/Scripts/Progression/ProgressionManagementView.Layout.cs.meta`
- `Assets/Scripts/Progression/ProgressionManagementView.Training.cs`
- `Assets/Scripts/Progression/ProgressionManagementView.Training.cs.meta`
- `Assets/Scripts/Progression/TrainingFacilityRules.cs`
- `Assets/Scripts/Progression/TrainingFacilityRules.cs.meta`
- `Assets/Scripts/RankedMaterialRules.cs`
- `Assets/Scripts/SkillCombinationRules.cs`
- `ProjectSettings/ProjectSettings.asset`
- `Tools/ValidateVisualSlice.ps1`

## Documentação e evidências

- `README.md`, `RELEASE_NOTES-v0.60.0.md`.
- `Docs/Decisions.md`, `Docs/Architecture.md`.
- `Docs/Audit/CONFORMIDADE.md` (adendo; CSV histórico não substituído).
- `Docs/Balance/PROGRESSAO.md`, `Docs/Localization/REVIEW.csv` (74 chaves novas).
- `Docs/Requests/progression-v060-graphics.md`.
- `Docs/0.60.0/CHECKLIST.md`, `SAVE_SAFETY.md`, `VALIDATION.md`, `REVIEW.html`, este manifesto.
- `Docs/0.60.0/PC/` e `TouchSim/`: capturas reais e checks de UI.
- `Docs/0.60.0/`: calibração, migração somente-leitura, domínio, FTUE,
  resultados da suíte e BuildReport Windows. Logs integrais ficam em `Logs/`
  (ignorados pelo Git); JSON da suíte registra cada caminho/exit code.
- `Docs/0.60.0/progression-domain-checks.txt`: preserva o resultado P05
  quando o build reusa `domain-checks.txt` para as verificações históricas.
- `Docs/0.60.0/Editor-optimized.*` e seis capturas do benchmark curto.
- `Docs/Economy/v0.60.0/`: 13 relatórios gerados pelo gate econômico,
  incluindo hash de fontes, fuzz de saves e goldens históricos.

Nenhuma alteração em caminhos de arte/Visuals/Blender/URP protegidos;
nenhum pacote/asset externo adicionado. O executável usa os assets já integrados.
