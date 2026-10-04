# Retorno offline — arquitetura e conteúdo v0.76.0

## Separação de responsabilidades

ReturnRules faz transações explícitas ao abrir/iniciar/encerrar atividades;
ReturnHubUI só apresenta/recolhe. O catálogo em Resources/Content/v1 funciona
offline, sem leitura de StreamingAssets ou geração de código em runtime.
ReturnTelemetryListener escuta structs do GameEventBus: não altera RNG,
contadores de missão ou resultados. Não há assinante de apresentação fazendo
regras de jogo. Relações, classes, invocação, mortes e combate não mudaram.

As missões da Agenda são metas de atividades já existentes, não novos mapas.
O contrato diário de combate continua separado da dungeon de coleta diária
e da masmorra semanal. Dois objetivos do banco de três são sorteados para
cada dia/semana; sorteio usa DeterministicRandom LOCAL worldSeed+data. Reabrir,
exportar, trocar idioma ou tocar botões não consome randomState da campanha.

## Tempo e persistência

Dia UTC, semana começando segunda. IDungeonClock existente é reutilizado e
injetável. High-water do módulo e das dungeons impede rollback; não garante
integridade absoluta de hora offline. Login é visita recolhida conscientemente:
sete slots de recompensa, sequência interrompida por dia sem recolhimento.
Metas não recolhidas expiram na troca do período (avisado na UI).

returnLoop.rulesVersion = 1 é aditivo, formato externo do save continua 46.
Instalado em carga/criação real ou cenário de conta nova do runner, não nos
fixtures legados da simulação. Não rebaixa itens, recalcula heróis, descarta
equipes/replays, muda seed ou reseta moeda. Saves futuros desconhecidos
permanecem protegidos contra downgrade.

O contrato concluído na campanha legada é considerado usado no dia UTC de
migração. Missão legada em voo conserva seu run/snapshot; quando concluir,
não rende crédito retroativo da Agenda. Missões novas registram no save
dia/semana/número da entrada. Encerrar no outro dia não usa as metas novas.
O andar do contrato fica fixado no primeiro acesso elegível daquele dia.

Recolhimentos validam capacidade antes de marcar claimed. Nada é perdido
silenciosamente por armazém cheio; a mensagem recomenda liberar espaço.
Eventos e marcos do Códice são únicos, completados continuam recolhíveis.

## Códice e metas

O journal existente é fonte única de heróis, equipamentos e materiais vistos;
adicionamos IDs por arquétipo/variante/montaria para monstros, número para
andares e ID do feito desbloqueado. Sem gerar novo andar nem revelar objetivo
oculto. Registros sobrevivem ao consumo do material/perda do herói. Paginação
de 12 entradas evita criar a coleção inteira de GameObjects numa tela.

Metas do Nexus consultam TowerRules, NexusBuildingCatalog, SettlementRules
e o level cap já existente. Não simulam economia para prometer data de avanço.

## Adicionar evento por dados

Em Assets/Resources/Content/v1/return-loop.json, acrescente um objeto events
com id estável, nameKey/bodyKey PT/EN, trigger (tower/contract/gather),
startFloor/endFloor, target e reward (gems/gold/materials). Cada conta mantém
progresso/recolhimento por ID. As janelas são faixas da progressão da Torre,
não campanhas remotas nem data de marketing. Não reutilize IDs para outro
evento. O build falha se IDs/referências/faixas/recompensas forem inválidos.

Exemplo original: arc-one-supply, andares 5–10, três vitórias nessa faixa,
5 gemas/300 ouro/16 materiais; nenhum buff ou mudança de lógica de combate.

## Métricas e exportação

Consentimento desligado por padrão e compartilhado com a opção do FTUE.
Eventos: floor_entered/cleared/failed, hero_death, gems_spent, ftue. GemSpent
é emitido após débitos reais de invocação, loja, construção/upgrade e pesquisa.
Não contém nome, ID de herói/save ou identificador de aparelho. Datas UTC,
andar, quantidade e origem da ação são locais. Replay/QA testMode excluídos.
Sem recuperar histórico anterior ao consentimento. No máximo 2.000 linhas;
as mais antigas saem primeiro. Revogar remove métricas do save/FTUE.

Exportação explícita cria local-metrics-<data>-<nonce>.csv em Exports no
Application.persistentDataPath. Windows normal: LocalLow/DefaultCompany/
InfiniteGacha/Exports. Não apaga exportações anteriores. Falhas de IO são
mensagem, não crash. No mobile não foi implementado compartilhamento nativo;
o CSV existe no sandbox quando suportado, acesso externo não certificado.

## UI

Reutiliza tema/painel/botão/safe-area existentes; linhas com LayoutGroup,
scroll e paginação. Não introduz varredura global de polimento ou assets.
Modal bloqueia seleção/câmera do Nexus através de BlocksWorldInput. Metas
desaparecem durante outros overlays, tutorial, cerimônia ou combate.
Capturas/checks medem alvos de pelo menos 48 pixels nas cinco resoluções;
reutiliza cálculo de densidade para linhas touch. Não confundir pixel do
runner com certificação de dp/pt em aparelho.
