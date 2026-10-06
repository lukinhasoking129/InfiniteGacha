# v0.91.2 — CanvasRenderer das cartas

- [validado] Causa na fonte: RosterCardFrameGraphic e RosterMedallionGraphic não
  declaravam a dependência CanvasRenderer. A criação partia de RectTransform
  apenas; RectMask2D chama MaskableGraphic.SetClipRect diretamente.
- [validado] Dependência explícita nos dois componentes e em NexusIslandGraphic,
  único outro gráfico customizado de produção encontrado com a mesma omissão.
  Sem materiais, geometria, layout ou regras de gameplay novos.
- [validado] Compilação gerenciada runtime/Editor sem erros ou avisos; não é build.
- [validado] 14 checks de fonte auditam dependências dos sete gráficos e fixtures.
- [validado] 3.845 checks leves de layout/preferências reais, preservando a revisão
  anterior. Não verificam o componente nativo nem aparência.
- [parcial] Regressão nativa preparada: dependências dos sete gráficos,
  reprodução da omissão antiga, recorte válido/inválido e 400 reciclagens de
  cartas reais (cartas/lista) em cena vazia. Assertions também no runner da coleção.
- [pendente] Execução dos checks nativos: runner interrompido antes do método
  por memória comprometida 78% → 81% (limite 80%), após 5,49 s. Sem retry.
- [pendente] Suíte completa/P02, build Windows e captura de lista sem exceções.
  A orientação de validação parcial e suspensão gráfica foi mantida.
- [validado] Save pessoal, backup e golden P02 com hashes iguais antes/depois
  desta tarefa. Formato 46 preservado; nenhum RNG, retrato ou gameplay editado.
- [pendente] Android/iOS [não validado em dispositivo].

Checkpoint anterior: `checkpoint-before-roster-canvas-renderer-v0912`, a4d3f97.
Branch: `feat/roster-canvas-renderer-v0912`. Detalhes: TESTES.md; teste manual: TESTAR.md.

Não certifica acabamento visual do REMAKE 01. Stop/restart do Play Mode recria
as cartas existentes com a dependência; apenas recarregar scripts não garante
reparo de componentes já instanciados na sessão defeituosa.
