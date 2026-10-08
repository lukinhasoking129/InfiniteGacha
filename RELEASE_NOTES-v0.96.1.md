# v0.96.1 — refino do HUD do Nexus

## Mudanças integradas

Cabeçalho unificado com identidade, níveis distintos e recursos; glifos
originais e destaque seletivo; Histórias no menu Mais; Câmera contextual com
ações existentes; Ocultar/Mostrar HUD explícito; próximo especial com acesso
às metas/preparação. Preferências do HUD anterior preservadas.

Resolução do Nexus acompanha aspecto/tamanho físico do viewport, com tetos
PC/mobile por qualidade. Rótulos horizontais em screen space, seleção
prioritária, supressão de sobreposição e pool limitado a 12. Texto inclinado
de residentes não é mais desenhado. Fotografia única da assistente procedural
existente, com liberação da câmera/RT após uso.

Altura do título acompanha a fonte de acessibilidade; reflow quando conteúdo
relevante muda. Submenu mede as linhas, em vez de contar apenas alturas fixas.
Não houve nova mecânica, pacote, modelo, terreno ou shader. Regras, RNG,
residentes, NavMesh, arte protegida e save 46 permanecem preservados.

## Arquivos

Criados: `NexusBaseHudView.Finish`, `NexusViewportBudget`,
`NexusWorldView.Viewport`, `.ScreenLabels`; checks `V0961DomainChecks`,
`V0961PlayModeChecks`, `V0961LayoutChecks` e respectivas metas;
`Tools/ValidateBaseHudPolish.ps1`, `CheckNexusHudPolish.ps1` e `Docs/0.96.1/`.

Modificados: HUD/projeção/glifos, entradas de construção/residente, integração
do log existente, câmera/render helpers, runner de HUD/guard, checks V096,
localização PT/EN, versão do projeto e documentação compartilhada.
Lista completa das fontes/documentos em `Docs/0.96.1/ARQUIVOS.md`.

## Testes — entrega parcial

Compilação managed final runtime/Editor sem erros nem avisos. Checks leves
finais: 479 estruturais + 145 do método real de resolução. 10.000 chamadas
desse método após warmup: zero bytes CLR, não GC/frame do jogo inteiro.
Save/backup pessoais e baseline golden mantêm os hashes iniciais.

Rodada nativa intermediária: 250 checks de domínio novos, 1.205 do HUD,
505 de domínio-base, 167 de PlayMode headless e golden com 5 andares/replays,
10 entradas e 188 golpes. Esses resultados antecedem os ajustes finais de
layout e não equivalem à suíte histórica inteira.

Teste adicional reproduziu corte do título em 1366×768, PT-BR, fonte150%.
Correção aplicada/compilada; reteste foi interrompido por memória antes de
concluir. O teste gráfico também parou a 81% de commit contra o limite 80%,
sem capturas. Falhas/logs preservados. Não há PASS final inventado.

## Limitações e riscos

Capturas atuais, aceite visual, regressão/golden finais e build Windows
v0.96.1 pendentes. Nenhum build/imagem v0.96.0 certifica esta revisão.
RT maior pode custar mais GPU; tetos não são garantia de FPS. Dados coletados
medem chamadas individuais do Editor, não CPU/GPU por quadro, GC/frame,
draw calls/SetPass ou player. Android/iOS [não validado em dispositivo].
Arte preexistente ainda limita o acabamento da Base. Revisão humana EN,
matriz completa de layout/fonte/notch e fotografia gráfica da assistente
precisam de validação. Não encerramos aplicativos do dono nem elevamos guardas.

## Como testar

Cinco passos em `Docs/0.96.1/TESTAR.md`; checklist e provas em
`Docs/0.96.1/CHECKLIST.md`, `TESTES.md`, `VALIDACAO_FINAL.json`.
Galeria parcial: `Docs/0.96.1/REVIEW.html` (somente Before informado).
Runner protegido: `Tools/ValidateBaseHudPolish.ps1 -FullSuite -CaptureUI -BuildWindows`.
Checkpoint anterior: `checkpoint-before-base-hud-v0961`.
Checkpoint parcial: `checkpoint-base-hud-v0961-partial`.
