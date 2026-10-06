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
- [validado] PlayMode gráfico final: 99.001 checks, oito capturas reais com
  48 residentes e 27 distintos em movimento; giros dos dois envolvidos = 0;
  distância mínima 0,7208. Sem destinos ativos duplicados/teleporte/giro abrupto.
- [validado] PlayMode final sem GPU: 863.051 checks, 39 distintos em movimento;
  mínimo 0,7200 e 0°/0° na janela inicial ocupada de cinco segundos.
- [validado] CPU do controlador: comparação pareada de 50 agentes, P95
  0,458→0,476 ms, dentro do gate de ruído e abaixo de 1 ms; zero bytes aquecido.
- [parcial] P03 global: draws/SetPass/objetos/materiais iguais; CPU/P95 e GC
  pioraram na última janela gráfica. Não comprovada ausência de regressão global;
  GPU indisponível e player/hardware mínimo não certificado. Ver TESTES.md.
- [validado] 84 métodos sem GPU + captura delimitada + build = 86 métodos com
  último resultado PASS. P02/replays e P21 idênticos; Windows 0 erros/avisos.
- [validado] Rehash final de save/backup/golden histórico idêntico; formato 46.
- [validado] Guarda interrompeu V068 ao detectar commit >80%; retomada segura
  passou. Tentativa preservada; nenhum limite elevado/aplicativo do dono encerrado.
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
