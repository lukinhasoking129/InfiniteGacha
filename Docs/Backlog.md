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
