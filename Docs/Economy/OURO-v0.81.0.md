# Ouro sem teto — v0.81.0

## Regra e premissas

Ouro não tem limite de armazém/coleta. Benefícios de ouro por nível deixam de
existir; capacidade de materiais continua real. Preços, recompensas por vitória,
RNG e taxas de invocação não mudam. Prédio algum passa a produzir ouro.

Baseline: commit v080 `3a646d1`, JSONs arquivados em `../0.81.0/Baseline/` e
relatórios P21 em `v0.80.0/`. O simulador direcionado V081EconomyChecks aplica
o predicado antigo de capacidade a uma conta sombra e as transações atuais
à outra, com as mesmas definições de recompensas e data UTC injetada.

48 cenários: 16 seeds × andares 8/26/56, 28 dias cada (1.344 linhas diárias).
Hipóteses: três vitórias de replay por dia **assumidas**, metas diárias completas,
duas metas semanais por semana; materiais gastos antes de recolher direitos,
nenhuma compra em ouro. Não é um bot que demonstrou 28 dias de gameplay nem
uma medição do tempo humano. Injeção final de 4.500 ouro em depósito legado
é feita uma vez, para testar recuperação, **não** uma fonte diária/passiva.
Arcos/Códice são testados no domínio e não contabilizados nesse modelo mensal.

## Comparação medida

| Andar | Ouro v080 | Ouro v081 | Diferença | Gemas adicionais | Direitos pagos antes/depois |
| --- | ---: | ---: | ---: | ---: | ---: |
| 8 | 95.080 | 108.820 | 13.740 | 100 | 0 / 92 |
| 26 | 246.280 | 260.020 | 13.740 | 100 | 0 / 92 |
| 56 | 498.280 | 512.020 | 13.740 | 100 | 0 / 92 |

Todos os 16 seeds produziram esses totais por faixa: sorteio de meta muda,
mas as metas existentes têm recompensa equivalente. Não prometer variação
onde não existe. Dos 13.740 extras, 9.240 são direitos já existentes que eram
bloqueados por saldo, e 4.500 são o depósito injetado. Isso equivale a 330 ouro
e ~3,57 gemas/dia adicionais da Agenda sob essas hipóteses. Nenhum ouro nasce
ao melhorar uma construção. A coleta pode guardar saldo grande, não criar renda.

O aumento de direitos representa 36,96 invocações Comuns (250 ouro) e 0,2
Avançada (500 gemas) em 28 dias, sem incluir depósito legado. Quantidades
fracionárias são equivalentes de poder de compra, não pulls executados.
Não alteramos preços para voltar a impor indiretamente o teto removido.

Arquivos: `v0.81.0/uncapped-gold-days.csv`, `uncapped-gold-summary.csv`;
5.934 verificações direcionadas passaram. P21/P29 completo: PASS 57.552,
129,711578 segundos de execução das verificações (não de gameplay humano).
Hash de estado/trilha igual ao v080; os CSVs softlocks, time-to-floor,
gem-summary, gem-rhythm, transactions e resource-ledger são byte a byte iguais.
Nenhum alerta novo nesse modelo. A Agenda/Códice não são contabilizados pelo
modelo antigo P29; seu aumento real aparece no teste pareado acima, não deve
ser confundido com a curva P29 inalterada. Provas em `../0.81.0/TESTES.md`
e `result.json` desta versão, sem regravar goldens.

## Riscos conservados

Há fontes ilimitadas em replays e risco conhecido de ouro ao sair imediatamente
da diária. A conta sem heróis/recursos, recusa geral e gate de dez membros já
são riscos registrados do P21; esta revisão não afirma resolvê-los. Remover
armazenamento não muda a possibilidade anterior de saldo grande de missões.

O formato int32 permanece: transação além de 2.147.483.647 é recusada sem
consumir depósito/direito, nunca truncada/saturada silenciosamente. Materiais
ainda podem bloquear uma recompensa conjunta por seu próprio espaço, não por
ouro. FPS, sessão de uma hora e dispositivos não foram medidos aqui.
