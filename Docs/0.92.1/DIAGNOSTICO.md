# Inventário — revisão v0.92.1

## Causas confirmadas no código

- `ItemInventoryView.Collection.Reflow` usava o maior nome/localização de todo
  o estoque para aumentar todas as células: um outlier criava cartões altos.
- `AnimeUiPolish` não excluía `ItemInventoryView`: a apresentação local recebia
  novamente molduras ciano, acentos e estilos globais, apagando sua hierarquia.
- Três faixas permanentes de controles e rótulos redundantes consumiam a área
  útil. Ações principais ficavam dentro do conteúdo rolável do resumo.
- Ícones geométricos distinguiam famílias, mas não comunicavam materiais,
  volume ou acabamento. Todos os bônus, inclusive zero, disputavam atenção.
- Na primeira captura nova, a importação incompleta do atlas resultou em
  textura sem RGB útil. Importador explícito Default/RGBA32/alpha de entrada
  corrige a causa, não uma troca de cor. As capturas dessa tentativa não foram
  tratadas como aprovação visual.
- Mínimos de altura das faixas e do campo de busca eram calculados na escala
  inicial do Canvas e não atualizados ao mudar escala/resolução. Corrigido
  junto com os botões, sem reduzir alvo de toque para esconder o problema.
- O adaptador global LocalizedCanvas reaplicava escala de fonte e pseudo-texto
  à UI já localizada. Inventário passa a controlar seu texto; adaptador mantém
  paleta. Setas literais e fonte 150% possuem checks específicos. Rótulo Detalhes
  encurtado para evitar quebra de uma palavra na ação fixa em fonte ampliada.

## Correções de apresentação

Grade com proporção limitada e nomes de duas linhas abreviados explicitamente;
nome completo no resumo/ficha. O sufixo de autoria entre «» permanece nos dados
e nos detalhes, não na célula. Seleção destacada com contorno único, placas
discretas, rank legível e proprietário compacto. Grupo padrão sem agrupamento;
escolhas anteriormente salvas de agrupamento não são resetadas.

Duas faixas permanentes: abas/contagem/ações e busca/escopo/filtros/ordem/visualização.
Etiquetas só com filtros ativos. Paginação acessível no rodapé. Resumo mais
estreito, atributos não nulos em blocos, condição em seção própria, efeitos
expandidos por ação explícita e detalhes/comparação fixados no rodapé.

Dois atlas compartilhados de 46 ilustrações originais geradas por imagem, recortados
por UV, sem câmera, RenderTexture ou modelo por célula. Não representa todas
as 57 variantes individuais: a identificação específica continua no nome e
nos detalhes. Não simula a ferrugem/elemento real; essa limitação é sinalizada.
O atlas complementar diferencia carne, escama, madeira viva, fibra, essência,
lingotes, pedras elementais e de progressão, sem atribuir receitas/ranks novos.

## Princípios das referências

- Genshin: densidade da grade, silhueta do objeto e rank separados da consulta
  longa. [Captura comunitária do jogo](https://www.hoyolab.com/article/27128157).
- FFXIV: comparação contextual antes de trocar, não um índice inventado de
  poder. [Guia oficial](https://na.finalfantasyxiv.com/uiguide/equipment/equipment-compare/equipment_compare.html).
- Honkai: identidade → atributos → efeitos → ações. A página comunitária citada
  anteriormente não pôde ser inspecionada nesta rodada; não é prova visual nova.
- GW2: estoque de materiais separado das instâncias de equipamento. Sem copiar
  arte/interface. O [artigo oficial sobre a carteira](https://www.guildwars2.com/en/news/updating-your-wallet/)
  reforça consulta compacta, filtrável e junto ao inventário; princípio aplicado
  à consulta do estoque, sem importar suas regras de moeda ou depender de hover.
  A wiki de armazenamento retornou 403; não é uma captura visual validada.
  HoYoWiki respondeu como página dinâmica sem conteúdo inspecionável; catálogo
  de navegador não foi apresentado como captura do inventário dentro do jogo.

Captura anterior fornecida pelo dono: `Captures/Before-User-v0920.png`.
É uma referência real do problema, não um benchmark controlado da versão anterior.

Nenhuma regra de inventário, recuperação de mortos, rank, economia ou combate
foi alterada intencionalmente. O escopo é apresentação/consulta.
