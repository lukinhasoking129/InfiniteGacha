# Pick Me Up Infinite Gacha — v0.50.0

P22: primeira entrega do sistema de design e revisão visual. **Parcial: não é
o revamp artístico completo nem versão final para publicação.**

## Mudanças

- Tema ScriptableObject e oito bases de prefab reutilizáveis. Arena passa a
  instanciar o botão e bloco vital do kit.
- CanvasScaler 1920×1080 e polimento dirigido por mudança de hierarquia,
  substituindo o polling de 0,65 s. Sprites UI sliced substituídos por fill
  sólido para corrigir desaparecimento do fundo de botões no URP.
- Blocos vitais compactos PC, barras no foco móvel, rolagem das listas e
  controles móveis menores. Briefing essencial com “Ver mais”.
- Texturas originais de floresta/pântano integradas e mistura estocástica de
  quatro amostras com variação macro no chão URP.
- Seis malhas próprias compartilhadas de cenário substituem primitivas em
  troncos/copas/rochas/colunas/casas/tufos, preservando colliders e navegação.
- Limites das malhas ajustados aos originais (inclusive altura de cilindros),
  com teste de footprint. Grade de horário/chuva só na RenderTexture do mundo.
- Novos textos da fatia em PT-BR/EN; traduções EN registradas para revisão humana.
- Gameplay congelado; save v41 preservado, sem alteração nas regras/RNG.

## Arquivos criados

- `Assets/Scripts/UI/AnimeUiTheme.cs`, `AnimeUiHierarchyObserver.cs`.
- `Assets/Scripts/ExpeditionArenaView.HudP22.cs`, `ExpeditionArenaView.MobileHudP22.cs`.
- `Assets/Scripts/Environment/StylizedBiomeMeshesP22.cs`.
- `Assets/Editor/V050UiKitBuilder.cs`, `V050VisualChecks.cs`, `V050VisualPlayModeChecks.cs`.
- `Assets/Resources/UI/AnimeUiThemeP22.asset`, oito prefabs em `UI/Prefabs/`.
- Duas PNGs em `Assets/Resources/Textures/Biomes/`; metas Unity correspondentes.
- `Docs/0.50.0/`, pedido de arte `Docs/Requests/P22-Environment-Nexus-Cards.md`.

## Arquivos modificados

- `Assets/Scripts/AnimeUiPolish.cs`, `GachaUI.cs`, `ExpeditionArenaView.cs`,
  `ExpeditionArenaView.Rendering.cs`, `.Ground.cs`, `.Landmarks.cs`, `.Mobile.cs`.
- `Assets/Shaders/BattlefieldGroundURP.shader`, `Assets/Scenes/GachaDemo.unity`.
- `Assets/Resources/Localization/pt-BR.json`, `en.json`, `Docs/Localization/REVIEW.csv`.
- `Assets/Editor/InfiniteGachaBuild.cs`, `V048MobilePlayModeChecks.cs`,
  `TutorialGroundRegressionChecks.cs`, `Tools/ValidateVisualSlice.ps1`,
  `Tools/ValidateP22.ps1`,
  `ProjectSettings/ProjectSettings.asset`, `README.md`, `Docs/Decisions.md`,
  `Docs/Visual-v044/CHECKLIST.md`.

Não incluir alterações preexistentes de InputManager, auditoria e capturas
históricas como mudanças deste escopo.

## Testes e limitações

Consulte `Docs/0.50.0/TESTES.md`, `CHECKLIST.md` e `suite-results.json` para
resultados finais: suíte completa 39/39 invocações, 29 checks novos e passagem
final 6/6. Golden masters dos cinco andares/replays passaram sem diferenças.
Build Windows final: 0 erros/0 avisos; 127.952.912 bytes.
ZIP executável: `InfiniteGacha-v0.50.0-Windows.zip`, sem artefatos temporários
ou pasta BurstDebugInformation_DoNotShip. Não é pacote do projeto-fonte.
Capturas reais do Unity offscreen cobrem sete telas e dez resoluções; móvel
é simulação de toque no Windows, não ensaio Android/iOS nem Device Simulator.

Ainda faltam kits artísticos completos de biomas e Nexus, cartas finais,
tipografia/ícones/transições, migração total para LayoutGroups e revisão
universal de truncamento/safe area. Grade noturno não substitui luz/skybox finais.
Persistem primitivas em partes do cenário. O shader novo tem custo GPU maior
por amostra; desempenho-alvo permanece não certificado. Nenhum arquivo de arte
protegido foi modificado. iOS: **[não validado em dispositivo]**.

Benchmark do executável concluído (cinco cenários, modo Quick, host abaixo do
hardware-alvo). Nexus 48: mediana 155,49 ms, regressão de 16,8% nesta rodada;
combate 10×30: 87,95 ms. Draw calls/SetPass do combate não foram reduzidos.
Não certifica FPS apresentado, GPU, temperatura, zero alocação ou longa sessão.
Dados brutos em `Docs/Perf/Release-p22-v0500/`; análise em `Docs/0.50.0/PERF.md`.
