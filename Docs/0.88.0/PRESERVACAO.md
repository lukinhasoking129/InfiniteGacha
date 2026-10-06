# Preservação da v0.87.0

Checkpoint anterior: `checkpoint-pre-v0880-equipment-family-filter`, commit `fe9b39d`.
Branch nova `feat/equipment-family-filter`. Sem reset/restauração de alterações
preexistentes, sem edição dos caminhos de arte protegidos.

SHA256 dos arquivos pessoais antes dos testes (05/10/2026):

- Save: `CCDC2511A7B70AD64F1C848B9727206A4D542E3747B0DA9387987F5342FA0D63`.
- Backup: `290917393058F7C961D7C299E4998AD4BC982A931BB360817A214A51437BFA6E`.
- Golden P02: `27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11`.

Fixtures e saves gravados pelos testes usam o store isolado de validação.
Filtro não é persistido: nada precisa migrar e os enums dos itens não mudam.
Conferência final em 05/10/2026: os três hashes permanecem idênticos após a
suíte headless e captura gráfica aprovada. Save e backup pessoais não gravados.
