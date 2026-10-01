# Evidência de validação v0.65.0

Runner reproduzível: `Tools/ValidateSummonCeremonies.ps1 -IncludeUI -BuildWindows`.
Uma instância Unity por vez, dois workers, BelowNormal, reserva RAM 4 GiB,
commit do host ≤80%, Unity privada ≤5 GiB, timeout ≤900 s, sem retry automático.
`HostChecks/*/result.json` registra saída/limites, `host.csv` as amostras.

## Rodadas novas

- `V065DomainChecks.RunBatch`: **154** — ritmo crescente, item mais curto,
  eventos, 20 seeds ×10 itens com igualdade de save/RNG, save anterior,
  schema 46, referências shader URP e chaves.
- `V065PlayModeChecks.RunBatch`: **1.633** — cena real GachaDemo, duas raridades
  por tipo, ficha acima da cerimônia, retorno, carta 3D, três repetições reais
  nos dois fluxos, comum ×10/avançado/premium, custo/cancelamento/saldo,
  confirmação duplicada, ponteiros mouse/toque simulado, igualdade do item
  sorteado com roll direto, transição de aba e diagnóstico de pixels.
- Capturas finais: `Captures-20261001-111354/`, **79 PNGs**. Teste de UI
  exclui texto em ScrollRect e controles fora do viewport. Não mede leitura
  subjetiva, densidade física/safe area de aparelho ou toda a UI do jogo.
- Fundo antes/depois: **490.868 → 0 pixels magenta**, mesma câmera/recorte.

Os candidatos `Captures-20260930-204007` e `Captures-20261001-111114`
permanecem para rastreabilidade, mas seus ícones não são a revisão final.
Primeiro runner falhou ao clicar antes de estabilizar o layout; correção no
runner, não alteração de regra. A contagem de pares diminuiu após remover
o botão transparente redundante que cobria a arte do item.

## Regressão e build

`guarded-suite-20261001-081506.json`: **30 etapas de domínio + build aprovados**.
Nenhum resultado anterior é herdado como se tivesse
sido medido nesta tarefa. Goldens P02 e de v0.64 preservados, sem regeneração.

Contagens confirmadas: suíte principal **505**; feitos v0.62 **299**;
permanentes v0.64 **99**; P02 **5 andares/replays**, 10 entradas/188 golpes;
P21 economia/robustez **57.349**, execução 134,568 s (tempo do teste, não FPS).
O runner também passou V032/V033/V036, barramento P02, quatro fases de dados,
localização, input mobile, render, invocação P11, áudio, apresentação VFX,
FTUE/domínio/headless, geração de mundo, mortalidade, andar 20, base,
progressão, dungeons e fluxos headless de base/progressão.

Windows v0.65.0: **0 erros / 0 avisos**, 306.816.527 bytes,
1 min 31,140 s de BuildSummary; `build-result.txt`. Build completo do jogo,
não DEMO. O tempo não inclui toda a inicialização do processo Unity.
UI final foi validada em PlayMode, não em aparelho nem neste executável.

Sem nova certificação de FPS, GC/frame, térmica, suíte gráfica integral,
Android real ou iOS real. A causa da tela azul anterior não foi determinada.
