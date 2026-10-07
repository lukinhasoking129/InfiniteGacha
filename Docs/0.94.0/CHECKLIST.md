# v0.94.0 — Invocação refinada, entrega parcial

Validação parcial autorizada pelo dono após interrupção por memória.

| Pedido desta rodada | Estado e evidência |
|---|---|
| Checkpoint e preservação | [validado] Tag antes da edição; branch própria. Testes isolados; save/backup com datas de escrita anteriores à tarefa. SHA final em preservation-final.csv. |
| Compilação inicial | [validado] ManagedCompile/20261007-111332; golden inicial em HostChecks/20261007-111448. |
| Remover silhueta genérica/círculos dominantes | [parcial] Substituídos por atlas original por altar. Asset/recorte testados; seleção final não capturada. |
| Seletores compactos e Arsenal sem coluna vazia | [parcial] Integrado e verificado headless. Falta prova visual após correção. |
| Menos texto/regras em detalhe | [parcial] "Sobre este altar" integrado; duas capturas intermediárias do popup. Inspeção final pendente. |
| Garantia visual real | [parcial] Contador/barra reais, lote Comum separado. Assert headless de 40/250 aprovado; captura final pendente. |
| Custo/moeda e destaque das ações | [parcial] CTAs/símbolos/bloqueio legível integrados. Último ajuste compilado; captura final pendente. |
| Vagas de x1 e x10 específicas | [validado] Checks headless bloqueiam ambos e mostram necessidades 1/10; lógica oficial preservada. |
| Fluxos/repetição/detalhes existentes | [validado] 149 checks headless na revisão pré-último ajuste; ouro direto, gemas confirmadas, 3×, cancelamento e ciclos sem crescimento de câmeras/RT. Não prova pixels/aparelhos. |
| Atlas/importador/localização | [validado] 918 checks na revisão pré-último ajuste; recortes, ASTC, PT/EN/pseudo e imutabilidade. Novo caso null compilado, ainda não executado. |
| Correção do recorte ultrawide | [parcial] Causa medida: 13,88 disponíveis vs 18,33 necessários. Aviso movido para layout por conteúdo; compilado, sem reteste gráfico. |
| Compilação final | [validado] Runtime e Editor com logs/stderr vazios em ManagedCompile/20261007-133008. Não é build. |
| Capturas finais/todas proporções/idiomas | [pendente] Só duas intermediárias anteriores à correção. Retentativa parou a 81% (limite 80%). |
| Suíte completa e golden pós-edição | [pendente] 97 métodos previstos ainda não executados nesta versão; nenhum resultado histórico reapresentado como novo. |
| Build Windows | [pendente] Não realizado nesta versão por acordo de validação parcial. |
| Métricas de desempenho | [parcial] Uma abertura no Editor: 14,0022 ms na tentativa gráfica falhada. Não é FPS/frame time/comparação de regressão; GPU/GC/player não medidos. |
| Revisão EN/aceite visual | [pendente] REVIEW.csv / aprovação do dono. |
| Android/iOS | [pendente] [não validado em dispositivo]. Capturas por proporção no Windows não certificam aparelhos. |

Não consideramos a direção final aprovada. Evidências: regression-partial.json,
HostChecks/, ManagedCompile/, ui-result.txt. Falhas/interrupções preservadas.
Sem nova dependência, nenhuma edição de caminhos protegidos nem de gameplay.

Retomar com memória disponível: Tools/ValidateSummonPolish.ps1 -FullSuite
-CaptureUI -BuildWindows; passos: TESTAR.md; revisão: REVIEW.html.
