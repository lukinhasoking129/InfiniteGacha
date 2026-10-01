# Preparar por equipe — v0.69.0

## Causa confirmada no código anterior

`NexusExpeditionUI.PreparationHero` aceitava qualquer ID vivo já selecionado,
sem verificar associação. Se não encontrava líder, percorria todo o
inventário. `ChangePreparedHero` usava `GetLivingHeroes`, também sem equipe.
O descanso chamava a rotina global; o arsenal aceitava callbacks com um
ID selecionado anteriormente. A tela mostrava classe/profissão, não a
função atribuída `HeroSquadDuty`.

## Correção implementada

- `PreparationTeamRoster` projeta apenas os IDs de `PartyManager.MemberIds`,
  na ordem de formação; exclui mortos, IDs ausentes e repetidos. Não usa RNG,
  não ordena/muta o inventário e nunca recorre a heróis livres.
- `NexusNavigationUI.PreparationTeam` adiciona cinco abas, lista compacta
  reutilizável (cinco linhas, com scroll), nome/nível e função por integrante.
  Selecionar uma linha ou anterior/próximo só navega nessa projeção.
- A seleção chama `PartyManager.SwitchTeam`, não cria uma equipe visual
  independente. `activePartyIndex` e o alias `partyHeroIds` continuam sendo
  os consumidos por `CampaignRules.StartMission`, `StartDailyMission` e
  `DungeonActivityRules.Start`. Não foram alteradas essas regras de entrada,
  recusa, reserva de farm ou deploy adicional de missões especiais.
- Equipe vazia: aviso persistente, equipamento/descanso desabilitados e
  atalho para Heróis conservando a equipe ativa. A seleção de equipe fica
  bloqueada durante missão. Seleção removida passa ao primeiro integrante
  restante, ou a nenhum quando a equipe esvazia.
- Abrir/usar/remover/vincular equipamento verifica novamente a associação
  e ausência de missão; troca de equipe ou remoção fecha modal obsoleto.
  Bolsa, consumível e empunhadura usam o mesmo escopo.
- `RestActiveTeam` limita recuperação direta e escolhas autônomas de
  condicionamento aos integrantes. `Rest` global permanece para os fluxos
  anteriores. Avançar um dia continua executando os eventos globais da
  base e a atualização das escolhas de classe por tempo; isso não é
  recuperação física dos heróis de fora.
- O atalho de exigência de Descanso seleciona a equipe existente do herói;
  se ele não pertence a nenhuma, abre Heróis. Não o adiciona automaticamente.
- Aviso de exigência ocupa uma faixa própria abaixo da lista; detalhe
  completo permanece no modal. As novas mensagens têm chaves PT-BR/EN.

## Limite da evidência

39 verificações leves aprovadas para as fontes reais de projeção,
`PartySelection` e descanso, com doubles de dependências. Não equivalem a
clique real, execução de Unity ou comparação visual. O harness foi ampliado
com testes do `PartyManager` real; essa última ampliação não foi executada
porque o preflight recusou a pressão de memória. Os runners de domínio e
PlayMode foram escritos, mas a compilação completa e seu aceite seguem
pendentes. Ver `SUITE.md` e `CHECKLIST.md`.
