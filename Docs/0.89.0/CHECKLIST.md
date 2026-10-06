# Checklist — v0.89.0 / destinos de residentes

- [validado] Checkpoint/branch próprios; diagnóstico da versão anterior,
  compilação inicial e 505 checks antes da alteração.
- [validado] Orbitamento reproduzido no controlador real e no Nexus real com
  48 residentes; oito capturas anteriores, trajetórias/giros medidos.
- [parcial] Trombada relatada: testes reproduzem disputa de destinos, mas
  não sobreposição física (mínimo 0,72). Não inventar uma colisão confirmada.
- [validado] Reservas de atividade + waypoint, proprietário estável, espera/
  alternativa livre, liberação por cancelamento/roster/interior.
- [validado] Porta permanece exata/exclusiva; evitação contínua mantida.
- [validado] Espera em endpoint ocupado sem órbita; rotação com zona morta/
  limite. Nenhuma evidência de BFS por quadro, sem pathfinder novo.
- [validado] Domínio inicial: 7.854 checks novos e 1.533.443 do tráfego legado.
  Buffer de reservas aquecido: 50 moradores × 1.000 frames, zero bytes.
- [validado] PlayMode gráfico da correção: 110.558 checks, oito capturas reais
  com 48 residentes, giros dos dois envolvidos = 0; distância mínima 0,7205.
- [parcial] P03 local: draw/SetPass e objetos/materiais iguais, CPU/P95 não
  pioraram no intervalo pareado. GC global varia e GPU indisponível; não é
  certificação de player/hardware mínimo. Resultado definitivo em TESTES.md.
- [pendente] Fecho da suíte completa, P02/P21, build e rehash final em andamento.
- [validado] Sem pacote/asset externo, nem edição de arte protegida. Save 46.
- [pendente] Android/iOS [não validado em dispositivo]; playtest manual longo
  e aceite perceptual do dono. Não se aplica a multidões de combate.

## Como testar em cinco passos

1. Abrir a build v0.89.0 ou GachaDemo no Unity, continuar a conta normalmente.
2. Na Base observar residentes convergindo ao pátio, bancos e cafeteria.
3. Observar cruzamentos: um espera pelo waypoint; não há teleporte para escapar.
4. Observar entrada/saída: um residente por porta, sem desvio pela fachada.
5. Para stress isolado executar `Tools/ValidateResidentDestinations.ps1
   -FullSuite -CaptureNexus -BuildWindows`; revisar REVIEW.html e resultados.

Não editar população/save real para fazer stress. A flag isolada apresenta
48 residentes, preservando limite de apresentação do jogo normal.
