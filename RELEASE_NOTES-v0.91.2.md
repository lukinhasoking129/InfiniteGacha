# v0.91.2 — hotfix CanvasRenderer da coleção

## Mudanças

- Corrigida a dependência ausente das molduras/medalhões da v0.91.1, origem do
  erro em PooledHero durante RectMask2D.PerformClipping. RequireComponent
  garante renderer na criação, antes de o graphic entrar no registro de UI.
- Mesma omissão corrigida em NexusIslandGraphic após auditoria dos sete
  gráficos customizados. Demais gráficos já declaravam a dependência.
- Sem alterar layout, retratos persistentes, gameplay, RNG ou save 46.

## Arquivos alterados/criados

- Assets/Scripts/{RosterCardFrameGraphic,RosterMedallionGraphic,NexusIslandGraphic,GachaUI}.cs
- Assets/Editor/V0911PlayModeChecks.cs
- Assets/Editor/V0912{DomainChecks,PlayModeChecks,LegacyUnrequiredGraphic}.cs + metas
- ProjectSettings/ProjectSettings.asset, README.md, Docs/Decisions.md,
  Docs/Visual-v044/CHECKLIST.md
- Tools/CheckRosterCanvasRenderers.ps1, Docs/0.91.2/**, estas notas.

## Testes e limitações

Compilação gerenciada runtime/Editor sem erros/avisos; 3.845 checks leves de
layout/preferências passaram. Testes nativos pequenos preparados, mas Unity
parou pelo guarda 80% (78% → 81%) antes de executá-los. Suíte completa,
capturas/P02/build Windows pendentes. Android/iOS [não validado em dispositivo].

Checkpoint anterior a4d3f97 preservado. Save/backup/golden pessoal intactos.
Pare/reinicie o Play Mode após compilar: objetos já criados com a versão
defeituosa não são certificados por simples hot reload. Ver Docs/0.91.2/TESTAR.md.
