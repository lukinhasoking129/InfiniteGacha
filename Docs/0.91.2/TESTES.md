# Evidências e limites — v0.91.2

## Diagnóstico

`HeroRosterView.Collection.cs` cria PooledHero com RectTransform. A moldura é
adicionada por `HeroRosterCardView.Initialize`; o medalhão é outro objeto
RectTransform-only. Ambos herdavam MaskableGraphic sem RequireComponent.

A fonte primária local do uGUI 1.0.0, `Runtime/UI/Core/Graphic.cs:18`, exige
apenas RectTransform. Seu getter canvasRenderer (:453) tenta a recuperação
preguiçosa usando ReferenceEquals, que não detecta wrappers Unity “fake null”.
`MaskableGraphic.cs:158` chama EnableRectClipping sem reparar esse componente.
Isso explica o caminho da exceção relatada; não é shader/material magenta.

A correção declara CanvasRenderer antes de qualquer OnEnable/registro de
recorte. Não adiciona checagens por quadro, não altera uGUI/PackageCache e não
enche todos os objetos de layout de renderers desnecessários.

Auditoria: sete subclasses concretas em Scripts. MissionRewardIcon,
SummonSilhouetteGraphic, SummonPortalGraphic e SummonCardFrameGraphic já
declaravam o renderer. Os dois novos componentes e NexusIslandGraphic foram
ajustados. A fixture legada está exclusivamente no Editor e não entra no build.

## Execução

- `ManagedCompile/20261006-160210/result.json`: runtime 3,96 s; Editor 2,91 s;
  saída 0, logs de compilação vazios. Compilador Roslyn da instalação Unity;
  DLLs temporárias isoladas, sem substituir assemblies de Library.
- Recompilação da fonte final (fixture legada separada):
  `ManagedCompile/20261006-160527/result.json`, runtime 3,64 s e Editor 2,93 s;
  ambos com saída 0 e logs vazios (0 erros/avisos).
- `DependencyChecks/result.txt`: PASS 14 checks de fonte, sete dependências
  explícitas e três fixtures nativas com metas. Não executa a Unity.
- `LayoutChecks/`: PASS 3.845 do código real de layout/preferências. Não é prova
  de clipping nativo, migração via Unity, UI ou FPS.
- `HostChecks/20261006-160237-V0912PlayModeChecks-RunHeadlessBatch/result.json`:
  exit 125, interrupção após 5,49 s, commit 78% → 81%. O método de teste não
  chegou a executar; não existe PASS nativo. Somente o processo lançado pelo
  runner foi parado. Nenhum aplicativo do dono encerrado ou limite elevado.
- Suíte completa, P02 reexecutado, build/capturas não executados nesta revisão.

## Preservação

Hash SHA256 observado antes/depois desta tarefa (nenhum save restaurado):

- save: `32574AC10D3A738C1B13840A8FFDBE7ABBA10C3CA2C07B2BF20D16B7C9AE0F93`
- backup: `FC6A56E0027D719DA57E93B8FD85F4FBC6CF00D4F1BFCEF4468B3E9C73C0784E`
- Docs/0.45.4/golden-baseline.json:
  `27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11`

Esses hashes de save diferem dos observados na tarefa anterior: já estavam
assim na primeira leitura desta tarefa. Preservado o progresso atual; não
atribuída causa nem substituído pela versão antiga. Nenhum caminho protegido
de arte foi editado; mudanças preexistentes fora do escopo foram preservadas.
