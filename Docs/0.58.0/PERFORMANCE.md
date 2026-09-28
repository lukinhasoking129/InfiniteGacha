# Teste rápido do executável v0.58.0

Runner: `Tools/MeasureGameplay.ps1 -Version 0.58.0 -Quick`.
Relatórios/capturas: `Measurements-20260928-152820-861/`.
Executável Windows Release completo, qualidade Média, Intel i5-10310U e
Intel UHD Graphics, resolução solicitada 1920×1080.

O runner mede renderização **offscreen** do mundo e composição da UI em
1920×1080; os RenderTextures internos existentes permanecem 1024×640.
Não é medição de FPS apresentado/vsync. Fixture de stress estende vida e
objetivo; não representa balanceamento. O andar 10 usa exércitos abstratos,
não 3.740 GameObjects. Todos os cenários terminaram e capturaram imagem.

| Cenário | Mediana/quadro | p95 | Draws médios | SetPass médios |
| --- | ---: | ---: | ---: | ---: |
| Nexus 12 residentes | 47,10 ms | 71,90 ms | 676,82 | 659,62 |
| Combate 2 × 4 | 38,98 ms | 48,21 ms | 393,86 | 177,96 |
| Combate 10 × 20, ciclo 1 | 61,73 ms | 96,08 ms | 1.242,85 | 328,95 |
| Combate 10 × 20, ciclo 2 | 59,60 ms | 88,30 ms | 1.247,64 | 325,24 |
| Nexus após missões | 46,55 ms | 84,58 ms | 635,48 | 620,08 |
| Dez cartas de invocação | 11,29 ms | 22,67 ms | 31,04 | 14,09 |

GPU/frame indisponível (`-1`). O contador de GC do player foi
`GC.GetAllocatedBytesForCurrentThread/main-thread-only` e registrou zero;
isso **não** prova zero alocação em todas as threads. No Editor o contador de
todas as threads registrou alocações, conforme `Editor-optimized.json`.

Não se certificam 60 FPS no hardware mínimo, temperatura, aparelhos móveis,
vazamento em sessão longa ou desempenho específico do encontro de quinze
heróis no andar 20. Não houve comparação de otimização antes/depois nesta
tarefa. As metas de desempenho permanecem uma pendência de produção.
