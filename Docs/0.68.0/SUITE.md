# Execuções v0.68.0

## Aprovadas (escopo limitado)

`lightweight-results.json`: 53 verificações da projeção e chave de foto,
7 funções, 8 raças, 31 chaves por idioma. Usa o código de produção com
DTOs mínimos, não o runtime nativo Unity. Não certifica GameSaveService,
captura de pixels, prefabs, shader, UI ou regras de simulação.

`ManagedCompile/20261001-140555/result.json`: runtime e Editor compilados
por Roslyn 2022.3, exit 0, 4,35 s e 2,75 s. Logs de saída vazios (nenhum
diagnóstico). Referências/analyzers do projeto reaproveitados do Bee;
fontes de Scripts/Editor atuais, incluindo novos arquivos. Saída isolada
em Temp; não executou IL2CPP, Unity tests nem BuildPipeline.

Recompilação final após acrescentar o teste de migração em disco isolado:
`ManagedCompile/20261001-141400/result.json`, exit 0 nos dois assemblies,
10,78 s e 10,81 s, sem diagnósticos. O harness leve foi repetido e passou
novamente nas 53 verificações. Isso não executou os asserts Unity adicionados.

## Interrompida

`HostChecks/20261001-135747-V068DomainChecks-RunBatch/result.json`:
exit 125, 16,49 s, sem gráficos, 2 workers, BelowNormal. Memória
comprometida do host 76% → 81%; limite 80%. O watchdog encerrou apenas
a Unity iniciada por ele. Nenhuma repetição pesada/relaxamento.
Não há `domain-result.txt` aprovado. A compilação inicial da Unity ficou
incompleta; a compilação gerenciada separada não deve mascarar isso.

## Não executadas

V068 PlayMode/capturas, suíte Unity integral, P02/goldens, migração em
disco isolado e build Windows. A orientação vigente é **sem testes
gráficos**; não houve captura nova nem prova visual de antes/depois.
Não reapresentar relatórios históricos como aprovação atual.

Schema permanece 46. Save pessoal e backup: SHA-256 antes/depois
`00BFB02B578063CEE087C005D0965F25B3E28E107DD2D1AA44AB4ADF2AC35D2A`.
Nenhum campo da campanha foi gravado nesta sessão. Metadados de foto
serão atualizados pelo jogo somente após captura real bem-sucedida.

Métricas FPS, GPU, GC/frame e regressão de desempenho não foram medidas.
Sem certificação Android/iOS ou equipamento mínimo nesta entrega.
