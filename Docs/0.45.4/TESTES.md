# Testes da v0.45.4

## Linha de base antes da separação

`V0454GoldenMasterChecks.RunBatch -goldenRecord` em Unity 2022.3.62f3
registrou `golden-baseline.json`. Nova execução de comparação antes da
separação passou. O save real não foi carregado.

| Andar | Seed | Ticks | Comandos | Hash da trilha | Estado final = replay |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 1 | 454037 | 73 | 7 | -138055132 | -1951923112 |
| 2 | 454074 | 45 | 4 | 598161827 | 1645319997 |
| 5 | 454185 | 96 | 9 | 2133288252 | 397310632 |
| 10 | 454370 | 96 | 9 | -1788212131 | 229512809 |
| 20 | 454740 | 96 | 9 | -1612819744 | -1071753427 |

Após a separação e novamente após a instrumentação de eventos, os cinco
casos passaram com hashes e replays idênticos. Uma verificação adicional com
listeners inscritos observou **10 entradas e 188 golpes**, mantendo os mesmos
hashes. Logs locais:
`Logs/v0454-golden-before.log`, `v0454-golden-after-split.log`,
`v0454-golden-after-events.log`, `v0454-golden-integration.log` (logs gerados
não são entregues em Git).

## Custo do barramento

`V0454EventBusChecks.RunBatch`: 10.000 mensagens `HeroHit` com listener ativo,
depois de 2.048 disparos de aquecimento; diferença de
`GC.GetAllocatedBytesForCurrentThread`: **0 B**. Entrega tipada,
isolamento de canal e remoção de listener também passaram. Isso certifica
somente `Publish` e o listener trivial usado no teste, não toda a cadeia de
apresentação. Evidência: `Logs/v0454-event-bus.log`.

## Suíte completa e build

Execução final após todas as mudanças: 25 chamadas Unity com código 0;
`domain-checks.txt`
confirma 505 verificações-base e 192 adicionais em V032–V039, além das suítes
Play Mode e específicas. `build-result.txt`: Windows, 0 erros, 0 avisos,
123.169.417 bytes. `suite-results.json` registra todos os 25 métodos, sem
falhas. Os logs finais `v0454-V0454GoldenMasterChecks-RunBatch.log` e
`v0454-V0454EventBusChecks-RunBatch.log` confirmam os marcadores de sucesso.
Não interpretar saída 0 de um shell que apenas iniciou o processo Unity como
sucesso; esta verificação usou o resultado concluído do runner e os logs.

`Captures/` contém as quatro capturas reais do runner no Editor. A ferramenta
histórica escrevia primeiro em `Docs/Visual-v044`; as imagens foram copiadas
para a versão atual, e os seis arquivos gerados v0.44 foram restaurados ao
HEAD após confirmar que estavam limpos no início da tarefa. Não são capturas
do executável nem demonstram FPS no hardware mínimo.
