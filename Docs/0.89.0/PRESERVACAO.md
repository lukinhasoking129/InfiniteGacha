# Segurança — v0.89.0

Branch `feat/resident-destination-reservations`; checkpoint anterior recuperável
`checkpoint-pre-v0890-resident-destinations` no commit 0f56f3c.
Mudanças preexistentes em InputManager, documentação histórica/limpeza e logs
não pertencem à tarefa e não serão incluídas no commit.

Hashes iniciais (06/10/2026):

- Save pessoal: CCDC2511A7B70AD64F1C848B9727206A4D542E3747B0DA9387987F5342FA0D63
- Backup: 290917393058F7C961D7C299E4998AD4BC982A931BB360817A214A51437BFA6E
- Golden P02: 27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11

Formato 46 mantido; reservas são transitórias de apresentação e não gravadas.
Guardas de host: RAM livre ≥4.096 MB, commit ≤80%, Unity privado ≤5.120 MB,
dois workers BelowNormal. A nova permissão de flag de stress só aceita o
runner isolado V089, além do V083 existente; não relaxa nenhum orçamento.
Não encerra programas do dono; não adiciona dependências/downloads.

Rehash no fecho: os três hashes acima permaneceram idênticos. P02 conserva
cinco andares/replays, dez entradas e 188 golpes; P21 conserva o hash de
simulação da v0.88.0. Não houve mudança de código de runtime depois do build
Windows aprovado; somente testes, ferramentas, documentos e whitespace de
metadados novos (mesmos GUIDs).

A interrupção de V068 por commit de memória detectado em 82% ficou registrada.
Após recuperação do orçamento, a retomada sem elevar limites passou. Valores
máximos/mínimos amostrados, inclusive essa tentativa, em regression-final.json.
