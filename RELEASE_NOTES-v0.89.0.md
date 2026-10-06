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
- CompareResidentTraffic.ps1 / FinalizeResidentValidation.ps1: medição pareada
  e consolidação das evidências. Lista completa em Docs/0.89.0/FILES.md.
- Documentação: Docs/0.89.0/, README, Decisions, checklist visual.

## Provas e limitações

Reprodução real e oito capturas antes/depois. Domínio: 7.854 checks novos +
1.533.443 do tráfego legado. PlayMode final: 99.001 gráfico (27 moradores distintos
em movimento), 863.051 sem GPU (39). 48 moradores na cena de stress; sem órbita
no endpoint ocupado, destinos ativos duplicados ou teleporte no recorte testado.
84 métodos sem GPU + captura delimitada + build = 86 métodos com último PASS.
P02/replays/P21 idênticos; Windows 0 erros/avisos. Save/backup/golden histórico
preservados por SHA256. Uma interrupção segura de memória foi retomada e passou;
histórico completo preservado em Docs/0.89.0/regression-final.json.

P03 usa o coletor existente no Editor local e RT original 1024×640, sem
certificação de 60 FPS em PC alvo ou celular. GPU indisponível, GC global não
equivale à alocação do controlador; contador aquecido de reservas = zero.
Não regressão global **parcial**: draws/SetPass/objetos iguais, mas a última
janela gráfica piorou CPU/P95/GC. Controlador pareado: P95 0,458→0,476 ms,
abaixo de 1 ms e dentro do gate de ruído; zero bytes. Não declarar zero overhead
nem usar isso para certificar o jogo completo. Ver Docs/0.89.0/TESTES.md.
Não é novo sistema de multidões nem elimina todo giro de esquina do grid.
Android/iOS [não validado em dispositivo]. Nenhum aplicativo do dono encerrado.
