# Matriz de conformidade — mecânicas × código

## Adendo v0.66.0 — legibilidade das recusas e eventos

R-117/R-119: a regra de consentimento não mudou. Cards de Heróis/Equipe e
Preparar mostram exigência conhecida antes da tentativa, atual/alvo/ação;
Fora de Controle reconstitui DemandSummary dos dados vivos em vez de razão
genérica. V066DomainChecks cobre quatro predicados, valores atualizados,
vários heróis e registros sem lista de rebeldes. V066PlayModeChecks cobre
clique/toque simulado, cards, atalho de presente e texto em PT/EN/pseudo.
Rival continua exigindo ausência viva; separar equipe não resolve a recusa.
Este adendo **não** declara toda a mecânica social do documento concluída.

P17 existente é compartilhado por TemplateTextService. Campanha, Nexus e
missões possuem templates source/display; texto histórico permanece nos
replays. Inventário completo de locais detectados/limites em
`../0.66.0/INVENTARIO-TEXTOS.csv` e `../0.66.0/TEXTOS.md`.
Evidências: `../0.66.0/CHECKLIST.md`, `../0.66.0/SUITE.md`, capturas reais
Windows em `../0.66.0/`. Não reescreve o CSV histórico nem incorpora suas
alterações preexistentes. Android/iOS [não validado em dispositivo].

Auditoria documental de 24/09/2026, branch `feat/matriz-conformidade-atomica`, base executável **v0.45.3**. A matriz completa, com 315 requisitos `R-001` a `R-315`, está em [CONFORMIDADE.csv](CONFORMIDADE.csv). Nenhum script de gameplay, save, asset visual ou configuração de render foi alterado por esta auditoria.

## Fonte, método e limite de prova

- Fonte: `Docs/Source/Mecanicas_a_gerar.docx`, 4.729.478 bytes, SHA256 `2F34ED65E5E1943D1258EA6FD139A30E1BE4390FD4F1F3A3C1BF1D63BBA2419D`. O DOCX é privado e fica fora do Git e do build.
- Foram lidos 283 nós de parágrafo XML (`//w:body//w:p`), dos quais 251 têm texto; parágrafos vazios, rótulos duplicados e legendas de imagem não foram artificialmente contados como requisitos. As 11 imagens embutidas foram inspecionadas como referência privada. `Pnnn` na coluna requisito é o índice do parágrafo XML, **não** número de página; se o DOCX mudar, os localizadores devem ser recalculados.
- A classificação compara a especificação, inclusive revisões posteriores dentro do próprio DOCX, com os arquivos presentes na branch. Termos sinônimos foram pesquisados: Nexus/Centro da Cidade/Praça/Sala de Espera; síntese/conversão; memorial/Salão de Memórias; replay/regeneração; portão da Torre/Portão Dimensional. Ausência significa **não localizado no código inspecionado**, não prova matemática de inexistência em qualquer recurso futuro.
- `IMPLEMENTADO`: a regra delimitada tem caminho de código verificável e há cobertura de teste indicada quando localizada. `PARCIAL`: parte existe, mas há fluxo incompleto, ambiguidade de alcance, teste insuficiente ou aceite visual pendente. `AUSENTE`: não foi localizado caminho correspondente após busca por sinônimos. `CONFLITANTE`: regra implementada é explicitamente diferente da revisão do documento.
- A coluna `teste` cita teste **existente**, não uma execução feita agora. `sem teste específico` evita atribuir cobertura que não foi demonstrada. Testes históricos da v0.45.3: [suite-results.json](../0.45.3/suite-results.json) registra 23 execuções com saída zero; as [notas da v0.45.3](../../RELEASE_NOTES-v0.45.3.md) registram 697 verificações históricas e build Windows sem erro/aviso. Esta auditoria **não** reexecutou Unity/Play Mode nem validou visualmente a experiência em jogo. Os estados da matriz não são garantia de runtime, Android ou desempenho.

## Resumo por bloco

| Bloco | Total | Implementado | Parcial | Ausente | Conflitante | Leitura principal |
|---|---:|---:|---:|---:|---:|---|
| A Base/Construções | 57 | 22 | 8 | 23 | 4 | A revisão da Praça, seções, interiores, banho/saguão, conversão e memorial ainda não foi incorporada. |
| B Heróis/Estrelas/Classes | 27 | 14 | 8 | 4 | 1 | Caps/EXP existem; opções adiáveis de classe ★3 e trabalho civil com EXP faltam. |
| C Habilidades | 22 | 9 | 13 | 0 | 0 | Núcleo combinatório existe; duração, efeitos de toda skill e aprendizagem específica precisam cobertura. |
| D Social/Mental | 24 | 6 | 13 | 4 | 1 | Recusa/conflito/desespero existem; morte na dungeon diária conflita e incentivos sociais não estão completos. |
| E Combate/Morte | 28 | 10 | 18 | 0 | 0 | Sangramento, quase morte e alcance têm código; montarias, veneno, NPCs e apresentação permanecem parciais. |
| F Torre/Missões | 30 | 10 | 13 | 4 | 3 | Replays, arcos e pistas existem; chefe do 20 e Pedra da Regeneração contradizem a regra atual. |
| G Dungeons | 27 | 9 | 8 | 9 | 1 | Os cinco biomas diários existem; expedição autônoma, Masmorra interna/semanal e Pedra de Advento faltam. |
| H Artesanato/Economia/Itens | 39 | 18 | 16 | 4 | 1 | Crafting e carga existem; receita intermediária e Pedra do Espírito faltam. |
| I Pesquisa/Magia | 20 | 12 | 7 | 0 | 1 | Três trilhas e edifícios arcanos existem; revisão P186 da pesquisa conflita com bônus atual. |
| J Multiplayer/Portão/Navio | 9 | 0 | 1 | 7 | 1 | Portão Dimensional, PvP, proteção inicial e Navio Voador não existem como sistemas. |
| K Invocação/Gacha | 10 | 8 | 1 | 0 | 1 | Modelos de invocação e avanço baixo existem; classe ★3 escolhível conflita. |
| L UI/Visual | 22 | 3 | 18 | 1 | 0 | Há UI e testes de fumaça, mas o documento pede aceite visual que a leitura estática não comprova. |
| **Total** | **315** | **121** | **124** | **56** | **14** | Contagens são de itens, não porcentagem de jogo concluído. |

## Confirmações solicitadas

| Recurso | Resultado na branch | Linhas da matriz |
|---|---|---|
| Câmara de Conversão | **AUSENTE**; enum de edifícios e catálogo não a incluem. | R-057 |
| Pedra do Espírito | **AUSENTE** como material/saída de conversão. | R-253, R-254 |
| Pedra de Evolução Intermediária para ★2→★3 | **CONFLITANTE**; o código consome Pedra Baixa também nesta transição. | R-252 |
| Casa de Banho | **AUSENTE** como anexo e efeito. | R-029, R-038 |
| Saguão | **AUSENTE** como anexo, efeito e entrada para replay. | R-030, R-039, R-182 |
| Instrutor no Campo de Treino nível 3 | **AUSENTE** como cargo/regra específica. | R-053 |
| Pedra da Regeneração | **AUSENTE**; chefe hoje pode ser rejogado pela regra geral, conflito com a restrição nova. | R-180, R-249 |
| Salão de Memórias | **AUSENTE** como construção/recuperação de equipamento; há texto memorial, que não equivale à função pedida. | R-054, R-055 |
| Pedra de Advento | **AUSENTE** como recompensa de Masmorra interna. | R-212 |
| Masmorra semanal | **AUSENTE** como atividade distinta. | R-215 |
| Andar 20: monstro único por save | **CONFLITANTE**; há narrativa de defesa contra mortos-vivos. | R-184 |
| Andar 20: três equipes/deploy temporizado | **CONFLITANTE** com o único gate multiequipe explícito atual, o andar 10 com duas equipes. | R-186 |
| Andar 20: estátua que remove imunidade e bênção | **AUSENTE** como regra encadeada do confronto. | R-187 |
| Portão Dimensional | **AUSENTE**; não confundir com o Portão do Espaço-Tempo da Torre. | R-278 |
| Proteção do iniciante até o andar 40 em invasão | **AUSENTE**; o trecho P269 termina em dois-pontos e a regra adicional está em imagem. | R-279 |
| Navio Voador | **AUSENTE** como receita e transporte. | R-282, R-283 |
| Títulos/feitos (“Assassino de Dragões”) | **AUSENTE** como aquisição e efeito persistido. | R-188 |

## Quinze lacunas prioritárias

1. **Praça e conta:** substituir Centro pela Praça e separar nível da Sala de Espera sem perder progresso (R-031–R-036, R-276).
2. **Andar 20:** reconciliar missão existente com monstro único, três deploys, imunidade/estátua (R-184, R-186–R-187).
3. **★2→★3:** Câmara de Conversão, Pedra do Espírito, Pedra Intermediária e migração de heróis promovidos (R-057, R-252–R-254).
4. **Escolha de classe ★3:** três ofertas adiáveis no lugar da atribuição automática (R-082–R-084, R-293).
5. **Dungeon diária segura:** P215 pede retorno após derrota, enquanto o assentamento de morte é geral (R-127).
6. **Replay de chefe:** Pedra da Regeneração exigida para jogar novamente; assistir no Saguão é distinto (R-180–R-182, R-249).
7. **Exploração delegada:** verba, duração, foco, regiões, Masmorra interna e Pedra de Advento substituem a missão ativa atual (R-204–R-214).
8. **Pesquisa de instalações:** P186 substitui bônus de eficiência por desbloqueios/customizador (R-274).
9. **Movimento de anexos:** hoje move um edifício; documento exige transação espacial do conjunto (R-046).
10. **Alojamento detalhado:** segundo andar, 40–50 vagas no nível 3, atribuição por piso e conforto têm regra incompleta (R-013, R-042–R-050).
11. **Salão de Memórias:** registro 3D/relicário e recuperação condicional de equipamento morto (R-054–R-055).
12. **Casa de Banho e Saguão:** anexos, efeitos mentais e integração de replay (R-029–R-030, R-038–R-039).
13. **Treino nível 3:** duração solo, arena de duelos e instrutor requerem revisão consistente (R-051–R-053, R-103).
14. **Masmorra semanal:** atividade própria após o 20, sem confundir diária, exploração ou missão diária (R-215).
15. **Aceite visual/UI:** retratos, carta virável, chão, câmera, HUD e animação precisam capturas atuais e revisão humana (R-294–R-315).

## Riscos e dívida técnica medida

- **Tamanho (linhas físicas, `Get-Content`, código da branch):** `NexusWorldView.cs` 2.325; `MissionSimulation.cs` 1.981; `ExpeditionArenaView.cs` 1.767; `ProceduralAvatarFactory.cs` 1.088; `NexusFacilitiesUI.cs` 1.068; `TowerRules.cs` 1.047; `NexusBaseRules.cs` 1.034; `EquipmentGachaRules.cs` 991; `HeroSkillRules.cs` 888. Esses números não são medidas de complexidade ciclomática.
- **Responsabilidades misturadas:** `NexusWorldView` reúne cenário procedural, câmera, seleção e habitantes (por exemplo linhas 640–722, 824, 1218, 1455, 1816); `MissionSimulation` reúne IA, movimento, objetivos, dano, status e equipamento (linhas 667, 1056, 1141, 1285, 1344, 1610, 1678); `ExpeditionArenaView` reúne cena, câmera, HUD e interação; `NexusFacilitiesUI` concentra fluxos de várias instalações. Qualquer alteração nessas classes pede teste cirúrgico e evita reformatar o arquivo inteiro.
- **Texto brasileiro embutido em regra:** busca heurística por literal C# com caractere acentuado encontrou **1.754 linhas** em `Assets/Scripts`, das quais **1.169** em arquivos `*Rules.cs`; não são contagens de strings únicas. Exemplos: `NexusBuildingCatalog.cs:150–221` (nomes de instalações), `TowerRules.cs:215–279` (arcos/narrativa), `MissionSimulation.cs:641–663` (ordens) e `AdvancementRules.cs:18` (texto de requisitos). Isso dificulta renomear mundo e localizar sem tocar regras.
- **Fonte mutável:** o DOCX não está no Git por privacidade. A rastreabilidade depende do hash acima; se o dono o substituir, revisar IDs e estados.
- **Conflito de escopo offline/online:** P268–P280 descrevem PvP e navio, enquanto as diretrizes atuais definem jogo offline. Não acrescentar serviço ou dependência de rede apenas por constar no documento.
- **Qualidade de prova:** testes de domínio históricos não substituem um Play Mode atual, inspeção de save real, captura de UI nas proporções exigidas ou sessão de combate. Números de FPS não foram medidos nesta auditoria.

As contradições internas e propostas **aguardando aprovação do dono** estão em [DOCUMENTO_LACUNAS.md](DOCUMENTO_LACUNAS.md) e [Docs/Decisions.md](../Decisions.md). As propostas não autorizam mudanças no jogo.

## Adendo de implementação — v0.59.0 / 28-09-2026

O quadro acima e o CSV continuam sendo o levantamento histórico v0.45.3.
Este adendo trata somente da revisão de base solicitada. Não recalcula os
315 estados nem transforma captura simulada em certificação de aparelho.
Execução final: [checklist v0.59.0](../0.59.0/CHECKLIST.md) e
[suite-results.json](../0.59.0/suite-results.json).

| Requisitos | Situação atual / evidência | Cobertura |
| --- | --- | --- |
| R-031–R-035 | Praça/XP/maioria/conta e portão: `SettlementRules.cs:54`, `:73`, `NexusWorldView.Buildings.cs` | `V059DomainChecks.Plaza`, capturas nv.1–10 |
| R-036, R-276 | Seções físicas conectadas e portão selado; sem interiores verticais nem viagem: `SettlementRules.cs:92`, `NexusWorldView.Settlement.cs:78` | `Plaza`, `V059PlayModeChecks.CheckSectionPointer` |
| R-029–R-030, R-038–R-039 | Banho/Saguão anexos e efeitos reais +2 moral/-3 estresse no nv.1; melhoram por nível: `DormitoryRules.cs:175` | `NeedsAndDeterminism`, `Complexes` |
| R-040–R-041, R-045, R-047 | Comida por piso/ofício e qualidade por nível: `DormitoryRules.cs:145`, `:209`, `:227`. Duas categorias de prato, não catálogo culinário completo | `Dormitories`; aba Alimentação em PC/TouchSim |
| R-042–R-044, R-050 | Capacidade 45/pisos/alocação/concentração: `DormitoryRules.cs:92`, `:164`. Interiores são gestão, não ambientes 3D | `Dormitories`; atribuição por clique real |
| R-046 | Movimento/giro atômicos e conservação dos trabalhadores na fusão: `NexusBaseRules.Settlement.cs:72`, `:102`, `:110` | `Complexes`; ghost/cancelamento/movimento a outra seção |
| R-048 | Parcial: camas/sofás por qualidade; não posicionamento livre de mobiliário 3D | `TrySetFurniture`, aba Conforto |
| R-049 | Política por origem/facilidade/seção: `DormitoryRules.cs:117`, `NexusWorldView.Settlement.cs:117` | `Dormitories`, `NeedsAndDeterminism`, aba Acesso |
| R-274 | Pesquisa de Performance desbloqueia catálogo/customizador na coorte nova; legacy/replays não recebem regras retroativas | `Plaza`, `Complexes`, golden P02 |
| R-182 | Parcial: Saguão abre arquivo de replay; ainda sem moradores assistindo juntos em cena | aba Saguão / `OpenLoungeReplays` |
| R-057 | Câmara de Conversão continua ausente, dependência P05. Não foi criada função apenas descritiva | [pedido](../Requests/base-v059-graphics-p05.md) |

Migração é aditiva (envelope 43, esquema de base 1), conserva construções/IDs,
e inspeciona clones do save pessoal/backup sem gravá-los. O ganho de materiais
de construção sobe 50% na coorte nova; economia histórica não certifica esse
balanceamento. Acabamento artístico de seções/anexos e pisos visitáveis
continuam parciais. Caminhos gráficos protegidos não foram editados.

## Adendo de implementação — v0.60.0 / P05

Não substitui o CSV histórico v0.45.3 nem as alterações preexistentes do dono.
Evidências atuais em [checklist](../0.60.0/CHECKLIST.md), [calibração](../0.60.0/calibration.csv)
e [revisão de capturas](../0.60.0/REVIEW.html). Regras de progressão usam coorte
1; ganhos já obtidos não são recalculados. Envelope 44 evita downgrade de itens.

| Requisitos | Situação / evidência atual | Cobertura |
| --- | --- | --- |
| R-051 | Bloqueio de cura acelerada para alunos atribuídos/solo físico no Campo nv.3+, incluindo recuperação autônoma: `TrainingFacilityRules.cs:16`, `MagicFacilityRules.cs` | `V060DomainChecks.Training` |
| R-052–R-053 | Instrutor e duelo funcionais no nv.3: `TrainingFacilityRules.AssignInstructor`, `HeroRelationshipRules.TryDuel`; arte/encenação de arena parcial | `Training`, PlayMode seleção/consentimento |
| R-057, R-254 | Câmara anexa e conversão irreversível em Espírito básica: `ConversionRules.cs:9`, `:26`; favoritos/equipes/itens protegidos | `Conversion`, confirmação por ponteiro |
| R-062 | ★1 nv.9 23/11/21/21 produzido por oito subidas reais | `Calibration` / CSV |
| R-063, R-068–R-070, R-072 | Caps e classes baixas no fluxo novo, classe ≠ função, crescimento e efeitos de classe reais; classes antigas preservadas | `Calibration`, `ClassChoices`, golden histórico |
| R-073–R-074 | Três candidatas por trajetória/armas/atributos/skills; cobertura de cada tipo de arma. Diversidade estética/todas as combinações ainda não certificadas | `Edges`, escolha/adiamento por ponteiro |
| R-099–R-100 | Recursos/grupo/limite até quatro; inferiores não refinam, limiar nv.4+ exige pares/superiores/combate. Compatibilidade mantém resolução probabilística existente | `Training`; testes históricos |
| R-238, R-288 | Síntese /2, teto dois por atributo, uma EXP por estrela; preparo primário talentoso 5–6, sem talento até três | `Calibration`, `Training` |
| R-252–R-253 | Intermediária = Avanço Menor + Espírito, consumida em ★2→★3 com Salão conectado | `Conversion`, `Edges` |
| R-293 | Selecionar três opções ou adiar; opções podem mudar por época determinística. Sem reset de nível ou função | `ClassChoices`, PC/TouchSim |
| R-071, R-285 | Parcial: preservada relevância de herança/self-skill e bônus de classe; não há matriz completa comprovando aquisição de todas as skills por toda classe | testes históricos / síntese |

Avisos usam eventos tipados de aprendizagem e combinação após ID final da skill;
os ingredientes da fusão são consumidos pelas regras existentes. Texto procedural
legado ainda pode aparecer em PT-BR na UI inglesa. Loop de preguiça/medo sem
síntese continua pendente; consequências mentais existentes não equivalem à regra
completa. Arte da Câmara/duelo/instrutor está em pedido gráfico separado.
Android/iOS [não validado em dispositivo]. Economia/mortalidade 1–100 com a nova
curva não é certificada pelos golden econômicos históricos.

## Adendo de implementação — v0.61.0 / P06

Não substitui nem corrige o CSV histórico modificado antes desta tarefa.
Evidências atuais: [checklist](../0.61.0/CHECKLIST.md),
[economia medida](../Economy/DUNGEONS-v0.61.0.md),
[resultados da suíte](../0.61.0/suite-results.json).
Envelope 45/coorte dungeon 1; snapshots anteriores conservam as regras.

| Requisitos | Situação / evidência atual | Cobertura |
| --- | --- | --- |
| R-197, R-200 | Cinco tipos preservados; identidade do material muda por dia UTC, rank fixo e teto de quatro gemas compartilhado com farm | `V061DomainChecks.Rotation`, `Economy` |
| R-202–R-203 | Grupo reservado em farm periódico, sem remover ofício; outro grupo pode jogar a Torre, crédito idempotente e catch-up limitado | `Farm` / aba Farm por ponteiro |
| R-204–R-208 | Carteiras individuais em escrow, marco de dez andares/uso único, foco e duração ampliada pela informação conhecida | `Exploration` / aba Exploração |
| R-209–R-210 | Retorno vazio/raro possível, viagem sem câmera; relatório persistido por herói e devolução do saldo | amostra de 240 seeds / relatório real PC/TouchSim |
| R-211–R-213 | Descoberta e resolução abstrata de Masmorra interna; ouro, joia, gemas, equipamento e Advento reservada para futuro | `Exploration`, `Migration`; captura de tesouro gerado pelas regras |
| R-214 | Parcial: regiões adjacentes e custo de caminhada; não há mapas 3D interligados visitáveis nesta entrega | `ExplorationDelegationRules.Complete` |
| R-215 | Semanal distinta após o 20, rotação por semana UTC, mais depósitos e teto separado de vinte gemas | `Rotation`, `GatheringBots`, entrada por ponteiro |
| R-195–R-196, R-201 | Preservados fauna, coleta e caça existentes; dificuldade acompanha rank do material. Diversidade integral de comportamentos autônomos não certificada | testes históricos e bots de coleta |

Morte em diária/semanal da coorte nova retorna à base, conforme este pedido;
a exceção não alcança a Torre nem replays antigos. Pedra de Advento não pode
ser consumida em fabricação/alquimia, não possui efeito inventado. Pedras
de atributo, cozinha e recompensas integrais de replays foram preservadas.
Limites novos de gemas não resolvem a fonte ilimitada da Torre repetível;
esse conflito está registrado em Decisions. EN tem revisão humana pendente.
Android/iOS [não validado em dispositivo]. Consulte CHECKLIST para o estado
final das execuções, sem inferir validação a partir desta descrição.

## Adendo v0.76.0 — Motivos de retorno offline

Agenda integra os contratos existentes com metas diárias/semanais por data
UTC, sequência de visita recolhida e Códice sobre o journal existente. Evento
original do primeiro arco em JSON e métricas locais opt-in com exportação CSV.
Não confundir metas com dungeons: coleta diária e masmorra semanal continuam
suas atividades/regras. Formato save 46; módulo novo aditivo/versionado.
Calibração é consumo de relatórios P21, não nova simulação ou estimativa de
retorno real. Estado detalhado e limites: ../0.76.0/CHECKLIST.md e
../Economy/RETENCAO-v0.76.0.md. Não muda a classificação histórica de outros
requisitos desta auditoria, nem certifica aparelho ou produção de arte.

## Adendo v0.79.0 — R-156 / arma compacta de arremesso

Chakram e Grimório agora aceitam o slot de reserva pelo catálogo de porte.
As 57 entradas (56 armas + sentinela) são exercitadas pelo Equip real,
filtro e recusa sem mutação em V079DomainChecks. Futuras entradas Thrown
compactas são verificadas no validador de build. Não trata de recuperar um
projétil lançado nem modifica as regras de ataque; o CSV histórico não é
reclassificado integralmente. Evidências e limites em `../0.79.0/`.

## Adendo v0.98.0 — consulta e gestão de equipes

Equipes possui acesso próprio sem depender da coleção; consultar outro grupo
não o ativa. Preparar segue a equipe oficial e preserva a origem da atividade.
Função manual, liderança/sugestão, renomeação, candidatos, avisos e comparação
usam os serviços existentes. Remoção informa a liberação dos mesmos itens;
nenhuma nova equipe, posição tática, sinergia ou fórmula foi adicionada.

Consultas usam projeções; IsTeamLockedReadOnly compartilha o predicado oficial
sem limpar recusas atendidas. Formato46 mantido e campo de preferências aditivo.
Domínio401, fluxos62, robustez424 e matriz15.566 aprovados; regressão direcionada
20/20,505-base/golden e FTUE novo PC/toque aprovados. A suíte histórica118 foi
executada com116 aprovações naquela fonte: fixture V098 corrigida/retestada,
Ajustes global preexistente permanece pendente. Não reclassifica o CSV histórico
inteiro nem certifica performance/aparelhos. Fonte final, capturas, build e
limites por evidência em `../0.98.0/CHECKLIST.md` e `../0.98.0/TESTES.md`.

## Adendo v0.98.1 — revisão de apresentação, aceite parcial

Retratos/vagas, equipamentos2×2, indicadores de condição, rodapé único,
ações separadas e consulta comparativa foram integrados sem regras novas.
Domínio425, fluxos62, robustez425 e contratos headless adicionais aprovados.
Preview gráfico479;13 capturas da fonte anterior às correções das linhas.
Matriz final interrompida pelo guarda de memória; não é aprovação visual
integral. Build/performance/dispositivos permanecem separados. A rodada
histórica headless é documentada em0.98.1/TESTES.md ao terminar; não
reclassifica o CSV da auditoria ou métodos gráficos omitidos como aprovados.

Resultado final parcial: histórica headless113 planejados/4 tentados/3
aprovados/1 parada de segurança. Ajuste final da ordem das setas e teste de
raycast pendentes de compilação/execução; aprovação anterior de callback não
certifica o clique frontal. Detalhes e hashes em0.98.1/TESTES.md.
