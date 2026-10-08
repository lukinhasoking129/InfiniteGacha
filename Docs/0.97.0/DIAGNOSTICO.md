# REMAKE 06 — diagnóstico e preservação

Data: 08/10/2026. Branch: `feat/combat-shop-remake-v0970`.
Checkpoint: `checkpoint-before-combat-shop-v0970` (v0.96.1).

## Antes

`NexusCombatShopUI.cs` tinha um único scroll com 11 livros e oito presentes,
setas para percorrer todos os heróis por índice, compra por botão em cada
linha e reconstrução de todas as entradas após cada operação. A descrição
era comprimida por best-fit até fonte 9. Aprendidos e presentes únicos
recebidos mudavam o rótulo, mas mantinham o comando de compra conectado.

A compra de livro ensina imediatamente, sem item físico. A oferta compra
antes de decidir a aceitação: recusa também é sucesso da operação e gasta
ouro. Seis presentes são sociais/repetíveis; dois são funcionais/únicos.
Esses comportamentos são preservados. CombatShop está aposentado como
construção no catálogo; a loja continua sendo menu.

## Depois — implementação

Abas separadas; consulta antes da ação; destinatário explícito por ID;
seletor direto de vivos com busca/equipe/estrelas/classe/função; produtos
criados uma vez e atualizados sem reconstruir o catálogo em cada seleção.
Grade/lista, tamanho, categorias, campos secundários e filtros/ordem/scroll
independentes por aba. Retratos persistentes e glifos vetoriais originais;
nenhum modelo/RenderTexture por produto ou candidato.

Confirmação vinculada ao produto/herói/estado revisados. Gemas mostram
saldo antes/depois. Presentes avisam sobre recusa sem restituição. O comando
oficial é revalidado e só executado uma vez; cancelamento não chama regras.
Resultado por snapshots e aceitação estruturada, sem interpretar a mensagem
portuguesa. Salvar ocorre antes do painel de resultado. Não há novo histórico
de compras, previsão de aceitação, estoque de livros ou mecanismo comercial.

Queries que chamam Ensure/UpgradeHero usam uma cópia isolada. Preferências
só persistem como apresentação, não como transação autorizada. Trocar um
estado relevante invalida a confirmação; um produto que deixa o filtro é
desselecionado, sem selecionar outro automaticamente. Scroll é preservado
como posição normalizada, limitada pela nova extensão do conteúdo.

## Lacunas preexistentes — sem criar gameplay neste remake

| Livro | Efeito anunciado no catálogo antigo | Aplicação encontrada |
| --- | --- | --- |
| Hipismo | Conduzir montaria | Velocidade/energia em MissionSimulation.Navigation e experiência em CampaignRules |
| Compostura | Sanidade/foco | MissionMentalRules e integração de unidades |
| Resistência à Dor | Penalidade de lesão | MissionMentalRules e regras de lesões |
| Rastreamento de Caça | Carne extra a cada duas presas | FeatRules.Combat + MissionSimulation.Combat |
| Extração Criteriosa | Material extra a cada três coletas | FeatRules.Combat + DailyDungeonRules |
| Primeiros Socorros | Estabilizar aliados | Nenhum consumidor específico identificado |
| Cartografia | Reconhecimento/retorno seguro | Nenhum consumidor específico identificado |
| Natação | Travessia de água | Nenhum consumidor específico identificado |
| Culinária de Acampamento | Moral/recuperação | Nenhum consumidor específico identificado |
| Linguagem de Sinais | Ordens sem voz | Nenhum consumidor específico identificado |
| Domínio de Cordas | Resgate/escalada/transporte | Nenhum consumidor específico identificado |

Os seis últimos continuam ensinando a habilidade pela regra oficial. A nova
consulta informa a lacuna mecânica; não promete benefício inexistente.
Descrição comercial não foi usada como prova de aplicação. Nenhuma fórmula,
preço, chance, raridade, capacidade ou conteúdo do catálogo foi alterado.

## Captura anterior

A tentativa real antes das alterações foi interrompida pelo guarda a 81%
de memória comprometida, antes de produzir PNG. Evidência em
`HostChecks/20261008-113022-V097PlayModeChecks-RunBaselineBatch/result.json`.
Não há captura anterior atual certificada. Capturas históricas não são
substituídas nem apresentadas como a tela anterior desta versão.

Veja CHECKLIST.md para o estado final medido.
