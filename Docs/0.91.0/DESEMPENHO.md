# v0.91.0 — desempenho parcial, sem números de player

Medição Unity sem GPU de **100 consultas** por amostra, após 10 aquecimentos.
Fixtures isoladas não alteram capacidade real nem o save pessoal. Legado usa
HeroRosterProjection (sortMode 2), novo usa HeroRosterQuery (nome/grupo),
ambos sem filtro e com as mesmas equipes. Comparadores de nome diferem:
cultura/caixa no legado, ordinal sem acentos no novo. Não é benchmark de render.

| Heróis | Legado / 100 consultas (ms) | Novo / 100 consultas (ms) |
| --- | ---: | ---: |
| 10 | 2,5955 | 1,6546 |
| 50 | 17,5697 | 6,4227 |
| 200 | 151,8102 | 34,3171 |
| 500 | 508,8361 | 90,6111 |

Fonte bruto: query-benchmark.csv, execução intermediária de domínio.
O CSV registrou `allocated_bytes=0`, mas o contador não tinha prova de
funcionamento. **Não interpretar como zero alocação**: query/UI produzem
strings e listas. A versão final do teste calibra o contador com 4 KiB e escreve
`unavailable` quando não funciona; esse teste ainda não foi reexecutado.
CSV original preservado sem editar os resultados históricos.

## Estrutura de custo implementada, ainda sem medição de UI

- Pool de cards e headers intersectando viewport com margem de 64 unidades.
- Reflow somente quando tamanho/layout/dados mudam; scroll só rebinda o pool.
- Filtros/preferências regeneram projeção, não 500 GameObjects.
- Nenhum modelo/câmera/RenderTexture persistente por card. Uma prévia 3D do
  selecionado; captura PNG ausente no máximo uma por quadro, pelo serviço atual.
- Tema na criação, sem instalar observers/polimento periódico na coleção.
- Ordenação desempata por ID, preservando estabilidade independente de RNG.

Não medidos: abertura real, scroll, filtragem visual, GC/frame, memória/GPU,
draws/SetPass, player Windows, bateria/temperatura e dispositivos móveis.
O runner PlayMode prepara tempos de refresh e contagem de pool para 10/50/
200/500, mas não os converte em FPS nem certifica o executável.

Risco mantido: HeroCardPortraitService possui cache estático de PNGs sem
eviction. Carregamento é sob demanda, mas percorrer 500 pode acumular texturas.
Medir antes de prometer orçamento móvel e antes de alterar um serviço usado
também por invocação/ficha. Ausência de regressão P03 **não certificada**.
