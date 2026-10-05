# Arquivos desta revisão

## Código e testes

- Assets/Scripts/HeroEquipmentLifecycleRules.cs (+ .meta): liberação dos quatro slots.
- Assets/Scripts/PartyManager.cs: REMOVER integrado, sem afetar troca de equipe.
- Assets/Scripts/HeroRosterProjection.cs: filtro de vivos/contador.
- Assets/Scripts/NexusNavigationUI.cs: totais/estado vazio da lista normal.
- Assets/Scripts/NexusFacilitiesUI.cs: visibilidade do atalho de morte/aviso de retenção.
- Assets/Scripts/NexusFacilitiesUI.Memorial.cs: guarda antes de criar/abrir o painel.
- Assets/Scripts/Mortality/MemorialRules.cs: custódia idempotente de legado, fora de missão.
- Assets/Scripts/Mortality/MemorialHallView.cs: guarda em Show/coleta, sem entrega por sobrevivente pelo painel inexistente.
- Assets/Scripts/Localization/GameText.cs: carregamento do suplemento HeroLifecycle.
- Assets/Resources/Localization/HeroLifecycle/pt-BR.json e en.json (+ .meta/pasta): mensagens novas.
- Assets/Resources/Localization/Mortality/pt-BR.json e en.json: status sem inventar sobrevivente no legado.
- Assets/Editor/V082DomainChecks.cs, V082PlayModeChecks.cs e V082UiCapture.cs (+ .meta): aceites isolados e captura opt-in.
- Assets/Scripts/GachaUI.cs e ProjectSettings/ProjectSettings.asset: versão 0.82.0.
- Tools/ValidateHeroLifecycle.ps1 e WriteHeroLifecycleReport.ps1: suíte sequencial com guarda/reporte.

## Documentação/evidência

- README.md e RELEASE_NOTES-v0.82.0.md.
- Docs/Decisions.md, Docs/Localization/REVIEW.csv, Docs/Visual-v044/CHECKLIST.md.
- Docs/0.82.0/: checklist, manifesto, TESTES.md, relatório parcial, baseline
  dos hashes pessoais, resultados e HostChecks.
- Docs/Economy/v0.82.0/: **pendente**, não produzido; P21 não chegou a executar.

Arquivos históricos de resultados podem ser regenerados pelos runners antigos;
não são novos requisitos nem devem ser confundidos com arte editada. Não foram
alterados caminhos de arte/visual protegidos, o save pessoal, seu backup ou
checkpoints/ZIPs anteriores. Mudanças antigas não relacionadas não entram no commit.
