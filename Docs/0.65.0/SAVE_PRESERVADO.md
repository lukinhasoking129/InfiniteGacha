# Preservação do save pessoal

Formato externo permanece em 46. Nenhum dado novo de gameplay persistente.
Último altar/quantidade são estado da sessão de UI, não novo campo de save.

SHA-256 anterior e posterior do save **e** de seu backup:

`00BFB02B578063CEE087C005D0965F25B3E28E107DD2D1AA44AB4ADF2AC35D2A`

Arquivos conferidos em `LocalLow/DefaultCompany/InfiniteGacha/`:
`infinite_gacha_save.json` e `infinite_gacha_save.backup.json`.
Testes usam `-infiniteGachaValidation`; gravação pessoal suprimida.
Uma cópia do save anterior é lida/normalizada pelo teste de domínio,
conservando recursos, garantia, inventário e heróis. O original não é gravado.
Goldens P02 e de feitos permanentes permanecem checkpoints, sem regeneração.
