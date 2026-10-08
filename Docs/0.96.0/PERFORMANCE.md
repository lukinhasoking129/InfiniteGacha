# Desempenho — escopo e limites

## Medições disponíveis

`hud-metrics.csv` registra duração de chamadas de apresentação no Editor,
memória managed total e contagem global de objetos/câmeras/RenderTextures.
O fixture usa 10 e 50 heróis; a flag de stress mantém o limite oficial de 48
residentes. A campanha pessoal e a capacidade real de dormitórios não foram
alteradas para produzir a amostra.

Rodada headless aprovada de 08/10/2026, job `20261008-091101`:

| Operação | Heróis na amostra | Duração da chamada |
|---|---:|---:|
| Atualizar HUD | 10 | 0,1210 ms |
| Abrir Base | 50 | 12,7218 ms |
| Atualizar HUD | 50 | 0,1438 ms |
| Selecionar construção | 50 | 1,1616 ms |

São chamadas individuais, sem média/percentil e sem renderização; **não são
tempo de frame, FPS, CPU total do Nexus ou benchmark certificado**. Na rodada
headless, as contagens globais chegaram a 15.585 GameObjects, 3 câmeras e 4
RenderTextures. Essas contagens incluem toda a aplicação/Editor e os recursos
preexistentes; não são objetos criados exclusivamente pelo HUD. A checagem
do HUD exige zero câmeras próprias e CanvasRenderer em todos os seus gráficos.
Memória managed total: 591.396.864 bytes no refresh de dez e 606.601.216 bytes
na seleção com 50. Não é memória incremental exclusiva do HUD.

O ajuste de altura faz layout local durante a seleção. A chamada isolada mais
antiga era menor, mas as condições/rodadas não formam baseline controlada;
não se afirma ausência de regressão de frame nem um percentual de melhoria.

O CSV é regravado pela última rodada de QA; números acima identificam a rodada
headless, não devem ser confundidos com os valores posteriores com gráficos.

`hud-coverage.csv` usa união amostrada dos retângulos dos widgets visíveis
em 192×108 pontos. Mede o HUD normal novo, não arte/cena ou custo GPU. A leitura
correta usa as últimas sete linhas, uma por resolução, da rodada gráfica final.
Não certifica visibilidade de cada prédio nem legibilidade em aparelho.
Na rodada gráfica anterior, o HUD normal ocupou 14,83% em 1920×1080,
deixando 85,17% fora dos retângulos de widgets. Entre as sete resoluções,
essa área livre ficou em 81,59–85,90%. Não é redução percentual contra Before.

## O que não foi medido/certificado

- Baseline quantitativa comparável do HUD anterior. As capturas Before têm
  limitações de escala e contagem de residente documentadas no diagnóstico.
- CPU/GPU por quadro, FrameTimingManager, draw calls/SetPass comparativos.
- GC/frame ou alocações atribuídas exclusivamente ao HUD.
- Scroll/atividade simultânea em uma sessão longa do executável.
- GTX 1060/RX 580, Android/iPhone/iPad reais, consumo térmico ou memória em aparelho.
- Meta de 60 FPS: **não certificada por este relatório**.
- A última rodada gráfica/build foi interrompida pelo guarda durante o FTUE.
  Métricas atuais são do teste headless leve; não do executável atualizado.

## Estratégia implementada

Widgets persistentes; atualização por eventos, alterações de estado ou relógio
de apresentação de um segundo. Nenhuma varredura periódica de estilo. Layout
local reaplicado em mudança de resolução/fonte/entrada; contador visual não
executa treino, pesquisa ou farm. Previews de ficha continuam sob demanda pelo
serviço existente. O renderer e o culling de residentes não foram substituídos.

Limites do host permanecem: 80% de memória comprometida, 4 GiB livres e 5 GiB de
memória privada da Unity. Logs e amostras de cada processo em HostChecks.
