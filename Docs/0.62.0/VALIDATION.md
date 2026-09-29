# v0.62.0 — Evidências de validação

Data: 29/09/2026. Branch: `feat/feitos-v062`. Checkpoint anterior:
`checkpoint/feitos-before-v062-20260929`.

| Verificação | Resultado | Evidência |
| --- | --- | --- |
| Suíte de regressão existente e V062 | 75/75 métodos, sem falhas | `suite-results.json` |
| Domínio V062 | 301 verificações | `domain-checks.txt` |
| PlayMode V062 PC | 110 verificações | `playmode-pc.txt` |
| PlayMode V062 toque simulado | 110 verificações | `playmode-touch.txt` |
| Golden master histórico | passou, sem mudança de hash | `Logs/v0620-golden2.log` |
| Economia e robustez | 57.349 verificações, 5 riscos e 6 campanhas bloqueadas registradas | `Docs/Economy/v0.62.0/result.json`, `SIMULACAO.md` |
| Build Windows | sucesso, 0 erros, 0 avisos | `build-result.txt` |

O executável foi gerado em
`Builds/InfiniteGacha-v0.62.0-Windows/InfiniteGacha.exe`. Isso confirma o
build, não certifica desempenho nem uma sessão manual longa.

Capturas reais do runner:

- `Captures/HeroFeats-PC-1280x720.png`
- `Captures/HeroFeats-PC-1920x1080.png`
- `Captures/HeroFeats-TouchSim-2340x1080.png`
- `Captures/AwakeningNotice-PC-1920x1080.png`

O save pessoal e seu backup em `AppData/LocalLow/DefaultCompany/InfiniteGacha`
mantiveram os SHA-256 medidos antes desta versão:

- `infinite_gacha_save.json`:
  `6755A0D547ECFDBC5CD74F896278951401E5F28E4F3F3F495225C292DAC40E39`
- `infinite_gacha_save.backup.json`:
  `9A47E07F26E40AE629FAF29F2235331F584CA70393C7764A0DFB35CE6DECD804`

Limitações: sem Android, iPhone/iPad ou Mac disponíveis, toque foi simulado e
iOS permanece **não validado em dispositivo**. As novas strings PT-BR ainda
não têm tradução EN. `Draconid` é o substituto atual para dragão. As taxas de
despertar precisam de avaliação em sessão real de jogo. As capturas não cobrem
todas as resoluções previstas no guia de produção.
