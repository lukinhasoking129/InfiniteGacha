# Desempenho e limites da medição

## O que o contador realmente mede

`ui-metrics.csv` é produzido por V093 PlayMode em cena isolada no Editor.
`elapsed_ms` mede a chamada síncrona, não um quadro completo. A renderização,
GPU, carregamento assíncrono e destruição adiada não entram integralmente nesse
tempo. Não é um benchmark de FPS do executável nem do hardware mínimo.

- `managed_memory_bytes`: `GC.GetTotalMemory(false)` do processo/cena do Editor,
  não alocação da operação, memória total nativa ou pico de RAM do player.
- `objects`: GameObjects carregados via `Resources.FindObjectsOfTypeAll`,
  inclusive inativos/objetos do Editor, não somente elementos visíveis.
- `cameras`: câmeras ativas/enabled ou ainda aguardando destruição após a chamada;
  não equivale a quantas câmeras renderizam simultaneamente o resumo.
- `render_textures`: objetos carregados, inclusive RTs já liberadas mas cuja
  destruição Unity ainda é adiada; não equivale a RTs ativas por célula.
- GC por operação/quadro, draw calls, SetPass e GPU: **não medidos neste runner**.

O resumo heroico frio captura retratos novos sequencialmente pelo serviço
persistente. Portanto um snapshot imediato pode listar mais câmeras/RTs antes
do fim do quadro. O teste verifica separadamente que nenhum dos dez resultados
começa no modo 3D e que virar outra carta mantém no máximo um verso ativo.

## Estabilidade já testada

V093 abre/fecha a cerimônia de heróis vinte vezes e a de equipamentos vinte
vezes, deixando o Unity concluir a destruição entre iterações. O número final
de câmeras/RTs deve ser menor ou igual ao inicial; a comparação falha o teste
se houver crescimento. Isso não prova ausência de qualquer vazamento nativo,
de assinaturas ou de crescimento em sessões de uma hora.

Ícones usam o atlas compartilhado existente; a seleção não instancia herói 3D.
Resumo x10 mantém dez células 2D e previews sob demanda. O hub é criado uma vez;
saldo/seleção atualizam os controles existentes, não toda a tela. Histórico e
diálogos são montados ao abrir, limitados pela retenção original de 100 registros.

## Antes/depois

Não existe baseline controlado de tempo/alocação para o seletor anterior nesta
tarefa. A fixture gráfica inicial produziu imagens e parou numa expectativa de
roll antiga; não media as mesmas chamadas. **Nenhum percentual de melhoria é
afirmado.** As capturas comparativas demonstram organização, não desempenho.

Os valores finais e escopo encontram-se no CSV; resultados headless/gráficos
intermediários diferem por cache e disponibilidade de GPU. O último runner
gráfico substitui esse CSV e deve ser a referência da entrega. Uma amostra por
operação não representa percentil ou média de várias sessões.

Última execução gráfica V093, chamada síncrona no Editor:

| Operação | ms |
| --- | ---: |
| Abrir seleção | 10,3426 |
| Alternar para equipamento | 2,0498 |
| Abrir histórico | 3,9293 |
| Abrir apresentação | 5,9948 |
| Resumo heroico x10 frio | 270,9051 |
| Abrir ficha heroica | 56,0719 |
| Resumo de itens x10 | 55,1712 |
| Abrir ficha de item | 4,7841 |

O custo frio do resumo heroico é elevado e inclui as capturas sequenciais de
retratos novos; não é apresentado como meta de 60 FPS cumprida. Cache/geração
assíncrona de retratos precisam de medição no player antes de otimização futura.
Memória gerenciada variou ao longo da sessão; contadores sem coleta forçada
não demonstram ausência de vazamento nem GC zero. Somente a estabilidade final
de câmeras/RTs e a exclusividade de um verso 3D foram afirmadas pelo teste.

## Guardas e certificação

Unity roda com dois workers e prioridade reduzida. Mantidos: 80% de memória
comprometida, reserva de 4096 MiB, máximo de 5120 MiB privados para Unity e
10 GiB livres no disco antes de iniciar cada job. Medidas reais do host constam
em `HostChecks/*/host.csv` e no relatório consolidado.

Consolidação final: 903 amostras do host; máximo comprometido 75%, mínimo
disponível 4.954 MiB, máximo privado Unity 3.426 MiB. Esses números comprovam
respeito aos guardas da execução, não o orçamento de memória do jogo mobile.

Windows no hardware mínimo: não certificado. Android/iOS: **[não validado em
dispositivo]**. Capturas de proporção no Windows não medem térmica, consumo,
memória do aparelho ou toque/safe area real. Nenhuma mudança de orçamento P03
é justificada com estes dados. Próxima validação: executar o mesmo protocolo
de operações no player, comparar versões sob cache igual e medir GC/CPU/GPU.
