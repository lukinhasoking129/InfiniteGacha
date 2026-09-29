# Preservação de campanha — v0.61.0

Checkpoint anterior: `checkpoint/dungeons-before-v061-20260929`, commit
`f3f97b0858b55bd50794eb5fc5b524fe4e4543be` (v0.60.0).
Trabalho isolado na branch `feat/dungeons-v061`.

## Migração

Envelope 44 → 45; estado de dungeons aditivo, esquema 1. Nenhum reset de ouro,
gemas, heróis, equipamentos, grupos, construções, Torre ou replays. Não há
recálculo de atributos/ranks já conquistados. Coorte nova só instalada ao
carregar/criar campanha real; snapshots de missão legados não são transformados.

`V061DomainChecks.Migration` usa fixture do formato anterior e clones de leitura
do save pessoal e backup. Testa instalação idempotente, objeto legado serializado
em versão 0, preservação de estado preenchido/futuro e persistência de Advento.
Não grava clones no diretório do jogador. Runners usam `-infiniteGachaValidation`.

## Arquivos originais

SHA-256 lidos antes da implementação e conferidos novamente após a suíte
em 29/09/2026: os três valores permanecem idênticos.
Não se copia conteúdo pessoal para o Git.

| Arquivo | SHA-256 anterior e posterior (idênticos) |
| --- | --- |
| infinite_gacha_save.json | `6755A0D547ECFDBC5CD74F896278951401E5F28E4F3F3F495225C292DAC40E39` |
| infinite_gacha_save.backup.json | `9A47E07F26E40AE629FAF29F2235331F584CA70393C7764A0DFB35CE6DECD804` |
| Docs/Source/Mecanicas_a_gerar.docx | `2F34ED65E5E1943D1258EA6FD139A30E1BE4390FD4F1F3A3C1BF1D63BBA2419D` |

O golden P02 dos andares 1, 2, 5, 10 e 20 voltou a passar após corrigir a
serialização do campo novo: nenhum arquivo de referência foi regravado.
O resultado econômico histórico também conserva seu hash. Essas provas
não equivalem a certificar balanceamento 1–100 da coorte nova.
