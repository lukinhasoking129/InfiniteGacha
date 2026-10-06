# REMAKE 01 — diagnóstico por código e comparação estrutural

Implementação anterior preservada em `dccb173` e no método
`BuildHeroesLegacy`, somente acessível com flag de validação
`-infiniteGachaValidation -roster91Baseline`. Produção usa HeroRosterView.
Não há captura inicial nova: host a 88% com sessões Unity abertas; dono
autorizou implementação/validação parcial. O abaixo não é inspeção visual
do executável e não substitui antes/depois por imagem.

| Antes, confirmado no código | Implementação nova |
| --- | --- |
| Lista em páginas de 8; cada refresh destrói/recria linhas | Scroll contínuo, pool dos elementos no viewport |
| Função/raça/ordenação cíclicas | Menus de seleção direta e filtros combináveis |
| Favorito, detalhes e adicionar repetidos em cada linha | Carta selecionável; ações no resumo |
| Stats/descrição/equipe/condições concentrados na linha | Nome/estrelas/nível/classe/função/equipe; restante na consulta |
| Busca também por classe/origem, sem normalizar acentos | Busca de nome sem acentos; classe/raça/arma em filtros explícitos |
| Consulta somente ficha completa, página reconstruída em updates | Consulta lateral/modal; ficha completa mantém contexto |
| Sem opções persistentes da coleção | Modos/tamanhos/grupos/campos e visualizações nomeadas |
| Polimento global trata elementos da coleção | Tema na criação, roster excluído dos observers/polimento |

As seções por equipe e o uso de PNG fixo **já existiam** na v0.68; não foram
recriados como regras novas. Mantidos e integrados à estrutura nova. O kit
modular atual continua sendo a origem da prévia e da captura existente.

Funções mantidas: favoritos/proteção, adicionar/remover equipe, funções,
liderança e sugestões; equipamentos/habilidades/feitos/relações na ficha;
mortos continuam fora, acesso pelo Salão conforme regra existente.

Riscos concretos encontrados na revisão: atualização do resumo móvel oculto,
referência da prévia após fechar ficha, retrato esticado, sugestão enviada ao
texto da aba Equipe oculta e testes procurando botões dentro de cartas que
agora só selecionam. Corrigidos no código; execução final ainda pendente.

Ordem de invocação não é confiável para toda a coleção (histórico de 100).
O índice do inventário não foi rebatizado como ordem de invocação. Nenhum
índice sintético de poder, regra nova de equipes ou requisito de progressão.
