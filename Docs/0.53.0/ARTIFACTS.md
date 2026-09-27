# Artefatos — v0.53.0 / P13

Branch `feat/combat-impact-p13`; checkpoint anterior `checkpoint/p13-before-impact-v052`.
Fontes e relatórios desta pasta pertencem à entrega. Nenhuma cena foi editada.

## Windows

- `Builds/InfiniteGacha-v0.53.0-Windows.zip`: 60.301.940 bytes.
- SHA-256: `CD6C64A130DB0A340A1D112209B4C5E6DE72B9E1FED32640CDD4CAA81F152FBF`.
- ZIP verificado: 153 arquivos, exatamente um InfiniteGacha.exe.
- Nenhuma entrada Library, Temp, Logs, obj ou DoNotShip; nenhum save do jogador.
- Extraia a pasta inteira, mantendo InfiniteGacha_Data/DLLs junto do executável.
- Build: Succeeded, zero erros e zero avisos; smoke do executável concluído,
  seis capturas não vazias e nenhuma exceção no log do player.
- `ExecutableSmoke`: conferência funcional/offscreen; não certificação de FPS.

## Revisão visual

`REVIEW.html`, `Combat-Before.mp4` e `Combat-After.mp4`: dois vídeos de 5 segundos,
30 FPS, 1280×720, codificados dos 300 PNGs reais da Unity, sem retoque.
MP4 sem áudio; áudio do jogo permanece a infraestrutura P12.
Comparação usa os mesmos estados/eventos gravados. Captura ao quadro 35 inclui
sete categorias de número como estímulo de QA; quadro 65 inclui aviso de skill.

## Save e fontes protegidas

Hashes inicial/final idênticos, formato 41:

- Save: `5770DC96DE79DA7BF7E2A78544750E86FD4A42AE00B78A51769705A390C2625B`.
- Backup: `513FB9FFFC49C8A1E63E928E46DA3259C1718BA86ECC1E0558CC85BA3AF53351`.

Nenhuma alteração em Assets/Art, Assets/Scripts/Visuals, Tools/Blender,
Tools/URP, ManhwaCharacter.shader ou Assets/Materials/Characters.
O novo encoder fica em Tools/EncodeCombatReview.py, fora das fontes protegidas.

## Android e iOS

Ambos os builds Android IL2CPP ARM64 concluíram com zero erros e zero avisos;
relatórios `android-apk-result.txt` e `android-aab-result.txt`.

- `Builds/InfiniteGacha-v0.53.0-Android.apk`: 50.059.617 bytes.
  SHA-256: `A93A8036BE84983ACD2C2AAFDAFD56E7DE76820902C0A36DCFCB47C184A6717F`.
- `Builds/InfiniteGacha-v0.53.0-Android.aab`: 49.910.385 bytes.
  SHA-256: `4A4C37DAE904035712DCC071E9703919AE44C88A390395C67BB9072720C1092A`.

Sem aparelho ou emulador disponível: não certificado em dispositivo. iOS
**[não validado em dispositivo]**; nenhum novo export Xcode nesta entrega,
sem Mac/conta Apple/aparelho.
