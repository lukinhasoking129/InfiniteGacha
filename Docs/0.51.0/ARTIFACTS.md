# Artefatos — v0.51.0

## Windows

- Arquivo: `InfiniteGacha-v0.51.0-Windows.zip`, na raiz do projeto.
- Tamanho medido: 59.484.231 bytes.
- SHA-256: `3CC17B6D73646991C7A275E99FB92B98D4AC934E07C622C263F7809F7A8267A7`.
- 152 entradas verificadas; não contém Library, Temp, Logs, obj ou
  `InfiniteGacha_BurstDebugInformation_DoNotShip`.
- É o executável e seus dados, não o projeto Unity. Fontes, testes,
  release notes e capturas permanecem no repositório da branch
  `feat/summon-ceremony-p23`.

## Evidências

- `suite-results.json`: 42/42 invocações de suíte/build concluídas.
- `final-pass.json`: 5/5 após o último ajuste do álbum.
- P23 Domain: `[V051 Domain] PASSOU: 34 verificações de invocação/journal/migração.`
  Log local: `Logs/p23-final-domain.log`.
- Build Windows: `build-result.txt`, 0 erros/0 avisos.
- Android: `android-apk-result.txt`; compilação não é teste em dispositivo.
- 182 capturas específicas P23. A pasta inclui também duas capturas
  legadas regeneradas pela suíte (Habilidade/Observatorio).
- `layout-PC.csv` e `layout-TouchSim.csv`: 88 linhas cada, truncamento zero
  nas verificações cobertas; não é certificação de todas as telas do jogo.
- `REVIEW.html`: seleção de estrela e resolução para aprovação visual.

Não há vídeo gravado nesta entrega. ★6–7 são fixtures de apresentação.
Android em aparelho/emulador não disponível; iOS **[não validado em dispositivo]**.

## Android — compilação, não certificação de aparelho

- `Builds/InfiniteGacha-v0.51.0-Android.apk`: 48.892.723 bytes;
  SHA-256 `B1EA4D53BD1CA537E94A81ED66C24D8C0A03B4AC1C1260E7F8C4FE8ADDBE28B9`.
- `Builds/InfiniteGacha-v0.51.0-Android.aab`: 48.910.752 bytes;
  SHA-256 `C5F28F29C5BF73D27CA33A2EF6DD2ED5D93F69E2EF158EC7D7DAB00080F08C5A`.
- IL2CPP ARM64, texturas ASTC, sem pacotes novos. Ambos os relatórios
  informam 0 erros/0 avisos: `android-apk-result.txt` / `android-aab-result.txt`.
- Os tamanhos acima são dos arquivos finais; `BuildSummary.totalSize` dos
  relatórios Unity não corresponde ao tamanho comprimido do APK/AAB.
- Não houve publicação em loja nem validação de assinatura para distribuição.
