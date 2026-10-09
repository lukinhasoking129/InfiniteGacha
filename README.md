# Pick Me Up Infinite Gacha — v0.97.1

v0.97.1 refina a Loja de Combate: cabeçalho único, destinatário destacado,
19 desenhos vetoriais originais, catálogo mais alto e consulta organizada.
Revisão associa produto, herói e custo; ficha acessível dentro da consulta
por toque. Regras, preços, efeitos, RNG, retratos e save46 preservados.
Estado por evidência: `Docs/0.97.1/CHECKLIST.md` e `TESTES.md`;
antes/depois e referências: `Docs/0.97.1/REVIEW.html`;
cinco passos: `Docs/0.97.1/TESTAR.md`. Limitações não são aceite automático.
Build Windows final gerado com0 erros/avisos no BuildReport;72 capturas e
testes da loja aprovados. Regressão histórica112/113:pendência no Ajustes
legado do HUD da Base em pseudo/fonte150%. Desempenho/aparelhos não certificados.
Runner: `Tools/ValidateCombatShopRemake.ps1 -Version 0.97.1 -FullSuite -CaptureUI -BuildWindows`.

v0.97.0 integra o REMAKE 06 da Loja de Combate: Livros/Presentes separados,
destinatário por ID com seleção direta de vivos, catálogo consultável antes
da compra, filtros combináveis, grade/lista e preferências por aba. Compra
revisada e revalidada, gasto único e resultado real (inclusive recusa paga).
Preços, efeitos, chances, construção aposentada, regras e save 46 preservados.
Sem novos produtos, pacotes ou arte externa. Consultas normalizam cópias,
nunca o herói do save. Seis livros com lacuna mecânica anterior são sinalizados.
Estado comprovado e limitações: `Docs/0.97.0/CHECKLIST.md`;
diagnóstico/referências/capturas: `Docs/0.97.0/REVIEW.html`;
cinco passos: `Docs/0.97.0/TESTAR.md`.
Runner protegido: `Tools/ValidateCombatShopRemake.ps1 -FullSuite -CaptureUI -BuildWindows`.

v0.96.1 refina o HUD após a captura do dono: cabeçalho unificado, Histórias
integradas a Mais, câmera contextual, próximo desafio acionável, glifos
originais, rótulos horizontais e resolução do Nexus ajustada ao viewport
dentro de tetos por qualidade/plataforma. Regras, arte protegida e save 46
preservados. Nenhum pacote novo.
**Entrega parcial:** compilação managed final sem erros/avisos; verificações
leves finais aprovadas. Domínio, fluxos headless e golden passaram antes dos
últimos ajustes de layout. O teste adicional encontrou um corte com fonte
150%; a correção está aplicada, mas o reteste foi interrompido pelo limite
de memória. Não há capturas novas nem build Windows da v0.96.1 certificado.
Estado detalhado: `Docs/0.96.1/CHECKLIST.md` e `VALIDACAO_FINAL.json`;
diagnóstico/referências/entrada visual: `Docs/0.96.1/REVIEW.html`;
cinco passos: `Docs/0.96.1/TESTAR.md`.
Runner: `Tools/ValidateBaseHudPolish.ps1 -FullSuite -CaptureUI -BuildWindows`.
Sem abrir Unity: `Tools/CheckNexusHudPolish.ps1` (escopo limitado).

v0.96.0 integra o REMAKE 05 do HUD da Base: recursos e navegação compactos,
contexto de construções/residentes, objetivos/atividades existentes e
preferências de apresentação. Save 46, regras, RNG e arte preservados.
Validação e limitações em `Docs/0.96.0/CHECKLIST.md`; capturas/galeria em
`Docs/0.96.0/REVIEW.html`. Cinco passos em `Docs/0.96.0/TESTAR.md`.
Runner protegido: `Tools/ValidateBaseHud.ps1 -FullSuite -CaptureUI -BuildWindows`.
**Entrega parcial:** domínio, funções do HUD, compilação managed e golden passaram.
A última suíte parou pelo guarda de memória no FTUE; as capturas e o build
anteriores não certificam o último ajuste do painel compacto. Estado por
evidência em `Docs/0.96.0/VALIDACAO_FINAL.json`. Saves pessoais intactos.

v0.95.1 refina a apresentação da Síntese após a captura do dono: participantes
maiores com moldura/emblema, direção de transferência, comparação compacta,
explicações recolhíveis, aviso fixo de perda e resultado centrado no receptor.
As regras, o envelope 46 e os retratos persistentes permanecem intactos.
**Validação parcial:** 375 checks estáticos aprovados; tentativa de compilação
inicial interrompida pelo guarda de memória. Compilação final, testes nativos,
capturas atuais, desempenho e build ainda pendentes. Não é aceite visual final.
Estado e cinco passos: `Docs/0.95.1/CHECKLIST.md` e `Docs/0.95.1/TESTAR.md`.
Runner protegido: `Tools/ValidateSynthesisPolish.ps1 -FullSuite -CaptureUI -BuildWindows`.

v0.95.0 integra o REMAKE 04 da Síntese: participantes explícitos, seletor
direto, prévia sobre cópias, confirmação irreversível e resultado das mudanças
reais, com recibo pendente e apresentação pulável. Gameplay e save 46 preservados.
**Validação parcial:** 270 checks estáticos aprovados; compilação, testes nativos,
capturas/aceite visual, desempenho e build pendentes pelo guarda de memória.
Não é certificado como remake finalizado. Estado e cinco passos:
`Docs/0.95.0/CHECKLIST.md` e `Docs/0.95.0/TESTAR.md`.
Runner protegido: `Tools/ValidateSynthesisRemake.ps1 -FullSuite -CaptureUI -BuildWindows`.

v0.94.1 remove o zoom/recorte da ilustração da faixa de Invocação de Heróis:
cada altar mostra sua pintura completa, proporcional e encaixada ao lado do
texto. Arte, regras e save 46 preservados. Compilação gerenciada do runtime e
630 checks leves aprovados; Editor interrompido pelo guarda de memória.
Sem suíte completa/build/captura final nesta etapa. Evidências e cinco passos:
`Docs/0.94.1/CHECKLIST.md` e `Docs/0.94.1/TESTAR.md`.

v0.94.0 refina a seleção de Invocação: arte original por altar, seletores
compactos, Arsenal sem coluna vazia, garantia visual e ações com custo/moeda
e bloqueio de vagas por quantidade. Regras completas ficam em detalhe.
Save 46 e regras de geração/gasto intactos. Entrega com validação PARCIAL
autorizada pelo dono: compilação gerenciada final aprovada, testes iniciais
de domínio/fluxos aprovados; gráficos interrompidos por memória, suíte completa
e build Windows pendentes. Não é aceite visual final. Revisão e evidências:
`Docs/0.94.0/REVIEW.html`, `CHECKLIST.md`, `TESTAR.md` e `regression-partial.json`
nessa pasta. Runner protegido: `Tools/ValidateSummonPolish.ps1`.

v0.93.0 integra o REMAKE 03 de Invocação: seleção compartilhada de Heróis e
Equipamentos, custos/chances/garantias reais, as duas cerimônias refinadas,
resumos em grade/lista, detalhes e repetição segura. Preferências são somente
de apresentação; save 46, geração e goldens preservados. Candidato integrado,
não aceite visual final nem certificação móvel. Evidências e limites:
`Docs/0.93.0/CHECKLIST.md`; comparação: `Docs/0.93.0/REVIEW.html`;
cinco passos: `Docs/0.93.0/TESTAR.md`.
Cem métodos previstos aprovados (históricos headless + gráficos V065/V093),
154 capturas novas e rebuild Windows com zero erros/avisos. Desempenho no
executável e aparelhos continuam não certificados; escopo completo no checklist.
Runner protegido: `Tools/ValidateSummonRemake.ps1 -FullSuite -CaptureUI -BuildWindows`.

v0.92.1 refina Itens com grade compacta, controles mais enxutos, seleção clara,
resumo hierarquizado e ações fixas. Atlas original pintado compartilhado por
família substitui as silhuetas geométricas. Testes nativos, golden e 128 capturas
novas passaram; aprovação visual e certificação em aparelhos permanecem pendentes.
97 métodos de validação aprovados e build Windows com zero erros/avisos.
Resultado e limites: `Docs/0.92.1/CHECKLIST.md`.
Comparação visual: `Docs/0.92.1/REVIEW.html`; cinco passos: `Docs/0.92.1/TESTAR.md`.

v0.92.0 integra o REMAKE 02: coleção reciclada de equipamentos/materiais,
filtros de seleção direta, localização real por herói/slot, comparação antes
de equipar e visualizações independentes por aba. Bolsas, consumíveis e itens
retidos no Salão de Memórias continuam consultáveis, sem recuperação indevida.
**Candidato com validação parcial:** os checks estáticos passaram; o guarda
de memória bloqueou a compilação antes de iniciar. Testes nativos, build,
capturas/aceite visual e desempenho ainda NÃO foram certificados.
Estado e cinco passos: `Docs/0.92.0/CHECKLIST.md` e `Docs/0.92.0/TESTAR.md`.

v0.91.2 corrige a dependência CanvasRenderer ausente das novas molduras e
medalhões, que causava MissingComponentException em PooledHero no recorte.
Auditoria aplica a mesma correção ao gráfico legado da ilha. Save 46, retratos
e gameplay preservados. **Validação parcial:** compilação gerenciada aprovada;
teste nativo sem GPU interrompido antes de executar pelo guarda de memória.
Pare/reinicie o Play Mode após recompilar. Estado: `Docs/0.91.2/CHECKLIST.md`;
cinco passos: `Docs/0.91.2/TESTAR.md`. Não há build/captura novos certificados.

v0.91.1 revisa a hierarquia da coleção: espaço prioritário para as cartas,
resumo lateral recolhível, controles compactos, medalhões originais sem letras
sobre o rosto, metadados completos e gestão contextual. Fotografias persistentes
e regras existentes preservadas. **Validação parcial:** compilação gerenciada
runtime/Editor sem erros/avisos, checks leves executados; Unity interrompido
pelo guard de memória de 80%. Capturas, aprovação visual, PlayMode, regressão
completa e build Windows continuam pendentes. `Docs/0.91.1/CHECKLIST.md`.
Runner protegido: `Tools/ValidateHeroRosterPolish.ps1 -FullSuite -CaptureUI -BuildWindows`.
Check leve do código real: `Tools/TestHeroRosterLayout.ps1`.

v0.91.0 integra o REMAKE 01 da coleção de Heróis: cartas/lista recicladas,
consulta do selecionado, filtros diretos combináveis, agrupamento por equipe,
busca sem acentos e visualizações nomeadas. Retratos fixos preservados; modelo
3D apenas sob demanda. Não expande regras de gameplay nem o formato do save 46.
**Candidato com validação parcial, não release visual aprovado:** domínio
intermediário passou 872 checks; últimos ajustes de UI/testes não compilados
por pressão de memória. Capturas, PlayMode final, regressão completa e build
Windows pendentes. Estado exato: `Docs/0.91.0/CHECKLIST.md`.
Runner protegido: `Tools/ValidateHeroRosterRemake.ps1 -FullSuite -CaptureUI -BuildWindows`.
Verificações leves: `Tools/CheckHeroRosterRemake.ps1` (não substituem Unity).

v0.90.1 remove a referência residual ao cache `paths` em
`TacticalNavMeshRuntime.OnDestroy`, corrigindo CS0103. Não reintroduz o cache
nem altera gameplay, navegação, save 46 ou arte. Estado de compilação/testes e
limites da validação: `Docs/0.90.1/CHECKLIST.md`.
As pendências funcionais da v0.90.0 abaixo não são encerradas por esse hotfix.

v0.90.0 trabalha, nesta ordem, navegação determinística, integridade de replay,
acesso às portas, exploit/softlocks e custo de moradores. Não inclui acabamento
artístico nem playtest humano. Save 46 preservado; novos campos são aditivos.
**Candidato de código, não build certificado:** a memória do PC interrompeu
a validação nativa; o dono autorizou conclusão parcial. Replays históricos
divergentes não foram regravados nem apresentados como restaurados.
Estado exato e próximos testes: `Docs/0.90.0/CHECKLIST.md`.
Runner: `Tools/ValidateProductionStability.ps1 -Native -FullSuite -BuildWindows`.

v0.89.0 reserva destinos/waypoints dos moradores e corrige o desvio circular
em pontos ocupados. Rotação suavizada, portas/grade/save 46 preservados.
Diagnóstico e capturas reais antes/depois com 48: `Docs/0.89.0/REVIEW.html`.
Testes, desempenho local e limites: `Docs/0.89.0/CHECKLIST.md`.
Runner protegido: `Tools/ValidateResidentDestinations.ps1 -FullSuite -CaptureNexus -BuildWindows`.
84 métodos sem GPU aprovados, Windows 0 erros/avisos, save preservado.
P03 global continua parcial: draws iguais, última janela CPU/GC pior; controlador
isolado abaixo de 1 ms/zero bytes não certifica os FPS do jogo completo.

v0.88.0 agrupa o subtipo de Itens por família: 11 famílias de armas e 11 de
armaduras, mantendo cada variante nos detalhes. Não modifica regras, IDs ou save.
Provas e limites em `Docs/0.88.0/CHECKLIST.md`.
Runner protegido: `Tools/ValidateEquipmentFamilies.ps1 -FullSuite -CaptureUI -BuildWindows`.

v0.87.0 mostra um resumo antes de devolver o controle à base: recompensas
realmente recebidas, níveis antes/depois e habilidades novas/evoluídas, sem
listar heróis inalterados. Torre, diária/semanal e exploração ativa/delegada.
Recibos pendentes persistem no save 46; continuar não concede nada de novo.
Testes/capturas/limitações em `Docs/0.87.0/CHECKLIST.md`.
Runner protegido: `Tools/ValidateMissionSummary.ps1 -FullSuite -CaptureUI -BuildWindows`.

v0.86.1 corrige MissingComponentException em EquipmentDetails/UiPopupLayer:
a instalação usa a igualdade de UnityEngine.Object para detectar componentes
ausentes (inclusive fake null), em vez de `??`. Nenhuma regra/save/arte muda.
Reprodução nativa anterior e teste de 200 reaberturas em `Docs/0.86.1/`.
Estado final de suíte/build/capturas: `Docs/0.86.1/CHECKLIST.md`.
Runner protegido: `Tools/ValidatePopupCanvas.ps1 -FullSuite`;
capturas só com opt-in explícito, não reativa a suíte gráfica suspensa.

v0.86.0 unifica a ameaça de contas novas na WorldIdentity: facção + família
de criaturas, com encontros coerentes na Torre e dungeons. Andares conhecidos,
missões em andamento e replays de contas antigas permanecem históricos;
essas contas mostram o aviso de mundo legado. Envelope do save continua 46.
JSON e modelo de dados passaram; execução C#/Unity, captura e build ainda
não certificados por pressão de memória. Estado em `Docs/0.86.0/CHECKLIST.md`.
Runner protegido: `Tools/ValidateWorldEncounters.ps1 -FullSuite -CaptureUI -BuildWindows`.
`Tools/CheckWorldEncounterData.ps1` valida dados/modelo, NÃO o gameplay.

v0.85.0 corrige a prioridade dos popups de equipamento/herói e famílias
auditadas. Canvas/raycaster/fundo próprios, ordenação acima da UI ativa,
sem scanner por quadro ou alteração de gameplay/save 46. Estado parcial em
`Docs/0.85.0/CHECKLIST.md`: testes leves passaram, captura/Unity/build pendentes
por memória. `Tools/ValidatePopupLayers.ps1 -FullSuite -CaptureUI -BuildWindows`
é o runner seguro; `Tools/CheckPopupLayers.ps1` não abre Unity. Não há novo
player certificado; não confundir compilação/teste numérico com aceite visual.

v0.84.0 corrige a perda de créditos do farm por saldo de UI desatualizado,
recolhe o tempo offline no início/retorno ao foco e concede 1 EXP por herói
em cada ciclo de 15 minutos, além da prática de coleta. O limite offline de
8 h e os tetos diários de gemas existentes foram preservados. Funções auditadas
mostram “BLOQUEADO — condição exata”; o tutorial mantém o atalho de continuação.
Save 46, IDs e arte protegida preservados. `Docs/0.84.0/CHECKLIST.md` registra
validação parcial: testes leves e compilação gerenciada não são PlayMode/build.
Teste sem Unity: `pwsh -File Tools/CheckFarmLifecycle.ps1`.
Runner opt-in: `Tools/ValidateFarmUnlocks.ps1 -FullSuite -CaptureUI -BuildWindows`.
Capturas reais e execução da suíte Unity continuam pendentes por memória.

v0.83.0 acrescenta coordenação local dos residentes: distância contínua,
prioridade/espera em cruzamentos, desvio seguro e uso exclusivo das portas.
Remove o teleporte usado para resolver bloqueios, sem trocar o BFS em grade,
consumir RNG da campanha ou alterar o formato do save (46).
Fonte/testes/limites em `Docs/0.83.0/`; teste leve:
`pwsh -File Tools/CheckResidentTraffic.ps1`.
Validação Unity opt-in: `Tools/ValidateResidentTraffic.ps1 -FullSuite -CaptureNexus -BuildWindows`.
O dono escolheu validação parcial por memória: capturas, P03, suíte Unity e
build desta versão ainda pendentes. O teste leve não certifica FPS.

v0.82.0 libera as quatro peças equipadas ao remover um herói vivo da equipe,
oculta mortos da lista normal e exige o Salão de Memórias construído para
abrir seu arquivo e recolher espólio recuperável. Mortos/itens legados ficam
retidos sem sumir; aniquilação permanece perda total. Save 46 preservado.
Estado em `Docs/0.82.0/`; runner `Tools/ValidateHeroLifecycle.ps1 -FullSuite`.
70 verificações novas, 505 principais e P02 passaram. Suíte ficou em 20/69
métodos por limite de memória; dono escolheu validação parcial. P21, capturas
e build pendentes. Flags opt-in `-CaptureUI` e
`-BuildWindows` existem para posterior validação segura. Sem arte nova.

v0.81.0 remove o teto de ouro da coleta, depósitos de produção e recompensas
de login/Agenda/Códice. A interface mostra somente o saldo de ouro; Arsenal e
Oficina continuam ampliando materiais, não ouro. Save 46 e IDs preservados.
Estado/testes em `Docs/0.81.0/`; comparação em `Docs/Economy/OURO-v0.81.0.md`.
Runner: `Tools/ValidateUncappedGold.ps1 -FullSuite -CaptureUI -BuildWindows`.
Não reabre benchmarks gráficos globais nem certifica dispositivos móveis.
Fonte/suíte headless validadas; build Windows e capturas completas pendentes:
o guarda interrompeu ambos ao atingir 81% de memória comprometida. Não há
release Windows certificada da v0.81.0; ver Docs/0.81.0/TESTES.md.

v0.80.0 repete invocações de ouro diretamente e confirma só gastos em gemas.
Preparar restaura Alterar Função, Definir Líder e Sugestão do Líder para a
equipe selecionada. Save 46; sem mudar sorteios, combate ou arte protegida.
Estado/testes/capturas em `Docs/0.80.0/`; causa raiz em Docs/Decisions.md.
Runner: `Tools/ValidateRepeatPreparation.ps1 -FullSuite -CaptureUI -BuildWindows`.
Não reabre testes gráficos gerais nem certifica dispositivos móveis.

v0.79.0 revisa o porte das 57 entradas de armas (56 armas + Sem arma).
Chakram e Grimório passam a aceitar ARMA GUARDADA; o slot continua limitado
a peças compactas, independentemente de usar uma ou duas mãos no ataque.
Aviso e orientação PT/EN incluem chakram. Save 46 e inventário preservados.
Auditoria por entrada, testes e captura delimitada: `Docs/0.79.0/`.
Runner: `Tools/ValidateStoredWeapons.ps1 -FullSuite -CaptureUI -BuildWindows`.
Não reabre a suíte gráfica geral nem certifica dispositivos móveis.

v0.78.0 corrige o currículo do Campo: Mobilidade não desenvolve/evolui arma,
Guarda pratica só escudo e Armas respeita as famílias realmente equipadas.
Refinamento coletivo e fusões filtram toda a disciplina da skill, não seu
texto de flavor. Físico continua preparando FOR/VIT, sem EXP ou arma fictícia.
Save 46, progresso anterior e regras de combate preservados.
Tabela antes/depois: `Docs/Balance/TREINO.md`; provas/limites: `Docs/0.78.0/`.
Runner: `Tools/ValidateTrainingMapping.ps1 -FullSuite -BuildWindows`.
Não retoma testes gráficos gerais nem certifica aparelhos.

v0.77.0 integra a batalha do prólogo ao Novo Jogo: abertura → vila em
chamas → invocação → construção/equipe → Torre. Não é preciso procurar
uma missão na aba Torre. O arquivo antigo mostra concluído/pulado e exige
confirmação para rever. Pular tutorial também pula o prólogo pendente.
Save 46 e contas antigas preservados; nenhuma arte ou dependência nova.
Guia: `Docs/0.77.0/CHECKLIST.md`; capturas: `Docs/0.77.0/REVIEW.html`.
Runner: `Tools/ValidatePrologueFlow.ps1 -FullSuite -CaptureUI -BuildWindows`.
As capturas são delimitadas a este fluxo; não certificam dispositivos móveis.

v0.76.0 adiciona a Agenda offline: metas no Nexus, missões diárias/semanais
por data UTC após o andar 5, sequência de visitas, Códice com marcos,
evento de arco em JSON e exportação opcional de métricas locais.
Save 46 preservado; nenhuma simulação de combate, arte ou pacote novo.
Guia/checklist: `Docs/0.76.0/CHECKLIST.md`; galeria: `Docs/0.76.0/REVIEW.html`.
Runner: `Tools/ValidateReturnLoop.ps1 -FullSuite -CaptureUI -BuildWindows`.
Projeção que consome os relatórios P21: `Tools/ProjectReturnBudget.ps1`.
Limites offline, consentimento e premissas em `Docs/Economy/RETENCAO-v0.76.0.md`.
Capturas mobile são proporções renderizadas em Windows, não aparelhos.

v0.75.1 corrige a Pesquisa/Estudo Mágico que fechava após cada ponto.
Agora atualiza valores/moedas sem reconstruir a base nem reemitir seleção.
Reprodução e resultados: `Docs/0.75.1/CHECKLIST.md`,
`RELEASE_NOTES-v0.75.1.md`. Runner com watchdog:
`Tools/ValidateResearchPanel.ps1 -FullSuite -CaptureUI -BuildWindows -GraphicsBuild`.
Captura restrita à tela solicitada; não reativa a suíte gráfica completa.
Save schema 46 e regras de pesquisa preservados.
PlayMode/revisão de três capturas e regressão aprovados; build Windows
gerado com 0 erros/avisos. Isso não certifica FPS nem aparelho mobile.

v0.75.0 fecha classe, atributos, habilidades e equipamento das novas
invocações num pacote coerente. Regras em JSON usam a taxonomia existente;
preserva estrelas/garantia/RNG e orçamento de pontos, sem recalcular heróis
antigos. Save schema 46; nenhuma arte ou dependência nova.
Ordem de geração/regras: `Docs/0.75.0/GERACAO.md`. Amostra pareada e casos
de borda em CSV; limites e cinco passos em CHECKLIST, regressão em TESTES.
`RELEASE_NOTES-v0.75.0.md`.
Runner: `Tools/ValidateSummonCoherence.ps1 -FullSuite -BuildWindows`.
Gráficos continuam suspensos; Android/iOS não validados em dispositivo.

## Histórico recente

v0.73.0 formaliza ligação principal–anexo/anexo–anexo por borda e reserva
o conjunto completo de anexos + footprint fundido na auto-colocação.
Oficina e Salão Mágico compartilham a busca; escolhas manuais e layouts
existentes preservados, sem alteração no save schema 46 ou RNG.
Regras, testes e limitações em `Docs/0.73.0/REGRAS-FUSAO.md`,
`Docs/0.73.0/CHECKLIST.md` e `RELEASE_NOTES-v0.73.0.md`.
Runner guardado: `Tools/ValidateFusionPlacement.ps1 -FullSuite -BuildWindows`.
Capturas continuam pendentes enquanto os testes gráficos estão suspensos.

v0.72.0 implementa jardins/relevo externo, piso com a técnica P22 das arenas
e muralha própria em cada seção. Rotinas ganham bancos, fila da Cafeteria e
reações; Isel/Códice e Configurações ficam acessíveis dentro do jogo, com
aviso de nível da Praça. Grade, regras, RNG e save schema 46 preservados.
Aceite visual e desempenho P03 ainda não certificados: gráficos continuam
suspensos pelo dono. Estado honesto, testes e cinco passos de verificação
em `Docs/0.72.0/CHECKLIST.md` e `RELEASE_NOTES-v0.72.0.md`.
Runner sem GPU e com proteção de memória:
`Tools/ValidateLivingNexus.ps1 -FullSuite -BuildWindows`.

v0.71.0 aumenta gemas com alvo explícito de uma Avançada em 7–9 dias de
rotina antes da semanal e 5–7 depois (modelo, não medição humana). Produção
tem teto por nível/ofício/modo/dificuldade; Forja nv.1 sem trabalhador Ultra
Inferno perfeito no máximo D. Itens já criados não são rebaixados; schema 46.
P21 antes/depois, 1.400 combinações e regressão headless aprovada em
`Docs/0.71.0/`. Windows gerado: 0 erros, dois avisos de iluminação por execução
sem GPU; zero avisos e aceite visual ainda pendentes, capturas suspensas.
Consulte `RELEASE_NOTES-v0.71.0.md`,
`Docs/0.71.0/CHECKLIST.md`, `Docs/Economy/GEMAS.md` e
`Docs/Balance/PRODUCAO-v0.71.0.md`. Runner sem gráficos e com watchdog:
`Tools/ValidateEconomyProduction.ps1 -FullSuite -BuildWindows`.

v0.70.0 permite trocar arma/armadura pela ficha de integrante de equipe,
com antes/depois e confirmação. Itens ganha aba Materiais com estoque e filtros;
subtipo de equipamento fica destacado. Ouro explica a capacidade e abre o
Arsenal/Oficina, cujo aumento de capacidade foi restaurado no catálogo.
Save permanece em 46. 206 checks de dados/estrutura e compilação gerenciada
runtime/Editor passaram (0 erros/avisos); não equivalem a gameplay/build.
Unity sem gráficos parou pela proteção de memória. PlayMode/suíte completa/
build/capturas permanecem pendentes. Testes gráficos continuam suspensos.
Veja `RELEASE_NOTES-v0.70.0.md` e `Docs/0.70.0/CHECKLIST.md`.
Runner leve: `Tools/CheckItemsData.ps1`; Unity: `Tools/ValidateItemsDetails.ps1`.
`-IncludeUI` depende de autorização/margem; não há executável novo certificado.

v0.68.0 separa Heróis por equipe (1–5) e Sem equipe; os filtros usam as
sete funções atribuídas e as oito raças. Retratos pré-P23 são invalidados
por revisão visual e recapturados ao abrir cada página, pelo mesmo modelo
do preview, sem apagar os PNGs antigos. A fotografia continua fixa até
o próximo avanço. Save permanece em 46.
53 verificações leves e compilação C# isolada passaram; execução Unity,
comparação visual, suíte integral e build estão pendentes após interrupção
por segurança de memória. Não houve teste gráfico nesta entrega.
Veja `RELEASE_NOTES-v0.68.0.md` e `Docs/0.68.0/CHECKLIST.md`.
Runner leve: `Tools/CheckHeroRosterLightweight.ps1`.
Runner Unity guardado: `Tools/ValidateHeroRoster.ps1 -CoreOnly`;
`-IncludeUI` é explícito e só deve ser usado após autorização para gráficos.

v0.67.0 torna o tutorial parte do fluxo normal: Novo Jogo inicia a abertura,
abas/funções dependentes mostram bloqueio com atalho de continuação e pular
exige confirmação. O FTUE novo governa a navegação sem reativar o prólogo
legado. A DEMO não pula tutorial. Save permanece em 46.
Evidências e limites: `RELEASE_NOTES-v0.67.0.md`, `Docs/0.67.0/CHECKLIST.md`.
Runner headless: `Tools/ValidateTutorialFlow.ps1 -CoreOnly` (sem P21 pesado).
31 métodos de domínio aprovados; gráficos, P21 completo e build desta
entrega estão pendentes/interrompidos por segurança. `-IncludeUI` e builds
só devem ser usados com margem no host; `-NoGraphicsBuild` é opcional para
o build, não prova de paridade visual. Veja `Docs/0.67.0/SUITE.md`.


v0.66.0 torna as recusas compreensíveis: valor atual, alvo e ação recomendada
nos cards de Heróis, Preparar e Equipe, antes de tentar partir. Exigências de
uma equipe Fora de Controle são reconstruídas a partir dos heróis. Campanha,
eventos sociais e missões usam templates compartilhados com o P17; a projeção
visual conserva os bytes históricos dos replays. Save permanece em 46.
Evidências e limites: `RELEASE_NOTES-v0.66.0.md`, `Docs/0.66.0/CHECKLIST.md`.
Runner: `Tools/ValidateDemandText.ps1 -IncludeUI -BuildWindows`.

v0.65.0 refina a cerimônia existente dos heróis e acrescenta sua equivalente
para equipamentos. Resultados permitem abrir a ficha sem sair e repetir
o mesmo altar/quantidade com confirmação de gasto. O chão legado da cena
principal usa agora uma referência válida ao shader URP, corrigindo o magenta.
Taxas, RNG, garantia e formato de save 46 permanecem. Evidências/limites em
`RELEASE_NOTES-v0.65.0.md` e `Docs/0.65.0/CHECKLIST.md`.
Runner: `Tools/ValidateSummonCeremonies.ps1 -IncludeUI -BuildWindows`.

v0.64.0 torna todos os feitos/títulos desbloqueados passivas permanentes,
sem equipar e sem slots por estrela. As missões já iniciadas e replays
conservam seus snapshots históricos; o save externo permanece em 46.
Consulte `RELEASE_NOTES-v0.64.0.md`, `Docs/0.64.0/CHECKLIST.md` e
`Docs/Economy/TITULOS-PERMANENTES-v0.64.0.md` para evidências e limites.
Use `Tools/ValidatePermanentFeats.ps1` para a suíte de domínio com proteção
de memória. A suíte gráfica integral continua separada e não certificada.

v0.63.0 expande o kit modular a todas as oito raças jogáveis a pé e
montadas, com malhas autorais para o cavalo e novas armas de fogo/arremesso.
Consulte
`RELEASE_NOTES-v0.63.0.md` e `Docs/0.63.0/CHECKLIST.md` para medições e limites.
A suíte gráfica ficou parcial após uma tela azul do host. A retomada de
testes isolados usa `Tools/InvokeGuardedUnityCheck.ps1`, com limites de
memória; veja `Docs/0.63.0/HOST_STABILITY.md` antes de repetir cargas longas.

v0.62.0 acrescenta feitos por herói/conta, títulos equipáveis com efeitos,
despertares raros por crise/arma e livros suplementares da Loja de Combate.
Save externo 46; missões/replays antigos mantêm suas regras. Consulte
`RELEASE_NOTES-v0.62.0.md` e `Docs/0.62.0/CHECKLIST.md` para provas e limites.

v0.61.0 integra diária/semanal por data UTC, exploração autônoma com carteiras,
foco e relatório de retorno, Masmorras internas/Pedra de Advento e farm com
grupo fixo enquanto outro joga a Torre. Save externo 45, sem reset de recursos
ou replays. Consulte `RELEASE_NOTES-v0.61.0.md`, `Docs/0.61.0/CHECKLIST.md` e
`Docs/Economy/DUNGEONS-v0.61.0.md` para provas e limites. A escassez global de
gemas não está certificada; Android/iOS não foram validados em dispositivo.

v0.60.0 integra Câmara de Conversão/Pedra do Espírito, Evolução Intermediária
no avanço ★2→★3, escolha de três classes com adiamento, instrutor/duelo nv.3,
treino físico solo temporizado e curvas calibradas em dados. Save externo 44;
progressão conquistada e replays históricos preservados. Consulte
`RELEASE_NOTES-v0.60.0.md`, `Docs/0.60.0/CHECKLIST.md` e
`Docs/Balance/PROGRESSAO.md` para evidências e limitações da validação.

v0.59.0 integra a Praça automática, XP da conta, novas seções da base e gestão
de dormitórios por andar. Anexos encadeados acompanham a instalação principal
ao mover/girar; a Oficina conserva os trabalhadores dos módulos absorvidos.
Casa de Banho/Saguão, comida/acesso/conforto e desbloqueios de pesquisa usam
regras versionadas em `Content/v1/settlement.json`. Formato externo do save: 43,
sem reset de progresso. Consulte `RELEASE_NOTES-v0.59.0.md`,
`Docs/0.59.0/CHECKLIST.md` e `Docs/Balance/BASE.md` para provas e limitações.

v0.58.0 adiciona o Guardião dos Três Selos no andar 20: quinze heróis,
envio condicionado de três equipes, captura de fontes de imunidade,
bênção por padrão, fases e lacaios. Pedras da Regeneração controlam a
reentrada em chefes. Consulte `RELEASE_NOTES-v0.58.0.md`,
`Docs/Balance/ANDAR20.md` e `Docs/0.58.0/CHECKLIST.md` para evidências e limites.
Formato 43; snapshots completos de missão são preservados ao carregar.
Cena isolada: menu **Infinite Gacha > Validation > v058 > Floor 20**,
abrindo o Editor com `-infiniteGachaValidation`. Não usa o save pessoal.

v0.57.0 integra mortalidade permanente, consequências mentais e o Salão de
Memórias. Consulte `RELEASE_NOTES-v0.57.0.md` e `Docs/0.57.0/CHECKLIST.md`.
Formato do save 42; expedições/replays anteriores conservam suas regras. Saves
pessoais não são usados como saída dos runners de validação.

v0.56.0 adiciona simuladores headless de economia, invocações, progressão,
equipes e corrupção de saves, mais runner de uma hora no player.
`Tools/ValidateEconomy.ps1` gera CSVs e impõe gates antes dos builds.
Leia `Docs/Economy/SIMULACAO.md` e `Docs/0.56.0/CHECKLIST.md`: há softlocks
registrados e os bots não completaram a campanha até o andar 100.
Na v0.56.0 o formato do save era 41, com checksum opcional no JSON e proteção
de backup recuperado. Não há mudança de balanceamento ou novas mecânicas.

v0.55.0 implementa mundo original por conta (P17): identidade persistida por
seed, raças/culturas e facções coerentes, dificuldade/biomas ligados à Torre,
12 templates de papel e oito cenas com escolhas sociais, log e memória.
Contas anteriores mantêm identidade legada e seus registros/replays.
Menu Editor: **Infinite Gacha > Worlds > Seed inspector**. Consulte
`Docs/Story/WORLD_GENERATION.md`, `Docs/Story/STORY_BIBLE.md` e
`Docs/0.55.0/CHECKLIST.md` para limites da autoria, arte e testes.

v0.54.0 introduz o primeiro contato guiado P14 somente em contas novas:
abertura, cerimônia, construção real, equipe, missão, síntese, treino e gancho
do andar 5. Códice reabrível e métricas exclusivamente locais por consentimento.
DEMO é uma compilação separada com limite de 10 andares. Consulte
`RELEASE_NOTES-v0.54.0.md` e `Docs/0.54.0/CHECKLIST.md` para provas e pendências.
O ritmo de 15 minutos requer playtest humano; capturas de proporções móveis
no Windows não são certificação de aparelho.

v0.53.0 adiciona impacto visual de combate P13: relógio de apresentação separado,
partículas e números TMP limitados, telegraphs, avisos de habilidade e opções de
acessibilidade. Naquela versão, sem novas regras de combate, o formato de save permanecia 41.
Consulte `RELEASE_NOTES-v0.53.0.md`, `Docs/0.53.0/CHECKLIST.md` e
`Docs/Perf/COMBAT_VFX.md`. Certificação em aparelhos e revisão artística final
continuam pendentes.

v0.52.0 introduz áudio offline P12: mixer, seis volumes persistidos, pool com
prioridades, música por contexto e reações textuais. Os WAVs são placeholders
originais gerados no Editor, não áudio artístico final. Consulte
`RELEASE_NOTES-v0.52.0.md`, `Docs/Audio/AUDIO_BIBLE.md` e
`Docs/0.52.0/CHECKLIST.md`. Testes reais de áudio em celulares continuam pendentes.

v0.51.0 adiciona a cerimônia de invocação P23, cartas viráveis, taxas reais,
histórico de 100 resultados, álbum e identidades de destaque por arco.
Custos, raridades, magia e garantia compartilhada de 300 são preservados.
Consulte `RELEASE_NOTES-v0.51.0.md`, `Docs/0.51.0/CHECKLIST.md` e
`Docs/Economy/GEMAS.md`. A qualidade artística final e aparelhos móveis
continuam exigindo validação própria.

v0.50.0 inicia a revisão visual P22: tema e prefabs de interface, HUD compacto
do combate, briefing resumido e solo/cenário estilizados por bioma. A revisão
visual completa ainda está em progresso; consulte o checklist para limites reais.

v0.49.0 migrou a apresentação para URP 14 e introduziu perfis de qualidade,
compatibilidade do kit Blender e benchmarks isolados de Nexus, combate e
invocação. A meta de FPS em hardware-alvo ainda não está certificada; veja
`RELEASE_NOTES-v0.50.0.md`, `Docs/0.50.0/CHECKLIST.md` e `Docs/Perf/BUDGET.md`.

v0.48.0 inicia a camada de ações compartilhada para teclado/mouse e toque e
prepara builds Android/iOS. A validação em dispositivo móvel ainda está
pendente; veja `RELEASE_NOTES-v0.48.0.md` e `Docs/0.48.0/CHECKLIST.md`.

v0.47.0 inicia a localização PT-BR/EN com tabelas JSON offline e preferências de
acessibilidade persistidas. A migração textual completa ainda está em andamento;
consulte `RELEASE_NOTES-v0.47.0.md`, `Docs/0.47.0/CHECKLIST.md` e o inventário
`Docs/Localization/CSharpStrings.csv` antes de apresentar esta versão como
localizada para público global.

v0.46.0 move os catálogos de construções, combinações de habilidades,
materiais, taxonomia de equipamentos, nomes de classes, missões e balanceamento
para JSON versionado em `Assets/Resources/Content/v1`. O Editor valida os
dados antes do build; consulte `RELEASE_NOTES-v0.46.0.md` e
`Docs/0.46.0/CHECKLIST.md`. Saves e replays permanecem no formato anterior.

v0.45.4 separa vistas e simulação em partial classes e introduz eventos tipados
sem alterar o resultado determinístico. Veja `Docs/Architecture.md`,
`Docs/0.45.4/CHECKLIST.md` e `RELEASE_NOTES-v0.45.4.md`.

v0.45.2 concentra-se em desempenho e estabilidade da apresentação, sem novas
mecânicas. Resultados, limitações e como reproduzir os testes estão em
`Docs/0.45.2/CHECKLIST.md`, `Docs/0.45.2/TESTES.md`,
`Docs/0.45.2/PERFORMANCE.md` e `RELEASE_NOTES-v0.45.2.md`.
Capturas do executável: `Docs/0.45.2/REVIEW.html`.
A meta de 60 FPS no hardware-alvo ainda precisa ser certificada.

Fatia visual modular em revisão, sem novas mecânicas. Fontes Blender, FBX,
rigs humanoides, LODs, atlas, oito famílias de armas e integração ao jogo.
Veja `Docs/Visual-v044/CHECKLIST.md` para distinguir concluído, parcial e pendente.
Laboratório: `Infinite Gacha > Visual v044 > Character laboratory`.
Cena isolada de revisão: `Assets/Scenes/CharacterVisualSlice.unity`.
v0.44.2 corrige o sentido da flexão dos joelhos e a empunhadura, iniciando a
expansão autorizada: 6 rostos, 10 penteados e 3 portes nas duas anatomias.
Galeria com capturas e vídeo real: `Docs/Visual-v044/REVIEW.html`.
Direção anterior aceita provisoriamente; acabamento final ainda em revisão.
v0.44.3 corrige a empunhadura invertida: guarda e lâmina ficam do lado do
polegar/indicador. Teste anatômico nas duas mãos e capturas em `Grip/`.

v0.45.0 separa torso, calças, botas e cinto: 12 variantes de torso, 6 inferiores,
3 botas e proteções leve/média/pesada. Lança, machado e martelo têm FBX e ataques
próprios. Ajuste de apoio dos pés respeita a altura do personagem, sem mover a
navegação. Consulte `RELEASE_NOTES-v0.45.1.md` e a galeria atualizada; o polimento
artístico e a meta de desempenho comercial continuam sujeitos à validação.

v0.45.1 corrige o sentido do golpe/repouso do machado, acrescenta forro justo
sob armaduras e revisa olhos, cabelo, materiais e ciclos de movimento.
Comparações diretas em `Docs/Visual-v044/Polish`, mantendo a v0.45.0 recuperável.

Protótipo Unity offline com um ciclo curto e integrado: administrar o Nexus 3D,
desenvolver a base e os heróis, preparar uma equipe, subir a Torre, receber o
espólio e retornar ao Nexus.

v0.43.0 adiciona gravação persistente e reprodução isolada dos andares, com o
estado inicial e a trilha tática completa, arquivo das 20 gravações mais recentes
e verificação determinística no encerramento. Também fixa o marco de balanceamento
de um herói ★2 forte no nível 15 em 120 XP, sem criar uma estatística visível de
“poder”. Veja `RELEASE_NOTES-v0.43.0.md`.

v0.42.0 coloca o emblema da classe no topo das cartas, restringe o primeiro
nível da pesquisa de reação aos heróis realmente mais utilizados e faz a curva
de EXP crescer com as estrelas sem resetar o nível durante a promoção. Heróis
carregam uma dose pequena por padrão; a nova bolsa de cintura, criada na
Carpintaria/Oficina, leva três pequenas ou uma média e frascos podem quebrar em
impactos ou no manuseio. Veja `RELEASE_NOTES-v0.42.0.md`.

v0.41.0 adiciona três linhas persistentes de pesquisa, classes procedurais
separadas das funções táticas, missões especiais mais frequentes nos mundos de
alta dificuldade e um catálogo multicultural de armas e armaduras com maestria
por categoria e efeitos reais. As cartas passam a usar bronze em ★1–2, prata em
★3–4, ouro em ★5–6 e diamante em ★7. Veja `RELEASE_NOTES-v0.41.0.md`.

v0.40.0 transforma a apresentação dos heróis em cartas persistentes: a frente
registra a aparência e os equipamentos no momento da invocação ou avanço de
estrela, enquanto o verso mostra o modelo 3D vivo. A progressão social agora
inclui recusas de missão, exigências, obediência ao líder, grupos Fora de
Controle, treino coletivo de até quatro pessoas e conflitos reais durante o
combate. A Torre também passa a organizar sua narrativa em arcos de dez andares.
Veja `RELEASE_NOTES-v0.40.0.md`.

v0.39.0 reorganiza novas Salas de Espera ao redor de uma praça central inspirada
na referência conceitual, preservando bases existentes. O novo Salão do Avanço é
um anexo físico da Câmara de Síntese: nele, Vento(D-) + Fogo(D-) + Água(D-)
formam a Pedra de Avanço Menor, agora obrigatória para subir heróis de estrelas
baixas. A Loja de Combate também vende presentes por ouro; cada pessoa pode
aceitar ou recusar conforme seus gostos, e itens abaixo de 10 mil não concedem
atributos nem EXP. Veja `RELEASE_NOTES-v0.39.0.md`.

v0.38.0 separa Missão Diária, Dungeon Diária e Dungeon de Exploração em três
atividades reais. Explorações únicas surgem a cada dez andares, misturam coleta
com guardiões ativos e entregam materiais raros, Pedras de Avanço e gemas. Replays
da Torre preservam a recompensa integral, andares especiais pagam melhor, os
andares 1–2 foram suavizados e a Sala de Espera revela seu nome verdadeiro após
o décimo andar. O condicionamento por dor agora é uma decisão autônoma do herói,
nunca uma ordem do jogador. Veja `RELEASE_NOTES-v0.38.0.md`.

v0.37.0 amplia a economia de construção e refaz a arquitetura procedural do
Nexus. Combates, elites, chefes, objetivos opcionais e cargas entregues nas
dungeons agora rendem lotes mais úteis; Arsenal e Oficina passam a sustentar a
capacidade de materiais da cidade. Todas as instalações recebem pódios,
fachadas, entradas, telhados, emblemas e silhuetas estilizadas próprias, com
progressão visual coerente e contorno toon mais expressivo. Veja
`RELEASE_NOTES-v0.37.0.md`.

v0.36.0 cria arcos narrativos persistentes entre andares. As pistas dos andares
5, 6, 8 e 9 convergem na defesa de Valemural no andar 10: duas equipes sustentam
a cidade e a ponte, 500 guardas enfrentam uma horda de 3.240 integrantes e a
cavalaria só chega se ambas as frentes resistirem. Montarias encontradas ou
abandonadas no campo podem ser recuperadas; Hipismo define a eficiência de uso.
Um segundo arco conecta os andares 14, 17, 19 e 20. Veja
`RELEASE_NOTES-v0.36.0.md`.

v0.35.0 transforma a Loja de Combate em menu global, corrige a sobreposição do
Campo de Treino e aplica uma direção visual manhwa/anime coesa à tela inicial,
Nexus, menus, modais, botões e HUD tático. A nova moldura da interface usa painéis
escuros, acentos contextuais, navegação compacta e arte astral própria. Veja
`RELEASE_NOTES-v0.35.0.md`.

v0.34.0 limita a arma guardada a armas compactas, corrige a combinação indevida
de esgrima/impacto, torna os primeiros andares mais exigentes e reduz fortemente
a frequência de equipamentos raros. Os andares agora variam entre interiores e
cidades, facções avançadas recebem líderes e variantes, golpes atingem pontos
vitais e a Loja de Combate vende livros de progressão suplementar. O HUD de
combate foi condensado em painéis legíveis e a identidade dos inimigos pode ser
revelada sob demanda. Veja `RELEASE_NOTES-v0.34.0.md`.

v0.33.0 estabiliza os residentes do Nexus e acrescenta a vertente mágica da
base: Pesquisa Mágica, Alquimia e Biblioteca formam o Salão Mágico; poções usam
materiais, chance automática ou quatro minijogos manuais. A Sala de Táticas libera
novas ordens e formações. O décimo andar é uma missão especial de duas equipes,
com a Estátua das Deusas Gêmeas e derrota irreversível.

v0.32.0 tornou cada andar uma definição persistente: objetivo, fases, inimigos,
atributos, campo e clima são idênticos em toda repetição. Também adiciona
invocação premium, magia rara, círculos sociais, rivalidade/duelos, nomes de
grupos, treino coletivo por recursos e EXP residual baixa na Síntese. Detalhes
e testes em `RELEASE_NOTES-v0.32.0.md`. Consulte também `RELEASE_NOTES-v0.32.1.md`
e `RELEASE_NOTES-v0.32.2.md`. As mudanças atuais estão em `RELEASE_NOTES-v0.43.0.md`.

Abra `Assets/Scenes/GachaDemo.unity` no Unity 2022.3.62f3 e pressione Play. A
tela inicial oferece Continuar, Novo Jogo, Configurações e Sair. Saves da
v0.18.1 são migrados sem resetar saldos, heróis, equipamentos, equipe ou Torre.

Na v0.31.0, os residentes atravessam as portas e permanecem dentro das instalações;
a Oficina fundida substitui seus departamentos antigos nas rotinas. Dungeons diárias
combinam cinco biomas e cinco dificuldades, materiais possuem identidade/rank fixos,
e caça, coleta, carne, culinária e Pedras de Atributo participam da progressão.
Combinações assimilam suas habilidades de origem, respeitam sinergia e limite por
estrelas. Itens superiores recebem nomes e efeitos especiais funcionais, andares
podem formar fluxos vinculados e invocados raros podem chegar equipados.

Consulte `RELEASE_NOTES-v0.31.0.md` para o roteiro de teste, arquivos alterados,
validações realizadas e limitações conhecidas.
