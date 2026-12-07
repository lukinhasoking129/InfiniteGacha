# Backlog de produção

## Kit modular por raça e montaria — auditoria de 29/09/2026

- **Dwarf (prioridade 1; ~8,33% no P17):** faltam corpo/rosto robustos,
  cabelo/barba compatíveis com as roupas e as duas anatomias; não liberar
  `Supports` antes de FBX, LODs, sockets e capturas no Nexus/combate.
- **Fae (~7,22%):** faltam orelhas e asas próprias, compatibilidade de capa,
  armadura, LOD e animação sem interseções.
- **Sylvan (~4,44%):** faltam orelhas próprias e perfis faciais coerentes.
- **Beastkin e Draconid (~3,89% cada):** faltam respectivamente focinho/
  orelhas/cauda e chifres/escamas/cauda, com roupa/armadura adaptadas.
- **Demonkin e Revenant (~2,78% cada):** faltam chifres/cauda e a linguagem
  anatômica/material de morto-vivo. A cor de pele do fallback não constitui
  peça modular pronta.
- **Montaria:** não há rig/pose sentada no kit. O legado eleva o cavaleiro,
  mas mantém pernas de caminhada; produzir ação sentada, ajuste das roupas e
  desligar apoio de pés antes de admitir `unit.mounted` no kit.
- **Armas:** as famílias `Firearm` e `Thrown` não têm modelos modulares. A
  taxonomia também representa funda/zarabatana por arco e varinha/grimório
  por cajado; não marcar essas representações como arte final específica.

Estimativas de frequência acima derivam dos pesos dos três temas e das
culturas em `Worlds/world-generation-v1.json`; não são amostra empírica de
invocações. Para legado, o percentual humano varia por save. Pedido de arte,
critérios de liberação e plano incremental: `Docs/Requests/modular-races-v063.md`.
O fallback de primitivas permanece obrigatório onde não houver peças prontas.

## P13 — risco anterior de determinismo da navegação

- Prioridade sugerida: alta. `TacticalNavMeshRuntime` expira caminhos por
  Time.unscaledTime; testes nativos A/B sob cargas diferentes divergiram.
- Próxima tarefa proposta: alinhar validade do cache ao tick lógico já existente,
  sem mudar regras de colisão/caminhos. Criar golden com NavMesh ativo, replays
  de cena e cargas/framerates diferentes antes de qualquer alteração.
- Fora do escopo da v0.53.0: esta versão somente altera apresentação.
- Não confundir golden de domínio/replay com certificação da navegação nativa.

## P13 — acabamento visual

- Trilhas por sockets reais da arma e contatos dos pés; pedido em
  `Docs/Requests/p13-combat-impact.md`. Caminhos de arte protegidos intactos.
- Metadados estáveis de elemento/rank por habilidade, para substituir o fallback
  de afinidade/equipamento/função sem inferir efeito oculto.
- Aprovação artística de partículas/contorno/flash e medição em aparelhos reais.

## P14 — validação e acabamento após o primeiro contato

- Playtest humano cronometrado: metas de primeira invocação/combate, clareza,
  primeira recusa e interesse em retornar. Bots acelerados não certificam emoção.
- Aprovar iluminação/pose do primeiro retrato e legibilidade visual da cerimônia;
  manter autoria de arte protegida. Nenhuma raridade excepcional garantida por estética.
- Ensaiar a introdução com mais seeds, estratégias e recusas/óbitos: o percurso
  automático certificado tem fixture reproduzível, não cobre toda decisão humana.
- Revisar economia legada da capacidade inicial: captura mostra 1000 ouro/500
  de capacidade antes de melhorias. P14 preserva 1000 e não refatora armazenamento;
  uma futura correção deve preservar saves/golden e definir o excedente explicitamente.
- Conectar CTA a uma URL oficial quando o dono publicar a página; hoje interesse
  é somente local, sem email, serviços externos ou falsa confirmação de wishlist.

## v0.56.0 — economia e robustez: riscos reproduzidos

- **P0 — NO_LIVING_HERO_NO_PULL:** nenhum sobrevivente e nenhum saldo para
  invocar bloqueiam a campanha. Definir se isso é término intencional e como a
  interface o comunica; não adicionar resgate que contradiga a morte permanente.
- **P1 — DUNGEON_EMPTY_EXIT_GOLD:** entrar/sair imediatamente da dungeon diária
  sem entregar materiais paga 30 ouro. Corrigir o pagamento com regressão de
  coleta/depósito/saída e de recompensas legítimas; sem mudar outros ganhos.
- **P1 — CAMPAIGN_BLOCKED_F10 / TEN_HERO_GATE:** seis bots chegam ao 9, recrutam
  tarde e param na exigência de dez membros dispostos. Antes de rebalancear,
  testar política de farm/treino/recrutamento antecipado e comparação humana.
- **P1 — ALL_TEAMS_REFUSE / LEVEL_CAP_CATALYST:** testar saída quando todas as
  exigências sociais ou requisitos de avanço concorrem com saldos esgotados.
  As opções atuais existem, mas não foi demonstrada uma saída em todo estado.
- **P2 — cobertura:** ampliar seeds/composições e corpus histórico original;
  campanhas adaptativas completas 1–100; economia de presentes/cozinha/alquimia.
- **P2 — observabilidade:** medir bytes GC/frame em player com contador válido,
  acompanhar picos de objetos/materiais e executar soak em Android/iOS reais.
  Contadores ausentes permanecem não medidos, não são zero.
- **P2 — legibilidade na carga:** captura real com 40 residentes mostra nomes
  sobrepostos em aglomeração; HUD de combate não exibe os dez blocos ao mesmo
  tempo. Revisar culling de etiquetas/enquadramento/lista em tarefa de UI,
  sem interpretar estas capturas de estresse como aprovação artística.

Reproduções, hipóteses e CSVs: `Docs/Economy/SIMULACAO.md`.

## Base v0.59.0 — complementos fora desta entrega

- **P1 — BASE_DOOR_REACHABILITY:** o customizador valida footprints, bordas,
  colisões e conexão dos anexos, mas pode permitir disposições que fecham
  uma porta/passagem. Acrescentar validação global de rotas com preview de
  acesso, preservando bases migradas e sem deslocamento silencioso.
- **P2 — interiores:** pisos visitáveis, móveis posicionáveis e cenas de
  moradores reassistindo replays; completar arte das seções e anexos conforme
  `Docs/Requests/base-v059-graphics-p05.md`.
- **P2 — equilíbrio:** playtest humano das novas curvas de Praça/conta,
  custos/conforto e bônus de materiais. O golden econômico histórico não é
  uma certificação dessas curvas novas.

## v0.63.0 — acabamento após cobertura modular

- **P1 — montarias raciais:** a pose sentada já funciona nas oito raças;
  aprofundar vestes próprias, estribos, IK e animação prolongada de combate,
  especialmente as proporções extremas Dwarf/Draconid.
- **P1 — interação com rédeas:** animação/IK de ao menos uma mão nas rédeas
  quando a arma permite, preservando arma/escudo e ações de combate.
- **P2 — granularidade de armas:** famílias aceitas com representante visual
  genérico ainda precisam de modelos próprios por subtipo, por exemplo
  funda/zarabatana e varinha/grimório. Gate por família não significa que
  cada item já tem silhueta única.
- **P2 — leitura das raças:** melhorar face/focinho de Beastkin, expressões
  e materiais de Revenant e anatomia das asas Fae em movimento. Capturas
  estáticas não equivalem a aprovação de animação prolongada.
- **P2 — hardware:** medir build no hardware-alvo P03 e em Android/iOS reais;
  cobertura modular/triângulos locais não certificam FPS nem termal.

## v0.74.0 — limites de composição e dívida identificada

- **P1 — checksums históricos:** todos os 20 replays pessoais comparados
  já divergiam dos checksums gravados antes da v074, embora reproduzam o
  mesmo hash antes/depois. Auditar versões originais, projeção de checksum
  e migração de snapshots numa tarefa própria, sem apagar histórico.
- **P1 — aceite visual:** capturas/PT-EN/pseudo-loc e limites de nome em
  cards/HUD; testar 20–50 heróis de raças/coortes variadas após liberação
  dos gráficos. Não houve captura, aprovação de silhueta ou FPS aqui.
- **P2 — cor racial:** exposição do perfil realmente usado pelo factory
  para descrição/QA; pedido ao responsável em Requests. Nenhuma edição
  de caminho protegido foi feita para contornar essa propriedade.
- **P2 — equivalência de habilidades:** 256 nomes por mesmo par não são
  256 ações inéditas. Playtest do payload limitado e diversidade mecânica
  futura por efeitos já aprovados. Não aumentar o poder para ocultar repetição.
- **P2 — conteúdo autoral:** cenas/arcos, atividades de residentes e objetos
  3D de relíquias continuam finitos. Expandir com arte/licença e efeitos
  reais em tarefa separada, não por sinônimos ou modelos imaginários.
- **P2 — tradução:** revisão humana das 175 chaves de composição e leitura
  de nomes/personas/técnicas geradas; QA linguístico fonético não realizado
  por linguista. CSV específico em Localization.

## v0.77.0 — integração do prólogo: débito fora do escopo

- **P1 — NavMesh/simulação:** cache global de navegação guiado por
  Time.unscaledTime pode alterar trajetos em ticks acelerados e replays com
  cena carregada. O novo prólogo compacto/livre não consulta esse cache;
  isso não corrige nem muda a navegação dos andares existentes. Separar
  contexto de navegação determinístico da apresentação em tarefa própria,
  com goldens/replays e comparação gráfica/headless.
- **P2 — apresentação legada:** props, território informado e molduras do
  combate original continuam usando a apresentação existente; este pedido
  integra a entrada, não aprova o cenário como arte final. Melhorar apenas
  após alinhamento com o responsável pelos caminhos protegidos.

## v0.79.0 — apresentação de equipamento fora do escopo

- **P2 — ícone de Chakram:** captura `0.79.0/Captures/Chakram-arsenal-atual.png`
  mostra nome/slot corretos, mas o ícone legado é genérico, não um disco.
  Revisar a representação visual com o responsável de gráficos em tarefa
  própria; a auditoria canStore não redesenha ícones/modelos ou sockets.

## v0.90.0 — situação após a implementação de estabilidade

Esta seção atualiza os itens técnicos acima, sem apagar seu diagnóstico histórico.
Acabamento artístico/playtest humano excluídos pelo dono. Validação parcial
autorizada por memória comprometida do host >80%; não há build certificado.

- **Navegação:** implementada autoridade geométrica sem cena/relógio, política
  persistida em MissionRun. 1.630 checks leves passaram. [parcial] Nativo ativo,
  recarga mid-run, IL2CPP e novos replays ainda aguardam os V090DomainChecks.
- **Checksums históricos:** avisos corretos/snapshot final novo implementados;
  checksums antigos preservados. [pendente] restaurar a reprodução realmente
  idêntica das gravações divergentes; falta auditoria/versionamento original.
  Não marcar este item como resolvido apenas porque o aviso ficou mais honesto.
- **BASE_DOOR_REACHABILITY:** preview/validação global de colocação, complexos e
  fusão implementados. [parcial] testes nativos, auto-colocação extensiva e capturas.
- **DUNGEON_EMPTY_EXIT_GOLD:** código corrigido para diária/exploração, incluindo
  XP/prática vazios. [parcial] executar regressão de depósito/vitória e P21.
- **Rival/Confiança:** separação em equipes agora satisfaz a exigência; confiança
  impossível limitada a 100. [parcial] executar v066 ajustado e novos checks.
- **NO_LIVING_HERO_NO_PULL:** orientação, sem resgate/recursos grátis, implementada.
  Após Retorno, sequência de login pode financiar novos pulls. [parcial] fluxo de
  campanha sem continuação é comunicado; não provada recuperação de todo estado.
- **TEN_HERO_GATE / ALL_TEAMS_REFUSE / LEVEL_CAP_CATALYST:** [pendente] simulação
  adaptativa com farm/recrutamento antecipado e uma saída demonstrada em cada estado.
  Não relaxar dez/quinze participantes, vontade do herói ou catalisadores por isso.
- **Desempenho:** broad phase e scratch/rotina/visibilidade/ocupação otimizados.
  [parcial] BFS equivalente ainda não executado; jogo completo/player, sessão longa,
  GPU/draw/SetPass e hardware P03 não certificados. 60 FPS continua pendente.

Roteiro protegido e estado de cada aceite em `Docs/0.90.0/CHECKLIST.md`.

## v0.91.1 — acabamento da coleção após revisão do dono

- [parcial] Organização/código revistos (coleção prioritária, resumo recolhível,
  molduras/medalhões leves, controles e gestão contextual). Falta validar qualidade
  em capturas reais; guard abortou o Unity. Ver `Docs/0.91.1/CHECKLIST.md`.
- [pendente] Retratos anime/manhwa: pose, rosto legível, materiais e traços raciais.
  Pedido formal `Docs/Requests/hero-roster-portraits-v0911.md`; não recapturar fotos
  antigas fora da regra de avanço sem aprovação do dono.
- [pendente] Benchmarks reais 10/50/200/500: abrir, scroll, filtrar, memória/GC,
  cache de PNG e modelo selecionado. Não contar checks leves como performance.

## v0.95.0 — síntese / limites identificados

- [pendente] **SYNTHESIS_PERSONAL_ITEM_ORPHAN:** `NexusRules.Synthesize` não
  elimina `personalHeroId` de equipamento do consumido. Regra de equipar pode
  continuar bloqueando o item. Nova UI avisa; requer decisão de gameplay sobre
  vínculo/destino, não liberar silenciosamente neste remake. Prioridade alta.
- [pendente] **SYNTHESIS_ASSIGNMENT_AUDIT:** checar atribuições de trabalhador,
  agendas, consumíveis/carga e referências externas após consumir um herói.
  Síntese não é morte/Memorial/conversão; não presumir regras equivalentes.
- [parcial] **SYNTHESIS_REMAKE_ACCEPTANCE:** código integrado; 270 checks estáticos.
  Compilação, suíte/golden/migração nativa, capturas atuais e aprovação visual
  pendentes por memória. Não anunciar v0.95.0 como acabamento final aprovado.
- [pendente] **SYNTHESIS_PRESENTATION_METRICS:** executar amostras 10/50/200/500,
  baseline/after controlados e sessão longa/player. Runner entrega medidas de
  chamada no Editor, não GPU/FPS/GC por frame; nenhuma porcentagem demonstrada.
- [pendente] **SHARED_HERO_SHEET_EN:** finalizar tradução da ficha/descrições
  procedurais compartilhadas ainda fora das novas chaves de síntese; EN novo
  da tela aguarda revisão humana. Não ampliar silenciosamente a regra de skill.

## v0.97.0 — Loja de Combate / lacunas identificadas

- [pendente] **SHOP_CONTEXT_BOOK_EFFECTS** (alta): Primeiros Socorros,
  Cartografia, Natação, Culinária de Acampamento, Linguagem de Sinais e Domínio
  de Cordas são ensinados pela compra oficial, mas não foi encontrado consumidor
  mecânico específico. A UI informa a lacuna; não promete o benefício antigo.
  Definir implementação em prompt de gameplay, com testes por efeito, sem
  alterar os preços/regras silenciosamente no remake.
- [pendente] **SHOP_PLAYER_PERFORMANCE**: baseline/player, GC por quadro e
  sessão longa com orçamento P03; chamadas isoladas no Editor não certificam FPS.
- [pendente] **SHOP_DEVICE_QA**: revisão visual em aparelhos Android/iOS,
  safe area/notch real e revisão humana das traduções EN.
- [pendente] **HUD_SETTINGS_FONT150** (alta): a regressão de v0.96.1 executada
  em 08/10/2026 reproduziu corte em InGameSettings, 1366×768, pseudo-loc,
  fonte150% (66,08 necessários / 51,48 disponíveis). Não é arquivo alterado
  pela loja; corrigir no refino do HUD. Evidência nova preservada em
  Docs/0.97.0/HostChecks/20261008-152144-V096PlayModeChecks-RunPolishHeadlessBatch.

## v0.98.0 — limites do REMAKE 07

- [pendente] **TEAM_PLAYER_PERFORMANCE:** baseline/after controlados no player,
  frame time, GPU/draw calls, GC por quadro e sessão longa. Amostras isoladas
  de10/50/200/500 no Editor medem chamadas síncronas e células ativas, não
  certificam FPS ou orçamento P03; não há percentual de melhoria comprovado.
- [pendente] **TEAM_DEVICE_QA:** validação em Android/iOS, DPI/safe area/notch
  reais e revisão humana EN. Proporções móveis e ponteiro de toque no Windows
  não são certificação de aparelho. Inspeção visual do dono permanece própria.
- [parcial] **TEAM_REMAKE_ACCEPTANCE:** implementação integrada, com revisão
  das capturas e testes próprios aprovados: domínio401, fluxo62, robustez424
  e matriz15.566. Regressão direcionada20/20, FTUE PC/toque e golden aprovados;
  não inferir aprovação integral da suíte118, P03 ou aparelhos. Consulte
  0.98.0/CHECKLIST.md e TESTES.md para fontes/última rodada e limitações.
- [pendente] **HUD_SETTINGS_FONT150** continua item preexistente do HUD,
  separado das duas telas de equipe. O remake não autoriza redesenhar o painel
  compartilhado inteiro para obter uma suíte sem falhas.

## v0.98.1 — revisão de composição

- [pendente] **TEAM_POLISH_RENDER_MATRIX**: capturas finais de linhas corrigidas,
  matriz completa EN/pseudo/fonte80–150% e toque. Matriz gráfica interrompida
  por commit81%; não repetir nas mesmas condições ou usar PNG antigo como
  prova da correção posterior. Headless confirma geometria/ações, não imagem.
- [pendente] **TEAM_POLISH_BUILD**: build0.98.1 não certificado; não rotular o
  executável0.98.0 como novo. Preservar guardas e os builds/checkpoints antigos.
