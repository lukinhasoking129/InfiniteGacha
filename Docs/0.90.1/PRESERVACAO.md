# Preservação — hotfix 0.90.1

Leitura de SHA256 em 06/10/2026. Os hashes continuam iguais aos registrados
antes do hotfix; os arquivos pessoais foram somente lidos para calcular o hash.

- Save pessoal: `CCDC2511A7B70AD64F1C848B9727206A4D542E3747B0DA9387987F5342FA0D63`.
- Backup pessoal: `290917393058F7C961D7C299E4998AD4BC982A931BB360817A214A51437BFA6E`.
- Golden histórico `Docs/0.45.4/golden-baseline.json`:
  `27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11`.

O teste nativo exige `-infiniteGachaValidation`; nunca usar o save pessoal
como saída. A coincidência de hashes prova preservação dos arquivos, não
verificação do comportamento de todos os replays históricos.
