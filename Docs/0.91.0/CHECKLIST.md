# v0.91.0 — REMAKE 01 / checklist de entrega parcial

Data: 06/10/2026. Branch `feat/hero-roster-remake-v091`.
Base recuperável: commit `dccb173`, tag `checkpoint-before-hero-roster-v091`.
O dono autorizou **continuar com validação parcial**. Não confundir integração
de código com aprovação visual. Nenhuma captura nova foi produzida nesta etapa.

## Implementação e validação

- [validado] Consulta read-only: heróis vivos, grupos por equipe/estrelas,
  busca insensível a acentos/caixa, filtros combinados e ordenação estável.
  V091DomainChecks passou **872 checks** em revisão intermediária. Ver TESTES.md.
- [validado] Preferências/visualizações nomeadas: round-trip JSON, defaults de
  save antigo e preservação de dados/RNG na fixture. Envelope continua 46.
- [validado] PT-BR/EN: paridade de chaves/argumentos e metadados dos scripts por
  verificação estrutural. Não certifica tradução humana ou layout em execução.
- [parcial] Coleção integrada com cabeçalho vivo/capacidade, atalhos Todos/
  Em equipe/Sem equipe/Favoritos, seções com número e nome da equipe.
- [parcial] Cartas bronze ★1–2 / prata ★3–4 / ouro ★5–6 / diamante ★7;
  nome, estrelas/nível, classe, função, equipe, favorito e aviso compacto.
  Identidade visual reutilizada, sem arte de terceiros. Capturas pendentes.
- [parcial] Consulta lateral no PC; consulta em modal no toque/telas menores.
  Ficha completa, equipamentos, habilidades, feitos, relações e recusa atual/
  alvo/ação através dos serviços existentes. Scroll/seleção preservados no código.
- [parcial] Favoritar, adicionar/remover, escolher equipe ativa, alterar função,
  definir líder e sugestão do líder acessíveis no resumo. Bloqueios existentes
  mantidos. Testes reais de clique/toque preparados, não executados no fonte final.
- [parcial] Filtros diretos: equipe, favorito, estrelas, sete funções, classe,
  oito raças, família de arma e condição; etiquetas removíveis + limpar.
  Busca filtra **nome**; classe/origem não são confundidas com busca textual.
- [parcial] Nome/nível/estrelas/quatro atributos, crescente/decrescente;
  modo Cartas/Lista, três tamanhos, três agrupamentos, campos opcionais e até
  vinte visualizações nomeadas. Ordem de invocação não inventada: histórico
  completo inexistente, explicado na interface.
- [parcial] Pool somente dos elementos visíveis; sem modelo/câmera/RT por carta.
  PNG existente carregado sob demanda; captura ausente/revisão antiga uma por
  quadro pelo serviço atual; virar usa uma única prévia modular selecionada.
  Regra de atualização por estrela permanece no serviço de retratos.
- [parcial] LayoutGroups, âncoras externas, safe area, escala de fontes e alvos
  de toque; tema aplicado na criação. Roster excluído do polimento global.
  Não certificado zero corte/sobreposição sem capturas.
- [parcial] Textos novos em 98 chaves PT-BR/EN + pseudo-loc do P18. Todos os
  textos EN novos marcados em `../Localization/REVIEW-v0.91.0.csv`.
- [validado] Save/backup **observados às 13:47** e golden histórico preservados
  na checagem leve. Os hashes anteriores dos saves divergiam **antes** do teste
  isolado; não foram restaurados nem apagados. Ver PRESERVACAO.md.
- [validado] Nenhum pacote/asset externo, nenhuma mudança em paths de arte
  protegidos. Alterações preexistentes do dono não incluídas no checkpoint novo.

## Pendências de aceite (não concluído)

- [pendente] Compilação runtime/Editor dos **últimos** ajustes: última tentativa
  foi encerrada pelo guard de memória; duas compilações anteriores passaram.
- [pendente] V091PlayModeChecks (mouse/toque, ações, scroll, persistência, pool),
  regressão completa 505+, P02/replays e P21 no fonte final.
- [pendente] Build Windows final: não existe executável v0.91.0 certificado.
- [pendente] Capturas reais antes/depois, coleção/filtros/equipe/favoritos/
  ficha/personalização em todas as proporções. Runner preparado, sem execução.
- [pendente] Inspeção humana de legibilidade/organização e revisão humana EN.
- [pendente] Abertura, scroll, filtragem, memória/GC da UI e executável para
  10/50/200/500. Somente custo de consultas medido, não FPS. Ver DESEMPENHO.md.
- [pendente] Cache de texturas legado sem eviction: medir ao percorrer 500;
  reciclar elementos não garante orçamento de memória dos PNGs carregados.
- [pendente] Android/iOS **[não validado em dispositivo]**; toque e proporções
  simulados no Windows também não foram executados nesta etapa.

Retomada e teste manual em cinco passos: ENTREGA.md. Não aumentar o limite de
80%, não encerrar apps do dono e não sobrescrever resultados/checkpoints antigos.
