# Comparação de desempenho v0.63.0 — em andamento

Linha de base: executável Windows v0.62.0, `Tools/BenchmarkP21.ps1 -Quick`,
1920×1080, modo janela/offscreen, mesmo host Intel UHD Graphics, 30/09/2026.
Saída bruta imutável em `Docs/Perf/V063-baseline-v062-quick/`.

| Cenário | Mediana (ms) | P95 (ms) | Draw calls médios | SetPass médios |
| --- | ---: | ---: | ---: | ---: |
| Nexus, 48 heróis | 139,77 | 260,10 | 1459,60 | 1406,88 |
| Combate 10×30 | 121,93 | 174,04 | 1659,38 | 326,55 |
| Andar 10, multidão abstrata | 115,07 | 165,32 | 513,13 | 225,19 |
| Nexus após missões | 141,85 | 174,93 | 1465,26 | 1412,83 |
| Invocação x10/cartas | 9,87 | 11,96 | 29,30 | 12,33 |

`GpuMs=-1`: contador indisponível, **não** zero. O runner não mede FPS
percebido em monitor, temperatura nem hardware-alvo GTX 1060/RX 580 ou
celulares. Os tempos altos já existiam na v0.62.0; não atribuí-los à arte
v0.63.0. Ainda falta medir build candidato no mesmo host/runner, sem processos
concorrentes, e avaliar mediana/P95, draw calls, SetPass, memória e visual.
Certificação das metas P03 permanece pendente.

## Candidato e repetição

O build Windows v0.63.0 executou o mesmo runner `-Quick` duas vezes, sem
processos Unity/Blender concorrentes. Também repetimos a v0.62.0 no host para
estimar a variação temporal. Medianas em ms (menor é melhor):

| Cenário | Base inicial | Candidato 1 | Candidato 2 | Base repetida |
| --- | ---: | ---: | ---: | ---: |
| Nexus, 48 heróis | 139,77 | 193,02 | 161,08 | 263,28 |
| Combate 10×30 | 121,93 | 152,16 | 141,36 | 156,87 |
| Andar 10 abstrato | 115,07 | 149,02 | 128,81 | 117,22 |
| Nexus após missões | 141,85 | 150,75 | 162,52 | 158,28 |
| Invocação x10 | 9,87 | 10,88 | 10,62 | 11,75 |

Os CSVs/PNGs/JSONs brutos imutáveis estão em `Docs/Perf/V063-candidate-quick/`,
`V063-candidate-repeat-quick/` e `V063-baseline-repeat-quick/`. Draw calls e
SetPass no combate comum variaram menos de 1% entre a base inicial e o
candidato; objetos após o combate foram 8.430 na base inicial e 8.443 na
segunda medição candidata. O GPU timer retornou `-1` (indisponível). GC
captura só a thread principal e não certifica ausência de alocações em outras
threads. O próprio build v0.62.0 oscilou de 139,77 para 263,28 ms no Nexus,
logo os tempos **não demonstram ausência de regressão nem regressão
atribuível exclusivamente ao kit**. O andar 10 foi consistentemente mais
lento no candidato; precisa de perfil CPU/GPU em hardware P03 antes de aceite.
Nenhuma das medições neste Intel UHD atinge 60 FPS no fluxo normal.
