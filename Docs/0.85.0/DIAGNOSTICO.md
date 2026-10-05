# v0.85.0 — ordenação de popups

## Causa encontrada

A interface misturava ordem de irmãos com `Canvas.overrideSorting` e números
fixos. `SetAsLastSibling` só resolve irmãos dentro da mesma ordem de desenho;
não supera um Canvas com prioridade maior. O problema não é falta de material
nem mudança das regras de inventário.

Na base 814633b:

| Caminho | Ordenação anterior | Consequência |
| --- | --- | --- |
| Itens → equipamento → Detalhes | `EquipmentDetailsUI.Show`: sem Canvas próprio, só último irmão | Continua abaixo de painéis com overrideSorting |
| Cerimônia → item → Detalhes | `ShowFromSummon`: Canvas 350 criado apenas nessa entrada | Diferente da entrada do inventário; abaixo de seletores/gestores superiores |
| Heróis/base → ficha | `HeroPreviewPanel`: Canvas 200 | Fica abaixo de treino 240, combate 300 e gestores 900+ |
| Cerimônia → herói → ficha | Mesmo painel, temporariamente 350 | Ficha não acompanha a ordem da tela que a abriu |
| Ficha → trocar equipamento → confirmação | Seletor 380; confirmação só irmão | Um novo popup de prioridade maior pode cobrir os dois |
| Configurações no jogo | Canvas 500 | Pode ficar atrás de Dormitório 920, Progressão 930 ou Dungeons 940 |

Também havia Images de fundo no mesmo objeto do Canvas de override. A correção
move o bloqueador gráfico para **dentro** desse Canvas e deixa o Image antigo
desativado. Assim fundo, conteúdo e GraphicRaycaster compartilham a camada.
Preserva cor/material/sprite/contorno, sem trocar shader ou editar arte.

**Limite de reprodução:** executado o teste numérico dos conflitos de ordem
(quatro cenários legados), não uma reprodução gráfica no Unity. A inspeção de
fonte confirma as entradas acima; imagem/click real ainda precisam do runner.
Não há screenshot “antes” nova nesta versão.

## Solução

`UiPopupLayer` é uma camada de apresentação compartilhada. Na abertura:

1. Cria/reutiliza Canvas com overrideSorting e GraphicRaycaster próprios.
2. Usa fundo filho, abaixo do conteúdo e com raycast ativo.
3. Inspeciona somente os Canvas **ativos no mesmo rootCanvas de UI**, respeita
   a prioridade da sorting layer e escolhe ordem maior que a dos demais.
4. Ignora descendentes próprios para não colocar o pai acima de uma confirmação
   filha. Último irmão desempata dentro da hierarquia; não é a correção sozinho.
5. Na desativação, elimina o high-water de ordem. Refresh de um popup já no topo
   não incrementa a prioridade; fechar e reabrir não acumula ordem infinitamente.

Não há Update, polling periódico, alteração de save, RNG ou tempo lógico.
Varredura é na abertura/mudança explícita de foco. Não compacta/renumera os
Canvas das telas de origem. Os componentes nativos de fundo antigos permanecem
desativados, sem apagar referências serializadas das cenas.

Para novos popups: `UiPopupLayer.Show(root)`. Para o builder compartilhado:
`SummonUiElements.Modal` já instala a camada. Não escreva sortingOrder depois.
Painéis aninhados preservam parent/âncoras/safe area. Canvas de mundo/VFX e
outros rootCanvas não são varridos: este serviço não reordena a cena 3D.
Reserve a banda 1000+ para popups; ordens 32767 pré-ocupadas são erro explícito
de configuração, não overflow silencioso. A árvore atual vai até 960 antes da
camada de popups. Não foi medido custo de render/SetPass nesta revisão.

## Auditoria de outras telas

| Família auditada | Ajuste / tratamento |
| --- | --- |
| Arma e armadura, inventário/resultado | Todas as entradas usam `Show` compartilhado; bloqueador ocupa tela inteira |
| Ficha de herói, lista/base/resultado | Mesma camada, sem rebaixar para 200/350; fechamento da cerimônia conserva escopo |
| Seletor e comparação de equipamento | Ordem acima da ficha e confirmação acima do seletor |
| Exigências individuais/equipe | Camada comum; Backdrop filho existente preservado |
| Sugestão do líder | Modal compartilhado, sem override 350 após criar |
| Treino, pesquisa, trabalhadores | Abertura comum em vez de apenas último irmão |
| Fabricação, confirmação, minigame | Camada na abertura, inclusive minigame chamado pela Alquimia |
| Alquimia e sua confirmação | Camadas próprias acima do painel de origem |
| Recursos/materiais e arquivo de replays | Abertura comum |
| Cerimônias e confirmação de gemas | Builder comum; confirmações acima do resultado, sem mudar gasto/roll |
| Isel/Códice, FTUE, diálogo, Agenda, ritual | Builder comum; removidas atribuições fixas depois da criação |
| Configurações no jogo | Camada acima de qualquer gestor aberto; fundo não é ocultado junto com menu inicial |
| Memórias, dormitórios, progressão, dungeons | Também levantados na abertura; não ficam atrás de outro popup ativo |
| Aviso de morte e demolição | Abertura comum; regras/condições originais preservadas |
| Combate/briefing, toasts, avisos de skill, balões de áudio | São HUD/avisos, não modal de detalhes; suas prioridades originais preservadas. Detalhes ficam acima |

O alcance auditado é fonte/entradas existentes, não certificação de toda a UI.
O teste PlayMode preparado cobre arma, armadura, herói, confirmação de troca,
capacidade, Configurações e duas cerimônias, incluindo raycasts mouse/toque.
Veja CHECKLIST e TESTES para distinguir executado de preparado.
