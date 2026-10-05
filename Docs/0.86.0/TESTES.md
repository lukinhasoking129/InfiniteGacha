# Evidências — v0.86.0

## Executado

- `DataChecks/20261005-151937/result.json`: **PASS_DATA_ONLY 402** (final);
  `data-model.csv` registra 300 seeds × 10 andares e cobre as doze famílias.
  O modelo usa fórmulas xorshift/seleção equivalentes em PowerShell e os JSONs
  reais; **não executa C#, TowerRules nem MissionSimulation**. Não apresentar
  esse CSV como a amostra real de inimigos que o critério exige.
- Busca estática de escrita de `save.worldThreat`: um ponto em Scripts.
- SHA256 pessoal/backup e golden preservados; detalhes em PRESERVACAO.md.

## Bloqueado/pendente

- Compilação gerenciada via `CompileHeroRosterManaged.ps1 -Version 0.86.0`:
  preflight bloqueou, mensagem `Memory guard: compiler not launched.`.
  Pasta `ManagedCompile/20261005-150418` vazia **não é PASS** nem log de build.
- `ValidateWorldEncounters.ps1 -FullSuite`: bloqueou antes de abrir Unity,
  mensagem `Host committed-memory limit exceeded.`. Nenhum método foi executado.
- Leituras do host durante a tarefa: 82–86% de memória comprometida; modelo
  final terminou em 85%, 4.393 MiB livres. A amostra anterior 15:08 (398 checks)
  também foi preservada; não substitui o resultado final. Limite normal de
  80% mantido. Sem Blender,
  Unity, emulador ou encerramento de aplicativos do dono.
- Windows runtime/Editor, suíte/golden/replays/migração, P21/P03, capturas e
  build **não certificados**. Android/iOS [não validado em dispositivo].

## Preparado, não executado

- `V086DomainChecks`: nova conta real isolada/roundtrip em disco, 120 mundos,
  primeiros dez andares com unidades reais, maioria ≥65% por contagem,
  nomes/famílias no briefing, reentrada imutável, diária/semanal/exploração,
  preservação de RNG/recursos/snapshots legados e reprodução determinística.
  A execução futura gera `actual-enemies.csv`, distinto do modelo de dados.
- `V086PlayModeChecks`: tela real em três mundos (goblins/insetos/undead),
  perfil e combate, pausa para captura em 1920×1080; sem save pessoal.
- `ValidateWorldEncounters.ps1`: V086 + suíte anterior, sem GPU por padrão,
  gráficos e build explicitamente opt-in e guardados. O teste de trânsito
  V083 conserva sua flag específica; não aumentar limites do watchdog.
- Golden P02 não regravado. O checksum da coorte zero remove os campos novos
  ausentes nas gravações antigas; teste histórico precisa ser executado.

Nenhuma captura antes/depois ou métrica de FPS/draw calls foi fabricada.
