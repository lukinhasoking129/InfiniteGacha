# Arquivos da intervenção v0.93.0

Arquivos Unity novos incluem seus `.meta`. Pastas de dados novas também têm
`.meta`. Nenhuma alteração desta tarefa em arte protegida ou pacotes.

## Runtime novo

- Assets/Scripts/SummonHubView.cs
- Assets/Scripts/SummonHubView.Dialogs.cs
- Assets/Scripts/SummonPresentationPreferences.cs
- Assets/Scripts/SummonSelectionProjection.cs
- Assets/Scripts/SummonResultLayout.cs
- Assets/Scripts/SummonTextLayout.cs
- Assets/Scripts/SummonUiScope.cs

## Runtime modificado

- Assets/Scripts/GachaUI.cs
- Assets/Scripts/GachaUI.SummonExperience.cs
- Assets/Scripts/GameSaveData.cs
- Assets/Scripts/CeremonyFrame.cs
- Assets/Scripts/SummonCeremony.cs
- Assets/Scripts/SummonCeremony.Summary.cs
- Assets/Scripts/EquipmentSummonUI.cs
- Assets/Scripts/EquipmentSummonCeremony.cs
- Assets/Scripts/SummonHeroCard.cs
- Assets/Scripts/EquipmentRevealCard.cs
- Assets/Scripts/SummonCardFrameGraphic.cs
- Assets/Scripts/SummonSpendConfirmation.cs
- Assets/Scripts/SummonUiElements.cs
- Assets/Scripts/RosterButtonLabelSizer.cs
- Assets/Scripts/AnimeUiPolish.cs
- Assets/Scripts/Localization/GameText.cs
- Assets/Scripts/Localization/LocalizedCanvas.cs
- ProjectSettings/ProjectSettings.asset (somente bundleVersion)

## Dados novos

- Assets/Resources/Localization/SummonRemake/pt-BR.json
- Assets/Resources/Localization/SummonRemake/en.json

50 chaves por idioma; traduções EN registradas para revisão humana.
Sem mudanças nas tabelas de balanceamento ou geração.

## Testes/ferramentas

- Assets/Editor/V093DomainChecks.cs (novo)
- Assets/Editor/V093PlayModeChecks.cs (novo)
- Assets/Editor/V093PlayModeChecks.Captures.cs (novo)
- Assets/Editor/V093PlayModeChecks.Presentation.cs (novo)
- Assets/Editor/V065PlayModeChecks.Flows.cs (fixture adaptada ao hub;
  clone de equipamento usa compose=true como a produção preexistente)
- Assets/Editor/V080PlayModeChecks.Flows.cs (fixture adaptada ao hub)
- Assets/Editor/V091PlayModeChecks.cs (diagnóstico ampliado do assert de raça;
  condição de aprovação permanece intacta)
- Tools/ValidateSummonRemake.ps1 (novo)
- Tools/SummarizeSummonRemake.ps1 (novo)

## Documentação/evidências

- RELEASE_NOTES-v0.93.0.md (novo), README.md (introdução atualizada)
- Docs/Decisions.md, Docs/Localization/REVIEW.csv,
  Docs/Visual-v044/CHECKLIST.md (adendos)
- Docs/0.93.0/DIAGNOSTICO.md, REFERENCIAS.md, CHECKLIST.md, TESTAR.md,
  PERFORMANCE.md, FILES.md e REVIEW.html
- Docs/0.93.0/Before/Captures-20261007-112218/ (cópia não destrutiva da baseline)
- Docs/0.93.0/Captures/ (imagens reais do runner)
- Docs/0.93.0/HostChecks/ (logs, orçamento do host e resultado por job,
  inclusive tentativas anteriores que falharam)
- Docs/0.93.0/ManagedCompile/ (compilação gerenciada e seus diagnósticos)
- Docs/0.93.0/{domain,playmode,ui}-result.txt, ui-metrics.csv,
  regression-final.{json,csv}, preservation-final.csv e build-result.txt
- Docs/Economy/v0.93.0/ (relatórios frescos do simulador e gate do build)

Build gerado e aprovado na compilação: Builds/InfiniteGacha-v0.93.0-Windows/.
Não é incluído no commit de fontes. Os runners históricos também atualizam
seus próprios relatórios nas pastas de versões anteriores; não são mudanças
de gameplay nem regravação dos goldens e não entram no commit desta tarefa.
Arquivos sujos que já existiam (incluindo InputManager e GameRenderer-High)
não foram incorporados como trabalho deste remake.
