# Arquivos — v0.54.0 (P14)

Todos os caminhos abaixo são relativos à raiz do projeto. Arquivos `.meta`
acompanham os novos assets Unity. Nenhuma cena, mesh, shader ou prefab visual
foi refeito nesta versão.

## Código e dados novos

- `Assets/Scripts/Onboarding/FtueState.cs`
- `Assets/Scripts/Onboarding/FtueRules.cs`
- `Assets/Scripts/Onboarding/FtueController.cs`
- `Assets/Scripts/Onboarding/FtueController.UI.cs`
- `Assets/Scripts/Onboarding/FtueDemoSmokeProbe.cs`
- `Assets/Scripts/NexusNavigationUI.Onboarding.cs`
- `Assets/Resources/Onboarding/ftue-v1.json`
- `Assets/Editor/V054DomainChecks.cs`
- `Assets/Editor/V054HeadlessChecks.cs`
- `Assets/Editor/V054PlayModeChecks.cs`
- `Assets/Editor/V054PlayModeChecks.Capture.cs`
- `Tools/BuildDemo.ps1`

## Código/configuração existente alterado

- `Assets/Scripts/GameSaveData.cs`: estado aditivo e marcador explícito de FTUE.
- `Assets/Scripts/GameSaveService.cs`: criação nova, isolamento da demo/recuperação.
- `Assets/Scripts/GachaUI.cs`: versão e inicialização única do controlador.
- `Assets/Scripts/CampaignRules.cs`: gate de andar somente na compilação DEMO.
- `Assets/Scripts/Audio/GameAudioManager.Music.cs`: proteção contra preferências nulas.
- `Assets/Editor/InfiniteGachaBuild.cs`: builds normal e DEMO separados.
- `Assets/Resources/Localization/pt-BR.json` e `en.json`: textos P14.
- `ProjectSettings/ProjectSettings.asset`: versão do produto.
- `Tools/ValidateVisualSlice.ps1`: inclusão dos quatro runners P14.
- `Tools/PackageVisualSlice.ps1`: carregamento explícito de Compression para Windows PowerShell 5.1.

## Documentação e evidências

- `README.md`, `RELEASE_NOTES-v0.54.0.md`.
- `Docs/Architecture.md`, `Docs/Decisions.md`, `Docs/Backlog.md`.
- `Docs/Localization/REVIEW.csv`: revisão humana das novas traduções pendente.
- `Docs/Visual-v044/CHECKLIST.md`: referência cruzada P14.
- `Docs/Requests/p14-portrait-review.md`: pedido de revisão ao responsável gráfico.
- `Docs/0.54.0/CHECKLIST.md`, `TESTES.md`, `FILES.md`, `REVIEW.html`.
- `Docs/0.54.0/suite-results.json`, `final-checks.json`, `save-integrity.txt`, relatórios de domínio/headless/build/demo/Android
  e evidências do runner de estabilidade preexistente.
- `Docs/0.54.0/PC/` e `TouchSim/`: capturas de 14 passos em cinco proporções,
  `checks.txt`, `bot-results.json`, `floors.csv`.

Os 14 identificadores de captura são: `00-opening`, `00-master`, `01-call`,
`01-cards`, `02-construction`, `03-party`, `04-mission`, `04-combat`,
`05-synthesis`, `06-skill`, `07-social`, `08-hook`, `09-codex`, `10-demo-end`.
Sufixos de resolução: `1280x720`, `1920x1080`, `2520x1080`, `2556x1179`,
`2360x1640`. Os diretórios e a galeria permitem consultar cada arquivo.

## Intencionalmente preservados

Save real e backup; formato 41; IDs/RNG/campanhas e replays anteriores;
`Docs/Source/Mecanicas_a_gerar.docx`; todos os caminhos de arte protegidos;
checkpoints/ZIPs anteriores. Capturas antigas e InputManager já modificados
antes deste trabalho não integram o commit P14.

## Binários (fora do Git)

- `Builds/InfiniteGacha-v0.54.0-Windows/InfiniteGacha.exe`.
- `Builds/InfiniteGacha-v0.54.0-DEMO-Windows/InfiniteGacha.exe` (save separado).
- `Builds/InfiniteGacha-v0.54.0-Android.apk` (não testado em aparelho).
- `InfiniteGacha-v0.54.0-VisualSlice.zip`, `InfiniteGacha-v0.54.0-Windows.zip`
  e `InfiniteGacha-v0.54.0-DEMO-Windows.zip`: fonte e executáveis empacotados.
