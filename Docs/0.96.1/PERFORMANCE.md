# Desempenho — escopo limitado

Dados de `hud-metrics.csv`, coletados no Editor headless durante o fixture
de 10/50 heróis (o limite atual desenha 48 residentes). A rodada terminou
depois com falha de layout. São chamadas individuais, não médias estabilizadas.

| Operação | Heróis no fixture | ms/chamada |
| --- | ---: | ---: |
| Atualizar HUD | 10 | 0,1372 |
| Abrir Base | 50 | 13,6952 |
| Atualizar HUD | 50 | 0,2039 |
| Selecionar construção | 50 | 1,1822 |

`managed_bytes` usa GC.GetTotalMemory(false), não memória exclusiva do HUD.
Objetos incluem GameObjects encontrados pelo Editor, não só residentes.
Na amostra de 50: 15.591 objetos, três câmeras e quatro RenderTextures.
Dispositivo gráfico nulo não certifica uso real desses recursos no player.
Não existe baseline controlada equivalente nesta revisão: nenhum percentual
de ganho de FPS, draw calls ou área do HUD é afirmado.

## Política implementada

| Perfil | Aresta PC | Pixels PC | Aresta mobile | Pixels mobile |
| --- | ---: | ---: | ---: | ---: |
| Baixo | 1.280 | 921.600 | 960 | 518.400 |
| Médio | 1.920 | 2.073.600 | 1.280 | 921.600 |
| Alto | 2.560 | 3.686.400 | 1.600 | 1.440.000 |

Teto adicional da GPU; sem ampliar o viewport; aspecto preservado.
ARGB32, depth24, sem mipmaps. URP mantém suas escalas 0,7/0,85/1 existentes.
Polling de dimensões a cada 0,5 s; não recria RT se o tamanho efetivo não muda.
Pool de até 12 rótulos; nomes de construção em cache por id/nível/idioma.
Um retrato 128×128 em memória; sem câmera/RT persistente por widget.

Verificação leve final: zero bytes CLR para 10.000 chamadas do método puro
de orçamento. Essa medição não inclui Canvas, labels, fotografia ou gameplay.

## Não medido / não certificado

CPU/GPU por quadro, frame timing, draw calls, SetPass, GC/frame do jogo,
memória nativa/GPU, FPS, temperatura, sessão longa e execução Windows/mobile.
Maior RT pode custar mais GPU que os 1024×640 antigos: os tetos não substituem
medição em hardware-alvo. Não prometer 60 FPS nesta entrega.
