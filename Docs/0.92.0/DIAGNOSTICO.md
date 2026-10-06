# REMAKE 02 — diagnóstico e referências

Data: 06/10/2026. Checkpoint anterior: `checkpoint-before-items-remake-v0920`
(commit 06b912d). Branch: `feat/items-remake-v0920`.

## Diagnóstico antes de alterar

A tela real histórica `../0.88.0/Captures/SwordVariants-1920x1080.png` foi
inspecionada. **Não é uma captura nova da v0.91.2.** Uma captura inicial atual
não foi executada: o host começou em 79% de memória comprometida e subiu
acima do limite seguro de 80%, bloqueando até o compilador. O dono escolheu
continuar com validação parcial. Nenhum app do dono foi encerrado.

- NexusEquipmentInventoryUI.cs e NexusNavigationUI.Materials.cs são arquivos
  de uma mesma partial **NexusNavigationUI**, não dois managers diferentes.
- Categoria/família/ordem e tipos/ranks/usos ainda eram botões cíclicos.
- ClearRows destruía todas as linhas a cada atualização; estoque maior = mais
  GameObjects, mesmo fora da viewport.
- Linha de item tinha rank, nome, vários atributos, status e botão gigante.
  Três faixas de botões tiravam prioridade da coleção.
- Equipados continuam em equipmentInventory. Slots do herói identificam o
  uso; personalHeroId identifica vínculo, NÃO propriedade física duplicada.
- MemorialRules transfere itens mortos para escrow; os perdidos na aniquilação
  não são estoque utilizável. A projeção não os ressuscita/recolhe.
- MaterialInventoryProjection já une rankedMaterials e recursos de construção,
  treino, essência, selos, núcleos e pedras de regeneração. Foi reaproveitada.
- Poções e bolsas têm fontes próprias (potions/cargoItems). Continuam na aba
  Equipamentos como categorias identificadas, sem somar doses com instâncias.
- EquipmentChangePreview já calcula antes/depois em cópias. Foi estendido com
  alcance de preparação calculado nas mesmas regras, também em cópia.
- EquipmentDetailsUI, HeroPreviewPanel e UiPopupLayer já existem. Continuam
  como destino de detalhes/ações; não foi criado um segundo sistema de equipar.
- EquipmentAppearanceView é preview UI 2D, não preview 3D. Variantes sem caso
  explícito caíam na mesma silhueta de cajado. Ícones novos distinguem famílias;
  um catálogo de arte única por arma continua fora desta implementação.

## Princípios de referências, sem copiar assets

| Referência | Tipo de fonte | Aplicação nesta tela |
|---|---|---|
| [Genshin — inventário](https://genshin-impact.fandom.com/wiki/Inventory) e [notas oficiais 5.1](https://genshin.hoyoverse.com/en/news/detail/126305) | Página comunitária de UI real + anúncio oficial; página comunitária bloqueou a nova leitura integral | Grade prioritária, categorias visuais, filtros persistentes; não copiar moldura/ícones |
| [Honkai: Star Rail — Inventory](https://honkai-star-rail.fandom.com/wiki/Inventory) | Descrição comunitária do menu real; acesso integral restrito nesta sessão | Separar coleção da identidade/atributos/ações do selecionado |
| [HSR — HoYoWiki materiais](https://wiki.hoyolab.com/pc/hsr/aggregate/material?crawler=Googlebot&lang=) | **Catálogo de navegador, NÃO captura do inventário do jogo** | Referência auxiliar de classificação; não usado como prova de UI in-game |
| [FFXIV — comparação](https://na.finalfantasyxiv.com/uiguide/equipment/equipment-compare/equipment_compare.html) | Guia oficial com capturas reais de comparação | Atual/candidato, deltas e estado antes de confirmar; aqui acessível por botão/toque, não só botão direito |
| [GW2 — inventário](https://wiki.guildwars2.com/wiki/Inventory_panel) e [Material Storage](https://wiki.guildwars2.com/wiki/Material_Storage) | Wiki oficial-hospedada, resultados indexados; acesso direto retornou 403 | Estoque organizado por categoria e quantidade, sem importar limites pagos/armazenamento daquele jogo |

Nenhuma imagem da referência foi baixada, inserida em Assets ou incorporada ao
build. A busca não certifica versões atuais de interfaces inacessíveis; a
revisão visual das referências completas continua parcial nesses casos.

Reconsulta em 06/10: guia oficial FFXIV e sua captura de comparação acessíveis;
GW2 continuou 403 no acesso direto, embora o índice descreva estoque por tipos.
O [guia HSR de equipamentos](https://clutchpoints.com/gaming/honkai-star-rail-guide-character-light-cones-relics)
foi lido como fonte suplementar da hierarquia atributos/efeitos, mas as imagens
Imgur retornaram redirecionamento bloqueado. É consulta de personagem/arma,
**não prova de captura recente da bolsa de itens**. Não tratar esse acesso
parcial ou o HoYoWiki de navegador como análise visual completa do inventário.

## Antes → candidato integrado (ainda sem aprovação visual)

Lista reconstruída → células recicladas de grade/lista.
Botões cíclicos → seletores diretos e chips removíveis.
Detalhes em cada linha → resumo sob seleção e modal com ações.
Materiais como texto → ícones por tipo, quantidade e consulta de receitas.
Estado único → preferências, seleção e scroll separados por aba.

O modo antigo foi preservado apenas para baseline isolado, com a flag de
validação `-items92Baseline`. Não é um modo normal ou um bypass de gameplay.
