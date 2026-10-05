# Ameaça de mundo — causa e correção

## Antes

`WorldGenerationRules.UpgradeSave` escrevia uma ameaça nominal antiga e
um archetype por outro canal. `WorldIdentityRules.InitializeNew` substituía
o nome por uma facção, sem espécie. A UI `ProfileLine` mostrava a família de
`worldEnemyArchetype`, não o conteúdo de `worldThreat`.

`TowerRules.EnsureDefinition` até iniciava com o archetype do save, mas
`ApplyDecadeTheme` e especiais o sobrescreviam pelos dados de arco. O primeiro
arco fixava goblins. `MissionObjectiveRules.BuildDossier` já lia contexto
P17 para exibir nome de facção; isso **não** alterava encontros. Portanto
o diagnóstico confirmado é correto no efeito, com esse caminho adicional
de apresentação que não resolve a causa.

Diária escolhia fauna por bioma. A configuração P61 passava `RotationSave`,
uma casca sem WorldIdentity, e ainda reconstruía briefing no final.
Exploração atribuía archetype sem resolver raça/nome a partir da identidade.

## Agora

`WorldIdentityRules.InitializeNew` é a única atribuição de `save.worldThreat`.
O sorteio adicional é local à seed; nomes/dificuldade/raridade existentes
não consomem outro passo no RNG da campanha. Antigo perfil mantém um consumo
local de compatibilidade em lugar da antiga escolha de nome; não escreve ameaça.

P17 fornece facção + `creatureThemeId` em `encounterVersion=1` para criação
normal nova. O JSON valida todas as famílias, biomas e compatibilidades.
`ApplyFloor` ocorre **depois** da definição narrativa, somente em definição
fresca; snapshots são autoridade. Missão recebe cópia da versão/facção.
O spawn existente usa o archetype do run para espécie, variante e modelo.

Primária permanece predominante durante toda a Torre, não apenas no primeiro
arco. Visitantes dos capítulos 4/8 variam com seed/bioma e são identificados
como visitantes, não como a facção principal mudando de espécie. O chefe
único do 20 permanece exceção intencional; não substituir seu modelo/fases.

Diária/semanal/exploração passam pela ligação final ao save real. Quatro de
cada cinco guardiões usam espécie principal; um pode usar visitante do bioma.
Nome/raça/archetype coerentes; montaria/comando herdados do spawn temporário
da Torre são limpos. Quantidade, HP/dano base, materiais, datas e caça opcional
continuam suas regras. Nem toda diária precisa ter fauna/inimigos.

## Save pessoal observado (somente leitura)

Envelope 46, ameaça `Liga da Rosa Mineral`, archetype 7 (insetos gigantes),
WorldIdentity 1 sem campo de coorte, dez snapshots, vinte replays. Não se
pode trocar seus inimigos sem violar histórico/reentrada/replay. Ele permanece
legado e a UI não mais promete que a espécie do perfil determina os encontros.
Um save **novo equivalente**, não reset desse save, é usado no runner gráfico.

Fontes principais: WorldIdentityRules, WorldEncounterRules, TowerRules,
MissionSimulation, MissionObjectiveRules, DailyDungeonRules,
DungeonActivityRules, ExplorationDungeonRules e MissionReplayRules.
