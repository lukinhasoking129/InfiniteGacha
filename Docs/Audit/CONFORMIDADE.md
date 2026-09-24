# Conformidade do projeto com as mecânicas e diretrizes

Auditoria inicial em 24/09/2026 · jogo v0.45.1 · branch `feat/auditoria-conformidade`.

O projeto atende partes importantes das mecânicas anteriores, mas **não atende integralmente ao documento agora disponibilizado nem aos critérios de lançamento**. O documento inclui mudanças posteriores ao que está implementado. Este relatório registra diferenças; não autoriza implementar seu conteúdo inteiro, alterar regras ou migrar saves neste pedido.

## Fonte e alcance da leitura

- [validado] [Mecanicas_a_gerar.docx](../Source/Mecanicas_a_gerar.docx) existe no caminho obrigatório: 4.729.478 bytes.
- [validado] SHA256 da fonte: `2F34ED65E5E1943D1258EA6FD139A30E1BE4390FD4F1F3A3C1BF1D63BBA2419D`.
- [validado] Lido o texto dos 283 parágrafos XML do corpo, incluindo tabelas/caixas de texto, e inspecionadas as 11 imagens incorporadas. Há parágrafos vazios e rótulos duplicados da ilustração; **283 não é uma contagem de requisitos**. Não foram encontrados cabeçalhos, rodapés, notas ou comentários externos ao corpo nem revisões controladas.
- [parcial] A leitura foi de conteúdo e imagens, não uma certificação de paginação do Word. O runtime disponibilizado não inclui LibreOffice para Windows; não houve conversão visual completa do DOCX. Nenhum número de página foi inferido.
- [validado] Lidos [AGENTS.md](../../AGENTS.md), [README](../../README.md), [release v0.45.1](../../RELEASE_NOTES-v0.45.1.md), [checklist visual](../Visual-v044/CHECKLIST.md), [direção artística](../Visual-v044/ART_DIRECTION.md) e relatórios/testes indicados abaixo.

Os identificadores **P001–P283** abaixo são posições de `//w:body//w:p` em `word/document.xml`, incluindo vazios e caixas de texto. São localizadores desta revisão da fonte, não páginas. Recalcular o hash e revisar os localizadores se o Word mudar.

As imagens da obra são referências privadas. Foram examinadas a partir de uma extração temporária fora de `Assets`, sem importação para o jogo. Texto ou instruções dentro de referências não substituem o pedido atual nem as regras de segurança.

## Como interpretar os estados

- **[validado]**: a afirmação delimitada tem evidência verificável citada. Quando baseada em execução anterior, isso está explícito; não significa teste novo nesta auditoria.
- **[parcial]**: há implementação, teste limitado, divergência ou aprovação visual incompleta. A presença de uma classe de código, por si só, não prova gameplay correto.
- **[pendente]**: requisito não demonstrado, implementação não localizada no escopo inspecionado ou decisão ainda necessária. Uma busca sem resultado não é prova absoluta de inexistência.

Não foi calculado percentual global: requisitos têm tamanhos diferentes, alguns substituem outros e vários ainda exigem testes de gameplay. Não confundir “505 verificações passaram” com “505 pedidos cumpridos”.

## Evidências de referência

| ID | Evidência | O que permite afirmar |
|---|---|---|
| E01 | [GachaDomainChecks.cs](../../Assets/Editor/GachaDomainChecks.cs); `Logs/v044-release-checks-final.log`, registro de 24/09/2026 08:48 | O log da entrega anterior registra 505 verificações aprovadas. Foram conferidos os testes relevantes, não executados novamente agora. |
| E02 | [build-result.txt](../Visual-v044/build-result.txt); `Logs/v044-windows-build.log`, 24/09/2026 08:53 | Build Windows v0.45.1 anterior: sucesso, 0 erros e 0 avisos. Não certifica Android ou uma nova build desta auditoria. |
| E03 | [validation.txt](../Visual-v044/validation.txt), [Polish/checks.txt](../Visual-v044/Polish/checks.txt), [galeria](../Visual-v044/REVIEW.html), [CHECKLIST](../Visual-v044/CHECKLIST.md) | Evidências anteriores de seed, módulos, empunhadura e integração visual; a própria checklist mantém limites artísticos e de animação. |
| E04 | [PERFORMANCE.md](../Visual-v044/PERFORMANCE.md), [gameplay-profile.txt](../Visual-v044/gameplay-profile.txt), [player-profile.txt](../Visual-v044/player-profile.txt) | Medições locais limitadas. Hardware-alvo, batalha grande e GPU continuam sem certificação. |
| E05 | [ValidateVisualSlice.ps1](../../Tools/ValidateVisualSlice.ps1) e [ModularCharacterBuild.cs](../../Assets/Editor/ModularCharacterTools/ModularCharacterBuild.cs) | Runner visual existente. Não enumera todas as suítes independentes V032–V043. |
| E06 | [GameSaveService.cs](../../Assets/Scripts/GameSaveService.cs), [MissionReplayRules.cs](../../Assets/Scripts/MissionReplayRules.cs), E01 | Existem migração e replay determinístico com fixtures. Falta demonstrar compatibilidade integral com uma coleção real de saves/replays de versões anteriores. |

## Divergências prioritárias confirmadas por leitura de código

| ID | Estado | Divergência | Evidência e próximo critério de aceite |
|---|---|---|---|
| D01 | [parcial] | A prévia da Síntese diz que nível e EXP não mudam, mas a execução concede EXP residual. | `NexusRules.SynthesisPreview`, linha 496, versus resultado `EXP RESIDUAL`, linha 346. E01 inclusive verifica o texto antigo. Corrigir texto e teste juntos em futura tarefa; P092 permite EXP pequena. |
| D02 | [parcial] | Pesquisa de instalações ainda aumenta eficiência, contrariando P186, que pede desbloqueios e customizador. | `NexusResearchRules.TrackBenefit` e `FacilityPerformancePercent`. Não mudar a regra silenciosamente: migrar pontos existentes e testar bloqueio/liberação de mover/girar/construir. |
| D03 | [parcial] | Centro da Cidade ainda é uma estrutura melhorada diretamente e limita instalações; não existe a nova progressão da Praça por melhorias da cidade. | `NexusBaseRules.TryUpgrade`, `CoreLevel` e catálogo. P188–197 requerem Praça, nível separado da Sala de Espera, seções e segundo portão. |
| D04 | [parcial] | Treino ainda é resolvido imediatamente e em grupo; não contempla a revisão de treino físico solo com duração. | `NexusTrainingRules.RunGroupSession`/sessão paga, `TrainAssigned`; P181–183, P220 e P243 pedem pesos, tempo, campo especial e instrutor. Definir coexistência de custo e duração antes da implementação. |
| D05 | [parcial] | Exploração atual é coleta hostil jogável, única por marco; o documento a reformula como expedição autônoma sem visão direta do Mestre. | `ExplorationDungeonRules.Configure`; P222–230/P236 pedem dinheiro individual, prazo, foco, regiões e Pedra de Advento. Precisa de migração para explorações já concluídas/em curso. |
| D06 | [parcial] | Morte na dungeon diária segue a morte definitiva comum, enquanto P215 pede retorno à base. | `DailyDungeonRules.Configure` descreve morte da equipe; `CampaignRules.SettleMission` marca `hero.isAlive = false` quando `unit.dead`, sem exceção diária nessa condição. É mudança de regra, não correção cosmética. |
| D07 | [parcial] | Dormitório nível 3 fornece 30 vagas, não 40–50. | `heroCapacityPerLevel: 10` no catálogo e multiplicação linear em `NexusEconomyRules.HeroCapacity`. P218 altera a curva; não reduzir capacidades de saves antigos. |
| D08 | [parcial] | Avanço ★2→★3 ainda usa Pedra de Avanço Menor e classe atribuída automaticamente. | `AdvancementRules.CatalystFor(currentStars <= 2)` e `HeroClassRules.Refresh` chamado por `NexusRules.Promote`. P262–267 pedem pedra intermediária/espírito, conversão e três escolhas adiáveis. |
| D09 | [parcial] | Mover uma instalação altera apenas suas coordenadas, não todo o conjunto de anexos. | `NexusBaseRules.TryMove`, linhas 362–378. P210 exige transformação e validação conjunta, com cancelamento integral se qualquer peça não couber. |
| D10 | [pendente] | Prova de execução de toda a suíte existente. | E05 executa o conjunto visual e GachaDomainChecks, mas não lista todos os VxxxDomainChecks/VxxxPlayModeChecks. Inventariar e executar todos em ambiente isolado antes de chamar uma entrega de “suíte completa”. |

Nenhuma dessas divergências foi corrigida nesta tarefa documental.

## Matriz de mecânicas já presentes ou parcialmente presentes

Estas linhas agrupam requisitos relacionados. As referências de código são em `Assets/Scripts/`, exceto E01–E06. Estados parciais incluem validação antiga e a necessidade de revalidar a experiência atual; não são aprovação integral de todos os subitens.

| ID / fonte | Estado | Implementação ou evidência | Falta para conformidade integral |
|---|---|---|---|
| M01 · P001–003, P056, P059–060, P081, P105 | [parcial] | `HeroDevelopmentRules`, `HeroSkillRules`, `SkillCombinationRules`, `MentalStateRules`; E01 testa proficiências, combinações e efeitos. | Cobertura por habilidade/efeito, duração, debuff, não reaprender componentes assimilados e limites de sinergia em sessões longas; não prometer possibilidades literalmente infinitas. |
| M02 · P002, P097, P149 | [parcial] | `NexusTrainingRules`: suprimentos, grupo de até quatro e progresso sem EXP; E01 exercita treino. | Aplicar revisão posterior de treino solo/tempo/instrutor de P181–183/P220/P243; provar interface de escolha em mouse e toque. |
| M03 · P004–005, P088–089, P103 | [parcial] | `TowerRules`, `MissionObjectiveRules`, E01: definição persistente, inimigos, informações descobertas e briefing. | Regressão por múltiplos saves/andares; resolver mudança de tipo de objetivo em P179 e repetição de chefes em P233. |
| M04 · P006, P082–084, P180 | [parcial] | `RankedMaterialRules`, `EquipmentCraftingRules`, `NexusEconomyRules`: materiais identificados, pedras e comida. | Conferir cada variante/rank e ampliar efeitos sem duplicar identidade; rotas de alimentação por seção ainda não demonstradas. |
| M05 · P007–008, P090, P093–096, P098, P149 | [parcial] | `HeroRelationshipRules`, `HeroDeploymentRules`, `MentalStateRules`; E01 cobre Desespero, Fúria e grupo Fora de Controle. | Testes prolongados de recusas, sugestões, pedidos de saída e consentimento de duelos; exigências/medo novas de P184/P214–217. |
| M06 · P009–021, P029–034, P106–110, P117 | [parcial] | `NexusBuildingCatalog`, `NexusBaseRules`, `NexusHousingRules`: instalações, anexos, fusões, gemas/materiais, níveis e capacidade. | Nova Praça/seções/anexos novos; transporte de conjunto; interiores e progresso visual completo 1–10 não certificados. |
| M07 · P022–026, P111, P113 | [parcial] | `EquipmentCraftingRules`, `NexusCraftingUI`, `MagicFacilityRules`: chances, materiais, penalidades e quatro minijogos incluindo ritmo. | Validar variedade, todos os gates de instalação, resultado/rank e penalidades com matriz de receitas; limites por chefes de P253. |
| M08 · P027, P061–062, P114, P159 | [parcial] | `EquipmentGachaRules`, `EquipmentTaxonomyRules`, `MissionSimulation`: vínculos, famílias, desgaste e armas guardadas. | Revisar todos os encaixes e animações, quebra em combate e armas de arremesso guardadas (P241). |
| M09 · P028, P072, P165–166, P173, P262 | [validado] | E01 contém testes do marco de XP, progressão por estrelas e manutenção do nível; `NexusRules.LevelCap`: ★1=10, ★2=20, máximo absoluto 99. | Validação delimitada às fórmulas/fixtures anteriores. Não certifica curva divertida nem todos os níveis; a receita ★2→★3 está divergente em D08. |
| M10 · P035–036, P086, P091, P100–102 | [parcial] | `SummonRarityRules`, `HeroIdentityRules`, `HeroSkillRules`, `GachaUI`; E01 cobre raridade e equipamento inicial. | Auditar taxas de invocações ouro/avançada/premium e habilidades raras em distribuição ampla; civil continua apto a combater conforme conversa. |
| M11 · P037–041, P055–064 | [parcial] | `MissionSimulation`, `HeroSkillRules`, `CampaignRules`: mana/energia, sangramento, quase morte, alcance, estado mental e cura ao retornar. | Validar cada efeito contra sua descrição; casos extremos de lesão/morte; regras novas de veneno e imunidade. |
| M12 · P013–014, P092, P148 | [parcial] | `NexusRules`: favoritos protegidos, transferência baseada no material e EXP residual; E01 testa os cálculos. | D01: prévia desatualizada. Redução desejada dos ganhos precisa de distribuição medida, não apenas ajuste de texto. |
| M13 · P063, P073–079, P128–129 | [parcial] | `DailyMissionRules`, `DailyDungeonRules`, `ExplorationDungeonRules`: atividades separadas. Cinco biomas e cinco dificuldades constam do sistema; seleção diária depende de dia/progresso. | Testar cada par bioma/dificuldade; dia é da campanha, não necessariamente calendário real. Exploração e segurança diária foram reformuladas depois. |
| M14 · P075, P092, P115–116, P150 | [parcial] | Grupos/presets no save, `CampaignRules`, `HeroDeploymentRules`, `NexusStaffingRules`; E01 cobre migração de grupos. | Provar cinco equipes sem duplicação, trabalho preservado durante missão e entradas separadas em todos os cenários especiais. |
| M15 · P085, P099, P104, P120–127, P130–131, P149–150 | [parcial] | `TowerRules`, `MissionClimateRules`, `CampaignRules`; testes V034/V036/V038 e E01 têm regras de narrativa, clima, facções, montaria/recompensa. | Arcos variados com qualidade autoral; clima e montaria com visual final; metas e desempenho reais da escala de hordas. Números narrativos não provam milhares de agentes simultâneos. |
| M16 · P112, P118–119, P122 | [parcial] | `MagicFacilityRules`, `CampaignRules`, `CombatShopRules`: condicionamento, consumíveis, derrota especial, loja suplementar. | Provar autonomia do condicionamento e consentimento/efeitos, lojas e fluxos destrutivos; permanência da morte precisa separar exceções posteriores. |
| M17 · P148 | [parcial] | `AdvancementRules`, `CombatShopRules`, `HeroCardPortraitService`: salão, receita elemental, presentes e retrato fixo. | Receita intermediária nova, aceitação de presentes e proteção do retrato em migrações reais. |
| M18 · P148, P161, P164 | [validado] | E01 testa bronze ★1–2, prata ★3–4, ouro ★5–6, diamante ★7 e emblema; E03 registra carta/modelo e persistência do retrato. | Validação delimitada à regra e fatia anterior. Qualidade artística final da carta continua parcial. |
| M19 · P151–156, P164 | [parcial] | `NexusResearchRules`: 3 trilhas, 10 gemas/ponto, primeiro custo 30, seleção por uso e descontentamento; testes em E01. | D02; provar recomendação de trabalhadores e que todos os efeitos do conhecimento chegam à IA/interface. |
| M20 · P156–160 | [parcial] | `HeroClassRules`, `EquipmentTaxonomyRules`: classes separadas de funções e famílias de equipamentos; E01 testa bônus e famílias. | Três escolhas adiáveis ainda não existem no fluxo inspecionado; efeitos reais e visual de todo o catálogo não certificados. |
| M21 · P167–169 | [validado] | E01 verifica 1 consumível básico, bolsa com 3 unidades, persistência e quebra; `CargoItemRules`. | Validação de domínio anterior; não prova animação de todo uso nem distribuição final de acidentes. |
| M22 · P174 (replay) | [parcial] | `MissionReplayRules`, `NexusReplayUI`, E01 e `V043PlayModeChecks`: gravação, comandos, checksum e reprodução isolada. | Testar arquivos reais de versões anteriores; consumo de pedras e assistir no Saguão são novos requisitos, não parte dessa validação. |
| M23 · P053–055, P087, P123, P125, P178 | [parcial] | UI e apresentação foram revisadas; E03 mantém capturas e limitações. | Reproduzir bugs de chão, HUD, Síntese, orientação e encaixes com capturas atuais em todas as resoluções. Prints antigos são relatos, não diagnóstico novo nem prova de correção. |

## Requisitos posteriores ainda não demonstrados

Onde já existe uma base semelhante, ela é citada. “Não localizado” se refere à inspeção desta auditoria e deve ser confirmado no diagnóstico da futura implementação.

| ID / fonte | Estado | Lacuna ou mudança a executar somente em escopo autorizado |
|---|---|---|
| N01 · P174–179 | [pendente] | NPC-alvo revelado somente ao encontrá-lo, inclusão no HUD ao aceitar acompanhar, foco inimigo nesse alvo e mudança contextual de objetivo durante a missão. Existem objetivos de proteção/escolta, mas não foi demonstrado todo esse fluxo. |
| N02 · P176, P180, P240 | [pendente] | Veneno em armas, fabricação por heróis apropriados e cura distinta de poção simples; não localizado sistema completo correspondente. |
| N03 · P180, P183 | [pendente] | Balancear recompensas especiais de até 100 mil e distribuição de ganhos 5–6 versus 0–3 conforme talento; validar por simulação e limites de armazenamento, não copiar exemplos como valores universais. |
| N04 · P181–183, P220, P243 | [parcial] | Pesos, físico solo com prazo, notificações de skills, campo nível 3 sem cura acelerada/duelo e instrutor. Base de treino existe, revisão ainda divergente (D04). |
| N05 · P184, P214, P216–217, P237 | [parcial] | Motivação/preguiça, incapacidade de matar, protestos e recuperação de controle por medo/síntese do líder. Mentalidade/social existem, mas essas relações causais completas não foram demonstradas. |
| N06 · P185 | [parcial] | Fauna opcional já consta da diária; comportamentos diferenciados de fuga, revide, presa fácil e reação por ofício/skill precisam de testes próprios. |
| N07 · P186 | [parcial] | Pesquisa como desbloqueio de instalações e customização, substituindo eficiência. D02. |
| N08 · P187–199, P218–219 | [pendente] | Casa de Banho, Saguão, Praça por XP de upgrades, nível da Sala de Espera, novas seções/segundo portão e permissões por seção. Novos tipos não constam do enum inspecionado; Dormitório III está divergente (D07). |
| N09 · P200–201, P209, P211 | [parcial] | Cafeteria/cozinha existem; cardápios por ofício, cozinheiros por grupo/andar, proibição de alimentos e abastecimento exclusivo de carne/trigo não demonstrados. |
| N10 · P202, P215 | [pendente] | Grupo fixo farmando automaticamente enquanto outra equipe sobe a Torre e retorno seguro ao morrer na diária. Atualmente há uma missão ativa principal; requer simulação/persistência paralela bem definida, não somente um botão. |
| N11 · P203–208, P212–213 | [pendente] | Interiores por andar, mobília editável, luxo/conforto/lotação desigual, alocação individual e acesso social às instalações. EXP por ofício de P204 também precisa de rastreamento específico. |
| N12 · P210 | [parcial] | Anexos conectados já existem, mas a movimentação conjunta e validação atômica do conjunto não (D09). |
| N13 · P221 | [parcial] | Há probabilidades para desenvolver habilidades; classificar raras/comuns e validar taxas para todo catálogo, sem habilidades meramente descritivas. |
| N14 · P222–230, P236 | [parcial] | Exploração disponível por marco existe, mas não sua reformulação autônoma com orçamento, tempo, foco, retorno variável, regiões conectadas, masmorras internas e Pedra de Advento (D05). |
| N15 · P231 | [pendente] | Possibilidade de encantamentos também em itens fracos. Não assumir que os efeitos especiais já existentes em itens superiores cobrem esta regra. |
| N16 · P233–235, P238–239, P242 | [pendente] | Pedra de Regeneração como custo de repetir chefes, pedidos/autonomia dos heróis para usar a pedra e replays comuns no Saguão. Gravação já existe, integração/custos não demonstrados. |
| N17 · P241 | [parcial] | Arma guardada compacta existe; seleção de armas de arremesso, consumo e transição durante combate ainda precisam de prova específica. |
| N18 · P244–246, P254–260 | [parcial] | Missões especiais/equipes existem; barreiras 5/20, classe da campanha, chefe único por save, deploy condicionado de até três grupos, imunidades por objetivo, lacaios, ataques híbridos e gesto de bênção não estão demonstrados como ciclo completo. |
| N19 · P247–249 | [parcial] | Há heróis mortos e epitáfios em `CampaignRules`; não é o Salão de Memórias pedido, com modelo, ilustração, relíquia, data e recuperação condicionada do equipamento. |
| N20 · P252–253 | [parcial] | Trabalhadores, chefes e fabricação existem; produção passiva farmacêutica, teto por nível dos chefes e subchefes não certificados. |
| N21 · P261 | [pendente] | Masmorra semanal após andar 20, separada das atividades existentes. |
| N22 · P262–267 | [parcial] | Limite ★2=20 e avanço existem; falta receita intermediária com espírito, Câmara de Conversão e ofertas de classe adiáveis/mutáveis (D08). |
| N23 · P268–280 | [pendente] | Portão Dimensional, outras contas, invasão, evacuação, dormitórios protegidos e navio. **Conflito de escopo com jogo offline**; decisão obrigatória antes de arquitetura/rede. Proteção até 40 e componentes do navio aparecem nas imagens 10/11, não somente no texto. |
| N24 · P282 | [pendente] | Conquistas que concedem habilidades situacionais, com efeito testável contra o tipo de alvo; não basta um título ou descrição. |

P132–147 são a referência/legendas de base. As imagens 1–2 documentam problemas antigos; 3–5 são referências de cartas/base/emblema; 6 é o exemplo de HUD; 7 mostra duas seções; 8–9 exemplificam item/herói; 10–11 complementam regras do portão/navio. Parágrafos vazios não geram requisitos adicionais.

## Contradições e decisões que não devem ser ocultadas

1. **Offline versus interação entre jogadores (P268).** O preâmbulo mantém offline. Registrar rede/PvP como pendente; não adicionar serviço, pacotes ou simulação de outros jogadores sem decisão explícita do dono.
2. **Treino por recursos versus duração (P097/P182).** O texto mais adiante pede tempo e físico solo. A coexistência custo + duração é uma possibilidade, não regra já aprovada/implementada.
3. **Morte permanente versus diária segura (P055/P215).** É possível restringir a exceção à diária, mas precisa de decisão e teste de não ressuscitar mortos de andares comuns/especiais.
4. **Um objetivo por andar versus mudança de missão (P089/P179).** Modelar fases contextuais de uma missão pode conciliá-los. Não substituir definições persistidas/replays sem versionamento de comportamento.
5. **Repetição livre versus pedra para chefes (P103/P233).** Tratar a segunda como possível exceção, preservando recompensas e informações conhecidas; hoje não está demonstrada.
6. **Pesquisa/centro antigos versus Praça/customização (P151/P186/P188).** O documento contém uma reformulação explícita. O relatório aponta a divergência, sem desfazer progresso existente.
7. **Classe Novato do exemplo ★2 versus Aprendiz atual (P173).** São exemplos de herói forte; P156 admite Novato/Aprendiz/civil. Não transformar a referência num personagem obrigatório de todos os saves.
8. **Andar 20 predefinido para todos, mas monstro único por conta (P245).** Separar roteiro comum de variante por seed é uma interpretação possível; identidade, mecânicas e atributos que podem variar ainda precisam ser definidos.
9. **Pedra de Advento sem função (P230) versus efeito mecânico obrigatório.** Pode ser um coletável reservado explicitamente sem uso, mas não vendê-lo como efeito funcional. Registrar a exceção de design antes de implementá-lo.

Não há bloqueio para criar este relatório. Essas decisões bloqueiam somente as respectivas implementações futuras. O documento de mecânicas não é uma autorização para expandir a versão visual congelada.

## Conformidade com as 15 regras de produção

| Regra | Estado | Evidência / ação restante |
|---|---|---|
| 1 · branch/checkpoint/versão | [parcial] | Branch própria nesta tarefa e ZIPs anteriores preservados. Auditoria somente documental, jogo continua v0.45.1; sem release/build fictícios. Política de cada futura implementação precisa ser aplicada desde o início. |
| 2 · save/migração | [parcial] | Save e backup atuais correspondem aos hashes anteriores; fixtures em E01. Falta migração completa de save real anterior com inventário, grupos, Torre e replays comparados campo a campo. |
| 3 · determinismo | [parcial] | Regras usam `DeterministicRandom`; E01/E03 têm seed/replay. Falta auditoria de todos os consumidores e replays antigos entre versões, PC e Android. |
| 4 · efeitos reais | [parcial] | Há testes de efeitos em E01. Falta matriz de cobertura por habilidade/item/instalação; texto incoerente confirmado em D01. |
| 5 · suíte/build | [parcial] | E01/E02 comprovam execuções anteriores delimitadas; D10 registra cobertura incompleta do runner global. Nenhuma compilação nova nesta auditoria. |
| 6 · honestidade/checklist | [validado] | Este documento separa estados e limites de evidência; checklist visual anterior preservada. Não declara qualidade final, FPS-alvo ou Android validados. |
| 7 · decisões | [validado] | Registro desta tarefa em [Decisions](../Decisions.md); conflitos mantidos sem implementação automática. |
| 8 · propriedade gráfica | [validado] | Nenhum caminho protegido foi editado nesta tarefa. Trabalho gráfico futuro exige pedido em `Docs/Requests/` conforme AGENTS. |
| 9 · arquivos gigantes | [validado] | Nenhum script foi editado aqui. Isso não afirma que o legado inteiro já esteja modularizado. |
| 10 · licenças/referências | [pendente] | `Docs/Licenses.md` não encontrado. Referências da fonte não foram importadas; ainda falta inventário de origem/licença e revisão do conteúdo distribuído. |
| 11 · UI/resoluções | [parcial] | Capturas anteriores existem; não há prova completa nesta auditoria de 720p, 1080p, 4K, 21:9 e mobile sem sobreposição. |
| 12 · nomes em dados | [parcial] | Há strings de nomes/títulos diretamente em `NexusBuildingCatalog`, `TowerRules` e outros scripts. Exige catálogo de conteúdo separado sem quebrar IDs/saves. |
| 13 · toque/mobile | [pendente] | `ExpeditionController` lê WASD/setas para movimento manual. Não foi localizada validação de safe area/48 dp nem build Android; botões de UI existentes não provam paridade completa. P03 ainda não disponível. |
| 14 · congelamento | [validado] | Nenhuma mecânica criada ou expandida neste pedido. Itens N01–N24 são pendências, não plano de execução autorizado. |
| 15 · dependências | [parcial] | Nenhum pacote adicionado aqui. Compatibilidade Android e registro histórico de todas as dependências ainda precisam de validação. URP segue isolado. |

## Riscos antes de lançamento

- **Regras divergentes e texto enganoso:** resolver D01–D09 em tarefas delimitadas, com migração/testes. “Teste passou” pode somente preservar uma regra antiga (D01/D02).
- **Regressão de save/replay:** dados persistidos exigem preservação de IDs/enums e comportamento versionado. Não rodar testes usando a campanha do jogador.
- **Desempenho ainda não aceito:** E04 registra 1.053 draw calls, 674 SetPass e pico de 861.664 bytes/frame no Editor 640×480 com dois heróis. São medições anteriores e locais, não 1080p em GTX 1060 nem prova de 60 FPS.
- **Arte ainda parcial:** mãos, roupas, animações, biblioteca completa de módulos e cenários não têm aprovação de lançamento. URP só foi testado em fatia isolada.
- **Plataformas e interface:** PC não equivale a Android; faltam build, toque, safe area e medições representativas em celular.
- **Distribuição/propriedade intelectual:** fonte Word contém imagens de referência privada. Não colocar no build; revisar também o conteúdo de futuros ZIPs de distribuição. Registro de licenças está pendente.
- **Escopo indefinido de rede:** invasões entre contas não cabem automaticamente na premissa offline atual.

## Checklist desta auditoria

- [validado] Documento localizado e conteúdo lido; hash registrado.
- [validado] Referências visuais incorporadas inspecionadas sem importação para `Assets`.
- [validado] Matriz inicial com localizadores da fonte e evidências de código/testes.
- [validado] Divergências explícitas e requisitos novos separados dos legados.
- [validado] Diretrizes de produção avaliadas sem declarar conformidade integral.
- [validado] Nenhuma alteração de código, arte, save, versão, pacotes ou ZIPs por esta tarefa.
- [parcial] Auditoria estática/documental; não é teste exaustivo de gameplay ou aprovação visual.
- [pendente] Execução de todas as suítes independentes e regressão completa de migração/replays em tarefa própria.
- [pendente] Capturas atuais multirresolução, testes Android e benchmark no hardware-alvo.

Save conferido: `0159D5E9054CAEE6938DD09E991F7278FB6BD8F33EDE27370480E698763569A4`.
Backup conferido: `9CA011AAFAB1ADACEC293FBD0B028164A3564875E9F22EF2225A0AC7E72C7B24`.

## Como conferir em cinco passos

1. Abra a fonte Word e confira nome/hash com a seção inicial; não é necessário substituir ou editar o arquivo.
2. Leia D01–D10 para as divergências já localizadas no código.
3. Consulte M01–M23 e N01–N24 para separar legado, reformulações e requisitos não demonstrados.
4. Abra os links E01–E06 para verificar o que os testes/relatórios realmente cobrem e suas limitações.
5. Escolha uma correção ou auditoria delimitada para a próxima tarefa; atualize esta matriz com teste, versão e captura quando houver nova evidência.

## Manutenção do relatório

Ao alterar a fonte, guardar seu hash anterior no histórico e revisar conflitos antes de codificar. Ao atualizar um estado, registrar teste/fixture, versão, resultado e captura quando visual. Ausência de erro de compilação não promove um requisito visual ou de gameplay a validado. Requisitos gráficos devem ser encaminhados ao responsável pelas pastas protegidas.
