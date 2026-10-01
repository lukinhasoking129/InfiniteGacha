# Provas e limites — v0.69.0

## Executado

- `Tools/CheckPreparationTeamLightweight.ps1`: **39 checks PASS**, na versão
  do harness antes de acrescentar os testes de `PartyManager` (as fontes
  de seleção/descanso aprovadas não mudaram depois desse PASS).
- Fontes reais compiladas pelo harness: `PreparationTeamRoster`,
  `PartySelection` e os corpos `CampaignRules.Rest/RestActiveTeam/RestHeroes`.
  DTOs, Unity, persistência e dependências de recuperação são doubles.
  Abrange cinco equipes, ordem, livres, seleção obsoleta, navegação circular,
  mortos/duplicados/ausentes, remoção, descanso restrito, vazio e missão.
- Validação JSON: 17 chaves PT-BR/EN; schema, unicidade e argumentos
  correspondentes; traduções das sete funções cadastradas existentes.
- Resultado: `lightweight-results.json`. Não comprova migração, goldens,
  replays, frame rate, layout ou build.
- Revisão estática: seleção oficial via `PartyManager.SwitchTeam`; os
  pontos de entrada Torre/contrato diário/dungeon seguem lendo
  `save.partyHeroIds`. Testes Unity novos verificam esses fluxos.

## Interrompido / não executado

- Compilação Roslyn de todo o runtime: watchdog interrompeu em **6,9 s**,
  exit **125**, por commit do host subir de **80% para 81%**.
  Amostra máxima de memória privada do compilador: **177 MB**; RAM
  disponível na amostra de parada: **5.399 MB**. Isso mede o processo/host,
  não o desempenho do jogo. Log vazio não significa compilação aprovada.
  `ManagedCompile/20261001-150708/result.json` e `Assembly-CSharp-host.csv`.
- Sem retry de compilador, sem relaxar limites, sem encerrar programas
  do dono. Compilação de Editor nem chegou a ser iniciada.
- Última ampliação do harness (12 checks adicionais do `PartyManager` real,
  com engine/save/consentimento substituídos por doubles): preflight recusou
  a reserva de memória; os valores dessa tentativa não foram registrados.
  Não houve execução. O próximo PASS deve conter 51 checks.
- `V069DomainChecks`: preparado, não executado. Inclui regras de descanso,
  entradas de missão com duas equipes e load/migração em store temporário.
- `V069PlayModeChecks`: preparado, não executado; mouse e ponteiro de toque
  por EventSystem, lista/função, equipe vazia/atalho, remoção e bloqueio em
  missão. Produz capturas apenas quando explicitamente acionado.
- Suíte integral, 505+ checks, P02/goldens e replays: **pendentes** nesta
  revisão. Nenhum golden atualizado: o caminho legado global continua
  com a mesma ordem/efeitos; a nova ação da UI usa descanso da equipe.
- Build Windows: **não gerado**. Não confundir executável antigo com 0.69.
- Gráficos/capturas suspensos pela orientação do dono e segurança do host.
- Android/iOS: **[não validado em dispositivo]**; sem hardware disponível.

## Save protegido

Save pessoal e backup foram apenas lidos para hash, antes/depois:

`00BFB02B578063CEE087C005D0965F25B3E28E107DD2D1AA44AB4ADF2AC35D2A`

Ambos continuam idênticos. Schema **46**, sem campos novos ou reset.
Checkpoint `checkpoint-pre-v069-preparation` → `0bfd045` (v0.68.0).
Branch `feat/preparation-selected-team`. Alterações anteriores do dono,
incluindo `ProjectSettings/InputManager.asset`, não fazem parte desta entrega.

## Retomada segura

O runner `Tools/ValidatePreparationTeam.ps1 -CoreOnly` executa V069, V068
e golden, sequencialmente, sem gráficos. Sem CoreOnly, delega à suíte de
domínio existente com logs guardados nesta versão. `-IncludeUI` e
`-BuildWindows` são explícitos; não acioná-los enquanto não houver margem.
Qualquer interrupção deve permanecer como pendente, nunca como PASS.
