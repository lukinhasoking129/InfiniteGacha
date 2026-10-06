# v0.91.0 — preservação e divergência anterior de hashes

Não foram apagados/restaurados saves, backup, PNGs históricos ou replays.
Envelope do save: 46. Somente preferências opcionais de apresentação aditivas;
fixtures de teste usam flag de validação e gravação pessoal é suprimida pelo
GameSaveService. O build não foi produzido, nem aberto sobre o save do dono.

Os hashes herdados da entrega anterior **não** correspondem ao save atual:

| Arquivo | Hash anterior | Observado em 06/10 às 13:47 (local) |
| --- | --- | --- |
| save principal | CCDC2511A7B70AD64F1C848B9727206A4D542E3747B0DA9387987F5342FA0D63 | 82408556C78958F2501175F199C77B868FA1E5B1F5289AD43CD7F7A5B0E42E7A |
| backup | 290917393058F7C961D7C299E4998AD4BC982A931BB360817A214A51437BFA6E | B24D3913E1DB71CC2A04029F232CF5181EEDEA93D7FDE157776143C05E378EA7 |

Datas de gravação observadas: principal **12:11:48**, backup **12:01:33**,
ambos anteriores ao teste nativo isolado de **12:31:40**. Havia sessões do Unity
do dono abertas no início; não há evidência suficiente para atribuir a autoria
das gravações ou certificar preservação byte a byte desde a entrega anterior.
**Não reverter a diferença:** isso poderia apagar progresso legítimo do dono.

Verificação leve compara os arquivos atuais observados, não silenciosamente
os antigos. Não confundir esse baseline de observação com validação de migração
ou prova de identidade de todo o histórico. No futuro, um jogo normalmente
salvo muda seu hash; isso não autoriza restauração automática.

Golden P02 armazenado permaneceu idêntico:
`27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11`.
Não houve rebaseline. Reexecução da simulação/replay final permanece pendente.
