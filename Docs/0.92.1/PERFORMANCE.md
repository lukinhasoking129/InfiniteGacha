# Desempenho — escopo da medição

Fixture isolada de 10, 50, 200 e 500 equipamentos, mais o catálogo de materiais.
O teste não amplia a capacidade real nem grava o save pessoal. As operações
medidas são abertura/refresh da coleção, despacho de scroll, filtro e troca
de aba. Cada tamanho tem 20 despachos de scroll; as outras operações têm uma
amostra por execução. Não interpretar uma amostra como percentil ou SLA.

Fontes: `ui-benchmark.csv`, `query-benchmark.csv` e o consolidado gerado por
`Tools/SummarizeItemInventoryPolish.ps1` em `performance-summary.csv`.
Os tempos são chamadas síncronas no Editor, não frames completos, latência
de uma interação humana nem desempenho do executável.

## Amostra final (07/10/2026)

| N da fixture | Abrir/refresh (ms) | Filtro (ms) | Ir a Materiais (ms) | Voltar a Equipamentos (ms) |
| --- | ---: | ---: | ---: | ---: |
| 10 | 17,73 | 7,92 | 12,02 | 9,86 |
| 50 | 10,57 | 6,76 | 14,76 | 8,81 |
| 200 | 11,23 | 6,79 | 14,77 | 11,12 |
| 500 | 14,25 | 8,20 | 11,96 | 12,15 |

Uma amostra por operação/tamanho; arredondamento de duas casas. Não são p95,
FPS ou garantia de tempo. N é o estoque livre gerado na fixture; a projeção
também inclui os mesmos itens de heróis/bolsa/consumível necessários à cobertura,
portanto não afirma que o resultado total contém exatamente N células.
CSV original conserva precisão e 20 despachos de scroll por tamanho.
Máximo observado de 40 células ativas e 40 em pool nesta rodada.

## Limites e preservação

- Teste exige menos de 70 células ativas e menos de 100 em pool nos estoques
  de teste. O pool depende da viewport, não de instanciar 500 células.
- Cada ilustração é um quad do uGUI, com dois atlas compartilhados. Nenhuma
  câmera, RenderTexture ou modelo 3D por célula; ver checks nativos.
- Importação nativa registrou RGBA32 1374×1145 e 1254×1254 sem mipmaps:
  aproximadamente 12 MiB de texels, calculados por largura × altura × 4.
  Não inclui overhead/driver e não é medição de RAM/GPU em aparelho.
- Alocação por operação **não medida**: a API Mono retornou zero até para a
  sonda que cria 64 KiB. CSV usa `-1`, não uma alegação de zero alocações.
- Memória total registrada é heap gerenciado do processo Editor durante a
  fixture, não consumo de RAM isolado do inventário nem orçamento mobile.
- Não existe baseline controlado da versão anterior com as mesmas condições.
  A imagem do dono é comparação visual, não prova de melhoria percentual.
- FPS, GPU, draw calls, GC por frame, soak e hardware-alvo **não certificados**
  nesta tarefa. Build Windows compilado não equivale a benchmark do player.
- Proporções de Android/iPhone/iPad no Windows não certificam aparelhos;
  Android/iOS permanecem [não validado em dispositivo].

Os guardas do host continuam em 80% comprometido, 4 GiB livres, 5 GiB privados
do Unity e dois workers. Valores amostrados ficam no `host.csv` de cada método
e no consolidado `regression-final.json`; não são medições de temperatura.
