# Manifesto v0.58.0

Lista de implementação e entrega. Cada asset novo inclui seu `.meta`; GUIDs dos existentes foram preservados.

## Modificados

- `Assets/Editor/EconomyRobustness/SimulationSupport.cs`
- `Assets/Editor/EconomyRobustness/CampaignSimulation.cs` — coorte golden v056 usa versão explícita zero; referência não alterada.
- `Assets/Editor/InfiniteGachaBuild.cs`
- `Assets/Editor/V057DomainChecks.MentalMigration.cs` — exige formato atual, preservando a regra e checksum legados.
- `Assets/Scripts/CampaignRules.cs`
- `Assets/Scripts/ExpeditionArenaView.InputCamera.cs`
- `Assets/Scripts/ExpeditionArenaView.Landmarks.cs`
- `Assets/Scripts/ExpeditionArenaView.Rendering.cs`
- `Assets/Scripts/ExpeditionArenaView.cs`
- `Assets/Scripts/ExpeditionController.cs`
- `Assets/Scripts/GachaUI.cs`
- `Assets/Scripts/GameSaveData.cs`
- `Assets/Scripts/GameSaveService.cs`
- `Assets/Scripts/Localization/GameText.cs`
- `Assets/Scripts/MagicFacilityRules.cs`
- `Assets/Scripts/MissionObjectiveRules.cs`
- `Assets/Scripts/MissionReplayRules.cs`
- `Assets/Scripts/MissionSimulation.AI.cs`
- `Assets/Scripts/MissionSimulation.Combat.cs`
- `Assets/Scripts/MissionSimulation.Consequences.cs`
- `Assets/Scripts/MissionSimulation.Navigation.cs`
- `Assets/Scripts/MissionSimulation.Spawning.cs`
- `Assets/Scripts/MissionSimulation.cs`
- `Assets/Scripts/NexusExpeditionUI.cs`
- `Assets/Scripts/TowerRules.cs`
- `ProjectSettings/ProjectSettings.asset`
- `README.md`
- `Tools/PackageVisualSlice.ps1`
- `Tools/ValidateVisualSlice.ps1`
- `Docs/Decisions.md` — decisões novas desta versão, sem substituir as anteriores.
- `Docs/Localization/REVIEW.csv` — traduções novas EN marcadas para revisão humana.

## Criados

- `Assets/Scripts/TowerChallenges/ExpeditionArenaView.TowerChallenges.cs`
- `Assets/Scripts/TowerChallenges/ExpeditionArenaView.TowerChallenges.cs.meta`
- `Assets/Scripts/TowerChallenges/ExpeditionController.TowerChallenges.cs`
- `Assets/Scripts/TowerChallenges/ExpeditionController.TowerChallenges.cs.meta`
- `Assets/Scripts/TowerChallenges/MissionSimulation.EncounterEffects.cs`
- `Assets/Scripts/TowerChallenges/MissionSimulation.EncounterEffects.cs.meta`
- `Assets/Scripts/TowerChallenges/MissionSimulation.Floor20.cs`
- `Assets/Scripts/TowerChallenges/MissionSimulation.Floor20.cs.meta`
- `Assets/Scripts/TowerChallenges/NexusNavigationUI.TowerChallenges.cs`
- `Assets/Scripts/TowerChallenges/NexusNavigationUI.TowerChallenges.cs.meta`
- `Assets/Scripts/TowerChallenges/TowerChallengeCampaign.cs`
- `Assets/Scripts/TowerChallenges/TowerChallengeCampaign.cs.meta`
- `Assets/Scripts/TowerChallenges/TowerChallengeContent.cs`
- `Assets/Scripts/TowerChallenges/TowerChallengeContent.cs.meta`
- `Assets/Scripts/TowerChallenges/TowerChallengeRules.cs`
- `Assets/Scripts/TowerChallenges/TowerChallengeRules.cs.meta`
- `Assets/Scripts/TowerChallenges/TowerChallengeState.cs`
- `Assets/Scripts/TowerChallenges/TowerChallengeState.cs.meta`
- `Assets/Scripts/TowerChallenges/TowerEncounterHud.cs`
- `Assets/Scripts/TowerChallenges/TowerEncounterHud.cs.meta`
- `Assets/Editor/V058ContentBuildGate.cs`
- `Assets/Editor/V058ContentBuildGate.cs.meta`
- `Assets/Editor/V058DomainChecks.cs`
- `Assets/Editor/V058DomainChecks.cs.meta`
- `Assets/Editor/V058DomainChecks.Regeneration.cs`
- `Assets/Editor/V058DomainChecks.Regeneration.cs.meta`
- `Assets/Editor/V058ManualScene.cs`
- `Assets/Editor/V058ManualScene.cs.meta`
- `Assets/Editor/V058PlayModeChecks.Capture.cs`
- `Assets/Editor/V058PlayModeChecks.Capture.cs.meta`
- `Assets/Editor/V058PlayModeChecks.cs`
- `Assets/Editor/V058PlayModeChecks.cs.meta`
- `Assets/Resources/Localization/TowerChallenges/en.json`
- `Assets/Resources/Localization/TowerChallenges/en.json.meta`
- `Assets/Resources/Localization/TowerChallenges/pt-BR.json`
- `Assets/Resources/Localization/TowerChallenges/pt-BR.json.meta`
- `Assets/Scripts/TowerChallenges.meta`
- `Assets/Resources/Localization/TowerChallenges.meta`
- `Assets/Resources/Content/tower-challenges-v1.json` e `.meta`
- `Assets/Scenes/Tower20Review.unity` e `.meta` — única cena nova; GachaDemo/CharacterVisualSlice não foram alteradas. Cena de revisão excluída do build.
- `Assets/Editor/V058PersonalSaveChecks.cs` e `.meta` — migração de objetos destacados após leitura dos arquivos pessoais; nunca grava os originais.
- `RELEASE_NOTES-v0.58.0.md`
- `Docs/Balance/ANDAR20.md`
- `Docs/Requests/v058-unique-boss-art.md`
- `Docs/0.58.0/` — checklist, instruções, relatórios da suíte/build e capturas PC/TouchSim.

## Preservados

Os diretórios de gráficos protegidos não foram editados. Capturas/reports antigos alterados por runners legados não são parte do commit v058; o pacote pode conter documentação histórica existente. O save e backup pessoais nunca foram gravados pelos runners. Os arquivos ZIP anteriores permanecem intactos.

