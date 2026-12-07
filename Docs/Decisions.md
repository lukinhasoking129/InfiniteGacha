# Registro de decisões

## 23/10/2026 — conjunto completo fornecido de heróis / v0.121.2

- Integrar os nove modelos pedidos, não encerrar novamente na calça/API.
  Cópias derivadas em Assets/Vendor/HeroModulesV1212; branch existente própria
  feat/hero-modules-v121. Somente os três scripts gráficos antes autorizados
  continuam elegíveis a alteração protegida; masters não editados.
- Converter corpos por correspondência anatômica mundial e reponderar no rig42
  existente. Preservar rig feminina70/masculina36 originais; não renomear ossos
  estrangeiros como se fossem compatíveis, nem gerar animações sem aprovação.
- Colants são base; cortar áreas cobertas do corpo e separar cobertura de
  braçadeiras evita duplicação/interseção. Armadura nova só acompanha a família
  leve oficialmente equipada; sem defesa/itens/combos novos. Descartada sobreposição
  do colant completo com outra armadura ou segundo esqueleto por roupa.
- Novo conjunto padrão humano a pé por dados aprovados. Catálogos esparsos sem
  reordenar índices antigos; uma silhueta de cabelo, dois rostos e três portes.
  Aparência é local à vista; seeds, saves e fotografias de cartões preservados.
  Outros povos/montarias usam fallback antigo, não deformação genérica escalada.
- PBR/UVs fornecidos compartilhados; shader local exclusivo das novas superfícies
  mantém canais de pele/cabelo/íris e o flash localizado existente. Sem migração
  de pipeline, reforma global de shader, controlador adicional ou dependência.
- Medir a fábrica REAL com Meshy, não aceitar o orçamento dos placeholders.
  Versão detalhada excedeu o limite e não foi admitida. Produção r11 otimizada;
  cópias de seis módulos antigos LOD0 reduzidas só nos novos prefabs, com morfos
  interpolados dos originais. LOD1/2 e masters intactos. Máximo real14.695/15.000.
- Admissão técnica com captura nativa e limitações de close explícitas. Não
  declarar perfeição de costuras/mãos, AAA, FPS ou dispositivos por vértices finitos.
  Build/suíte histórica seguem pendentes quando dependem dos Docs apagados;
  nenhuma recuperação, expectativa inventada ou gate desativado.


## 22/10/2026 — contrato modular dos heróis / v0.121.1

- Autorização explícita do dono restrita aos três scripts do pedido
  hero-modules-v121-graphics.md. Branch existente feat/hero-modules-v121;
  preservar cópias correntes antes de editar, não atribuir o diff compartilhado
  inteiro a esta etapa. Demais pastas gráficas protegidas permanecem intactas.
- Corpos por ID explícito/aprovação/anatomia/raça/porte/montaria e fallback;
  arrays/streams legados não ampliados. Descartado: renomear ossos70/36 para42,
  afrouxar bind0,002 ou ativar um segundo Animator para forçar compatibilidade.
- Materiais nativos por opt-in validado, referências compartilhadas por submesh;
  preservar MPBs e contrato anterior das armas. Sem shader global novo, clones
  por personagem, reforma de pipeline ou imposição da paleta a PBR fornecido.
- Armadura externa segue a família oficial e o LODGroup existente, sem equipar
  via API cosmética manual. Não confundir colants do corpo com armadura equipada.
- Testar o contrato com geometria já válida e admitir fontes novas em gate
  separado. Calça feminina candidata no kit42 NÃO corrige o corpo Meshy70; não
  ampliar os nove modelos com base em PASS numérico. Roupas/colants mestres intactos.
- Revisões novas nunca sobrescrevem as anteriores. A compressão da barra r04
  criou dobras/falhas; r05 faz uma barra geométrica própria sob a bota, em cópia.
  UVs originais fora do recorte preservados, faixa nova extrapolada explicitamente;
  não chamar essa intervenção de transferência de pesos sem alteração geométrica.
- Regressores existentes com expectativas intactas e saídas somente na versão
  corrente. Save real pré-edição lido sem escrita no original, cópia isolada para
  carga/replay. Não recuperar goldens nem contornar o gate econômico ausente.
- Fontes versionadas0.121.1; não declarar player construído ou pacote artístico
  concluído. Sem dependência, serviço, upload, nova animação ou regra de combate.

## 21/10/2026 — GAME-FEEL 02 / v0.117.0

- Branch feat/gamefeel-02-weapons sobre checkout compartilhado sujo. Preservar
  alterações anteriores; usar cópias atuais para atribuir mudanças, não todo o diff.
- Amostrar a geometria real após pose/IK no controlador existente. Sem arco
  genérico atacante→alvo, animação nova, alteração de rig ou regra. Perfis limitados
  à amostra e variantes nativas compatíveis; Bow/Thrown permanecem desabilitados.
- API pública não expõe serial/fase exata; observar transições conservadoramente,
  sem reflection privada em runtime. Registrar pedido técnico ao responsável gráfico.
- HeroHit não fornece projétil/contato anatômico. Virote é reconstrução pós-fato,
  só se alinhado; sem homing, colisão ou dano na chegada. Não inventar resíduos de
  superfície. Clarão/fumaça não acrescentam mecanismos modernos à pistola antiga.
- Antes/depois pelo pipeline real, fixture controlada e caminho anterior retido
  exclusivamente em Editor. Não chamar esse antes de nova compilação da fonte antiga.
  Auditoria de fonte original anterior preservada separadamente.
- Capturas cortadas pelas guardas não são PASS. Preparar lotes menores e novos
  destinos; não repetir nas mesmas condições. Guardas e aplicativos do dono intactos.
- Não executar runners que recriam Docs históricos. Goldens removidos e gate de
  economia são dependências ausentes, não autorização para gerar expectativas.
- Textos técnicos oficiais examinados; navegador falhou antes de abrir vídeo.
  Não inventar timestamps nem certificar acabamento artístico por metadados.

## 13/10/2026 — v0.107.0 limite da validação gráfica

Suíte gráfica interrompida pela guarda no V093PlayModeChecks.RunBatch: commit
81%, Unity privado4141MiB, RAM disponível6824MiB,48,46s. Não repetir esse teste
nem iniciar o build pesado nas mesmas condições. Prosseguir somente com a
parcela headless independente, mesma guarda/reserva e backup já verificado.
Registrar omissões/resultado incompleto, sem herdar certificação da0.106.0.

Alinhar bundleVersion0.107.0 por API PlayerSettings/AssetDatabase em sessão
isolada (MeshyBiomesBuilder.SyncVersionBatch), sem regenerar/alterar prefabs.
V078Domain gravava relatório antes de criar a pasta apagada pelo dono; o
TrainingAudit já recriou o destino. Repetir a checagem intacta, não afrouxar a
asserção nem restaurar CSV gerado como se fosse um golden de entrada.

## 13/10/2026 — v0.107.0 integração nativa e revisão visual

O dono fechou aplicativos; preflight passou em48% de commit,15GiB livres de RAM.
Gerar oito prefabs/material/SO pelas APIs do Editor2022, sem YAML manual.
Domínio e PlayMode confirmaram o caminho real das Minas e igualdade dos colliders.
Capturas iniciais revelaram goblin em pé e árvores de fundo encobrindo o elenco:
pose sentada provisória própria e vegetação de fundo afastada/reduzida, sem
alterar kits protegidos ou NavMesh. O eixo frontal nativo é −Z, igual ao
RotationForMovement oficial; corrigir deslocamento longitudinal da sela e
testar posição da pelve, não assumir +Z por convenção genérica de Unity.

Suíte completa parou no preflight por disco abaixo de10GiB, depois do backup
de4,215GiB. O dono excluiu Docs0.4–0.104 para liberar5GiB. Recuperar SOMENTE
11inputs originais necessários (97.121bytes: goldens, baselines e registro da
suíte), com SHA256 do backup; não regenerar goldens nem restaurar as capturas
que o dono apagou. Manter o backup da tentativa para evitar nova duplicação.

Uma sessão própria foi interrompida em V035 para finalizar alinhamento da pose.
Registrar a interrupção (exit−1) separadamente de falha funcional. Retomar os
checks não afetados já aprovados, repetir interrompidos/falhos e conferir os
checks V107 finais. Não encerrar aplicativos do dono nem elevar guardas.

## 13/10/2026 — v0.107.0 retomada, pacotes admitidos e integração guardada

Retomar após o pedido do dono e preflight70–71% de commit. Inspecionar17FBXs,
preservar o rig de51ossos/pesos do lobo, bake uniforme de escala/pivô dos props,
LOD0 original e dois níveis simplificados; PBR2K a partir dos mapas fornecidos.
O único action do lobo tem um frame: descartar na exportação como referência,
não vender como animações completas. Marcha provisória via relógio de
apresentação já existente; retarget/autoria finais ficam no pedido gráfico.

Oito pacotes canônicos validados/selados, planos sem bloqueios, aprovação
expressa da admissão e posterior confirmação independente para Unity isolado.
Usar MeshyBiomeSet próprio exclusivamente como catálogo visual; adaptar a
montaria pelo fluxo MeshyCreaturePresentation/ProceduralAvatarMotion vigente.
Não duplicar unidades, montarias lógicas, clock ou controladores de gameplay.

Minas diárias usam Caverna. Substituir só renderers de obstáculos compatíveis,
mantendo NavObstacle, collider, footprint e plataformas escaláveis. Props
extras ficam além do retângulo jogável. TacticalNavMeshRuntime usa
PhysicsColliders; prefabs novos não têm colliders. Preservar também a sequência
do RNG local decorativo para comparação antes/depois com a mesma distribuição.
Descartado transformar carrinho em veículo ou torre em plataforma escalável.

Primeira importação Unity interrompida por commit81% (guarda80%), antes do
builder. Não repetir nas mesmas condições; pedir fechamento voluntário de
aplicativos e continuar apenas verificações leves. Não elevar limites ou
encerrar programas do dono. O runtime permanece0.106.0 até os prefabs/testes.
Novo baseline Resume-20261013 porque o dono jogou depois da etapa inicial;
não confundir alterações pessoais entre sessões com mutações desta retomada.

## 13/10/2026 — v0.107.0: montaria de lobo e props, etapa parcial

O dono autorizou processamento local dos cinco ZIPs em AssetSources/Meshy-v0.107.0,
com pacotes de oito modelos, e depois escolheu etapa parcial por memória83%/guarda80%.
Organizar cópias verificadas e planejar inspeção, sem iniciar Blender/Unity nessa
condição. Admissão e execução Unity exigem decisões separadas após verificação.
O jogo continua0.106.0 até a integração; release0.107.0 é preparação, não build.
Props decorativos não criam transporte, construção, coleta, collider ou NavMesh.
Lobo com sela só para montarias de lobo; lobisomem bípede/equinos preservados.
Descartado copiar FBXs soltos direto ao projeto ou tratar rig como clips prontos.
Nenhuma exclusão, guarda elevada ou aplicativo do dono encerrado.

## 11/10/2026 — v0.104.0: armas Meshy, sem mudança de regras

Admitir os seis pacotes após planos verificados e aprovação explícita do dono;
derivar prefabs/meshes/maps via ferramentas locais e AssetDatabase. Licença
registrada pela declaração Meshy Pro. Sem geração paga/UPM. ZIPs originais
localizados na Lixeira por hash, lidos sem restaurar/apagar. Destinos próprios
fora da propriedade gráfica. Exact mapping de seis tipos, não expansão de
famílias/variantes. Alternativa descartada: usar uma única espada para todos.

Adaptador externo nos sockets mantém o mesh transform original usado pelo IK,
oculta suas superfícies e substitui só a representação. Auditoria demonstrou
necessidade de manter a correção FBX, em vez de cancelar a rotação do socket.
Batching ignora LODGroup para não unir os três níveis. Emergências continuam
com visuais existentes; sem colisão, RNG ou atributos novos. Capturas isoladas
mantêm câmera/luz no antes/depois; não modificam a câmera lógica do jogo.

Disco próximo da reserva de 10 GiB: levantamento read-only apontou 13 builds
antigos/candidatos (~4,05 GiB) e proposta de aprovação específica. Não apagar
Docs/Lixeira/checkpoints ou recompilar todo o cache como limpeza improvisada.
Build/regressão ampliada pendentes enquanto não houver margem segura. Guardas
não elevadas. Lista em Docs/0.104.0/LIMPEZA-PROPOSTA.md.

Retomada em 11/10 após espaço liberado pelo dono: rodar o conjunto histórico
headless com backup/verificação dos textos, mais os testes atuais de armas e
ambiente. A duplicação de capturas antigas ultrapassaria a reserva de 10 GiB;
não chamar esta rodada de suíte gráfica integral. Alternativa descartada:
apagar relatórios ou baixar a guarda para conseguir executar tudo.
O teste antigo da retextura mantém seu pin 0.103.1; uma entrada somente de
regressão mantém os demais asserts e exige versão de build/UI coincidente.
O PlayMode de ambiente usa pasta datada na versão atual, sem substituir a
captura anterior. Smoke usa o probe isolado já existente no player, sem
confundir render offscreen com validação interativa das seis armas.
O primeiro smoke parou na segunda arena: o probe legado não confirmava o
resultado obrigatório de retorno. Aguardar/acionar ContinueMissionReturn no
fixture, com limite de 16 recibos, sem ocultar a tela nem limpar registros
diretamente. Alternativa descartada: desativar BlocksWorldInput ou alterar
simulação para o benchmark passar. Preservar primeiro build/logs e renovar
economia/golden/build depois desta mudança no diagnóstico opt-in.


## 10/10/2026 — v0.103.1: somente retextura do pinheiro

Usar o ZIP novo autorizado, sem chamada paga. Inspeção binária comprovou
geometria, UV e normais iguais à fonte anterior; preservar as três malhas
Unity e os quinze bufferViews não-imagem do GLB, substituindo só PNGs.
Alternativa descartada: reexportar/reduzir novamente o FBX e perder a
comparabilidade dos LODs. Pacote novo selado, verificado e admitido no
destino explicitamente aprovado, sem exceções de licença/qualidade.

Material mantém GUID, shader URP/Lit, tint, BumpScale0.65 e fill0.14. Cor
e normal fornecidos2K intactos; acabamento linear convertido para R=metal,
A=1-roughness. Sem retocar a arte nem corrigir reflexos para parecer outro
asset. Mapas antigos preservados. Comparação captura exatamente a mesma
malha/câmera/luz usando um clone transitório com as referências antigas.

Unity CLI1.0.0-beta.13 instalada pelo distribuidor oficial fora do projeto;
status e processos confirmaram ausência de Editor aberto. Unity2022 usa
o batch protegido existente e API Editor para material/versão, sem instalar
Pipeline/UPM nem migrar o Editor. Importação móvel não certifica aparelho.

Uma derivação inicial falhou porque a API de imagem do Blender recebeu um
caminho relativo. Corrigir para absoluto; preservar logs e três PNGs parciais
fora de Assets antes da execução corrigida. Não houve interrupção por memória.
Runners V103 recebem entradas opcionais de evidência0.103.1 para não
sobrescrever relatórios/capturas0.103.0; comportamento padrão antigo intacto.

## 10/10/2026 — v0.103.0: ambiente Meshy fornecido pelo dono

CLI oficial game-dev 1.5.0 instalada no prefixo local do usuário, de tarball
GitHub conferido pelo manifesto e digest da API. Sem alterar PATH/pacotes
Unity, sem credenciais ou chamadas pagas. Node 24.19.0 já estava instalado.
Licença MIT da ferramenta; modelos sob permissão Meshy Pro declarada pelo dono.

Usar as cinco variantes texturizadas (3347–4246 triângulos/UVs), não os cinco
FBXs sem UV/material. Fontes 8K/4K preservadas em staging externo; derivados
2K, pivot na base, escala métrica e LODs. GLB é a fronteira canônica verificada;
FBX/PNG e materiais URP são derivados locais para o Unity existente, evitando
dependência runtime glTF. Integração provisória fora dos caminhos protegidos.

Nexus apenas: árvores/pedras/muro no planejamento de apresentação existente;
poço decorativo em área de jardim protegida contra passagem/construção.
Não criar instalação de água, produção, collider ou NavMesh. Alternativa
descartada: importar o ZIP bruto/texturas8K e gerar material/modelo por prop.
Autorização e entradas resolvidas em Docs/0.103.0/PLAN.md; handoff gráfico
em Docs/Requests/meshy-environment-v103.md. Plataforma móvel depende de
aparelho; não atribuir certificação a importação Windows ou inspeção estática.

Meshes e materiais compartilhados, batches por seção/material, índices32
somente onde suportados (fallback de muro LOD2 com índices16). LOD por perfil
de qualidade no Nexus; prefabs individuais têm LODGroup para consulta/reuso.
Normais preservadas e tangentes recalculadas no Unity. Fill texturizado baixo
nos materiais novos evita faces negras no Nexus sem probes de ambiente,
sem adicionar luz/câmera ou alterar materiais existentes. O poço reserva
espaço visual de uma posição de arbusto; vegetação adjacente é omitida se
invadir esse espaço. Nenhuma alteração do grid lógico ou RNG.

Testes de retorno não exigem imutabilidade dos timestamps da produção
offline: ShowNexusBase já chama Accrue oficialmente. Pureza integral é
verificada no rebuild/refresh visual; retorno usa fixture sem produtores e
ignora só lastProductionUtcTicks na cópia de comparação, nunca no save.

Backup de regressão preserva relatórios/capturas alteráveis. Não recopia
árvores imutáveis ReportBackups, LegacyReports, HostChecks e ManagedCompile,
pois nenhum runner histórico escreve nelas; não elimina nenhum arquivo.
Evita duplicação recursiva de checkpoints anteriores e registra a seleção.
O filtro entrou após iniciar a primeira preparação desta versão. Somente
esse processo próprio de cópia foi interrompido, antes de qualquer teste
histórico/escrita de relatório; nenhum Unity/Blender estava rodando. A cópia
incompleta anterior foi preservada, não apagada e não serve para retomada.
A segunda execução usa o filtro. Nenhum programa do dono foi encerrado.

## 09/10/2026 — v0.100.2: refinamento da navegação compartilhada

- Decisão: manter status superior e dock inferior, limitando largura no PC
  e dimensionando cada célula pelo rótulo. Ícone/texto formam um conjunto
  centralizado; marcador e fundo identificam seleção, sem ponto redundante.
  Alternativa descartada: botões iguais esticados de ponta a ponta.
- Decisão: preservar configurações existentes; não forçar compacta sobre
  quem escolheu expandida. Todos os destinos permanecem em Mais, com
  explicação de Equipes. Não modificar gameplay ou IDs do tutorial.
- Decisão: rótulo de Ajustes próprio sem símbolo/quebra de linha herdados;
  medir altura e atualizar status também com modal aberto. Folga de quatro
  unidades previne quebra por arredondamento de glyph em escala fracionária.
- Decisão: objetivo da Base em título/andar/ação e Construir como ferramenta
  contextual prioritária. Câmera/observação secundários; não remover funções.
- Decisão: Before fornecido pelo usuário e After em fixture isolada são
  evidência de organização, não benchmark controlado ou medição de melhora
  do cenário. Não alterar combate, câmera lógica, navegação ou arte do mundo.

## 09/10/2026 — v0.100.1: inicialização e reentrada do layout

- Decisão: NexusPageRegion protege Apply com guarda de reentrada em
  try/finally e escreve apenas geometria diferente (tolerância de 0,01
  unidade nos offsets). Motivo: os setters de RectTransform notificam
  dimensões durante estados intermediários e provocavam recursão/stack
  overflow. Alternativa descartada: adiar continuamente o layout ou
  desativar recarga de domínio para mascarar a falha.
- Decisão: SafeAreaInset aceita ausência de pai durante OnEnable e
  reaplica a área ao mudar o pai. Motivo: três caminhos constroem o
  GameObject ativo antes de SetParent. Alternativa descartada: alterar
  separadamente os HUDs de mortalidade, encontros e reações sonoras.
  Correção no componente compartilhado, sem redesenhar combate.
- Decisão: não repetir o teste nativo sob condições de memória equivalentes
  depois da saída125 pela guarda80%. Checks modelados são evidência parcial,
  nunca substitutos de PlayMode/capturas ou medição do tempo real.

## 09/10/2026 — v0.100.0: navegação global / REMAKE 09

- Decisão: status superior compacto + um único dock inferior nas páginas
  principais, com todos os destinos em Mais. Identidade global e títulos
  locais separados; Equipes é destino distinto de Heróis/Preparar. Alternativa
  descartada: preservar duas faixas superiores ou criar um menu por página.
- Decisão: componente compartilhado apresenta; NexusNavigationUI.Show continua
  autoridade. IDs antigos preservados, idempotência no destino atual; combate
  sem menu novo. O controlador interno pode continuar retornando da arena;
  só os botões novos rejeitam navegação no combate/fluxos sensíveis.
- Decisão: NexusPageRegion reserva status/dock com offsets comuns, sem alterar
  câmera lógica. SafeAreaInset interno respeita região já segura. Alternativa
  descartada: compensações percentuais independentes em cada remake.
- Decisão: preferências em PlayerPrefs, chaves distintas mouse/toque, fora
  da campanha. Inicialização mapeia ordem antiga da Base sem mutá-la; construir
  mapeia Base, Síntese permanece ferramenta local, não destino novo. Tarefas,
  objetivos/rótulos antigos preservados. Posição dockLeft substituída por dock
  inferior consistente; valor antigo não apagado. Ordem não autoaprendida.
- Decisão: menu da Base revalida construção e tutorial da Síntese ao executar,
  preservando consulta do recibo pendente. Invocar/comprar nunca acionado por
  restaurar preferências. Nenhuma confirmação é aceita automaticamente.
- Decisão: manter gemsText/SummonTitle ocultos para compatibilidade fonte/Canvas;
  retirar apenas a apresentação duplicada. Não remover objetos por aparência.
- Decisão: ligar menus novos ao bloqueio de entrada existente. Guardas nos
  handlers da Base interrompem gestos já iniciados; nenhum cálculo de câmera,
  posicionamento ou rotina de residente é alterado. Casos novos excluem arena.
- Decisão: EN assistido/pseudo com a localização existente; revisão humana EN
  pendente. Nenhum pacote/arte de terceiros; caminhos de gráficos não editados.
- Segurança: tentativa de baseline Unity parada ao chegar a81%/guarda80%, saída
  125; processo do runner encerrado, aplicativos do usuário intactos. Continuar
  com validação leve. Sem repetição nativa, capturas inventadas ou aprovação
  herdada; suíte/golden/build/desempenho pendentes. Alternativa descartada:
  aumentar a guarda ou insistir na carga.


## 05/10/2026 — v0.86.0: identidade única da ameaça/encontros

- Decisão: P17 (`WorldIdentityRules`) é a autoridade da identidade em contas
  novas. A facção tem nome próprio e `creatureThemeId`; o campo legado
  `worldThreat` deriva de ambos, em uma única atribuição dentro de
  `InitializeNew`. O gerador antigo permanece adaptador de seeds/campos e
  regras históricas, sem escrever ameaça. Alternativa descartada: usar o
  nome da facção como se fosse uma espécie ou sortear uma segunda ameaça.
- Decisão: catálogo original `Resources/Worlds/world-encounters-v1.json`,
  esquema 1, doze famílias e sete biomas, validado pelo gate P17 do build.
  Canal `DeterministicRandom` exclusivo da seed; não consome RNG da campanha.
  As famílias são ponderadas conforme os três temas visuais do mundo.
- Decisão: a ameaça principal predomina por todo o mundo. Capítulos 4 e 8
  de cada década podem ter visitantes do bioma; os outros oito andares
  mantêm a família principal. Não usar facções aleatórias de arcos seguintes
  para diluir a ameaça declarada. Chefes únicos/objetivos especiais já
  existentes (incluindo o 20) conservam suas exceções próprias.
- Decisão: diária/semanal mantêm fauna opcional, comportamento territorial,
  quantidades, recompensas e rotação. Quatro de cada cinco guardiões recebem
  a família do mundo; o quinto pode usar a do bioma. A configuração final
  recebe o save real: `RotationSave` não contém a identidade P17.
- Decisão de migração: **coerência total somente em saves novos**. Campo
  aditivo `WorldIdentity.encounterVersion=1` instalado explicitamente na
  criação normal; ausência/zero conserva as tabelas históricas. Não alterar
  o save pessoal, não reinterpretar uma palavra antiga como espécie e não
  reescrever os dez snapshots/vinte replays encontrados nele. A UI identifica
  mundo legado e explica que ameaça antiga não controla as espécies.
  Alternativa descartada: atualizar a coorte em load e transformar andares
  já conhecidos em encontros diferentes. Envelope permanece 46.
- Decisão: snapshots de andar e missão guardam versão/facção. Checksum de
  replay remove os campos aditivos só na coorte zero; golden P02 não é
  regravado. Prefixos de contexto `world-v3` (composição) / `world-v4`
  (bancos antigos + encontros novos) não colidem com os contextos v1/v2.
- Decisão: campos de narrativa dos andares novos acima do 10 usam templates
  da ameaça real, sem substituir objetivos, fases, IDs de arco ou recompensas.
  Primeiro arco continua com o contexto P17 já resolvido. Não produzir arte
  nem trocar rigs: espécies usam os modelos existentes; aceite visual pendente.
- Segurança: compilador e suíte bloquearam no preflight de memória (>80%);
  não aumentar o limite nem abrir Unity/Blender. Verificação de JSON/modelo
  não certifica runtime, migração, replays, captura, FPS ou build Windows.

## 01/10/2026 — v0.67.0: tutorial no fluxo normal

- **Decisão:** FTUE P14/P15 é a fonte da navegação para contas novas; o
  `TutorialStage` legado continua atendendo saves com prólogo em andamento.
  Não voltar `tutorialCompleted` para false: isso iniciaria outro combate
  introdutório e alteraria regras/goldens. Gate é política de UI/entrada,
  não mudança de RNG ou condições de vitória.
- **Decisão:** liberação gradual e monotônica. Base acessível; páginas
  bloqueadas continuam visíveis/clicáveis, com indicação e explicação,
  continuar/voltar/pular. Torre exige confirmar equipe, mas depois fica
  disponível para obter suprimentos. Detalhes de cartas/moradores são
  leitura e continuam acessíveis. Inspeção e estilos do piso/muro não
  exigem completar toda a introdução.
- **Decisão:** Pular tutorial exige confirmação explícita. Não dá presentes
  nem simula conclusão de missão; guarda o ponto do FTUE para retomar no
  Códice. Nenhum campo/schema novo de save.
- **Decisão:** adiar diálogos automáticos do mundo durante a introdução para
  que P17 não cubra o FTUE. Eventos narrativos disponíveis posteriormente,
  sem descarte de fila.
- **Decisão:** Windows/DEMO começa em `GachaDemo`, com tutorial padrão.
  `INFINITE_GACHA_DEMO` limita conteúdo, **não pula** tutorial. Não adicionar
  flag de produção de skip sem necessidade. `-infiniteGachaValidation`
  mantém fixtures QA antigas só quando explicitamente solicitado;
  não usar essa linha de comando para demonstrar o primeiro contato.
- **Decisão:** sandbox de conta fresca com inicialização real e seed de
  teste injetável, protegido por flag de validação. O bot novo usa os mesmos
  comandos de confirmação da UI; não escreve `ftue.step`, não instala
  fixture por reflexão nem força vitórias. Bots antigos conservados.
- **Segurança / decisão do dono:** watchdog interrompeu primeiro teste
  gráfico ao atingir 81% de memória comprometida (limite 80%). O dono pediu
  continuar **sem testes gráficos**. Não relaxar limites, fechar apps nem
  repetir capturas nesta entrega. PlayMode visual/capturas e execução
  interativa da DEMO pendentes. Builds tentados sem renderização, com mesmo
  watchdog. Android/iOS não certificados.
- **Resultado / segurança:** 31 métodos de domínio encerraram com exit 0;
  P21 foi interrompido por memória. Bot fresco: 57 checks com exit 0;
  execução posterior chegou a 65 checks (incluindo quatro replays), mas
  sofreu interrupção na saída e não é PASS integral do processo. Build
  sem gráficos também interrompido antes do BuildReport. Não repetir
  jobs Unity nesta entrega nem afirmar que há build v0.67 aprovado.
- **Decisão de teste:** a dupla inicial perdeu a defesa do quarto andar;
  o bot passou a gastar recompensas reais em duas invocações comuns e
  reorganizar a equipe antes da defesa. Foram mantidos inimigos, RNG,
  dificuldade e recompensas. Tentativas fracassadas preservadas. Não
  enfraquecer o combate nem injetar recursos para aprovar o teste.
- **Runner:** `-CoreOnly` exclui P21 e conserva os testes centrais/goldens e
  o bot fresco. A suíte completa permanece o padrão sem essa opção. Build
  normalmente usa renderizador; `-NoGraphicsBuild` é alternativa explícita
  que não certifica shader/UI ou ausência de avisos no build gráfico.


## 01/10/2026 — v0.66.0: exigências e texto contextual

- **Decisão:** reutilizar o P17 existente (`WorldIdentityRules` + `GameText`)
  por um `TemplateTextService` comum. Não criar outro motor de diálogo ou
  mudar os gatilhos/cenas narrativas. Contexto explícito tem precedência.
- **Decisão:** separar template `.source` (PT-BR histórico exato) de
  `.display` (texto contextual localizado). O checksum do replay inclui
  `MissionRun.lastEvent`; substituir diretamente essa string alteraria
  replays mesmo sem alterar combate. Alternativa descartada: regenerar
  goldens ou acrescentar outro campo a todos os snapshots históricos.
  Schema externo 46 mantido; nenhuma migração destrutiva. Source pode
  guardar variáveis extras de apresentação, sem serializá-las no save.
- **Decisão:** progresso das exigências é calculado ao abrir/atualizar a
  interface, não lido do texto congelado `deploymentDemandText`. Descanso
  mostra fadiga ≤25 e estresse+trauma/2 ≤alvo; treino mostra sessões
  concluídas; confiança mostra `masterApproval`; Rival mostra os dois
  nomes e presença viva exigida 1→0. Nenhuma condição de liberação mudou.
- **Decisão:** explicar a regra real de Rival. Separar equipes evita
  confrontos mas **não** libera a recusa existente; apenas remover o rival
  vivo do inventário a encerra. Síntese é irreversível. Não implementar
  conciliação social silenciosamente nesta tarefa; mudança exige outro
  pedido. Confiança sobe por presente aceito e ordens aprovadas, não por
  qualquer missão. Apontar às ações reais em vez de prometer ganho falso.
- **Decisão:** associação da equipe Fora de Controle procura a união de
  `heroIds` e `outOfControlHeroIds`. Exigências vivas conhecidas prevalecem
  sobre uma razão genérica legada; quando não há vínculo/dado preservado,
  o aviso reconhece a ausência em vez de inventar uma exigência.
- **Decisão:** projeção de mensagens antigas usa padrões restritos e
  timeout; registros novos guardam até 128 projeções em memória para
  eliminar ambiguidades de concatenação. O texto antigo “X usou Y” não
  distingue poção de habilidade: exibir **AÇÃO**, não adivinhar. Memorial
  antigo consulta o andar do falecido; dado ausente é “não registrado”.
- **Decisão:** testes UI medem os controles/avisos novos, não certificam
  todo o HUD legado. Capturas em Windows com toque simulado não equivalem
  a Android/iOS real: ambos **[não validado em dispositivo]**. Sem novas
  dependências ou edição de arte protegida. Unity sequencial/bounded,
  dois workers e guarda de memória após a tela azul de causa não conhecida.

## 2026-09-27 — P17: mundo por conta e trilha de IP

- **Decisão:** Trilha B padrão. Bancos, papéis e cenas novos são originais;
  nenhuma licença da obra foi confirmada por escrito. Trilha A desativada até
  confirmação e material autorizado do dono. Conteúdo histórico de saves e
  replays não será apagado nem reescrito retroativamente.
- Reutilizar worldSeed/WorldGenerationRules perfil v3, com WorldIdentity schema
  1 persistida e seed local. Save antigo mantém nomes, raças, dificuldade,
  multiplicadores, registros e replays; identidade compatível marcada legada.
- Papéis ★3–6: ★6 continua não invocável; templates dessa faixa são para avanço
  existente. Sem alteração de taxas de raridade/garantia ou novo consumo de RNG.
- Escolhas sociais são comandos explícitos fora da missão; apresentação/log,
  skip e áudio não alteram resultado da simulação. Não criar o Salão de Memórias
  fora do escopo: registrar o memorial e um gancho para a futura instalação.
- Diagnóstico inicial: sem erro C#; teste V054 assumia que save real era pré-P14,
  mas o jogador já iniciou P14. Corrigir a premissa, não o arquivo do jogador.
- O destaque só roda pelos nove papéis ★3–5 alcançáveis nas tabelas atuais.
  Os três ★6 são templates de autoria/inspeção e resolução testada, ainda sem
  vínculo ao avanço. Alternativa descartada: introduzir uma raridade de gacha
  inexistente ou renomear/resetar automaticamente um herói no avanço.
- O novo arco contextualiza objetivos existentes e não replica a operação
  numérica cidade/ponte do conteúdo legado. Arcos 11–100 e o título histórico
  exigem revisão de IP separada antes de uma publicação comercial.
- Chave world-v1/seed no contexto já serializado do MissionRun: facção/panteão
  sem mudar seu layout JSON/checksum. Preservar catálogo v1 quando houver v2.
  Texto persistido usa fonte PT-BR para que locale não altere dados/hashes.
- Bloqueio Windows 1224 em validation.txt: preservar arquivo histórico mapeado
  e gravar a evidência real em nome único da release. Não alterar assets visuais,
  asserções/contadores nem atribuir a falha ao gameplay.

## 2026-09-24 — Persistência das diretrizes de produção

- **Decisão:** salvar o preâmbulo integral do dono do projeto em `AGENTS.md`,
  na raiz, na branch `feat/diretrizes-producao`. A restrição das pastas do
  agente de gráficos passa a valer sem reinterpretá-la como autorização para
  este agente editar esses caminhos.
- **Motivo:** tornar as diretrizes recuperáveis no projeto, não apenas no
  histórico desta conversa. O formato foi conferido na documentação oficial:
  https://learn.chatgpt.com/docs/agent-configuration/agents-md.
- **Alternativa descartada:** responder apenas "memorizado", sem registro
  verificável, ou alterar configurações globais que afetariam outros projetos.
- **Escopo deste pedido:** apenas registro de instruções. Jogo permanece na
  v0.45.1; código, assets, saves, builds e ZIPs não são modificados. Não foi
  criada uma release fictícia nem repetida uma compilação para dois arquivos
  Markdown. As exigências de teste/build/release permanecem registradas para
  os próximos pedidos de implementação, sem exceção permanente acrescentada.
- **Validação:** reler os dois arquivos, verificar as 15 regras, seções de
  leitura e entrega, caminho/branch e ausência de alteração de código por
  este pedido. Alterações anteriores do worktree são preservadas.

### Pendências observadas no registro

- [validado] README, release notes v0.45.1, checklist e direção artística lidos.
- [pendente] `Docs/Source/Mecanicas_a_gerar.docx` não estava presente. Não
  inventar seu conteúdo ou declarar conformidade com ele; o dono precisa
  disponibilizar o arquivo para tarefas que dependam dessas especificações.
- [pendente] `Docs/Audit/CONFORMIDADE.md` não estava presente; a leitura é
  condicional à sua existência, conforme o preâmbulo.
- [pendente] Orçamento de celular referido como P03 não foi fornecido neste
  pedido. Não transformar as metas de PC em uma certificação Android/iOS.
- [parcial] As novas regras são diretrizes para o trabalho seguinte, não
  comprovação de que todo o legado já atende a toque, licenças, separação de
  dados, migrações ou compatibilidade móvel. Isso precisa de auditoria própria.

## 2026-09-24 — Documento recebido e auditoria de conformidade inicial

- **Decisão:** criar `Docs/Audit/CONFORMIDADE.md` na branch
  `feat/auditoria-conformidade`, confrontando a fonte com código e evidências
  anteriores, sem implementar novas mecânicas neste pedido documental.
- **Fonte agora disponível:** `Docs/Source/Mecanicas_a_gerar.docx`, 4.729.478
  bytes; SHA256 `2F34ED65E5E1943D1258EA6FD139A30E1BE4390FD4F1F3A3C1BF1D63BBA2419D`.
  Texto de 283 parágrafos XML e 11 imagens lidos/inspecionados. Os parágrafos
  incluem vazios e rótulos repetidos; não equivalem a 283 requisitos.
- **Pendências anteriores resolvidas:** arquivo de mecânicas localizado e
  relatório criado. As observações anteriores permanecem como histórico da
  situação naquele momento, não como alegação de ausência atual.
- **Motivo:** a fonte tem reformulações além do código atual, incluindo Praça,
  pesquisa, treino, exploração e progressão. Existência de código ou teste
  antigo não demonstra cumprimento dessas novas regras.
- **Alternativa descartada:** marcar todos os pedidos como concluídos a partir
  das release notes ou começar a implementar o Word inteiro sem escopo.
- **Conflitos:** offline versus interação entre contas, treino com/sem duração,
  morte permanente versus diária segura, objetivos e repetição de chefes estão
  registrados no relatório. Não foram decididos silenciosamente.
- **Versão e validação:** jogo mantido em v0.45.1; somente dois arquivos de
  documentação criados/atualizados por esta tarefa. Nenhuma nova release, build,
  captura de gameplay ou execução da suíte foi produzida. Resultados anteriores
  são identificados como anteriores. Links, IDs e hash da fonte são conferidos.
- **Limite da leitura do Word:** conteúdo e imagens incorporadas inspecionados;
  sem auditoria de paginação, pois o runtime não fornece LibreOffice Windows.
  Fonte original preservada e referências não copiadas para `Assets`.
- **Continua pendente:** suíte global completa (o runner visual não lista todos
  os Vxxx independentes), testes de migração/replays históricos, licenças, P03,
  toque/mobile e aprovação visual de lançamento. Nada disso é certificado por
  esta auditoria.

## 2026-09-24 — v0.45.2: orçamento de apresentação e evidência de desempenho

- **Decisão:** implementar otimizações externas ao kit gráfico na branch
  `feat/v0452-desempenho`. Preservar as regras e o formato 41 do save.
- **Escopo:** materiais de cenário equivalentes, combinação espacial de folhas
  estáticas, cache de construções, atualização textual a 10 Hz, reutilização de
  buffers e frequência de pose por tamanho em tela. Simulação e deslocamento
  continuam nos caminhos existentes. Eventos críticos antecipam a pose.
- **Alternativa descartada:** podar módulos/curvas dentro dos arquivos gráficos
  protegidos. Pedido ao responsável registrado em `Docs/Requests/v0452-character-performance.md`.
- **Medição:** cenário isolado de 12 residentes, combate 2×4, duas passagens 10×20,
  trocas de arma e três retornos ao Nexus. HP/objetivo estendidos apenas na fixture,
  para manter a carga durante a coleta. Seed, mundo, câmera e qualidade fixos.
- **Comparação:** mesma build, opção de referência acessível somente com flag de
  validação. Isso compara os caminhos principais, não substitui benchmark do
  executável histórico v0.45.1. Liberações de recursos comuns permanecem ativas.
- **Limite de evidência:** primeira captura da janela oculta foi preta com zero
  draws. Foi rejeitada, não divulgada como ganho. A instrumentação corrigida
  renderiza o jogo completo offscreen: mundo nos RTs existentes e UI 1920×1080.
  Não certifica FPS apresentado/vsync nem mundo renderizado em 1080p nativo.
- **Ferramentas:** as skills de diagnóstico visual/desempenho pedem `game-dev`,
  ausente no PATH. Fluxo selado indisponível; fallback no runner Unity existente,
  sem instalar ferramentas ou usar serviços remotos. Métricas não admitidas por
  aquele harness são identificadas como observações locais.
- **Testes históricos:** V032, V033 e V036 falharam também isoladamente; seus
  arquivos e as regras confrontados com o ZIP v0.45.1 são idênticos. Sem ajustes
  silenciosos de gameplay nem exclusão desses testes do runner.
- **Hardware:** Intel i5-10310U / UHD local; certificação GTX 1060/RX 580,
  Android/iOS, duração de horas e medição GPU completa continuam independentes.

### Encerramento dos testes históricos e limites da comparação

- Os três testes antigos foram ajustados à implementação já existente, sem
  mudar as regras: treino efetivo no nível 4 (V032), API de carga de consumíveis
  em vez de alias legado (V033), segundo arco `grave_dawn` (V036). Falhas e
  hashes originais preservados; justificativas completas em `Docs/0.45.2/TESTES.md`.
- A instrumentação do player usa um shader já incluído (`Resources/ArenaFlat`)
  no teste de combinação de malhas. O shader de teste anterior era retirado da
  build; o par interrompido em `Rendered-AB` não será contado como comparação.
- A combinação de malhas mantém posições, normais e UVs, mas o contorno do
  shader AnimeToon é expandido no espaço do objeto. Folhas combinadas passam
  a compartilhar esse espaço e podem ter espessura de contorno ligeiramente
  diferente. Não se promete identidade pixel a pixel nem se altera o shader.
  A inspeção visual e os testes de geometria são evidências distintas.
- Sessões de aproximadamente cinco minutos por modo são um ensaio limitado,
  não uma certificação de estabilidade por horas. Nenhum recurso novo depende
  de teclado ou interfere no fluxo normal de toque.

## 2026-09-24 — v0.45.3: checkpoint Git e higiene do repositório

- **Decisão:** criar `feat/repositorio-checkpoints`, registrar o estado v0.45.2
  no commit `ee1d38963228a61bfd45b7ff76603d2d3f4d6047` e marcá-lo com
  `checkpoint/v0.45.2-before-repo-policy` antes da limpeza do índice.
- **Motivo:** a árvore anterior tinha só 177 arquivos rastreados e centenas de
  alterações locais. Uma tag isolada no commit antigo não recuperaria a versão.
- **Alternativa descartada:** apontar a tag diretamente para a `main` antiga,
  pois faltariam cenas, código, imagens e fontes Blender da versão atual.
- **Git LFS:** padrões para Blender, FBX e imagens aplicados antes do checkpoint;
  `git lfs fsck` passou. `.meta` e código continuam em Git normal.
- **Privacidade:** o DOCX de mecânicas contém referências privadas. Seu hash
  permanece na auditoria, mas o arquivo fica fora do Git e dos novos ZIPs.
- **Gerados:** remover do índice projetos da IDE e `UserSettings`, preservando
  os arquivos no disco. ZIPs anteriores permanecem imutáveis.
- **Publicação:** não enviar o checkpoint ao remoto sem um pedido de publicação;
  a política explica que tag e objetos LFS precisam ser transferidos juntos.

## 2026-09-24 — propostas da matriz atômica de mecânicas

Estas entradas são **proposta — aguardando aprovação do dono**; não constituem mudança de regra, código ou save. Fundamentação e alternativas descartadas estão detalhadas em [DOCUMENTO_LACUNAS.md](Audit/DOCUMENTO_LACUNAS.md).

| ID | Status | Decisão padrão proposta | Motivo / alternativa descartada |
|---|---|---|---|
| DL-01 | proposta — aguardando aprovação do dono | Praça substitui Centro, preservando ID legado só para migração. | Revisão P188 prevalece; descartar apagar o núcleo e saves antigos. |
| DL-02 | proposta — aguardando aprovação do dono | Praça sobe quando metade das instalações elegíveis atinge nível-alvo, arredondando para cima. | P189–190 não define arredondamento; descartar nível por upgrade pago direto. |
| DL-03 | proposta — aguardando aprovação do dono | Pesquisa de instalações passa a desbloquear edifícios/customizador e converte pontos investidos. | P186 revê P151; descartar perda de pontos. |
| DL-04 | proposta — aguardando aprovação do dono | Físico solo e temporizado; habilidades em grupo até quatro; ambos custam recursos sem EXP direta. | Compatibiliza P002/P097/P149/P182; descartar treino instantâneo universal. |
| DL-05 | proposta — aguardando aprovação do dono | Dungeon diária é exceção sem morte permanente, com recompensa reduzida se derrotado. | P215 conflita com morte geral; descartar ressuscitar mortos da Torre. |
| DL-06 | proposta — aguardando aprovação do dono | Assistir replay é livre; rejogar chefe consome Pedra da Regeneração. | Separa P233 de P242; descartar bloquear gravações existentes. |
| DL-07 | proposta — aguardando aprovação do dono | Expedições futuras usam modelo autônomo P222–230; preservar conclusões atuais. | Revisão posterior substitui missão ativa; descartar invalidar progressos. |
| DL-08 | proposta — aguardando aprovação do dono | Andares 10 e 20 são especiais distintos; o 20 usa arquétipo universal e seed individual. | Concilia P115 e P245–260; descartar reutilizar cenário do 10 como 20. |
| DL-09 | proposta — aguardando aprovação do dono | Pedra Baixa só ★1→★2; Intermediária ★2→★3, sem cobrança retroativa. | P263 revisa catalisador; descartar regressão de herói promovido. |
| DL-10 | proposta — aguardando aprovação do dono | Dormitório nível 3 dá 45 vagas provisórias, sem reduzir saves existentes. | P218 oferece intervalo 40–50; descartar escolher extremo arbitrário. |
| DL-11 | proposta — aguardando aprovação do dono | Marcar especiais por andar; 5 é primeira barreira, 10 especial e 20 marco. | Cadência P150/P234 não resolve casos singulares; descartar módulo rígido a cada dez. |
| DL-12 | proposta — aguardando aprovação do dono | Material puro é identidade distinta com rank fixo e linhagem do material base. | Compatibiliza P006/P180; descartar um nome com rank aleatório. |
| DL-13 | proposta — aguardando aprovação do dono | Até andar 40, invasão não mata definitivamente; percentuais de perda ficam abertos. | P269 é frase cortada e imagem privada; descartar números inventados. |
| DL-14 | proposta — aguardando aprovação do dono | Componentes do Navio são rascunho, sem preço ou função online até especificação. | P280 termina em dois-pontos; descartar receita inventada. |
| DL-15 | proposta — aguardando aprovação do dono | Figura P250 é referência privada de escala/silhueta, não personagem a copiar. | Falta texto normativo; descartar importação da arte. |
| DL-16 | proposta — aguardando aprovação do dono | Figuras de layout/item dão só relações topológicas explícitas, não dimensões ou taxas. | P132–146/P195/P231 não parametrizam; descartar medir pixels da ilustração como regra. |
| DL-17 | proposta — aguardando aprovação do dono | Benchmarks de atributos são fixtures de plausibilidade; balancear por percentis medidos. | P065–70/P173/P183 misturam exemplos; descartar torná-los caps absolutos. |
| DL-18 | proposta — aguardando aprovação do dono | Classes/skills geradas por gramática extensível, efeitos testáveis e slots, sem infinito literal. | P156–160/P221/P266 vagos; descartar concatenação ilimitada. |
| DL-19 | proposta — aguardando aprovação do dono | PvP/Portão Dimensional/Navio ficam no backlog até arquitetura online aprovada. | Diretriz atual é offline; descartar serviço novo implícito. |
| DL-20 | proposta — aguardando aprovação do dono | Feitos são eventos persistidos e títulos data-driven com efeito situacional definido. | P282 não traz empilhamento nem replay; descartar título só descritivo. |

### Escopo documental desta auditoria

- **Decisão:** não alterar `UiVersion`, `bundleVersion` nem scripts para esta matriz; o executável permanece v0.45.3 e recebe uma nota documental com sufixo `-audit`.
- **Motivo:** o pedido atual proíbe mudanças de código de jogo e requer apenas documentação; um incremento exibido no produto sem build e teste novo seria enganoso.
- **Alternativa descartada:** marcar o jogo como v0.45.4 só para registrar a auditoria, deixando código, build e capturas de v0.45.3.
- **Próximo passo:** aplicar o incremento normal e executar suíte/build na próxima entrega que modifique a implementação, após decisões DL relevantes.

### 2026-09-24 — v0.45.4: separação e eventos observacionais

- **Decisão:** separar apenas `NexusWorldView`, `MissionSimulation`,
  `ExpeditionArenaView` e `NexusFacilitiesUI` neste escopo; não editar
  `ProceduralAvatarFactory`, pois seus métodos são visuais e esse caminho está
  reservado ao responsável por gráficos. Pedido em
  `Docs/Requests/v0454-visual-factory.md`.
- **Motivo:** respeitar propriedade de arquivos sem fingir que um corte mínimo
  da função `RotationForMovement` resolveria o tamanho da fábrica.
- **Alternativa descartada:** mover métodos de malha/material/pose por engenharia
  de regras apenas para satisfazer o limite de bytes.
- **Decisão:** o barramento notifica e não persiste; `AchievementUnlocked`
  permanece contrato não emitido até haver regra aprovada. Replays acionam VFX
  via eventos, mas não mudam recompensas.
- **Alternativa descartada:** listeners calcularem ou alterarem resultados da
  campanha e consumirem RNG determinístico.

### 2026-09-24 — v0.46.0: catálogos versionados de conteúdo

- **Decisão:** usar JSON `TextAsset` em `Resources/Content/v1`, carregado por `Resources.Load`, com validação de Editor obrigatória no build. O conteúdo é empacotado e só-leitura; a janela de Editor modifica a origem em `Assets`, nunca o pacote instalado.
- **Motivo:** `StreamingAssets` em iOS não é um caminho de arquivo gravável comum e em Android pode residir no APK; `Resources.Load` mantém leitura igual nas plataformas-alvo sem dependência externa. A validação e o browser compensam o fato de `JsonUtility` não validar esquema sozinho.
- **Alternativa descartada:** ler JSON com `File.ReadAllText` em runtime ou instalar biblioteca externa.
- **Decisão:** manter números dos enums legados e saves com `contentId` ausente. Somente construções novas usam `NexusBuildingType.Custom` e `contentId` estável; nenhuma versão de save sobe apenas por adicionar o campo opcional. Chaves `nameKey`/`descriptionKey` reservam integração com P17/P18, ainda não presentes neste repositório.
- **Alternativa descartada:** renumerar enum ou reescrever saves existentes durante a migração de conteúdo.

### 2026-09-25 — v0.47.0: localização e preferências de acessibilidade

- **Decisão:** tabelas JSON `TextAsset` em `Resources/Localization`, com PT-BR
  fonte e fallback, em vez do pacote Unity Localization. A infraestrutura é
  pequena, offline, compatível com o carregamento já usado pelos catálogos e
  não acrescenta dependência nem acesso a `StreamingAssets` em iOS.
- **Alternativa descartada:** pacote novo nesta fase sem necessidade para o
  escopo inicial; exportar todo texto como arquivo gravável externo ao app.
- **Decisão:** campos opcionais de apresentação no save v41, sem subir o formato:
  os dados anteriores são preservados e os defaults são preenchidos por
  `Upgrade`. O idioma e a acessibilidade pertencem à campanha; uma campanha
  nova começa em PT-BR até existir perfil global de usuário.
- **Alternativa descartada:** `PlayerPrefs` como única fonte do idioma, que
  não satisfaria persistência no save.
- **Decisão:** ES/JA são apenas estrutura e fallback PT-BR. A UI principal usa
  primeiro chaves estáveis; um adaptador literal cobre telas uGUI antigas
  durante migração. A auditoria do scanner impede declarar EN completo antes
  de eliminar os textos restantes.
- **Alternativa descartada:** tradução automática sem revisão publicada como
  se fosse localização final, ou trocar IDs de domínio em regras/replays.

### 2026-09-25 — v0.48.0: input móvel e limite de validação iOS

- **Decisão:** manter o Input legado da Unity 2022.3 e introduzir `IGameInput` com provedores teclado/mouse e toque. A simulação recebe as mesmas ações e valores de antes; não há pacote novo. **Alternativa descartada:** migrar todas as telas e atalhos para o novo Input System numa única versão, aumentando o risco de regressão e exigindo nova dependência.
- **Decisão:** Android API 26+, ARM64/IL2CPP, paisagem e Vulkan com GLES3 como fallback. iOS 15+, ARM64/IL2CPP e Metal são alvos de preparação; ícones finais e perfil em aparelho aguardam arte e dispositivo. **Alternativa descartada:** manter ARMv7 como único alvo ou declarar uma build móvel de loja sem validação.
- **Situação confirmada pelo dono:** não há Mac nem conta Apple Developer; também não há aparelho Android disponível. O host Windows tem Android Build Support, SDK/NDK e ADB, mas nenhum aparelho conectado e nenhum emulador instalado; não tem iOS Build Support. Portanto iOS fica **[não validado em dispositivo]** e Xcode exportado permanece pendente neste host. O requisito vigente de upload da Apple em 25/09/2026 é Xcode 26+ com SDK iOS/iPadOS 26+ desde 28/04/2026: <https://developer.apple.com/news/upcoming-requirements/?id=04282026a>. Compatibilidade da exportação Unity 2022.3.62f3 com Xcode 26 não foi comprovada; não atualizar Unity sem aprovação.
- **Decisão:** manter o save no esquema 41 porque o input móvel não acrescenta campos de campanha. Novo jogo em aparelho móvel inicia em automático; saves existentes mantêm seu modo. **Alternativa descartada:** forçar modo automático ao migrar e alterar a preferência gravada do jogador.
- **Limitação conhecida:** sem fonte de tempo confiável de servidor, um dispositivo offline não permite impedir fraude de relógio entre reinicializações. Não alterar a lógica diária/semana/farm nesta fase sem uma regra de produto aprovada para saltos de hora; registrar como pendente em vez de afirmar proteção inexistente.
- **Decisão:** manter o identificador Android provisório e a assinatura Debug somente nos pacotes de validação local até o dono definir identificador editorial e keystore de produção. **Alternativa descartada:** inventar um domínio/editor e tratar um AAB de teste como publicável.

### 2026-09-25 — P21: teste URP e desempenho antes de nova arte

- **Decisão:** usar o pacote oficial Universal RP 14.0.12, já resolvido pelo teste isolado da mesma versão de Unity, e fazer a migração reversível na branch `feat/urp-performance-p21`. Os shaders de compatibilidade ficam fora dos caminhos reservados ao agente de gráficos. **Motivo:** a documentação oficial da Unity exige migração manual de shaders customizados; o projeto tem câmeras e RenderTextures próprias. **Alternativa descartada:** trocar apenas `GraphicsSettings` ou editar diretamente o shader `ManhwaCharacter` de propriedade do agente de gráficos.
- **Decisão:** primeiro registrar uma linha de base no executável Built-in em 1920×1080 offscreen com 48 residentes, combate 10×30 e andar 10 real com 500/3.240 forças abstratas. Esses números são estado lógico; não há 3.740 modelos individuais. A instrumentação de teste não altera missões nem replays de campanha. **Alternativa descartada:** chamar o ensaio anterior de 12 residentes/10×20 de cobertura integral do novo pedido.
- **Decisão:** os perfis Baixo/Médio/Alto priorizam escala de render, sombras e LOD; FPS em GPU GTX 1060/RX 580 ou aparelho móvel requer medição nesses dispositivos. O host Intel UHD não certifica as metas. Não há aparelho Android, Mac, conta Apple Developer nem módulo iOS; iOS permanece **[não validado em dispositivo]**. **Alternativa descartada:** inferir FPS, temperatura ou consumo de memória de celular a partir de captura do Editor/Windows.
- **Decisão:** manter a migração URP reversível como candidata v0.49.0, sem liberar nova arte com base apenas no benchmark atual. No player Release final, o 10×30 teve −60,3% draw calls e −72,6% SetPass contra Built-in, mas o Nexus apresentou +51,6% SetPass e os tempos no Intel UHD ficaram fora das metas. A regressão do Nexus e a variabilidade entre execuções ficam registradas em `Docs/Perf/REPORT-v0.49.0.md`. **Alternativa descartada:** anunciar 60 FPS ou paridade geral por extrapolação de um único cenário.
- **Decisão:** compartilhar materiais de cor idêntica apenas em partes estáticas do Nexus; piso, muralhas, caminhos e emissões mantêm instâncias exclusivas porque podem mudar individualmente. O contador de materiais do fixture caiu 338→176, porém SetPass não melhorou. **Alternativa descartada:** aplicar um único material global e quebrar customização, seleção ou emissão para produzir um número de benchmark artificialmente menor.
- **Decisão:** tratar iPhone 11/iOS 15 e Android de 4 GB como alvos mínimos **provisórios** do orçamento, não como suporte certificado. O pacote URP 14.0.12 compila no Windows; APK e AAB Android IL2CPP ARM64/ASTC foram gerados após o pooling com 0 erros/0 avisos, mas não executados em aparelho. iOS IL2CPP/Metal permanece sem exportação/validação, pois faltam Mac/Xcode/módulo/conta. **Alternativa descartada:** declarar o pacote compatível em aparelho sem execução real.

### 2026-09-26 — P22: sistema de design e primeira passagem de ambientes

- **Decisão:** manter uGUI compatível com os builders existentes e adicionar tema
  ScriptableObject/prefabs em `Resources/UI`, sem pacote de UI ou fonte externa.
  Migrar primeiro ações/blocos vitais da arena. **Alternativa descartada:**
  reescrever todas as telas e mudar a navegação/regras durante polimento visual.
- **Decisão:** substituir polling de `AnimeUiPolish` por observadores de
  hierarquia e aplicação coalescida no Canvas; conservar o adaptador legado
  durante a migração. **Alternativa descartada:** continuar varrendo a árvore
  a cada 0,65 s ou declarar o sistema incremental completo sem tê-lo feito.
- **Decisão:** preenchimento UI sólido + bordas reais, pois os sprites sliced
  apareciam sem preenchimento em capturas URP deste projeto. **Alternativa
  descartada:** tratar o desaparecimento como mero ajuste de cor.
- **Decisão:** misturar quatro amostras do chão com offsets estáveis e variação
  macro; usar arte original de floresta/pântano, sem depender de bordas tileable
  perfeitas. **Alternativa descartada:** aumentar apenas a escala de uma textura
  repetida ou fingir que um splat/triplanar completo já existe. Custo adicional
  de GPU precisa perfil; os hashes da campanha não participam do shader.
- **Decisão:** malhas compartilhadas substitutas em `Scripts/Environment`, sem
  tocar nos caminhos do proprietário de gráficos. Kit Nexus/biomas/cartas final
  solicitado em `Docs/Requests/P22-Environment-Nexus-Cards.md`. **Alternativa
  descartada:** editar arte protegida ou publicar as malhas intermediárias como
  finalizadas.
- **Decisão:** capturas do Unity em RenderTexture nas dimensões exigidas são
  evidência de layout/render offscreen. “TouchSim” não é Android/iPhone/iPad real,
  não simula automaticamente notch e não equivale ao Device Simulator.
  **Alternativa descartada:** certificar aparelho ou zero sobreposição universal
  a partir de um runner que verifica apenas textos e pares críticos.

### 2026-09-26 — P23: cerimônia, transparência e identidade de invocação

- **Decisão:** sortear e salvar a lista completa antes da cerimônia. Portal,
  câmera de preview, carta, partículas e áudio apenas apresentam os resultados.
  Pular/virar não chama o RNG nem altera a equipe. **Alternativa descartada:**
  sortear por clique ou fazer o suspense determinar raridade.
- **Decisão:** manter `SummonRarityRules`, custos e garantia compartilhada
  existentes. Mostrar taxas por enumeração dos 10.000 resultados possíveis,
  incluindo o nível real do Altar e o próximo pull garantido. **Alternativa
  descartada:** mostrar taxas base estáticas que omitem melhorias da instalação.
- **Decisão:** catálogo JSON schema 1 em Resources para três identidades
  originais nomeadas, com chance condicional de 20% somente dentro de sua
  raridade. Rotação a cada arco de dez andares, ciclando as três identidades.
  Canal local de seed não consome o RNG da campanha; nenhuma classe/atributo
  é aumentada pelo banner. **Alternativa descartada:** alterar as taxas de
  estrelas ou forçar um mago quando o destaque é sorteado. A integração global
  de WorldBranding/P17 permanece separada; nomes do banner já estão nos dados.
- **Decisão:** duas listas aditivas no save v41: histórico com limite 100 e
  coleção persistente de identidades/equipamentos/materiais descobertos.
  Saves antigos conservam contador e saldos; não fabricar pulls históricos.
  **Alternativa descartada:** aumentar formato sem necessidade ou reconstruir
  histórico fictício a partir do inventário atual.
- **Decisão:** usar o modelo 3D/retrato fixo existente e meshes UI originais
  para portal/moldura/silhueta; não tocar nos caminhos do proprietário de arte.
  Áudio sintético original fornece hooks P12, não uma biblioteca final de som.
  **Alternativa descartada:** baixar assets sem licença/autorização ou chamar
  o portal em composição UI de cinematografia do Altar no mundo 3D.
- **Decisão:** projeção econômica por regras com hipótese explícita de dez
  vitórias/hora. Conquistas ainda não pagam gemas no código: contribuição 0,
  sem inventar recompensa/telemetria. **Alternativa descartada:** inflar renda
  estimada ou ajustar a economia durante apresentação.
- **Decisão:** evidência móvel é TouchSim no Windows. Sem aparelho/emulador
  Android, Mac, conta Apple Developer ou iOS; iOS **[não validado em dispositivo]**.
  Nenhum pacote novo. Builds e capturas não certificam FPS, áudio perceptivo,
  dp físico, notch ou temperatura.

### 2026-09-26 — P12: áudio original e desacoplado

- **Decisão:** AudioMixer nativo, catálogo ScriptableObject e pool limitado;
  nenhum pacote novo. Música crossfade equal-power no grid 120 BPM, não stems
  de compositor inexistentes. **Alternativa descartada:** sources novos por
  golpe ou PlayOneShot sem orçamento.
- **Decisão:** gerar WAVs originais por ondas/ruído/envelopes em Editor. Eles
  são placeholders e devem ser substituídos por áudio original encomendado.
  **Alternativa descartada:** baixar áudio não licenciado ou fingir dublagem.
- **Decisão:** áudio é consumidor de GameEventBus; passos e condição das armas
  vêm de observação read-only das views. RNG sonoro privado, nenhum consumo da
  seed de campanha; replays preservados. **Alternativa descartada:** sons
  dentro de MissionSimulation ou mexer em dano para sincronizar impactos.
- **Decisão:** volumes aditivos no save 41; sentinel initialized permite migrar
  volume PlayerPrefs antigo mesmo quando JsonUtility cria um objeto ausente.
  **Alternativa descartada:** aumentar formato/resetar progresso por preferências.
- **Decisão:** não implementar Salão de Memórias, conquistas nem missão nova
  do andar 20 para disparar som. Catálogo/hook preparado e limitação explícita.
  **Alternativa descartada:** ampliar mecânicas fora do prompt.
- **Decisão:** Nexus sem relógio visual próprio usa hora local apenas para
  música dia/noite. Nenhuma regra/clima/recompensa usa essa hora.
- **Decisão:** ADPCM para curtos, Vorbis Streaming para loops, mono22.050Hz,
  orçamento de clips curtos8MiB. Backend e buffers precisam de medição real.
- **Decisão:** criação do mixer usa API de autoria via reflexão só no Editor,
  verificada no [código oficial Unity2022.3](https://github.com/Unity-Technologies/UnityCsReference/blob/2022.3/Editor/Mono/Audio/Mixer/Bindings/AudioMixerController.cs).
  Player não usa reflexão nem gera código em runtime.
- **Decisão:** pausa/foco/configuração de áudio retomam loops sem repetir
  one-shots. iOS usa [stopAudioOutputOnMute](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/AudioSettings.Mobile-stopAudioOutputOnMute.html);
  Android consulta ringer mode sem nova permissão. Sem dispositivos disponíveis:
  Android não certificado; iOS **[não validado em dispositivo]**.
- **Decisão:** preparar as configurações existentes do ShaderGraph antes do
  BuildPipeline e validar novamente no preprocessador. Depois de recompilar ou
  trocar o alvo, o ShaderGraph 14.0.12 reportou um singleton já existente. A
  primeira tentativa de apenas consultar o getter no preprocessador foi
  insuficiente; a preparação passou a reaproveitar o objeto nativo já carregado
  e recompor seu cache estático, sem destruir objetos nem escolher entre
  duplicatas. O AAB expôs uma segunda ocorrência com cache vazio: nesse caso,
  criar uma instância nativa e restaurar os três inteiros do arquivo existente,
  sem usar o getter que carregava instâncias duplicadas. Teste de idempotência
  e arquivo preservado incluído. Reflexão somente no Editor; nenhum shader, PackageCache ou
  ProjectSettings é reescrito manualmente. Erros não são filtrados e mais de
  uma instância aborta a preparação. **Alternativa descartada:** apagar Library,
  editar o pacote gerado ou ignorar totalErrors no relatório. Referência de
  lifecycle: [ScriptableSingleton Unity 2022.3](https://github.com/Unity-Technologies/UnityCsReference/blob/2022.3/Editor/Mono/ScriptableSingleton.cs).
- **Decisão:** o emissor instalado no tema publica apenas AudioCueRequested,
  não um segundo UiClick. Os builders preexistentes continuam donos do fato
  de interface; ambos compartilham o mesmo mapeamento/cooldown sonoro. Testes
  verificam um fato e um som por gesto de um botão já instrumentado.
  **Alternativa descartada:** duplicar eventos e confiar somente no cooldown,
  o que poluiria futuros consumidores de tutorial/telemetria.

## 2026-09-26 — P13 / v0.53.0: impacto sem regra nova

- **Decisão:** IPresentationTime separado. Hit-stop/slow só afetam animação,
  interpolação e VFX; tick, dano, RNG e replay não usam o relógio visual.
  **Alternativa descartada:** Time.timeScale/fixedDeltaTime ou pausa da simulação.
- **Decisão:** partículas originais em uma malha dinâmica, pools fixos PC 768/96,
  mobile 256/32, culling por viewport/distância. Nenhum pacote ou asset de terceiros.
  **Alternativa descartada:** criar/destroçar objetos por golpe e sistemas ilimitados.
- **Decisão:** consumir os fatos P02 disponíveis e observar estado read-only para
  telegraph, quebra e Berserk. Sem adicionar efeitos mecânicos novos para justificar
  uma animação. Elemento por afinidade/equipamento/função quando o fato não tem tag.
  **Alternativa descartada:** inventar elemento, veneno, imunidade ou ataque do líder.
- **Decisão:** preservar arquivos visuais de propriedade do agente de gráficos;
  pedido de sockets/trilhas em Docs/Requests/p13-combat-impact.md.
- **Decisão:** A/B de vídeo usa a mesma sequência de estados/eventos gravados.
  Diagnóstico demonstrou expiração por relógio real no cache legado do NavMesh,
  causando trajetórias diferentes em duas execuções sob cargas distintas. Golden
  P02 e comparação independente on/off continuam no domínio; transparência no relatório.
  **Alternativa descartada:** alterar a navegação/regra fora do escopo ou esconder hashes.
- **Decisão:** save 41 recebe somente preferências aditivas; sem migração destrutiva.
  Android build não certifica aparelho; iOS **[não validado em dispositivo]**.

## 2026-09-26 — P14 / v0.54.0: primeiro contato e demo

- **Decisão:** FTUE aditivo em contas novas; contas anteriores mantêm tutorial,
  RNG, economia, missões, replays e construções. Save permanece 41; `ftue: null`
  é uma conta anterior, não um pedido de reinicialização. Dados futuros/inválidos
  do tutorial ficam preservados e a orientação interativa é suspensa.
  **Alternativa descartada:** recomeçar contas existentes ou migrar por reset.
- **Decisão:** a primeira pessoa humana já garantida pelo tutorial participa da
  cerimônia P11; dois acompanhantes gratuitos usam a tabela Comum real, sem
  garantir raridade excepcional. Recompensa inicial explícita de 4 gemas,
  24 materiais e 16 suprimentos permite a Câmara (35 materiais + 4 gemas).
  Início mantém 0 gemas e 1000 ouro antes da recompensa; Câmara começa ausente
  somente nesse fluxo. Valores e objetivos estão em `Onboarding/ftue-v1.json`.
  **Alternativa descartada:** manipular taxas, duplicar Câmara ou fakear gastos.
- **Decisão:** tempos 60/240/900 segundos são metas de roteiro, não esperas
  artificiais. O bot mede execução automatizada; o ritmo humano e qualidade
  irresistível precisam de playtest/aprovação. Síntese mantém dupla confirmação
  e pode ser recusada sem sacrificar ninguém; treino utiliza chance e recursos
  reais, não dá EXP nem habilidades fictícias.
- **Decisão:** consentimento desligado por padrão; tempo ativo, etapa e eventos
  de conclusão/interrupção ficam somente no save local. Desligar apaga métricas.
  Interrupção não é declarada abandono definitivo sem retorno de jogador.
  **Alternativa descartada:** transmissão automática, identificadores e analytics externo.
- **Decisão:** DEMO usa `extraScriptingDefines`, sem alterar define global. Limita
  Torre a 10, preserva saves e permite rejogar. Sem URL pública fornecida, CTA
  registra interesse local e informa que a página ainda não está publicada.
  **Alternativa descartada:** inventar página de loja ou coletar contatos.
- **Decisão:** evitar sobrepor os controles: orientação recolhe em faixa após
  abrir uma ação; Códice é acessível por toque/mouse, sem hover ou atalhos únicos.
  Mesmos comandos e handlers são usados por bots PC e de toque simulado.
  Não há Android disponível; iOS **[não validado em dispositivo]**.
- **Decisão:** teste real do fluxo revelou andar 3 aleatório de operação dividida,
  impossível de completar com comandos ainda bloqueados. Contas P14 novas usam
  dificuldade Standard e objetivos curtos definidos em dados: eliminação,
  eliminação, sobrevivência e defesa, uma fase cada. Clima, mapas, seed, monstros
  e estados são registros reais, imutáveis; andar 5 conserva a narrativa existente.
  Campanhas anteriores não recebem esses registros. **Alternativa descartada:**
  forçar vitória, liberar todas as táticas ou alterar globalmente o balanceamento.
- **Decisão:** modo automático inicia o FTUE em PC/toque, com troca manual pelo
  controle existente. Habilidade descoberta na primeira missão também satisfaz
  a lição posterior, após confirmação do jogador; não exigir uma habilidade
  duplicada ou falsa só porque foi aprendida antes da etapa de treino.
- **Decisão:** save DEMO em subpasta própria, isolado do jogo completo. Smoke de
  executável verifica o define/gate real; as capturas do final usam a mesma UI
  no Editor. **Alternativa descartada:** arriscar campanha completa com a demo.

## 2026-09-27 — P14: proteção de conta anterior no JSON

- **Decisão:** marcador raiz aditivo `ftueCreated` só é ativado na criação de
  uma conta P14. A migração real em memória demonstrou que JsonUtility cria
  objetos inline ausentes (inclusive com schema 1), então testar `ftue == null`
  sozinho era insuficiente. Sem o marcador, o objeto fantasma é descartado,
  sem modificar qualquer recurso, herói, item, equipe, Torre ou replay.
  Com marcador, estados futuros/inválidos ficam preservados e inativos.
  **Alternativa descartada:** aumentar o formato, resetar campanha, mudar o
  desserializador de todos os campos ou aceitar FTUE involuntário em conta antiga.

## 2026-09-27 — v0.56.0: simuladores e robustez

- **Decisão:** simulações usam APIs reais, seeds fixas e nenhuma alteração de taxas,
  dano, recompensa ou resgate. O bot possui política documentada e pode parar;
  varredura independente dos 100 andares não equivale a campanha completada.
  Tempo lógico é medido; 90 segundos de preparação são hipótese configurável,
  não tempo observado de pessoas. **Alternativa descartada:** forçar vitórias.
- **Decisão:** riscos de design detectados (perda total sem saldo, exigência de
  dez pessoas, recusas, catalisadores) são registrados com prioridade, não
  resolvidos com novas mecânicas fora do escopo. P0 conhecido impede afirmar
  que o jogo está livre de softlocks.
- **Decisão:** store de save compartilhado com o jogo, checksum SHA256 opcional
  no documento JSON (campo ignorado por versões anteriores), validação mínima
  de campanhas legadas, flush do temporário e preservação de backup após
  recuperação. Formato de gameplay permanece 41, sem reset ou novo RNG.
  Testes do serviço completo só podem abrir diretório temporário com nonce e
  flag de validação. **Alternativa descartada:** fuzzar save pessoal.
- **Decisão:** nenhuma recuperação é garantida se ambas as cópias forem
  destruídas. Nesse caso preservamos bytes e bloqueamos gravação; backup
  representa último checkpoint, não pode inventar transações perdidas.
- **Decisão:** CI rápido mede regras/saves; modo `-Soak` executa uma hora real
  no player. Crescimento é comparado após warmup, GC e retornos ao mesmo Nexus.
  Limites são metas iniciais configuráveis, não uma certificação de aparelhos.
  Android/iOS sem dispositivo: [não validado em dispositivo]. Sem pacotes novos.
- **Decisão:** empates de timestamp nos replays preservam ordem de entrada por
  ordenação estável. O fuzz de arquivos longos demonstrou que `List.Sort` trocava
  a ordem em carregamentos repetidos, mesmo com conteúdo idêntico. Nenhum dado de
  simulação/replay foi alterado. **Alternativa descartada:** alterar timestamps
  históricos ou ignorar diferenças de JSON no teste.
- **Decisão:** pilotos interrompidos ficam identificados e separados; a sessão
  longa usa renderização offscreen explícita e o limite de residentes já existente
  no modo de estresse. Contador GC/frame indisponível é reportado como `-1`, nunca
  como zero alocações. Memória/contagens de coleta continuam mensuráveis. Executar
  o Editor em paralelo invalida certificação de FPS, mas não a duração real nem
  os checkpoints de crescimento de memória. **Alternativa descartada:** declarar
  uma hora a partir de ticks acelerados, capturas pretas ou um teste de poucos minutos.
- **Decisão:** build Windows verifica se o player daquele destino ainda está em
  execução e recusa sobrescrevê-lo. CI e sessão longa podem coexistir, mas o
  build final é repetido somente após o encerramento do player. **Alternativa
  descartada:** substituir assets mapeados de uma sessão ativa ou encerrar um
  teste de uma hora antecipadamente para liberar seus arquivos.

## 2026-09-28 — v0.57.0: morte, memória e mentalidade

- **Decisão:** prevalece o pedido explícito mais recente: morte é permanente em
  Torre e dungeons. Não existe retorno protegido para um morto; quase-morte ainda
  viva só se recupera ao encerrar a missão antes do prazo lógico. A frase antiga
  do documento que preservava mortos em dungeon diária não é aplicada.
  **Alternativa descartada:** ressuscitar silenciosamente em atividades específicas.
- **Decisão:** feridas físicas dos sobreviventes se recuperam no retorno, conforme
  orientação anterior do dono; lesões têm consequências durante a missão e deixam
  histórico. Traumas e consequências mentais persistem. Amputação visual detalhada
  requer o responsável pelos assets, solicitado em Docs/Requests/v057-memorial-art.md.
  **Alternativa descartada:** introduzir uma economia de próteses/cura não solicitada.
- **Decisão:** formato 42 é necessário: itens dos mortos ficam em custódia fora
  do inventário até recolhimento, ou perdidos na aniquilação. Um leitor antigo não
  entende essa propriedade. Migração preserva itens legados sem confiscá-los e
  registra datas históricas desconhecidas como desconhecidas, sem inventar mortes.
- **Decisão:** cada missão possui versão de regras. Expedição já em andamento e
  replays anteriores conservam versão 0; missões futuras recebem versão 1. Campos
  aditivos são excluídos do checksum legado; nenhuma referência golden é regravada.
  **Alternativa descartada:** mudar resultados gravados para adequá-los às regras novas.
  Correção de carregamento vale também para save antigo: zero HP sem um estado
  de quase-morte já registrado não recebe um prazo novo de 20 s. Herói já morto
  no roster nunca reaparece vivo numa missão ativa inconsistente. Isso corrige
  o carregamento, não a reprodução de replays históricos.
- **Decisão:** relíquia/aversão são sorteadas com DeterministicRandom endereçado
  pela seed visual; não consomem RNG da campanha. Data UTC é metadado de arquivo,
  nunca entrada da simulação. Espólio tem cópias históricas independentes dos itens
  novamente utilizáveis para que futuras melhorias não reescrevam o passado.
- **Decisão:** o Salão é uma construção original opcional de 24 materiais e 2
  gemas, no catálogo existente, com até 10 níveis. Homenagem oferece consolo pequeno
  e único por registro; jamais cura mortos nem concede item duplicado. Arquitetura
  procedural fora dos caminhos de arte protegidos; nenhum pacote/asset foi baixado.
- **Decisão:** all-party wipe é calculado sobre todas as equipes efetivamente
  enviadas. Quase-morte com prazo restante conta como sobrevivência. Na derrota
  especial todos os enviados morrem, inclusive quem ainda tinha vida.
- **Decisão:** o modal de memória usa safe area, layout groups, alvos de 48 unidades
  e eventos tipados MemorialTributeStarted/MemorialEquipmentCollected. Música Luto
  integra o observador P12; o evento da homenagem fica disponível para diálogos P17.
  Testes de toque são simulação no Editor, não validação Android/iOS em aparelho.

## 2026-09-28 — v0.58.0: andar 20, imunidade e regeneração

- **Decisão:** premissa do andar 20 é universal, mas chefe, habilidade,
  fraqueza, padrão e apresentação são seed-locais. Nome/estatísticas ficam
  persistidos e não variam com o equipamento do jogador. Trilha B original,
  sem nomes/personagens/arte da obra. **Alternativa descartada:** reusar um
  chefe fixo ou consumir RNG da campanha na geração de apresentação.
- **Decisão:** formato 43 registra propriedade/consumo das Pedras, pedidos e
  snapshots do encontro. Só missões novas ganham `encounter.version=1`;
  missões/replays antigos não são reconstruídos. Snapshots completos (v057
  ou v058) não passam pelo rebinding legado ao carregar. Zero é coordenada
  válida, e arena sem obstáculos não significa save incompleto.
  **Alternativa descartada:** recalcular mapa/compatibilidade de missão ativa.
- **Decisão:** registros históricos do 20 não são reescritos. Nova entrada
  usa encontro v1; replay arquivado continua o que foi gravado. Uma conta
  antiga já acima do 5 recebe `max(1, maiorAndar/10)` pedras uma única vez
  na migração, sem tocar moedas ou inventário. **Alternativa descartada:**
  tornar o novo item um bloqueio sem fonte para contas já avançadas.
- **Decisão:** 15 mobilizados participam do risco especial mesmo enquanto
  reservas. Envio condicionado é decisão do Mestre e um comando gravado.
  Campo aberto do 20 usa navegação matemática determinística, não o serviço
  NavMesh ligado à câmera. A arena visual não muda trajetórias/resultados.
- **Decisão:** bênção não atravessa imunidade; selos retomados restabelecem
  a proteção. Buff dura 18 s e só pode repetir após 24 s desde o último uso.
  Erro reinicia o padrão sem gasto de item. Mouse e toque têm caminhos iguais.
- **Decisão:** reentrada jogável em chefe já concluído gasta uma pedra após
  todas as validações de equipe. Recompensa base é igual, pedra de marco não
  se duplica. Observação pedida por herói em chefe também gasta pedra;
  arquivo diagnóstico do Mestre é gratuito, sem recompensa ou efeito de treino.
  Saguão físico/observação coletiva permanece parcial, sem criar bônus fictício.
- **Decisão:** andar 5 é uma barreira especial adicional mesmo em mundo normal;
  os demais especiais mantêm a cadência do WorldIdentity (5 em dificuldades
  altas, 10 nas normais). Classificação é da conta/Mestre, não classe dos heróis.
- **Decisão:** arte protegida não foi editada. Modelos existentes substituem
  provisoriamente o chefe e marcos; demanda artística separada registrada.
  Nenhum pacote ou asset externo foi adicionado. Testes de celular são TouchSim;
  sem aparelhos/Mac, não há certificação Android/iOS ou aprovação artística humana.
- **Decisão:** contratos, coleta diária e exploração do marco 20 não são o
  andar 20. A criação recebe explicitamente o contexto de Torre; atividades
  paralelas conservam as próprias regras. Veneno usa uma fórmula de alquimia
  no enum existente (ID acrescentado ao final), consumo pré-equipado e duração
  lógica; não substitui o efeito elemental de uma arma. **Alternativa descartada:**
  acoplar a identificação do chefe somente ao número de nível da atividade.
- **Decisão:** a coorte econômica P19/v056 permanece em regras históricas
  explícitas de mortalidade/encontro, para comparação com a mesma linha de base.
  Não certifica a economia v058; os bots novos usam as regras v1 e três equipes.
  Referências golden e limiares econômicos não foram regravados/relaxados.
- **Decisão:** o teste de migração v057 exige o formato vigente do save em vez
  de fixar 42. Continua exigindo regras antigas na missão ativa e integridade
  de equipamento/economia/replays. Uma falha só por número de versão não é
  evidência de que um replay mudou; os checksums são testados separadamente.
- **Decisão:** objetos inline vazios materializados por JsonUtility não são
  descobertas: versões zero não ativam encontros e chefe vazio é normalizado
  antes da geração por seed. Golpe imune não acumula ferimento/ponto vital.
  Pedidos de observação consideram também estresse/trauma, pois fadiga física
  é restaurada no retorno; pedidos de participação só se cumprem na entrada.

## 2026-09-28 — v0.59.0 / Praça, anexos e alojamento

- **Decisão:** checkpoint recuperável `checkpoint/base-before-v059-20260928`
  (snapshot das alterações rastreadas) e branch `feat/base-plaza-v059`.
  Alterações/capturas preexistentes não são descartadas nem incluídas como
  implementação desta versão. Saves pessoais só são lidos em clones na memória.
- **Decisão:** manter os IDs/valores numéricos `NexusCore` e instalações existentes;
  o nome exibido passa a Praça. Casa de Banho/Saguão são valores acrescentados
  ao fim do enum. Envelope 43 permanece, com `settlement.rulesVersion=1` aditivo.
  Instalação ocorre no carregamento real/criação nova, não retroativamente
  nos snapshots de missão/replay nem nas fixtures econômicas históricas.
- **Decisão:** nível 2 exige ceil(N/2); 3–10 exige floor(N/2)+1 das instalações
  construídas, excluindo Praça, portão e tipos aposentados. Conta recebe a mesma
  XP dos upgrades (10 × novo nível; fusões têm peso 4/3 no XP), mas usa limiares
  maiores. Praça já comprada nunca é rebaixada. Fusão conta como uma instalação;
  seus níveis herdados não geram XP outra vez. Alternativa descartada: apagar
  a base antiga para impor a disposição inicial.
- **Decisão:** dormitório lv.3 comporta 45 pessoas em dois pisos; capacidade
  limita inventário, não a existência dos heróis antigos excedentes. Distribuição
  inicial equilibrada; concentração manual é preservada e causa desconforto.
  Pisos superiores começam com camas/sofás melhores. Mobiliário em três graus
  de conforto (não editor livre de móveis 3D), com custo de materiais explícito.
- **Decisão:** plebeu/nobre decorre da origem/ofício, não da quantidade de estrelas;
  estrelas influenciam aceitação, com exceções determinísticas por pessoa/dia.
  Restrições bloqueiam visitas, alocação de trabalho/treino e refeições.
- **Decisão:** comidas básicas ilimitadas não exigem estoque. Carne e trigo novos
  só entram no retorno de dungeon diária; trigo é um estoque aditivo (1 lote
  por 3 coletas entregues), sem invalidar materiais/receitas antigas. Cafeteria
  precisa estar conectada ao dormitório servido; cozinheiro ausente em missão
  conserva o ofício mas não prepara refeições. Padeiro/açougueiro especializado
  dá qualidade adicional ao prato correspondente.
- **Decisão:** Pesquisa de Performance passa a desbloquear tipos do catálogo e
  customizador; o bônus genérico anterior deixa de ser aplicado nessa coorte.
  Tipos já existentes conservam funções e níveis. Pesquisadores continuam com
  exceção de acesso ao trabalho antes da Oficina para não bloquear a pesquisa.
- **Decisão:** +50% de materiais de construção no encerramento de atividades
  da nova coorte, sem alterar ouro/gemas/RNG/regras dos combates ou suas trilhas.
- **Decisão:** seções novas são plataformas conectadas acessíveis pelo controle
  de câmera e pela navegação; Portão Dimensional é selado sem teleporte/conteúdo
  multiplayer. Máximo atual: três seções, desbloqueadas em conta 1/2/4.
- **Decisão:** não tocar na propriedade do agente de gráficos. Arquitetura da
  Praça/novos anexos utiliza malhas locais compostas fora dos caminhos protegidos;
  acabamento definitivo/ambientes internos seguem em pedido separado. Câmara
  de Conversão não foi encontrada no código e é dependência do P05, não uma
  instalação apenas descritiva criada para marcar uma caixa como concluída.
- **Decisão:** nenhum pacote novo. Android/iOS continuam sem aparelho disponível;
  capturas TouchSim são testes de interface, não certificação em dispositivo.
- **Decisão:** Banho/Saguão progridem em efeito diário: +2 moral/-3 estresse no
  nível 1, mais um ponto a cada dois níveis. Vale a melhor instalação acessível,
  não a soma de cópias. Parâmetros no catálogo. Alternativa descartada: melhoria
  apenas cosmética ou acumular benefícios ilimitados de anexos repetidos.
- **Decisão:** passagens entre seções partem da célula 5 para permanecerem
  contínuas mesmo com Praça nível 2. Teste cobre o caminho real dos residentes,
  além das células lógicas e do posicionamento por ponteiro.

## 2026-09-28 — v0.60.0 / P05 progressão e treinamento

- **Decisão:** branch `feat/hero-progression-v060`; checkpoint recuperável
  `checkpoint/progression-before-v060-20260928` em cf8bd6c. Não incluir alterações
  de capturas/documentos/InputManager preexistentes no commit desta tarefa.
- **Decisão:** envelope do save 43→44, necessário para proteger materiais novos
  de binários antigos que não reconhecem seus enums; eles passam a tratar o
  save como futuro/read-only. Estado aditivo `progressionRulesVersion=1`.
  Nível/XP/atributos/classes atuais são preservados, não reequilibrados à força.
  Novas regras só na campanha real, nunca instaladas em snapshots históricos.
  Alternativa descartada: manter 43 e permitir downgrade silencioso dos itens.
- **Decisão:** Espírito básica D e Evolução Intermediária C têm ranks únicos;
  nomes/IDs mantidos em dados. Câmara em cadeia conectada à Síntese. Retirar
  equipes/favorito/equipamento antes da conversão evita consumo acidental e
  perda de itens. Rendimento 1 + floor((estrelas−1)/3), sem roleta oculta.
- **Decisão:** escolhas de classe usam históricos de função/arma e geração
  existente de nomes; três candidatas, efeito no crescimento e no combate.
  Adiamento: três dias da campanha, 45% de substituição por RNG local. Não
  alterar a função atribuída nem recalcular progressão passada ao escolher.
  Alternativa descartada: mudança automática de classe ao trocar equipamento.
- **Decisão:** calibração por incrementos racionais em dados, testada partindo
  do nível 1. Referências são heróis controlados, não uniformização do roster.
  Sete skills em níveis de referência são fixture autorada, não resultado de
  gacha falsamente garantido. Potencial ≥80 + preparo primário dá 5–6; demais
  primários preparados até três. Síntese /2, cap dois por atributo, EXP uma
  por estrela. Não certifica a economia/mortalidade de cem andares.
- **Decisão:** treino de armas/guarda/mobilidade por recursos; físico é exceção
  solo temporizada (120 s) e sem EXP. Pesos quatro materiais, +2 intensidade.
  Vagas incluem timers retirados da seleção. Capacidade cresce até quatro.
- **Decisão:** Campo nv.3 habilita instrutor nv.10+ (+2 prática para novatos)
  e duelo consensual pelas regras existentes; alunos no Campo não são curados
  pelas rotas aceleradas de descanso/condicionamento autônomo. Não mexer na
  cura de retorno fora do Campo. Sem aposta de síntese no novo painel de duelo.
- **Decisão:** nenhuma dependência nova; telas com Layout Groups/safe area e
  ações por botão. Android/iOS [não validado em dispositivo]. Arte protegida
  fica em pedido gráfico separado; não alegar acabamento final de construção.

## 2026-09-29 — v0.61.0 / P06 dungeons e exploração

- **Decisão:** branch `feat/dungeons-v061`, checkpoint
  `checkpoint/dungeons-before-v061-20260929` no commit f3f97b0 (v0.60.0).
  Alterações preexistentes em InputManager, GEMAS e capturas históricas não
  fazem parte desta entrega.
- **Decisão:** envelope 44→45, estado aditivo de dungeons versão 1. Necessário
  para impedir que binários anteriores eliminem a nova Pedra de Advento.
  Instalação da coorte só na campanha real; missões ativas e replays antigos
  conservam suas regras e hashes. Materiais/níveis/moedas não são recalculados.
  O objeto vazio versão 0 serializado pela JsonUtility também é reconhecido
  como legado; estados preenchidos/futuros nunca são sobrescritos por instalação.
- **Decisão:** rotações por UTC, diária 00:00 e semanal segunda-feira 00:00.
  Relógio injetável nos testes; high-water persistido impede retrocesso.
  Stopwatch complementa UTC durante a sessão. Sem servidor, avanço fraudulento
  do relógio não é integralmente impedido: não alegar anticheat offline completo.
- **Decisão:** na coorte nova, morrer em diária/semanal retorna vivo à base.
  É exceção explícita do pedido atual, não resgate da Torre/contratos/especiais.
  Só cargas depositadas são recebidas; undeposited carry permanece perdida.
- **Decisão:** farm abstrato por grupo, sem uma segunda simulação de combate:
  quinze minutos por ciclo, até oito horas acumuladas. Roster fixo reservado,
  ofícios conservados, recusa para o farm; outro grupo pode jogar a Torre.
  Gemas compartilhadas com a diária: teto quatro por dia; semanal vinte por
  semana, repetível para materiais. Alternativa descartada: gemas ilimitadas
  por reabrir a coleta ou trocar o grupo. Valores em JSON versionado.
- **Decisão:** exploração autônoma substitui o acesso à exploração ativa para
  novas entradas da coorte 1; snapshots existentes continuam jogáveis. Uma
  viagem por marco de dez andares, mesmo com retorno vazio. Carteiras por herói
  entram em escrow; saldo não gasto é devolvido. Foco não garante recompensa.
  Trinta minutos máximos iniciais, +3 por informação, teto 120; mínimo cinco.
  Regiões adjacentes se ligam a pé: dez minutos por travessia no modelo abstrato.
- **Decisão:** masmorras internas têm chance de descoberta e conclusão;
  tesouro inclui ouro/gemas/equipamento e uma Pedra de Advento por conclusão.
  Pedra C fixa, persistida e marcada para uso futuro, sem poder ou efeito
  inventado. Não consumível na fabricação/alquimia/avanço nesta versão.
- **Decisão:** recompensas integrais de replays da Torre são preservadas,
  conforme requisito explícito. Isso mantém farm repetível de gemas na Torre;
  a escassez global não pode ser certificada apenas pelo limite das dungeons.
  Registrar o conflito econômico, sem reduzir silenciosamente recompensas.
- **Decisão:** nenhuma dependência nem arte nova. UI por Layout Groups e safe
  area, mouse/toque simulado. Android/iOS [não validado em dispositivo].
- **Decisão:** a coleta da coorte 1 tem layout próprio dentro de 60×44 m;
  não herda o centro/obstáculos de um andar da Torre maior. Portal, spawn e
  depósitos ficam livres de obstáculos por construção determinística. Causa
  medida da falha anterior: centro (34, -17,5), fora do chão cuja metade é 30 m.
  Teste em cena usa NavMesh real e coleta até a vitória; não testa balanceamento.
  Alternativa descartada: apenas relaxar a verificação de navegação.
- **Decisão de teste:** o bot com NavMesh real avança dez ticks por frame,
  sem mudar o tempo do jogo. O cache nativo usa o relógio de frames da Unity;
  rodar 18.000 ticks numa única chamada congela sua expiração e não representa
  gameplay em cena. A condição de vitória/entrega permanece obrigatória, com
  retorno e crédito conferidos por botão real. O HUD recebe o estado terminal
  antes do raycast. Os bots de domínio continuam inteiramente headless.
- **Decisão:** diagnosticado travamento real entre coletores em direções
  opostas, ambos vivos/com energia, a 0,8 m um do outro (14/20 entregas).
  Coorte de coleta 1 ganha desvio lateral local, validado contra NavMesh e
  obstáculos. Não há teleporte: o mesmo limite de velocidade continua aplicado.
  Movimento da Torre/snapshots antigos não é alterado. Alternativa descartada:
  desligar a colisão entre heróis ou aceitar o teste incompleto.

## 29/09/2026 — v0.62.0, feitos e despertares

- **Decisão:** progresso de feitos fica no herói ou na conta conforme o catálogo
  versionado `feats.json`; evento, meta, efeito e intensidade possuem IDs estáveis.
  Uma estrela permite um título equipado; o limite cresce gradualmente até
  quatro. Alternativa descartada: bônus permanente de todos os títulos
  desbloqueados, que escalaria sem escolha tática.
- **Decisão:** feitos novos contam somente eventos ocorridos após a migração.
  Saves antigos conservam moedas, roster, Torre, missão e replays; não se
  inventam contagens retroativas sem histórico por espécie/objetivo.
- **Decisão:** uma missão v0.61.0 já iniciada mantém `featRulesVersion=0` e seu
  checksum histórico. A campanha ganha as regras v1 ao migrar; a próxima
  missão cria snapshot de títulos/habilidades equipado antes da entrada.
  Apresentação não sorteia nem modifica resultados.
- **Decisão:** despertares usam `DeterministicRandom` derivado da seed da missão,
  do herói e do ID da habilidade. Frequência varia por raridade e precondições
  de atributos/arma; progredir em situação extrema pode elevar o nível.
  Alternativa descartada: consumir RNG do gacha/campanha.
- **Decisão:** "Assassino de Dragões" é obtido por derrotar inimigo da raça
  `Draconid`, pois o catálogo atual ainda não tem arquétipo de dragão separado.
  O título bonifica dano somente contra essa raça; quando houver dragões como
  arquétipo próprio, o filtro poderá ganhar subtipo sem alterar o ID do feito.
- **Decisão:** livros de caça e extração melhoram rendimento físico de dungeons;
  Compostura e Resistência à Dor reutilizam os efeitos mentais existentes.
  Sem dependências ou arte de terceiros. Android/iOS [não validado em dispositivo].
- **Decisão:** feitos de conta chamados marcos da Torre contam vitórias da
  Torre, inclusive replays normais, mas não dungeons, contratos diários ou
  repetição do prólogo. Motivo: o progresso deve refletir o tipo de missão
  mostrado no título. Alternativa descartada: qualquer vitória avançar
  “Cartógrafo da Torre”.

## 29/09/2026 — v0.63.0, cobertura visual modular

- **Decisão:** a expansão visual usa o Blender 4.4 local, autorizado pelo dono,
  para produzir malhas e FBX originais. O CLI `game-dev` não está instalado
  neste host; a ausência de pacote canônico fica documentada. Alternativa
  descartada: baixar modelos de terceiros sem licença ou declarar cubos da
  Unity como arte final.
- **Decisão:** `Supports` só aceita uma raça/estado quando os prefabs,
  módulos específicos e cavalo foram importados. As oito raças montadas
  conservam o rig racial e recebem pose sentada; Human usa corpo de cavaleiro
  dedicado. Alternativa descartada: usar um humano recolorido para as outras
  raças, apagando as características raciais.
- **Decisão:** não mudar regras, save nem RNG nesta versão. A cobertura é
  medida em 50 mundos/3.000 invocações com checksum fixo, mais coorte montada
  sintética; esta não mede incidência real em campanha.
- **Decisão:** testes de migração antigos que liam o save pessoal passam a
  usar fixtures seriadas dos esquemas históricos. Motivo: saves atuais já
  possuem identidade de mundo e dungeons, invalidando suposições legadas;
  testes não devem depender de dados privados mutáveis. Alternativa
  descartada: resetar/copiá-lo temporariamente ou ignorar essas falhas.

## 30/09/2026 — retomada v0.63.0 após tela azul do host

- **Decisão:** suspender a repetição contínua dos testes gráficos e retomar
  verificações de domínio isoladas, com dois workers, reserva de RAM e limite
  de memória/tempo por processo. Motivo: o dono relatou tela azul e pediu
  cuidado; evento 1001 confirma bugcheck 0x3B, sem causa identificada.
  Alternativa descartada: relançar toda a carga ou atribuir a falha ao Unity
  sem análise do dump. Não foram instalados depuradores nem alterados drivers.
- **Decisão:** retirar a certificação 76/76 do checklist. A rodada anterior
  não incluía os 21 novos prefabs; a repetição correta ficou incompleta na
  reinicialização. A evidência antiga é preservada como rejeitada. A cobertura
  estrita passou com os prefabs versionados; regras, save e RNG não mudaram.

## 30/09/2026 — v0.64.0, feitos sempre ativos

- **Decisão do dono:** todo feito/título desbloqueado passa a ser uma passiva
  permanente, sem seleção nem limite por estrelas. Implementação em
  `featRulesVersion=2`; formato externo do save continua 46. Alternativa
  descartada: manter slots ou selecionar automaticamente apenas alguns títulos.
- **Decisão:** preservar `equippedTitleIds` como metadado legado, sem controles
  na UI nem uso nas novas missões. Missões iniciadas/replays retêm a versão e
  os modificadores congelados; a próxima missão aplica todos os desbloqueios.
  Motivo: não reescrever resultados históricos ou mudar um combate em andamento.
- **Decisão:** catálogo define ordem canônica e cada ID aplica uma vez. Bônus
  de categorias compatíveis multiplicam sucessivamente com arredondamento
  inteiro; ataque/defesa/foco gerais somam, moral limita em 100 e dano em
  `[1,int.MaxValue]`. Desbloqueios duplicados não duplicam efeitos.
- **Decisão:** nove bônus gerais passam a `permanentValue=1`, conservando
  `value` antigo para as regras v1. O teste de veterano ★2/nv.15 com tudo
  desbloqueado elevava foco de 10 a 18 sem a redução; agora vai a 13.
  Bônus específicos e os 15 despertares não foram reduzidos. É uma calibração
  localizada, não certificação de toda a economia/curva de 100 andares.
- **Decisão:** restaurar snapshots vazios de feitos dos inimigos como ausentes
  ao ler replays. `JsonUtility` transformava o campo nulo em objeto vazio e
  o replay registrava sangramento inexistente na gravação. Motivo: o teste
  novo revelou divergência real; os contadores de heróis são preservados.
- **Decisão:** manter o golden P02 histórico; acrescentar golden explícito
  antigo/permanente para andares 1, 5 e 10. Os hashes novos mudam deliberadamente
  porque os desbloqueios não equipados passam a afetar o combate. Não regenerar
  automaticamente goldens nem sobrescrever evidências anteriores.
- **Decisão:** a condição de montaria é um modificador congelado no snapshot,
  avaliado ao mover conforme `mounted` atual. Capturar/desmontar na missão
  ativa/desativa o bônus sem alterar o valor-base, sem acúmulo nem mudança
  retroativa em v1. O primeiro golden candidato foi conservado; a versão
  final fica em `permanent-feats-golden-final.json`, sem sobrescrever o primeiro.
- **Decisão:** cachear nomes de categorias para não chamar `Enum.ToString`
  em cada modificador/golpe. Não muda resultado nem RNG; contador de alocação
  cobre dano e velocidade após warmup. Não equivale a perfil completo de FPS/GC.
- **Decisão:** validação gráfica isolada da aba, sem multidão ou benchmark,
  e testes sequenciais com watchdog de RAM/tempo após a tela azul. Não atribuir
  causa ao projeto sem análise do dump; não afirmar validação mobile real.

## 01/10/2026 — v0.65.0, refino das cerimônias (P24/P25)

- **Decisão:** preservar `SummonCeremony` e criar uma classe irmã para itens,
  compartilhando `CeremonyFrame`, portal, ritmo, fileira e confirmação. Não
  introduzir união genérica que force reescrever o fluxo já testado de heróis.
- **Decisão:** repetir guarda apenas altar/quantidade da última chamada bem
  sucedida, nunca seed ou resultado. Saldo/capacidade/tutorial revalidados
  antes de confirmar; cancelar não paga e a confirmação só executa uma vez.
  Nada altera taxas, garantia, custos, sorteio ou schema externo 46.
- **Decisão:** usar a cadeia existente `PreviewRenderer` →
  `ProceduralAvatarFactory` → `ModularCharacterFactory`, com cobertura P23;
  não modificar arte/fábricas protegidas. `HeroInstance` não possui estado
  montado de combate; a prévia continua usando o equipamento/aparência real
  desse registro, sem inventar montaria permanente para uma carta.
- **Decisão:** equipamento usa o ícone vetorial real de `EquipmentAppearanceView`
  (modelo 3D não exigido pelo pedido). Não produzir novas armas/artes nem
  afirmar que a cerimônia renderiza um modelo 3D de equipamento.
- **Decisão:** corrigir referência de shader no `Ground` da `GachaDemo`;
  `Standard` não é compatível com a URP ativa, mesmo com `isSupported=true`.
  Material novo serializado reutiliza o shader URP existente. Alternativa
  descartada: mascarar a falha trocando somente a cor de fundo.
- **Decisão:** áudio de heróis já existia no P12. Itens emitem eventos de
  apresentação próprios e reutilizam cues originais sintetizados; não
  falsificam `SummonRevealed` (herói) nem `ItemCrafted` (artesanato).
- **Decisão:** duas raridades por tipo são fixtures visuais, não sorteios
  manipulados. Repetições de altar são testes pagos reais em save isolado.
  Captura de layout mobile no Windows não é aprovação em Android/iOS.
- **Decisão:** skill de diagnóstico visual usada para capturar material,
  shader e pixels; CLI/adaptador `game-dev` indisponíveis. Runner Unity local
  usado sem instalar dependências. Executar só cargas pequenas, sequenciais,
  protegidas por watchdog de RAM/tempo após a tela azul anterior.

## 01/10/2026 — v0.68: inventário de Heróis

- **Decisão:** ordenar primeiro por associação aos cinco partyPresets,
  com seções numeradas/nomeadas e livres no fim. A ordem selecionada
  atua dentro das seções. Alternativa descartada: só acrescentar Equipe N
  ao nome, que mantém a mistura observada. Cabeçalho reaparece no início
  de uma página que continua a mesma seção; não conta como herói paginado.
- **Decisão:** filtro de função usa HeroSquadDuty (sete valores), não o
  arquétipo HeroRole. Acrescentar raça (oito valores) e classe à busca;
  não criar seletor enumerando classes procedurais potencialmente infinitas.
  Novos captions em PT-BR/EN, sem dependência nova.
- **Decisão:** revisão de imagem P23kit1 no cache/arquivo, sem subir schema
  46 nem consumir RNG. Recaptura única sob demanda, preservando PNGs
  antigos e os três IDs do equipamento fotografado onde ainda existem.
  Alternativas descartadas: reutilizar PNG obsoleto só porque tem pixels;
  fotografar novamente a cada troca de equipamento. Bolsa/consumível não
  tinham snapshot; item antigo removido não tem aparência recuperável.
- **Decisão:** usar a mesma cadeia PreviewRenderer/ProceduralAvatarFactory/
  ModularCharacterFactory. Nada foi alterado em arte protegida. Fallback
  genuinamente sem arte continua permitido e marcado como legacy; falha
  em arte declarada suportada deixa retrato pendente, não foto enganosa.
- **Decisão:** não iniciar gráficos, respeitando pedido anterior do dono.
  A tentativa Unity sem gráficos também excedeu 80% de commit; não repetir
  nem relaxar watchdog. Compilação Roslyn isolada e harness leve são provas
  parciais, não equivalentes a PlayMode, suíte integral ou build. Capturas
  e aprovação visual ficam pendentes. CLI/adaptador game-dev ausentes;
  sem instalação, reutilizam-se runners locais existentes.

## 01/10/2026 — v0.69: Preparar por equipe

- **Decisão:** usar `PartyManager.SwitchTeam`/`MemberIds` como única seleção;
  não manter índice de equipe exclusivo da UI. Motivo: evitar preparar uma
  equipe e enviar outra. Especiais continuam com seus grupos adicionais.
- **Decisão:** excluir livres/mortos/IDs inválidos da projeção; vazio é um
  estado explícito com atalho Heróis, nunca um fallback para todo inventário.
  Cinco linhas são reutilizadas, com LayoutGroup/scroll e botões de toque.
- **Decisão:** mostrar a função atribuída `HeroSquadDuty`, não substituir
  por classe/arquétipo. Reusar as sete traduções já existentes no inventário.
- **Decisão:** descanso acionado em Preparar passa a usar `RestActiveTeam`;
  caminho global `Rest` mantém comportamento para os fluxos anteriores.
  Dia da base, eventos sociais globais e opções de classe por tempo ainda
  avançam; recuperação direta/condicionamento só para a equipe. Alternativa
  descartada: botão restrito à equipe que ainda cura todo o inventário.
- **Decisão:** arsenal revalida associação no callback, não apenas ao abrir;
  remoção/troca fecha modal. Atalho de exigência não adiciona herói livre.
- **Decisão:** nenhuma alteração de schema/arte/dependência. EN novo tem
  revisão humana pendente; textos novos seguem tabelas nomeadas existentes.
- **Decisão:** manter gráficos suspensos. Compilador guardado foi parado ao
  atingir 81% de commit; não repetir nem relaxar limite. Harness leve é
  evidência parcial, não PlayMode, migração ou build. Nova ampliação também
  recusada no preflight; deixar pendente, sem encerrar aplicativos do dono.

## 01/10/2026 — v0.70: Itens, ficha e capacidade

- **Decisão:** reutilizar o arsenal de Preparar na ficha, mas com escopo explícito:
  ficha permite integrante de qualquer equipe, Preparar só a equipe ativa.
  Não trocar `activePartyIndex` para equipar um herói de outro grupo. Alternativa
  descartada: seleção de missão mudar silenciosamente ao abrir detalhes.
- **Decisão:** antes/depois executa `EquipmentGachaRules.Equip/Unequip` em cópias
  de herói/equipamentos, inclui estado mental, empunhadura e liberação de escudo.
  Confirmar revalida elegibilidade e resultado; cancelar não modifica save/RNG.
  Alternativa descartada: equipar temporariamente no herói real para calcular.
- **Decisão:** manter filtro categoria/subtipo/ordem existente, apenas separar
  subabas e tornar Subtipo claro e destacado depois da categoria.
- **Decisão:** materiais de construção/treino e ingredientes ranqueados são
  estoques distintos. Mostrar ambos, sem conversão implícita; agregação de pilhas
  é apenas apresentação. Usos refletem as receitas existentes, inclusive
  penalidades e Advento reservado, sem criar receitas/consumir recursos.
- **Diagnóstico:** `GoldCapacity` usa base 500 mais definições. Recompensas da
  campanha/farm/exploração somam ouro sem corte; `TryCollect` só coleta o que
  cabe e mantém resto no depósito. Produção local para quando enche. Não há
  descarte do saldo acima da capacidade nesses caminhos.
- **Decisão:** corrigir a omissão pós-aposentadoria do Armazém. Só ele tinha
  +1.500 ouro/nível; Arsenal/Oficina tinham zero, apesar do aviso recomendá-los.
  Transferir esse benefício no catálogo para ambos, sem produção passiva e sem
  mudar saldo/recompensas/coleta. A Oficina substitui o Arsenal na fusão;
  capacidade de materiais continua +100/+200. Alteração intencional, não
  alegar golden aprovado sem executar. Alternativa descartada: link para
  construção aposentada ou promessa de upgrade que não aumenta capacidade.
- **Decisão:** nenhuma mudança de schema (46), arte protegida ou dependência.
  Textos novos em tabela Items PT-BR/EN; EN marcado para revisão humana.
- **Decisão:** respeitar suspensão gráfica. Uma suíte sem gráficos iniciou após
  queda a 77% e parou a 81% pelo watchdog, sem repetição. Compilação gerenciada
  isolada é alternativa leve, não certifica Unity/player/testes; 0 erros/avisos.
  Corrigido cache de handle do compilador em Windows PowerShell: ExitCode null
  não é sucesso. Logs anteriores foram preservados, não sobrescritos.
- **Decisão:** capturas, suite/golden/migração no Unity e build permanecem
  pendentes; Android/iOS não certificados. Save pessoal e backup preservados.

## 2026-10-01 — v0.71.0: gemas alcançáveis e teto de produção

- **Decisão:** meta de 500 gemas (Avançada) em 7–9 sessões/dias antes da semanal,
  5–7 após o andar 20. Modelo explícito de 40 minutos/dia, três vitórias comuns,
  contrato e dungeon, com reserva de 10/15 gemas por dia. Não é medição humana.
  Aumentar bases de recompensa, não reduzir preço/pity nem alterar taxas.
  Alternativa descartada: avançada barata/garantida diariamente, incompatível
  com gemas raras e sem suporte do playtest. Antes/depois em `Economy/GEMAS.md`.
- **Decisão:** ampliar buckets já existentes para 24/dia e 84/semana UTC,
  compartilhados por farm/conclusão. Três feitos de conta existentes pagam
  15/25/40 gemas somente no novo desbloqueio. Não pagar por herói/cópia, nem
  retroativamente pelos feitos já desbloqueados. Contratos antigos legados
  mantêm regra histórica. Sem mudar schema 46 nem campos persistidos.
- **Decisão:** teto determinístico comum de produção em JSON, por nível,
  profissional presente no ofício/instalação, modo e dificuldade. Materiais e
  aptidão também limitam. Perfeição manual e sufixos +/++ não atravessam teto;
  Forja nv.1 sem artífice + Ultra Inferno perfeito = D. Resultado ainda depende
  de roleta/minijogo e pode falhar. Alternativa descartada: material Z ou
  dificuldade extrema, sozinhos, tornarem uma instalação básica onipotente.
- **Decisão:** aplicar a equipamentos, bolsas, poções, ascensão de rank e
  qualidade de refeições. Cozinha e Reforço não têm manual/minijogo hoje:
  registrar indisponível na matriz; não criar modos fora do escopo. Receitas
  de pedras de identidade fixa mantidas. Não rebaixar nenhum item/poção/bolsa
  já produzido; manutenção/melhoria + continuam possíveis no item antigo.
- **Decisão:** revisar somente o golden econômico P21, pois gemas/qualidade
  futura mudam deliberadamente. Novo arquivo v0.71, sem sobrescrever v0.56.
  Timing/golden P02 e replays históricos continuam sendo verificados.
  Limites de progresso do bot no andar 10 e softlocks históricos não foram
  escondidos nem corrigidos fora do escopo; não alegar campanha 1–100 validada.
- **Decisão:** preservar farm ilimitado dos replays e relógio de campanha do
  contrato. Risco de superar a renda média documentado. Alternativa descartada:
  limitar replays/trocar relógio sem solicitação do dono.
- **Decisão:** diagnóstico de V070: JsonUtility expande MissionRun inline nulo
  em objeto vazio no clone do teste; Equip corretamente o rejeita como missão.
  Normalizar somente a cópia do teste ocioso para a missão original (nula),
  mantendo o guard de gameplay. A regra do jogo não foi afrouxada.
- **Decisão:** corrigir a fixture V068, que abria Heróis antes de inicializar
  os cinco presets como o runtime faz. Round-trip compara progresso/inventário
  e continua exercitando disk/Upgrade, não igualdade de shells nulos inline.
  Revisar asserts antigos de GachaDomainChecks/V0463 somente onde a mudança
  aprovada exige: rank baixo não ganha efeito raro automaticamente no Super
  Sucesso, e andar 1 comum paga dez gemas. Ouro, suprimentos, taxas e pity
  continuam com valores de regressão explícitos.
- **Decisão:** nenhuma dependência nem arte protegida alterada. Textos novos
  em tabela PT-BR/EN com revisão humana pendente. Gráficos/capturas permanecem
  suspensos pelo dono; só processos headless sequenciais, com watchdog de 80%
  commit/4 GB livres/5 GB Unity e dois workers, sem relaxar limites de segurança.
- **Decisão:** trabalhador no farm/exploração é indisponível para o teto de
  produção, mas mantém ofício/designação. Cozinheiro ausente não prepara prato
  no dormitório. Usar IsReserved existente, sem criar estado paralelo.
- **Decisão:** build headless produziu exe com zero erros e dois warnings de
  Ambient/Reflection Probe (um por cena, GfxDevice nulo). Manter o gate estrito
  falhando por warnings. Alternativa descartada: suprimir aviso ou alterar
  iluminação só para afirmar zero avisos. Certificação completa de build/render
  aguarda autorização/margem para execução com dispositivo gráfico.

## 03/10/2026 — v0.72.0 Base viva

- **Decisão:** reusar malhas autorais e shader estocástico/macro P22 nas
  margens do Nexus, com grade de construção/navegação intacta e áreas planas.
  Alternativa descartada: relevo sobre rotas e novo shader/asset protegido.
  Não chamar a técnica de triplanar: o shader atual usa mistura estocástica.
- **Decisão:** perímetro completo por seção, mais corredor no sentido da
  origem e abertura do Portão na parede escolhida. A margem de jardim é
  somente visual, não aumenta área lógica nem muda custo/nível de base.
- **Decisão:** rotinas e áudio P12 existentes são a base; adicionar fila/
  bancos/reações sem RNG/estado de campanha novos. Assentos são paradas junto
  ao banco até revisão de animações pelo dono dos caminhos de arte.
- **Decisão:** Isel observa GameEventBus e oferece ajuda contextual/Códice;
  notificações limitadas/coalescidas. Reusar Settings com retorno/pausa, não
  duplicar preferências/menu. Textos configuráveis em JSON PT-BR/EN.
- **Decisão:** respeitar orientação de não rodar testes gráficos, inclusive
  capturas/P03. Domínio/cena headless com watchdog são permitidos, mas não
  equivalem a aceite visual/FPS. Runners gráficos são opt-in; não reduzir
  reservas de memória após o histórico de tela azul. Dispositivos mobile
  permanecem não validados, não instalar dependências para contornar isso.
- **Decisão:** fila/banco são apresentação, sem bônus econômico/social novo.
  Isel usa nome configurado e textos PT-BR/EN existentes por chaves. A ajuda
  tem texto rolável, viewport seguro e alvos dimensionados por densidade;
  Configurações pausa/restaura o combate sem avançar o relógio lógico.
- **Decisão:** comparação P03 terá tolerância inicial de 5% em draws/SetPass/p95,
  sujeita a três execuções equivalentes, além dos limites P03. Não substituir
  a comparação por contagem de renderers nem afirmar desempenho sem CSV.

## 03/10/2026 — v0.73.0 Fusão e auto-colocação

- **Decisão:** ligação é fronteira compartilhada dos footprints, incluindo
  principal-anexo e anexo-anexo da mesma rede. Cadeias valem; diagonal,
  isolamento ou construção alheia intermediária não valem. A fusão continua
  explícita e exige receita completa + área livre do resultado (3x3 atual).
- **Decisão:** reservar um plano geométrico completo (anexos ausentes e
  footprint da fusão) antes de sugerir/finalizar cada posição automática.
  Reservas são recalculadas, sem campos de save, RNG ou custos adicionais.
  Alternativa descartada: halo fixo que protege lados, mas não garante que
  as peças restantes e a construção final caibam.
- **Decisão:** raízes nível 1 reservam futura expansão ao nível 2, sem burlar
  o requisito de upgrade para construir anexos. Rede mágica/equipamentos
  compartilham o planejador. Customizador manual permanece livre.
- **Decisão:** layouts antigos geometricamente bloqueados não são movidos
  nem impedem toda construção. Protegem-se os planos que ainda são viáveis;
  raízes novas só são auto-colocadas se houver plano completo. Reservas de
  várias raízes têm precedência estável pela ordem persistida das construções.
- **Decisão:** manter suspensão de gráficos determinada pelo dono; capturas
  solicitadas ficam pendentes, com runner opt-in. PlayMode sem GPU testa
  entrypoints e confirmação real, não raycast da textura nem aceite visual.

## 04/10/2026 — v0.74.0 Composição de conteúdo

- **Decisão:** dados originais JSON versionados + composição por fonética,
  grupos/tags e camadas, sem pacote novo. Trilha B de IP continua vigente.
  Alternativa descartada: ampliar listas de milhares de nomes/pares à mão
  ou serviço online/LLM em runtime num jogo offline/IL2CPP.
- **Decisão:** schema do save continua 46; mundo novo usa generatorVersion 2
  e cada payload tem versão explícita. Não regravar nomes, habilidades,
  objetos, relíquias, cartas ou snapshots já persistidos. Heróis históricos
  conservam sua coorte de fusão; novos pulls recebem composição. Defaults
  antigos dos geradores ficam disponíveis, produção opta pela versão nova.
  Simuladores testam coortes v1/v2 separadamente e identificam esse fato.
- **Decisão:** canais DeterministicRandom locais não consomem o RNG da
  campanha/gacha. As rolagens originais continuam sendo realizadas na mesma
  ordem. Novas habilidades têm payload limitado com efeito real; nomes
  diferentes podem compartilhar efeito equivalente, medido separadamente.
- **Decisão:** fontes de fusão consumidas, oposições sempre bloqueiam,
  famílias de arma incompatíveis não se unem; profundidade 3 mantida.
  Alternativa descartada: nome recursivo infinito e bônus sem teto.
- **Decisão:** taxonomias/receitas/categorias mecânicas e histórias autorais
  continuam reconhecíveis. Não multiplicar biomas, materiais, classes ou
  efeitos apenas trocando o rótulo. Papéis nomeados preservam história e
  identidade canônica de banner; duplicates desses papéis são intencionais.
- **Decisão:** publicar teto cartesiano e resultado medido, sem confundir
  os dois. 5.000 saídas por sistema e pares em grupos de 10, budget local
  de 0,5%; stress de um mesmo par e assinatura mecânica também publicados.
  Não chamar a amostra de estudo perceptual nem usar IDs como variedade.
- **Decisão:** manter suspensão de gráficos, watchdog e execução sequencial
  sem GPU; nenhuma arte protegida editada. Pedido de API de perfil racial
  em `Docs/Requests/compositional-profile-v074.md`. Sem certificado de FPS,
  capturas, validação de truncamento ou validação mobile nesta versão.
- **Decisão:** 20 replays pessoais têm checksum gravado divergente já no
  checkpoint v073. Comparar simulações antes/depois e registrar defeito
  preexistente; não apagar/regravar replays para produzir um falso PASS.
  O comparador compila regras do checkpoint numa DLL fora de Assets, só
  para diagnóstico Editor read-only; um adaptador JSON registra os DTOs
  no Unity. Não adiciona reflexão nem DLL externa ao player/IL2CPP.

## 04/10/2026 — v0.75.0 Coerência do pacote invocado

- **Decisão:** arquétipo/família fechados após banner, magia e condição civil;
  técnicas e item dependem desse perfil. O texto final da classe é cunhado
  depois do nível das skills. Alternativa descartada: rerrolar estrelas até
  obter um conjunto plausível ou selecionar classe pelo item aleatório.
- **Decisão:** JSON com IDs estáveis de perfis/papéis, famílias vindas de
  EquipmentTaxonomyRules, validador de cobertura e referências no build.
  Nenhum pacote novo ou taxonomia paralela.
- **Decisão:** reordenar os valores básicos já sorteados sem aumentar a soma;
  civis mantêm seus valores. Preservar chances de skill pronta, quantidade,
  níveis e chances/ranks de item. Banners mantêm história, nome e classe;
  espadachins de assinatura restringem a família a espada.
- **Decisão:** somente novos pulls recebem summonCoherenceVersion 1;
  formato 46 mantido, sem correção retroativa de heróis/equipamentos/carta.
  O gerador histórico e os goldens P02/P21 permanecem congelados, e uma
  amostra pareada independente mede a nova coorte no serviço real do P21.
- **Decisão:** não substituir role por magia para consertar um pacote. Magia
  conserva rolagem/altar; banners mundanos não carregam escola do roll
  anterior. Suporte comum é socorrista, não automaticamente mago do cajado.
- **Decisão:** manter rolagens antigas na ordem e escolher refinamentos em
  DeterministicRandom local. Preserva a sequência de raridades/pity/RNG,
  inclusive nos pulls posteriores e independentemente da cerimônia.
- **Decisão:** manter suspensão dos testes gráficos, watchdog sequencial,
  nenhum arquivo de arte protegido alterado; mobile não validado em aparelho.

## 04/10/2026 — v0.75.1 Pesquisa aberta após alocação

- **Decisão:** manter a instância da pesquisa/botões e atualizar somente
  moedas, estado das abas, recursos e textos após compra/estudo. Uma pesquisa
  não adiciona/remove heróis: não publicar RosterChanged por esta ação.
  Alternativa descartada: esconder/reabrir o overlay após reconstruir o Nexus.
  Callbacks de fechamento explícito/seleção/navegação permanecem intactos.
- **Decisão:** preservar regras/custos/eficiência/RNG/save 46. Reproduzir
  antes de corrigir, verificar OnDisable e identidade do painel por clique,
  não somente activeSelf no fim. Testes usam o save isolado do runner.
- **Decisão:** o pedido atual de captura de três alocações autoriza uma
  exceção delimitada à pesquisa, com preflight/watchdog e execução sequencial.
  Não retoma a suíte gráfica geral, benchmarks ou cargas longas suspensas.
  Se não houver margem de memória, registrar a captura como pendente;
  nunca encerrar programas do dono ou relaxar os limites de proteção.
- **Decisão:** tentar uma compilação Windows com renderer habilitado e
  watchdog, etapa normal de entrega; -GraphicsBuild é explícito no runner.
  O build sem GPU das versões anteriores teve dois avisos de probes por
  GfxDevice nulo. Não suprimir avisos, não mudar shaders ou declarar que
  executar o compilador equivale a testar o executável/hardware-alvo.

## 04/10/2026 — v0.76.0 Agenda offline

- **Decisão:** integrar contrato, dungeon, journal e métricas FTUE existentes.
  Agenda oferece duas metas diárias e duas semanais de atividades existentes,
  não novos mapas nem outra simulação econômica. Alternativa descartada:
  duplicar o sistema de missões/coleta e gastar RNG da campanha no calendário.
- **Decisão:** data UTC com semana na segunda e IDungeonClock injetável.
  Contrato de contas migradas renova por UTC; Descansar já não cria outro
  contrato no mesmo dia. Mudança deliberada de oportunidade econômica, não
  da simulação de combate. Contrato do dia mantém o andar sorteado; missão
  iniciada antes da migração preserva snapshot e não ganha crédito retroativo.
  Saves/fixtures legados sem returnLoop continuam suas regras para replays.
- **Decisão:** sequência exige visita/recolhimento explícito; recompensas
  pequenas e estoque verificado antes de consumir o direito. High-water
  previne rollback de hora, não avanço arbitrário/restauração de backup.
  Sem servidor não prometemos anti-cheat absoluto. Alternativa descartada:
  travar indefinidamente uma conta por suspeita de hora editada.
- **Decisão:** save externo 46 mantido; novo returnLoop versionado em 1 e
  dados JSON no Resources/v1. Recompensas do Códice/eventos únicas por ID.
  Não regravar goldens, alterar raridades, inventar histórico ou resetar moeda.
- **Decisão:** consumir relatórios P21 publicados para orçamento: +100 gemas
  recorrentes/28 visitas no máximo, incremento abaixo de 10%, 7–8 dias para
  primeira avançada no modelo de 40 minutos. Não é tempo humano medido.
  Evento +5 e cinco marcos +10 são únicos, excluídos da renda recorrente.
- **Decisão:** telemetria local desligada por padrão, consentimento unido ao
  FTUE; 2.000 linhas, sem nomes/IDs e sem rede. Exportar é explícito e cria
  arquivo novo. Revogar apaga o ledger, não as exportações do dono. Não
  backfill nem inferir consentimento de métricas que existiam no save antigo.
- **Decisão:** capturas solicitadas autorizam exceção limitada à Agenda/
  Códice/metas, com watchdog sequencial, sem reabrir suíte gráfica geral ou
  testes térmicos. Proporções mobile em Windows não certificam aparelhos.
  Build Windows com renderer será tentado sem suprimir avisos. Nenhum pacote
  novo, nenhuma alteração de arte sob propriedade do agente de gráficos.

## 04/10/2026 — v0.77.0 prólogo no fluxo padrão (P36)

- **Decisão:** batalha após a abertura e antes da primeira cerimônia. Usa o
  sobrevivente inicial e o encontro já existente, com transição narrativa e
  entrada direta. Alternativa descartada: depois da equipe, porque o encontro
  original é solo e limparia a composição que o jogador acabou de montar.
- **Decisão:** conservar enum/etapas do FTUE e formato externo 46; revisão
  aditiva de prólogo apenas na inicialização de contas novas. Saves anteriores
  continuam na etapa em que estavam e snapshots legados não são recalculados.
  Fixture v054 congelado explicitamente sem prólogo; bot de conta nova roda
  encontro real. Nenhum golden histórico deve ser regravado.
- **Decisão:** não duplicar as 500 gemas do tutorial legado. O FTUE moderno
  continua com duas chamadas comuns/4 gemas de apoio já definidas em dados;
  experiência/consequências da batalha existente são reais. Este pedido é
  integração de entrada, não rebalanceamento de renda. Contas legadas mantêm
  sua recompensa e suas regras originais.
- **Decisão:** pular tutorial pula também prólogo pendente, sem resultado,
  recompensa ou ressurreição. Retomar dicas não desfaz esse salto; rever é
  ação consciente no arquivo da Torre. Derrota encerrada libera a invocação
  seguinte sem tornar morte reversível. Não confundir prólogo com andar 1.
- **Decisão:** manter arquivo da Torre, com estado explícito, bloqueado durante
  FTUE e confirmação antes do combate arquivado. Preservar o comportamento
  legado do replay: combate rejogado tem consequências e não repete prêmios;
  a confirmação avisa. Alternativa descartada: outro botão de missão normal.
- **Decisão:** somente capturas delimitadas solicitadas neste prompt, watchdog
  sequencial/RAM e build com renderer; não retomar a suíte gráfica geral.
  Android/iOS [não validado em dispositivo], sem aparelhos/Mac disponíveis.
- **Correção delimitada:** o encontro herdava território aberto do andar 1;
  o NavMesh de apresentação usa cache por Time.unscaledTime, que não acompanha
  ticks acelerados do bot/replay. O novo prólogo usa rua compacta livre, com
  coordenadas no snapshot e sem consulta ao NavMesh da cena. Só isFtuePrologue
  muda; Torre/prólogo legado conservam navegação. Dívida geral fora do escopo.
- **Correção delimitada:** replay novo preserva andar 0. Deserialização restaura
  ausência de feat inimigo vazio e ignora registro inline sem snapshot no novo
  fluxo. Sem isso, JsonUtility inventava um feat vazio/registro interrompido;
  o primeiro capturava sangramento e divergência artificial no checksum.
- **Compatibilidade de replay:** campo aditivo isFtuePrologue=false é retirado
  da representação canônica de checksum dos snapshots anteriores. O valor
  true identifica o fluxo novo. Não atualizar baseline histórico para acomodar
  campo de apresentação/entrada; manter hashes P02 exatamente iguais.

## 04/10/2026 — v0.78.0: currículo coerente do Campo

- **Decisão:** quatro focos reais (Físico, Guarda, Mobilidade, Armas), sem criar
  um foco mental novo. Grupo/solo/instrutor são modalidades e modificadores;
  Pesquisa/Biblioteca continuam atividades especializadas. Alternativa
  descartada: ampliar mecânicas para preencher tipos apenas citados como exemplos.
- **Decisão:** manter vieses de atributos, custo, EXP zero, temporizador físico,
  pesos, chances e restrições por parceiro/nível. Corrigir prática de armas,
  seleção de skill e fusão, inclusive nas coortes antigas; não apagar ganhos
  passados. Save 46 e IDs preservados. Físico solo só prepara atributos, como
  o caminho atual já fazia; impacto de arma precisa de treino da arma.
- **Decisão:** currículo versionado em JSON/Resources, validado antes do build;
  famílias vêm de EquipmentTaxonomyRules. Tag mecânica de skill composta ou
  nome/origens de skill legada, nunca descrição/profissão que menciona uma
  disciplina incidentalmente. Combinação híbrida exige compatibilidade completa.
- **Decisão:** arma emprestada existe só em missão; Campo sem equipamento
  oferece aviso antes de cobrar Armas. Arma na esquerda participa; guardada
  não. Prática/fusão fora de treino conservam regras e goldens anteriores.
- **Validação:** amostra antes da mudança preservada, repetida com as mesmas
  seeds depois; ensaio inicial nv.3 arquivado como preliminar, substituído
  na comparação por nv.10 para comportar dois participantes em ambas as coortes.
- **Segurança:** regressão headless sequencial com watchdog; gráficos gerais
  continuam suspensos. Não há tela nova neste pedido. Build com renderer é
  compilação limitada já usada, não reabertura de benchmarks/soak/capturas.
  Android/iOS [não validado em dispositivo]. Sem dependências ou arte nova.
- **Metadados:** fogo de arma não é elemento mágico. Cobrir as famílias já
  existentes Firearm/Thrown com tags compostas, rótulos e requisitos mecânicos;
  sem isso, a fusão de um treino válido produziria rótulo órfão/efeito fora da
  família. Não altera tags/effects dos snapshots antigos nem cria armas/skills.

## 04/10/2026 — v0.79.0: porte das armas guardadas

- **Segurança:** branch `feat/stored-weapon-portability`, checkpoint
  `checkpoint-pre-v079-stored-weapons` no commit v0.78.0 `d71b006`.
  Alterações preexistentes (incluindo InputManager e capturas antigas) não
  entram no commit. Save pessoal/backup não são utilizados como fixture.
- **Chakram: false → true.** Disco de arremesso compacto; a restrição antiga
  contradizia o slot de reserva e o requisito P241 do documento. A família
  Thrown representa arremessos compactos neste catálogo; futuras entradas
  devem ter canStore=true, com validação antes do build. Azagaia continua na
  família Polearm e respeita seu próprio porte. Não há override de família no
  runtime: o JSON é a fonte da decisão.
- **Grimório: false → true.** Livro transportável na cintura/bolsa. Duas mãos
  para conjurar não tornam o objeto fisicamente grande. Alternativa descartada:
  equiparar canStore a handedness, o que também rejeitaria este livro sem motivo.
- **Demais 55 entradas: sem alteração.** Incluem a sentinela None (não é arma).
  Inventário completo e motivo por entrada em `0.79.0/PORTABILIDADE.csv`.
  Mantidas as versões curtas/compactas existentes de azagaia e zarabatana;
  nomes genéricos não autorizam variantes maiores no mesmo ID. Espadas normais,
  maças/clavas e armas de corrente não foram declaradas variantes compactas;
  guardar toda arma de uma mão ampliaria indevidamente o slot. Não criar novos
  tamanhos, IDs, armas ou restrições de classes neste pedido.
- **Mensagem:** chave PT/EN para erro e orientação, citando exemplos válidos.
  A recusa não consome RNG ou modifica inventário; None continua bloqueado.
  Mensagem é feedback localizado não usado no resultado lógico de uma missão.
- **Teste legado:** v034 exigia o fragmento `grande demais`. Ajustado para o
  template exato de recusa solicitado, sem remover rejeição de lança longa ou
  aceitação de curta. A primeira falha do agregador V0452 fica preservada.
- **Save:** formato 46 mantido. Apenas permissões ampliadas; nenhum item
  rebaixado/apagado. A limpeza existente tira arma grande do slot sem tirá-la
  do inventário. Chakram/Grimório válidos sobrevivem ao reload; equipes,
  replays e contas legadas não são recalculados.
- **Capturas:** autorização limitada ao Chakram equipado no fluxo Preparar,
  com teste isolado, watchdog e dois workers. Sem retomar benchmark gráfico
  global/soak após a tela azul. Android/iOS [não validado em dispositivo].

## 04/10/2026 — v0.80.0: repetir por moeda e recuperar organização em Preparar

- **Segurança:** checkpoint da v0.79.0 (0bf8ed0), branch própria;
  InputManager e relatórios/capturas antigos preexistentes não entram no commit.
  Save schema 46 mantido. Nenhum pacote/caminho artístico protegido alterado.
- **Política de gasto:** substitui a confirmação universal da v0.65.0 por
  confirmação apenas para GEMAS. Ouro repete direto após checar disponibilidade.
  Dois métodos públicos e callbacks das cerimônias compartilham Request;
  equipamentos continuam somente em ouro. Alternativa descartada: criar outro
  altar/moeda para completar um caso hipotético fora do escopo.
- **Causa raiz da regressão de Preparar:** commit 8f4efe5, v0.69.0, mudou
  PartySubtab de Party para Heroes. TabParty já oculto; CycleDuty, MakeLeader e
  ShowLeaderSuggestion ficaram em Party sem acesso no caminho usual. Sugestão
  escrevia em partyMessage, fora da tela de Preparar. Não foi causada pela
  confirmação de repetição, que é outro fluxo; provas em 0.80.0/DIAGNOSTICO.md.
- **Correção:** três controles na Preparação restrita à equipe, reaproveitando
  CycleDuty (sete funções), MakeLeader e LeaderSuggestion. Conselho em modal
  rolável; seleção por ID sobrevive à reordenação. Não restaura preparação de
  heróis livres nem libera alteração durante missão/Fora de Controle.
  Alternativa descartada: reintroduzir a antiga lista misturada de inventário.
- **Capturas:** autorização limitada a repetir/heróis/itens e aos controles
  novos. Runner isolado, watchdog, dois workers; não retoma P03/global/soak.
  Proporções mobile são renderizadas em Windows, [não validado em dispositivo].
- **Falha revelada pelos novos testes:** WeaponAppearance recursava para seu
  próprio representante nas famílias Pistol/Chakram. Um sorteio desses itens
  causava StackOverflowException; a primeira execução V080 preserva a falha no
  HostChecks. Descrições PT/EN com término explícito e guarda para representante
  desconhecido corrigem esse caminho, necessário para repetir invocação.
  Não alteram RNG/rank/status/IDs nem reescrevem saves/replays antigos.
  Alternativa descartada: excluir essas armas ou usar só seeds sem o erro.
- **Correções de visibilidade nos mesmos fluxos:** as capturas mostraram
  Isel/Ajustes sobre “Pular tudo” nos itens, porque NexusCompanionUI verificava
  só a cerimônia de heróis. O estado compartilhado inclui itens/confirmação;
  novos testes clicam no botão real com raycast. Falta de ouro aparece no
  subtítulo do resultado conservado, sem criar confirmação/fechar a cerimônia.

## 05/10/2026 — v0.81.0: ouro sem capacidade de armazenamento/coleta

- **Escolha:** remover capacidade de ouro das regras, dados ativos, benefícios
  de edifícios e interface, não mantê-la como progressão fictícia sem efeito.
  Arsenal/Oficina continuam com capacidade real de materiais. O antigo painel
  de capacidade passa a tratar somente de materiais; o saldo de moeda não é
  mais um botão para esse painel. Alternativa descartada: exibir `/500` ou
  prometer aumento de um limite que já não existe.
- **Caminhos cobertos:** coleta recolhe todo o ouro inteiro do depósito e
  conserva a fração; produção de ouro não usa depósito local limitado.
  ReturnRules deixa de limitar ouro e de bloquear login/Agenda/evento/Códice
  por espaço de ouro. Espaço de materiais e idempotência continuam iguais.
  A lógica anterior de coleta retinha a parte não recolhida no depósito;
  a revisão elimina esse bloqueio em vez de apagar ou converter o estoque.
- **Compatibilidade:** envelope 46, IDs e saldos existentes preservados.
  Os campos de capacidade do catálogo/balanceamento são removidos, sem alterar
  preços, probabilidades, fontes de ouro ou mecânicas de armazém de materiais.
  JSONs antigos com campos extras continuam legíveis; não rebaixar recompensas
  ou recalcular saldos antigos. Retratos, combate e arte protegida não mudam.
- **Limite técnico, não econômico:** o save continua representando moedas
  com int32. Coleta/recompensa que excederia 2.147.483.647 é recusada sem
  consumir depósito/direito, para evitar overflow e saldo negativo. Isso não
  aparece como capacidade de construção. Migrar todas as moedas para int64
  seria outra tarefa; não elevar schema sem necessidade neste pedido.
- **Economia:** baseline P21 v080 preservada; extensão pareada usa os JSONs
  daquele commit (3a646d1), com hipóteses explícitas. Novos direitos pagos
  liberam também as gemas já previstas na Agenda; não são novas taxas/fontes.
  P02/P21 históricos não serão reregravados para ocultar alterações.
- **Segurança do host:** primeira tentativa Unity bloqueada por 8,32 GiB
  livres. Dono autorizou apagar builds 0.27.1–0.43.0, mas a ferramenta recusou
  a exclusão; nenhum build foi apagado pelo agente. Dono liberou espaço e
  retomou com 18,21 GiB. Saves/ZIPs/checkpoints preservados. Capturas limitadas
  a saldo e materiais, sem reativar P03/soak. Mobile [não validado em dispositivo].
- **Aceite parcial:** captura e build desta retomada foram interrompidos a
  81% de memória comprometida pelo guarda (máximo 80%). Entregar fontes,
  testes leves e provas disponíveis; não aumentar limites nem distribuir
  saída parcial do build. O relatório mantém os dois exit 125 explícitos;
  validação Windows/capturas restantes aguardam folga de memória no host.

## 05/10/2026 — v0.82.0: equipamentos e arquivo dos heróis mortos

- **Remoção voluntária:** o botão REMOVER libera mão principal (incluindo o
  alias antigo), mão secundária, arma guardada e armadura. As instâncias já
  estavam no inventário; limpar slots e bônus não cria cópias nem muda rank,
  desgaste ou IDs. Bolsa/consumíveis e vínculo de Arma Pessoal de um vivo são
  preservados. Alternativa descartada: criar novas instâncias ou desequipar
  quando apenas se troca a equipe ativa/normaliza um save.
- **Morte:** manter o P06: sobreviventes trazem espólio para custódia; ele só
  volta à lista de equipamentos disponíveis ao recolher. Aniquilação continua
  causando perda definitiva. O painel do Salão usa exclusivamente a coleta
  pelo Salão; a API histórica de entrega por sobrevivente continua válida,
  mas não é mais usada como atalho para abrir um Salão inexistente.
- **Construção e retenção:** verificar HasHall tanto na navegação quanto na
  API Show do painel. Ocultar o atalho do aviso de morte enquanto não houver
  a construção; informar que os registros estão preservados. Não apagar mortos
  do save, só da projeção da lista Heróis e de seu contador.
- **Legado:** registros LegacyRetained fora de missão transferem os itens
  ainda presos aos slots do morto para o arquivo recuperável. Não reabrir
  registros Lost/Collected, não inventar datas/sobreviventes, não tomar itens
  compartilhados por um vivo. Durante uma missão antiga em curso, a migração
  anterior permanece intacta; a transferência ocorre na próxima atualização
  do save já na base. Envelope 46 permanece; não há campo novo.
- **Segurança:** branch feat/hero-lifecycle-equipment e checkpoint
  checkpoint-pre-v082-hero-lifecycle preservam b2e5b30/v081. Saves e backup
  pessoais somente leitura nas verificações; testes em armazenamento isolado.
  Não editar caminhos do agente de gráficos nem adicionar dependências.
  Testes gráficos continuam suspensos conforme a escolha anterior do dono;
  não elevar o limite de memória para obter capturas/build. Android/iOS
  [não validado em dispositivo]; EN [revisão humana pendente].
- **Fecho da validação:** 50 domínio + 20 PlayMode, 505 principais e P02
  passaram. Guarda interrompeu V048 durante inicialização do Editor a 81% de
  commit (limite 80%). Dono respondeu “Continue com validação parcial”. Não
  repetir Unity/build/capturas em pressão de memória; registrar 20/69 métodos
  passados e os 49 pendentes (um interrompido, 48 não executados). P21/P29
  nesta versão não executado. API de entrega por sobrevivente aparece apenas
  nos testes antigos; nenhuma UI de runtime a utiliza fora do Salão.

## 05/10/2026 — v0.83.0: evitação local do Nexus

- **Escopo:** manter BFS em grade/rotinas e a regra de portas; adicionar somente
  coordenação dos passos. Não substituir pathfinding, usar física global ou ORCA,
  nem levar esse controlador às milhares de unidades de combate.
- **Diagnóstico:** havia bloqueio de próximo passo a 0,62 e teleporte após 1,8 s,
  sem antecipação/precedência. Recorte matemático reproduz o bloqueio/salto;
  não confundir com reprodução/captura da cena antiga inteira.
- **Trânsito:** clearance 0,72, faixa pela direita conservada durante passagem,
  prioridade pela ordem da lista, cortesia limitada e ocupação varrida obrigatória.
  Sem espaço seguro, esperar. Não saltar para outra célula para resolver encontros.
  Alternativa descartada: reservar todo waypoint 2,05, que reduziria excessivamente
  a circulação e impediria passagem lado a lado em ruas abertas.
- **Portas:** reserva exclusiva por edifício; morador oculto espera antes de
  reaparecer se houver alguém saindo/entrando. Exceção de footprint só no corredor
  reto já definido. Liberação ao completar entrada/saída, sem consumir RNG.
- **Custo/alcance:** buffers reutilizados, O(N²) limitado à população pequena.
  Manter os limites visuais 12/48 da otimização existente. Flag exclusiva de teste
  `-residentTrafficStress`, somente com save isolado, permite a captura de 48.
  Não mudar silenciosamente a densidade renderizada nem certificar performance
  pela simples contagem de comparações. Microbenchmark detalhado em Perf.
- **Caminho quente:** cache de terreno por revisão da apresentação para evitar
  enumeradores de OccupiesCell e closures de Find a cada passo. Não substituir
  as regras de walkability; teste preparado compara todas as células amostradas
  em quatro rotações e três níveis de seções. Alocações do jogo inteiro pendentes.
- **Preservação:** branch feat/resident-local-avoidance; tag
  checkpoint-pre-v083-resident-avoidance em 1ae9717. Save 46 e todos os sistemas
  de regras/goldens preservados, sem editar arte protegida ou adicionar pacotes.
- **Validação parcial:** dono confirmou “Continuar com validação parcial”.
  Memória comprometida em 75–77%; não lançar Unity/render/build nem elevar
  limites do guarda. Executar somente teste/compilador gerenciados leves; cenas,
  71 métodos de regressão, P03, capturas e build ficam explicitamente pendentes.
  Android/iOS [não validado em dispositivo].

## 2026-10-05 — v0.84.0: farm/livro-caixa e desbloqueios

- **Escopo:** corrigir acúmulo/retorno do farm e mensagens de funções ainda não
  liberadas. Nenhuma mecânica nova, construção, tabela de raridade ou mudança
  de combate. Branch feat/farm-lifecycle-unlocks; checkpoint anterior b60f2f1
  em checkpoint-pre-v084-farm-unlocks. Save 46 e arte protegida preservados.
- **Diagnóstico:** o Update global já existia e não dependia de Dungeons.
  Reproduzido em recorte da fonte: farm escreve no save, CurrencyManager depois
  escreve o cache antigo por cima. Escolha: save é o livro-caixa; sincronizar
  antes de gastar/receber e refrescar UI após liquidar. Alternativa descartada:
  ticar apenas na aba Dungeons ou usar o saldo do rótulo como autoridade.
- **Lifecycle:** reconciliação imediata no startup e nas duas direções de
  pausa/foco. App fechado/suspenso não executa Update; nextTicks persistido
  permite liquidar na volta. Não criar um save novo apenas por abrir o menu.
  Janela/intervalo/high-water/gemas existentes preservados; não rebalancear
  endpoints inclusivos. Nada de recuperar saldo antigo sem um registro confiável.
- **EXP:** 1 EXP por herói/ciclo, no fluxo CampaignRules.AddExperience; valor
  em dungeons.json, além da coleta. Requisito explícito do pedido, não um novo
  tipo de treino. Sem EXP retroativa; validar equipe inteira antes da entrega.
- **Padrão único:** controles auditados mostram “BLOQUEADO — condição exata”,
  visível sem hover, aplicado na criação/refresh. Alternativa descartada:
  controles cinza sem explicação ou sumir com o caminho de progressão. Tutorial
  conserva ação de continuar (bloqueio suave), não executa a função bloqueada.
  Memórias conserva a ocultação pré-construção exigida na v082; contextos que
  não se aplicam e ações já concluídas não são novos desbloqueios.
- **Fontes de verdade:** consultar as regras existentes; não reinterpretar
  níveis. Carpintaria sozinha já permite projetos de madeira, logo pode abrir
  fabricação; cada receita ainda consulta CanBegin. Pesquisadores conservam
  exceção à Oficina; avanço/conversão requerem anexo conectado. Nenhum requisito
  de saldo, espaço, proteção de favorito ou missão foi relaxado.
- **Apresentação:** atualizar recursos do Nexus sem notificação de roster/
  rebuild; não reiniciar residentes nem fechar overlays. Marker de bloqueio
  não tem Update/scanner. Fonte PT-BR; novas traduções EN por IA aguardam revisão.
- **Validação parcial:** manter orientação anterior do dono e proteção de
  memória (75–79% comprometida). Executados teste leve/compilação gerenciada;
  Unity, 73 métodos headless, migração real/golden/P21, player, capturas e UI
  visual pendentes. Sem inventar métricas. Android/iOS [não validado em dispositivo].

## 05/10/2026 — v0.85.0 / camada compartilhada de popups

- **Decisão:** UiPopupLayer resolve a prioridade na abertura sobre os Canvas
  ativos do mesmo rootCanvas da UI, respeitando sorting layer. Detalhes comuns
  e de invocação usam o mesmo caminho. Não escrever sortingOrder fixo após
  criar um modal; fechados não deixam high-water. Limite 32767 não é truncado
  silenciosamente: configuração que já ocupa o máximo precisa reservar espaço.
- **Motivo:** SetAsLastSibling não vence overrideSorting; fichas 200/350 e
  Configurações 500 competiam com gestores 900–940. Equipamento normal nem
  tinha Canvas próprio. Não era um problema de shader/magenta.
- **Fundo/input:** Image bloqueador como filho do Canvas dedicado, mantendo
  cor/material/sprite/contorno. Desativar Graphic antigo, sem apagar a referência
  da cena. Preservar parent/âncoras evita descolar confirmações/safe area.
- **Alternativa descartada:** colocar tudo em 32767, repetir patches de último
  irmão, ou varrer hierarquia todo frame. Não reordenar Canvas de mundo/VFX.
- **Escopo:** apresentação somente. Sem preços, mecânicas, tradução nova,
  formato de save, dependência, arte protegida ou alteração do RNG.
- **Validação:** teste leve passou; compilação runtime passou. Erro de enum
  no teste Editor corrigido, mas nova tentativa bloqueada antes de iniciar por
  memória; host depois a 85% comprometido. Manter orientação anterior de
  validação parcial. Capturas/Unity/build não executados, não declarar concluídos.

## 05/10/2026 — v0.86.1 / Canvas ausente no popup

- **Causa raiz reproduzida:** V085DomainChecks.RunBatch na fonte anterior
  interrompeu em UiPopupLayer.Configure:37 com MissingComponentException.
  GetComponent<Canvas> retornou um wrapper nativo ausente (fake null); `??`
  verifica null gerenciado, não a igualdade de UnityEngine.Object, e portanto
  não executou AddComponent. Não era ordem dos Canvas nem shader.
- **Decisão:** usar `component == null` explicitamente tanto na obtenção do
  Canvas quanto do UiPopupLayer. Manter a instalação compartilhada/idempotente,
  Canvas/raycaster/fundo próprios e toda a regra de prioridade da v0.85.0.
  Alternativa descartada: adicionar Canvas manualmente apenas a EquipmentDetails,
  que deixaria os demais consumidores da instalação sujeitos ao mesmo erro.
- **Escopo:** hotfix de apresentação, sem alterar regra, save 46, RNG, replays,
  localização, input ou assets protegidos. Branch feat/popup-canvas-null;
  checkpoint-pre-v0861-popup-canvas preserva 7f60e55. InputManager e arquivos
  históricos preexistentes não pertencem a esta correção.
- **Verificação:** testar componentes nativos Unity, ativos/inativos, Canvas
  preexistente, 200 reaberturas e o caminho real de inventário/herói/confirmação/
  invocação. Não substituir prova nativa por mock sem fake null.
- **Fixture de teste:** após remover a exceção, V085DomainChecks revelou
  uma premissa inválida de EditMode: SetActive(false) não chama OnDisable de
  um MonoBehaviour comum nesse modo. Teste EditMode chama o handler explicitamente;
  teste PlayMode novo faz 500 ciclos verificando callback automático e ausência
  de duplicatas. Não mudar a produção para acomodar uma premissa do teste.
- **Metadado:** .meta de V083PlayModeChecks possuía GUID inválido com 33
  caracteres, avisado pelo importador. Removido apenas o dígito excedente;
  busca do GUID antigo em Assets/ProjectSettings não encontrou referências.
  É metadado do teste Editor, não da apresentação protegida.
- **Segurança:** a margem do host voltou (61% comprometida na linha inicial),
  permitindo testes sem GPU com o guarda habitual. Capturas/suíte gráfica
  continuam suspensas conforme a orientação anterior; não certificar visual
  ou dispositivos. Resultado definitivo/limitações em Docs/0.86.1/CHECKLIST.md.
- **Fecho parcial:** hotfix nativo PASS 818, detalhes reais PlayMode PASS 61,
  505 principais e golden P02 aprovados. Suíte 25/78 aprovada antes do guarda;
  fixture EditMode corrigida/novo lifecycle de 500 ciclos aguardam reteste,
  V054 interrompido e build bloqueado no preflight. Save/backup/golden intactos.
  Não relaxar limites por haver um marcador PASS em processo interrompido.

## 05/10/2026 — v0.87.0 / Resumo de retorno

- **Decisão:** recibo passivo por diferença entre o estado imediatamente antes
  e depois do assentamento. Usa os níveis e descriptions das habilidades
  persistidas por HeroDevelopmentRules/P38; não executa desenvolvimento novamente.
  Alternativa descartada: extrair números da mensagem longa ou calcular uma
  segunda tabela de recompensas, o que diverge dos créditos reais.
- **Escopo:** Torre/prólogo/contrato, coleta diária/semanal, exploração ativa e
  retorno delegado/offline. Farm periódico não abre modal. Assistir replay não
  é uma missão liquidada nem concede recompensas, portanto não cria recibo.
- **Persistência:** fila opcional `missionReturnSummaries` no envelope 46.
  Ausência do campo equivale a nenhuma pendência; contas antigas não inventam
  retrospectivamente evolução. Migração aditiva, sem recalcular recursos.
  Carteiras devolvidas da exploração não contam como ouro ganho.
- **UX:** somente heróis com nível/skill/morte. Mortes são informação relevante,
  nunca “sem novidades”. Continuar confirma o recibo e volta ao Nexus; não paga.
  Sem repetir diretamente: missões únicas e chefes exigem o fluxo e gates atuais.
- **Segurança:** capturas solicitadas neste prompt autorizam somente as novas
  telas do resumo, não retomam a suíte gráfica global suspensa. Limites do host
  continuam 4 GiB/80%/5 GiB/dois workers. Nenhum aplicativo do dono será encerrado.
- **Teste:** fixture começou no nível 1 e a EXP real causou múltiplas subidas;
  corrigida para nível 8 (caso de subida simples e caso sem novidades distintos).
  GUIDs dos metadados novos estavam com 34 dígitos e foram reparados para 32
  antes de validar o importador. Falhas preliminares constam nos logs, não PASS.
- **Prioridade de tela:** a inspeção encontrou que WorldDialogueController
  abre cenas automaticamente depois do combate. Enquanto houver recibo pendente,
  adiar essa abertura e os atalhos de diálogo, sem apagar a cena/alterar escolhas;
  ela continua após Continuar. Teste novo mantém cena pendente durante o modal.
  Bots FTUE existentes passam a clicar Continuar explicitamente (inclusive prólogo),
  sem atalhos que ignorem o fluxo real.
- **Versionamento/build:** teste de repositório identificou bundleVersion ainda
  em 0.86.1; alinhado para 0.87.0. Primeiro build parou pelo gate existente de
  economia ausente; runner gera a evidência antes de construir, sem desabilitar gate.
- **Teste legado V074:** a checagem do save pessoal assumia que todos os seus
  heróis eram do gerador 0 e o mundo do gerador 1. Isso deixa de ser verdade
  conforme o dono joga/invoca versões novas. Comparar as versões individuais
  antes/depois de Upgrade, preservando coortes antigas e novas, em vez de impor
  uma origem histórica fixa ao save atual. Teste ainda exige nomes/equipamentos/
  replays preservados; nenhuma alteração no save original.
  A mesma premissa obsoleta apareceu em V075 (summonCoherenceVersion == 0 para
  todos); comparar as versões salvas antes/depois, mantendo verificações de
  classes, atributos, habilidades, itens, recursos, Torre e replays.
- **Portabilidade:** V087 inclui envelope 46 de teste sem o campo novo; leitura
  opcional adicional do save pessoal só se ele existir. CI não exige dados privados.
- **Fixture de camada V085:** SendMessage não entrega OnDisable a um objeto
  inativo em EditMode. Invocar o callback por reflexão apenas nesse teste;
  a rotina automática de PlayMode continua coberta por 500 reaberturas em V0861.
  Não modificar UiPopupLayer para acomodar um ciclo de vida inexistente no Editor.
- **Fixture de mundos V086:** V055 já congela os andares iniciais no FTUE com
  a identidade antiga. Substituir a identidade depois, como fazia o teste,
  preserva corretamente os snapshots antigos — não representa uma conta nova.
  Criar a identidade coerente antes de inicializar o FTUE, na ordem da produção;
  manter o caso separado de migração com snapshots antigos sem reescrita.
  Mensagens de falha passam a registrar seed, andar e versão para diagnóstico.
  A fixture de migração também atribuía activeMission sem missionInProgress;
  Upgrade descartava corretamente essa execução inativa. Gravar ambos os campos,
  como o controlador real, antes de exigir que o snapshot permaneça no carregamento.
  Usar Upgrade antes do snapshot da fixture, como GameSaveService.Save faz antes
  de escrever: o teste de recarga não deve comparar contra um estado nunca salvo
  nem normalizado. Continuar exigindo checksum e definição idênticos após recarga.
- **Bot do Salão V082:** após liquidar a morte de teste, confirmar o novo resumo
  pelo botão real antes de abrir Heróis/Salão, evitando ações por trás do modal.

## 05/10/2026 — v0.88.0 / filtro de família

- **Decisão:** filtro de arma usa WeaponFamily da taxonomia existente (11 + Todos),
  não HeroWeapon (56 + Todos). Seleção é somente estado de UI, não persistido.
  IDs/enums de itens, sorteios e regras de arma guardada não são alterados.
- **Armaduras:** existem 22 variantes, portanto o mesmo problema está presente.
  Usar as 11 ArmorFamily já cadastradas, sem inventar categorias leve/média/pesada
  que confundiriam material/construção com peso. Detalhes mantêm o modelo específico.
  Alternativa descartada: conservar 22 opções individuais ou alterar a taxonomia.
- **Apresentação:** mantém botão de ciclo e ordem da taxonomia; rótulos em tabelas
  PT-BR/EN existentes. Não criar um segundo catálogo nem mudar a UX de categorias.
- **Segurança:** executar apenas capturas novas de Itens, com o watchdog do host.
  Não retomar a suíte gráfica global suspensa. Regressão existente headless,
  P02/P21 e build usam o guarda sem relaxar os limites de memória.

## 06/10/2026 — v0.89.0 / destinos de residentes

- **Diagnóstico:** reserva só da ocupação contínua não evitava disputa de
  endpoints; o desvio lateral aceito zerava blockedTime e perpetuava órbitas.
  Confirmado antes de mudar em controlador real e Nexus com 48 moradores.
  Não se confirmou sobreposição de centros: mínimo 0,72; registrar a limitação.
- **Decisão:** destinos de atividade exclusivos e leases persistentes do próximo
  waypoint. Atualizar/liberar todos os pedidos antigos antes de adquirir os novos;
  manter proprietário existente para evitar inversões de prioridade por quadro.
  Espera ou célula externa livre próxima; porta nunca vira fachada alternativa.
  Alternativa descartada: replanejar tudo por NavMesh/ORCA ou mover por teleporte.
- **Rotação:** 240°/s, zona morta 2°, só ao mover; não confundir isso com conserto
  do orbitamento. Não adicionar cooldown de BFS sem causa: código não recalcula
  caminhos a cada frame. Somente rotina/timeout existente planejavam novamente.
- **Determinismo:** apresentação transitória, nenhuma reserva serializada, save
  46 e RNG/replays intactos. Limite visual 12 normal/48 stress não aumenta.
- **Segurança/aceite:** captura delimitada nova autorizada pelo prompt, não toda
  a suíte gráfica. Guardas intactos. P03 coletado no Editor não certifica player
  nem GTX1060/mobiles. GC global e GPU ausente reportados honestamente.
- **Evidências:** separar arquivos gráficos/headless, pois o primeiro runner
  compartilhava nomes e uma execução sem GPU podia substituir métricas gráficas.
  Reexecutar a captura delimitada com nomes distintos, contagem de ≥20 moradores
  realmente móveis e unicidade dos destinos. Não usar draws zero headless como
  evidência de redução de custo gráfico.
- **Retomada segura:** a suíte parou em V068 por commit de memória do host >80%,
  não por assertion. Retomar somente depois da recuperação do orçamento e sem
  alterar runtime, reutilizando PASS já obtidos; preservar a tentativa interrompida
  e reexecutar V068 e métodos restantes. Nenhum limite foi elevado nem app do dono
  encerrado. Mudanças posteriores ao build são testes, documentação e whitespace
  de metadados novos, sem mudança de GUID ou código de jogo.

## 06/10/2026 — estabilidade v0.90.0, em ordem e com validação parcial

- **Escopo:** navegação → checksums → portas → exploit/softlocks → desempenho;
  nenhuma arte nova nem playtest humano. Branch própria/checkpoint antes do código.
- **Navegação:** escolher grafo geométrico determinístico derivado do snapshot,
  em vez de ligar simulação ao bake/relógio/Time.unscaledTime da cena. Política v1
  somente em missões futuras de produção. Ativos/replays v0 continuam v0; campos
  aditivos, save 46. Default removido da projeção de checksum legada. Grafo fraco,
  sem cursor persistido. Descartada expiração temporal/tamanho de frame como regra.
- **Históricos:** manter hashes gravados. Classificar divergência explicitamente,
  guardar finalStateJson/versão nos novos. Não há estado final original nos antigos
  para provar/restaurar toda trajetória. Descartados apagar, rebaseline automático
  ou mostrar snapshot final como se fosse simulação verificada.
- **Portas:** geometria global com porta única compartilhada e BFS da Praça,
  aplicada antes dos comandos/custos e em fusões. Preservar bloqueios legados
  não relacionados; editar a instalação afetada deve devolver acesso. Avisar,
  não reposicionar saves silenciosamente. Não criar novos interiores.
- **Exploit:** remover mínimos de 30/80 ouro em saída vazia; manter depósitos e
  bônus de vitória. Sem ação/depósito, diária não concede 6 XP nem prática +1.
  Correção deliberada de regra econômica, não mudança retroativa de itens/saldos.
- **Softlock social:** exigência de rival é não lutar NA MESMA EQUIPE. Separar
  resolve consentimento sem matar o rival, mas não remove rivalidade. Textos e
  fixtures v066 atualizados deliberadamente; confiança não pode ultrapassar 100.
- **Campanha vazia:** sem reviver, pagar ou ignorar exigências. Orientar uso de
  saldo/Retorno quando disponível, ou explicar ausência de continuação antes de
  Retorno e novo jogo com confirmação. Histórico/memorial não são destruídos.
  Não afirmar que orientar resolve toda recusa/catalisador ou a barreira do 10.
- **Custo:** scratch BFS, arrays de rotina estáticos, listas de saída/renderers,
  ocupação aritmética, pose dispensada em interiores ocultos. Broad phase conserva
  o teste exato de retângulos rotacionados. Não editar arte protegida para atingir
  budget; medições leves não certificam FPS nem ausência de regressão global.
- **Aceite interrompido:** guard parou Unity acima de 80% de commit. Host depois
  chegou a ~89% sem Unity. Dono escolheu concluir com validação parcial. Nenhum
  limite elevado/programa encerrado. Suíte/build/P21/player ficam pendentes e os
  fontes finais não devem ser considerados release compilado.

## 06/10/2026 — hotfix v0.90.1 / CS0103 no teardown do NavMesh

- **Causa:** a v0.90.0 removeu o cache nativo `paths`, mas deixou uma chamada
  `paths.Clear()` em `TacticalNavMeshRuntime.OnDestroy`. A compilação final
  daquela entrega estava explicitamente pendente e não detectou o resíduo.
- **Decisão:** remover somente a limpeza órfã, conservando a liberação de
  `active` apenas quando o componente destruído é seu proprietário. Alternativa
  descartada: reintroduzir o cache para ocultar o erro, revertendo a separação
  entre NavMesh de apresentação e navegação determinística.
- **Escopo:** hotfix na branch `feat/navmesh-cleanup-v0901`, a partir do commit
  recuperável `d7154ed` / `checkpoint-v0900-partial`. Versão 0.90.1; save 46
  inalterado. Nenhuma mecânica, asset protegido ou dependência alterada.
- **Validação:** compilação completa gerenciada de runtime/Editor; teste nativo
  isolado de teardown preparado, sem bake/render. Guarda de memória mantido;
  resultado e pendências registrados em `Docs/0.90.1/CHECKLIST.md`.
- **Resultado:** teste nativo interrompido durante a importação, antes do
  método, a 81% de commit (exit 125); não repetir carga nem elevar limite.
  Correção validada por compilação gerenciada, não pela suíte/playtest/build.

## 06/10/2026 — REMAKE 01 / coleção de heróis v0.91.0

- **Escopo:** reorganizar apresentação e gestão, não regras. Reusar PartyManager,
  HeroPreviewPanel, HeroDemandText, tema/moldura e pipeline de retrato/modular.
  Branch `feat/hero-roster-remake-v091`; checkpoint anterior em `dccb173`.
- **Consulta:** projeção read-only com desempate por ID e nomes sem acento;
  não chamar DisplayClass/TotalAttribute sobre o herói original quando esses
  helpers migrariam dados. Atributos de consulta usam cópia isolada. Descartado
  índice inventado de poder ou RNG de campanha para gerar UI.
- **Filtros:** opções diretas, combináveis. Função significa função atribuída
  NA EQUIPE; livre não é classificado como tendo uma atribuição ativa. Feridos
  = recuperação/HP incompleto, fatigados = 60+, recusa = flag existente.
- **Histórico:** não oferecer ordem de invocação completa: só últimas 100 são
  registradas. Descartado usar posição no inventário como história confiável.
- **Preferências:** DTO de apresentação schema 1, aditivo no save 46; até 20
  visualizações nomeadas, sem mexer em equipes/proteções/limites reais. Defaults
  explícitos para shells de JsonUtility; restauro não apaga visualizações salvas.
- **Performance:** virtualizar cards/headers, não manter RT/modelo por carta;
  uma prévia selecionada e captura ausente uma por quadro pelo serviço existente.
  Reflow por mudança e tema na criação. Não substituir o cache de retratos
  compartilhado sem medir; ausência de eviction fica como risco explícito.
- **Ações:** ficha/coleção mantêm favorito/remover/função/líder. Sugestão do líder
  no inventário deve abrir o mesmo modal existente: escrever na partyMessage
  oculta não era ação visível. Seletor de equipe passa pelo SwitchTeam atual.
- **UI/idioma:** LayoutGroups dentro das âncoras da página, consulta em drawer
  no toque/tela estreita; strings por 98 chaves PT/EN e pseudo do P18. Emblema
  reutiliza código de classe e frames originais; nenhuma arte externa copiada.
  Pesquisa de princípios em Docs/0.91.0/REFERENCIAS.md.
- **Testes:** adaptar assertions antigas a controles reais da consulta, não
  criar botões invisíveis para fazer suites passarem. V068 gráfico delega ao
  novo runner; domínio antigo preservado. Capturas móveis do Windows nunca
  certificam Android/iOS em dispositivo.
- **Honestidade:** domínio/compilação intermediários passaram; última compilação
  foi interrompida por memória. Últimos ajustes, PlayMode, suite/build/capturas
  pendentes. Dono autorizou parcial, não elevar 80% nem matar seus programas.
- **Save atual:** hashes diferem dos herdados, datas de gravação anteriores ao
  teste isolado. Causa não atribuída. Preservar progresso atual, registrar
  observação separada em PRESERVACAO.md; descartar restauração silenciosa.

## 06/10/2026 — REMAKE 01 / revisão de hierarquia v0.91.1

- **Referência correta:** a página HSR `character-selection` da pesquisa anterior
  era seleção de protagonista, não coleção. Usar `characters-list` para o estudo
  de grades. Registro corrigido em Docs/0.91.1/REFERENCIAS.md; não copiar assets.
- **Espaço:** resumo ~27% (máximo 420 unidades), coleção flexível, sem expansão
  forçada dos dois filhos. Consulta em drawer em toque/viewport pequeno e opção
  de recolher no PC. Novo booleano de apresentação, aditivo em schema 1/save 46,
  incluído em visualizações nomeadas; não resetar preferências anteriores.
- **Densidade:** tabs curtas, busca e menus text-aware, escopo não duplicado como
  etiqueta. Setas de tags só em overflow; paginação explícita no cabeçalho, não
  duas faixas enormes abaixo da coleção. Scrollbar mouse visual de 4 unidades;
  toque mantém hit target e gestos. Alvos recalculados quando escala/input mudam.
- **Cartas:** manter cor/estrelas por raridade, reduzir ornamento e dar contorno
  claro ao selecionado. Medalhões vetoriais originais por família de classe;
  descrição de classe continua em texto. Favorito separado do nome. Retrato PNG
  não alterado: fit-width alinhado ao topo, máscara só na parte excedente inferior.
  Classe/função/equipe são campos distintos. Cartas usam número compacto da equipe,
  seções/resumo preservam o nome personalizado; padrão “Equipe 1” não se repete.
- **Texto:** medir metadados com TextGenerator e reservar altura antes do grid;
  primeira linha cabe quando há a altura mínima legível. Não reduzir a fonte para
  fingir zero corte. Em viewport insuficiente, rolagem permanece necessária.
  ButtonLabelSizer participa do layout, sem Update/timer/scan periódico.
- **Gestão:** ficha/3D junto à identidade; ações de equipe num grupo identificado
  “Gerenciar herói e equipe”. Test helpers abrem o grupo real, não controles
  invisíveis. Troca de filtro não destrói/reinstancia a consulta/modelo selecionado.
- **Arte:** não editar paths do responsável gráfico nem refazer fotos existentes
  durante este remake. Pedido em Docs/Requests/hero-roster-portraits-v0911.md.
  Acabamento de rosto, materiais, pose e traços raciais NÃO declarado resolvido.
- **Segurança:** branch feat/hero-roster-polish-v0911; tag anterior aponta para
  5aa9fcb. Unity foi abortado pelo guard (79%→81%), somente o processo lançado
  pelo runner. Sem retry nativo ou elevação de limites. Checks leves do código
  real não substituem PlayMode, captura, migração via JsonUtility ou build.

## 06/10/2026 — renderer obrigatório / hotfix v0.91.2

- **Causa:** moldura e medalhão novos omitiram RequireComponent(CanvasRenderer).
  PooledHero era criado com RectTransform apenas. uGUI Graphic exige somente
  RectTransform; recuperação preguiçosa usa ReferenceEquals, não detectando
  Unity fake null. RectMask2D chama o renderer ausente. Erro de dependência da
  v0.91.1, não de shader; registrar regressão sem mascarar como polimento visual.
- **Correção:** declarar a dependência nas classes concretas; auditar todas as
  sete subclasses de produção e corrigir também NexusIslandGraphic. Descartado
  adicionar renderer a todos os nós de layout ou fazer reparo/varredura por quadro.
  Não editar PackageCache nem paths artísticos protegidos.
- **Teste:** reprodução Editor-only do componente sem dependência; auditoria
  nativa de sete tipos; PlayMode em cena vazia com cartas reais e 400 reciclagens
  sob máscara. Assertions de renderer também no runner existente da coleção.
- **Limite:** compilação gerenciada/checagens leves aprovadas; native runner
  interrompido antes dos testes a 81% de commit. Não repetir, elevar 80% ou matar
  apps do dono. Suíte completa/build/captura continuam pendentes; save 46 intacto.
- **Sessão antiga:** parar/reiniciar Play Mode para recriar gráficos; a nova
  dependência não é garantia de reparo de instâncias já criadas antes do hotfix.

## 06/10/2026 — REMAKE 02 / inventário v0.92.0

- **Estrutura:** abas Equipamentos/Materiais, coleção prioritária, resumo somente
  após seleção e drawer em toque/viewport estreita. Menus diretos e chips em vez
  de ciclos; estado independente por aba. Descartado duplicar os serviços de
  equipamento, preparo, estoque e fabricação.
- **Fonte da localização:** slots existentes + vínculos pessoais + escrow do
  Salão. ItemInventoryProjection é consulta, não novo armazenamento. Poções
  mantêm uma pilha com todos os portadores e doses realmente livres. Itens
  perdidos/retidos nunca são disponibilizados silenciosamente.
- **Comparação:** EquipmentChangePreview em cópias; alcance é o de preparação
  das regras existentes, não promessa de dano/alcance no terreno. Antes de
  confirmar, revalidar dono/slots, deltas e fingerprints de atual/candidato.
  Descartado equipar temporariamente no save vivo para medir atributos.
- **Continuidade:** detalhes e ações preservam consulta/scroll. Se o selecionado
  deixa legitimamente o filtro, limpa-se seleção, sem saltar a outro item.
  Ação não reordena por si só; o agrupamento/ordem explicitamente escolhido
  continua aplicável quando os dados realmente mudam.
- **Preferências:** novo campo aditivo no save 46, schema de apresentação 1.
  Visualizações nomeadas copiam filtros; nenhuma lógica da campanha os lê.
  Não introduzir favoritos/bloqueio de itens ou aquisição recente sem registro
  existente confiável. Ouro permanece sem teto.
- **Arte:** ícones uGUI originais por família/tipo, CanvasRenderer obrigatório.
  Não tocar paths protegidos. Arte individual/previews 3D solicitados em
  Docs/Requests/items-remake-art-v0920.md, explicitamente pendentes.
- **Usos:** não apresentar projeto configurável como receita fixa. Mostrar
  receitas exatas apenas onde a regra já as define; algumas rotas vão à Base
  com orientação. Somente origens registradas, sem revelar locais futuros.
- **Baseline:** implementação antiga preservada exclusivamente em sessão
  isolada de QA com -items92Baseline; não é opção do jogador nem bypass.
- **Segurança:** dono optou por validação parcial após guard de 80% bloquear
  compilação antes de lançar. Não repetir cargas, matar programas ou elevar
  limite. Checks estáticos não certificam C#, build, render ou desempenho.
- **Dependências/plataformas:** nenhuma dependência adicionada; entrada acessível
  por botões/mouse/teclado/toque pelo sistema existente. Android/iOS permanecem
  [não validado em dispositivo]; proporções no Windows não são certificação.

## 06/10/2026 — v0.92.1 / polimento do inventário

- Decisão: duas faixas permanentes, disponibilidade em seleção direta e ações
  principais fixas. Nome longo nunca aumenta todas as células; resumo mantém
  identidade completa. Alternativa descartada: cartões altos ou fonte menor.
- Decisão: excluir ItemInventoryView do AnimeUiPolish global. Tema local é
  proprietário da apresentação; não acumular mais molduras para destacar tudo.
- Decisão: atlas original gerado por imagem em Resources/UI, fora dos paths
  protegidos; 46 ilustrações por família/material em dois atlas, sem RT/modelo por célula. Importação
  RGBA32 explícita corrige silhueta branca. Arte individual/preview exato ficam
  solicitados ao responsável, sem forçar placeholder como resultado final.
- Decisão: preferência nova e Restaurar padrão usam sem agrupamento; opções
  previamente salvas permanecem. Não mexer na ordem deliberadamente escolhida.
- Decisão: mínimos de faixas, campo de busca e ações atualizados na mudança
  de escala. Não reduzir touch target para mascarar altura calculada erroneamente.
- Decisão: sonda no contador de alocações. Se Unity/Mono retornar zero constante,
  CSV registra -1/indisponível. Não afirmar UI allocation-free sem medição válida.
- Nenhuma dependência, alteração de gameplay ou atualização do formato do save.
  Sem uso dos saves pessoais nos testes. Aprovação visual e aparelhos pendentes.
- Regressão: V072PlayModeChecks ainda procurava SetResidentVisible como static;
  a implementação atual usa cache de renderers por instância. Atualizado somente
  o binding do teste e mantido o cenário/asserts de visibilidade/movimentação.
  Não mudar gameplay para satisfazer uma assinatura antiga do teste.
- Retomada da suíte: -ResumePassedChecks reutiliza resultados bem-sucedidos
  desta sessão para os testes históricos; checks do inventário e golden P02
  são sempre executados novamente. Não apaga tentativas falhadas nem eleva guardas.
- Compatibilidade de testes: V084 abre explicitamente o menu Ações antes de
  verificar os mesmos gates de Forja/Carpintaria/Oficina. Esses atalhos saíram
  da faixa permanente no remake, não foram removidos nem tiveram gates relaxados.
  O runner transmite -residentTrafficStress somente aos cenários isolados
  V083/V089 que exigem 48 residentes; não altera o limite real do jogador.
- GateButton do remake passa a reutilizar FeatureAvailabilityUI.Apply: faltava
  seu FeatureLockMarker, embora legenda e interactable já respeitassem a regra.
  Sem reduzir fonte automaticamente; botão bloqueado recebe altura suficiente
  para a condição. Não alterar os requisitos reais para contornar teste legado.
- V085/V0861: o teste de camada abre o detalhe pelo clique na célula reciclada
  e pela ação Detalhes completos, em vez de procurar a linha antiga. Mantidos
  raycast real, prioridade de Canvas, backdrop, arma/armadura, herói, comparação,
  configurações e cerimônias. Não trocar por chamada direta que contorne o UI.
- V0901: EditMode não dispara OnDestroy do componente runtime que o teste
  adiciona sem ExecuteAlways. Testa-se o hook explicitamente em domínio e a
  destruição real (instância antiga/ativa) no runner V092 PlayMode. Não adicionar
  ExecuteAlways nem alterar navegação/simulação para satisfazer esse fixture.
- V0912: o gráfico propositalmente inválido de reprodução legada gera
  NullReferenceException neste Editor, em vez de MissingComponentException.
  Aceitar ambas somente nesse fixture; os gráficos reais continuam sujeitos
  a CanvasRenderer obrigatório e clipping sem catch/supressão de exceções.
- V091 fixture: identidades versão 0 eram migradas por Party.Initialize, que
  legitimamente repõe squadDuty em identidades anteriores à v009. Migrar a
  amostra antes de atribuir as funções deliberadas do teste. Não alterar a
  migração ou flexibilizar o assert de todas as funções para fazer UI passar.

## 07/10/2026 — v0.92.1 / fechamento de localização e validação

- Decisão: ItemInventoryView controla suas chaves, pseudo-localização e escala
  de fonte. LocalizedCanvas mantém adaptação de paleta, mas não reprocessa texto
  dessa tela. A inspeção revelou escala aplicada duas vezes e setas convertidas
  em texto pseudo; descartado reduzir fontes para mascarar a duplicação.
  Testes verificam seta literal e fonte 150% sem multiplicação repetida.
- Decisão: economia V056 sempre roda novamente ao retomar a validação. O gate
  do build compara o hash das fontes; um resultado anterior a mudanças de UI
  ficou corretamente obsoleto. Não ignorar o gate nem alterar sua assinatura.
  Tentativa anterior do build permanece registrada no relatório.
- Fixture de capturas: mudar diretamente accessibilityFontPercent contornava
  PlayerAccessibility.Changed e deixava o resumo na escala anterior. A amostra
  passa pela API real das Configurações para aumentar/restaurar a fonte; verifica
  nome e ação principal após restaurar. Não alterar runtime para compensar um
  evento omitido pelo teste. Capturas finais regeneradas com esse fluxo.

## 07/10/2026 — v0.93.0 / REMAKE 03 — Invocação

- Branch `feat/summon-remake-v0930`; checkpoint recuperável `13b3b65` /
  `checkpoint-before-summon-remake-v0930`. Preservados arquivos sujos anteriores,
  saves pessoais, imagens históricas e checkpoints. Sem pacotes ou arte protegida.
- Um hub de seleção, alimentado pelas regras existentes, integra as duas
  cerimônias existentes. Descartada terceira implementação de cerimônia ou
  duplicação de lógica de geração na UI. `CeremonyFrame` compartilha estrutura.
- Quantidades exibidas: Comum 1/10, Avançado/Premium 1, Arsenal 1/10. Não oferecer
  x10 de gemas com preço unitário; nenhum custo, taxa ou garantia foi alterado.
  Todos os preços e faixas provêm dos serviços atuais e de BalanceCatalog.
- Garantia heroica excepcional usa o contador compartilhado real de gemas;
  garantia de lote comum não é trasladada ao equipamento. Equipamentos exibem
  o pity B+ e a regra própria do lote. Base e próxima garantida são separados.
- Histórico heroico mantém retenção 100. Equipamentos não têm diário persistente:
  comunicar a lacuna e oferecer inventário, não fabricar histórico por estoque.
  Dia de campanha não é tratado como hora civil de aquisição.
- Preferências: DTO aditivo de apresentação, schema interno 1, save externo 46
  inalterado. Modalidade/altar/ritmo/resumo não consomem DeterministicRandom.
  Sem autoinvocação ao carregar; confirmação obrigatória de gemas permanece.
- Ordem por raridade modifica somente índices de visualização, com desempate
  pela ordem original. Dados persistidos/lista premiada não são reordenados.
- Atlas original de itens compartilhado por família, rotulado como ilustração
  da família. Sem afirmar correspondência exata de forma/desgaste/rank. Carta
  heroica usa retrato persistente; somente um verso 3D ativo por resumo.
- Tema e tradução do hub pertencem a SummonUiScope; excluídos do adaptador
  global para evitar duplicação da fonte/pseudo. Layout mede texto na largura
  final, em vez de reduzir fonte. Registros EN aguardam revisão humana.
- O teste gráfico inicial V065 já falhou antes de alterações: clone chamava
  Pull com compose=false, enquanto UI usa compose=true desde P74. Corrigir
  exclusivamente o fixture, manter o assert de JSON/RNG e produção intactos.
  Fixtures V065/V080 passam a clicar nas ações reais do novo hub.
- Prévia de seleção é portal/insígnia, não promessa de herói premiado. Não se
  acrescentou arte de banner copiada, sorteio de preview ou conteúdo novo.
- Sem Android conectado, emulador, Mac ou conta Apple Developer. Capturas por
  proporção no Windows NÃO certificam aparelho; iOS [não validado em dispositivo].
- Não houve magenta reproduzido nas amostras iniciais; nenhuma troca de cor
  mascarou shader/material ausente. Resultado visual ainda depende do dono.
- Último altar heroico não é substituído ao selecionar o Arsenal. Restaurar
  apresentação padrão sincroniza também a modalidade proprietária; histórico
  conserva o filtro todos/altar ao mudar idioma. Projeções continuam imutáveis.
- O runner gráfico V065 encontrou botão ItemDetails com 44,1 unidades no
  resumo padrão. Corrigida a célula para reservar pelo menos 52,65 unidades
  mesmo no tamanho pequeno; rank/nome/ilustração deslocados sem sobreposição.
  Não reduzir a exigência de 48. V093 passa a verificar ações nas cerimônias
  e nos três tamanhos de resumo de itens. Melhor resultado existe só em lotes,
  não como ação redundante/no-op em resultado individual.
- V093 aguarda um quadro após trocar idioma antes de raycast: o popup é
  reconstruído e o recorte do Canvas precisa completar seu ciclo. Mantida
  a checagem real do botão atingido, sem substituir por onClick direto.
- V091/Polish falhou uma vez no filtro Draconid e passou na execução diagnóstica
  sem mudança de regra/consulta. Causa não comprovada; dump do assert ampliado,
  critério intacto e tentativa falhada preservada. Não alegar correção sem prova.
- Escopo de validação: matriz histórica headless + gráficos V065/V093 + golden,
  economia fresca e Windows. Não afirmar execução de todos os gráficos históricos
  do VisualSlice. Retomada reaproveita checks históricos desta sessão; checks
  novos/golden/economia/build e capturas pertinentes são executados novamente.
- Autorização para remover somente o build v0.89.0 recebida, mas a ferramenta
  bloqueou a operação exata. Nada removido nem contornado por outro mecanismo.
  Seu tamanho é aproximadamente 293 MiB, não os 3 GiB necessários antes.
  Guardas originais mantidos; a folga posterior veio do estado do próprio host.

## 07/10/2026 — v0.94.0: direção da seleção de invocação

- Refinar a composição existente, não criar outra cerimônia. Trocar a silhueta
  genérica e círculos gigantes por ilustração original representativa dos três
  altares de heróis. Arsenal usa quatro ilustrações de famílias já produzidas.
  Mostrar que NÃO representam resultados garantidos/variantes exatas; não
  substituir retratos persistentes ou previews 3D do kit modular.
- Seletores de heróis em uma linha; Arsenal não mostra um seletor redundante
  de um único altar. Informação essencial separada das regras completas em
  "Sobre este altar". Garantia vem do contador oficial com barra normalizada;
  Comum mostra a garantia do lote, não um contador fictício.
- Bloqueio de dormitório fica junto de cada ação: x1 precisa de uma vaga,
  x10 de dez. Botão bloqueado conserva forma, custo e moeda legíveis. O gate
  continua sendo SummonSelectionProjection; nenhuma autorização nova na UI.
- Arte de seleção em Resources/UI/Summon94, fora dos caminhos do agente de
  gráficos. Produção original por imagegen, origem/prompts em ART.md; nenhuma
  referência de jogos incorporada. Atlas compartilhado, sem cópia CPU/mips,
  ASTC 6×6 em Android/iOS. Isso não certifica qualidade/performance em aparelho.
- RosterButtonLabelSizer ganha margem horizontal configurável (padrão 16
  intacto) para medir corretamente botões com símbolo de moeda à esquerda.
- Novos runners reutilizam testes V093 com saída em Docs/0.94.0, preservando
  capturas da versão anterior. Save continua formato 46; custos, taxas,
  geração, combate, RNG e cerimônias lógicas não mudam.

- Primeiro runner gráfico detectou AltarArtDisclosure com 13,88 unidades
  disponíveis contra 18,33 necessárias em 21:9. Causa: altura ancorada a 13%
  do banner, que encolhe conforme a demanda vertical. Mover o aviso para o
  fluxo medido do rodapé; manter aviso/localização/teste de truncamento.
  Alternativa descartada: esconder o aviso ou reduzir seu texto/fonte no teste.
- Retentativa diagnóstica parou a 81% de memória comprometida (limite 80%),
  antes dos novos frames. Usuário escolheu "Continuar com validação parcial".
  Não repetir gráficos/build/cargas grandes nas mesmas condições. Compilar
  a correção com guardas, registrar tentativas e entregar pendências reais.
- Saves pessoais não foram escritos pelos testes: IsValidationSession usa
  store isolado/in-memory. Datas de escrita do save/backup permanecem anteriores
  ao início desta tarefa (10:47:49 / 10:47:08); SHA final registrado. Os hashes
  da v0.93.0 não devem ser usados como baseline de hoje, pois houve sessão do
  dono entre as versões. Não restaurar ou sobrescrever seu progresso atual.

## 07/10/2026 — v0.94.1: pintura inteira na faixa de Invocação

- Causa do zoom: SummonBannerArt.Crop calculava UVs de preenchimento (cover)
  usando a proporção do banner completo. Em faixas largas, descartava o topo
  e a parte inferior da pintura. Não era zoom da câmera ou do modelo 3D.
- Usar a banda COMPLETA do altar selecionado no atlas, não mostrar as três
  pinturas simultaneamente. AspectRatioFitter em FitInParent mantém a razão
  2:1 em um slot separado à direita do texto, acompanhando a largura responsiva.
  Aceitar margens do fundo existente quando as proporções não coincidirem.
  Alternativas descartadas: distorcer a pintura, recortá-la para preencher,
  regenerar a arte ou colocá-la atrás de todo o texto.
- Alteração exclusivamente de apresentação, sem assets novos, regras, RNG,
  custos, chances, conteúdo de save ou dependências externas. API Crop mantida
  por compatibilidade com os testes existentes, agora retorna a banda inteira.
- Dono dispensou a suíte completa nesta etapa. Executados somente checks leves
  do método real e compilação gerenciada. Runtime aprovado; Editor interrompido
  a 81% de memória comprometida (limite 80%). Não repetir a carga nas mesmas
  condições, não encerrar aplicativos do dono e não elevar limites. Teste nativo
  específico está preparado, mas não executado; captura final/build pendentes.

## 07/10/2026 — v0.95.0 / REMAKE 04 de Síntese

- Decisão: um fluxo único de interface (`SynthesisView` + session), com slots
  explícitos, seletor direto e modal irreversível. Remover builder e execução
  legada pelo segundo clique no mesmo botão. Motivo: eliminar confirmação
  ambígua/caminho paralelo. Alternativa descartada: apenas recolorir as pedras.
- Decisão: reutilizar cálculos oficiais sobre clones, não `SynthesisPreview`
  legado. Esse método/Calculate atualiza identidades; simular Synthesize numa
  cópia também revelaria RNG futuro. Alternativas descartadas: alterar as
  chances/fórmulas ou sortear o resultado durante consulta. Extrair apenas a
  expressão oficial de EXP, idêntica ao checkpoint, para leitura compartilhada.
- Decisão: preservar o bloqueio oficial de material na equipe **ativa**, com
  exceção explícita do tutorial, sem ampliá-lo para todos os presets. Essa
  diferença foi confirmada no domínio; não corrigir gameplay dentro do remake.
- Decisão: confirmação captura estado dos participantes/equipes/equipamentos,
  revalida, cancela após uma execução e exige terminar o gesto de abertura.
  Cancelar recebe foco inicial. Mudança de estado invalida autorização antiga.
- Decisão: recibo estruturado único, pendente até reconhecimento, salvo pelo
  host antes da animação. Inclui identidade temporária/foto do material, mas
  nunca o recoloca no inventário. Envelope continua 46, campos aditivos; nenhuma
  seleção de material é persistida nas preferências. Alternativas descartadas:
  histórico novo, animação dona da transação ou reexecução ao retomar.
- Decisão: apresentação breve/pulável com tempo não escalado; UiConfirm e
  SkillAwakened existentes alimentam áudio. Nenhum evento/cue novo foi inventado.
  Respeitar ReduceMotion global e não inserir flashes/shake.
- Decisão: não mudar destino de equipamentos. Itens comuns continuam no
  inventário; vínculos pessoais com consumido podem torná-los indisponíveis.
  Avisar claramente e registrar backlog; não usar regra de morte/Memorial para
  liberar itens sem autorização. Outros agendamentos/ofícios antigos requerem
  auditoria específica, não mudança silenciosa de regra nesta tarefa.
- Decisão: seleção recicla células, usa apenas foto existente; ficha read-only
  em clone e modelo sob demanda. Busca salva preferências após debounce em vez
  de escrever por tecla. Alternativa descartada: preview/modelo em cada candidato.
- Decisão: FEH e captura oficial da Velvet Room foram inspecionados; HSR ficou
  parcial sem captura relevante. Não transformar guia/diagrama em prova de UI.
  Nenhum conteúdo protegido foi importado.
- Decisão: continuar com validação parcial conforme resposta do dono. Memória
  medida em 81–82%, acima do guarda 80%; não iniciar Unity/compiler, matar apps,
  relaxar limites ou repetir carga. Checks estáticos não substituem domínio,
  compilação, save migration nativa, capturas, benchmark, build ou dispositivo.
- Decisão: observar sucesso da gravação pelo próprio GameSaveService (flag,
  sem segundo store/journal). Campanha write-protected bloqueia a confirmação;
  falha ao reconhecer resultado conserva o recibo e avisa. O caso de falha de
  disco real está pendente de teste. Um encerramento antes da primeira gravação
  bem-sucedida não pode ser vendido como operação persistida/recuperável.

## 07/10/2026 — v0.95.1 / refino da Síntese após captura do dono

- Decisão: priorizar os participantes na revisão (pesos 58/42) e o receptor
  no resultado (identidade 38 / mudanças 62). Dar largura mínima/preferida zero
  aos painéis flexíveis para que o texto não comprima as cartas. Alternativa
  descartada: apenas aumentar as fontes/cores da composição antiga.
- Decisão: manter receptor à esquerda e material à direita, com direção de
  transferência original entre eles e papéis/fatos escritos. Moldura por estrelas
  e emblema de classe usam componentes existentes; nenhuma arte protegida foi
  modificada, nenhum retrato foi recapturado para disfarçar o layout.
- Decisão: exibir no resumo apenas deltas de atributo não nulos; comparação
  completa e explicação do crescimento de nível continuam acessíveis. EXP
  residual, chances oficiais, estresse/trauma e perda permanente permanecem
  visíveis. Não ocultar risco no botão de informações secundárias.
- Decisão: a perda fica também no rodapé da revisão/resultado e da confirmação,
  fora da área que rola. Não adicionar confirmação simplificada, remover o atraso
  de abertura, ampliar exceções de equipe ou alterar a transação do v0.95.0.
- Decisão: novo padrão de apresentação tem descrições de skills recolhidas,
  mas sempre acessíveis. Preferências antigas com detailed=true são preservadas;
  não mudar o esquema 46. Reações sociais ficam numa seção recolhível identificada.
- Decisão: contextualizar o cabeçalho global com o nome resolvido do mundo e
  Câmara/Resultado apenas enquanto a tela estiver aberta. Mudanças de idioma
  numa Síntese escondida não devem mudar o cabeçalho de outra tela.
- Decisão: preservar scroll na atualização do mesmo estado; iniciar seleção
  reaberta, operação nova e resultado confirmado no topo. Nunca iniciar uma nova
  operação com material automaticamente escolhido.
- Decisão: reutilizar os testes nativos do v0.95.0 com destino de relatório
  parametrizado, mais V0951. Não sobrescrever capturas/relatórios do v0.95.0
  pelo novo runner. Referências efetivamente inspecionadas no diagnóstico estão
  registradas; HSR continua parcial, sem captura relevante de Síntese.
- Decisão: honrar a autorização de validação parcial. A tentativa inicial de
  compilação atingiu o guarda (exit 125, 1,36 s), sem diagnóstico de C# completo.
  Depois, memória comprometida medida em 81%, acima de 80%. Não repetir carga,
  matar aplicativos ou aumentar limites. Fonte validada não equivale a build
  compilado, gameplay testado nem acabamento visual aprovado.

## 07/10/2026 — REMAKE 05 / HUD da Base v0.96.0

- Decisão: branch `feat/base-hud-remake-v0960` e tag recuperável
  `checkpoint-before-base-hud-v0960` em `1e933a1`. Não incorporar alterações
  preexistentes de arte, capturas históricas ou documentos alheios ao prompt.
- Decisão: um HUD local substitui o chrome global redundante apenas na Base.
  Cinco atalhos no PC, quatro no toque; os outros continuam em Mais. Durante o
  tutorial, os oito alvos registrados ficam acessíveis. Alternativa descartada:
  manter duas barras completas ou esconder funções sem um acesso identificado.
- Decisão: construir contexto por ID de instalação; resumo por padrão e
  detalhes/ações secundárias recolhíveis. Não modificar custos, fusões, anexos,
  portas, regras de demolição, trabalhadores, residentes ou NavMesh.
- Decisão: reutilizar ReturnGoals/ReturnHub, ajuda existente, configurações
  compartilhadas e sessões de atividade atuais. Nenhum novo timer ou histórico
  persistente de notificações. Pesquisa por pontos é descrita como tal.
- Decisão: preferências de HUD são aditivas no save 46, independentes da disposição
  das construções. Ordem inválida é normalizada numa cópia, preservando acesso
  aos oito destinos sem consumir RNG. Não subir o envelope apenas por opções visuais.
- Decisão: projeção do nome usa NexusNamingRules, mas isola a inicialização tardia
  em um objeto temporário quando o nome revelado está ausente. Não chamar a regra
  mutável sobre o save a partir de uma leitura do HUD.
- Decisão: botões de zoom e deslocamento delegam aos handlers atuais de câmera;
  a câmera continua tendo o mesmo limite e persistência. Preferências não mudam
  a lógica de posicionamento. Gestos iniciados na UI são isolados do mundo.
- Decisão: validar 50 heróis com o limite de apresentação preexistente de 48
  pela flag de stress restrita a stores isolados. O limite padrão de 12 não foi
  aumentado nem reduzido; medir o HUD sem atribuir a ele o culling antigo.
- Decisão: calibrar o CanvasScaler do runner para cada resolução de captura,
  pois a atualização do componente não ocorre no mesmo quadro da troca de câmera.
  Preservar as capturas Before e declarar a limitação de comparação da escala
  tipográfica. Não inventar baseline quantitativa de desempenho ou porcentagem
  de redução do HUD anterior.
- Decisão: a memória estava abaixo do limite nesta retomada; cargas passam pelos
  mesmos guardas (80% de commit, reserva 4 GiB, Unity privada 5 GiB). Não encerrar
  programas do dono, elevar limites ou repetir interrupções de segurança.
- Decisão: nenhuma dependência ou asset externo. Referências foram examinadas
  no navegador, com natureza/limitações registradas em Docs/0.96.0/REFERENCIAS.md.
  Android/iOS permanecem [não validado em dispositivo].
- Decisão: preservar os IDs compartilhados `PersistentGuide`/`InGameSettings`
  também no HUD local, com alternância explícita para os controles globais ao
  abrir combate. A regressão V072 revelou que ocultar os globais durante toda
  a página Base também os escondia no replay aberto por cima dessa página.
- Decisão: o runner desta entrega usa a lista histórica registrada no v0.93.0,
  testes dos remakes recentes e FTUE do zero com guardas por processo. Não usar
  o runner antigo sem as mesmas reservas de memória/disco. Uma retomada pode
  reutilizar apenas evidências de domínio aprovadas nesta mesma versão;
  PlayMode/capturas/golden rodam novamente, e o relatório aponta a origem de
  cada evidência reutilizada. Nunca repetir automaticamente uma carga que
  interrompeu por segurança ou tratar um relatório incompleto como suíte aprovada.
- Decisão: corrigir somente a versão de raça do fixture de V091. A suíte antiga
  instalava raças explícitas com `raceVersion=0`; a inicialização oficial da
  equipe as ressorteava e deixava o filtro sem Revenante na amostra. Não mudar
  geração, enfraquecer a asserção de cobertura ou criar uma exceção de produção
  para fazer o teste passar. V076 também segue o novo acesso de agenda pela UI.
- Decisão: corrigir o bloqueio de apresentação legado encontrado em V095,
  necessário para preservar a abertura da instalação pela nova navegação. Um
  recibo inline sem `receiverId` não representa síntese confirmada. Normalizar
  somente esse placeholder e preservar recibos identificados; não executar,
  repetir, desfazer ou recalcular síntese ao carregar. O clone do teste respeita
  a flag oficial de missão, sem mudar a regra de missões. Alternativa descartada:
  ignorar o teste ou apagar todo resultado pendente, inclusive resultados reais.
- Decisão de validação: depois de corrigir apenas fixtures, permitir uma retomada
  explícita com `-ResumeUnchangedSceneEvidence`. Ela recusa reutilização se qualquer
  asset/configuração de runtime tiver data posterior ao início da rodada anterior;
  registra hash de código/dados e a origem das evidências. Sem essa opção, somente
  domínio é reutilizado como antes. HUD, golden, síntese corrigida, gate econômico
  e build sempre executam novamente. Os resultados anteriores não são rebatizados
  como testes novos, e uma interrupção de segurança nunca aciona retry automático.
- Decisão: a revelação de potencial em V0951 é um estado deliberado do fixture,
  marcado depois de migrar a identidade. Preservar o teste separado de informação
  oculta; não expor potencial real ao jogador para satisfazer uma asserção de UI.
- Decisão: o bot V054 de conta nova deve reconhecer também o resumo de retorno
  do prólogo, como já faz nos andares normais. Clicar no botão oficial, verificar
  sua presença e manter o raycast que impede entrada atrás do modal. Alternativa
  descartada: dispensar o resumo ou enfraquecer a checagem de oclusão no runtime.
- Decisão: V054 deve seguir a construção automática oficial até desbloquear
  o customizador, verificando a instalação realmente construída; manter o ramo
  de edição manual quando liberado. V096 cobre o fixture com edição liberada.
  Não conceder pesquisa/desbloqueio antecipado à conta nova para o teste passar.
- Decisão: atualizar V054 para a gestão do herói selecionado, com layout/scroll
  estabilizados antes do raycast, e para o botão `SummonPullOne` do hub atual.
  Não invocar métodos de gameplay diretamente nem reativar controles legados
  invisíveis. A proteção de oclusão permanece no teste.
- Decisão: reconhecer no bot o aviso oficial de morte que pode acompanhar
  uma vitória e abrir o Códice pelo assistente persistente quando `FtueHelp`
  estiver recolhido. Não ressuscitar baixas, apagar memoriais ou desativar
  os avisos de produção para encurtar a validação do onboarding.
- 07/10/2026 — decisão de localização: guardar chaves estáveis nos rótulos
  fixos do HUD e nos atalhos registrados pelo tutorial; atualizar contextos
  apenas no evento de idioma/seleção. Motivo: o teste visual de recorte passou,
  mas a inspeção revelou texto PT-BR persistindo em EN/pseudo. Acrescentar
  asserções semânticas de rótulos, sem depender apenas de clipping. Alternativa
  descartada: incluir o HUD na varredura global periódica de localização/estilo.
  A mudança de runtime invalida a reutilização de evidência de cenas; elas
  executam de novo na rodada final. Tradução integral dos interiores antigos
  permanece fora da certificação deste remake.
- 08/10/2026 — decisão de layout: contexto da construção acompanha a altura
  preferida do conteúdo ativo, limitado a 68% do viewport quando expandido.
  Motivo: a captura compacta revelou grande área vazia após recolher detalhes.
  Recalcular somente ao selecionar, trocar idioma/escala ou expandir ações;
  preservar scroll e handlers. Alternativa descartada: manter um painel de
  altura fixa ocupando a lateral mesmo sem informação para preenchê-lo.
- 08/10/2026 — decisão de isolamento de teste: pausar os updaters de relógio
  de NexusNavigationUI e ReturnHubUI somente no fixture V095 e restaurar em
  finally. A reprodução forçada alterou apenas lastProductionUtcTicks de sete
  instalações durante uma comparação estrita de cancelamento/favorito; não
  executou síntese. Preservar igualdade do save inteiro e handlers de UI.
  Alternativas descartadas: ignorar diferenças no save, reduzir a proteção de
  favorito ou desativar produção no jogo. Evidência completa em Docs/0.96.0/Diagnostics.
- 08/10/2026 — decisão de evidência visual: CaptureAt também respeita Graphics
  antes de criar câmera/RenderTexture. Sete PNGs headless vazios preservados em
  Diagnostics/HeadlessNotVisualEvidence e removidos da galeria. Alternativa
  descartada: publicar PNG de dispositivo nulo como captura ou apagar a falha.
  O teste funcional corrigido passou com 155 checks; a contagem antiga incluía
  verificações indevidas de captura.
- 08/10/2026 — entrega parcial após o guarda de memória interromper FTUE PC
  a 81% de commit (limite 80%). Seguir a autorização anterior do dono para
  validação parcial: não repetir carga gráfica, não elevar limite e não encerrar
  apps. Compilação leve e headless concluídos; build/capturas anteriores não
  são certificação do último ajuste de altura. Suíte final 106/111 cobertos;
  evidências e pendências detalhadas em Docs/0.96.0/VALIDACAO_FINAL.json.

## 08/10/2026 — v0.96.1 / refino do HUD aprovado para implementação

- Decisão: corrigir nitidez pela resolução/aspecto do viewport, dentro de
  tetos por qualidade e plataforma. PC Baixo/Médio/Alto: 1280/1920/2560 de
  aresta máxima e 0,92/2,07/3,69 MP; mobile: 960/1280/1600 e 0,52/0,92/1,44 MP.
  URP mantém renderScale 0,7/0,85/1 já existente. São limites, não certificação
  de FPS. Alternativa descartada: RT sempre 1024×640 ou 4K em qualquer aparelho.
- Decisão: rótulos de apresentação em screen space, selecionado prioritário,
  demais construções opcionais, até 12 e supressão de sobreposição. TextMesh
  antigo permanece como dado de atividade mas sem renderer. Sem mudar destino,
  ocupação ou navegação. Alternativa descartada: inclinar/ampliar todos os
  textos dos moradores e adicionar outro sistema de rotinas.
- Decisão: integrar Histórias a Mais preservando o predicado de acesso da
  fonte oficial; não inventar contadores de histórias não lidas. Câmera reúne
  ações existentes; Ocultar HUD deixa Mostrar HUD evidente. Priorizar mundo,
  evitar duplicação de navegação e preservar IDs do tutorial.
- Decisão: reutilizar a assistente procedural existente numa fotografia única
  de 128×128 em memória, liberar câmera/RT após a captura; não acrescentar
  uma câmera persistente por widget nem importar arte de referência.
- Validação gráfica interrompida a 81% de memória comprometida, antes de
  gerar capturas. Respeitar autorização do dono para validação parcial; não
  repetir gráficos nas mesmas condições. Compilação/testes leves continuam;
  capturas, aceite visual, build e certificação do player seguem separados.
- Decisão: corrigir a altura do LayoutElement da identidade junto à escala
  de fonte, inclusive na inicialização com texto ainda vazio. O teste adicional
  reproduziu necessidade de 39,37 unidades contra 36 disponíveis em PT-BR 150%.
  Reflow por mudança de identidade/níveis ou necessidade de altura, não por
  varredura periódica de estilo. Alternativa descartada: reduzir a fonte ou
  ignorar a falha do teste. Correção compilada; reteste headless também parou
  a 81% de commit e continua pendente, sem nova tentativa de Unity nesta etapa.
- Decisão: medir o método puro de orçamento fora do Editor como alternativa
  leve, sem tratar isso como teste gráfico/IL2CPP. 10.000 chamadas após warmup
  tiveram zero bytes CLR; uso de Mathf.Min sem array params. Alternativa
  descartada: atribuir esse resultado a GC/frame do HUD completo.
- Decisão: manter separado o relatório parcial de quatro métodos do runner
  FullSuite. O campo Scope agora distingue o conjunto HUD/golden da suíte
  histórica. Relatórios antigos e falhas permanecem intactos; não recarimbar
  aprovação de captura/build da v0.96.0 sobre fontes da v0.96.1.

## 08/10/2026 — v0.97.0 / REMAKE 06: Loja de Combate

- Decisão: manter loja como menu. Catálogo oficial confirma 11 livros em
  gemas e oito presentes em ouro; compra ensina/oferece imediatamente.
  CombatShop permanece aposentado no catálogo de construções. Alternativa
  descartada: nova instalação, estoque de livros ou carrinho comercial.
- Decisão: destinatário por ID estável, vivos com/sem equipe; produtos por ID
  oficial, consulta sobre cópia normalizada. CanLearn/HasLearnedAbility e
  identidade não são presumidos puros. Alternativa descartada: usar índice
  de herói, chamar Ensure no save durante filtros ou prever oferta com BuyGift.
- Decisão: uma revisão vinculada ao produto, destinatário, preço, saldo,
  sequências/RNG e estado do herói autoriza uma execução revalidada pelo
  comando oficial. Gemas sempre confirmadas; presentes confirmam consequência
  de recusa paga. Foco inicial em Cancelar e atraso de entrada compartilhado.
  Alternativa descartada: gasto no clique da célula, botão repetível ou
  opção de dispensar confirmação de gemas.
- Decisão: retorno estruturado da aceitação via overload compatível de BuyGift;
  snapshots apenas delimitam o resultado. Recusa válida continua debitando
  ouro. Não interpretar mensagens portuguesas para decidir sucesso.
- Decisão: preferências aditivas por aba no envelope 46; sem confirmação aceita
  nem sacrifício/compra automática persistidos. Produto que sai do filtro é
  desmarcado, sem substituir a seleção. Scroll normalizado é conservado,
  limitado pela extensão nova. Compra usa save oficial antes do resultado;
  após reabrir o app o efeito permanece, mas não há novo histórico/recibo
  permanente de compras nem promessa de reabrir o modal antigo.
- Decisão: não implementar gameplay fora do remake para seis livros sem
  consumidor específico encontrado. Consulta/confirmar avisam a lacuna e o
  backlog registra os efeitos pendentes. Alternativa descartada: apresentar
  a descrição comercial como benefício comprovado.
- Decisão: glifos vetoriais originais por disciplina/tema, criados localmente;
  nenhuma arte externa, pacote, modelo ou caminho protegido editado. Pedido
  opcional de ilustração em Requests/REMAKE06-COMBAT-SHOP-ICONS.md.
- Decisão: reflow por escala/tamanho/toque e métricas reais de texto; conservar
  diálogo de resultado/revisão em resize sem aceitar transação. Render em RT
  aplica explicitamente a escala de produção, pois CanvasScaler.Update não
  roda na mesma chamada de captura. Alternativa descartada: reduzir fontes
  para esconder corte ou usar escala antiga do GameView como prova de layout.
- Decisão: no teste atravessando frames excluir somente combatShopPreferences
  do digest de gameplay (gravação intencional/debounced). Domínio mantém
  igualdade estrita do JSON nas consultas/cancelamento. A auditoria confirmou
  que a primeira divergência gráfica era apresentação, não saldo/RNG/heróis.
- Decisão: preservar relatórios históricos já existentes em backup temporário
  e copiar evidência nova para Docs/0.97.0/LegacyReports antes de restaurá-los.
  Runner FullSuite não reusa aprovação de versão anterior. Guardas não foram
  elevados; baseline inicial interrompido por memória permanece falha. Uma
  nova tentativa só ocorreu com mudança real para ~33–52% de commit.
- Decisão: o recibo não revela nome/nível de aptidão oculta. Ferramentas mantêm
  a seleção oficial da maior aptidão existente; a descrição passa a explicar
  isso sem prometer revelação. Benefício oculto usa mensagem genérica, sem
  confundi-lo com ausência de efeito. Alternativa descartada: filtrar aptidões
  ocultas na regra e assim mudar o gameplay desta compra.
- Decisão: ativar/recolher a consulta antes de medir a grade; a primeira seleção
  não pode manter a largura anterior das células. Confirmação PC tem janela
  menor e scroll, sem espaço vazio excessivo. Mudanças de idioma/fonte mantêm
  o estado revisado, mas nunca aceitam automaticamente a compra.
- Decisão: usar o cabeçalho compartilhado de recursos/ajuda/configurações e
  não duplicar saldo dentro da loja integrada. O catálogo ocupa também o
  espaço da barra de abas legada, com retorno explícito à Base; outros menus
  continuam acessíveis pelo HUD. Alternativa descartada: manter sete abas
  largas mais a barra da loja, sacrificando a altura disponível aos produtos.
- Decisão de entrega: manter explícita a validação parcial. Gráficos e economia
  finais foram interrompidos em81% de commit; não repetir cargas, elevar guardas
  ou encerrar aplicativos do dono. Build bloqueado por fingerprint de economia
  antigo, sem bypass. Alternativa descartada: usar PASS intermediário ou
  compilação C# como se certificasse o executável/fonte final gráfica.
- Decisão de escopo: registrar o corte preexistente de InGameSettings do HUD,
  que interrompeu a suíte histórica no método111/114, sem corrigir arquivos
  de outro remake silenciosamente. FTUE final e certificação integral pendentes.

## 08/10/2026 — Loja de Combate v0.97.1: hierarquia e evidência do refino

- Decisão: substituir a duplicação de cabeçalho pela faixa compacta local,
  incluindo saldo e chamadas aos mesmos serviços de ajuda/configurações.
  Controles globais incorporados pelo mecanismo EmbedInBase já existente,
  restaurados ao sair. Alternativa descartada: sobrepor mais uma barra à loja.
- Decisão: usar base96.settings, rótulo simples existente. living.settings
  inclui ícone Unicode e quebra de linha para outro controle; reutilizá-lo
  literalmente deixava espaço vazio/desalinhamento no botão compacto.
- Decisão: ilustrações vetoriais originais por ID oficial; estojo e ferramentas
  não são a mesma figura mesmo compartilhando o tema. Malha reconstruída
  somente quando dirty. Não importar arte de referência ou editar arte protegida.
  Alternativa descartada: letras/símbolos genéricos como única identificação.
- Decisão: consulta por identidade/efeito/situação/custo; explicação técnica
  recolhível. Recusa com perda de ouro permanece sempre visível. Nenhuma
  fórmula, preço ou validação comercial mudou; botões com custo ainda revisam.
- Decisão: confirmação com um Cancelar, produto/destinatário associados e
  imagens sem esticar. Ficha do herói dentro da consulta modal no toque; não
  permitir clicar na ficha atrás dela. Teste gráfico encontrou a oclusão de
  um clique inválido do bot; fluxo passou a usar o acesso frontal real.
- Decisão: reutilizar a suíte V097 com output da versão atual, sem sobrescrever
  a baseline antiga. Prévia anterior é a captura existente v0.97.0, não uma
  falsa baseline reexecutada. Falhas de teste/reflexão e tentativas ficam nos logs.
- Decisão: opção explícita para continuar somente após falhas funcionais da
  suíte histórica, registrando-as e falhando o resultado global. Segurança e
  compilação continuam terminando a execução. Alternativa descartada: tratar
  uma falha de outro HUD como aprovação ou impedir toda evidência independente.
- Decisão: manter separados aceite visual, testes de compra, build e P03.
  Margem real de memória voltou a permitir testes nativos nesta etapa; os
  limites não foram elevados e nenhum aplicativo do dono foi encerrado.
- Decisão: presentes não oferecem recolher/expandir texto inexistente; o risco
  de recusa já é permanente. Capacidade de habilidades só é apresentada quando
  existe destinatário válido. Não preencher estados vazios com números fictícios.
- Decisão de evidência: a rodada histórica executou113 métodos,112 aprovados.
  Única falha foi InGameSettings do HUD da Base em1366×768/pseudo/fonte150%,
  já registrada na v0.97.0. FTUE novo PC/toque e build foram executados, sem
  declarar a suíte integral aprovada. Após as duas limpezas finais de UI, repetir
  domínio/fluxos/capturas/economia/build; a rodada histórica permanece vinculada
  à fonte anterior a essas limpezas. Alternativa descartada: esconder a falha
  ou atribuir a essa fonte final todos os testes executados antes dela.

## 08/10/2026 — v0.98.0: Preparar e Equipes, fontes oficiais e consulta pura

- Decisão: reintegrar NexusPage.Party como editor próprio, com acesso Mais →
  Equipes e Preparar → Editar equipe. Não tornar a coleção obrigatória e não
  criar um segundo registro de integrantes, líder ou função.
- Decisão: consultar equipes mantém índice somente de apresentação; comando
  explícito ativa o grupo pelo SwitchTeam oficial. Preparar segue a equipe
  ativa e identifica o uso na próxima atividade. Alternativa descartada:
  SwitchTeam para simplesmente obter os dados de outra aba.
- Decisão: líder permanece primeiro ID oficial, MakeLeader é a única alteração
  dessa ordem. SetDuty usa seleção direta das sete opções existentes; classe,
  HeroRole e função atribuída não foram fundidos numa classificação inventada.
- Decisão: não executar ResolveAllTeamControl, Normalize ou UpgradeHero no save
  real durante renderização. Condições por projeção; totais/Ensure em cópias.
  A participação continua revalidada pelos comandos reais da missão, sem
  promessa de "Pronto" absoluto nem rerroll de recusa ao consultar.
- Decisão: remover equipado informa a liberação dos quatro slots e mantém as
  mesmas instâncias de item. Modal explícito, Cancelar com foco inicial,
  token de revisão/frame e revalidação. Sem cópia, recuperação de morto,
  transferência automática, substituição atômica simulada ou falso Desfazer.
- Decisão: descanso permanece comando oficial que avança um dia; revisão
  separada explica sua consequência. Abrir/cancelar não descansa nem cura.
- Decisão: seleção de equipamentos compartilha taxonomia/comparação/regras,
  recicla linhas e usa filtros de família. Confirmação não pode executar no
  quadro de abertura; teste V070 precisa de uma ação posterior explícita.
  IDs SelectEquipment_<id> são mantidos mesmo com células recicladas.
- Decisão: retorno à gestão de dungeons reabre a mesma consulta, preservando
  aba/equipe e opções; PrepareDungeonTeam é uma ativação explícita guardada
  pelo tutorial. Abrir pela Base nunca entra em missão.
- Decisão: preferências TeamPresentationPreferences são campo aditivo no
  formato46, sem incremento desnecessário, slots, equipes ou RNG persistidos
  em outro lugar. Preferências locais normalizadas não modificam um save antigo
  só por abrir. Restaurar visualização não executa comandos de composição.
- Decisão: a baseline desta etapa foi capturada antes da implementação, mas
  somente com elenco vazio. Não usar como benchmark controlado de desempenho
  ou antes/depois de elenco cheio. Runner antigo invalidado após alteração.
- Decisão: arte/tema/retratos existentes e componentes code-native, sem tocar
  propriedade do agente gráfico. Sem modelo/RenderTexture por candidato.
  Textos novos EN ficam explicitamente sujeitos a revisão humana.
- Decisão: aplicação visual na criação/mudança de estado, sem scanner global.
  Continuidade por ID e scroll por herói; ajuste localizado de padding evita
  corte por arredondamento de pixels em pseudo/fonte150%/ultrawide.

## 09/10/2026 — v0.98.0: revisão, pureza e alcance das provas

- Decisão: IsTeamLockedReadOnly compartilha o predicado de liberação do comando
  oficial. IsTeamLocked chama manutenção e limpa recusas atendidas; não serve
  para desenhar disponibilidade. Preservar prioridade de membro ausente e os
  casos de lista nula, sem copiar/reformular as condições de gameplay na UI.
  Alternativa descartada: normalizar a campanha ao abrir ou clonar o save
  inteiro para cada botão renderizado.
- Decisão: validar também caracteres efetivamente gerados no cartão após a
  renderização. O teste de altura com tolerância passou quando a função sumia
  em fonte150%; o cartão ganhou altura, não redução automática da fonte.
- Decisão: limitar localmente a altura do resumo de recusas, com scroll e
  ocultação real. Manter exigências críticas visíveis apesar da preferência.
  Alternativa descartada: modificar a fábrica de ScrollRect de outros remakes.
- Decisão: aplicar SafeAreaInset a um wrapper, não ao cartão de comparação.
  OnEnable do componente redefine âncoras e anulava o enquadramento desktop.
  Separar safe area e composição, preservando a camada e o bloqueio de entrada.
- Decisão: teste de formato anterior remove efetivamente o campo novo do JSON
  e usa o leitor isolado oficial. Comparar todo o progresso em representações
  canônicas; JsonUtility inline null não é prova de perda de campanha.
- Decisão: preservar falhas históricas e declarar escopos por fonte. A rodada
  histórica118 não ficou integralmente verde; HUD_SETTINGS_FONT150 é anterior
  e permanece fora deste remake. Rodadas direcionadas não equivalem a repetir
  todos os métodos históricos na última alteração de apresentação.
- Decisão: backup seletivo dos relatórios de caminhos legados nas rodadas
  direcionadas; FullSuite continua preservando todas as versões. Guardas de
  memória/disco não mudam. Alternativa descartada: duplicar todos os PNGs
  históricos em cada rodada ou sobrescrever evidências anteriores do dono.
- Decisão: métricas de consultas/células no Editor não certificam P03. A API
  de alocação falhou na prova positiva; coluna vazia em vez de declarar GC zero.
  Sem baseline equivalente, não publicar melhoria percentual.

## 09/10/2026 — v0.98.1: hierarquia de Equipes e Preparar

- Decisão: ampliar o retrato existente, não recapturar nem instanciar um modelo
  por cartão. Vagas são pequenas e separadas da composição visual dos vivos;
  nenhuma posição tática ou ordenação persistida nova. Alternativa descartada:
  cinco previews 3D permanentes e vagas do mesmo tamanho que os personagens.
- Decisão: slots de Preparar em 2×2 e condições por indicadores; não mostrar
  lesão zero como alerta. Remoção em grupo visual distinto, com o comando e
  confirmação de desequipamento já existentes.
- Decisão: rodapé único para contexto/avisos/retorno. Recolher resumo opcional
  não remove navegação. Zero exigências tem tom neutro, sem promessa de estar
  pronto. Exigências críticas não podem ser ocultadas pela preferência.
- Decisão: toque usa faixa horizontal de integrantes e botões anterior/próximo,
  não o desktop apenas encolhido; seleção não ativa equipe ou muda save.
- Causa encontrada na inspeção: seletor de equipamentos amostrava largura
  inicial zero antes de terminar o layout e congelava a linha em200 unidades.
  Solução: âncoras horizontais ligadas ao viewport, sem reconstrução periódica.
  Candidatos também tinham dois botões verticais maiores que a altura da linha;
  ações horizontais e altura respeitando o alvo de toque, testadas por bounds.
- Decisão: relatórios V098 acompanham UiVersion para não regravar evidências
  da0.98.0. Verificações de UI alteradas deliberadamente para o contrato de
  rodapé único; comandos, snapshots de save e golden não foram relaxados.
- Segurança: matriz gráfica interrompida aos81% de memória comprometida.
  Guardas80%/RAM4GiB/privado5GiB mantidos. Não repetir a carga gráfica nas
  mesmas condições. Runner ganhou HeadlessOnly com métodos gráficos excluídos
  explicitamente no relatório, sem chamar uma rodada parcial de suíte integral.

## 09/10/2026 — v0.99.0, REMAKE08: apresentação da Torre

- Fonte da verdade: Tower/Campaign/Challenge/Dungeon/Replay/Return existentes.
  Nova UI e projeções, sem novo sistema de missões. Descartado gerar100 andares
  e simular inimigos/recompensas para preencher catálogo ou antecipar segredos.
- Consulta local do andar não escreve selectedTowerFloor. Transição explícita
  para Preparar/Equipes ou entrada confirmada persiste o contexto conhecido;
  consulta de outra equipe não troca a ativa. Predição de recusa nunca rerrola.
- PreEntryIntel/Record/Ensure podem materializar dados; recebem cópia. Recompensa
  selecionada usa descritor do andar com flag special oficial; não o próximo.
- Gravação não é rejogar. Arquivo só lê, não chama UpgradeSave. StartReplay
  recebe cópia do registro; checksum ausente/legado não significa verificado.
  O pedido social de assistir ligado à pedra mantém sua regra própria.
- Archive é irmão do painel da Torre: o rebuild de idioma não pode destruí-lo.
  Layer compartilhada em seletor, confirmação, briefing e ritual. Shield não
  pausa a simulação; apenas bloqueia os comandos/câmera atrás do modal.
- Formação direta extrai o corpo do comando cíclico existente. Mesmos efeitos,
  período de lock, registro de replay e decisão social; nenhum novo bônus.
- Contagem visual usa relógio injetado/high-water em leitura. Descartado usar
  Now/Rotation mutantes no widget ou rodar Tick/Accrue para atualizar a legenda.
- Recibo existente recebe diferenças físicas/mentais/combinações nas operações
  novas. Campos antigos continuam ausentes, sem reconstruir história fictícia.
  Resultado compacto/detalhado é preferência; não modifica liquidar/acknowledge.
- Envelope46 mantido: dados de apresentação opcionais e recibos aditivos.
  Descartado resetar saves ou elevar formato sem necessidade. Teste real em
  disco e replays continua pendente, não aprovado apenas por fonte.
- Não adicionar “repetir atividade” com plano incompleto do recibo, nem atalhos
  de recuperação de morto/equipamento; retorno ao fluxo existente é explícito.
- EN novo é tradução por máquina, revisão humana pendente. Sem pacotes novos
  nem edição nos caminhos de propriedade de gráficos.
- Validação parcial escolhida pelo dono aos82–83% de commit; não lançar Unity,
  elevar guarda80%, fechar programas ou declarar build/capturas/suíte aprovados.

## 2026-10-09 — REMAKE08 / refinamento0.99.1 fora do combate

- Decisão: aplicar a reorganização da Torre, consultas, equipes de entrada,
  rotas fora da arena, atividades, planner, arquivo e recibos. Excluir a tela
  de combate conforme esclarecimento explícito do dono. Alternativa descartada:
  aproveitar a revisão para redesenhar novamente HUD, arena, deploy e ritual.
- Cartões possuem informação própria e layout responsivo; dez células, sem
  geração antecipada dos100 andares. Coleção prioritária; consulta lateral
  recolhível e alternância de consulta/lista em largura reduzida.
- Dossiê: segmentar somente as linhas/separadores já emitidos pela consulta
  oficial numa cópia. Não criar outra fórmula de conhecimento nem interpretar
  esse texto como prova de descoberta. Alternativa descartada: exibir todas as
  propriedades da definição persistida, incluindo segredos ainda desconhecidos.
- Retratos somente LoadCurrent: sem captura em seleção/consulta. Se indisponível,
  inicial do nome identificada como fallback de UI; não recuperar modelo antigo.
- Atividades abrem a página correspondente. Semanal recebe página própria no
  planner existente, sem alterar rotação, custos ou regras de entrada.
- Planner preserva página/equipe/orçamento/scroll na mesma sessão/save. Duração,
  foco, material e orçamento atualizam rótulos; dados estruturais invalidam só
  a página. Alternativa descartada: resetar sempre para diária ou reconstruir
  toda a interface a cada clique. O cache/signaturas ainda exige profiling.
- Arquivo abre diretamente. Seleção por replayId; ausência/exclusão fecha só a
  consulta, não troca silenciosamente o selecionado. Assistir continua leitura
  da gravação; excluir segue regra/confirmação existentes, sem rechecksum.
- Recompensas e mudanças de participantes usam recibos/relatórios oficiais,
  sem recalcular nem creditar. Perdas permanecem visíveis no modo compacto.
- Preferências0.99.0 explícitas preservadas. Ausência/restauração passa a cartões;
  alteração deliberada somente do default visual no testeV099, não dos golden
  masters. Não ampliar formato46 por uma preferência opcional de apresentação.
- Guarda: preflight bloqueado a81% de commit; continuar parcialmente conforme
  escolha humana anterior. Não iniciar compiler/Unity nem certificar capturas,
  suíte, build, métricas ou aparelhos. Sem novos pacotes ou assets de terceiros.

## 2026-10-09 — REMAKE10 / ficha compartilhada 0.101.0

- Decisão: conservar `HeroPreviewPanel.Show/ShowReadOnly/ShowFromSummon`
  como adaptadores e criar a apresentação em partials próprias. Alternativa
  descartada: fichas diferentes para inventário, síntese e resultado, com
  permissões concorrentes. Referências serializadas antigas permanecem
  disponíveis; a hierarquia antiga fica inativa, não é deletada da cena.
- Consultas oficiais recebem um herói delimitado por cópia JSON. Usar
  apenas o fallback numérico necessário; não chamar `UpgradeHero` na
  apresentação, pois pode gerar biografia/revelar dados legados. Alternativa
  descartada: tratar todas as rotinas Ensure/Preview como consultas puras.
- Totais oficiais e referência sem penalidade mental; sem decomposição
  inventada. `Maximum*` não significa teto de crescimento. Bônus condicionais
  continuam no efeito/contexto, não são somados novamente pela UI.
- PC usa identidade compacta, navegação e corpo; toque usa seletor direto
  de seções. Alternativa descartada: sete abas comprimidas horizontalmente
  ou manter uma enorme coluna de botões em celular.
- Retrato somente `LoadCurrent`, com ausência explícita. Modelo atual3D
  sob demanda, uma câmera/RT, liberado ao fechar. Não recapturar por abrir,
  equipar, mudar seção ou preferências. Sem editar arte protegida.
- Feitos/títulos passivos permanentes apresentados pela regra vigente;
  não reintroduzir slots/equipar títulos obsoletos.
- Preferências em PlayerPrefs, chave própria versão1 e chave isolada para
  validação. Formato de campanha46 mantido; preferências não alteram RNG,
  identidade, equipes ou confirmação. Alternativa descartada: subir o
  envelope de save por apresentação.
- Fechar retorna à origem; detalhes fecham primeiro a própria camada.
  Navegação para Equipes/Preparar é explícita e usa o controlador existente;
  não chama SwitchTeam para desenhar outra equipe. Mortos e cópias
  desconectadas permanecem somente leitura, sem novo acesso ao Salão.
- Runner prepara retratos da fixture antes de medir pureza e usa relógio
  oficial de validação para excluir atualizações de serviços ao fundo.
  Não desativar guardas, elevar memória ou alterar relógio da campanha.
- 2026-10-09 — Baseline V101 inicializa `DungeonActivityRules.Now` no relógio
  fixo antes da igualdade integral do save. Snapshots reproduziram somente
  a primeira atualização de `clockHighWaterTicks` pelo runner global, sem
  mudança de heróis/saldo/RNG. Isolar também o inventário ao fundo na fixture,
  mantendo a UI da ficha e suas verificações de camada/retorno. Alternativas
  descartadas: ignorar o campo na comparação ou mudar/parar o serviço do jogo.

## 2026-10-09 — Ficha0.101.1 / composição

- Reunir identidade e comandos numa coluna, com seções horizontais leves no
  PC; toque/área estreita continua com seleção direta. Alternativa descartada:
  conservar três colunas e simplesmente reduzir fontes/bordas.
- Grid responsivo por callbacks de LayoutGroup, sem scanners ou câmeras.
  Saúde/EXP possuem denominadores oficiais; condição mental não recebe
  escalas/limiares artificiais. Ícones de família existentes são reutilizados,
  não apresentados como arte exata de cada variante.
- Preservar chave de preferências e envelope46. Nenhuma migração destrutiva.
- Capturas0.101.0 preservadas como antes; rodadas novas usam0.101.1. Os testes
  continuam verificando ausência de preview automático, mesmo quando uma
  captura específica testa o preview explicitamente aberto.

## 2026-10-10 — Ficha0.101.1 / validação final

- Reutilizar os seis rótulos localizados de estado mental existentes, sem
  chamar regras de síntese nem atualizar a condição do herói. Alternativa
  descartada: duplicar traduções ou mostrar o enum técnico na ficha.
- Favorito direto continua acionando o comando oficial por ID; entradas
  somente leitura permanecem bloqueadas. Consultas não aplicam comandos.
- Preservar o primeiro build candidato em pasta própria; o build final
  Windows0.101.1 teve0 erros/0 avisos. Save pessoal manteve seu SHA256.
- Suíte histórica:134 métodos,122 PASS/12 FAIL, antes do ajuste final dos
  rótulos. Após esse ajuste foram repetidos domínio, headless, gráfico,
  economia, build e compilação C# específicos; não afirmar certificação
  integral nem repetir toda a suíte como condição silenciosa de entrega.
- Baseline visual anterior foi preservado, mas as fixtures de equipamentos
  diferem; a comparação comprova organização, não ganho de performance.

## 2026-10-10 — REMAKE11 / HUD0.102.0

- Manter o controlador oficial e o passo0.05. Alternativa descartada: enviar ordens escrevendo run.order ou alterar a cadência da simulação.
- Oito ordens no PC; quatro atalhos de toque e paleta completa não modal. Bloqueios conservam posição e explicam o motivo ao tocar. Não usar TowerChoicePopup no caminho rápido.
- Consulta longa conserva bloqueio modal existente, sem pausa automática. A mensagem de Mais e as instruções recomendam pausa voluntária; a consulta direta do elenco não é um painel rápido não modal. Registrar essa limitação, sem afirmar que todas as consultas permitem comandar simultaneamente. Opções/câmera/ajuda existentes ficam em Mais.
- Reenvio deliberado da ordem atual permanece válido: não deduplicar por enum, frame ou cooldown. Um Button tem um listener de comando e cada gesto intencional gera uma chamada.
- Preferências de apresentação em PlayerPrefs com chaves independentes PC/toque e namespace de validação; não salvar ordens como preferências.
- Preservar salvamento síncrono. Medição agregada do callback com store isolado não permite atribuir todo o custo ao disco. Não otimizar/adiar save sem estudo específico.
- Preservar fontes dirty anteriores, protegidos de gráficos e save pessoal; branch feat/remake11-combat-hud. Capturas anteriores guardadas antes da alteração.
- Bot FTUE migra de Formation/TowerChoicePopup para Formations/FormationPalette quando o HUD novo existe. Mantém raycast e efeito oficial; não alterar geração para eliminar a falha histórica do andar2.
- Build exige hash fresco de fontes/conteúdo. Renovar V056 pelo runner guardado, sem dispensar o gate ou alterar goldens. Após renovação: build0 erros/0 avisos; consolidação125 PASS/12 FAIL. Não chamar a suíte de aprovada.

## 2026-10-10 — Refinamento REMAKE11 / 0.102.1

- Recolher comandos incompatíveis no encerramento, mas preservar o botão e a liquidação oficial de ReturnToNexus. Alternativa descartada: interpretar lastEvent acumulado como relatório ou creditar recompensas na apresentação.
- Consulta inicial de participante não modal, somente leitura, com escolha explícita de detalhes modais. Nenhuma troca automática de líder, controle ou câmera; nenhuma pausa automática.
- Desenhar pictogramas originais em MaskableGraphic com CanvasRenderer fora dos caminhos protegidos. Manter rótulos, posições estáveis, bloqueios e reenvios deliberados oficiais.
- Relatório usa o recibo estruturado existente, distingue desenvolvimento de condições/perdas e informa “ficha atual”. Não criar snapshot novo de EXP/atributos nem reapresentar componentes de habilidades por análise de texto.
- Preservar retrato persistente e mostrar inicial quando indisponível. Não recapturar para produzir evidência visual; não modificar pipeline gráfico.
- O teste de foco deve operar no estado ativo. Ao término de uma fixture durante a sequência, verificar controles ocultos antes de restaurar explicitamente uma fixture ativa para a consulta/foco. Nenhuma alteração da simulação para impedir vitória.
- Suíte guardada em série com backup de relatórios anteriores. Nenhuma nova carga após interrupção de segurança sob as mesmas condições; não encerrar aplicativos do usuário.
- Backup de evidências passa de Temp para Docs/<versão>/ReportBackups, com conferência de hash antes de executar. O dono confirmou ter apagado o backup antigo para liberar espaço. Alternativa descartada: reconstruir relatórios históricos a partir dos resultados novos e apresentar isso como restauração. Rodada complementar restaura somente o estado disponível após a perda; falta de backup não pode impedir emissão do relatório final com a limitação explícita.

## 2026-10-12 — Armas compartilhadas por família / 0.104.1

- O dono pediu ampliar os seis modelos aos tipos de suas famílias oficiais,
  adaptando escala e empunhadura. Isso substitui a restrição aos seis tipos
  exatos de 0.104.0. Alternativa descartada: obrigar adquirir novamente ou
  alterar tipos/IDs de equipamentos antigos no save.
- Usar EquipmentTaxonomyRules.Family, não o representante visual: firearms
  e thrown não são autorizados só porque possuem representante semelhante.
  Manter as seis entradas nativas e compartilhar seus meshes/PBR/LODs.
- Escala longitudinal por variante, pivô físico conservado e frame de IK
  existente intacto. Nada de editar os arquivos protegidos de gráficos,
  reexportar Blender, aumentar alcance ou alterar animações/regras.
- Modelos próprios de grimório, mangual, maça e variantes ficam para depois;
  registrar representantes provisórios honestamente, sem prometer arte individual.
- Validação reduzida autorizada por orçamento de disco: domínio e PlayMode
  específicos, poucas capturas, sem suíte completa nem novo player build.
  Guardas mantidas; Unity fechado pelo usuário, saves isolados e baseline
  atual de hashes antes dos edits. Evidências novas em Docs/0.104.1.
- Capturas pela integração nativa existente do projeto Unity2022: não há
  adapter game-dev configurado, e a API live Unity CLI exige versão incompatível.
  Não instalar outro pipeline/pacote para esta alteração pequena.

## 2026-10-12 — Iluminação/renderização0.105.0

- Corrigir o URP14 já ativo; não realizar outra migração nem instalar pacotes.
  Subassets de Volume e recursos de postprocess gravados pelo Editor API.
- Rig de luz por câmera com restauração de sol/ambient/globals/shadowDistance.
  Alternativa descartada: deixar Volumes globais ativos de mundos ocultos.
- HDR/MSAA limitado pelo tier, suporte da GPU e orçamento de viewport; somente
  um downscale. Não mudar câmera lógica, navegação, simulação ou passo de replay.
- Preview transparente permanece sem UberPost (alpha1 na versão instalada).
  Não editar shader protegido nem recapturar retratos persistentes.
- Reflexão analítica32² e SSAO High moderado, sem câmera de captura por widget
  ou promessa de GI físico. Materiais nativos ajustados por clone runtime.
- Preservar propriedade gráfica e pacotes canônicos; pedidos autorais em
  Docs/Requests/render-lighting-v105.md. Não chamar arte provisória de final.
- O dono autorizou ultrapassar a reserva10GiB de disco; runner registra limite
  excepcional4GiB. RAM/commit/private-memory não relaxados. Nenhum app do dono fechado.
- Reduzir armazenamento por NTFS lossless em Docs e LZ4HC no novo player.
  Nenhuma exclusão/limpeza de caches, builds, saves, históricos ou ZIPs.
- Suíte com backup de relatórios existentes e falhas funcionais registradas.
  Falha não vira PASS por ser antiga. Fontes/runtime finais devem ser verificadas
  pelos jobs finais antes de certificar build ou preservação.
- Retake interrompido pela guarda de disco4GiB, sem repetir naquela condição.
  Logs antigos comprimidos (+~110MiB); reserva excepcional2GiB para concluir
  somente jobs restantes, dentro da autorização do dono para reduzir a reserva10GiB.
  Memória continua4096MiB livre/80% commit/5120MiB privados. Interrupção preservada.
- Readback HDR→sRGB centralizado para novos retratos e capturas. Não incrementar
  HeroPortraitRevision, recapturar a coleção ou sobrescrever PNGs pessoais.
- Shader anchors em Resources asseguram inclusão no player; criação idempotente
  pelo Editor API. Não confiar apenas em Shader.Find durante testes Editor.

## 12/10/2026 — criaturas Meshy0.106.0

- Quatro ZIPs fornecidos pelo dono, processamento local e admissão dos seis
  pacotes explicitamente autorizados, assim como Unity/GPU em campanha isolada.
  AssetSources/Meshy-v0.106.0 preserva originais; Vendor/MeshyCreaturesV106 é a
  fronteira canônica; derivados nativos em Resources/CreaturesMeshyV106.
- Sem novas espécies/regras: Ogre pela variante oficial; Goblin pela família;
  Werewolf somente PackAlpha dos Wolves, pois é bípede. Lobos comuns mantêm
  quadrúpede. Insetos somente por nome de espécie oficial existente; não há
  subtype ID no domínio. Nomes desconhecidos/vespas conservam fallback.
- Horse nos participantes já montados, inclusive caminho legado, sem aumentar
  velocidade/alcance ou introduzir montarias. Nenhum collider/NavMesh novo.
- Fonte tem rig Bone_### e pose única, NÃO clips. Preservar skeleton/UV, gerar
  LODs com skin e usar poses genéricas provisórias pelo relógio de apresentação
  existente. Clips completos/retarget/revisão autoral são dívida gráfica, não
  benefício mecânico. Não editar propriedade do agente de gráficos.
- Categoria do catálogo `creature` para Horse; `mount` não é categoria suportada.
  Não confundir a classificação do pacote com gameplay. Sem chamada paga.
- Reserva padrão10GiB e guardas de memória mantidas; nenhum app do dono fechado.
  Registrar falhas e arte provisória. Não reaproveitar aprovação0.105.0.
- Refinamento final: a captura revelou arma no antebraço do Ogre. Usar superfície
  ponderada da palma e dedos (Bone_017/Bone_024), não ancestral da cadeia. A fonte
  tem mão aberta, portanto encaixe corrigido não certifica pose de pegada final.
  Subset4/4 e build repetidos; primeiro candidato preservado por mudança de nome
  dentro de Builds. A suíte151 anterior ao ajuste permanece registrada como tal.

## 13/10/2026 — v0.108.0: peças modulares externas

- Exceção de propriedade explicitamente confirmada pelo dono para somente
  ModularCharacterView, ModularCharacterDefinition e CharacterVisualProfile.
  Helpers, protótipos e ferramentas novos ficam fora dos demais caminhos protegidos.
- Sequência respeitada: cabelo rígido → revisão real de capturas/vídeo e checklist
  → attach skinned. Hair 59 domínio/627 PlayMode passou antes de iniciar attach.
- Array hairPrefabs esparso usa índices globais, não índices relativos às novidades.
  0–9 continuam nulos e embutidos; 10 é protótipo explícito. Não ampliar sorteio
  padrão: alternativa descartada por mudar a aparência de heróis/seeds existentes.
- Socket usa Head e espaço bind de Model, reutiliza criação/material das armas;
  nenhum follow por Update, RNG ou relógio privado. LOD compartilhado.
- Roupa/rosto externo usa os ossos reais do Model. Clonar só renderers, nunca
  esqueleto/Animator da referência. Validar nomes, rootBone, matriz local e bind
  poses guardadas ANTES da primeira animação. Não aceitar nomes iguais com
  rest pose diferente nem calcular bind usando ossos já animados.
- Top externo suspenso sob armadura que já exige TopLining; bottom/boots externos
  suspensos sob armadura média/pesada que já força variantes0. Reaparecem ao
  retirar a armadura. Alternativa de sobrepor roupas arbitrárias descartada por
  romper o encaixe de armaduras vigente; isso não altera equipamento/gameplay.
- Exemplo é camisa Top0 em prefab separado para cada gênero, pesos originais
  preservados. Não é transferência automática de pesos Meshy nem arte final.
  Importar peças novas ainda requer trabalho manual do artista no rig correto.
- SetHairStyle/TryAttachSkinnedPiece são escolhas visuais locais da instância,
  não comandos sobre save. Sem editor de aparência/gameplay novo neste escopo.
- Evidências usam capturas reais Unity e MP4 de amostras; não certificam hardware
  móvel ou FPS. Interseções preexistentes de roupas observadas e registradas,
  sem prometer corrigi-las pela infraestrutura de attach.
- Revisão final identificou Rust retido na paleta compartilhada da arma.
  Peças corporais externas recebem snapshot com Rust0, restaurando depois o
  valor da arma. Sem tocar conservação/regras. O teste novo verifica cabelo,
  três skins e arma enferrujada; a suíte repetirá os testes V108 com essa revisão.
- Encerramento: rodada final2.169asserts específicos PASS, buildWindows0/0 e
  smokePASS. Suíte157/157 mais subset3/3, consolidada158métodos143PASS/15FAIL.
  Gate de economia inicialmente recusou SourceHash anterior à paleta; reexecutar
  teste real, sem relaxar gate. Candidato rejeitado renomeado/preservado, sem
  excluir. Goldens intactos.906arquivos/2saves preservados,4mudanças autorizadas.
  Regressão geral e dispositivos seguem parciais; riscos em Docs/0.108.0.

## 14/10/2026 — rosto rígido e pipeline de roupa v0.109.0

- Exceção confirmada para os três scripts de Visuals e Tools/Blender/transfer_weights.py;
  demais FBXs/shaders/ferramentas protegidos preservados. Branch própria, save46.
- Continuação: fechamento de aplicativos pelo dono permitiu retomada segura.
  Exportação com unidades passou, mas revisão das capturas revelou paleta incorreta.
  Auditoria dos valores e da API instalada mostrou importação FBX SRGB por padrão.
  Categoria do shader é dado numérico: importar/exportar LINEAR explicitamente,
  não usar Color.linear como correção cega. Tentativa negativa nativa preservada;
  nova saída Output-PaletteFix autorizada separadamente e admitida com IDs2/4/6/8.
  Derivados rejeitados movidos recuperavelmente para Assets/Editor/V109Rejected,
  fora de Resources/player. Nenhuma edição de shader, FBX mestre ou tolerância.
- Suíte interrompida no método55 em81%de commit; Unity privado998MiB.
  Diagnóstico somente leitura identificou backend Java do Oracle SQL Developer
  do VS Code com4624MiB privados. Nenhum programa do dono foi encerrado.
  Dono fechou VS Code; preflight caiu para56%/14926MiB disponíveis.
  Retomar com o mesmo backup verificado e resultados aprovados, sem relaxar
  guardas, excluir evidências ou substituir reprovações históricas por aprovação.
- Segunda interrupção no método125:81%de commit/3280MiB privados do Unity.
  Dono observou RAM física em40%; conferência separou os indicadores:
  físico41,6%, comprometido62% (18,6/29,61GiB), antes~70%sem Unity.
  Java anterior deixou de estar ativo; condição externa mudou verificavelmente.
  Retomar sob os MESMOS80%/4GiB/5GiB, não confundir RAM física com commit,
  nem aumentar guarda com base na observação do Gerenciador de Tarefas.
- Auditar pesos antes de escolher socket: todas as faces humanas têm apenas Head
  e nenhum blend shape. Rosto rígido copia esse comportamento; não implementar
  skinning facial desnecessário nem prometer suporte a futura animação facial.
- Arrays globais/esparsos, não índices relativos à novidade. Face6/7 técnicos;
  Top/Bottom/Boots originais não são reordenados nem sorteados novamente. Create e
  Signature permanecem byte a byte iguais até Describe, preservando aparência antiga.
- Attach/detach explícito tem prioridade sobre o catálogo até escolha visual explícita;
  rejeição de um attach mantém a peça anterior, entrada inválida de catálogo usa fallback.
- Script original não confiável sem execução: escolher superfícies por nome e um único
  rig, usar Data Transfer modifier com fonte explícita, limitar/normalizar e rejeitar
  vértices sem pesos. Não usar primeira mesh ou inverter fonte/destino por seleção.
- Prova usa camisa autoral realmente exportada sem pesos/rig, não o top preweighted
  do P50 como falso teste de transferência. A origem técnica não certifica roupa Meshy.
- Primeira transferência numérica passou, mas Unity recusou Root/escala100. Auditar
  matrizes, corrigir exportação para FBX_SCALE_UNITS do pipeline original; jamais
  afrouxar bind pose. Tentativa anterior preservada, nova saída solicitada separadamente.
- Normais de rosto precisaram conversão ao espaço Model; teste geométrico corrigido
  para matriz skinning direta, sem contagem dupla de escala BakeMesh. Logs negativos
  mantidos. Rosto final43/1.227 PASS; prova visual real frente/lado e vídeo21s.
- Transferência geométrica reduz pintura de pesos em peças alinhadas, mas não resolve
  modelagem/encaixe, superfícies ausentes, saias soltas, PBR ou morphs de porte. Documentar
  limites e teste por peça, em vez de prometer remoção universal de julgamento artístico.

### Encerramento parcial de validação em 14/10/2026

- Build Windows 0.109.0 passou: zero erros/avisos. Golden, domínio principal
  (505) e economia (57.551) passaram; não herdar o smoke do executável anterior.
- Após a retomada autorizada, HUD toque V102 foi interrompido em 81% comprometido.
  Não repetir essa carga. Subset distinto de ambiente/armas passou parcialmente;
  V106 criaturas também chegou a 81%. Subset menor de módulos confirmou domínio
  P50 59/344; PlayMode de cabelo chegou a 81% com apenas 2.327 MiB privados.
  A margem externa diminuiu, sem encerrar aplicativos do dono ou aumentar guardas.
  Após essa última interrupção, não lançar outro Unity/Blender/player.
- Entregar funcionalidade e evidência específica, com regressão geral explicitamente
  parcial: 155/163 registrados, 137 PASS/15 falhas/três interrupções. Oito retestes
  não alcançados; cinco V109 já têm evidências específicas, não retestes inventados.
  Rosto PlayMode foi medido antes da integração final dos catálogos de roupa;
  não tratá-lo como reteste posterior. Smoke atual permanece pendente.
- Não executar ValidateVisualSlice.ps1 diretamente: runner legado sem guardas,
  espera longa e retries não são compatíveis com a política atual. A série
  registrada usou o runner protegido; métodos legados fora dela não certificados.
- Comparar assinatura real, não apenas nome do método: 13 falhas têm equivalência
  com v0.108.0, duas não. V103 headless escreve no próprio result.txt; correlacionar
  a saída única ao intervalo UTC do host. Não declarar Wall ou proteção de evidência
  resolvidos apenas porque o build passou, nem alterar gameplay para passar checks.
- Preservação final: 902 arquivos iguais/quatro diferenças autorizadas/zero
  inesperadas em 906, dois saves pessoais iguais. Relatórios existentes restaurados;
  dados que o dono excluiu antes não recuperados. Índice e limites em Docs/0.109.0.

## 14/10/2026 — produção de armas/pilar Meshy v0.110.0

- Branch feat/meshy-equipment-ruins-v110. Produção local autorizada com ZIP e
  destinos exatos; admissão e Unity permanecem decisões separadas. Não transportar
  permissões da v0.109.0 nem editar suas fontes/artifacts de validação.
- Oito FBXs importados: quatro sem UV, quatro com UV/PBR2K. Selecionar os
  texturizados após inspeção CPU, não confiar no nome comercial do arquivo.
- Preservar LOD0, UVs e fontes. Escala uniforme, pivô físico e split normals
  transformados explicitamente; três LODs e tangentes nos GLBs verificados.
- Novas armas têm prioridade por tipo exato; outros tipos continuam em seus
  representantes anteriores. Não mapear mosquete para pistola nem substituir
  todos os tipos de espada, pois foram fornecidos modelos próprios de dois tipos.
- Pilar substitui apresentação compatível de Ruínas, não suas plataformas,
  blockers lógicos ou mecânicas. Não criar props que entrem no gameplay.
- Host inicialmente em 80%; antes do Blender mudou para 64% comprovados.
  Guardas não elevadas; nenhum aplicativo encerrado pelo agente. Produção passou;
  planos canônicos sem bloqueios. Admissão e Unity confirmados separadamente.
- A primeira importação Unity foi interrompida pela guarda de 80% (81% host),
  antes do método nativo. Após fechamento de aplicativos pelo dono, host 64%
  comprovado e mesma guarda: nova importação passou. Nenhuma repetição nas mesmas
  condições, aplicativo do dono encerrado pelo agente ou aumento de limite.
- Adaptador exato reaproveita MeshyWeaponSet.Model/Socket; não amplia o enum dos
  oito biomas nem modifica seus pacotes. Mosquete reutiliza a animação Crossbow
  já mapeada oficialmente para Firearm; uma recarga própria permanece fora deste
  fornecimento estático, sem inventar clips ou alterar a regra de combate.
- A primeira captura do mosquete apontava o cano para cima: a geometria +Z
  recebia a correção -90X do Equipped legado. Compensação +90X apenas nos nós
  MeshyLOD do mosquete, mantendo o socket/IK e todos os outros tipos intactos.
  Teste acrescentado de cano alinhado ao Model.forward na pose Crossbow.
- O dono excluiu Docs antigos para liberar disco. O registro histórico0.93 foi
  lido de um backup0.109 ainda existente (hash183AC4860F9E0A1D3C559EF7276FFA2B7462A446A420293DD6E82CD3E9301281,
  igual à cópia0.108), sem recriar os Docs excluídos nem herdar resultados antigos.
  Runner aceita caminho explícito de registro e grava a proveniência no relatório.
- A rodada completa encontrou inputs de teste apagados junto aos Docs antigos:
  golden0.45.4, golden permanente de feitos0.64, balance/dungeons0.71 e
  buildings/balance0.81. Recuperados somente esses seis JSONs (39.892bytes),
  com igualdade de SHA nas duas cópias de backup0.108/0.109 antes de copiar.
  Não gerar novas baselines, descartar as tentativas FAIL ou restaurar capturas
  antigas. Métodos afetados serão retestados separadamente; ausência de arquivo
  de saída em V078 se resolveu quando o audit posterior criou a pasta.
- Após a comparação econômica atingir57.548 asserções, faltavam também seus dois
  TXT goldens. Recuperados128bytes com hashes iguais nos mesmos backups;
  total oito inputs/40.020bytes. Reteste PASS57.551/hashE31DAD95...BCE1, nenhuma
  gravação de golden. Primeiro build bloqueado corretamente pelo gate, preservado.
- Série geral interrompida no V093 gráfico(81%). Subset headless menor passou
  dez métodos; carga original não repetida. Build posterior, distinto e autorizado,
  interrompido em82%; nenhum novo Unity/Blender/player depois disso. Entregar
  assets validados no Editor e status parcial, não prometer projeto impecável.

## 2026-10-14 — REMAKE 12 / v0.111.0

- Ficha centralizada atrás das APIs existentes, em cinco seções lazy/retidas.
  Não substituir inventário, herói, preparação ou cerimônia. Seletor de preparo
  recebe somente acesso à ficha com herói/posição e preserva a camada original.
- Condição e bônus consultados em item destacado; uma instância desconectada
  nunca autoriza comandos. Rank/modificador não se confundem com melhoria ou
  estrelas legadas. Descrição histórica não comprova efeito mecânico.
- Revisões usam comandos oficiais em cópia isolada, pois não existia consulta
  completa de custo/resultado. Alternativa descartada: duplicar fórmulas ou
  executar/voltar no save real. JsonUtility expande missão inline null; ausência
  explicitamente preservada na cópia. Comandos vivos revalidam ID/permissão/estado.
- Cada revisão recebe geração própria. Callbacks antigos não confirmam uma
  revisão nova, sem cooldown artificial para ações legítimas seguintes.
- Preferências locais PlayerPrefs separadas da campanha. Nenhum RNG de gameplay,
  mudança de save46, nova mecânica, pacote externo ou arte protegida neste remake.
- Preview3D explícito pelo serviço existente; reatribuição de useMipMap após
  criação removida no PreviewRenderer porque causava erro URP reproduzido pelo
  teste. Sem modificar shaders/materiais/rigs. Ilustrações continuam identificadas.
- Medição honesta: abertura candidata mais cara no ensaio isolado; GC do runtime
  falhou na sonda e é indisponível, não zero. Reutilização evita reconstrução
  quando o mesmo item/contexto é reaberto, sem prometer ganho universal.
- Registro histórico lido do backup0.109 preservado, sem recriar Docs apagados
  pelo dono. Runner registra origem/hash, preserva relatórios e interrompe nas
  mesmas guardas. Falhas anteriores não são transformadas em aprovação.
- A guarda de disco de10GiB era conferida só antes de iniciar Unity; passou a
  ser amostrada também durante cada carga, junto de RAM/commit/private. Isso
  reforça a reserva, sem relaxar limites nem encerrar aplicativos do dono.

## 2026-10-15 — Retomada do REMAKE12 e preservação do acervo presente

- Após liberação real pelo dono, validar o candidato corrente por capturas,
  integração, golden/economia frescos, build e smoke isolado. Não repetir cargas
  interrompidas sob as mesmas condições nem aumentar guardas.
- O dono excluiu Docs antigos entre rodadas. Ao reutilizar backup de relatórios,
  considerar somente arquivos existentes no início da nova rodada; reaproveitar
  cópias idênticas e salvar diferenças num backup complementar único. Alternativa
  descartada: enumerar o arquivo antigo inteiro e ressuscitar pastas apagadas,
  que também causou falha de finally na primeira retomada. Essa tentativa segue
  registrada sem certificação retroativa.
- Recuperar apenas inputs originais mínimos por SHA256 para testes que possuem
  caminhos fixos. Golden de combate lido diretamente no backup, sem restaurar a
  pasta inteira. Não recalcular expectativas para fazer testes passarem.
- V1031 continua FAIL por Rocks.fbx.meta; Wall e outros fluxos gerais não são
  corrigidos na UI para mascarar falhas. Pedido separado em
  Requests/remake12-environment-regressions.md, sem edição de arte protegida.
- Consolidação154 PASS/15 FAIL preserva a série inicial e os retestes por método;
  não equivale a repetir os169 métodos após cada ajuste de apresentação.

## 2026-10-15 — Refinamento REMAKE12 / v0.111.1

- Preservar os serviços e a ficha compartilhada0.111.0, aprimorando composição e decisão: superfície de leitura opaca, identidade rank/melhoria separada, comparação com identidades paralelas e revisão com confirmação fora da rolagem. Alternativa descartada: outra ficha/roteador e duplicação das regras.
- O layout estreito/toque usa faixa de identidade acima do conteúdo, não uma miniatura da coluna desktop. Ajuda e explicações completas continuam acessíveis por botão; condição crítica e permissão não ficam ocultáveis.
- Revisão indica perda quando os próprios bônus oficiais projetados diminuem. Isso é informação, não avaliação universal de equipamento melhor/pior nem mudança da regra de ascensão.
- Estoque de catalisador é resolvido pelo mesmo ID consumido no comando oficial em cópia. Não criar uma segunda fórmula de custo. Saldo extra não força nova revisão quando custo/resultado continuam iguais; condição/resultado modificados continuam exigindo revalidação.
- Guardas originais mantidas. Após o dono liberar memória:58% comprometida; compiler Bee ausente no cache inicial, portanto compilação nativa regenerou o cache, sem inventar responsefiles nem apagar Library.
- Skills UI/uGUI orientam hierarquia/clipping/ciclo das camadas; UI nativa existente preservada sem migração global de fontes. Unity2022 sem Pipeline usa o runner isolado existente; nenhum pacote/CLI novo instalado.
- Na rodada0.111.1, V052/V053 também dependem do caminho fixo Docs/0.45.4/golden-baseline.json. Restaurado somente esse input original de798bytes a partir do backup0.109 e SHA25627BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11, igual ao usado pelo golden já aprovado. Não recriar capturas/relatórios antigos nem recalcular expectativas. As falhas por arquivo ausente são preservadas para reteste.
- V064 falhou ao gravar a sonda antes de criar sua pasta apagada. Recuperado somente permanent-feats-golden-final.json original (1260bytes) do mesmo backup imutável; isso cria a pasta necessária e conserva a expectativa antiga, não a recalcula. Relatórios dessa pasta serão novos. Falha inicial preservada para reteste.

## 2026-10-15 — Goblin / protótipo de animação v0.112.0

- Produzir somente goblin em workspace externo AnimationPrototypes, com scripts em Tools/AnimationPrototypes, preservando os caminhos do agente de gráficos. Alternativa descartada: editar rig/renderer/runtime para facilitar o vídeo. Nenhuma integração nesta fase.
- Autoria local por poses e IK analítico, bake nos 45 ossos existentes; não retarget de heróis nem Humanoid presumido. Sem serviço externo, instalação ou uso de créditos Meshy.
- Espada do pacote V104 já suportada. Outros golpes/famílias e criaturas permanecem fora do escopo. Locomoção in-place; avanço externo de referência não muda a simulação.
- Render Workbench texturizado para vídeo sob guardas; Eevee em stills separados. Não representar prévia como validação de URP ou captura Unity. Comparação provisória identificada como reprodução de fórmula.
- Falhas de contato no piso e defeitos visuais no LOD2 preservados e destacados, sem mudar pesos/geometria ou relaxar testes. Protótipo parcial, não recomendável para integração ainda. Aprovação individual do dono e revisões necessárias antes da fase C.
- Não rodar suíte completa/build na produção do vídeo, conforme delimitação explícita deste pedido. Sem mudança da versão do save ou executável; 0.112.0 identifica o protótipo.

## 2026-10-15 — Revisão do goblin v0.112.1

- Revisar somente o protótipo após rejeição do braço/queda/olhar pelo dono. Branch própria, workspace externo e scripts fora dos caminhos protegidos. Sem integração nem outra criatura.
- Orientar mão e antebraço em conjunto, mantendo a relação de repouso entre seus ossos. Descartada a orientação global fixa do punho que criava torção. Calibrar prop na palma, sem mudar mesh/pesos do modelo ou socket do jogo.
- Rejeitadas internamente novas poses laterais ainda recolhidas; candidato r06 usa queda para a frente com braços/joelhos baixos e correção por regiões, evitando levantar o tronco para compensar um pé/dedo preso abaixo do chão. Tentativas preservadas. Não alegar naturalidade por teste geométrico.
- Corte usa curva explícita de roll do antebraço para evitar singularidade da projeção de direção. Pescoço/cabeça elevam o olhar, sem mudança de escala/bind pose.
- Dez testes offline originais passaram no candidato. Três LODs/45ossos e fontes preservados; LOD2 continua artisticamente defeituoso e não recebeu reparo de geometria/pesos. Novo MP4 deve ser aprovado por movimento antes de integrar. Nenhuma build/suíte Unity nesta fase, conforme pedido específico.

## 2026-10-15 — Mão do goblin v0.112.2

- Pedido focal do dono: somente mão. Aplicar oposição do polegar, fechamento e posição do cabo em cópia do candidato0.112.1/r06. Alternativa descartada: reexecutar todo o autor de poses e mudar novamente queda/cabeça/braços.
- Preservar exatamente todas as curvas fora das rotações das falanges direitas; gate independente confirmou zero diferenças inesperadas. Não mudar pesos, geometria, rig ou socket usado pelo jogo.
- Entregar prévia ampliada e no corpo inteiro para aprovação; nenhuma integração nem outra criatura. LOD2 continua pendência preexistente, sem reparo fora do escopo.

## 2026-10-16 — Orientação anatômica da pegada / v0.112.3

- A revisão0.112.2 fechava dedos sem corrigir a saída da lâmina pelo extremo oposto ao polegar. Testes anteriores não cobriam esse erro; não são reapresentados como certificação anatômica.
- Corrigir o protótipo apenas por rotação do antebraço/punho direitos e calibração do prop, sem escala negativa, bind-pose/pesos/malha novos. Alternativa descartada: espelhar a mão ou simplesmente virar a espada para trás mantendo o punho errado. Conservadas articulações e direção visual do golpe;2.652 canais idênticos e48 mudanças permitidas.
- Novo teste anatômico usa bases de dedos/polegar e eixo real da lâmina em todos os quadros baked; não substitui avaliação visual de contato e naturalidade. Flexão extra dos dedos foi experimentada em cópias e descartada por piorar a deformação. Sem reparo de skinning sem aprovação.
- Continuar somente Goblin e somente protótipo. Skill Game Asset Production mantém as fontes imutáveis e a separação entre produção e admissão. LOD2 permanece defeituoso; não integrar/avançar criatura, nem rodar Unity/build/suíte completa na revisão do vídeo.

## 2026-10-16 — Revisão do percurso do polegar / v0.112.4

- Pedido do dono: o polegar passou errado. A orientação radial da espada validada antes não prova que o polegar fecha corretamente. Isolar regiões ponderadas por cor e corrigir somente os3ossos do polegar e a posição do cabo; preservar antebraço/punho e demais canais. Alternativa descartada: curl uniforme mais forte ou espelhar a malha.
- Adotar orientação dos segmentos com triagem geométrica limitada e inspeção visual, sem RNG da campanha. Primeiro candidato falhou por cruzamentos/piso e foi preservado; segundo ficou limpo somente no LOD0. Candidato r03 passa o mesmo recorte nos três LODs. Não ocultar os resultados anteriores nem reparar pesos/geometria sem apresentar/autorizar a mudança.
- Detector de superfícies não detecta sozinho posição interna do polegar, nem cobre todo contato. Cruzar projeção distal, triângulos e imagens; aprovação humana continua pendente. Nenhuma integração, outra criatura ou suíte/build Unity nesta revisão de vídeo.
- Ocultar chão somente no close anatômico em que ele bloqueava a mão, expondo todos os dedos/arma; restaurá-lo nos planos de corpo inteiro. Cancelada apenas a renderização própria identificada que tinha essa obstrução, sem encerrar aplicativo do dono ou relaxar guardas. Tentativa preservada.

## 2026-10-16 — Integração aprovada do goblin / v0.113.0

- O dono aprovou a candidata0.112.4/r03 e autorizou implementar. Somente goblin desmontado com a espada já demonstrada; outras armas/montarias/criaturas conservam o fallback. Não interpretar aprovação como permissão para produzir outro pacote.
- Extrair clipes nativos em Resources e amostrar o esqueleto V106 existente, sem substituir FBX mestre, pesos, materiais ou LODs. Alternativa descartada: instanciar a cópia completa do protótipo com malhas duplicadas/Animator autônomo.
- Aproveitar pendingTargetId/windup para antecipação e attackEffect para início da recuperação no ponto de corte aprovado. Ataques sem antecipação observada entram no corte, sem atrasar dano. Colapso responde ao estado hp<=0 já existente, não implementa morte/ressurreição. Pausa usa estritamente o relógio recebido.
- Passada por distância horizontal real de apresentação, sem root motion, eventos de dano ou RNG. Só a orientação/posição local do socket muda para a pegada aprovada. Restaurar todas as transformações de repouso ao voltar ao provisório.
- Guardas originais intactas. A primeira retomada excedeu300s durante a invalidação inicial do cache de modelos; preservar logs e aproveitar somente os imports já concluídos numa carga incremental, sem aumentar o limite. A auditoria nova não certifica metadados anteriores ao seu baseline.

## 2026-10-20 — v0.114.0 / armas e Pântano-urbano

- Tipos exatos Crossbow/Mace/Wand/Chakram/Grimoire têm prioridade antes de V110
  e dos modelos por família; não estender automaticamente à besta de repetição,
  maça-estrela ou cajados. Alternativa descartada: substituir a família inteira.
- Grimório é fechado e estático; poste inclui parede/piso no mesmo mesh.
  Preservar as peças, usar a parede fora das faixas caminháveis; sem prometer
  páginas animadas, interiores visitáveis, luzes novas ou colisores novos.
- Pântano recebe árvore e agrupamento aquático; árvore também substitui o
  visual de obstáculo tipo1 mantendo seu blocker original. Decoração adicional
  usa posições fixas, sem consumir RNG da campanha ou de geração do cenário.
- Não há BattlefieldType.City/Interior. Reutilizar BurningVillage/Valemural,
  sem criar bioma. Camadas de cenário anteriores e recursos do goblin mantidos.
- Configurar importadores apenas por APIs no builder restrito à nova pasta,
  sem outro AssetPostprocessor global que invalide caches de modelos antigos.
- Com autorização explícita do dono em20/10: recuperar somente quatro baselines
  imutáveis do backup0.113 (3341bytes), conferindo hashes originais, sem sobrescrever
  destinos, gravar novos golden ou reconstruir Docs/capturas removidos. Alternativa
  descartada: alterar testes/gates para aceitar entradas ausentes. As primeiras
  falhas por ausência ficam preservadas e exigem nova execução, não inferência PASS.
- Autorização adicional separada: recuperar somente dungeons.json (515bytes),
  também com SHA256 original e sem sobrescrita. A checagem inicial de dependências
  de economia omitiu essa leitura; registrar o erro, não mascará-lo como regressão.
  Os cinco arquivos somam3856bytes. Nenhuma outra fonte C#/golden removida foi
  recuperada por inferência. Nova rodada após redução de commit65%→56%; guardas
  intactas e revisão apenas das pendências/retestes, preservando a rodada interrompida.

## 2026-10-20 — v0.115.0 / dez armas exatas

- Integrar somente tipos existentes; prioridade V115 antes de V114/V110 e
  fallback por família. Não ampliar à família toda, mudar regra ou clipe de ataque.
- Identidade conferida nas dez projeções reais da malha: Crimson Fang=Katana,
  Azure Katana=Wakizashi, Moonlit=Nodachi, Gilded Valor=Jian, Emerald=Dao,
  Crescent=Scimitar, Eagle Talon=Falcata; Guardian=Shield, Flintlock=Pistol,
  Gilded Rapier=Rapier. Nome comercial sozinho não foi usado como prova.
- Preservar a geometria com dois cabos da nodachi, também presente na concept.
  Alternativa descartada: apagar o segundo cabo sem aprovação. Escudo encaixa
  atrás do painel, sem inventar nova alça. Pegadas/animações protegidas exigem
  pedido de gráficos se o teste revelar acabamento insuficiente.
- Um pequeno ScriptableObject por tipo, carregado somente quando solicitado,
  em vez de acrescentar dez modelos/texturas à carga agregada de qualquer arma.
  Cache compartilhado; nenhum novo Update, câmera, material por instância ou RNG.
  Os catálogos agregados anteriores não são reformulados neste escopo.
- Após o corte do HUD em83% (início48%), o dono autorizou explicitamente
  passar da reserva de espaço e informou memória liberada. Para esta retomada,
  usar reserva de disco8GiB, não remover totalmente a guarda. Memória permanece
  80%comprometida/4096MiB disponíveis/5120MiB privados. Alternativas descartadas:
  elevar limite de memória ou repetir HUD com início47%, equivalente ao corte.
- Continuar somente os51métodos restantes não equivalentes ao HUD interrompido;
  HUD PC/toque pendentes de margem distinta. Runtime/conteúdo conferidos pelo
  hash601A3123DBF20A94A14EA8BCCBCEB378D9812AAC090FE66232C680DA5C01EF7F,
  idêntico ao gate de economia. Resultados isolados retidos explicitamente,
  não uma alegação de nova rodada integral verde. Ferramentas/docs apenas.
- A retomada204026 foi barrada no preflight de disco8GiB, antes de lançarUnity,
  depois de duplicar relatórios já preservados em backup suplementar. Manter
  ambos os backups, não apagar dados. Correção opcional AdditionalReportBackups
  no runner reaproveita somente cópias com hash idêntico e conserva o caminho
  correto no mapa do finally. Script anterior preservado; sem asserções novas.
  Reserva6GiB nessa continuação, dentro da autorização do dono para ultrapassar
  a reserva de disco; limites de memória inalterados. Motivo: concluir sem
  nova duplicação grande ou exclusão. Alternativa descartada: apagar backups
  ou tentar repetir a carga HUD com praticamente o mesmo percentual inicial.

## 20/10/2026 — v0.115.1 / face do escudo e direção do fio

- Pedido do dono confirmado nas capturas V115: face posterior do escudo para
  fora e corte superior em Katana/Wakizashi/Dao/Nodachi/Scimitar. Corrigir só a
  geometria equipada no adaptador não protegido, com giro longitudinal de180°.
  Ponta, cabo, socket e clips preservados. Falcata já corta para baixo;
  Jian/Rapier têm dois fios. Não girar tudo indiscriminadamente.
- O teste inicial descobriu que o encaixe da mão esquerda é espelhado: usar o
  giro da direita ali inverte a wakizashi. Corrigir por contexto de mão, sem
  alterar o rig. Tentativa FAIL77 preservada; reteste gráfico PASS91.
- O modelo livre da ficha não está em uma empunhadura: conservar sua orientação
  de inspeção. Fallback de família, mira de pistola, materiais/meshes originais
  e três LODs mantidos. Sem regras, RNG/save46 ou animação nova.
- O dono liberou memória:71→48%commit observado. Guardas80%/4096/5120 e disco10GiB
  mantidos. Executar galeria específica e registro histórico sem GPU; não
  repetir HUD gráfico cortado com início48% nas mesmas condições. Não confundir
  o subconjunto headless com a suíte gráfica integral nem herdar PASS anterior.

## 21/10/2026 — v0.115.1 / retomada e encerramento dos testes

- Manter o hash runtime final 27873B9D7295759785E841CE64A734F366572657FE64C4A7E59B354DA980E578.
  Executar somente os 79 métodos restantes; não repetir toda a rodada nem
  herdar aprovações da 0.115.0. Fonte final coberta separadamente por domínio,
  galeria, save anterior, núcleo/golden e economia.
- O README voltou a aceitar escrita; a continuação não reproduziu IO1224.
  Um único reteste explícito dos nove casos de IO resultou em oito PASS e uma
  falha de UI. Só então retestar uma vez o timeout V080: terminou com asserção
  de missão ativa, não com bloqueio de escrita. Preservar ambas as tentativas.
  Alternativa descartada: apagar expectativas ou repetir indiscriminadamente.
- O dono autorizou prosseguir com aproximadamente 12,8 GiB livres. Manter a
  reserva de 10 GiB, como comunicado; não interpretar como liberação da guarda
  de memória. Nenhum aplicativo do dono encerrado ou arquivo dele excluído.
- V1041 gráfico PASS 58. Alta resolução cortada com início 71%/pico 83% de
  commit; não repetir nas mesmas condições nem iniciar build pesado sem margem.
  V089 excedeu 1 ms P95 neste host: registrar falha, sem atribuição causal sem baseline.
- Depois do corte o dono pediu para parar os testes. Atender: nenhuma nova
  carga após a resposta, 4K/aspectos/restante gráfico/build/smoke pendentes.
  Auditoria de hashes já em curso terminou com 1.295/1.295 iguais. Somente
  consolidar documentação/evidências; não declarar toda a suíte verde.

## 21/10/2026 — contrato persistente para os próximos prompts de game-feel

- A pedido do dono, incorporar integralmente o bloco-base em AGENTS.md, com
  leitura obrigatória para implementações de game-feel. Não criar outro arquivo
  com uma cópia concorrente do contrato nem iniciar qualquer etapa por este registro.
- Preservar a proibição de recuperar/recriar Docs históricos excluídos; reportar
  dependências ausentes sem fabricar expectativas ou aprovações. Evidências
  novas compactas podem documentar o estado atual, sem substituir baselines antigos.
- Alteração exclusivamente documental na branch feat/gamefeel-guidelines.
  Sem mudança de versão executável/save, implementação, Unity, build ou novos
  testes do jogo. As validações pendentes da 0.115.1 continuam pendentes.

## 21/10/2026 — GAME-FEEL 01, v0.116.0

- Branch feat/gamefeel-01-impacts; ampliar os partials e pools existentes.
  Sem novo controlador global, material, shader, rig ou caminho gráfico protegido.
- Taxonomia de impacto é somente visual, não cria tipos oficiais de dano.
  HeroHit não informa causa de zero nem ponto anatômico. Usar resposta neutra
  e contato estimado no torso; não inferir imunidade, bloqueio ou erro.
- Golpes comuns não congelam o relógio de todos os atores. Parada excepcional
  limitada a45ms e intervalo mínimo .5s; padrão .55s. Não adicionar congelamento
  local de rig sem resolver anexos/equipamento. Alternativa de microparadas
  globais a cada golpe descartada pela frequência no combate coletivo.
- Sem auto-aim de câmera; restauração respeita alterações posteriores do jogador.
  Preservar áudio existente, com suas camadas intencionais; FX não emite áudio/dano.
- Pesquisa técnica oficial realizada, vídeos de referência não examinados por
  falha de inicialização da ferramenta. Acabamento artístico permanece parcial.
- Captura anterior original preservada, fita lógica reutilizada no candidato.
  Tentativa de enquadramento limpo rejeitada após inspeção e corte de memória.
  Vídeo final12s com HUD preservado,1x3 e3x3; sem áudio e sem certificação de FPS.
- Não executar o runner histórico que recria Docs antigos; goldens de economia,
  tempo e P02 ausentes não serão restaurados. Build/suíte integral não são PASS.
- Save/mobile adicional cortado antes da execução em82% de commit; não repetir
  nas mesmas condições. Auditoria atual1.227 hashes iguais, sem recuperar Docs.

## 21/10/2026 — Refinamento GAME-FEEL01–03, v0.119.0

- Branch feat/gamefeel-123-refinement, save46 intacto. Não iniciar GAME-FEEL04.
- Remover fase inferida como gatilho de release; fato oficial consome primeira
  amostra pós-IK e expira em100ms. Trilhas por velocidade observada, ainda parciais
  sem API pública de fase/serial. Não refletir campos privados nem editar rig.
- Contato por volume exibido é estimativa, material registrado é proxy, jamais
  colisão oficial. Câmera não reage a fatos fora da tela. Crítico comum não para
  o relógio coletivo; final de chefe visível mantém exceção limitada2s.
- Ticket privado do roteador diferencia fatos de atacantes/contatos; papel de
  movimento/ressonância/descarga não compartilha cooldown de contato. Sem RNG de
  campanha, eventos de animação, mudança de tempo/dano ou controlador global.
- Clique/confirmar interface não suprime mix de batalha/música. Alertas/voz reais
  mantêm reserva/prioridade; fontes distantes perdem prioridade, não criam oclusão.
- Síntese original com assinaturas por família é um protótipo, não foley final.
  Seis variantes,36 camadas/216clipes, endpoints PCM com fade. Alternativa de usar
  gravações externas descartada por falta de licença/autorização/seleção adequada.
- Recursos originais preservados; biblioteca opcional somente de dados, dentro
  do orçamento combinado8MiB. Streaming segue política original, fora do cálculo
  de PCM residente. Primeira tentativa de orçamento incluiu streaming por engano:
  falhou antes de escrever; corrigir escopo, não elevar orçamento.
- Comparação nova atual119, baixa/720p/20fps, mesmos fatos e volumes. Não recuperar
  Docs/goldens apagados; build integral permanece bloqueado se depender deles.
- Navegador bloqueou inspeção da URL pela ferramenta; textos oficiais e capturas
  próprias não são gameplay externo assistido nem aceite auditivo humano.

## 21/10/2026 — GAME-FEEL03, v0.118.0

- Branch feat/gamefeel-03-audio; reutilizar manager, roteador, observer, mixer e
  limiter existentes. Não adicionar controlador global, pacote, fonte externa,
  asset de referência ou evento de animação que aplique regras.
- Coalescer o contrato oficial Hit/Damaged/Critical numa fila128 no mesmo frame.
  Não deduplicar dano periódico independente. Posição do fato é preservada antes
  de um ator sair da arena. Zero sem causa recebe resposta neutra.
- Assinatura/material são apresentação, não novo tipo de dano. Armadura conhecida
  é proxy tonal, não colisão anatômica. Materiais incertos não recebem cauda metálica.
- Reservar informação em vez de elevar volume: caps por papel, duas vagas12/24,
  duck de fundo/ambiente e variação privada. Legenda não equivale a voz gravada.
- Não sonorizar apoio/queda por atraso arbitrário. Sinal público de contato é
  pedido ao agente gráfico; anatomias sem gravações adequadas ficam pendentes.
- Catálogo integralmente provisório. Sem criar mais ondas genéricas e chamá-las
  de foley realista. Lista objetiva de gravações, sem compra/serviço autorizado.
- Capturar saída real da Unity. A/B com atenuação do take mais alto até RMS
  equivalente; não é normalização LUFS nem avaliação humana de inteligibilidade.
- Manter originais/saves46/RNG/replays. Não recuperar goldens removidos nem usar
  expectativas novas para liberar build. Arte/referências por vídeo e dispositivos
  continuam sem certificação. Executar somente esta etapa de game-feel.

## 22/10/2026 — preparação v0.121.0 / corpos e peças Meshy

Retomada após o dono liberar memória:

- Revisão nativa primeiro. Não transformar integridade estrutural em aprovação
  estética: axila/tórax e joelho pedem ajuste; mãos ainda sem prova de pegada.
- Calça feminina no Meshy70 apenas como doador intermediário de teste. Motivo:
  provar o pipeline fornecido sem alterar o kit42/clips/sockets protegidos.
  Alternativa descartada: renomear ossos70 para42 ou afrouxar bind para admitir.
- Encaixe r03 reprovado visualmente apesar de pesos/roundtrip válidos; não
  ampliar peças, ativar emAssets ou esconder colant para fabricar aprovação.
- Diagnósticos são poses artificiais, não novas animações autorizadas. Fontes
  imutáveis, sem alteração de gameplay/save/RNG ou de arquivos protegidos.
- Memória suficiente, guardas intactas. Resultado em0.121.0/RIG_FEMININA.md;
  executável ainda0.120.1.

Registro da fase leve anterior:

- Colants fornecidos são parte da base, não roupa/armadura equipada. Preservá-los
  e ajustar cobertura nas cópias; descartado extrair nudez ou conceder armadura
  mecânica por aparência. Referências vanguarda/maga não são dois FBXs adicionais.
- Após receber rigs70/36ossos, revisar especialmente a feminina antes de pesar
  roupas. Kit42 e0nomes comuns não permitem renomeação/retarget cego. Preservar
  originais, clips/sockets e direção da arma. Transferência pelo pipeline existente.
- Dono restringiu a fase ao trabalho leve: readerFBX, pesos/matrizes/hierarquia,
  hashes, testesPython e planos. Sem Blender/Unity/compilador/transferência nesta
  fase; não iniciar carga automaticamente nem levantar guardas.
- Snapshot3364arquivos e64fontes/3ZIPs preservados;8mapasPBR dos rigs iguais às
  fontes anteriores. Sem restaurar Docs históricos ou expectativas de testes.
- Contrato atual força material do kit e não aceita corpo/armadura arbitrários.
  Registrar pedido gráfico, não editar caminhos protegidos nem duplicar o sistema
  com overrides deUpdate/LOD. Não ativar modelos sem encaixe/deformação comprovados.
- Fase documentada em0.121.0; versão executável continua0.120.1 até integração
  efetiva. PASS57leve não é aceite visual/nativo ou aprovação da suíte histórica.

## 22/10/2026 — v0.120.1 / refinamento GAME-FEEL04

- Corrigir geometria de MP/energia sem sprite, usando a fração oficial; ocultar
  recursos secundários do mundo em incapacitação/morte. Não criar sinal falso de
  vida nem alterar os valores. Descartado: preencher pelo fillAmount sem sprite.
- Números vinculados ao ID do destinatário, zona local limitada e faixa estável;
  prioridade por evento/contexto e supressão limitada, sem agrupamento. Último
  ajuste abaixo/acima da barra e atualização após arena sem recaptura concluída.
  Descartados: grid distante, saltos entre faixas e crítico maior indefinidamente.
- Reusar pool/Canvas/time source/HUD existentes; um contornoUI compartilhado para
  números, sem tocar fonte/mesh/material de personagens. Sem novo controlador global.
- Estado do grupo por forma/texto e HP dentro do painel de alvo existente. Sem
  estado crítico inventado ou painel novo. Aceite/recusa local só pelo retorno oficial.
- Primeira rodada passou, mas pseudo150 ainda expõe legenda espremida e precisa
  ajuste; auditoria vertical não equivale a aprovação horizontal de todos os textos.
- Após a guarda interromper Unity em81%commit, o dono escolheu entregar parcial,
  sem repetir a carga. Vídeo/último ajuste/toque/build pendentes, sem novoUnity/Blender.
  Não recuperar Docs históricos nem usar PASS anterior como prova do último código.

## 21/10/2026 — v0.120.0 / GAME-FEEL04

- Decisão: HP oficial imediato e faixa hachurada local, com descarte em cura,
  mudança de capacidade/identidade, incapacitação e reuso. Motivo: não confundir
  memória visual de perda com vida atual/recuperável. Alternativa descartada:
  suavizar a barra verdadeira ou copiar recuperação vermelha de MonsterHunter.
- Decisão: manter pool/canvas/time source existentes; números sem agrupamento,
  reservas de prioridade e colocação por retângulos fora do HUD. Motivo: preservar
  semântica dos fatos e limitar poluição. Descartados: outro controlador global,
  números fundidos por janela sem garantia semântica e clamp distante do alvo.
- Decisão: retorno bool do mesmo caminho de ordem/formação; confirmação só após
  aceite. Não significa obediência. Nenhuma regra ou custo novo.
- Decisão: não recuperar documentos apagados. Build rejeitado pelo gate oficial
  ausente/desatualizado; sem goldens substitutos ou expectativa econômica nova.
- Fontes/provas/limites em Docs/0.120.0. EN das duas chaves combat120 requer revisão
  humana; aparelhos, notch físico, FPS e aceite estético não são inferidos das capturas.

## 04/11/2026 — remoção dos modelos fornecidos / v0.123.0

Pedido explícito do dono: excluir os modelos 3D fornecidos para refazer do zero.
Decisão: retirar pacotes dos 56 desenhos, recursos exclusivos, fontes Meshy e
protótipos/LODs derivados identificados; preservar a arte legada, os contratos de
integração, clips extraídos, tipos de gameplay, saves/RNG e replays. Os catálogos
v1212 deixam de selecionar os corpos/peças retirados. A prévia de equipamento
passa a exigir geometria disponível. Nenhum caminho protegido precisou de edição.
Downloads, conceitos, checkpoints, histórico Git e caches foram preservados;
a autorização foi aplicada ao projeto e às pastas de trabalho explicitamente
inventariadas, sem exclusão global no computador ou recuperação de Docs antigos.
Alternativas descartadas: apagar toda Assets/Art, remover itens/espécies das
regras, criar outro controlador ou mascarar referências quebradas em runtime.
Verificação leve: 4.119 arquivos / 5.762.761.135 bytes removidos; 633 GUIDs sem referências
em Assets; 1.297 hashes preservados. Compilação/Unity/build e revisão visual pendentes
com host a 75% de memória comprometida e sem Library/response files. Checks antigos
que exigem assets removidos não foram alterados para obter PASS.
Evidência e limitações: Docs/0.123.0/CHECKLIST.md e verification.json.
