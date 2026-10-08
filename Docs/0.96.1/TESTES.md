# Evidência de teste — v0.96.1

Entrega parcial em 08/10/2026. Não agregar checks de escopos diferentes como
se fossem cobertura visual ou a suíte histórica inteira.

| Rodada | Resultado | Escopo |
| --- | --- | --- |
| ManagedCompile/20261008-094848 | PASS | compilação inicial runtime/Editor |
| ManagedCompile/20261008-103244 | PASS, zero diagnósticos | compilação final runtime/Editor, não player |
| HostChecks/20261008-101312-V0961DomainChecks-RunBatch | PASS 250 | aspecto, tetos, estabilidade, meta read-only |
| HostChecks/20261008-101347-V096DomainChecks-RunBatch | PASS 1.205 | domínio do HUD anterior |
| HostChecks/20261008-101416-V096PlayModeChecks-RunPolishHeadlessBatch | PASS 167 | fluxos headless, antes da extensão geométrica/ajustes finais |
| HostChecks/20261008-101446-V0454GoldenMasterChecks-RunBatch | PASS | 5 andares/replays, 10 entradas, 188 golpes |
| HostChecks/20261008-101713-GachaDomainChecks-RunBatch | PASS 505 | domínio-base, não todos os métodos históricos |
| HostChecks/20261008-100933-V096PlayModeChecks-RunPolishBatch | STOP 125 | guarda de memória 81%, sem capturas |
| HostChecks/20261008-102135-V096PlayModeChecks-RunPolishHeadlessBatch | FAIL 1 | corte do título em fonte 150%; reprodução real |
| HostChecks/20261008-102854-V096PlayModeChecks-RunPolishHeadlessBatch | STOP 125 | reteste da correção parou por memória, não aprovado |
| LightChecks/20261008-103810 | PASS 479 + 145 | fontes/dados finais + execução real do método puro no CLR |

A falha encontrou `BaseIdentity`, PT-BR 150%, 1366×768: altura necessária
39,36539 e disponível 36. O LayoutElement mantinha a altura mínima inicial
mesmo após mudar a fonte. A correção usa altura medida/altura mínima da fonte
atual e relayout quando identidade/níveis mudam; submenu também mede suas linhas.
Compilou, mas NÃO há PASS nativo posterior dessa geometria.

O contador CLR mediu zero bytes durante 10.000 chamadas de
`NexusViewportBudget.Size`, após warmup. Removida a sobrecarga `params` de
Mathf.Min. Isso não prova zero GC/frame no HUD inteiro ou no executável.

`regression-20261008-101312.json` é intermediário (4/4). Seu antigo campo Scope
era genérico demais; a ferramenta foi corrigida para distinguir o conjunto
HUD/golden da opção FullSuite. O arquivo original fica preservado, não editado
para reclassificar retroativamente seu resultado como uma suíte completa.

Pendentes: regressão final completa, golden após últimos ajustes de apresentação,
capturas nativas, raycasts/gestos reais por formato, build Windows e dispositivos.
Não reutilizar imagens/builds 0.96.0 como certificado desta revisão.
