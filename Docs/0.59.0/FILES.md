# Manifesto de arquivos — v0.59.0

## Criados

- `Assets/Scripts/Settlement/SettlementData.cs`
- `Assets/Scripts/Settlement/SettlementRules.cs`
- `Assets/Scripts/Settlement/DormitoryRules.cs`
- `Assets/Scripts/Settlement/SettlementManagementView.cs`
- `Assets/Scripts/Settlement/SettlementManagementView.Layout.cs`
- `Assets/Scripts/NexusBaseRules.Settlement.cs`
- `Assets/Scripts/NexusFacilitiesUI.Settlement.cs`
- `Assets/Scripts/NexusWorldView.Settlement.cs`
- `Assets/Resources/Content/v1/settlement.json`
- `Assets/Resources/Localization/Settlement/pt-BR.json`
- `Assets/Resources/Localization/Settlement/en.json`
- `Assets/Editor/V059ContentBuildGate.cs`
- `Assets/Editor/V059DomainChecks.cs`
- `Assets/Editor/V059DomainChecks.Dormitory.cs`
- `Assets/Editor/V059PlayModeChecks.cs`
- `Assets/Editor/V059PlayModeChecks.Capture.cs`
- `Assets/Scenes/BaseSettlementReview.unity`

Incluem os `.meta` correspondentes e os `.meta` dos novos diretórios.
A cena de revisão é uma cópia isolada do bootstrap para o runner, não uma
substituição de `GachaDemo` nem uma cena adicional do build distribuído.

## Modificados

- `Assets/Editor/InfiniteGachaBuild.cs`
- `Assets/Editor/V054HeadlessChecks.cs` — variante do bot FTUE com a base nova,
  preservando a execução histórica sem instalar novas regras.
- `Assets/Resources/Content/v1/buildings.json`
- `Assets/Scripts/CampaignRules.cs`
- `Assets/Scripts/GachaUI.cs`
- `Assets/Scripts/GameSaveData.cs`
- `Assets/Scripts/GameSaveService.cs`
- `Assets/Scripts/Localization/GameText.cs`
- `Assets/Scripts/NexusBaseRules.cs`
- `Assets/Scripts/NexusEconomyRules.cs`
- `Assets/Scripts/NexusHousingRules.cs`
- `Assets/Scripts/NexusResearchRules.cs`
- `Assets/Scripts/NexusStaffingRules.cs`
- `Assets/Scripts/NexusTrainingRules.cs`
- `Assets/Scripts/NexusFacilitiesUI.cs`
- `Assets/Scripts/NexusFacilitiesUI.BaseInteractions.cs`
- `Assets/Scripts/NexusWorldView.cs`
- `Assets/Scripts/NexusWorldView.Buildings.cs`
- `Assets/Scripts/NexusWorldView.EditingCamera.cs`
- `Assets/Scripts/NexusWorldView.Performance.cs`
- `Assets/Scripts/NexusWorldView.RenderHelpers.cs`
- `Assets/Scripts/NexusWorldView.Residents.cs`
- `Assets/Scripts/RankedMaterialRules.cs`
- `ProjectSettings/ProjectSettings.asset` — somente versão do produto.
- `Tools/ValidateVisualSlice.ps1`
- `Tools/PackageVisualSlice.ps1`

## Documentação e evidências

- `README.md`, `RELEASE_NOTES-v0.59.0.md`
- `Docs/Decisions.md`, `Docs/Balance/BASE.md`, `Docs/Backlog.md`
- `Docs/Requests/base-v059-graphics-p05.md`
- `Docs/Localization/REVIEW.csv` — 93 traduções EN novas, revisão humana pendente.
- `Docs/Visual-v044/CHECKLIST.md`
- `Docs/Audit/CONFORMIDADE.md` — adendo; não reclassifica toda a auditoria antiga.
- `Docs/0.59.0/CHECKLIST.md`, `REVIEW.md`, `REVIEW.html`, `FILES.md`
- `Docs/0.59.0/PC/`, `TouchSim/` — capturas e relatórios de interface.
- `Docs/0.59.0/base-domain-checks.txt`, `personal-migration-readonly.txt`,
  `suite-results.json`, `build-result.txt` e relatórios auxiliares do runner.
- `Docs/0.59.0/headless-results.txt` — bot introdutório com regras de base novas.
- `Docs/0.59.0/SAVE_SAFETY.md` — checkpoint e hashes dos arquivos pessoais.
- `Docs/0.59.0/DELIVERY.md` — pacote, evidências e roteiro de teste.
- `Docs/Economy/v0.59.0/` — simulações históricas repetidas, hash da fonte vigente;
  não certificam integralmente o balanceamento da nova base.

Os resultados só são considerados válidos quando o relatório existe e indica
sucesso; o manifesto não é uma declaração de aprovação de etapas pendentes.

## Preservados

Nenhum arquivo de `Assets/Art`, `Assets/Scripts/Visuals`, `Tools/Blender`,
`Tools/URP`, shader `ManhwaCharacter` ou materiais de personagens foi editado.
O save pessoal e seu backup não são saídas dos testes. Formato externo 43
permanece; estado de base novo usa esquema aditivo 1.

A suíte histórica gera novamente capturas em diretórios de versões antigas.
Esses resultados, outras alterações preexistentes e `InputManager.asset`
não são apresentados como implementação nem incluídos no commit desta versão.
