# Segurança e migração — v0.59.0

Branch: `feat/base-plaza-v059`.
Checkpoint anterior às alterações: `checkpoint/base-before-v059-20260928`,
commit recuperável `11569a249e3633505b999c554b44ddcd1610ea92`.
Não foram descartadas alterações preexistentes nem sobrescritos ZIPs anteriores.

Os testes usaram `-infiniteGachaValidation`. O save pessoal e o backup foram
lidos apenas em clones na memória para conferir a migração. Em ambos,
moedas/RNG, seis heróis, quinze equipamentos, seis replays e os demais campos
protegidos de campanha/equipes permaneceram iguais. Fixtures também provaram
conservação de construções, IDs, idempotência e reload do estado aditivo.

SHA-256 dos arquivos pessoais, antes das mudanças e após a validação em
28/09/2026, permaneceram iguais:

| Arquivo | SHA-256 |
| --- | --- |
| infinite_gacha_save.json | 6755A0D547ECFDBC5CD74F896278951401E5F28E4F3F3F495225C292DAC40E39 |
| infinite_gacha_save.backup.json | 9A47E07F26E40AE629FAF29F2235331F584CA70393C7764A0DFB35CE6DECD804 |

Formato externo permanece 43; `settlement.rulesVersion=1` é aditivo.
Snapshots/replays não recebem retrofits. Um esquema de base futuro não é
rebaixado e bloqueia escrita por esta versão.

Compatibilidade é **para frente**: não grave um save já migrado com um
executável anterior, pois ele desconhece os campos novos. Faça uma cópia
separada antes de testar builds anteriores. Não há save pessoal nos ZIPs.

Nenhum arquivo dos caminhos gráficos protegidos foi alterado. Build Windows
final e checksums foram verificados; aparelho Android/iOS não foi validado.
