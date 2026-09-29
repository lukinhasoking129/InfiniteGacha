# v0.62.0 — Checklist de conformidade

- [validado] Checkpoint anterior `checkpoint/feitos-before-v062-20260929`
  e branch `feat/feitos-v062` antes da refatoração.
- [validado] Compilação inicial e golden anterior registrados em
  `Logs/v0620-baseline.log`; cinco andares e seus replays passaram.
- [validado] Catálogo com 30 feitos/títulos e 15 despertares; build gate
  verifica IDs, esquema, gatilhos, efeitos e faixas.
- [validado] Efeitos testados individualmente nos 30 feitos e 15 despertares;
  `Docs/0.62.0/domain-checks.txt` contém a contagem.
- [validado] Determinismo e migração do save 45 para 46 testados no domínio.
- [validado] Golden histórico após integração em `Logs/v0620-golden2.log`,
  sem alterar golden masters.
- [validado] Aba de Feitos e aviso de despertar em PC e toque simulado:
  `playmode-pc.txt`, `playmode-touch.txt` e capturas em `Captures/`.
  Os controles da ficha são restaurados ao fechar a aba.
- [validado] Suíte integral: 75/75 métodos passaram em
  `suite-results.json`; V062: 301 verificações de domínio e 110 de
  PlayMode em cada modo (PC e toque simulado).
- [validado] Economia/robustez: 57.349 verificações em
  `Docs/Economy/v0.62.0/result.json`; riscos e campanhas bloqueadas
  permanecem documentados, não são correções desta versão.
- [validado] Build Windows em `build-result.txt`: 0 erros, 0 avisos.
- [validado] Save pessoal e backup não foram alterados; hashes SHA-256
  registrados em `VALIDATION.md`.
- [pendente] Android/iOS [não validado em dispositivo]; não há aparelhos/Mac.
- [parcial] EN da nova aba/catálogo não traduzido; fonte PT-BR permanece.
- [parcial] `Draconid` representa dragões até haver arquétipo próprio.
- [pendente] Aprovação visual da nova aba e balanceamento das probabilidades
  em sessão real de jogo.
- [parcial] Capturas da aba foram verificadas em 1280×720, 1920×1080 e
  2340×1080 simulado; não cobrem todas as proporções e aparelhos-alvo.
