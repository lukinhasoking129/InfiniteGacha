# Conteúdo ainda compilado em C# — v0.46.0

Esta versão extraiu os catálogos existentes sem redesenhar regras. Os pontos abaixo continuam dependentes de código; não são anunciados como criação de conteúdo inteiramente por dados.

| Área | Ainda em C# | Consequência |
|---|---|---|
| Construções | `NexusBaseRules` mantém tamanho/expansão da praça, anexação, fusão, pré-requisitos especiais e comportamento de portas; `NexusBuildingDefinition.BenefitAt` mantém parte das fórmulas. | Novo edifício genérico de produção/capacidade funciona por JSON; um novo tipo com ação exclusiva exige regra/apresentação adicional. |
| Habilidades | `HeroSkillRules` mantém efeito mecânico por categoria/nome e limites de slots; `SkillCombinationRules` mantém algoritmo, profundidade e gramática de fusão procedural. | Nova receita JSON funciona quando seus efeitos cabem nas categorias existentes; uma mecânica inédita exige código. |
| Classes | `HeroClassRules` mantém seleção por atributos/função, crescimento e validações condicionais. | Nomes/fragmentos vêm de dados, mas nova lógica de classe exige código. |
| Equipamentos | `EquipmentTaxonomyRules.ApplyVariantCombatProfile` e regras de dano/alcance/desgaste ainda usam condições por família/arma; os enums legados são estáveis. | Nomes e taxonomia são editáveis; família inteiramente nova ou efeito inédito não é só dado. |
| Materiais | `RankedMaterialKind` e regras de receita/recompensa ainda fixam o universo de IDs de material. | Rank/nome/ordem podem mudar no JSON, mas adicionar um material arbitrário requer ampliar o enum e as rotas de obtenção. |
| Missões | `TowerRules.ChooseMapScale`, `PhaseCountForFloor`, transições de fluxo; `MissionObjectiveRules.TargetFor` e condições de vitória; parte dos textos especiais e seleção procedural de inimigos permanecem em C#. | Biomas, objetivos existentes, arcos e andares especiais são parametrizados, mas novo tipo de objetivo exige simulação nova. |
| Economia | Custos de invocação, faixas principais, curva de EXP, capacidades e recompensas centrais vêm de `balance.json`. Custos de ações especializadas, fórmulas de combate, preços de presentes, distribuição de dungeons e alguns limiares de pity ainda são literais. | Ajuste global coberto; balanceamento completo ainda não é data-only. |
| Localização | `nameKey`/`descriptionKey` e equivalentes foram reservadas; a UI ainda mostra o texto `name`/`description` no JSON ou strings antigas. | P17/P18 não estão implementados: nenhuma troca de idioma em runtime é prometida. |

Os identificadores numéricos usados pelos saves não foram renumerados. `NexusBuildingType.Custom` + `contentId` permite a construção adicional, mas a taxonomia de outros domínios ainda usa enums legados. Não remover nem reordenar IDs publicados sem migração explícita.

O esquema JSON v1 não tinha um esquema de arquivo anterior para converter. O carregador rejeita uma versão desconhecida sem apagar saves. Em versões futuras, a migração de catálogos e a fixação de um snapshot/versão de balanceamento por replay precisarão ser implementadas antes de trocar regras publicadas; alterar probabilidades no JSON atual muda a simulação futura mesmo preservando a seed.
