# Preservação

Checkpoint anterior: `checkpoint-pre-v0870-mission-summary` em 5d61973.
Branch: `feat/mission-return-summary`. Nenhum ZIP/checkpoint sobrescrito.

SHA256 inicial (05/10/2026, antes de editar):

- Save: `46A05ACD038466CE2A439FD7F242CA13D321DC1BEF6C3B59FD55717CFACD549A`
- Backup: `335EEDC0184638F743D8149956C9951C86ECC49EE4B869231B3B8EF6975498C7`
- P02: `27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11`

Formato 46, campo opcional `missionReturnSummaries`, sem migração destrutiva.
Leitura do save anterior nos testes usa clone em memória; não escreve no original.
InputManager e remoções preexistentes de release notes antigas pertencem ao
dono e ficam fora dos commits. Não restaurar nem incluir essas alterações.

Rechecagem em 05/10/2026 às 19:13 BRT: os três hashes acima continuam idênticos.
Nenhum arquivo de arte sob propriedade do agente de gráficos foi modificado.

Entrega consolidada na mesma branch, com checkpoint final
`checkpoint-v0870-mission-summary`. Implementação/testes em 6400c40, dcd0b43,
bb81941 e ba4c7ca; evidências/documentação no commit da entrega.
Logs Unity brutos permanecem disponíveis localmente, mas não entram no commit
(evitar dados de máquina/licenciamento); resultados/CSV/capturas são versionados.
