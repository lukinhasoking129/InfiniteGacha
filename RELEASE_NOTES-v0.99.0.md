# v0.99.0 — REMAKE08: Torre e sub-telas

Data:09/10/2026. Branch:`feat/remake08-tower`. Entrega parcial.

## Mudanças integradas

- Torre/Atividades/Gravações com responsabilidades distintas. Dez células
  reutilizadas por faixa, seleção por número, estados de progresso, filtro,
  ordenação e próximo especial pela cadência oficial do mundo.
- Dossiê recolhível; consulta e recuperação recebem save isolado. Recompensa
  de entrada utiliza descritor do andar selecionado, inclusive seu especial,
  não o próximo andar nem uma simulação antecipada.
- Revisão de entrada com riscos, pedra quando necessária, equipes reais,
  líder/funções e recusa persistida. Validação final e confirmação single-use.
- Retorno de Equipes/Preparar mantém a consulta e identifica o andar de origem.
- Rotas/salas oficiais; revisão de escolhas e saída somente quando autorizada.
  Diagnóstico por botão para rota interrompida, não apenas atalho F8.
- Planejador de dungeons: seleção direta de equipe/região/foco/material/relatório,
  revisão de orçamento e preservação de scroll por área. Contadores leem o
  relógio oficial sem escrever high-water ou executar farm.
- Arquivo com busca, seleção por ID, metadados confiáveis e confirmação de
  exclusão. Leitura de gravação não migra/pruna histórico; playback recebe cópia.
  Consistência do snapshot não é apresentada como reprodução integral verificada.
- Dock de combate com consulta de participantes e ordens/formações diretas.
  Modais bloqueiam entrada no fundo sem introduzir pausa automática.
- Andar20 explica tempo OU condição de liberação. Ritual na camada compartilhada;
  gesto e efeito oficiais preservados. Não foram criados modelos/arenas novos.
- Recibo de retorno existente: detalhe recolhível, ficha read-only e mudanças
  físicas/mentais relevantes, além de combinação de habilidades. Recibos legados
  não recebem um histórico de condições inventado; reabrir não dá recompensa.
- Preferências aditivas de Torre/resultado;151 chaves PT-BR/EN com pseudo existente.
  EN produzido por máquina, pendente de revisão humana.

## Arquivos

Novos runtime:
`TowerPresentationProjection`, `TowerMissionView` e `.Pages`, `TowerChoicePopup`,
`TowerModalInputShield`, `TowerReplayArchiveView`, `TowerDeploymentPresentation`,
`NexusNavigationUI.TowerRemake`, `ExpeditionArenaView.TowerHudRemake`,
`MissionReturnSummaryView.TowerRemake`, `Dungeons/DungeonManagementView.TowerRemake`
e `Dungeons/DungeonRowHeight`, com metas estáveis.

Integrações cirúrgicas:
`NexusExpeditionUI` e `.Dungeons`, `NexusReplayUI`, `ExpeditionController`,
`ExpeditionArenaView` e `.InputCamera`, `TowerChallenges/TowerEncounterHud`,
`DungeonManagementView` e `.Layout`, `MissionReturnSummary`/View,
`GameSaveData`, `Localization/GameText`, `GachaUI.UiVersion`, bundleVersion.
Não editaram-se os caminhos protegidos de gráficos.

Testes/runners:
`V099DomainChecks` e `.Scenarios`, `V099PlayModeChecks` e `.Captures`,
`Tools/TestTowerRemakeSource.ps1`, `Tools/ValidateTowerRemake.ps1`.
V054/V061/V084 tiveram apenas adaptações ao fluxo direto/confirmado da UI,
mantendo as asserções de gameplay. Documentação em `Docs/0.99.0`, README,
CHECKLIST e Decisions. Alterações preexistentes de outros remakes preservadas.

## Testes e limites

Executado: verificação estática de JSON/chaves/argumentos, delimitadores, metas,
ganchos e hashes de fontes autoritativas. Relatório:`Docs/0.99.0/source-result.json`.
Os2592 checks incluem muitos checks de delimitadores: NÃO são2592 testes do jogo.
`git diff --check` dos arquivos tratados sem erro. A verificação ampliada encontrou
espaços finais preexistentes em InputManager, que não foi editado nesta etapa.

Não executado: compilação, V099 domínio/PlayMode, suíte histórica505+, golden,
build Windows, GPU, comparação antes/depois, dispositivos e P03.
Nenhuma captura nova nem número de desempenho foram inventados.
Memória82–83% sobre guarda80%; usuário escolheu continuar parcialmente.

Riscos restantes: compatibilidade de compilação ainda não certificada;
layout/clipping de HUD, andar20 e fontes ampliadas precisam de inspeção real;
cópias de save e reconstrução dos painéis de planejamento exigem profiling.
Recebimentos antigos não contêm condições/perdas detalhadas; não reconstruí-las.
Não há base para declarar todas as sub-telas visualmente acabadas.

Testar em cinco passos:`Docs/0.99.0/TESTAR.md`.
