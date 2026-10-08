# Validação — HUD da Base v0.96.0

## Método e isolamento

Todos os processos Unity usam a sessão de validação, com saves isolados.
Nenhum save pessoal é utilizado para simular ações destrutivas. Guardas:
80% de memória comprometida, reserva de 4 GiB, Unity até 5 GiB privados,
dois workers, processos de baixa prioridade e pelo menos 10 GiB no disco.
Não foram encerrados aplicativos do dono nem elevados limites.

Os relatórios timestampados em `HostChecks/` conservam sucessos e falhas.
O runner não tenta novamente automaticamente após uma interrupção de segurança.
Falhas funcionais anteriores geraram correções documentadas no diagnóstico.

## Rodada final

- Domínio V096: 1.205 verificações aprovadas.
- PlayMode headless V096: 155 verificações aprovadas, incluindo atualização
  semântica de textos PT-BR/EN/pseudo e contexto já aberto ao mudar idioma.
- Golden: cinco andares e replays históricos, sem recapturar baseline.
- Compilação managed de runtime/Editor: zero diagnósticos nas duas assemblies.
- Última suíte `regression-20261008-090107.json`: 106 métodos aprovados dos
  111 registrados; oito processos iniciados (sete aprovados, um interrompido)
  e 99 evidências reutilizadas. O FTUE PC atingiu 81% de memória comprometida;
  FTUE toque, captura nativa, gate e build não foram alcançados.
- Síntese V095/V0951 passou com 55 checks em cada runner; V0951 acrescenta
  asserções de composição fora desse contador. A igualdade estrita permanece.
- Verificação headless avulsa final: job `20261008-091101`, exit 0, após
  corrigir a chamada direta de captura. Não é retomada de carga gráfica.

Contagens incluem repetição de projeções, elementos e resoluções. Não são
contagens de casos independentes de gameplay.

O número antigo de 973 headless incluía checagens de captura executadas por
engano em dispositivo nulo. O guard corrigido as separa: 155 são funcionais
headless. Os 13.593 checks gráficos pertencem à rodada anterior de 07/10,
antes do último ajuste da altura compacta; não certificam esse ajuste final.

Depois da correção de idioma/layout, a rodada `regression-20261008-082508.json`
executou novamente as cenas registradas até V095. A retomada após isolar o
fixture V095 usa `-ResumeUnchangedSceneEvidence`: ela recusa reutilização se
qualquer asset/configuração de runtime mudou desde o início da rodada anterior,
registra fingerprint e a origem de cada evidência. HUD, golden, síntese corrigida,
FTUE ainda não alcançado, gate econômico e build executam nesta retomada.
Evidências reutilizadas não são apresentadas como execuções novas. A falha
deliberada que comprovou a interferência de relógio está em `Diagnostics/`.

## Cobertura gráfica

Render nativo Unity, com câmera temporária de captura e o CanvasScaler de
produção aplicado à resolução alvo. Câmera e recursos temporários são liberados
após cada captura. A aplicação usa seu renderer existente.

98 PNGs válidos da rodada anterior permanecem em Captures; seis em Before.
Sete PNGs vazios foram preservados em Diagnostics/HeadlessNotVisualEvidence,
não exibidos como gameplay. Capturas finais de edição, câmera, Ajustes e stress
precisam ser refeitas com gráficos. O runner não as produz mais em headless.

Resoluções: 1366×768, 1920×1080, 2560×1440, 2520×1080, 2340×1080,
2556×1179 e 2360×1640. A amostra normal contém dez residentes; stress usa
50 heróis e o limite de apresentação existente de 48 residentes.

Os testes verificam recorte dos textos do HUD, altura de alvos, CanvasRenderer,
ações reais por raycast no modo gráfico, bloqueio de scroll/arrasto para o
mundo, seleção, retorno de telas, preferências, ajuda e configurações.

## Limitações

- PlayMode headless não certifica layout: seu GameView não tem proporção alvo.
- Toque simulado usa eventos de UI; não certifica gestos/latência em aparelho.
- Bot de PC usa mouse/raycast; não é um playtest humano só por teclado.
- Fonte 150%, EN e pseudo cobrem estados selecionados, não a matriz inteira
  de todos os interiores, todas as fontes e condições claras/escuras.
- Traduções por IA aguardam revisão humana; conteúdo legado não recebeu
  certificação integral de localização neste remake.
- Não houve aparelho Android/iOS, Mac, TestFlight, sessão longa de jogador
  ou certificação da meta de FPS no hardware mínimo.
- Aprovação visual final pertence ao dono do projeto.
- Novo build Windows e nova rodada nativa pendentes após o guarda; o build
  anterior passou sem erros/avisos, mas antecede o último ajuste de layout.

Compatibilidade de saves, hashes e workspace compartilhado: `PRESERVACAO.md`.
Métricas e limites de interpretação: `PERFORMANCE.md`.
