# v0.94.1 — Encaixe da ilustração de Invocação

Escopo: remover zoom/recorte, não refazer invocação. Dono dispensou a suíte
completa nesta etapa; houve somente validação específica e compilação gerenciada.

- [validado] Branch e tag de segurança anterior (8bf945f).
- [validado] Método de UV retorna exatamente uma banda completa, em todos os
  três altares; 630 checks com larguras/alturas variadas e tiers fora da faixa.
  Evidência: `BannerChecks/20261007-141934/result.txt`.
- [validado] Compilação gerenciada do código runtime sem erros/avisos,
  `ManagedCompile/20261007-141936/result.json` e logs vazios.
- [validado] Save/backup do dono, golden histórico, fonte DOCX e pintura não
  modificados: `preservation-before.csv` × `preservation-final.csv`.
- [validado] Alteração não toca regras/geração/custos/chances/campanha, não
  acrescenta dependências e não edita caminhos protegidos de arte.
- [parcial] Layout integrado: slot à direita + FitInParent. Check leve comprova
  UVs, NÃO executa AspectRatioFitter/layout/renderização nativos.
- [parcial] Compilação Editor interrompida por guarda a 81% de commit, contra
  80% permitido. Nenhum diagnóstico antes da interrupção; não certificado.
- [pendente] Teste nativo estreito V0941DomainChecks (93 checks esperados, NÃO
  contados como executados), redimensionamento real e captura final.
- [pendente] Aceite visual. `Captures/Before-owner.png` é screenshot anterior
  do dono, não evidência de como ficou nem captura automatizada nova.
- [pendente] Suíte completa, golden executado e build Windows: fora da rodada
  reduzida solicitada. Golden em disco preservado, não reexecutado.
- [pendente] Android/iOS [não validado em dispositivo], FPS/GC/GPU não medidos.

Não relançar sessões pesadas interrompidas sem melhora nas condições do PC.
Não foram encerrados programas do dono nem relaxados os guardas. Risco restante:
layout nativo ainda não capturado; a imagem propositalmente fica menor e pode
deixar margens para preservar a composição. Cinco passos em `TESTAR.md`.
