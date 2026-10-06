# v0.92.0 — REMAKE 02 / Inventário de equipamentos e materiais

Data: 06/10/2026. **Candidato integrado com validação parcial, não release final
aprovado.** O dono autorizou continuar parcialmente após o bloqueio de memória.

## Mudanças

- Equipamentos e Materiais em abas próprias, busca, filtros diretos, chips,
  ordenação oficial por rank, grade/lista e consulta contextual.
- Localização obtida dos slots existentes do herói, incluindo arma guardada,
  vínculo pessoal, bolsas, pilhas de poções e escrow do Salão de Memórias.
  Não recolhe itens mortos nem torna itens perdidos utilizáveis.
- Ícones vetoriais originais por família/tipo, sem assets de terceiros.
- Consulta de atributos, condição e efeitos; comparação em cópia com deltas,
  alcance de preparação, ganhos/perdas e revalidação antes da troca.
- Materiais pela projeção oficial existente, sem somar recursos distintos nem
  inventar ranks. Receitas exatas de bolsa/pedras, usos configuráveis e origens
  já registradas; atalhos mantêm os bloqueios das instalações.
- Preferências independentes por aba: tamanho, campos, agrupamento, grade/lista,
  resumo recolhível, visualizações nomeadas, seleção e scroll.
- Células recicladas e atualização do resumo sem reconstruir toda a coleção.
  Nenhuma câmera/modelo/RenderTexture por célula. CanvasRenderer obrigatório
  no gráfico de ícone; não altera gráficos protegidos do kit de personagens.
- PT-BR/EN/pseudo pelo serviço existente; 159 traduções EN aguardam revisão humana.
- Save 46 mantido, campo de preferência aditivo; gameplay, RNG e regras de
  progressão não foram deliberadamente alterados.

## Arquivos

Criados em Assets/Scripts, com seus .meta:

- ItemInventoryPreferences.cs, ItemCollectionQuery.cs, ItemInventoryProjection.cs,
  ItemCollectionLayout.cs, ItemCollectionCell.cs, ItemIconGraphic.cs.
- ItemInventoryView.cs e partials .Chrome, .Collection, .Options, .Details,
  .Actions e .MaterialUses.

Criados em Assets/Editor, com seus .meta:

- V092DomainChecks.cs, V092PlayModeChecks.cs, V092PlayModeChecks.Captures.cs,
  V092InventoryRegression.cs.

Criados:

- Assets/Resources/Localization/ItemInventoryRemake/pt-BR.json e en.json,
  metadados de pasta e tabelas.
- Tools/CheckItemInventoryRemake.ps1, ItemCollectionSourceChecks.cs,
  TestItemCollectionSources.ps1 e ValidateItemInventoryRemake.ps1.
- Docs/0.92.0/{DIAGNOSTICO,CHECKLIST,TESTAR,PERFORMANCE,PRESERVACAO}.md,
  StaticChecks/result.json.
- Docs/Requests/items-remake-art-v0920.md e esta release note.

Modificados:

- Assets/Scripts/NexusEquipmentInventoryUI.cs,
  NexusNavigationUI.Materials.cs, EquipmentChangePreview.cs, GameSaveData.cs,
  Localization/GameText.cs, GachaUI.cs.
- Assets/Editor/V070PlayModeChecks.cs e V088PlayModeChecks.cs: regressões usam
  seletores diretos/projeção no modo novo, mantendo os cenários das regras.
- ProjectSettings/ProjectSettings.asset, README.md, Docs/Decisions.md,
  Docs/Localization/REVIEW.csv e Docs/Visual-v044/CHECKLIST.md.

Sem pacotes novos. Sem alterações desta tarefa em Assets/Art, Scripts/Visuals,
Tools/Blender, Tools/URP, shader ManhwaCharacter ou materiais protegidos.

## Testes e segurança

- **PASS 1.423 checks estáticos** de JSON, chaves/argumentos, metadados e
  invariantes de fonte. Não são 1.419 testes de gameplay nem prova de compilação.
- Compilação gerenciada bloqueada **antes de iniciar** pelo guard de 80%.
  Nenhum erro/aviso de compilação novo foi medido; não afirmar “zero avisos”.
- Testes de código puro, domínio, PlayMode, suíte histórica/golden P02 e build
  Windows preparados, **não executados nesta sessão**.
- Save pessoal, backup, DOCX e golden histórico com SHA-256 preservados.
  Não executamos gameplay sobre o save pessoal.
- Checkpoint anterior: checkpoint-before-items-remake-v0920 (06b912d).
  Branch: feat/items-remake-v0920. Checkpoint candidato: checkpoint-v0920-partial.

## Limitações e riscos

- Não há novas capturas antes/depois: o diagnóstico usa uma captura histórica
  real da v0.88.0, explicitamente identificada. Organização/legibilidade,
  touch targets físicos, truncamento e sobreposição ainda precisam do runner.
- Não há métricas novas de abertura/scroll/GC/FPS/player; runner de coleções
  10/50/200/500 preparado. Não afirmar melhoria percentual medida.
- Ícones distinguem famílias; não existe arte individual final para todas as
  variantes nem preview 3D de equipamento implementado por este remake.
- Parte das receitas aponta para a Base com orientação, não diretamente à
  instalação já selecionada. Projetos configuráveis não têm receita fixa.
- Campos livres legados dependem da localização anterior; EN não aprovado por
  tradutor humano. Safe area e entrada em aparelhos não certificados.
- Android/iOS **[não validado em dispositivo]**; não há Mac nem aparelhos.

Checklist detalhado e teste em cinco passos: Docs/0.92.0/CHECKLIST.md e TESTAR.md.
