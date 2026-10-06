# v0.91.0 — REMAKE 01: Inventário e Gestão de Heróis

**Candidato de código, validação parcial autorizada. Não é release visual
aprovado nem executável certificado.** Branch `feat/hero-roster-remake-v091`,
base `dccb173`, checkpoint `checkpoint-before-hero-roster-v091`.

## Mudanças

- Coleção reciclada em Cartas/Lista, grupos por equipe (número/nome)/estrelas,
  atalhos Todos/Em equipe/Sem equipe/Favoritos, vivos/capacidade e vazios claros.
- Busca sem acentos, filtros combináveis por seleções diretas, etiquetas
  removíveis, ordenação por nome/nível/estrelas/atributo sem índice de poder.
- Consulta lateral ou modal móvel, ficha completa preservando contexto,
  retrato fixo e uma prévia 3D sob demanda pelo pipeline modular existente.
- Ações de favorito/equipe/função/líder/sugestão pelos serviços atuais;
  exigências atuais/alvos/ações recomendadas. Sem alterar gameplay.
- Tamanhos, grupos, campos e visualizações nomeadas persistentes, campos
  aditivos no save 46. Textos PT-BR/EN e pseudo-loc; 98 traduções EN com revisão
  humana pendente. LayoutGroups/âncoras/safe area; tema na criação, sem scanner.

## Arquivos

Manifesto completo de fontes/dados/documentação desta entrega:
`Docs/0.91.0/ARQUIVOS.md`. Não incluídas alterações preexistentes do dono em
capturas, GameRenderer-High ou InputManager. Paths de arte protegidos intactos.

## Validação

- Compilação gerenciada runtime/Editor intermediária: 0 erros/avisos.
- Domínio intermediário Unity: **872 checks**; fixtures 10/50/200/500 e query
  benchmark. Ver `Docs/0.91.0/TESTES.md` e `DESEMPENHO.md`.
- JSONs/chaves/metas/save envelope/observação de hashes: checagem estrutural.
- Última compilação parou no guard (exit 125); últimos ajustes não compilados.
  PlayMode final, suíte completa, P02/P21, build Windows e capturas pendentes.

## Limitações e riscos

- Sem antes/depois real ou aprovação da melhoria visual. Cortes, sobreposição,
  foco, ação/toque e safe area aguardam execução dos runners e revisão humana.
- Não medidos FPS, memória/GC da UI/player, draws/SetPass; cache legado de PNGs
  não tem eviction. Benchmark de query não certifica UI nem 500 retratos na GPU.
- Ordem histórica de invocação não disponível; não inventada a partir do índice.
- Saves atuais divergem dos hashes anteriores; datas anteriores ao teste
  isolado, causa não certificada. Arquivos atuais preservados, sem restauração.
  Golden histórico não alterado. Ver `Docs/0.91.0/PRESERVACAO.md`.
- Android/iOS [não validado em dispositivo]. Sem novos pacotes ou assets externos.

Checklist e teste em cinco passos: `Docs/0.91.0/CHECKLIST.md` e `ENTREGA.md`.
