# Filtro individual → família

## Causa e correção

`NexusEquipmentInventoryUI.CycleEquipmentSubtype` contava os valores de
HeroWeapon/HeroArmor. `MatchesEquipmentFilter` comparava o valor individual;
`EquipmentSubtypeCaption` usava o nome específico. Os três pontos agora
delegam à projeção `EquipmentInventoryFilter` (NextSubtype / Matches / Caption).

Fonte única do agrupamento: `EquipmentTaxonomyRules.Family`, sem alterar JSON
da taxonomia. O ciclo usa WeaponFamily / ArmorFamily existentes e retorna a
Todos; mudar de categoria limpa o subtipo. Não há estado novo no save.

| Categoria | Antes (sem Todos) | Depois (sem Todos) |
|---|---:|---:|
| Armas | 56 armas específicas | 11 famílias |
| Armaduras | 22 variantes específicas | 11 famílias |

Espada agrupa 16 modelos; Adaga inclui Kukri e Seax. Funda e Zarabatana
continuam em Arco conforme a taxonomia já existente. Não foi reinterpretada
a categoria dos itens nem sua compatibilidade com arma guardada.
`FAMILIAS.csv` lista todos os membros por família, gerado pelo teste de domínio.

## Verificação

- O teste V088 de domínio percorre o ciclo completo e cada item do catálogo,
  verifica os rótulos/locales, IDs, ausência de mutação do save e sentinela Todos.
- O teste V088 PlayMode usa os botões reais, alternando mouse/toque simulado,
  compara as linhas visíveis/ativas com a projeção completa e verifica o reset
  de categoria, detalhes específicos e tamanho dos controles nas capturas.
- V079 continua exercitando todas as 57 entradas (incluindo None) no Equip real
  do slot guardado, recusas, porte, mensagens, ownership e migração.
- A expectativa antiga de V070 foi ajustada para família, não arma exata.

Primeira tentativa gráfica percorreu as famílias e capturou os filtros, mas
falhou ao clicar Katana fora do viewport. Era um erro do teste: o deslocamento
manual usado nele não tornou o botão visível. O teste corrigido usa o detalhe
da Espada Curta, visível no viewport, sem dispensar raycast/checagem de camada.
O teste ainda exige Katana, Espada Curta e Wakizashi na lista de Espada.
Não foi alterado o ScrollRect do jogo para acomodar essa fixture.

Resultados finais e limites em TESTES.md/CHECKLIST.md. Capturas não certificam
dispositivo real, revisão artística global nem FPS do player.
