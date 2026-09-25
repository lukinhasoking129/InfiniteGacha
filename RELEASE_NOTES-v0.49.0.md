# Pick Me Up Infinite Gacha — v0.49.0 (P21, fundação URP e desempenho)

## Mudanças

- Migração reversível do render Built-in para URP 14.0.12, com perfis Baixo, Médio e Alto, seleção automática ou manual em Configurações e SRP Batcher habilitado.
- Portabilidade dos shaders de personagens/toon, solo, transparência e contorno para URP sem modificar os fontes do kit Blender. O material importado do personagem é adaptado em runtime; o asset-fonte permanece intacto.
- Redução do número de renderizadores dos avatares procedurais por combinação de malhas rígidas que partilham material e pivô. Sockets, transforms e regras de combate continuam os mesmos.
- Materiais de cor idêntica nas peças estáticas do Nexus passam a ser compartilhados; piso, muralhas, caminhos e emissões que mudam de aparência continuam exclusivos. No fixture de 48 residentes, o contador de materiais caiu de 338 para 176. Isso **não** reduziu SetPass de forma relevante.
- Instrumentação isolada para 48 residentes, combate 10×30, Valemural com 500 guardas/3.240 invasores **abstratos**, retorno ao Nexus e dez cartas de invocação. CSV, capturas e limites configuráveis ficam em `Docs/Perf/`.
- Android passa a exportar texturas ASTC. O formato do save permanece v41 e nenhuma regra de campanha ou RNG foi alterada.

## Arquivos principais

- Render e perfis: `Assets/Editor/V049UrpSetup.cs`, `Assets/Scripts/Rendering/`, `Assets/Shaders/`, `Assets/Settings/Rendering/`, `Assets/Resources/Rendering/`, `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/GraphicsSettings.asset`, `ProjectSettings/QualitySettings.asset`.
- Integração: `Assets/Scripts/NexusWorldView.cs`, `NexusWorldView.EditingCamera.cs`, `NexusWorldView.RenderHelpers.cs`, `NexusWorldView.Buildings.cs`, `NexusWorldView.Performance.cs`, `ExpeditionArenaView.cs`, `ExpeditionArenaView.Ground.cs`, `PreviewRenderer.cs`, `ProceduralAvatarFactory.cs`, `ProceduralFairyFactory.cs`, `AnimePostProcess.cs`, `NexusStartupUI.Settings.cs`, `PresentationPerformance.cs`.
- Benchmark, testes e build: `Assets/Scripts/GameplayPerformanceProbe.cs`, `GameplayPerformanceMetrics.cs`, `Assets/Editor/V049DomainChecks.cs`, `V049PlayModeChecks.cs`, `V049PerformanceBuild.cs`, `V048MobileBuild.cs`, `InfiniteGachaBuild.cs`, `TutorialGroundRegressionChecks.cs`, `Tools/BenchmarkP21.ps1`, `BenchmarkAndroidP21.ps1`, `BuildAndroid.ps1`, `ValidateVisualSlice.ps1`.
- Documentação: `Docs/0.49.0/`, `Docs/Perf/`, `Docs/Requests/P21-URP-Blender-Visual.md`, `Docs/Decisions.md`, `README.md`.

## Validação e limitações

Os resultados numéricos, capturas e estado de cada critério estão em `Docs/0.49.0/CHECKLIST.md` e `Docs/Perf/REPORT-v0.49.0.md`. A suíte concluiu 35 métodos sem falhas **após** o pooling; o build Windows recompilado terminou com 0 erros/0 avisos. No player Release final, o combate 10×30 reduziu draw calls em 60,3% e SetPass em 72,6%, mas o Nexus **regrediu em SetPass** (+51,6%). A linha de base e o Release foram medidos no player Windows offscreen em Intel UHD, **não** numa GTX 1060/RX 580 nem em dispositivos móveis. A meta de 60 FPS e os limites térmicos/memória de Android/iOS permanecem não certificados até ensaio em hardware-alvo. As capturas de estresse ainda mostram rótulos sobrepostos. A cena Valemural usa milhares de combatentes como contagens lógicas e poucos modelos próximos; não é uma prova de renderização de milhares de malhas.

O kit Blender foi exercitado pelos testes de importação, modularidade, rig/empunhadura e pelo benchmark visual; este escopo não produz nem altera novas peças de arte. APK e AAB Android foram reconstruídos após o pooling com 0 erros/0 avisos; o APK contém IL2CPP ARM64. Sem aparelho Android, Mac, módulo iOS ou conta Apple Developer, não há certificação em dispositivo. O identificador Android e a assinatura continuam provisórios, inadequados para publicação. iOS: **[não validado em dispositivo]**.
