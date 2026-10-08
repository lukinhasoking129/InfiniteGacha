# Diagnóstico e decisões de apresentação

## Antes

Capturas nativas preservadas em `Before/`, obtidas sobre a implementação anterior e store isolado. A campanha pessoal não foi carregada para essas capturas. A lista de teste tinha dez heróis, mas a referência de InventoryManager anterior à abertura do store continuava vinculada ao residente inicial; por isso a baseline gráfica contém um residente, não dez. O fixture novo foi corrigido para vincular a lista isolada. Não é uma comparação controlada de desempenho/carga de residentes.

- Cabeçalho global e navegação compartilhada competiam com título, ferramentas de câmera e atalhos locais da Base.
- A barra de oito atalhos permanecia grande mesmo em observação normal.
- Contexto de construção mostrava detalhes administrativos completos e muitas ações simultâneas.
- Nome, níveis da Praça/conta e progresso da Torre não tinham uma consulta compacta conjunta.
- Atividades, objetivos, ajuda e configurações existiam, mas seus acessos não formavam um conjunto coerente no HUD.

## Implementação

- Cabeçalho local compacto, ouro sem teto e recursos exatos consultáveis por toque/clique.
- Cinco atalhos no PC e quatro no toque; os demais estão em **Mais**. O tutorial mantém seus oito pontos de destaque acessíveis.
- Ajuda e configurações usam os painéis compartilhados. Os acessos globais redundantes são recolhidos somente enquanto a Base está visível e voltam nas outras telas.
- Contexto de construção por ID de instância: resumo, ações principais e detalhes/ações secundárias recolhíveis. Demolição continua com sua confirmação oficial.
- Residentes abrem um resumo sem instanciar outro modelo; a ficha usa o serviço atual.
- Objetivos consomem ReturnGoals. Atividades leem sessões, prazos, produção e pontos de pesquisa atuais. Pesquisa por pontos não ganhou um timer inventado.
- Preferências aditivas: densidade, atividades, objetivos, rótulos, ordem de atalhos e ancoragem; nenhum participante, construção ou RNG é alterado.

## Problemas encontrados durante QA

- O primeiro fixture de 50 heróis encontrou o limite de apresentação existente de 12 residentes. O teste passou a usar a flag de stress isolada já existente (48), sem mudar o limite do jogo. Não se atribui ao HUD uma melhoria obtida escondendo residentes.
- A checagem adicional do número de residentes detectou a referência de inventário não religada após trocar o store de validação. A correção é somente no fixture, não no inventário de produção. O teste agora exige que a contagem real corresponda à amostra e ao limite oficial.
- O gerador de PNG ajustava a câmera para a resolução alvo, mas não atualizava o CanvasScaler no mesmo quadro. Isso ampliava controles artificialmente. O runner agora aplica a referência 1920×1080 e a regra de escala reais ao alvo de captura, restaurando o estado depois.
- A pseudo-localização expôs um cálculo incorreto da largura disponível no botão com glifo. O medidor agora desconta a área real do ícone; a altura da barra considera o texto sem reduzir a fonte.
- A regressão V072 detectou a perda dos IDs compartilhados de ajuda/configurações na Base. Os novos controles preservam `PersistentGuide`/`InGameSettings`; ao abrir combate, os acessos globais são restaurados e os locais recolhidos. A verificação histórica passou com 86 checagens após a correção.
- A inspeção da fonte 150% encontrou quebra no meio das palavras nos controles de câmera. A largura agora considera o rótulo inteiro; avisos têm altura ajustada ao conteúdo e um botão explícito para fechar.
- Raycasts não certificam layout num GameView headless 4:3 fora do alvo do produto. O teste headless verifica despacho/comportamento; o teste com gráficos verifica coordenadas/oclusão, além das capturas nas proporções suportadas. Não se classifica o primeiro como teste visual.
- V076 ainda buscava o dock redundante da agenda. O teste foi adaptado para clicar em **Próximos passos → Agenda** quando o HUD novo está ativo; as verificações de login, códice, evento e exportação continuam iguais. Não se voltou a exibir uma segunda barra apenas para passar no teste.
- V091 instalava raças explícitas sem marcar `raceVersion` como migrada. `PartyManager.Initialize → GameSaveData.Upgrade → WorldGenerationRules.AssignRace` sorteava novamente a amostra antiga; não sobrava Revenante para o filtro. A instalação do fixture agora marca a versão oficial da raça, preservando a cobertura deliberada de todas as raças. O teste passou depois da correção; geração e migração de produção não foram alteradas.
- V095 revelou um bloqueio real na reabertura da Síntese: JsonUtility recria objetos inline vazios para referências nulas. Um recibo sem `receiverId` era tratado como resultado pendente, e a tela o exibia como resultado fantasma. A migração limpa apenas esse placeholder; a sessão e a abertura da tela reconhecem somente recibos identificados. Recibos reais permanecem bloqueando uma nova execução até serem reconhecidos. O clone de teste também passou a respeitar a flag oficial `missionInProgress` ao materializar uma missão vazia. Os 570 checks de V095 passaram, incluindo estado oficial igual em 60 seeds; nenhuma fórmula foi alterada.
- V0951 esperava cinco campos visíveis, mas a migração do herói legado ocultava o potencial do próprio fixture. O fixture marca a revelação depois da migração, explicitamente para esse caso de UI. O teste separado continua ocultando potencial e verificando que ele não vaza na prévia. Nenhuma regra de revelação do jogo foi alterada.
- O bot de conta nova V054 fechava o resumo ao voltar dos andares normais, mas não ao voltar do prólogo. O raycast corretamente recusou o clique na Torre atrás de `ContinueMissionReturn`. O bot agora verifica e reconhece o resumo do prólogo pelo botão oficial, antes de continuar. Nenhuma camada ou proteção foi removida para fazer o teste passar.
- O mesmo bot exigia customizador manual numa conta nova, embora `NexusWorldView.BeginPlacement` coloque automaticamente enquanto `SettlementRules.CustomizerUnlocked` for falso. O bot verifica agora a colocação automática oficial nesse estado, e mantém os gestos/rotação/confirmação quando o customizador está liberado. Não foi antecipado o desbloqueio para satisfazer o teste; a amostra V096 liberada continua testando edição manual.
- V054 também tentava acionar gestão abaixo do recorte sem renovar o scroll no quadro do clique. A checagem de raycast foi mantida: o bot aguarda layout, traz a ação para o viewport como os outros testes de coleção e só então clica. Essa correção permitiu completar equipe, síntese e os três primeiros andares. Para o reforço pago ele usava `PullOnce`, oculto pelo remake da Invocação; passa a usar `SummonPullOne` quando o hub atual existe. Nenhuma permissão, recurso ou RNG foi concedido pelo teste.
- O bot terminou o andar 4 com uma baixa e encontrou o aviso oficial `IselDeathNotice`. Agora reconhece esse aviso pelo botão de preservar memória e fechar, sem restaurar o herói ou eliminar seu registro. O Códice também é aberto pelo acesso persistente **Isel → Códice**, pois `FtueHelp` fica oculto quando existe o assistente compartilhado. A rodada de conta nova em PC concluiu o FTUE por cliques/raycasts, sem atalhos de progresso.

As capturas anteriores não foram sobrescritas. A correção da escala do runner exige cautela ao comparar tamanho físico da tipografia entre Before e Captures; não existe uma baseline quantitativa comparável de CPU/GPU/GC ou ocupação de HUD anterior.

## Revisão final de idiomas

A inspeção das capturas EN/pseudo encontrou botões fixos ainda em português.
O teste anterior verificava recorte, não a identidade do texto traduzido.
Os rótulos agora guardam chaves estáveis e são atualizados no evento de idioma;
os atalhos do tutorial também guardam a chave, para não restaurar o texto da
criação. Contextos atualizam suas projeções sem reconstruir o mundo ou perder
seleção. O teste exige texto correspondente à chave para sete controles e três
ações de construção em PT-BR, EN e pseudo. Condições legadas continuam pelos
serviços de localização existentes; não se declara tradução integral de todos
os interiores antigos.

O fixture de captura foi ajustado para recolher os detalhes antes da próxima
seleção. A segunda rodada de toque não sobrescreve mais a imagem do contexto
compacto com os detalhes deixados abertos pela rodada anterior.

## Contexto compacto e runner após build

A revisão da captura recolhida encontrou uma faixa lateral alta e vazia. O
contexto agora mede o conteúdo ativo e cresce somente ao abrir detalhes/ações,
com scroll e teto de 68% do viewport. Isso altera somente apresentação, sem
esconder ações ou modificar a instalação. A rodada anterior aprovada permanece
nos relatórios; o ajuste de layout exige nova validação de cenas/build.

O build Windows troca o grafo de compilação da Unity e pode remover os arquivos
de resposta do Editor usados pela compilação leve. O runner prepara novamente
o Editor por uma execução Unity protegida quando esses arquivos não existem.
Ele não escreve `Library/` manualmente e não ignora erros ou guardas de memória.

## Isolamento da regressão de Síntese

A auditoria controlada de V095 reproduziu um falso positivo intermitente de
proteção de favoritos: forçar o próximo tick de produção no quadro da confirmação
alterou apenas `lastProductionUtcTicks` das sete instalações do fixture. Nenhum
herói, item ou resultado da síntese mudou. Evidência: `Diagnostics/` e o job
`20261008-085458-V095PlayModeChecks-RunBackgroundAuditBatch` (falha deliberada).
O teste de transação agora suspende somente os dois updaters de relógio da Base
e da agenda, restaurando-os em `finally`; cliques e handlers continuam ativos.
A igualdade estrita do save inteiro permanece. O runtime não foi alterado para
satisfazer o teste; produção/rotação continuam cobertas em seus testes próprios.

## Fora de escopo

Na conferência final, sete capturas individuais estavam vazias: `CaptureAt`
não verificava Graphics quando chamado diretamente, e rodadas headless
sobrescreviam esses resultados com render do dispositivo nulo. O runner agora
aplica o mesmo guard em ambas as entradas. Os PNGs foram preservados em
`Diagnostics/HeadlessNotVisualEvidence`, fora da galeria e das evidências
aprovadas. A rodada gráfica final parou pelo limite de 80% do host durante
V054; não houve retry gráfico, aumento de limites nem encerramento de apps.

Arte do cenário, personagens, terreno, navmesh e rotinas não foram refeitos. Os defeitos artísticos existentes continuam visíveis. Os rótulos 3D legados do cenário ainda têm legibilidade ruim em distância; os rótulos opcionais do HUD não certificam o acabamento desses elementos. Não foi criado histórico permanente de avisos, fila de produção, capacidade fictícia de ouro ou sistema de save paralelo.
