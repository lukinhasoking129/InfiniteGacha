# Arquivos — v0.77.0

## Criados (fontes e seus .meta)

- Assets/Scripts/Onboarding/PrologueFlowRules.cs — estado/entrada/retorno/salto.
- Assets/Scripts/Onboarding/FtueController.Prologue.cs — transição e confirmação.
- Assets/Scripts/ExpeditionController.Prologue.cs — lançamento direto na arena.
- Assets/Editor/V077DomainChecks.cs — domínio, checkpoint, replay e compatibilidade.
- Assets/Editor/V077PlayModeChecks.cs — runner PlayMode isolado, mouse/toque.
- Assets/Editor/V077PlayModeChecks.Flow.cs — Novo Jogo pelo fluxo de produção.
- Assets/Editor/V077PlayModeChecks.Capture.cs — capturas e validação dos novos modais.
- Assets/Editor/V054PlayModeChecks.Prologue.cs — bot FTUE existente com prólogo real.
- Tools/ValidatePrologueFlow.ps1 — regressão sequencial com watchdog.
- RELEASE_NOTES-v0.77.0.md.
- Docs/0.77.0/ — diagnóstico, checklist, relatório, galeria, capturas e evidências.
- Docs/Economy/v0.77.0/ — CSVs/evidência atual do runner P21 existente.

## Modificados

- Assets/Scripts/Onboarding/FtueState.cs — campos aditivos, sem renumerar etapas.
- Assets/Scripts/Onboarding/FtueRules.cs — novos saves, salto e bloqueio da invocação inicial.
- Assets/Scripts/Onboarding/FtueController.cs — transição automática e dica contextual.
- Assets/Scripts/Onboarding/FtueController.Navigation.cs — instrução contextual.
- Assets/Scripts/CampaignRules.cs — gate, resultado e distinção da recompensa legada.
- Assets/Scripts/TutorialRules.cs — preservar prêmio legado; novo fluxo sem duplicação.
- Assets/Scripts/MissionSimulation.cs — marcador do novo encontro.
- Assets/Scripts/MissionSimulation.Navigation.cs — rua livre sem cache global de cena.
- Assets/Scripts/MissionSimulation.Consequences.cs — mesma delimitação na separação.
- Assets/Scripts/GameSaveData.cs — normalização apenas do novo snapshot.
- Assets/Scripts/MissionReplayRules.cs — andar 0/registro íntegro, checksum legado preservado.
- Assets/Scripts/NexusExpeditionUI.cs — arquivo da Torre com estado e confirmação.
- Assets/Scripts/ExpeditionArenaView.cs — título contextual.
- Assets/Scripts/ExpeditionArenaView.HudP22.cs — botão contextual; reset em missões normais.
- Assets/Scripts/GachaUI.cs e ProjectSettings/ProjectSettings.asset — versão 0.77.0.
- Assets/Resources/Localization/TutorialGate/{pt-BR,en}.json — textos em dados.
- Assets/Editor/V054DomainChecks.cs — fixture histórico explícito sem prólogo novo.
- Assets/Editor/V054HeadlessChecks.cs — bot Novo Jogo inclui batalha e quinto replay.
- Assets/Editor/V054PlayModeChecks.cs — mesma entrada antes da cerimônia.
- README.md, Docs/Decisions.md, Docs/Backlog.md, Docs/Localization/REVIEW.csv,
  Docs/Visual-v044/CHECKLIST.md — documentação, decisões, limites e revisão EN.

## Preservados

Save pessoal/backup, formato 46, baseline P02, checkpoints/ZIPs anteriores,
InputManager.asset preexistente e os caminhos de propriedade do agente gráfico.
Relatórios antigos reexecutados pelos runners não fazem parte do commit desta
versão; suas evidências atuais estão nos logs desta pasta.
