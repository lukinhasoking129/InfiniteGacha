# v0.99.1 — Torre e subtelas, fora do combate

09/10/2026. Branch `feat/remake08-tower-polish`. Validação parcial autorizada.

## Mudanças

- Cartões de andar de verdade, dez células reutilizadas, grade responsiva/lista,
  numeral, estados e especiais por texto. A ação identifica o andar selecionado.
- Cabeçalho reduzido, coleção prioritária e dossiê recolhível sem painel vazio.
  Relatório oficial segmentado visualmente; equipes agrupadas com retratos
  persistentes, funções, líder, condição e ficha read-only.
- Trilha visitada e opções de rota em cartões somente dos nós disponíveis.
- Acessos diretos às atividades e página própria da semanal. Planner com abas
  fixas, páginas reutilizadas, contexto/scroll conservados e edição de duração,
  foco, material e orçamento sem fechar ou reconstruir a página.
- Relatórios por participante e resumo financeiro. Recibo existente com grade
  de recompensas e mudanças reais; perdas/mortes não ocultas pelo modo compacto.
- Gravações abrem diretamente; consulta contextual, evidência de integridade,
  assistir e exclusão confirmada. Assistir não é rejogar.
- 19 chaves novas PT-BR/EN, pseudo existente. EN pendente de revisão humana.
  Default de cartões só para ausência/restauração de preferência; escolhas
  antigas mantidas. Envelope46 e golden masters inalterados.

## Arquivos

Novos runtime (com metas): `TowerFloorCardView`, `TowerCardGridLayout`,
`TowerHeroSummaryRow`, `TowerMissionView.Teams`, `.Activities`, `.Dossier`,
`TowerReplayArchiveView.Details`, `MissionReturnSummaryView.Composition`,
`Dungeons/DungeonManagementView.Pages`.

Integração: `TowerMissionView`/`.Pages`, `TowerPresentationProjection`,
`TowerReplayArchiveView`, `NexusNavigationUI.TowerRemake`,
`NexusExpeditionUI.Dungeons`, `DungeonManagementView`/`.Layout`/`.TowerRemake`,
`MissionReturnSummaryView`/`.TowerRemake`, localização TowerRemake,
`GachaUI.UiVersion`, bundleVersion.

Testes: `V0991DomainChecks`, `V099PlayModeChecks.Polish` e metas, adaptações de
`V099DomainChecks`, `V099PlayModeChecks`/`.Captures`, `V061PlayModeChecks`.
Runners: `TestTowerRemakeSource.ps1` e `ValidateTowerRemake.ps1`.
Docs0.99.1, README, CHECKLIST e Decisions atualizados.

Não foram editados os caminhos protegidos de gráficos, regras autoritativas,
arena/HUD de combate, deploy, ritual ou câmeras nesta continuação.
Alterações anteriores e checkpoints preservados.

## Validação e riscos

Passou: 4003 checks **estáticos**, 170 pares de chaves/argumentos, metas, hashes,
sintaxe dos runners e whitespace específico. Não são testes de gameplay.

Não executado: C# compile, domínio/PlayMode, histórica/golden, build, capturas,
P03 e dispositivos. Preflight bloqueado a81% de commit (limite80%); nenhum
Unity/compiler iniciado, nenhum programa encerrado ou guarda aumentado.

Riscos: integração ainda precisa compilar; layout com fontes ampliadas e
clipping precisa de captura real; assinaturas/cache de páginas e retratos
precisam de profiling. Dossiê conserva textos legados e depende das regras
oficiais de conhecimento. Não declarar aprovação estética sem as capturas.

Estado: `Docs/0.99.1/CHECKLIST.md`. Cinco passos: `Docs/0.99.1/TESTAR.md`.
