# Validação parcial — 07/10/2026

## Executado

- 375 checks de fonte/JSON: source-result.json. Inclui paridade PT/EN/argumentos,
  metadados, limites de arquivo, CanvasRenderer e comparação integral das regras,
  projeção, transação e serviço/formato de save com checkpoint anterior.
- Parser PowerShell do novo runner e git diff --check, sem erro de whitespace.
- Hash do save principal ao início/fim: mesmo valor. Baseline golden e DOCX intactos.
- Captura anterior do dono copiada para documentação com procedência explícita.

## Interrompido

Única tentativa de compilação inicial:
`ManagedCompile/20261007-162949/result.json`. Runtime, exit 125,
StopReason = Memory guard exceeded, 1,36 s. O log está vazio; o compilador foi
interrompido antes de concluir. NÃO significa “compilou sem erros/avisos”.

Host começou em 80% de memória comprometida; guarda é 80%, 4 GiB disponíveis
e teto privado de processo. Depois foi observado 81%. Não houve nova tentativa
nas mesmas condições, encerramento de apps do usuário ou aumento dos limites.
Essa tentativa é anterior ao término dos ajustes; compilação final não executada.

## Preparado, não executado

- V0951DomainChecks: 100 seeds, resumo só de deltas reais, potencial oculto/cap,
  preferências antigas e critérios de layout. Também chama suíte V095 original
  (transação, não mutação, 60 seeds e migração isolada em disco).
- V0951PlayModeChecks: fluxo V095 mouse/toque e novas asserções de composição,
  comparação recolhível sem mutação, perda fixa e resultado sem câmeras por carta.
- Capturas reais/layout, golden, regressão completa e build Windows:
  `Tools/ValidateSynthesisPolish.ps1 -FullSuite -CaptureUI -BuildWindows`.

Nenhum PASS de domínio/PlayMode é alegado. Não há métricas novas de abertura,
scroll, GC/frame, FPS, GPU, draw calls, memória do jogo ou desempenho do player.
Android/iOS [não validado em dispositivo]. Não há certificação visual móvel.

## Integridade

| Arquivo | SHA-256 observado |
|---|---|
| Save pessoal principal | C0272D720F9B3EBE6DF7B7EAE4DB4E55169F4EABB416155C21ED496F1654ECCD |
| Backup pessoal | C0272D720F9B3EBE6DF7B7EAE4DB4E55169F4EABB416155C21ED496F1654ECCD |
| Docs/0.45.4/golden-baseline.json | 27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11 |
| Docs/Source/Mecanicas_a_gerar.docx | 2F34ED65E5E1943D1258EA6FD139A30E1BE4390FD4F1F3A3C1BF1D63BBA2419D |

Backup foi observado durante a etapa, sem comparação independente do início.
Preservação de hash não substitui teste nativo de migração/replay.
