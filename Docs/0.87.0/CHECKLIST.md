# v0.87.0 — Resumo de retorno

- [validado] Leituras P00 e checkpoint `checkpoint-pre-v0870-mission-summary`
  na branch `feat/mission-return-summary`; compilação inicial gerenciada sem erros/avisos.
- [validado] Resumo ligado ao assentamento da Torre, prólogo, contrato,
  diária/semanal e exploração ativa/delegada. Valores são diferenças reais
  do estoque; o resumo não concede recursos nem consome RNG.
- [validado] Só heróis com nível/habilidades/morte; nome, antes/depois e
  descrição original da habilidade. Estado neutro se não houve mudanças.
- [validado] Botão Continuar por mouse/toque simulado/teclado; fila persistente
  aditiva no save 46, scroll,
  safe area, ícones vetoriais originais e PT-BR/EN.
- [validado] PlayMode gráfico final: PASS 491 e 20 capturas dos três casos
  exigidos, diária e exploração. Diálogo não cobre o resumo e retoma após confirmar.
- [validado] Save pessoal, backup e golden com SHA256 inicial preservado.
- [validado] P21: PASS 57.552; hash de economia preservado; sem mudança de balanceamento.
- [validado] Domínio PASS 44, PlayMode headless PASS 35, 505 checks-base,
  82 métodos distintos aprovados no último resultado. Falhas preliminares preservadas.
- [validado] P02: cinco andares/replays idênticos; baseline não substituído.
- [validado] Build Windows Succeeded, 0 erros/avisos no BuildReport.
- [parcial] Regressão gráfica histórica global e sessão manual longa do player
  não retomadas; somente os novos resumos receberam capturas.
- [pendente] Android/iOS [não validado em dispositivo]; EN revisão humana.

## Limites e escolhas

Sem botão de repetir: reentrada continua na Torre/dungeons, respeitando pedras
de chefe e missões únicas. Farm periódico e assistir replays não abrem recibos.
Sem medições FPS/GC/GPU desta tela; capturas mobile são proporções simuladas
no Windows. Tablet, notch real e escala máxima de fonte não certificados.
Nenhuma suíte gráfica global reativada, nem save pessoal sobrescrito.

## Como testar em cinco passos

1. Abra GachaDemo no Unity 2022.3.62f3 e entre numa campanha de teste.
2. Conclua um andar com herói perto da próxima subida: confira nível anterior → novo.
3. Retorne após uso de arma/coleta que desenvolva habilidade: confira nome e descrição.
4. Retorne sem desenvolvimento: confira “Sem novidades”; teste também uma diária/exploração.
5. Feche/reabra com resumo pendente, continue para a base e confirme que o saldo não duplica.

Runner isolado: `pwsh -File Tools/ValidateMissionSummary.ps1 -FullSuite -CaptureUI -BuildWindows`.
Guarda habitual: 4 GiB livres, no máximo 80% de memória comprometida,
5 GiB privados Unity e dois workers. Não encerra aplicativos do dono.
