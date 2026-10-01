# v0.70.0 — Equipar pela ficha, filtros e materiais

Status: código integrado e compilação gerenciada aprovada; validação completa
de gameplay/build e aceitação visual pendentes. Save schema 46 mantido.

## Mudanças

- Ficha de herói em qualquer equipe abre o mesmo arsenal de Preparar para arma
  e armadura. Não altera qual equipe será enviada à missão.
- Prévia executa as regras existentes em cópias: FOR/INT/VIT/AGI antes/depois,
  delta em destaque, confirmar/cancelar; inclui empunhadura, mão secundária e
  estado mental. Mudança de estado enquanto a prévia está aberta exige revisão.
- Seletor passa a confirmar remoção/troca também em Preparar. Missão em andamento,
  herói livre pela ficha e equipamento de outro dono continuam bloqueados.
- Itens dividido em Equipamentos/Materiais. Subtipo fica destacado/ativo após
  categoria, reaproveitando integralmente o filtro existente.
- Materiais mostra estoque possuído completo, agregado por identidade, mais
  recursos gerais, com filtros tipo/rank/uso e receitas/uso futuro. Não mistura
  suprimentos de construção com ingredientes ranqueados.
- Ouro explica capacidade de coleta e excedente preservado; botão abre detalhes
  e leva ao Arsenal/Oficina. Corrigida omissão do catálogo: o Armazém aposentado
  era o único com capacidade de ouro. Arsenal/Oficina agora +1.500/nível, sem
  ouro passivo, corte do saldo ou mudança no cálculo de recompensas.
- Textos novos PT-BR/EN por chaves; traduções EN aguardam revisão humana.

## Arquivos criados

Em `Assets/Scripts/`: `EquipmentChangePreview.cs`, `HeroPreviewPanel.Equipment.cs`,
`MaterialInventoryProjection.cs`, `NexusNavigationUI.EquipmentConfirm.cs`,
`NexusNavigationUI.Materials.cs`, `NexusNavigationUI.ResourceCapacity.cs`,
`NexusWorldView.ResourceLink.cs`, `GachaUI.ResourceCapacity.cs`, com metadados.

`Assets/Editor/V070DomainChecks.cs`, `V070PlayModeChecks.cs`, com metadados;
`Assets/Resources/Localization/Items/{pt-BR,en}.json`, com metadados;
`Tools/CheckItemsData.ps1`, `Tools/ValidateItemsDetails.ps1`;
`Docs/0.70.0/CHECKLIST.md`, `Captures/README.md` e evidências de validação.

## Arquivos modificados

`Assets/Scripts/{GachaUI,HeroPreviewPanel,NexusEquipmentInventoryUI,
NexusEquipmentSelectionUI,NexusNavigationUI,NexusBuildingCatalog}.cs`;
`Assets/Scripts/Localization/GameText.cs`;
`Assets/Resources/Content/v1/buildings.json`;
`ProjectSettings/ProjectSettings.asset` (somente versão);
`Tools/CompileHeroRosterManaged.ps1` (cache do handle/código de saída);
`README.md`, `Docs/Decisions.md`, `Docs/Visual-v044/CHECKLIST.md`,
`Docs/Localization/REVIEW.csv` e esta nota.

## Testes e limites

- 206 checks de dados/estrutura aprovados. Não executam gameplay.
- Runtime/Editor compilados por Roslyn da Unity: 0 erros, 0 avisos,
  retorno explícito 0. Não equivale a build/importação completa Unity.
- Testes escritos: prévia versus equip real, cancelar sem mutação, outras equipes,
  livres/missão/propriedade, duas mãos, estado mental, retirada, estoque/filtros,
  capacidade/coleta parcial e migração isolada. **Ainda não executados no Unity.**
- Suíte sem gráficos interrompida pela proteção de 80% de commit; pico registrado
  81%. Não repetida. PlayMode/capturas continuam suspensos; build não realizado.
- Nenhuma arte protegida/dependência nova; save pessoal/backup inalterados,
  SHA-256 registrado no checklist. InputManager.asset preexistente preservado.
- Golden master não atualizado: não foi executado para afirmar equivalência.
  A correção de capacidade é intencional; demais regras de equip/coleta mantidas.
- Riscos: disposição final, safe area/DPI, recaptura ao trocar e acesso profundo
  à construção precisam de PlayMode/captura. EN revisão humana pendente.
  Android e iOS [não validado em dispositivo].

Teste manual em cinco passos e evidências: `Docs/0.70.0/CHECKLIST.md`.
