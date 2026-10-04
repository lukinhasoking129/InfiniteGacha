# Pesquisa — reprodução anterior à correção

04/10/2026, checkpoint `checkpoint-pre-v0751-research-panel` (9c02142).
Teste novo executado antes de mudar NexusResearchUI.cs: V0751PlayModeChecks
abriu o Laboratório pela seleção real no Nexus e acionou o botão existente.
Resultado: **FAIL 6 — Research closed/reopened after allocation 1**.
Log/segurança em HostChecks/20261004-102119-V0751PlayModeChecks-RunHeadlessBatch.
Primeiro clique: 300 → 290 gemas, 1 ponto, 32% de fração de eficiência;
painel aberto = False; 1 evento de seleção da construção durante a compra.

## Causa raiz

`BuyResearchPoint` → `InventoryManager.NotifyProgressChanged` →
`NexusNavigationUI.OnRosterChanged` → `RefreshNexus` →
`NexusWorldView.RefreshBase` → `SelectionChanged` → `OnBaseSelection` →
`HideResearchUI`. A compra ocorria, mas RefreshResearch encontrava o painel
inativo e não atualizava seus textos. Não era reconstrução do próprio painel:
a reconstrução da base disparava um evento de seleção que fechava o overlay.

## Correção delimitada

Pesquisa e estudo salvam pelo mesmo GameSaveService, atualizam o CurrencyManager,
abas/estado, recursos da base e os textos de pesquisa **em objetos existentes**.
Não notificam mudança de roster quando nenhum herói entrou/saiu da coleção.
Outras páginas continuam atualizando ao abrir. Selecionar outra construção,
trocar página ou fechar explicitamente continua fechando a pesquisa.
Nenhuma regra de pesquisa, custo, eficiência, sanidade, RNG ou save mudou.

O teste acompanha OnDisable, IDs do painel/botão, eventos de seleção do mundo,
saldo, pontos, fração de eficiência e textos após cada clique. Não basta
esconder e reabrir o painel para passar. Inclui as três instalações, três
trilhas, passagem de nível e tentativas sem gemas.

## Evidência depois da correção

Primeiros cliques na mesma sessão, Laboratório nv.3 com eficiência 132%:

| Clique | Gemas | Pontos | Fração bônus | Painel | Seleções de construção |
| --- | ---: | ---: | ---: | --- | ---: |
| 1 | 290 | 1/30 | 32% | aberto | 0 |
| 2 | 280 | 2/30 | 64% | aberto | 0 |
| 3 | 270 | 3/30 | 96% | aberto | 0 |
| 4 | 260 | 5/30 | 28% | aberto | 0 |
| 5 | 250 | 6/30 | 60% | aberto | 0 |

O ponto extra no quarto clique vem da regra de eficiência existente, não de
uma nova mecânica. Valores completos em allocations.csv, capturas em REVIEW.html.
