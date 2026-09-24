# v0.45.4 — arquitetura sem mudança de regras

- [validado] Branch `feat/architecture-partials-event-bus` e tag de segurança
  `checkpoint/v0.45.3-before-architecture` criadas antes da refatoração.
- [validado] Save existente não aberto nem substituído; formato de save permanece 41.
- [validado] Golden master pré-refatoração de 5 andares e replays capturado.
- [validado] Os quatro arquivos não visuais alvo foram separados por
  responsabilidade; hashes de estado, trilha e replay permaneceram idênticos.
- [parcial] `ProceduralAvatarFactory` permanece com 70.608 B: somente métodos
  visuais identificados, sob propriedade de gráficos; pedido formal registrado.
- [validado] Barramento tipado e observacional; 0 B alocados em 10.000 disparos
  `HeroHit` com um listener ativo, medidos no Editor após aquecimento.
- [parcial] Nem todos os eventos possuem fonte real: `AchievementUnlocked`
  aguarda sistema de conquistas; `UiClick` cobre o menu de Nexus, não todas as
  telas. `ItemCrafted` cobre equipamentos e poções.
- [parcial] Ouvintes reais de tutorial, áudio, VFX, conquistas e telemetria não
  foram migrados nesta versão; a API está pronta e o fluxo existente permanece.
- [validado] Suíte completa repetida após a última instrumentação: 25
  execuções Unity com código 0, incluindo 697 verificações históricas de
  domínio; build Windows com 0 erros e 0 avisos.
- [pendente] Perfil de eventos com listeners de áudio/VFX reais no executável.
- [validado] Quatro capturas reais do runner copiadas em `Captures/` (Editor;
  esta versão não altera apresentação visual). A galeria v0.44 foi restaurada
  ao seu estado anterior após a validação.

Veja `Docs/Architecture.md` e `Docs/0.45.4/TESTES.md`.
