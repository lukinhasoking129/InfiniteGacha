# Validação — v0.75.1

04/10/2026. Segurança: `checkpoint-pre-v0751-research-panel` (9c02142).

## Reprodução e alvo

- Baseline 505 aprovado antes de alterar código de produção.
- PlayMode pré-correção FAIL 6 na primeira alocação: painel inativo,
  saldo 290, 1 ponto, 32% de bônus acumulado e 1 seleção de construção.
- PlayMode corrigido sem GPU PASS 429.
- PlayMode gráfico PASS 511: 45 compras (cinco por cada uma das três
  trilhas, em cada uma das três instalações), 9 falhas sem saldo, três
  viradas de nível, refinamento individual e fechamento explícito.
- OnDisable/IDs verificam que a aba nunca é escondida/reaberta ou recriada;
  zero eventos de seleção do mundo por compra. Saldo, CurrencyManager,
  pontos, fração de eficiência, texto da trilha, RNG e seleção conferidos.
- Capturas reais Allocation-1/2/3, 1536×864, mesma sessão/aba. Galeria REVIEW.html.
  Raycasts reais do EventSystem e callbacks alternados de mouse/toque
  simulado no Windows. Não certifica aparelho nem layouts de outras telas.

As tentativas intermediárias ficaram registradas nos HostChecks:
fixture inicial do estudo não marcava a habilidade como ativa/mágica;
dois cliques gráficos no mesmo frame da seleção precediam o layout.
Corrigidos somente dados/espera do runner, sem relaxar asserts ou mexer
em raycasts da produção. O FAIL pré-correção é preservado na REPRODUCAO.

## Regressão, save, build e host

**49 métodos distintos aprovados**: 48 headless da suíte completa e o
PlayMode gráfico específico. As 50 execuções do runner headless incluem
duas repetições, não contadas como métodos novos. Evidência: suite-summary.csv,
research-suite/guarded-suite JSON e HostChecks/<timestamp>/result.json.

Baseline GachaDomainChecks: 505. P21: PASS 57.552, 112,98 s de execução
medida neste host; não é tempo humano de campanha. deterministicHash igual:
`E31DAD95B7103DCD2E1663730810E7684D93DC624CF5242DAFDEB0D60A0B2CE1`.
sourceHash medido: `7D88C7AE26809F4042BD2BBF79381A9E41AA22010120A83C5D4D47ECC8BDBFA9`.
CSVs atuais em ../Economy/v0.75.1, sem substituir evidência v0.75.0.

P02: cinco andares/replays passaram, SHA256 da baseline permaneceu
`27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11`.
Nenhum golden foi regravado; nenhum script de regras de pesquisa/simulação/save
foi alterado. Saves legados foram inspecionados em clones nos testes existentes.

Todos os
jobs são sequenciais, BelowNormal, dois workers e proteção de memória:
reserva de 4.096 MB, compromisso até 80%, Unity privado até 5.120 MB.
Timeout 600 s. Captura é uma exceção específica do pedido atual; nenhuma
suíte gráfica geral, teste térmico ou aplicativo do dono foi encerrado.
No teste gráfico aprovado, memória privada Unity amostrada máxima 2.123 MB,
compromisso máximo 63%, RAM disponível mínima 8.555 MB. São métricas do
watchdog, não FPS, GC/frame, temperatura ou certificado de desempenho.

Save/backup pessoais apenas lidos, SHA256 **inicial e final** de ambos:
`7443D31D2573807AD41D728D2609CF9B3F68581936EB83BD6C0A6427F83EF647`.
Formato continua 46. Não há migração nova, recalibração ou alteração nas
regras de pesquisa/combate/replay. Os testes antigos inspecionam clones.

Android/iOS [não validado em dispositivo]; nenhuma dependência nova.
Capturas não certificam FPS, estabilidade de uma hora ou arte de lançamento.

## Build Windows

BuildWindowsBatch com renderer habilitado e watchdog: **Succeeded, 0 erros,
0 avisos**, gate estrito aprovado. 307.065.031 bytes; duração Unity 80,10 s.
`Builds/InfiniteGacha-v0.75.1-Windows/InfiniteGacha.exe`.
Evidência: build-result.txt e HostChecks/20261004-105644-InfiniteGachaBuild-BuildWindowsBatch.
Sem suprimir aviso ou editar shader: nesta execução o renderer estava
disponível para os probes, ao contrário do build headless anterior.
Não foi executado benchmark/soak novo do player; não certifica 60 FPS.
