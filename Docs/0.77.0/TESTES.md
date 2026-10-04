# Validação — v0.77.0

04/10/2026. Branch feat/prologue-default-flow; checkpoint-pre-v077-prologue
em 2e302c7. Não foram editados caminhos protegidos de arte nem adicionadas
dependências. Testes usam slot temporário, com a inicialização de produção.

## Fluxo novo

- V077DomainChecks PASS 45: abertura, gates, entrada idempotente, snapshot
  ativo/reload, batalha real, retorno, gravação íntegra no andar 0, reprodução
  com checksum idêntico, persistência da conclusão, pulo sem moeda/RNG,
  retomada de dicas sem desfazer o pulo, compatibilidade de conta anterior
  com campos ausentes, derrota resolvida, PT/EN e schema 46.
- V077PlayModeChecks.RunHeadlessBatch PASS 35; RunTouchBatch PASS 35:
  clique Novo Jogo na cena GachaDemo → abertura → transição → briefing →
  combate real → retorno → cerimônia inicial. Nenhuma visita manual à Torre
  antes de encerrar o prólogo. Toque usa provedor forçado e pointerId 0,
  não emulador/dispositivo nem prova de gestos físicos.
- V077PlayModeChecks.RunBatch PASS 174: mesmo fluxo, raycasts EventSystem
  e 35 capturas reais (7 estados × 5 resoluções). Fonte primária:
  HostChecks/20261004-175643-V077PlayModeChecks-RunBatch/unity.log.
- Bot existente V054HeadlessChecks.RunFreshBatch PASS 67: conta nova com
  inicialização de produção, prólogo real antes da invocação e FTUE até o
  gancho do andar 5. Andares 1–4 vencidos, 1.152 ticks desses andares; cinco
  replays verificados. Sem vitória/skills artificiais ou atribuição de etapa.

Seed 810: prólogo venceu naturalmente em 145 ticks lógicos (7,25 s na
simulação). Não é medição de tempo de aprendizado humano. O bot acelerou
ticks pelas funções reais de simulação/replay; não alterou vida/inimigos
para forçar vitória. Inimigos/atributos originais preservados; só o novo
encontro tem rua compacta/livre e navegação desvinculada do cache de cena.

## Capturas e cobertura de layout

Galeria REVIEW.html: entrada, confirmação de pulo, briefing, combate,
retorno, arquivo concluído na Torre, confirmação de rever.
1280×720, 1920×1080, 2520×1080 (21:9), 2556×1179 e 2360×1640.
Zero assert de truncamento/sobreposição entre botões/target abaixo de
48 pixels **nos novos modais**. Não é auditoria de toda a UI antiga,
nem certificação de dp/pt, notch, iPhone/iPad ou Android.
Revisão visual direta: entrada 1280, arquivo 1920, briefing 2556,
confirmação do arquivo 1280 e combate 1920.
Textos EN existem em dados; revisão humana da tradução permanece pendente.

## Segurança e compatibilidade

Watchdog sequencial, dois workers, BelowNormal, timeout 600 s; RAM livre
mínima 4.096 MB, compromisso máximo 80%, privado Unity máximo 5.120 MB.
Nenhum aplicativo do dono foi encerrado, nem limite relaxado. Apenas as
capturas deste prompt; a suíte gráfica geral/soak continuam fora do escopo.

Na captura gráfica aprovada, 12 amostras em host.csv: privado máximo
amostrado 3.229 MB, compromisso máximo 65%, RAM livre mínima 7.658 MB.
Isso é vigilância do host (~5 s), não Profiler, pico exato ou medição GPU.

Save pessoal e backup SHA256 antes/depois:
7443D31D2573807AD41D728D2609CF9B3F68581936EB83BD6C0A6427F83EF647.
P02 baseline:
27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11.
Nenhum golden regravado. Novo campo falso omitido do checksum canônico
legado; contas anteriores não recebem a batalha retroativamente.

## Regressão e build

GachaDomainChecks PASS 505. P02: andares 1,2,5,10,20 e replays PASS
(10 entradas, 188 golpes observados) em 20261004-180255, baseline intacto.
Regressão ampliada **aprovada**: 53 métodos headless distintos em 56
execuções (Gacha/P02/FTUE novo repetidos no runner aninhado), mais o
PlayMode gráfico específico = 54 métodos distintos. Evidências:
prologue-suite-20261004-180041.json e guarded-suite-20261004-181015.json;
cada execução tem log, resultado e vigilância do host em HostChecks.

P21 **PASS 57.552** em 116,629 s medidos neste host. Hash da trilha mantido:
E31DAD95B7103DCD2E1663730810E7684D93DC624CF5242DAFDEB0D60A0B2CE1.
CSV de invocações/economia/progresso/fuzz/softlocks e resultado em
../Economy/v0.77.0/. SourceHash da evidência atual:
E9032A80F6BB57A4994C04F28CB89C4C2D611E2C1ADDACB53FC5CB9CEA2242DA.
Premissas/limites do simulador continuam os de ../Economy/SIMULACAO.md;
aprovar seu orçamento não elimina os riscos já registrados naquele modelo.
Não há nova calibração de renda/dificuldade nesta tarefa.

Build Windows **Succeeded, 0 erros e 0 avisos**, 307.111.383 bytes no
BuildSummary. Executável: ../../Builds/InfiniteGacha-v0.77.0-Windows/InfiniteGacha.exe.
Log: HostChecks/20261004-182557-InfiniteGachaBuild-BuildWindowsBatch/unity.log,
linha 6851. Watchdog encerrou normalmente em 137,22 s (tempo da execução
guardada, não só compilação). build-result.txt transcreve esse resultado;
o reporter legado do builder só grava esse arquivo automaticamente até
a v075, por isso nenhuma métrica ausente foi inferida.

O executável foi compilado, não submetido a uma nova sessão de gameplay/
soak. A prova de fluxo é PlayMode na mesma cena inicial GachaDemo usada
pelo build. Sem define de pulo, sem INFINITE_GACHA_DEMO neste build normal.

## Tentativas anteriores e limites

Logs de tentativas falhas permanecem em HostChecks. Foram corrigidos:
localização do botão Novo Jogo, seletor de aba oculto, cache NavMesh em
ticks acelerados, piso 0 convertido em 1 fragmentando registros, campos
inline vazios do JsonUtility e alteração artificial de checksum por campo
falso aditivo. As execuções aprovadas são posteriores a essas correções.

O replay arquivado na Torre ainda é combate com consequências, com aviso;
assistir ao replay gravado é um sistema distinto e não liquida o save.
A dívida geral de NavMesh determinístico e checksums de gravações antigas
já registrada na v074 não foi apagada nem declarada resolvida. P02 e
gravações novas conferem; isso não certifica todos os históricos pessoais.

Android/iOS **[não validado em dispositivo]**. Sem aparelho/emulador/Mac.
Não foram medidos FPS, GPU, temperatura ou sessão longa. Não houve nova
arte/aprovação do cenário legado como arte final.
