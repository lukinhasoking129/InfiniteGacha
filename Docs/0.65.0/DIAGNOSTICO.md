# Diagnóstico P24/P25 — antes da implementação

P00 aplicado: AGENTS.md, README, release v0.64, checklist/direção visual,
DOCX de mecânicas e auditoria lidos. Branch `feat/cerimonias-herois-equipamentos`;
tag anterior `checkpoint/summon-refinement-before-20260930`. Save externo 46.

## O que já existia

`SummonCeremony.cs` e `GachaUI.SummonExperience.cs` lidos integralmente.
Portal vetorial, silhueta RenderTexture, aproximação de câmera, duração por
estrela, revelação de nome/classe/estrelas, carta girando, frente fixa/verso
3D, fileira x10, pular tudo, foco no melhor e aviso de relações já existem.
P12 já roteia `SummonPresentationCue` para áudio por raridade. Não se trata
de criar tudo novamente. Faltavam repetir com confirmação, ficha completa
no resultado e um fluxo equivalente de equipamento.

Prévia: `PreviewRenderer.CreateHeroPreview` → `ProceduralAvatarFactory.Build`
→ `ModularCharacterFactory.TryBuild`. P23 cobre oito raças; combat units
montadas usam a variante já existente. Não alteramos fábricas/arte protegidas.

## Magenta: causa reproduzida

URP está ativo (o preâmbulo descreve a situação histórica Built-in). Material
`Default-Material`/shader `Standard` no renderer `Ground` da cena
`Assets/Scenes/GachaDemo.unity:699` não foi convertido na migração URP.
`Shader.isSupported=true` NÃO comprova compatibilidade SRP: o pipeline tag
desse material é vazio, em contraste com `UniversalPipeline` dos materiais
de personagem. A câmera principal renderiza o chão como magenta.

Prova: `Baseline-20260930-201643/SceneBackground.png` registra 490.868 pixels
magenta em 1.049.088. As capturas de portal/herói/carta examinadas não tinham
magenta (0 pixels); seus shaders são UI/Default/ManhwaCharacterURP válidos.
Essa é uma causa confirmada do fundo da cena, não uma afirmação de que
toda possível tela rosa no computador do dono provém dela.

Correção: referência serializada do renderer para `SummonStageGround.mat`,
com shader toon URP existente e incluído nos Resources; não mascarar a
falha trocando apenas a cor do shader Standard. O chão legado é partilhado
pela câmera principal atrás de todas as abas; portal e personagens não
usam esse material. Comparação equivalente deve ser repetida após a correção.

## Segurança e limites

Baseline real em PlayMode passou/compilou sem erros C#. `game-dev` e adaptador
não disponíveis: habilidade de diagnóstico visual orientou recorte/material
e evidência, mas nenhum bundle selado desse CLI foi produzido. Usamos runner
Unity existente, sequencial, dois workers, reserva de RAM e limite por processo.
Não repetimos benchmark pesado e não afirmamos ter resolvido a tela azul.
Não há pacote/asset externo, RNG de apresentação consumindo RNG da campanha,
nem acesso de escrita ao save pessoal.

## Resultado da correção e revisão final

`Captures-20261001-111354/SceneBackground-Corrected.txt` confirma
`SummonStageGroundURP` → `InfiniteGacha/AnimeToonURP` → `UniversalPipeline`;
mesma câmera/recorte: **0 pixels magenta** (antes 490.868).
Material associado somente ao Ground da cena principal, que é partilhado
pela câmera atrás das abas; shaders de cartas/portal/personagens não mudaram.

Primeira rodada teve um clique de equipamento bloqueado imediatamente após
trocar a aba/restaurar a câmera de captura. Um frame para estabilizar layout
resolveu o runner; nenhuma regra de jogo foi alterada para fazê-lo passar.
Auditoria inicialmente selecionava uma camada superior vazia; o runner final
seleciona explicitamente os modais em teste e usa viewport, não `cull` do Canvas,
para contar controles. Não usamos essa primeira rodada como aprovação visual.

Revisão de imagem revelou também que o tema global transformava o botão
transparente sobre o ícone em placa opaca. A área do ícone passou a usar
`IPointerClickHandler` (mouse/toque); o botão Detalhes continua acessível por
teclado. Captura final mostra o equipamento. Resultado unitário centralizado.

Rodada final: **1.633 verificações / 79 PNGs**, com heróis ★1/★5, itens F/S,
detalhes/retorno, ×10, três repetições por fluxo, saldo/cancelamento e confirmação
duplicada. Queda na contagem frente a 1.977 é esperada: removemos o botão
transparente redundante que mascarava o ícone, e os pares de sobreposição
avaliados diminuíram. As duas galerias anteriores ficam como candidatos,
mas somente `Captures-20261001-111354` é a revisão final.

Teste geométrico cobre controles visíveis dos modais, mínimo de 48 unidades
lógicas e interseções de botões; texto em ScrollRect deliberadamente excluído.
Não é certificação de todas as telas, densidade física ou safe area de aparelho.
