# v0.57.0 — Mortalidade, mentalidade e Salão de Memórias

- [validado] Leituras obrigatórias, documento original e auditoria consultados. Branch `feat/mortality-memories-v057`; checkpoint `checkpoint/mortality-before-v057-20260928` conserva inclusive alterações locais prévias.
- [validado] Linha de base: compilação inicial e cinco golden masters (1, 2, 5, 10, 20) e replays aprovados. Log `Logs/v057-baseline.log`.
- [validado] 73 verificações novas: morte irreversível, hemorragia, prazo de quase-morte/reload, lesões, espólio, aniquilação, luto, recusa ética, Desespero, Fúria, migração isolada e replay v1.
- [validado] Goldens históricos e replays idênticos: andares 1, 2, 5, 10 e 20, sem regravar baseline.
- [validado] PlayMode: 680 verificações em PC e 680 em toque simulado; compra, posição, seleção e abertura do Salão, retrato/modelo, homenagem, filtros, espólio e avisos por raycasts reais.
- [validado] Capturas reais Unity em 1280×720, 1920×1080, 2520×1080, 2556×1179 e 2360×1640; PT-BR/EN, histórico longo com 25 itens e rolagem. Os conteúdos deliberadamente fora do viewport são acessados por rolagem, não encolhidos até ficar ilegíveis.
- [validado] Todas as 58 execuções da suíte passaram; inclui as 505 verificações-base e 57.349 verificações econômicas históricas. Resultado em suite-results.json.
- [validado] FTUE por ponteiro: PC 1.066 e toque 1.070 verificações; andares 1–4 vencidos. FTUE headless com mortalidade v1: 35 verificações, seed 810, 1.415 ticks.
- [validado] Build Windows: 0 erros, 0 avisos, 129.221.647 bytes; executável também completou o runner de gameplay/visual com trocas de equipamento.
- [validado] SHA256 do save e backup pessoais idênticos aos iniciais; nenhum teste escreveu nos originais. Migração 41→42 testada em cópia isolada.
- [parcial] Desempenho-alvo não certificado: a máquina disponível usa Intel UHD, não a GPU mínima pedida. CSV real do executável entregue; GPU indisponível no contador, e render offscreen não comprova FPS apresentado. Não houve soak de uma hora nesta versão.
- [parcial] Lesões removem empunhadura, reduzem mobilidade/visão e podem levar ao combate desarmado; o rig não recebe desmembramento visual nesta entrega (arquivos de gráficos protegidos).
- [parcial] Relíquias originais determinísticas persistentes e descrição no memorial; objetos 3D dedicados para cada relíquia ficam para acabamento artístico autorizado.
- [parcial] Música Luto conectada; evento tipado de homenagem disponível; cenas P17 de morte de papéis nomeados continuam no observador existente. Sem dublagem nova.
- [parcial] PT-BR + EN dos textos novos; EN gerado por máquina requer revisão humana.
- [pendente] Android/iOS [não validado em dispositivo]: não há aparelhos, emulador ou Mac disponíveis. Toque e proporções móveis foram simulados em PlayMode; isso não certifica dispositivos.

As lesões físicas dos sobreviventes continuam sendo restauradas no retorno, conforme pedido anterior. A morte é irreversível; somente estados mentais e histórico de lesões sobrevivem ao retorno. Não há novos caminhos de resgate.
