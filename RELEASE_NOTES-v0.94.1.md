# v0.94.1 — Ilustração inteira na Invocação

07/10/2026. Ajuste visual delimitado solicitado pelo dono; não é novo remake.

## Mudanças

- Removido o preenchimento com recorte que ampliava a pintura do altar.
- Cada altar de heróis conserva sua imagem inteira, com proporção 2:1.
- Slot responsivo reservado à direita da informação; encaixe proporcional com
  margens quando necessário, sem distorcer ou invadir a área de texto.
- Atlas original e apresentação de equipamentos intactos; nenhuma alteração
  de invocação, custo, garantia, RNG, retrato persistente ou save (formato 46).

## Arquivos

- `Assets/Scripts/SummonBannerArt.cs`: banda completa + AspectRatioFitter.
- `Assets/Scripts/SummonHubView.Layout.cs`: slot separado e ajuste responsivo.
- `Assets/Scripts/GachaUI.cs`, `ProjectSettings/ProjectSettings.asset`: versão.
- `Assets/Editor/V0941DomainChecks.cs` e `.meta`: regressão nativa específica.
- `Tools/SummonBannerFitChecks.cs`, `Tools/TestSummonBannerFit.ps1`: teste leve
  do método real, sem iniciar o Editor/uma campanha.
- `README.md`, `Docs/Decisions.md`, `Docs/Visual-v044/CHECKLIST.md`.
- `Docs/0.94.1/`: checklist, roteiro, screenshot anterior enviado pelo dono,
  checks, logs de compilação/guarda e hashes de preservação.

## Validação

- PASS: 630 checks gerenciados de UVs da fonte real. Sem mocks do método.
- PASS: compilação gerenciada Assembly-CSharp, zero diagnósticos.
- INTERROMPIDO: compilação Assembly-CSharp-Editor ao atingir 81% de memória
  comprometida, limite 80%; sem diagnóstico antes da interrupção. Isso NÃO é
  aprovação da compilação Editor nem build. Não houve retentativa automática.
- Save e backup pessoais, documento, atlas e baseline histórico intactos.
- Suíte completa e build não executados, conforme escopo reduzido autorizado.

## Limitações

- AspectRatioFitter/layout/captura final ainda sem teste nativo nesta revisão.
  `V0941DomainChecks.RunBatch` preparado para uma sessão segura posterior.
- Nenhuma certificação de FPS, GPU, GC, Android/iOS ou arte final.
- As margens podem variar por proporção/resolução; são intencionais para mostrar
  a composição completa, em vez de reintroduzir o recorte.

Branch `feat/summon-banner-fit-v0941`; segurança anterior em
`checkpoint-before-summon-banner-fit-v0941` (8bf945f). Alterações antigas e
checkpoints/ZIPs preservados. Roteiro: `Docs/0.94.1/TESTAR.md`.
