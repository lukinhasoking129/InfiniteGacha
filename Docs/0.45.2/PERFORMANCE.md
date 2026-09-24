# Desempenho v0.45.2 — resultado medido, não certificação de lançamento

## Conclusão

Menos materiais, menos trabalho de submissão gráfica e menos coletas de memória
no combate. **Não houve ganho consistente de tempo por quadro em todos os
cenários. A meta de 60 FPS permanece não demonstrada.** Não declarar esta etapa
como otimização final ou como aprovação do hardware mínimo.

## Executável Windows

Medição em 24/09/2026, Intel Core i5-10310U / Intel UHD, qualidade Medium.
Referência e candidata são a mesma build v0.45.2; a referência desabilita os
caminhos principais de otimização com uma opção exclusiva de validação.
Não é o executável histórico da v0.45.1. Nenhum save real é carregado ou salvo
pelo benchmark. Seed e câmera inicial fixas; três missões e dois ciclos grandes.

Renderização **offscreen explícita**: mundo nos RenderTextures de 1024×640 já
existentes e interface composta em 1920×1080. Não mede apresentação de janela,
latência, vsync ou GPU em 1080p nativo. Aproximadamente cinco minutos por modo,
incluindo preparação e retornos; 275 segundos de amostragem por modo.

### Tempo por quadro

Menor é melhor. P95 é o tempo abaixo do qual ficaram 95% dos quadros.

| Cenário | Mediana referência → otimizada | P95 referência → otimizada |
|---|---:|---:|
| Nexus, 12 residentes | 24,64 → 26,67 ms | 34,35 → 40,38 ms |
| Combate, 2 × 4 | 31,58 → 32,43 ms | 44,14 → 45,41 ms |
| Combate, 10 × 20, ciclo 1 | 44,21 → 45,05 ms | 60,73 → 68,46 ms |
| Combate, 10 × 20, ciclo 2 | 45,62 → 42,57 ms | 65,47 → 64,73 ms |
| Nexus após três missões | 24,97 → 20,08 ms | 36,90 → 28,41 ms |

Há regressão observada nos três primeiros cenários e melhora nos dois últimos.
Uma passagem por modo, sem isolamento térmico da máquina, não permite atribuir
pequenas diferenças a uma única alteração. As animações, os enquadramentos de
acompanhamento e o instante das trocas não são sincronizados por tick; a carga
e a duração são equivalentes, mas as imagens não são pixel a pixel equivalentes.
Não selecionar somente a melhor linha como um suposto ganho global.

### Trabalho gráfico e memória

Draws e SetPass são médias dos contadores nativos durante a amostragem; incluem
o trabalho de composição do ensaio. Materiais são instâncias carregadas globalmente,
e objetos são Transforms ativos, não somente os visíveis na câmera.

| Cenário | Draws ref. → opt. | SetPass ref. → opt. | Materiais ref. → opt. | Objetos ao final ref. → opt. |
|---|---:|---:|---:|---:|
| Nexus inicial | 749,8 → 748,4 | 534,3 → 533,2 | 287 → 287 | 1387 → 1387 |
| Combate 2 × 4 | 801,7 → 772,5 | 360,7 → 276,9 | 517 → 404 | 2129 → 2106 |
| Combate 10 × 20, ciclo 1 | 2920,6 → 2567,9 | 931,6 → 787,5 | 885 → 676 | 3986 → 3963 |
| Combate 10 × 20, ciclo 2 | 3032,8 → 2975,6 | 949,2 → 816,7 | 885 → 676 | 3985 → 3965 |
| Nexus final | 708,6 → 617,6 | 520,7 → 478,7 | 288 → 288 | 1387 → 1387 |

- Materiais nos dois combates grandes: **−23,6%**. Redução de objetos é pequena:
  o cenário foi agrupado, mas inimigos e módulos internos ainda são numerosos.
- Contagem de coletas GC (geração 0, sem somar gerações equivalentes do Mono):
  10→9, 16→11, 62→36, 56→35 e 3→4, respectivamente. Isto não mede bytes alocados.
- Vinte atualizações idênticas da base: referência reconstruiu 20 vezes;
  otimizada, zero vezes. Alterações de nível/posição/rotação invalidaram o cache
  nos 12 casos adicionais testados no Editor.
- Materiais do combate grande permaneceram em 676 nos dois ciclos otimizados.
  Depois do retorno: 288 materiais e 1387 objetos, contra 287 e 1387 no início.
- Memória alocada informada pela Unity na otimizada: 89.157.058 bytes após o
  Nexus inicial e 94.559.817 após o retorno final. Houve crescimento de cerca
  de 5,2 MiB; isso **não** comprova ausência de vazamento. Inclui recursos e
  caches carregados pelas missões. Não é a RAM total do processo/driver.
- CPU médio e percentis adicionais estão nos JSONs. O contador GPU não ficou
  disponível: **não medido**, e não zero. Bytes de GC/quadro também ficaram
  indisponíveis no player release; são medidos separadamente no Editor.

## Alocações no Editor (ensaio separado)

O contador de bytes alocados ficou disponível no Editor. Este par usa os mesmos
scripts e a opção rápida: 12 segundos por combate, Game View 640×480 e composição
offscreen 1920×1080. Inclui custos do Editor; não extrapolar os números para a
build. Os arquivos estão em `Editor-GC/Editor-reference.json` e
`Editor-GC/Editor-optimized.json`.

| Cenário | Alocação média referência → otimizada | Variação |
|---|---:|---:|
| Nexus inicial | 51,48 → 49,37 KiB/quadro | −4,1% |
| Combate 2 × 4 | 75,77 → 50,78 KiB/quadro | −33,0% |
| Combate 10 × 20, ciclo 1 | 106,14 → 100,85 KiB/quadro | −5,0% |
| Combate 10 × 20, ciclo 2 | 117,30 → 90,33 KiB/quadro | −23,0% |
| Nexus final | 48,79 → 51,09 KiB/quadro | +4,7% |

Os picos ainda chegaram a aproximadamente 793 KiB/quadro no combate grande
otimizado. **A redução é parcial, não zero-allocation.** Ambos os perfis
concluíram três retornos sem erro; contadores e percentis completos estão nos JSONs.

## Evidências e inspeção

- [Referência Windows](Rendered-Final/Windows-player-reference.json)
- [Otimizada Windows](Rendered-Final/Windows-player-optimized.json)
- [Galeria de capturas reais](REVIEW.html)
- [Testes de regressão e migração](TESTES.md)

Capturas verificadas: base com 12 residentes, combate menor e maior e retorno
ao Nexus. Geometria, textura do chão, personagens e interface estão presentes.
Os painéis e as barras sobrepostas no estresse ainda não têm acabamento de
lançamento; esta etapa não é uma nova direção de arte nem um revamp do HUD.
A espessura do contorno pode variar ligeiramente nas malhas combinadas, pois
o shader existente expande o contorno no espaço do objeto.

As capturas pretas do primeiro ensaio, na raiz desta pasta, são inválidas.
`Rendered-AB` também não é um par completo: contém a referência anterior à
correção do shader da fixture. Apenas `Rendered-Final` sustenta a tabela acima.

## Reprodução

1. Use a build Windows v0.45.2 em `Builds/InfiniteGacha-v0.45.2-Windows`.
2. Rode `Tools/MeasureGameplay.ps1 -Reference -Output <pasta-nova>`.
3. Na mesma máquina e condições, rode sem `-Reference`, com a mesma pasta.
4. Confirme `V0452_PERFORMANCE_PASS`, imagens não vazias e ambos os JSONs.
5. Compare cada cenário; não misture o Editor com o player nem relatório de
   captura preta com medição gráfica. O runner usa flags que isolam o save.

## Próxima fronteira, sem alterar a arte protegida nesta entrega

Reduzir renderers/peças dos inimigos e módulos inativos dos personagens,
reavaliar o custo do HUD e medir CPU/GPU na máquina-alvo. Pedido específico
ao responsável gráfico em `../Requests/v0452-character-performance.md`.
Ainda pendem sessões de horas, mais repetições A/B, hardware GTX 1060/RX 580,
Android físico e cobertura visual de 720p/4K/21:9. A meta de 45 FPS em combate
grande também não foi demonstrada nesta máquina.
