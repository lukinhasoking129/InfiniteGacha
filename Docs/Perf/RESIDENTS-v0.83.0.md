# P03 — custo local dos residentes v0.83.0

## Medição leve, NÃO certificação do jogo

Host: Intel Core i5-10310U, Windows; .NET/PowerShell usando **UnityEngine real**.
Última execução em `../0.83.0/lightweight-result.json`, com hashes das fontes,
UTC, memória e CPU. CSV preservado em `../0.83.0/LightChecks/<data>/perf.csv`.

| Recorte de 50 agentes | Mediana | P95 |
|---|---:|---:|
| Checagem matemática antiga de próximo passo (0,62), sem Transform | 0,07594 ms | não reportado |
| Snapshot + controlador local atual, sem callback de terreno | 0,47141 ms | 0,62870 ms |

São 100 amostras de aquecimento e 300 válidas, dez iterações/amostra. Gate local:
P95 < 1 ms e zero bytes no laço aquecido. **Há custo matemático adicional** de
antecipação/reservas, aproximadamente 0,395 ms na mediana deste recorte.
O snapshot evita buscar Transform repetidamente em todas as comparações, mas
a diferença líquida no jogo completo só pode ser determinada pelo profiler real.

Alocações: GC.GetAllocatedBytesForCurrentThread em 1.000 iterações aquecidas =
0 bytes. Inclui Begin/Set/TryStep, não BFS, criação de modelo, callback de terreno,
animação, UI, áudio ou outras threads. Buffers crescem apenas por população;
em 50 agentes cabem na capacidade inicial 64. Delegado de terreno é cacheado.
Footprints/células de terreno são cacheados por revisão da base; não invocam
o iterator `OccupiesCell` nem lambdas capturantes `Find` para cada amostra do
corpo. Construir/mover/girar/expandir invalida a revisão. Equivalência do cache
em quatro rotações/três níveis de seção tem teste Unity preparado, ainda pendente.

Complexidade: O(N²), até cinco candidatos de deslocamento + antecipação; limite
teórico 6×N×(N−1) comparações (14.700 a N=50). Pico observado no lote funcional:
3.582. Não cria GameObjects, materiais, meshes ou draw calls novos para evitação.
População renderizada normal de 12 e stress de 48 preservadas; não aumentadas
para fabricar um benchmark favorável. Multidões de combate não usam este código.

## Pendente por escolha de validação parcial

P03 no Editor/player, callback de terreno/buildings, CPU/GPU total, GC/frame,
draw calls, SetPass, FPS/1080p e celulares. Sem prova de ausência de regressão
do orçamento global. Metas em BUDGET.md permanecem inalteradas e não certificadas.
Após liberar memória, executar o recorte Nexus com os mesmos heróis/equipamentos,
layout e qualidade antes/depois, além da sequência visual dedicada da v083.

Android/iOS [não validado em dispositivo]. Não extrapolar este microbenchmark
para GTX 1060, telefones ou 60 FPS do jogo completo.
