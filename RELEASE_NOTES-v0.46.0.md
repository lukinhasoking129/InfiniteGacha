# v0.46.0 — conteúdo versionado

## Mudanças

Quatro fases levaram catálogos compilados para oito arquivos JSON v1 em `Assets/Resources/Content/v1`: construções, combinações/tags de habilidades, materiais, taxonomia de equipamentos, nomes de classes, missões/biomas/arcos e balanceamento. A nova construção **Observatório de Rotas** e a receita **Guarda de socorro sob dor** foram inseridas por dados, sem código de regras dedicado. Há uma janela de Editor para navegar/editar os catálogos e um validador que aborta builds com dados inválidos.

Os IDs e os números dos enums publicados permanecem estáveis. O campo opcional `contentId` distingue novas construções; saves anteriores sem o campo usam o tipo legado. A versão de save permanece 41; não houve reset de recursos, heróis, equipes ou replays. Nenhum pacote externo foi adicionado.

## Arquivos

Criados: `Assets/Resources/Content/v1/*.json`, `Assets/Scripts/Content/*`, `Assets/Editor/V046*`, `Docs/0.46.0/*`. Ajustados: catálogos e consumidores de base, habilidades, equipamentos, classes, missões, invocação, economia, save e UI em `Assets/Scripts`; `Assets/Editor/InfiniteGachaBuild.cs`; `Tools/ValidateVisualSlice.ps1`; `ProjectSettings/ProjectSettings.asset`; `README.md`; `Docs/Decisions.md`. Inventário exato em `Docs/0.46.0/FILES.md`.

## Testes

Golden master capturado antes da fase 1 e repetido após cada fase: 5 andares/replays, 10 entradas e 188 golpes observados, com hashes iguais. `V0460`–`V0463DomainChecks` verificam dados e comportamento, inclusive save legado e distribuições exatas de probabilidade. O teste adicional de Play Mode confirmou o Observatório no Nexus e a habilidade no inventário. A suíte final teve 30 execuções Unity com código 0; o build Windows final teve 0 erros e 0 avisos. Uma tabela de probabilidade inválida bloqueou um build de teste; os dados foram restaurados antes do build final. Consulte `Docs/0.46.0/TESTES.md`.

## Limitações

Não há sistema de localização P17/P18 nesta entrega: as chaves existem, mas os textos exibidos ainda são os de fallback pt-BR. Regras condicionais de classes, combate, construção, missões e parte da economia ainda estão em C#; inventário em `Docs/0.46.0/HARDCODED_REPORT.md`. Um novo tipo de objetivo ou família de arma com comportamento original não é inteiramente data-only. O novo edifício usa arte genérica existente. Catálogos futuros ainda não são fixados por replay. Validação em iOS/Android e métricas de desempenho em hardware-alvo não foram realizadas.
