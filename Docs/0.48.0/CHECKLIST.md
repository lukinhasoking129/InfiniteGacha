# P20 — checklist de conformidade, v0.48.0

Legenda: **[validado]** testado no host; **[parcial]** código presente sem validação integral; **[pendente]** não entregue ou não demonstrado. Resultados não medidos não são estimados.

| Requisito | Estado | Evidência/limite |
|---|---|---|
| Camada `IGameInput` e provedores | [validado] | `V048MobileChecks`: 11 verificações; toque curto, joystick e RNG. |
| Rebind de teclado PC | [parcial] | Preferências `PlayerAccessibility` preexistentes preservadas; FTUE completo por teclado/mouse não foi repetido no executável. |
| Combate automático/manual por toque | [parcial] | `V048MobilePlayModeChecks` validou alternância, joystick, ataque e foco em toque simulado; não substitui aparelho. |
| Foco por mini-carta, câmera arrasto/pinça | [parcial] | Toque na mini-carta muda o foco no PlayMode; gestos físicos em Android/iOS não medidos. |
| Nexus toque/construção | [parcial] | Clique, arrasto, pinça e botões existentes; PlayMode confirmou entrada no Nexus; requer teste FTUE em tela real. |
| FTUE completo apenas por toque e apenas por teclado/mouse | [pendente] | O runner cobre título → Nexus → combate, mas não percorre invocação, construção, preparação e retorno sem intervenção em aparelho ou no player. |
| Tooltip por long-press | [parcial] | Implementado; cobertura visual e cancelamento em todos os painéis pendentes. |
| Safe area, alvos 48 dp/pt, tablet | [parcial] | Safe area nas telas principais; auditoria de todos os alvos e layout tablet ainda pendente. |
| Save em pausa/foco/memória baixa | [parcial] | Ganchos de ciclo de vida + escrita atômica preexistente; encerramento pelo SO não testado. |
| Relógio confiável diária/semanal/farm | [pendente] | Sem fonte externa, fraude de relógio após reinício não pode ser impedida; política de saltos ainda não definida. |
| Android ARM64/IL2CPP, APK/AAB | [validado] | Ambos gerados com 0 erros/0 avisos; manifesto e bibliotecas ARM64 inspecionados. Pacotes ainda são de teste, não de loja. |
| Android real/emulador | [pendente] | `adb devices -l` vazio; SDK sem emulador; dono confirmou não ter aparelho disponível. |
| iOS IL2CPP/Xcode/dispositivo | [não validado em dispositivo] | Tentativa de exportação falhou por ausência do iOS Build Support; sem Mac/Apple Developer, não há Xcode nem teste físico. |
| Ícones adaptativos/launch screen | [pendente] | Solicitação `Docs/Requests/P20-MobileIcons.md` à área de gráficos. |
| Privacidade/stripping | [parcial] | `link.xml` e manifesto-base; auditoria Xcode de API required-reason pendente. |
| Háptico opcional | [pendente] | O jogo não vibra; controle explícito de preferência ainda não foi criado. |
| Suite 505+, build Windows, hashes | [validado] | 34 métodos/0 falhas; `V047LocalizationChecks` contou 788 verificações; golden master de 5 andares e replays passou; Windows 0 erros/0 avisos. |
| Capturas de toque | [parcial] | 7 capturas reais do PlayMode em 16:9/21:9; são simulação no Editor, não Android nem Device Simulator iOS. |
| Meta de desempenho | [pendente] | Player Windows offscreen em Intel UHD: mediana 38,18 ms no combate 2×4 e 62,42–66,74 ms no 10×20. Hardware-alvo e celulares não medidos. |

Detalhes, hashes e limites de publicação: [BUILD_VALIDATION.md](BUILD_VALIDATION.md).

## Como testar em 5 passos

1. Execute `Tools/ValidateVisualSlice.ps1 -Version 0.48.0` e confira `Docs/0.48.0/suite-results.json`.
2. No Windows, abra o jogo, configure atalhos e percorra título → Nexus → construção → preparação → combate → retorno; compare replay anterior.
3. Execute `Tools/BuildAndroid.ps1 -Format APK`, instale num aparelho com ADB quando disponível e refaça o ciclo só por toque, inclusive suspensão/retorno.
4. Execute `Tools/BuildAndroid.ps1 -Format AAB` para validar o bundle de teste; antes de publicar, configure identificador, ícones e assinatura de produção.
5. Para iOS, siga `Docs/Release/IOS_MAC_STEPS.md` quando houver Mac, módulo iOS e conta; até lá marque [não validado em dispositivo].
