# Preservação — v0.97.0

Comparação SHA-256 antes/depois durante a etapa (reverificação 08/10/2026):

| Arquivo | Hash idêntico |
| --- | --- |
| Save pessoal | 6B35BD35CD434CA56B21819A501C9980808FD5F991046AD1D7D33DAA9E34CAE5 |
| Backup pessoal | 7173085F31E1798F91A21ACB5504BE3EBF7F5BFEDD8DA8551877838559CC477F |
| Golden histórico 0.45.4 | 27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11 |
| Documento de mecânicas | 2F34ED65E5E1943D1258EA6FD139A30E1BE4390FD4F1F3A3C1BF1D63BBA2419D |

Save/backup estão em AppData/LocalLow/DefaultCompany/InfiniteGacha. Consultas
UI não os alteram. Testes usam flag infiniteGachaValidation e fixtures
isoladas; fotografias iniciais de QA ficam no cache temporário de validação.
A loja somente carrega o retrato persistente, nunca captura ao filtrar.

Envelope permanece46: campo combatShopPreferences aditivo, default para saves
sem o campo, normalize apenas na cópia. Nenhum ID ou progresso migrado/resetado.
Heróis, moedas, equipes, itens e RNG preservados no roundtrip isolado.

Rules.BuyGift ganhou somente saída estruturada bool accepted. O wrapper
antigo é compatível, fórmulas/ordem/gasto/histórico continuam iguais. Para os
19 produtos em20 seeds, sessão nova e comando oficial geram JSON igual.
Golden é comparado, não atualizado. Resultados/replays não dependem da UI.

Branch feat/combat-shop-remake-v0970, checkpoint anterior
checkpoint-before-combat-shop-v0970. Nenhum caminho protegido de gráficos
alterado. Alterações preexistentes (incluindo InputManager e renderer High)
permanecem fora da propriedade/commit desta etapa.

O runner completo conserva relatórios históricos existentes e guarda novas
evidências em LegacyReports antes de restaurar os originais. Guardas mantidos:
commit80%, RAM livre4GiB, Unity privado5GiB e disco10GiB. Sem encerrar apps.
