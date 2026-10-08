# Testes — Loja de Combate v0.97.0

O estado final e os números aprovados estão em CHECKLIST.md. Logs de falhas
anteriores permanecem como evidência; não são apagados nem tratados como PASS.

## Domínio e preservação

V097DomainChecks compara a sessão nova com os comandos oficiais para os 19
produtos em 20 seeds. Compara o JSON completo do estado, não apenas moedas.
Inclui oferta aceita/recusada com débito, aprendizado, componentes assimilados,
capacidade, presentes únicos, destinatário por ID e filtros combináveis.

Consulta, revisão e cancelamento têm igualdade estrita de JSON. Ensure e
UpgradeHero ficam em cópias isoladas. A confirmação é invalidada por troca
de saldo, herói, produto, morte, missão, tutorial, presente já recebido,
habilidade aprendida ou substituição do save. Uma confirmação não executa
duas vezes. Aptidão oculta não tem nome/nível exposto pelo recibo.

Preferências aditivas são lidas de um save sem esse campo e passam por
round-trip no formato 46, preservando moedas/RNG. Não houve subida do esquema.
Os hashes do save pessoal, backup, documento-fonte e golden estão em
PRESERVACAO.md; nenhum teste usa a campanha pessoal como fixture.

RunRegressionBatch executa também as 505 verificações-base e o comparador
do golden histórico. É um subconjunto, não a suíte histórica inteira.

## PlayMode

V097PlayModeChecks.RunHeadlessBatch usa Canvas/cena vazia; RunBatch usa
a cena integrada GachaDemo, renderer Windows e contas isoladas. Exercita:

- Mouse e ponteiro de toque simulados; raycast real nas confirmações/resultados.
  Submit de teclado no Cancelar, com foco inicial seguro; não teste em teclado móvel real.
- Cancelamento, débito único, chamada duplicada e saldo alterado antes de confirmar.
- Idioma/fonte/viewport mudando com confirmação ou resultado abertos.
- Ficha read-only e retorno sem perder destinatário, produto e scroll.
- Filtros de heróis livres e produtos; preferências, grade/lista e bloqueios.
- Livro aprendido, presente aceito e presente recusado em transações reais de QA.
- Pool do seletor com 10, 50, 200 e 500 heróis vivos isolados.
- Clipping/CanvasRenderer, limites horizontais das células e câmeras/RTs após trocas.

No teste que atravessa frames, somente combatShopPreferences é excluído do
digest de gameplay: a persistência debounced dessa preferência é intencional.
Saldo, heróis, relações, sequências e RNG continuam comparados. Os testes de
domínio não fazem essa exclusão.

Na rodada gráfica intermediária, as capturas cobrem Livros/Presentes em PT-BR/EN/pseudo, 1366×768, 1920×1080,
2560×1440, 2520×1080 e proporções 2340×1080, 2556×1179 e 2360×1640.
Há caso de fonte150%, consulta, filtros, personalização, saldo insuficiente,
capacidade, presente único e resultados. A verificação de altura de textos
inclui popups da loja; scroll permite conteúdo maior que a janela. Não é uma
prova automática de todas as sobreposições possíveis da ficha legada.

A fonte final passou em3.015 verificações de domínio e203 funcionais headless.
A rodada intermediária gráfica passou em5.383 verificações. A rodada gráfica
final foi interrompida pelo guarda ao atingir81% de commit, sem retentativa.
Gerou somente Books-PC, GemConfirmation e RecipientDetails em1920×1080.
Os demais PNGs são intermediários; o arquivo ui-result.txt da rodada antiga
foi preservado como ui-result-intermediate.txt, não é PASS da fonte final.

As capturas offscreen aplicam explicitamente a escala de produção do
CanvasScaler; a troca síncrona do render target não chama seu Update.
Fixtures publicam avisos reais de habilidade; a matriz em repouso aguarda
esses avisos temporários terminarem, sem desativá-los no jogo.

## Suíte registrada e build

Tools/ValidateCombatShopRemake.ps1 -FullSuite -CaptureUI -BuildWindows
seleciona os métodos históricos registrados em Docs/0.93.0/regression-final.json,
os remakes posteriores, a loja, FTUE novo PC/toque e o build Windows.
Não reusa resultados aprovados em versões antigas. O runner para na primeira
falha/interrupção; o relatório informa Covered/Expected e cada método coberto.
Não significa executar todas as variantes gráficas históricas ou certificar
dispositivos. Os relatórios antigos são preservados e a evidência nova fica
em LegacyReports. Capturas legadas com nomes fixos também são preservadas.

A rodada ampla parou no método111/114: V096PlayModeChecks encontrou corte
no botão InGameSettings do HUD anterior, 1366×768, pseudo-loc/fonte150%.
Os 110 métodos anteriores passaram. Não foi corrigido fora do escopo nem
convertido em PASS; os arquivos do HUD não foram alterados pela loja.
`-FreshFtue -CaptureUI -BuildWindows` permite validar a fonte final da loja,
o tutorial e o build separadamente sem fingir aprovação da suíte inteira.

O runner final com FreshFtue cobriu3/6 métodos: domínio e headless passaram;
gráficos foram interrompidos. Os dois FTUE e build não chegaram a executar
nesse runner. Uma tentativa separada de build sem gráficos é documentada no
relatório final; não transforma a suíte incompleta em aprovada.

O build usa InfiniteGachaBuild.BuildWindowsBatch, com gates de conteúdo e
localização. Sucesso exige BuildReport sem erros e sem avisos. Depois de
ajustes finais, domínio, headless e compilação foram repetidos sobre a fonte final.

O build separado sem gráficos falhou com2 erros/0 avisos no gate de economia:
fingerprint anterior às últimas mudanças. A economia intermediária passou em
57.551 verificações, mas não foi reutilizada como certificado final. A nova
rodada V056 foi interrompida em81% de commit após48,09s; sem bypass/retry.
Não há build Windows aprovado. Evidências e escopo em VALIDACAO_FINAL.json.

## Limites

Sem baseline gráfico atual: a tentativa anterior foi interrompida pelo guarda.
Sem comparação percentual, GC/frame de player, GPU/CPU certificado P03 ou
sessão longa de hardware. As métricas são chamadas no Editor, não quadros
do executável. Notch real, DPI, interrupções móveis e aparelho continuam
[não validado em dispositivo]. EN precisa de revisão humana.

Seis livros antigos sem consumidor mecânico específico encontrado são
sinalizados na UI e no backlog. Este remake não adiciona esses efeitos.
Não há novo histórico persistente de compras: o efeito confirmado é salvo,
mas não se promete reabrir o recibo após reiniciar.
