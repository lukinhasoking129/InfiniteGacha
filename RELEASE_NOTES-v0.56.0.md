# v0.56.0 — Simulação de economia e robustez

## Mudanças

- 6.000 pulls por altar, teste estatístico contra taxas reais, garantia compartilhada, x10 e magia restrita.
- Curvas de EXP/estrelas, seis bots de campanha com saldo real, 100 andares independentes e 48 equipes variadas.
- Métrica explícita de tempo até 1/5/10/20/50/100: observada pelo bot ou censurada, hipótese de preparação declarada.
- CSVs de fontes/sumidouros e transações reais em fixtures: construção, pesquisa, treino, fabricação, melhoria e manutenção.
- Fuzz isolado do serviço de save: corrupção, checksum, migração, backup, replays e arquivos longos.
- Ordenação estável do arquivo de replays quando timestamps coincidem; conteúdo e resultados preservados.
- CI rápido integrado ao build com evidência fresca por hash de fontes. CI prolongado separado, uma hora real.
- Runner de sessão longa: 40 residentes, combate 10×30, transições, equipamentos, contagens de objetos/memória/GC e capturas 1080p.
- Build Windows recusa sobrescrever o executável/arquivos de uma sessão ativa no mesmo destino.

Não foram alteradas taxas, dano, recompensas, morte, recusas nem regras de avanço.
Formato do save permanece 41. Nenhum pacote/asset externo adicionado. Nenhum arquivo de gráficos protegido foi editado.

## Arquivos alterados

`Assets/Scripts/GachaUI.cs`, `GameSaveService.cs`, `MissionReplayRules.cs`;
`Assets/Editor/InfiniteGachaBuild.cs`; `ProjectSettings/ProjectSettings.asset`;
`Tools/ValidateVisualSlice.ps1`, `BuildAndroid.ps1`, `PackageVisualSlice.ps1`;
`README.md`, `Docs/Decisions.md`, `Docs/Backlog.md`.

## Arquivos novos

- `Assets/Scripts/Persistence/GameSaveDiskStore.cs`
- `Assets/Scripts/Diagnostics/RobustnessSoakProbe.cs`
- `Assets/Resources/Validation/economy-budgets.json`
- `Assets/Editor/EconomyRobustness/SimulationSupport.cs`
- `Assets/Editor/EconomyRobustness/SummonSimulation.cs`
- `Assets/Editor/EconomyRobustness/CampaignSimulation.cs`
- `Assets/Editor/EconomyRobustness/CampaignResourceLedger.cs`
- `Assets/Editor/EconomyRobustness/TeamAndSoftlockSimulation.cs`
- `Assets/Editor/EconomyRobustness/TransactionSimulation.cs`
- `Assets/Editor/EconomyRobustness/SaveFuzzSimulation.cs`
- `Assets/Editor/EconomyRobustness/V056DomainChecks.cs`
- `Tools/ValidateEconomy.ps1`
- `Docs/Economy/SIMULACAO.md`, CSVs/JSON em `Docs/Economy/v0.56.0/`
- `Docs/0.56.0/CHECKLIST.md`, baselines econômica/de tempo, relatório da suíte/build/capturas.

As respectivas `.meta` dos arquivos/pastas novos são entregues.
Nenhuma cena foi modificada. Capturas históricas regeneradas pela suíte não fazem parte das alterações de código desta entrega.
Checkpoint recuperável anterior: `checkpoint/economy-before-v056`; branch `feat/economy-robustness-v056`.

## Testes

Rodada headless final com os simuladores e transações: 57.349 verificações, 116,064 s neste host, aprovada.
Hash econômico: `59201B706E7BB838A73D7423E7CA70D0F2AD291AE4BB03616F685DA447CC9FCE`.
Hash de tempo: `032EED0D239D84FF1ED38C10EF126DEBB4CE3B31072F63594150BACB2DBC4696`.
Linha de base P02 (andares 1, 2, 5, 10 e 20) idêntica antes/depois: estados, trilhas e replays.
53 etapas da suíte completas e aprovadas, incluindo domínio, apresentação, áudio, localização, FTUE, mundos e toque simulado.
Fonte/dados/testes da rodada final: `D43E2B75E15BCE630F5EE01A07A6FBE291BEB798E61779E0DE7EEEC6CA601367`.
O guard de build foi exercitado: recusou sobrescrever o player do soak ativo. Após seu encerramento, build Windows
final aprovado com 0 erros e 0 avisos (129.169.007 bytes, 1 min 17,191 s de BuildReport). Suíte final: 54 etapas, 0 falhas.
Sessão longa aprovada: 3.601,622 s, 20 ciclos, 34.661 frames; crescimento máximo gerenciado 7.602.176 bytes,
nativo 2.664.583 bytes e GameObjects 0, entre retornos equivalentes após warmup/GC.
GC/frame ficou indisponível, não foi reportado como zero; coletas/memória/objetos foram medidos.
Capturas reais em `Docs/0.56.0/Captures/`. Picos amostrados, premissas e pilotos interrompidos estão em SIMULACAO.md.
APK Android IL2CPP/ARM64 gerado com 0 erros e 0 avisos; execução em aparelho não validada.
Save e backup pessoais com SHA256 idênticos antes/depois; evidência em `Docs/0.56.0/save-integrity.json`.
Código preservado no commit `ee4d3b0`; os relatórios finais complementam esse checkpoint.
Avisos nos casos de corrupção são esperados e restritos às fixtures.

## Limitações e riscos

- P0: perda de todos os heróis com saldos esgotados ainda não tem saída provada; política de fim de campanha precisa de decisão.
- P1: recusas/preparo bloqueiam os seis bots no andar 10; limites de estrelas/catalisadores requerem política adaptativa.
- P1: saída diária sem entrega dá 30 ouro repetidamente. Reproduzido, registrado, não corrigido nesta tarefa de diagnóstico.
- Varredura 1–100 não equivale a campanha completa. Nenhum tempo até o andar 100 foi inventado.
- 48 equipes não cobrem todas as composições, nem certificam equilíbrio final.
- Não há corpus histórico original completo. Fixture marcada v18 e cópia do save anterior foram testadas.
- Legados sem checksum não detectam toda corrupção plausível; destruição das duas cópias não permite recuperação mágica.
- Sessão longa usa combate imortal sintético para carga, não mede balanceamento. FPS/aparelhos/temperatura não certificados.
- Android e iOS [não validado em dispositivo]. iOS sem Mac/conta Apple.

## Como testar em cinco passos

1. Rode `Tools/ValidateEconomy.ps1` pelo PowerShell para a suíte rápida.
2. Confira `result.json` e CSVs em `Docs/Economy/v0.56.0/`, especialmente `softlocks.csv` e `time-to-floor.csv`.
3. Rode `Tools/ValidateEconomy.ps1 -FullSuite -Build` para regressão completa e build Windows.
4. Rode `Tools/ValidateEconomy.ps1 -Soak`; espere uma hora e confira `soak-result.json`/capturas.
5. Use as baselines imutáveis e o relatório `Docs/Economy/SIMULACAO.md` para comparar novas mudanças, sem tocar no save pessoal.
