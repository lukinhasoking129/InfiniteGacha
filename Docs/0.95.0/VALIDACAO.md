# Evidências e limites — 07/10/2026

## Executado

- `Tools/TestSynthesisSources.ps1`: **270 checks estáticos PASS**.
  `source-result.json` contém nomes, escopo e timestamp reais. JSON/chaves/args,
  vínculo do seletor, cópias na prévia, guards de fonte, metadados e comparação
  dos tokens de `NexusRules` contra a tag anterior. NÃO é execução das regras.
- Parser PowerShell do runner: sem erros. `git diff --check` nos arquivos
  alterados: sem erro de whitespace (avisos Git de conversão LF/CRLF não são
  diagnósticos Unity e não provam build sem avisos).
- Inspeção de fonte, captura histórica e referências conforme REFERENCIAS.
- SHA do save principal igual ao baseline da tarefa.

## Não executado

Memória comprometida medida em 81–82%; limite seguro 80%. O dono escolheu
“Continuar com validação parcial”. Nenhum Unity/compiler foi iniciado para
contornar esse bloqueio. Não encerramos aplicativos ou ampliamos reservas.

- Compilação Unity/Editor/gerenciada desta versão e build Windows.
- V095DomainChecks / PlayMode / migração nativa / golden/replays.
- Suíte histórica inteira, bot FTUE atualizado e checks gráficos históricos.
- Capturas atuais, aprovação visual, GIF/vídeo, benchmarks/player/sessão longa.
- Android e iOS; iOS sem Mac/Apple Developer e ambos sem dispositivo disponível.

## Preparado, mas não contado como PASS

V095DomainChecks: 100 consultas puras, 60 seeds confrontando a operação com
NexusRules, proteção/cancelamento/duplicação, resultado final sem skills fantasma,
migração aditiva/envelope 46 e recibo/preferências no disco isolado.

V095PlayModeChecks: mouse/toque por eventos, seleção/revisão/cancelamento/estado
obsoleto, animação pulada, resultado/reabertura/reload, fixture de skill/sem skill/
nível, coleções 10/50/200/500 e locais PT/EN/pseudo.

Captures: seis proporções, alvo de altura, CanvasRenderer, texto e sobreposição
entre irmãos do layout. Não certifica notch real ou todas as condições do SO.

Métricas preparadas: duração síncrona de abertura do seletor/filtro/scroll,
heap gerenciado estimado, objetos/câmeras/RTs. Não são latência até primeiro
frame, GC por frame, uso da GPU ou FPS. Sem baseline numérico inventado.

## Preservação registrada

Principal: `67715F26FF88F982A3157DA27EEB4D767F5AAAA4EE58F71D712C22AC3174C90E`
(igual ao início).

Backup observado nesta etapa:
`6CCDC6C6D9BC21F76696D74DE14882FE898F0C3235B8E3CD2DCB2DE073309865`.
Não havia hash inicial independente do backup. Ambos permanecem com escrita
anterior à tarefa: 17:28:55 / 17:28:48 UTC.

Golden histórico: `Docs/0.45.4/golden-baseline.json` SHA-256
`27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11`.
Arquivo intacto; hashes da execução nova não foram medidos.

O formato segue 46. Não restauramos, ressetamos ou importamos o save pessoal.
