# v0.74.0 — Composição determinística

## Escopo e compatibilidade

Novas pessoas, objetos e identidades recebem componentes versionados, não
apenas um índice de uma lista maior. `Content/v1/composition.json` é original,
offline, validado antes do build e acompanhado por chaves PT-BR/EN.
Não há pacote, download, reflexão ou geração de código no runtime.

O formato de save continua 46. Campos opcionais têm versão zero quando
ausentes. `Upgrade` não instala composição em heróis/equipamentos/relíquias
já criados, não renomeia mundos e não reconstrói cartas existentes.
Um novo mundo usa `WorldIdentity.generatorVersion=2`; a identidade anterior
continua em 1. Novas invocações no jogo usam composição, inclusive em saves
antigos. Os heróis antigos conservam o algoritmo de fusão de sua coorte:
não há migração silenciosa de suas habilidades ou curvas.

Os APIs de geração têm argumento explícito para a composição. Seus defaults
históricos são preservados para ferramentas/replays que reproduzem a geração
v1; os entrypoints de produção optam pela versão nova. `SimulationContext`
identifica explicitamente a coorte histórica ou nova. Os dados antigos não
foram sobrescritos. Um futuro gerador deve ganhar nova versão, não mudar v1.

## Canais independentes

`DeterministicRandom(seed ^ Hash("composition-v1/" + domínio))` fornece canais
separados para pessoa, personalidade, mundo, grupo, habilidade, relíquia e
objeto. Não usa hora, ordem de abertura de telas, idioma, UnityEngine.Random
ou RNG da campanha. Sementes derivadas de IDs garantem identidade, mas IDs
não entram na contagem de variedade visual dos relatórios.

O gerador original roda primeiro, consumindo exatamente os mesmos sorteios
de raridade, atributos, potencial, equipamento e relações. A composição
modifica identidade/apresentação e, em habilidades novas, acrescenta os
modificadores explicitamente documentados. Não modifica tabelas de gacha,
custos, dificuldade, probabilidade de vínculos ou estoque preexistente.

## Pessoas e mundo

- Oito dialetos por raça: ataque silábico + vogal + terminação; dois vocábulos
  e partícula familiar. Não é uma simulação linguística completa.
- Busca determinística de nome livre no inventário; falha explícita em
  esgotamento, sem sufixos numéricos. Papéis nomeados/banner preservam a
  identidade canônica daquele papel no mundo e podem reaparecer por design.
- Objetivo/método/motivo, hábito/contexto/método e medo/contexto/método.
  IDs das peças da personalidade são persistidos, permitindo renderização
  PT-BR/EN sem regravar os textos fonte. Histórias autorais de papéis nomeados
  não são substituídas pelo texto civil genérico.
- Mundo/título/qualificador, locais, facções e panteão recebem nomes
  compostos. Tema, raças permitidas, pesos e tier permanecem os originais.
- Chefes 20 ainda não gerados em mundos v2 recebem nome fonético + epíteto;
  um chefe já persistido nunca é renomeado. Forma, stats, habilidades e
  fraquezas continuam no sorteio original.
- Círculo social ganha local e promessa, mantendo ID, vínculos e bônus.

## Habilidades

Em heróis novos, a fusão usa tags de equipamento, efeito, elemento e grupo,
não a preferência por 21 pares nomeados. A oposição explícita sempre vence
a sinergia. Famílias de arma mutuamente exclusivas não se fundem. Há relações
entre grupos (arma/técnica/guarda; magia/elemento/mente), além das sinergias
e fundamentos existentes.

As duas fontes são consumidas. Assinatura de folhas ordenadas e ancestrais
impede reaprender a mesma base, absorção duplicada e recursão infinita.
Profundidade máxima 3 e capacidade por estrelas continuam respeitadas.
Forma, cadência e intensidade vêm de canais locais; nome limitado a dois
conceitos prioritários, sem concatenação recursiva do nome inteiro.

O payload persistido contém valores, tags e requisitos. Ataque/defesa/foco
recebem 2–5 pontos no nível 1 somente nos eixos presentes nos fundamentos;
escala limitada ao nível 10; alcance até 0,32 m, velocidade passiva até
0,08 m/s e multiplicador de intervalo 0,9625–0,9975. Não são novos elementos
de dano: fogo/água nomeiam fundamentos existentes, não prometem VFX ou dano
elemental novo por si só.

Passivas afetam `HeroCombatStats` somente com equipamento compatível.
Ativas mantêm a ação da função, recursos e cooldown: ataque/foco reforçam
ações que os usam; alcance amplia área; defesa prolonga proteção do
Defensor, limitada a +2 s. Não há defesa contínua de uma ativa. Os atributos
temporários são restaurados em `finally`. Efeitos mentais assimilados e
duração/efeito posterior são preservados quando presentes.

Há equivalências mecânicas: dois nomes diferentes podem dar os mesmos bônus.
O relatório mede isso separadamente. Não se promete uma regra inédita para
cada rótulo ou infinitude matemática. Balanceamento da coorte nova ainda
precisa de playtest humano, além dos testes dos efeitos.

## Relíquias, equipamentos e eventos

Relíquia mantém o objeto apropriado ao ofício/personalidade/arma, adicionando
palavra, marca, memória e promessa. Modelos 3D novos de relíquias não foram
produzidos. Item recebe nome próprio e memória sem inventar material/forma
que o renderer não tem; qualidade, rank, bônus, descrição e efeito especial
originais permanecem. Resultado da fabricação usa o mesmo nome do estoque.

Eventos conservam o núcleo P17 com contexto real e acrescentam uma abertura
componível apenas na projeção de apresentação de mundos novos. Combate
continua conciso. Mesma mensagem/contexto repete a mesma abertura por
determinismo; não há sorteio a cada repaint nem regravação de logs/replays.
Isso é variação de redação, não 512 acontecimentos diferentes.

Nome próprio de item combina dois vocábulos, não apenas um: a primeira
medição encontrou somente 720 nomes em 5.000 espadas D de mesma base.
Esse refinamento foi feito antes de congelar a versão do gerador publicado.

## Arte e apresentação

O kit existente já compõe rosto, corpo, cabelo, partes de roupa, paleta e
proporção. Foi medido e reaproveitado; nenhum caminho protegido foi editado.
Não foram gerados modelos, animações, texturas ou paletas extras nesta versão.
A descrição física consulta o perfil modular, sem sortear cabelo/olhos
independentemente. Ajustes raciais de cor internos ao factory ainda precisam
de API pública do agente de gráficos: ver o pedido em `Docs/Requests/`.

Nenhum gesto ou botão novo foi exigido. Mouse/toque continuam nos entrypoints
existentes. Textos mais variados/longos precisam de QA visual posterior:
capturas, truncamento e dispositivo não foram validados enquanto os testes
gráficos permanecem suspensos.
