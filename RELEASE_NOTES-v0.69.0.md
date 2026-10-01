# v0.69.0 — Preparar somente a equipe selecionada

## Mudanças implementadas

- Abas Equipe 1–5 no topo; lista compacta exclusiva dos integrantes,
  na ordem de formação, com nome/nível/função `HeroSquadDuty`.
- Seleção oficial compartilhada com Torre e dungeons. Anterior/próximo
  não percorre inventário livre; herói removido não fica selecionado.
- Vazio mostra aviso + Heróis para formar equipe; equipamento e descanso
  ficam indisponíveis. Não há inclusão automática de herói sem equipe.
- Arsenal fecha ao trocar equipe; callbacks revalidam associação e missão.
- Descanso nesta tela recupera apenas integrantes e limita suas escolhas
  autônomas. Avança o dia/eventos da base como antes. Descanso global antigo
  continua disponível aos fluxos anteriores.
- Exigência de Descanso não contorna seleção; faixa de aviso não cobre
  a nova lista. Novos textos PT-BR/EN, revisão humana EN pendente.
- Save permanece em 46; campanha e backup pessoais não foram alterados.

## Arquivos criados

- `Assets/Scripts/PreparationTeamRoster.cs` e `.meta`.
- `Assets/Scripts/NexusNavigationUI.PreparationTeam.cs` e `.meta`.
- `Assets/Editor/V069DomainChecks.cs`, `V069PlayModeChecks.cs` e `.meta`.
- `Assets/Resources/Localization/Preparation/{pt-BR,en}.json` + metas.
- `Tools/CheckPreparationTeamLightweight.ps1`, `ValidatePreparationTeam.ps1`.
- `Docs/0.69.0/{DIAGNOSTICO,SUITE,CHECKLIST}.md`, `Captures/README.md`,
  resultado leve e logs/telemetria da tentativa C# guardada.
- Estas release notes.

## Arquivos modificados

- `Assets/Scripts/NexusExpeditionUI.cs`: seleção, lista, função e ações.
- `Assets/Scripts/NexusEquipmentSelectionUI.cs`: validação do arsenal.
- `Assets/Scripts/NexusNavigationUI.Demands.cs`: atalho/faixa de exigência.
- `Assets/Scripts/CampaignRules.cs`: caminho de descanso da equipe.
- `Assets/Scripts/ExpeditionController.cs`: fachada de descanso restrito.
- `Assets/Scripts/MagicFacilityRules.cs`: escopo das escolhas autônomas.
- `Assets/Scripts/Localization/GameText.cs`: carrega tabela nova.
- `Assets/Scripts/GachaUI.cs`, `ProjectSettings/ProjectSettings.asset`: versão.
- `Tools/ValidateHeroRoster.ps1`: versão parametrizada para logs atuais.
- `README.md`, `Docs/Decisions.md`, `Docs/Visual-v044/CHECKLIST.md`,
  `Docs/Localization/REVIEW.csv`.

## Testes e limitações

**39 verificações leves passaram**, mais validação das 17 chaves e das
**sete funções** cadastradas. Evidência em `Docs/0.69.0/SUITE.md`.
O harness foi depois ampliado para testar PartyManager real; ampliação
não executada porque a memória do host excedeu o preflight.

Compilação completa interrompida em 6,9 s por commit de memória atingir
81%. Não repetir, não aumentar limites; nenhum aplicativo do dono fechado.
Testes Unity, PlayMode, migração isolada, suíte integral, goldens, capturas e
build Windows permanecem pendentes. Nenhuma aprovação visual ou binário
0.69.0 entregue; nenhum resultado antigo foi tratado como atual.
Android/iOS **[não validado em dispositivo]**.

Sem mecânicas fora do escopo, novos pacotes ou alterações de arte protegida.
Branch: `feat/preparation-selected-team`; checkpoint v0.68:
`checkpoint-pre-v069-preparation`. Como testar em cinco passos:
`Docs/0.69.0/CHECKLIST.md`.
