# Arquivos — v0.84.0

## Criados

- `Assets/Scripts/FeatureAvailability.cs`
- `Assets/Scripts/FeatureLockMarker.cs`
- `Assets/Scripts/NexusNavigationUI.FeatureLocks.cs`
- `Assets/Editor/V084DomainChecks.cs`
- `Assets/Editor/V084PlayModeChecks.cs`
- `Assets/Editor/V084PlayModeChecks.Captures.cs`
- `Tools/CheckFarmLifecycle.ps1`
- `Tools/Tests/FarmLifecycleHarness.cs`
- `Tools/ValidateFarmUnlocks.ps1`
- `RELEASE_NOTES-v0.84.0.md`

Cada novo C# tem `.meta` próprio com GUID único. Nenhum caminho de arte
protegida, shader, pacote ou prefab visual foi alterado.

## Modificados

- `Assets/Resources/Content/v1/dungeons.json`
- `Assets/Resources/Localization/Dungeons/pt-BR.json`
- `Assets/Resources/Localization/Dungeons/en.json`
- `Assets/Scripts/CurrencyManager.cs`
- `Assets/Scripts/Dungeons/DailyFarmRules.cs`
- `Assets/Scripts/Dungeons/DungeonActivityRules.cs`
- `Assets/Scripts/Dungeons/DungeonActivityRunner.cs`
- `Assets/Scripts/Dungeons/DungeonData.cs`
- `Assets/Scripts/Dungeons/DungeonManagementView.cs`
- `Assets/Scripts/EquipmentDetailsUI.cs`
- `Assets/Scripts/GachaUI.cs`
- `Assets/Scripts/NexusEquipmentInventoryUI.cs`
- `Assets/Scripts/NexusExpeditionUI.Dungeons.cs`
- `Assets/Scripts/NexusExpeditionUI.cs`
- `Assets/Scripts/NexusFacilitiesUI.BaseInteractions.cs`
- `Assets/Scripts/NexusFacilitiesUI.cs`
- `Assets/Scripts/NexusNavigationUI.TutorialGate.cs`
- `Assets/Scripts/NexusResearchUI.cs`
- `Assets/Scripts/Progression/ProgressionManagementView.Training.cs`
- `Assets/Scripts/Progression/ProgressionManagementView.cs`
- `Assets/Scripts/Settlement/SettlementManagementView.cs`
- `ProjectSettings/ProjectSettings.asset`
- `README.md`
- `Docs/Decisions.md`
- `Docs/Visual-v044/CHECKLIST.md`
- `Docs/Localization/REVIEW.csv`

## Documentação e resultados novos

- `Docs/0.84.0/CHECKLIST.md`, `DIAGNOSTICO.md`, `TESTES.md`, `PRESERVACAO.md`, `FILES.md`.
- `Docs/0.84.0/Captures/README.md`: capturas pendentes, sem imagens fabricadas.
- `Docs/0.84.0/LightChecks/<data-hora>/result.json`: execução leve com escopo/doubles explícitos.
- `Docs/0.84.0/ManagedCompile/<data-hora>/result.json` + host CSV/stdout/stderr locais.

Última compilação: 20261005-134425, runtime/Editor sem erros/avisos.
Logs de compilação vazios, result.json e host CSV ficam versionados.
Esses artefatos NÃO são teste Unity ou build Windows.

Não incluídos: InputManager.asset e centenas de capturas/logs/auditorias já
modificados antes da tarefa. Save/backup pessoais e goldens não modificados.
