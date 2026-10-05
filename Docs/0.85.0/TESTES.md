# Evidências e limites — v0.85.0

## Executado

- `Tools/CheckPopupLayers.ps1`: PASS **30.088** verificações da função real
  UiPopupOrder, mais **15** verificações de binding/escopo na fonte. Resultado
  em `LightChecks/20261005-141907/result.json` e lightweight-result.json.
- Host na leitura inicial do teste: registrado no JSON. Esta execução NÃO
  instancia Canvas/GraphicRaycaster, não renderiza e não mede FPS/GC/player.
- Compilação gerenciada de runtime em
  `ManagedCompile/20261005-142417`: ExitCode 0, sem diagnóstico. Editor ExitCode
  1: teste usava NexusPage.Summon (inexistente); corrigido para NexusPage.Altar.
- `ManagedCompile/20261005-142649`: nova tentativa bloqueada no preflight de
  memória, antes de qualquer compilador. Pasta sem result.json não é PASS.
- Depois do bloqueio, leitura do host: **85%** comprometido / **4273 MiB** livres.
  Não foram iniciados Unity, GPU, build ou outro compilador nessa condição.
  Não foram fechados programas do dono nem relaxados limites.

## Preparado, não executado

- V085DomainChecks: Canvas nativo, fundo filho/registro no Canvas correto,
  contorno, raycaster, prioridade de camadas ativas, nested confirmation,
  reabertura/refresh, exclusão de camada oculta e builder comum das cerimônias.
- V085PlayModeChecks: fixture isolada; botão verdadeiro da linha de item,
  detalhe de arma e armadura, ficha de herói, troca/comparação/cancelamento,
  capacidade e Configurações; resultado de herói/item sem novo sorteio.
  Checa primeiro hit de EventSystem.RaycastAll e executa pointerClick para
  ponteiro de mouse (-1) e toque simulado (0), não apenas onClick.Invoke.
- V085PlayModeChecks.Captures: nove estados × quatro tamanhos, opt-in;
  rootCanvas temporariamente em câmera/RenderTexture, restaurado em finally.
  Não existem PNGs novos desta execução. Touch simulado não é Android/iOS.
- ValidatePopupLayers: 75 métodos headless no modo FullSuite, mais captura
  específica opcional e build Windows. Não é reexecução da suíte gráfica geral.
- P02/replays e save migration Unity atuais pendentes. Nenhum golden atualizado
  deliberadamente: alteração exclusivamente de apresentação.

Não há aprovação visual, medição de desempenho ou novo player certificado.
As correções de fonte não substituem os critérios de captura/PlayMode pedidos.
