# v0.89.0 — destinos exclusivos e circulação estável no Nexus

06/10/2026. Branch `feat/resident-destination-reservations`.
Checkpoint prévio `checkpoint-pre-v0890-resident-destinations` (0f56f3c).

## Mudanças

Diagnóstico antes da correção reproduziu a cirandinha: dois NPCs disputavam
um endpoint e continuavam desviando; movimentos aceitos zeravam o timeout.
O planejador BFS não estava sendo recalculado a cada quadro. Centros não
se sobrepuseram no caso reproduzido; disputa/órbita não são prova de colisão.

Reserva de destino de atividade e célula do próximo waypoint; prioridade
persistente, espera ou ponto livre próximo nas atividades externas. Portas
continuam exatas e exclusivas. Endpoint ocupado faz esperar sem girar em
círculos. Rotação limitada e zona morta reduzem giros de microdesvio.
Sem teleporte novo, RNG de campanha, alteração de mecânicas/save 46 ou arte.

## Arquivos de implementação

- Novos: ResidentDestinationReservations.cs, NexusWorldView.ResidentDestinations.cs.
- Integração cirúrgica: NexusWorldView.cs/.Residents/.ResidentTraffic/.LivingResidents;
  ResidentLocalAvoidance.cs; GachaUI.cs e bundleVersion.
- Testes: V089DomainChecks, V089PlayModeChecks, V089TrafficProbe (+metadados).
- Runner: ValidateResidentDestinations.ps1; whitelist específica de stress no
  InvokeGuardedUnityCheck.ps1, sem relaxar limites de host.
- Documentação: Docs/0.89.0/, README, Decisions, checklist visual.

## Provas e limitações

Reprodução real e oito capturas antes/depois; domínio/PlayMode próprios passaram.
Fecho de regressão/goldens/P21/build será registrado em Docs/0.89.0/TESTES.md.
Não inferir aprovação de toda suíte a partir desse smoke específico.

P03 usa o coletor existente no Editor local e RT original 1024×640, sem
certificação de 60 FPS em PC alvo ou celular. GPU indisponível, GC global não
equivale à alocação do controlador; contador aquecido de reservas = zero.
Não é novo sistema de multidões nem elimina todo giro de esquina do grid.
Android/iOS [não validado em dispositivo]. Nenhum aplicativo do dono encerrado.
