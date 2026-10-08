# HUD — v0.96.1 / entrega parcial

## Implementação e preservação

- [validado] Branch `feat/base-hud-polish-v0961`, checkpoint anterior e leituras P00.
- [validado] Save e backup pessoais byte a byte preservados; envelope 46.
- [validado] Compilação managed final runtime/Editor sem erros nem avisos.
- [validado] PT/EN: chaves únicas, argumentos coerentes e metadados Unity.
- [validado] 479 verificações estruturais + 145 testes do método real de resolução.
- [validado] Método puro de resolução: 10.000 chamadas, zero bytes alocados no CLR.
  Não é prova de GC/frame do jogo, GPU, mobile ou IL2CPP.
- [parcial] Cabeçalho único: identidade, níveis distintos, moedas e ajuda/ajustes/HUD.
- [parcial] Hierarquia seletiva: Torre/Invocar destacados; ações secundárias discretas.
- [parcial] Histórias dentro de Mais; ausência do botão solto sobre o mundo.
- [parcial] Câmera reúne zoom, movimento, giro e centralização existentes.
- [parcial] Ocultar/Mostrar HUD explícito; restauração e proteção do tutorial.
- [parcial] Próximo desafio especial com atalho às metas e à preparação existente.
- [parcial] RT adaptativo e aspecto correto; recriação somente ao mudar dimensões.
- [parcial] Rótulos horizontais, seleção prioritária, cache/pool com máximo de 12.
- [parcial] Retrato único da assistente existente; câmera/RT liberados após fotografia.
  Esse ramo gráfico não executou no dispositivo nulo.
- [validado] Nenhuma nova regra, asset externo, pacote ou edição de caminho protegido.

## Testes executados e limites

- [validado] Rodada nativa intermediária: V0961 domínio 250; V096 domínio 1.205;
  domínio-base 505; golden com 5 andares/replays, 10 entradas e 188 golpes.
- [parcial] PlayMode headless intermediário: 167 checks de handlers PC/toque,
  preferências, contextos, Histórias, câmera e resolução estável aprovados.
  Não certifica raycast real em todas as proporções.
- [parcial] Teste adicional de geometria reproduziu corte do título em 1366×768,
  PT-BR, fonte 150% (necessário 39,37; disponível 36 unidades). Corrigidos
  LayoutElements e reflow do cabeçalho; correção compilada e checada estruturalmente.
  Reteste nativo interrompido antes de concluir: NÃO marcado como aprovado.
- [pendente] Suíte histórica inteira, FTUE PC/toque e golden após ajustes finais.
- [pendente] Capturas atuais em todas as resoluções, idiomas, fontes e safe areas.
- [pendente] Prova visual de nitidez, retrato, recorte/sobreposição e aceite do dono.
- [pendente] Comparação controlada de área do HUD e desempenho antes/depois.
- [pendente] Build Windows v0.96.1; player, GPU/draw calls/SetPass/GC por quadro.
- [pendente] Android/iOS [não validado em dispositivo]; revisão humana EN.

## Segurança e evidência

Gráficos pararam a 81% de memória comprometida (80% permitido), sem capturas.
O reteste headless posterior também parou a 81%, antes do PlayMode terminar.
Não houve retry gráfico, aumento de limites ou encerramento de aplicativos do dono.
Somente os processos de validação iniciados pelo runner foram interrompidos.

Logs de falha/interrupção foram preservados. O `playmode-result.txt` registra
a falha geométrica anterior à correção; ele não foi substituído por um PASS
inventado. `VALIDACAO_FINAL.json` e `TESTES.md` distinguem cada rodada.
O relatório intermediário de quatro métodos NÃO significa suíte histórica completa.

Guarda mantido: commit 80%, reserva 4 GiB, Unity privado 5 GiB, dois workers.
Risco principal: maior resolução aumenta custo de GPU; os tetos limitam a carga,
mas desempenho e aparência final ainda não estão certificados.
