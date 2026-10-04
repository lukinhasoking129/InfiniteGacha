# v0.73.0 — Adjacência e auto-colocação para fusão

Branch `feat/fusion-layout`; segurança anterior em
`checkpoint-pre-v073-fusion-layout` (e74083d/v0.72.0). Nenhum ZIP anterior
sobrescrito; InputManager e modificações documentais preexistentes preservados.

## Mudanças

- Regra única de ligação por borda de footprint entre principal/anexo ou
  anexos da mesma rede. Cadeias valem, cantos/edifícios alheios não.
- Busca de componentes usada pela Oficina e Salão Mágico, assim como pelos
  conectores visuais; removidas cópias privadas sem uso dessas verificações.
- Auto-colocação/sugestão verifica plano de todos os anexos faltantes e
  área da construção fundida antes de finalizar. Instalações alheias evitam
  reservas; peças da receita usam posições previstas e conexão validada.
- Principais novas exigem espaço para expansão completa, inclusive quando
  ainda estão no nível 1. Múltiplas seções e footprints rotacionados suportados.
- Sem posição segura, aviso PT-BR/EN sem gasto/ID novo. Escolha manual livre.
- Nenhum campo novo de save, taxa/custo/fusão automática nova ou pacote.
  Layouts atuais não são relocados. RNG, combate e replays não são alterados.

## Arquivos

Novos: `NexusBaseRules.Fusion.cs`, `NexusBaseRules.FusionPlacement.cs`,
`V073DomainChecks.cs`, `V073PlayModeChecks.cs`, metadados Unity e
`Tools/ValidateFusionPlacement.ps1`. Alterados: `NexusBaseRules.cs`,
`.Settlement.cs`, `NexusWorldView.cs`, `.EditingCamera.cs`, `.Buildings.cs`,
`GachaUI.cs`, `InfiniteGachaBuild.cs`, versão em `ProjectSettings.asset`,
JSONs PT-BR/EN de Settlement, README, Decisions e REVIEW.csv.
Manifesto exato em `Docs/0.73.0/FILES.txt` após o fechamento.

## Testes e limites

Baseline 505 e golden P02 passaram antes dos edits. Regressão headless:
43 métodos distintos aprovados, domínio novo 407, PlayMode sem GPU 23,
P21 57.552; golden e hash econômico da v0.72.0 preservados. Save e backup
pessoais mantêm SHA256 idêntico ao início. Formato permanece 46.
Build Windows gerado com 0 erros e 2 avisos NullGfxDevice/SkyManager; gate
estrito saiu 1 (não aprovado como zero avisos). Executável não foi aberto.
Estado final e logs em `Docs/0.73.0/TESTES.md` e CHECKLIST.
Não confundir testes geométricos/PlayMode sem GPU com capturas ou FPS.

Layouts anteriores já bloqueados não são corrigidos retroativamente; precisam
de customizador/expansão. Reservas priorizam raízes por ordem persistida, não
otimizam globalmente todas as permutações da cidade. As duas receitas atuais
estão cobertas; registrar nova receita de fusão exige ampliar o catálogo lógico.

Testes gráficos/capturas continuam suspensos pelo dono; runner é opt-in.
Android/iOS [não validado em dispositivo]. Arte protegida intocada. Tradução
EN de aviso novo gerada por IA: revisão humana pendente. Sem certificação P03.
