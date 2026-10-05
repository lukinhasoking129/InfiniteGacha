# v0.87.0 — Resumo da missão antes da base

## Mudanças

Resumo modal de recompensas efetivamente recebidas, níveis antes/depois e
habilidades novas/evoluídas dos participantes. Heróis inalterados não geram
linhas. Mortes são mostradas, nunca ocultadas como “sem novidades”.
Torre, prólogo, missões diárias, coleta diária/semanal e exploração ativa ou
delegada usam a mesma apresentação. Carteiras devolvidas da exploração ficam
separadas de recompensas. Farm em segundo plano não abre popups a cada ciclo.

Recebimentos pendentes persistem aditivamente no formato 46. Continuar apenas
reconhece o recibo; não paga recursos nem altera resultados/replays/RNG.
Sem atalho de repetição: reentrada passa pelas regras existentes da Torre/dungeons.

## Arquivos alterados

Novos MissionReturnSummary, MissionReturnSummaryView, MissionRewardIcon,
ExpeditionController.MissionReturn, localização MissionReturn PT/EN,
V087DomainChecks/V087PlayModeChecks e runner ValidateMissionSummary.
Hooks cirúrgicos em CampaignRules, ExplorationDelegationRules, GameSaveData,
ExpeditionController, GachaUI, NexusCompanionUI, FtueController, WorldDialogueController,
AnimeUiPolish e GameText. bundleVersion alinhada. Metadados incluídos.
Bots antigos passam a confirmar o resumo; fixtures antigas de coortes, camada
e mundo corrigidas para comparar estados efetivamente salvos. Relação completa
em Docs/0.87.0/FILES.md.
Documentação: README, Decisions, checklist, testes e capturas Docs/0.87.0.
Nenhuma arte protegida, pacote ou mecânica nova.

## Testes e limitações

Compilação inicial runtime/Editor: 0 erros/avisos. V087: domínio PASS 44,
PlayMode headless PASS 35 e gráfico PASS 491, com 20 capturas. P21 PASS 57.552,
golden de economia inalterado. Build Windows: Succeeded, 0 erros e 0 avisos
no BuildReport. Evidências/checklist em Docs/0.87.0; não inferir FPS ou
certificação de aparelho a partir de compilação/captura no Editor.
82 métodos distintos aprovados no resultado final, incluindo 505 checks-base.
P02: cinco andares/replays idênticos; histórico de falhas conservado.
Save pessoal, backup e baseline P02 preservados. Formato 46 sem reset.
Android/iOS [não validado em dispositivo]; revisão humana EN pendente.
Descrições procedurais antigas continuam usando a tradução literal disponível.
