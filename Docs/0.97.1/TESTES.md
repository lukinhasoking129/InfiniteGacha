# Validação v0.97.1 — escopos separados

## Fonte final da loja

- Compilação gerenciada runtime/Editor:zero erros/avisos,
  `ManagedCompile/20261008-222300/result.json`. Não substitui o player.
- Domínio comercial:3.015 checks;11 livros/oito presentes em20 seeds, paridade
  com comandos oficiais, consulta/cancelamento puro, preço, saldo/estado
  alterados, confirmação duplicada, aceitação/recusa e preferências.
- Refino:1.408 checks geométricos/CTA/componentes; base histórica505 e golden
  P02 idêntico, sem regravar baseline. `polish-domain-result.txt`.
- PlayMode headless:232 checks. Mouse/teclado e ponteiro de toque simulado,
  compra única, cancelamento, filtros, capacidade, saldo e resultado.
  `HostChecks/20261008-222518-V097PlayModeChecks-RunHeadlessBatch/result.json`.
- Gráficos finais:7.568 checks/72 PNGs;
  `HostChecks/20261008-222103-V097PlayModeChecks-RunBatch/result.json`.
  Inclui ausência de disclosure vazio em presentes/capacidade sem destinatário.

O runner gráfico inclui integração real, raycasts frontais, foco seguro em
Cancelar, abertura/retorno da ficha, ajuda/configurações oficiais, oferta
aceita/recusada e reflow do diálogo ao mudar idioma/fonte. Somente preferências
intencionais são excluídas do snapshot de gameplay entre frames. Domínio
verifica consultas por JSON integral; saldo/heróis/sequências/relações/RNG
nunca são excluídos. Consultas seguem usando cópias e regras oficiais.

Seletor com fixtures10/50/200/500:menos de20 células de destinatários ativas.
Vinte ciclos de UI não cresceram a contagem de câmeras/RenderTextures. Não é
um soak de uma hora nem prova de ausência de todos os vazamentos. Retratos
pessoais não foram capturados/modificados.

## Capturas e teste de layout

Livros/Presentes em PT-BR/EN/pseudo:1280×720,1366×768,1920×1080,2560×1440,
3840×2160,2520×1080,2340×1080,2556×1179 e2360×1640. Também lista compacta, filtros, preferências,
confirmação, aceito/recusado, saldo/capacidade/único, ficha, ajuda/configurações
e fonte150%. Galeria em REVIEW.html.

Automação verifica altura requerida dos textos, alvos de botão≥48 unidades,
limites horizontais da coleção e raycast/camada das ações. Não é detector
universal de sobreposição entre qualquer par de objetos, nem valida todas
as telas legadas externas. Inspeção visual representativa de desktop,
consulta, confirmações, presentes, celular e pseudo/fonte ampliada. Scroll
mantido pode recortar células no limite do viewport, intencionalmente.

Capturas offscreen reais do Unity/URP em Windows, escala do Canvas aplicada
explicitamente; não mockups. Toque/proporção móvel não certificam DPI,
safe area/notch ou aparelhos. Matriz extrema fotografada, não certificação móvel.

## Métricas e baseline

`ui-metrics.csv`:chamadas síncronas no Editor e heap gerenciado instantâneo.
Não mede GPU, draw calls, GC/frame, RAM nativa completa, FPS, latência ponta
a ponta ou soak. Sem baseline controlada não se declara redução percentual
ou certificação P03. Comparação visual usa a captura existente anterior
`../0.97.0/Captures/Books-PC-1920x1080.png`, identificada como fonte final no
relatório anterior. Não houve execução nova de baseline pre-change.

## Falhas corrigidas, logs preservados

1. Reflexão ambígua de OnPopulateMesh no novo teste:assinatura VertexHelper
   explicitada. `HostChecks/20261008-211154-V0971DomainChecks-RunBatch`.
2. Bot tentava ficha atrás do modal no toque:acesso frontal ProductHeroDetails
   adicionado; bot usa-o e fecha a consulta conscientemente. Raycast continua
   verificando oclusão. `HostChecks/20261008-211702-V097PlayModeChecks-RunBatch`.
3. Captura mostrou imagens esticadas:expansão horizontal desativada, retrato
   com FitInParent. Cabeçalho usa rótulo existente sem a quebra de linha/
   engrenagem feita para outro controle.
4. Assertions finais de apresentação reconstruíam abas e o bot clicava na
   ajuda no mesmo quadro:esperar dois frames nativos após as assertions,
   mantendo o raycast real. `HostChecks/20261008-221958-V097PlayModeChecks-RunBatch`.
5. Após build, cache Bee só continha resposta do player; tentativa gerenciada
   parou antes do compilador. A execução nativa seguinte regenerou o cache de
   Editor; compilação final aprovada. Nenhum artefato Bee foi adulterado.

Não foram interrupções de memória. Retestes após correção específica, com
margem real e guardas80%/4GiB/5GiB intactos. Nenhum app do dono foi encerrado.

## Regressão histórica e build

Simulador oficial V056 aprovado na fonte final:57.551 verificações,
98,82s; `../Economy/v0.97.1/result.json`. Hash determinístico e métrica
tempo-até-andar comparados aos goldens existentes, sem regravar. Nenhum
preço, efeito ou curva econômica ajustado por este refino. Fingerprint
de fonte/conteúdo registrado pelo simulador para o gate de build.
Fingerprint final:7C8E3ACB840FF50C76F6E192367E8A2A6263C5EB6CD945D206B3CA1328ECEBE4.
Hash determinístico:E31DAD95B7103DCD2E1663730810E7684D93DC624CF5242DAFDEB0D60A0B2CE1.

Rodada histórica executada:113/113 métodos,112 aprovados. Evidência:
`regression-20261008-212420.json`. Única falha:V096PlayModeChecks.RunPolishHeadlessBatch,
InGameSettings do HUD da Base em1366×768/pseudo/fonte150% — altura requerida
66,07762, disponível51,48353. Já registrada na v0.97.0; não é o botão de
configurações próprio desta loja. Log:
`HostChecks/20261008-221122-V096PlayModeChecks-RunPolishHeadlessBatch/unity.log`.
Não declarar suíte integral aprovada nem corrigir outro remake silenciosamente.

FTUE novo PC e toque passaram nessa rodada; build intermediário também:
0 erros/avisos no BuildReport. Essa rodada antecede duas limpezas finais de
UI (disclosure/capacidade). Não certifica literalmente todo o código final:
após elas domínio/base/golden, fluxos headless e matriz gráfica passaram de
novo; economia/build finais registrados abaixo. As fórmulas não mudaram.

Build Windows final:Succeeded,0 erros/0 avisos no BuildReport,320.979.351 bytes
do conjunto de build. `HostChecks/20261008-222604-InfiniteGachaBuild-BuildWindowsBatch/result.json`
e unity.log, linha6939. Executável:
`../../Builds/InfiniteGacha-v0.97.1-Windows/InfiniteGacha.exe`. Gate econômico
aprovou o fingerprint final7C8E…EBE4, sem bypass. Não foi aberto um player na
campanha pessoal; geração do player não certifica FPS/sessão longa/aparelho.
Zero avisos é a contagem do BuildReport:logs de Editor ainda contêm mensagens
de inspeção CodeCoverage/System.Numerics; log integral preservado.

ContinueFunctionalFailures registra falhas funcionais e permite checks
independentes seguintes; runner falha globalmente se qualquer método falhar.
Memória/disco/timeout/preflight ou compilação encerram a execução, sem retry
nem bypass. Relatórios anteriores preservados; evidência nova em LegacyReports.

## Preservação e pendências

Save/backup pessoais, documento-fonte e baseline mantiveram os hashes iniciais;
hashes completos em VALIDACAO_FINAL.json. Regras/sessão/projeção comercial
sem diff. Envelope46, sem migração destrutiva ou novo histórico de compras.

Pendente:aceite visual, revisão humana EN, desempenho/sessão longa no player,
corte legado no HUD da Base e aparelho. Android/iOS [não validado em dispositivo];
sem Mac/AppleDeveloper ou Android disponível. Ficha compartilhada pode conter
traduções legadas. Seis livros anteriores com lacuna mecânica seguem avisados,
sem inventar efeitos neste remake. Não há recibo permanente novo após reiniciar.
