# Artefatos — v0.52.0 / P12

Conferência final em 26/09/2026. Caminhos relativos à raiz do projeto.
Os binários ficam em Builds (ignorado pelo Git); fontes e evidências estão no
checkpoint local da branch `feat/audio-foundation-p12`, tag `v0.52.0`.
O checkpoint anterior `checkpoint/p12-before-audio-v051` foi preservado.

## Distribuição Windows

- `Builds/InfiniteGacha-v0.52.0-Windows.zip`: 60.302.426 bytes.
  SHA-256: `5C0C3C017A307417E309B4F2F6425AE742BB32675D66A37CA880ADDC3DBC9915`.
- Executável interno `InfiniteGacha.exe`: 666.624 bytes.
  SHA-256: `F5F73D8616A2500E0FB0223D83774E2D7F6A74C1BBDAD772F4FEFC9BF5812036`.
- Arquivo ZIP verificado: 160 entradas, um executável, 131 entradas em
  InfiniteGacha_Data; nenhuma entrada Library, Temp, Logs ou obj.
- Extraia a pasta inteira, preservando Data/DLLs junto ao executável.
  Nenhum arquivo de save do jogador foi incluído no pacote.

Build: Succeeded, zero erros, zero avisos. Saída de áudio do último executável
confirmada pelo smoke em `audio-executable.csv`. Isso prova saída não silenciosa
e limites do pool/DSP, não substitui revisão auditiva artística.

## Android

- `Builds/InfiniteGacha-v0.52.0-Android.apk`: 50.017.167 bytes.
  SHA-256: `B9E61DB84BC431FF3467C10B006D885CFFB500B715F0BF1033F7E62D2A1FDDC7`.
- `Builds/InfiniteGacha-v0.52.0-Android.aab`: 49.867.511 bytes.
  SHA-256: `438274652F512193F8166811A289E6FD9F651D0547B61A3F8EF7F83D1B097CB6`.

Ambos: IL2CPP ARM64, Succeeded, zero erros e avisos. O campo Bytes do relatório
Unity inclui dados descomprimidos e não é o tamanho do APK/AAB indicado acima.
Sem aparelho/emulador disponível: não certificado em dispositivo. O AAB é
artefato de distribuição, não um pacote diretamente instalável como APK.

## iOS

**[não validado em dispositivo]**. Não houve novo build iOS nesta entrega.
Sem Mac, conta Apple Developer ou dispositivo. APIs/importações preparadas não
certificam modo silencioso, interrupções, memória, assinatura ou execução real.

## Fontes e evidências

- `FILES.md`: inventário das alterações de código, assets, ferramentas e docs.
- `CHECKLIST.md`: estados validado/parcial/pendente de cada entrega P12.
- `VALIDATION.md`: comandos, resultados, falhas corrigidas e limites das provas.
- `audio-final-results.json`: cinco etapas finais, todas com ExitCode 0.
- `suite-results.json`: 44 métodos aprovados após a repetição documentada.
- `Captures/`: configurações PT-BR/EN/pseudo-loc e reações Nexus/combate.
- `../Audio/AUDIO_BIBLE.md`: cues, prioridades, tom e fluxo de substituição.

Saves reais e backup foram consultados novamente somente para leitura no
fechamento: hashes idênticos aos registrados em `save-isolation.txt`.
Nenhum upload, publicação ou push foi realizado.
