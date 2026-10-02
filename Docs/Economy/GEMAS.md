# Gemas e pulls por hora

## Curva v0.71.0 — 01/10/2026

Meta: 500 gemas (uma invocação Avançada) a cada **7–9 dias antes do andar 20**,
com diária já desbloqueada após o andar 5,
e **5–7 dias após desbloquear a semanal**, em sessões modeladas de 40 minutos.
Premium continua custando 1.000. Sem moeda paga, alteração de taxas ou de pity.

| Fonte | Antes | Depois | Frequência/limite |
|---|---:|---:|---|
| Dungeon diária | 4 | 24 | teto UTC compartilhado entre coleta e farm |
| Semanal | 20 | 84 | teto por semana UTC, após o andar 20 |
| Contrato diário | 8 + andar/10 | 18 + min(12, andar/5) | uma conclusão por dia de campanha |
| Torre comum | 6 + andar/15 | 10 + andar/15 | recompensa integral também ao rejogar |
| Marco múltiplo de 5 | 18 + andar/6 | 28 + andar/6 | quando não especial/múltiplo de 10 |
| Marco múltiplo de 10 | 40 + andar/3 | 60 + andar/3 | quando não especial |
| Missão especial | 44 + andar/2 | 70 + andar/2 | depende da dificuldade do mundo |
| Feitos da conta | 0 | 15 / 25 / 40 | Primeira Chama / Trilha Aberta / Cartógrafo; uma vez |
| Farm diário | 1/ciclo | 2/ciclo | continua limitado pelo mesmo teto de 24 |

Divisões inteiras, não arredondamento. Ouro, preços, materiais, exploração e
chance de invocação não mudam. Feitos de herói **não** pagam gemas por cópia.
Feitos da conta já desbloqueados não são pagos retroativamente na migração.
Buckets já pagos preservam o contador; a diferença até o novo teto fica disponível.
Missões diárias antigas sem o sistema de bucket mantêm seus valores históricos.

### Antes/depois medido pelo modelo P21

Três vitórias regulares de Torre + um contrato + uma diária por sessão;
uma semanal a cada sete dias após o 20. Reserva de 10 gemas/dia antes do 20
ou 15 depois para base/pesquisa. Contas maduras, paradas num andar comum:
**nenhum feito/exploração é fingido como renda recorrente**. O relógio das
dungeons é UTC; o contrato usa dia da campanha. A hipótese limita a um contrato
por sessão, mesmo que o jogador possa acelerar esse relógio descansando.

| Andar comum farmado | Dias para 1ª Avançada antes → depois | Avançadas em 28 dias antes → depois |
|---|---:|---:|
| 8 | 25 → 8 | 1 → 3 |
| 26 | 22 → 7 | 1 → 4 |
| 56 | 16 → 7 | 1 → 4 |

CSV de fontes, sumidouro reservado e saldo diário em
`v0.71.0/gem-rhythm.csv`; resumo em `gem-summary.csv`; curva de todos os 100
andares normais/especiais em `gem-floor-curve.csv`. A primeira curva usa cópias
dos JSONs da v0.70.0 em `Docs/0.71.0/Baseline/`, incluindo a aritmética histórica
do contrato. A curva nova chama as regras atuais e os buckets reais.

O P21 completo foi executado antes (`v0.70.0/`, 57.349 verificações) e depois
(`v0.71.0/`, 57.551 no registro inicial, sem a comparação com o novo golden):
esses bots medem mortalidade/progresso/recursos, não tempo humano.
Nos seis percursos do bot, o ledger teve as mesmas 246 transações:
gemas positivas **622 → 874** (Torre/vitórias 598 → 850; FTUE 24 mantido).
Ouro total 37.530 inalterado. CSVs de invocações, equipes, fuzz de save e
tempo-até-andar ficaram byte a byte idênticos. O hash econômico mudou
deliberadamente de `59201B706E7BB838A73D7423E7CA70D0F2AD291AE4BB03616F685DA447CC9FCE`
para `E31DAD95B7103DCD2E1663730810E7684D93DC624CF5242DAFDEB0D60A0B2CE1`.
O novo checkpoint fica em `Docs/0.71.0/economy-golden.txt`; o golden histórico
e o timing não foram substituídos. Comparação de regressão usa esse checkpoint.
O bot histórico permanece bloqueado no andar 10; não demonstra campanha 1–100.
Gemas de feitos e especiais tornam a primeira progressão mais generosa do que
o cenário estagnado. Gastar todas as gemas em pesquisa naturalmente adia pulls.

**Risco preservado:** replays de Torre mantêm recompensa integral conforme o
pedido anterior. Farm intenso e repouso acelerado podem gerar renda sem teto.
“Raro” é um alvo para o fluxo médio, não uma garantia anti-farm. Limitar replays,
trocar o relógio do contrato ou impor um teto novo exigiria aprovação; não foi feito.
Não há playtest de 40 minutos ou certificação de ritmo humano/dispositivo aqui.

Reprodução: `Tools/ValidateEconomyProduction.ps1` (sem gráficos, watchdog).
O menu antigo P23 e `Tools/SimulateSummonEconomy.ps1` agora usam o mesmo modelo
e criam `Docs/Economy/Projection-<UTC>/`; nunca reescrevem este documento.
O registro deliberado do golden econômico novo tem flag única
`-RecordReviewedGolden`; o golden v0.56 e os replays não são sobrescritos.

## Histórico preservado — projeção anterior

Gerado das regras v0.67.0. Sem moeda paga real.

Hipótese: 10 vitórias por hora (6 min com preparação por andar), sem derrotas ou gastos em instalações/pesquisa. Não é medição de jogadores. Recompensas de combate/eventos opcionais não incluídas. Replays mantêm recompensa; logo farm repetido pode superar esta progressão linear.

As faixas modelam vitórias regulares pós-tutorial, não a primeira sessão FTUE: entregas guiadas, recompensas zero de tutorial/replay e tempo de desbloqueio não foram simulados. Andares especiais na projeção são os de dez em dez (mundo normal); mundos de alta dificuldade com especiais a cada cinco podem pagar diferente.

| Faixa | Torre | Exploração única | Missão diária | Dungeon diária | Total gemas | Avançado/h | Premium/h | Ouro Torre | Comum/h |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1–10 | 115 | 55 | 9 | 4 | 183 | 0.37 | 0.18 | 9360 | 37.44 |
| 11–20 | 126 | 75 | 10 | 4 | 215 | 0.43 | 0.22 | 19860 | 79.44 |
| 21–30 | 137 | 95 | 11 | 4 | 247 | 0.49 | 0.25 | 30360 | 121.44 |
| 31–40 | 151 | 115 | 12 | 4 | 282 | 0.56 | 0.28 | 40860 | 163.44 |
| 41–50 | 162 | 135 | 13 | 4 | 314 | 0.63 | 0.31 | 51360 | 205.44 |
| 51–60 | 173 | 155 | 14 | 4 | 346 | 0.69 | 0.35 | 61860 | 247.44 |
| 61–70 | 187 | 175 | 15 | 4 | 381 | 0.76 | 0.38 | 72360 | 289.44 |
| 71–80 | 198 | 195 | 16 | 4 | 413 | 0.83 | 0.41 | 82860 | 331.44 |
| 81–90 | 209 | 215 | 17 | 4 | 445 | 0.89 | 0.45 | 93360 | 373.44 |
| 91–100 | 223 | 235 | 18 | 4 | 480 | 0.96 | 0.48 | 103860 | 415.44 |

Custos existentes: Comum 250 ouro; Avançado 500 gemas; Premium 1000 gemas. Garantia compartilhada Avançado/Premium: 300. Não houve ajuste de preços ou taxas.

Conquistas: não existe pagamento de gemas implementado para este sistema; contribuição real considerada 0. Ganho por novos marcos únicos de conquista permanece pendente, não foi criado para inflar a projeção.

Diárias: a tabela inclui UMA primeira conclusão de dungeon (4 gemas) e UM contrato por sessão ilustrativa. Contratos só uma vez por dia de campanha; dungeon repetida paga 1 por vitória. Não extrapolar estas fontes como ilimitadas por hora. Exploração é única por marco.

Gemas continuam escassas em progressão normal; farm de andares altos/repetições e custos de construção/pesquisa exigem estudo de sessões reais. Modos de teste com recursos infinitos são excluídos.

Reprodução: Tools/SimulateSummonEconomy.ps1 ou menu Infinite Gacha/P23/Project gem economy.

