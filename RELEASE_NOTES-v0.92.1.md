# v0.92.1 — inventário mais compacto e legível

Data: 06–07/10/2026. Candidato integrado; aprovação visual pelo dono pendente.

## Mudanças

- Corrigida grade que crescia para todo o estoque por causa de um nome longo.
  Células proporcionais, nomes abreviados explicitamente, identidade completa
  preservada nos dados/resumo, proprietário compacto e seleção única destacada.
- Itens isolados do tema global que recolocava molduras ciano em cada elemento.
  Duas faixas permanentes, seletor direto de disponibilidade e filtros condicionais.
- Corrigidos mínimos de altura presos à escala inicial do Canvas.
- Resumo menor, atributos relevantes em blocos, condição e efeitos organizados;
  ações principais fora do conteúdo rolável. Equipe padrão sem nome duplicado.
- Dois atlas com 46 ilustrações originais pintadas, produzidos com geração de imagens.
  Importação explícita RGBA/alpha, textura compartilhada, sem modelo/RT por célula.
  Substitui a arte geométrica de família, mas não é arte individual de 57 armas.
- Padrão novo sem agrupamento evita vazios; preferências anteriormente salvas
  não são resetadas. Busca, filtros, comparação e proteção dos retidos preservados.
- Carne, madeira viva, escamas, fibra, essência e pedras dos quatro elementos
  têm ilustrações próprias; busca de Materiais tem rótulo apropriado.
- Textos PT-BR/EN/pseudo integrados; 12 traduções novas aguardam revisão humana.
- Escala de fonte/localização do inventário isoladas do adaptador global:
  sem escala duplicada ou pseudo-localização de setas. Adaptação de paleta mantida.

## Arquivos criados

- Assets/Resources/UI/{ItemIllustrationsV0921,MaterialIllustrationsV0921}.png + metas.
- Assets/Editor/V0921DomainChecks.cs, V0921AtlasImporter.cs,
  V092AllocationCounter.cs, V092PlayModeChecks.Polish.cs + metas.
- Tools/ValidateItemInventoryPolish.ps1.
- Tools/SummarizeItemInventoryPolish.ps1: relatório consolidado por método,
  tentativas anteriores preservadas e estatísticas de chamadas de UI.
- Docs/0.92.1: diagnóstico, checklist, teste em cinco passos, preservação,
  prompt original do atlas, revisão HTML, capturas e resultados da validação.
- Docs/Requests/items-polish-art-v0921.md; esta release note.

## Arquivos modificados

- Assets/Scripts/AnimeUiPolish.cs, GachaUI.cs, ItemCollectionCell.cs,
  ItemCollectionLayout.cs, ItemIconGraphic.cs, ItemInventoryPreferences.cs,
  ItemInventoryView.cs e partials Chrome, Collection, Details, Options.
- Assets/Scripts/Localization/LocalizedCanvas.cs: ownership explícito do texto
  do inventário, preservando o adaptador nas outras telas.
- Assets/Editor/V092DomainChecks.cs, V092PlayModeChecks.cs e Captures.
- Assets/Editor/V072PlayModeChecks.cs: mesma verificação de residentes, chamada
  de reflexão corrigida de static para instance conforme refatoração anterior.
- Assets/Editor/V084PlayModeChecks.cs: abre Ações no inventário novo antes de
  verificar os mesmos desbloqueios de produção.
- Assets/Editor/V085PlayModeChecks.Scenarios.cs: testa detalhes por célula
  reciclada e ação do resumo, preservando verificações de raycast/camada.
- Assets/Editor/V0901DomainChecks.cs: distingue hook EditMode de ciclo de vida
  real; destruição nativa antiga/ativa também coberta em V092 PlayMode.
- Assets/Editor/V0912DomainChecks.cs: reprodução deliberadamente inválida aceita
  as duas exceções nativas de renderer ausente, sem suprimir falhas dos gráficos reais.
- Assets/Editor/V091PlayModeChecks.cs: amostra migrada antes de atribuir funções
  de cobertura; diagnóstico de filtro mais específico. Nenhuma migração de jogo alterada.
- Assets/Resources/Localization/ItemInventoryRemake/{pt-BR,en}.json.
- ProjectSettings/ProjectSettings.asset, README.md, Docs/Decisions.md,
  Docs/Licenses.md, Docs/Localization/REVIEW.csv, Docs/Visual-v044/CHECKLIST.md.

Sem pacotes novos ou alterações desta tarefa nos paths protegidos de gráficos.
Save externo 46 mantido; nenhuma mudança intencional de gameplay/RNG/replays.

## Evidência já obtida

- Compilação gerenciada runtime e Editor aprovada; testes nativos de domínio
  novo (667) e inventário existente (108) passaram. Fluxo novo headless: 59 checks.
- Fluxos integrados e capturas aprovados (resultado gráfico em `ui-result.txt`;
  inclui verificações repetidas por tela/resolução/idioma, não regras de gameplay).
- 128 capturas novas, mais a imagem anterior do dono. PT-BR, EN e pseudo,
  seis proporções, equipamento/material/filtros/comparação/visualização/usos,
  mais fonte 150% em PC e proporção móvel. Recorte/reciclagem sem exceção no runner.
- Golden P02: cinco andares e replays idênticos, sem atualizar baseline.
- 97 métodos com último resultado aprovado, incluindo a suíte histórica headless
  e regressões recentes. Original GachaDomain: 505; economia V056: 57.551 checks.
  Testes afetados/localização/golden/economia rerodados após ajustes de apresentação.
  Tentativas falhadas preservadas; reparos dos fixtures documentados acima.
- Build Windows nativo aprovado: zero erros e zero avisos. Tamanho final em
  `Docs/0.92.1/build-result.txt`; não é certificação de FPS ou aparelhos.
- SHA-256 final confirma save pessoal, backup, documento e golden inalterados.

## Limitações

Arte por família, não preview exato de cada variante/rank/desgaste/elemento.
Preview 3D individual de item continua pendente do responsável de gráficos.
Popup completo legado mantém seu visual anterior; a consulta lateral foi refinada.
Capturas usam fixtures isoladas, não alteram save pessoal. Scroll corta células
fora da viewport legitimamente; nome longo recebe reticências e pode ser lido
por inteiro no resumo. Aceite visual depende do dono.

Sem baseline controlado anterior de desempenho para afirmar redução percentual.
CSV mede chamadas de UI no Editor, não FPS, GPU/GC por frame ou executável.
Contador de alocação recebe sonda; -1 significa indisponível, não zero alocações.
Android/iOS [não validado em dispositivo]; sem aparelhos/Mac. Tradução EN pendente.

Resultados finais e como testar: Docs/0.92.1/CHECKLIST.md e TESTAR.md.
