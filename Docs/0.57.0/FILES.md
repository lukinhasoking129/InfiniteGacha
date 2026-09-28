# v0.57.0 — Manifesto de alterações

Somente arquivos desta tarefa. `.meta` dos novos arquivos e das duas pastas novas são incluídos com os assets. Nenhuma cena Unity, prefab de personagem, fonte Blender ou caminho protegido de arte foi editado.

## Criados

- `Assets/Scripts/Mortality/HeroMemorialRecord.cs`
- `Assets/Scripts/Mortality/MemorialHallView.cs`
- `Assets/Scripts/Mortality/MemorialHallView.Layout.cs`
- `Assets/Scripts/Mortality/MemorialRelicRules.cs`
- `Assets/Scripts/Mortality/MemorialRules.cs`
- `Assets/Scripts/Mortality/MissionMentalRules.cs`
- `Assets/Scripts/Mortality/MortalityHud.cs`
- `Assets/Scripts/Mortality/MortalityRules.cs`
- `Assets/Scripts/NexusFacilitiesUI.Memorial.cs`
- `Assets/Scripts/NexusWorldView.Memorial.cs`
- `Assets/Editor/V057DomainChecks.cs`
- `Assets/Editor/V057DomainChecks.MentalMigration.cs`
- `Assets/Editor/V057PlayModeChecks.cs`
- `Assets/Editor/V057PlayModeChecks.Capture.cs`
- `Assets/Resources/Localization/Mortality/pt-BR.json`
- `Assets/Resources/Localization/Mortality/en.json`

## Runtime — edições cirúrgicas

- `Assets/Scripts/AnimeUiPolish.cs`
- `Assets/Scripts/Audio/GameAudioWorldObserver.cs`
- `Assets/Scripts/CampaignRules.cs`
- `Assets/Scripts/ExpeditionController.cs`
- `Assets/Scripts/GachaUI.cs`
- `Assets/Scripts/GameSaveData.cs`
- `Assets/Scripts/GameSaveService.cs`
- `Assets/Scripts/HeroInstance.cs`
- `Assets/Scripts/HeroPreviewPanel.cs`
- `Assets/Scripts/Localization/GameText.cs`
- `Assets/Scripts/MissionReplayRules.cs`
- `Assets/Scripts/MissionSimulation.AI.cs`
- `Assets/Scripts/MissionSimulation.Combat.cs`
- `Assets/Scripts/MissionSimulation.Consequences.cs`
- `Assets/Scripts/MissionSimulation.Navigation.cs`
- `Assets/Scripts/MissionSimulation.cs`
- `Assets/Scripts/NexusBaseRules.cs`
- `Assets/Scripts/NexusBuildingCatalog.cs`
- `Assets/Scripts/NexusFacilitiesUI.BaseInteractions.cs`
- `Assets/Scripts/NexusFacilitiesUI.cs`
- `Assets/Scripts/NexusNavigationUI.cs`
- `Assets/Scripts/NexusWorldView.Buildings.cs`
- `Assets/Scripts/NexusWorldView.EditingCamera.cs`
- `Assets/Scripts/NexusWorldView.RenderHelpers.cs`
- `Assets/Scripts/Worlds/WorldDialogueController.cs`

## Validação e build

- `Assets/Editor/EconomyRobustness/CampaignSimulation.cs`
- `Assets/Editor/EconomyRobustness/SaveFuzzSimulation.cs`
- `Assets/Editor/EconomyRobustness/SimulationSupport.cs`
- `Assets/Editor/InfiniteGachaBuild.cs`
- `Assets/Editor/V0453RepositoryChecks.cs`
- `Assets/Editor/V046ContentValidation.cs`
- `Assets/Editor/V051DomainChecks.cs`
- `Assets/Editor/V052DomainChecks.cs`
- `Assets/Editor/V053DomainChecks.cs`
- `Assets/Editor/V053PlayModeChecks.cs`
- `Assets/Editor/V054DomainChecks.cs`
- `Assets/Editor/V054HeadlessChecks.cs` (opção adicional para testar FTUE nas regras novas, sem modificar sua política)
- `Assets/Editor/V054PlayModeChecks.cs` (o bot aguarda o redesenho, verifica/restaura a função pela UI, confere a etapa antes de descansar e revisa a habilidade mesmo se aprendida na última tentativa; não injeta habilidades nem vitórias)
- `Assets/Editor/V055DomainChecks.cs`

Os testes antigos usam o contrato `GameSaveData.LatestVersion` em vez de exigir formato 41. A coorte de economia v056 conserva a versão antiga de regras; seus hashes não foram regravados. O validador de construção aceita valores definidos no enum append-only, sem mudar IDs prévios.

O relatório de áudio agora é versionado no diretório da entrega, sem sobrescrever o relatório v052. Históricos longos do memorial usam rolagem, não redução automática excessiva da fonte.

## Dados, configuração e ferramentas

- `Assets/Resources/Content/v1/buildings.json`
- `ProjectSettings/ProjectSettings.asset`
- `Tools/ValidateVisualSlice.ps1`
- `Tools/ValidateEconomy.ps1`
- `Tools/PackageVisualSlice.ps1`

## Documentação

- `README.md`
- `RELEASE_NOTES-v0.57.0.md`
- `Docs/Decisions.md`
- `Docs/Architecture.md`
- `Docs/Localization/REVIEW.csv`
- `Docs/Requests/v057-memorial-art.md`
- `Docs/0.57.0/FILES.md`, `CHECKLIST.md`, `CONFORMIDADE.md`, `VALIDACAO.md`, `save-integrity.json` e relatórios de validação/captura.
- `Docs/0.57.0/Measurements-20260928-111214-552/`: CSV/JSON e capturas do executável Windows, não certificação de FPS-alvo.
- `Docs/Economy/v0.57.0/`: resultados regenerados pela suíte headless real, sem certificação de hardware novo.

Capturas PC/TouchSim em `Docs/0.57.0/`; os logs locais são `Logs/v057*.log`. Suíte histórica também reexecuta seus próprios runners e caminhos de evidência antigos; esses artefatos não são alterações de implementação desta tarefa. Alterações preexistentes em outros documentos e `ProjectSettings/InputManager.asset` não entram no commit desta versão. Checkpoint de segurança conserva alterações rastreadas; arquivos não rastreados anteriores permanecem no workspace, sem remoção.
