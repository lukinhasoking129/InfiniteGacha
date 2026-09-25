# Validação v0.48.0 — P20

Em 25/09/2026, Unity 2022.3.62f3 no Windows. Os testes usam `-infiniteGachaValidation`; não escrevem no save do jogador.

- `Tools/ValidateVisualSlice.ps1 -Version 0.48.0`: **34 métodos, 0 falhas** em `suite-results.json`. O golden master cobriu 5 andares e replays. Dois relatórios visuais legados sofreram bloqueio transitório de arquivo Win32 1224 em rodadas anteriores; a rodada final passou, com repetição automática limitada a esse erro. `V047LocalizationChecks` registrou 788 verificações; não somamos contagens de suítes sobrepostas.
- Build Windows: **0 erros, 0 avisos**, `Builds/InfiniteGacha-v0.48.0-Windows/InfiniteGacha.exe`.
- APK Android: **0 erros, 0 avisos**, 43.434.537 bytes, SHA-256 `6214E10FF5A74D28992FB46AE264166FE7A78AAC1273B0458FBF0B9A935CAC23`.
- AAB Android: **0 erros, 0 avisos**, 43.446.911 bytes, SHA-256 `C799F5FEB636A9F525BE7F2BB668D0654C36B6339F5204D5C4FB28908547FB5D`.
- Manifesto APK: ARM64/IL2CPP, minSdk 26, targetSdk 36, paisagem, GLES3 com Vulkan declarado, nenhuma permissão solicitada. O certificado é **Android Debug** e o identificador é **`com.DefaultCompany.InfiniteGacha`**: não publicar assim. Ícones adaptativos e assinatura de produção pendentes.
- `adb devices -l`: nenhum aparelho. Não havia emulador instalado nem virtualização habilitada. Não houve instalação, FTUE, teste de interrupção, safe area física, FPS ou temperatura em Android.
- iOS: `Tools/BuildIOS.ps1` retornou código 1 com causa explícita **iOS Build Support não instalado**; nenhum projeto Xcode foi exportado. O dono confirmou ausência de Mac e conta Apple Developer. **[não validado em dispositivo]**.

## Desempenho medido, não estimado

`Measurements-P20-final/Windows-player-optimized.json` mediu o player Windows em 1920×1080, qualidade média, Intel UHD Graphics, renderização offscreen sem apresentação/vsync. Não representa a GPU mínima proposta nem um celular. Medianas: Nexus 12 heróis **23,60 ms**, combate 2×4 **38,18 ms**, combate 10×20 **66,74/62,42 ms**, Nexus após três missões **33,42 ms**. FPS de 60 estáveis **não demonstrados**. O contador de bytes de GC do player retornou `-1` (indisponível), então não há afirmação de alocação zero.

As 7 capturas `Captures/Touch-*.png` são quadros reais do jogo obtidos por runner no Editor, em 16:9 e 21:9. Não são capturas de Android nem do Device Simulator iOS.
