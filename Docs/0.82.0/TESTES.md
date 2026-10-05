# Validação v0.82.0 — aceite funcional, certificação parcial

05/10/2026, Windows/Unity 2022.3.62f3. Dono escolheu **continuar com validação
parcial** depois do guarda interromper a suíte histórica por memória.
Não houve nova execução gráfica, de build ou de P03/soak.

## Provas obtidas

| Verificação | Resultado |
| --- | --- |
| V082DomainChecks.RunBatch | PASS 50 |
| V082PlayModeChecks.RunHeadlessBatch | PASS 20 |
| GachaDomainChecks.RunBatch | PASS 505 |
| P02/V0454GoldenMasterChecks | PASS: cinco andares e replays, dez entradas, 188 golpes observados |
| Suíte histórica + dois métodos novos | 20/69 passaram; um interrompido; 48 não executados |
| V048MobileChecks.RunBatch | Exit 125 por segurança; NÃO PASS |
| P21/P29 v082 | Não executado; sem métricas econômicas novas |
| Capturas e inspeção visual | Não executadas, conforme suspensão solicitada |
| Build Windows | Não executado/não certificado nesta versão |

Os novos testes cobrem os quatro slots e alias antigo, liberação dos bônus,
disponibilidade das mesmas instâncias em outro herói, ausência de duplicação,
troca de equipe sem desequipar, reentrada sem reequipar automaticamente,
proibição de remoção em missão e ausência de consumo do RNG da campanha.
Também: morte real por MarkDead/SettleMission em fixture, custódia dos quatro
itens, bloqueio sem construção, construção pela regra real, clique Recolher,
coleta única, morto não ressuscitado, lista sem mortos e aniquilação sem coleta.

Migração usa um save anterior no envelope 46 e armazenamento temporário
isolado: preserva ID/rank/desgaste dos itens, retrato histórico, economia e
RNG; reload mantém custódia; recolhimento permanece salvo após outro reload.
Arma Pessoal de vivo não perde o vínculo ao sair da equipe. A regra P06 já
existente libera vínculos de mortos quando seu espólio é recolhido.

## Limite do host

V048 foi interrompido **antes de entrar no método de teste**, durante a
inicialização do Editor. Última amostra antes da interrupção: 81% de memória
comprometida, 4.848 MiB disponíveis, Unity privado 1.289 MiB. Limites mantidos:
80% de commit, reserva 4.096 MiB e Unity privado máximo 5.120 MiB, dois workers.
Não foram encerrados aplicativos do dono ou aumentados limites. Depois da
interrupção, a inspeção não encontrou Unity/Blender/compiladores de teste
remanescentes; apenas Hub/licenciamento do usuário, que foram preservados.

Nas **últimas tentativas** dos métodos executados: mínimo disponível 4.848 MiB,
máximo de commit 81%, máximo privado Unity 1.704 MiB. São amostras de cinco
segundos, não picos instantâneos nem medidas de CPU/GPU/FPS do jogo.

## Tentativas anteriores preservadas

Quatro tentativas V082Domain falharam durante desenvolvimento. Três corrigiram
fixtures: inicialização de InventoryManager em EditMode, normalização dos itens
artificiais antes da comparação e uso explícito do armazenamento isolado para
reload. A quarta detectou o suplemento de localização não registrado no loader;
GameText foi corrigido. Todas permanecem em HostChecks e no relatório, sem
substituir logs. Últimas execuções dos dois métodos novos passaram.

## Preservação

Baseline P02 não regravada, SHA-256:
`27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11`.

Save pessoal **e** backup antes/depois:
`7443D31D2573807AD41D728D2609CF9B3F68581936EB83BD6C0A6427F83EF647`.

Checkpoint anterior: checkpoint-pre-v082-hero-lifecycle (b2e5b30).
Checkpoint de código: checkpoint-v082-lifecycle-source (4a5bb98).
Arte/visual protegido, ZIPs e checkpoints anteriores não foram modificados.

## Retomada e limites

- Com memória suficiente: `Tools/ValidateHeroLifecycle.ps1 -FullSuite`.
- Capturas/build só quando houver condição segura e decisão de reabrir a
  validação: adicionar `-CaptureUI -BuildWindows`. Não são automáticos.
- Relatório parcial explícito: `Tools/WriteHeroLifecycleReport.ps1 -AllowIncomplete`;
  sem essa flag o relatório recusa certificação com métodos pendentes.
- Tradução EN: revisão humana pendente. Mouse/toque usam Button existente;
  PlayMode verificou o callback de clique, não certificou raycast/renderização
  física nem celular. Android/iOS [não validado em dispositivo].

Não declarar a versão release Windows final nem ausência de regressões na
suíte não executada. Não há aumento de desempenho medido nesta revisão.
