# Pick Me Up Infinite Gacha — v0.48.0 (P20, entrada móvel)

## Mudanças

- Ações lógicas compartilhadas entre teclado/mouse e toque, preservando a simulação e os replays.
- Combate móvel com joystick virtual no modo manual, botões de ataque/habilidade e foco por mini-carta ou botão; toques rápidos de ataque são preservados para o próximo passo fixo. Automático é o padrão de novos jogos móveis.
- Órbita por arrasto e zoom por pinça no combate; Nexus com pan por um dedo, rotação/zoom por dois dedos e arrasto de prévia durante construção.
- Long-press para tooltips; safe area nas telas principais; save em pausa, perda de foco e memória baixa.
- Preparação de Android ARM64/IL2CPP, APK/AAB; script de exportação iOS e documentação do processo no Mac. O iOS não foi testado em dispositivo.
- O formato do save permanece v41. Nenhum conteúdo, probabilidade ou regra de missão foi alterado.

## Arquivos

- Input: `Assets/Scripts/Input/GameInput.cs`, `TouchControls.cs`, `SafeAreaInset.cs`.
- Integração: `ExpeditionController.cs`, `ExpeditionArenaView.cs`, `ExpeditionArenaView.Mobile.cs`, `ArenaTargetInput.cs`, `NexusWorldView.cs`, `NexusWorldView.Touch.cs`, `NexusFacilitiesUI.cs`, `NexusStartupUI.cs`, `GachaUI.cs`, `GameSaveService.cs`.
- Build e validação: `Assets/Editor/V048MobileBuild.cs`, `V048MobileChecks.cs`, `V048MobilePlayModeChecks.cs`, `InfiniteGachaBuild.cs`, `Tools/BuildAndroid.ps1`, `Tools/BuildIOS.ps1`, `Tools/ValidateVisualSlice.ps1`, `ProjectSettings/ProjectSettings.asset`, `Assets/link.xml`, `Assets/Plugins/iOS/PrivacyInfo.xcprivacy`.
- Documentação: `Docs/0.48.0/CHECKLIST.md`, `Docs/0.48.0/BUILD_VALIDATION.md`, `Docs/Decisions.md`, `Docs/Release/IOS_MAC_STEPS.md`, `Docs/Requests/P20-MobileIcons.md`, `README.md`.

## Testes e limitações

Os resultados medidos estão em `Docs/0.48.0/BUILD_VALIDATION.md`: 34 métodos da suíte passaram; Windows, APK e AAB tiveram 0 erros/0 avisos. O player Windows neste host Intel UHD ficou abaixo de 60 FPS nos cenários de combate; a meta móvel não foi medida. Não há aparelho Android/emulador, Mac, conta Apple Developer nem módulo iOS. Assim, FTUE/desempenho em dispositivos, projeto Xcode e TestFlight não estão certificados. APK/AAB usam assinatura Debug e identificador provisório. Ícones finais, layout de tablet, háptico opcional e relógio antifraude offline permanecem pendentes.
