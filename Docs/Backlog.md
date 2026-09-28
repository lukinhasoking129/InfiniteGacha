# Backlog de produção

## P13 — risco anterior de determinismo da navegação

- Prioridade sugerida: alta. `TacticalNavMeshRuntime` expira caminhos por
  Time.unscaledTime; testes nativos A/B sob cargas diferentes divergiram.
- Próxima tarefa proposta: alinhar validade do cache ao tick lógico já existente,
  sem mudar regras de colisão/caminhos. Criar golden com NavMesh ativo, replays
  de cena e cargas/framerates diferentes antes de qualquer alteração.
- Fora do escopo da v0.53.0: esta versão somente altera apresentação.
- Não confundir golden de domínio/replay com certificação da navegação nativa.

## P13 — acabamento visual

- Trilhas por sockets reais da arma e contatos dos pés; pedido em
  `Docs/Requests/p13-combat-impact.md`. Caminhos de arte protegidos intactos.
- Metadados estáveis de elemento/rank por habilidade, para substituir o fallback
  de afinidade/equipamento/função sem inferir efeito oculto.
- Aprovação artística de partículas/contorno/flash e medição em aparelhos reais.

## P14 — validação e acabamento após o primeiro contato

- Playtest humano cronometrado: metas de primeira invocação/combate, clareza,
  primeira recusa e interesse em retornar. Bots acelerados não certificam emoção.
- Aprovar iluminação/pose do primeiro retrato e legibilidade visual da cerimônia;
  manter autoria de arte protegida. Nenhuma raridade excepcional garantida por estética.
- Ensaiar a introdução com mais seeds, estratégias e recusas/óbitos: o percurso
  automático certificado tem fixture reproduzível, não cobre toda decisão humana.
- Revisar economia legada da capacidade inicial: captura mostra 1000 ouro/500
  de capacidade antes de melhorias. P14 preserva 1000 e não refatora armazenamento;
  uma futura correção deve preservar saves/golden e definir o excedente explicitamente.
- Conectar CTA a uma URL oficial quando o dono publicar a página; hoje interesse
  é somente local, sem email, serviços externos ou falsa confirmação de wishlist.

## v0.56.0 — economia e robustez: riscos reproduzidos

- **P0 — NO_LIVING_HERO_NO_PULL:** nenhum sobrevivente e nenhum saldo para
  invocar bloqueiam a campanha. Definir se isso é término intencional e como a
  interface o comunica; não adicionar resgate que contradiga a morte permanente.
- **P1 — DUNGEON_EMPTY_EXIT_GOLD:** entrar/sair imediatamente da dungeon diária
  sem entregar materiais paga 30 ouro. Corrigir o pagamento com regressão de
  coleta/depósito/saída e de recompensas legítimas; sem mudar outros ganhos.
- **P1 — CAMPAIGN_BLOCKED_F10 / TEN_HERO_GATE:** seis bots chegam ao 9, recrutam
  tarde e param na exigência de dez membros dispostos. Antes de rebalancear,
  testar política de farm/treino/recrutamento antecipado e comparação humana.
- **P1 — ALL_TEAMS_REFUSE / LEVEL_CAP_CATALYST:** testar saída quando todas as
  exigências sociais ou requisitos de avanço concorrem com saldos esgotados.
  As opções atuais existem, mas não foi demonstrada uma saída em todo estado.
- **P2 — cobertura:** ampliar seeds/composições e corpus histórico original;
  campanhas adaptativas completas 1–100; economia de presentes/cozinha/alquimia.
- **P2 — observabilidade:** medir bytes GC/frame em player com contador válido,
  acompanhar picos de objetos/materiais e executar soak em Android/iOS reais.
  Contadores ausentes permanecem não medidos, não são zero.
- **P2 — legibilidade na carga:** captura real com 40 residentes mostra nomes
  sobrepostos em aglomeração; HUD de combate não exibe os dez blocos ao mesmo
  tempo. Revisar culling de etiquetas/enquadramento/lista em tarefa de UI,
  sem interpretar estas capturas de estresse como aprovação artística.

Reproduções, hipóteses e CSVs: `Docs/Economy/SIMULACAO.md`.

## Base v0.59.0 — complementos fora desta entrega

- **P1 — BASE_DOOR_REACHABILITY:** o customizador valida footprints, bordas,
  colisões e conexão dos anexos, mas pode permitir disposições que fecham
  uma porta/passagem. Acrescentar validação global de rotas com preview de
  acesso, preservando bases migradas e sem deslocamento silencioso.
- **P2 — interiores:** pisos visitáveis, móveis posicionáveis e cenas de
  moradores reassistindo replays; completar arte das seções e anexos conforme
  `Docs/Requests/base-v059-graphics-p05.md`.
- **P2 — equilíbrio:** playtest humano das novas curvas de Praça/conta,
  custos/conforto e bônus de materiais. O golden econômico histórico não é
  uma certificação dessas curvas novas.
