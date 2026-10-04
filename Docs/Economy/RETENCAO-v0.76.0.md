# Agenda e gemas — consumo do P21, v0.76.0

## Fonte, não nova simulação

Tools/ProjectReturnBudget.ps1 lê gem-rhythm.csv v0.71.0 (curva v071) e
result.json P21 v0.75.1; não executa uma progressão paralela ou altera curvas.
Fonte P21: PASS 57.552 verificações; hash da trilha econômica publicada
E31DAD95B7103DCD2E1663730810E7684D93DC624CF5242DAFDEB0D60A0B2CE1.
Report/checks são da execução publicada, não contados como nova medição.
Projeção nova com hashes e premissas: Docs/0.76.0/economy-consumed.json e
Docs/Economy/Return-v0.76.0/20261004-162650/{projection,summary}.csv.

## Premissas explícitas

Sessão de 40 minutos ASSUMIDA no P21, três vitórias Torre, um contrato diário,
uma dungeon diária; semanal de coleta disponível a partir do andar 20.
Reserva de 10 gemas/dia no andar 8 e 15 nos demais. Avançada 500, Premium
1.000. Tempo humano, taxa de vitórias de jogador e retenção real não medidos.

28 visitas UTC consecutivas, espaço suficiente no estoque, todas as duas
metas diárias/semanais selecionadas concluídas e recolhidas, sequência completa.
Semana modelada nos dias 7/14/21/28 para orçamento, independentemente do dia
da semana de início real. Não se soma saldo inicial ou marco/evento único.
Ausência, derrota, metas não recolhidas ou armazém cheio não aumentam orçamento.

## Calibração

Meta: manter o alvo publicado de uma avançada em aproximadamente 7–8 dias
nesse ritmo, com motivo pequeno e claro para voltar; não dar um pull por login.

| Cenário P21 | Gemas brutas/28 dias antes | Acréscimo recorrente máximo | Aumento | Primeira avançada antes → depois |
| --- | ---: | ---: | ---: | --- |
| Andar 8 | 2.044 | 100 | 4,89% | 8 → 8 dias |
| Andar 26 | 2.576 | 100 | 3,88% | 7 → 7 dias |
| Andar 56 | 2.912 | 100 | 3,43% | 7 → 7 dias |

Agenda: 2 gemas/dia, 6/semana, 5 por sequência de sete visitas: 56+24+20=100.
Cada diária dá 80 ouro/4 materiais; semanal 250/12; login 60–150 ouro/2–5
materiais. Não alteramos recompensas ou preços existentes. Acréscimo recorrente
deve ficar abaixo de 10% dos cenários publicados: script falha se exceder.
Eventos/códice: 5 gemas no exemplo de arco e 10 no total dos cinco marcos,
uma única vez. Não projetados como renda repetível ou prometidos em 28 dias.

Com saldo líquido acumulado e arredondamento por 500, os pulls avançados
em 28 dias passam de 3→3 (andar 8), 4→4 (26) e 4→5 (56). O quinto pull no
último cenário é cruzamento de limiar com a sobra anterior, não uma promessa
de que login isolado produz um pull. Resultados detalhados no summary.csv.

O contrato agora é UTC nas contas migradas, não campaignDay manipulável com
Descansar. O relatório base já presume um contrato por dia; não se preserva
exploração anterior de contratos ilimitados por descanso.

## Limites

Esta soma aritmética consome a simulação P21, não simula milhares de novos
mundos, não demonstra tempo humano até o andar 100 nem quantos voltarão.
Não reexecutar a economia aqui para gerar números de marketing. Regressão
P21 pode ser rodada separadamente pela suíte existente. Telemetria opt-in
permite revisão futura pelo dono sem servidor. Avanço arbitrário do relógio
continua possível offline; não oferece moeda real/paga ou anti-cheat remoto.
