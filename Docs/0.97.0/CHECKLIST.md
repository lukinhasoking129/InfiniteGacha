# REMAKE 06 — estado de validação

- [validado] Integração da loja como menu; 11 livros/oito presentes, sem novos
  produtos, regras, preços, chances ou construção necessária.
- [validado] Fonte final — domínio: 3.015 checks, igualdade do estado oficial por produto
  em 20 seeds; consultas estritamente puras, cancelamento, confirmação única,
  estados alterados, recusa paga, filtros, ID estável e preferência aditiva46.
- [validado] Rodada inicial: 505 checks-base e golden histórico preservados.
- [validado] Compilação managed final runtime/Editor 08/10 15:38:00 sem erros/avisos.
- [validado] Fonte final — PlayMode sem gráficos: 203 verificações em cena isolada,
  mouse/toque/teclado simulados, cancelamento, gasto único, filtros, tamanho,
  mudança de idioma/fonte com modal e clipping/pool. Não certifica aparência.
- [parcial] Rodada gráfica intermediária: 5.383 checks e matriz PT/EN/pseudo,
  PC e proporções móveis. Não certifica os últimos refinamentos de layout.
- [parcial] Captura gráfica final interrompida em 81% de memória comprometida
  (limite80%), sem repetir a carga. Apenas Books-PC, GemConfirmation e
  RecipientDetails em1920×1080 são capturas da fonte final. Galeria identifica
  as demais como intermediárias; matriz final ampliada e aceite visual pendentes.
- [parcial] Suíte histórica: 110 métodos passaram; método111/114 falhou por
  truncamento de InGameSettings do HUD anterior em1366×768, pseudo/fonte150%.
  Falha preservada e registrada no backlog; não é PASS da suíte inteira.
- [parcial] Medidas de chamadas no Editor e seletor10/50/200/500, não player.
- [pendente] FTUE do zero PC/toque após a fonte final: não executado, pois os
  runners pararam antes desse ponto. Suíte completa precisa reteste após o HUD.
- [parcial] Build Windows sem gráficos falhou no gate de economia com relatório
  desatualizado (2 erros de build,0 avisos; não erro C#). A atualização da
  economia foi interrompida por memória81%; nenhuma nova tentativa nem bypass.
  Evidência em build-result.txt/VALIDACAO_FINAL.json. Não há executável certificado.
- [parcial] Economia intermediária57.551 checks aprovados; fingerprint anterior
  não certifica fonte final. Relatório preservado em EconomyIntermediate.
- [pendente] Baseline gráfico anterior atual; tentativa antes da mudança
  interrompida pelo guarda. Não inventar comparação percentual.
- [pendente] Player/P03, sessão longa, GC/frame, CPU/GPU e aparelhos.
- [pendente] Revisão humana EN e ficha compartilhada ainda legada.
- [pendente] Seis efeitos específicos de livros preexistentes, fora do escopo;
  aviso honesto implementado e backlog registrado.

Sem programas do dono encerrados nem guardas relaxados. Save pessoal intocado.
Android/iOS [não validado em dispositivo]; proporção simulada não certifica
aparelho/notch real. Logs de falha e dados isolados do teste ficam preservados.
