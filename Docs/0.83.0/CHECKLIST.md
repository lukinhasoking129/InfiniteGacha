# v0.83.0 — checklist de circulação do Nexus

- [validado] Checkpoint anterior recuperável e branch exclusiva; saves pessoais,
  backup, goldens históricos e arte protegida preservados.
- [validado] Diagnóstico por fonte + recorte matemático: BFS/checagem já existiam;
  encontros travavam e a recuperação saltava para outra célula.
- [validado] Fonte real do controlador: 50 residentes em 1.200 passos, 50/50
  chegadas, distância mínima 0,7200791, nenhum salto e 0 bytes no laço aquecido.
- [validado] Testes leves de cruzamento, encontro frontal, destino ocupado,
  porta, parede, waypoint exato, mudança de destino e sobreposição legada.
- [validado] Compilação gerenciada runtime/Editor com 0 erros/avisos.
- [parcial] Integração do controlador, margens das construções, exclusividade
  de portas e saída do interior: compilada; PlayMode ainda não executado.
- [parcial] CPU do controlador medido localmente, abaixo do gate P95 de 1 ms;
  NÃO mede terreno da cena, animação/render nem prova regressão P03/FPS.
- [pendente] Reprodução visual antes/depois, 20+ residentes em captura real;
  runner pronto, sem imagens simuladas disfarçadas de captura.
- [pendente] Suíte Unity completa (71 métodos), P02 runtime/replays, P21 e
  build Windows 0 erros/avisos. Nenhum Unity lançado nesta versão: dono escolheu
  validação parcial diante da pressão de memória (75–77% comprometida).
- [pendente] Android/iOS [não validado em dispositivo].

## Como testar em cinco passos

1. Com a máquina em condição segura, abrir GachaDemo no Unity 2022.3.62f3;
   para não tocar a campanha pessoal, usar o runner isolado abaixo.
2. Executar `pwsh -File Tools/CheckResidentTraffic.ps1`: esperar PASS e abrir
   o JSON/CSV produzido em LightChecks. Não exige abrir o Editor.
3. Executar `pwsh -File Tools/ValidateResidentTraffic.ps1`: domínio e PlayMode
   sem GPU, incluindo 48 residentes e reserva/liberação de portas.
4. Acrescentar `-CaptureNexus`: conferir sequência real (mínimo 20 visíveis),
   encontros, fila e entradas; não devem saltar, empilhar ou cortar a fachada.
5. Acrescentar `-FullSuite -BuildWindows` e depois rodar P03 no player/hardware-alvo;
   comparar CPU/GC/draw calls/SetPass antes/depois. Interromper se o guarda bloquear;
   nunca aumentar seus limites para forçar um PASS.

Não há novo executável Windows certificado nem aprovação visual desta entrega.
Resultados e limites: TESTES.md; escopo técnico: DIAGNOSTICO.md.
