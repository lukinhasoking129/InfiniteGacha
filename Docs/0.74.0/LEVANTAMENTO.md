# Levantamento dos bancos — v0.74.0

Baseline: `checkpoint-pre-v074-compositional-depth` (779dda4/v0.73.0).
Fontes rastreadas, não save pessoal. Os CSVs indicam arquivo/linha/campo:

- `literal-banks-before.csv`: arrays literais explícitos em C#.
- `selection-sites-before.csv`: candidatos Pick/Range/Random, inclusive
  rolagens numéricas. Não são todos bancos de conteúdo.
- `catalog-bank-counts.csv`: arrays em JSON Resources fora da localização,
  incluindo arrays internos e composição nova. Localização não é sorteio.
- `bank-inventory.csv`: classificação e limites combinatórios dos geradores.

O scanner não prova exaustividade semântica: não reconhece todo switch,
ternário, array implícito ou seleção indireta. A inspeção manual abaixo
complementa esses casos. Nenhum número de candidatos equivale ao número
de mecânicas convertidas. IDs não contam como aparência diferente.

## Identidade e conteúdo sorteado

| Sistema / evidência | Banco anterior | Composição nova / limite superior |
|---|---:|---:|
| Pessoa P17, WorldIdentityRules / world-generation-v1 | 8 prenomes × 8 sobrenomes por raça = 64 | 720 palavras × 720 × 8 partículas = 4.147.200 por raça |
| Pessoa anterior ao P17, ProceduralHeroGenerator | 40 masc./40 fem./24 neutros × 40 sobrenomes = 4.160 no agregado | Mesmo dialeto por raça; gênero continua na anatomia, não limita o nome |
| Mundo P17 | 12 × 6 = 72 | 8 títulos × 720 palavras × 8 qualificadores = 46.080 |
| Locais P17 | 12 × 8 = 96 | 720² = 518.400; unicidade dentro do mundo |
| Facções P17 | 8 × 8 = 64 | 8 ordens × 720² = 4.147.200; locais distintos |
| Panteão P17 | 6 | 6 títulos × 720² = 3.110.400 |
| Chefe 20, tower-challenges-v1 | 6 × 6 = 36 nomes | 720² × 6 epítetos = 3.110.400 |
| Nome da Sala de Espera, NexusNamingRules | 10 fallback legado | Mundo composto no save novo; fallback legado preservado |
| WorldGenerationRules anterior ao P17 | 8 × 8 mundos; 6 ameaças | Preservado na migração; produção nova usa P17 v2 |
| Motivação, objetivo, HeroIdentityRules | 6 cada | 8 objetivos × 8 métodos × 8 motivos = 512 cada |
| Hábito / medo, HeroIdentityRules | 8 / 6 | 8 × 8 contextos × 8 métodos = 512; medo 6 × 8 × 8 = 384 |
| Biografia, HeroIdentityRules | Templates por ofício/função; 19 observados no ensaio | Ofício + origem + motivação; não usar quantidade de nomes do dono como diversidade |
| Círculos, HeroRelationshipRules | 5 nomes | 5 × 720² × 8 promessas = 20.736.000 |
| Fusões, SkillCombinationRules | 21 receitas; 15 sinergias; 4 oposições; fallback 7 formas | 27 tags + grupos, 8 formas × 8 cadências × 4 intensidades = 256 por conjunto de tags; 5.376 sobre os 21 pares de referência |
| Perfil de classe, HeroClassRules | 12 famílias, 6 funções, 10 rótulos mágicos; qualificadores de atributo/posição e habilidade | Já composto; fundamentos mantidos. Maior variedade das habilidades alimenta o qualificador; não há classe mecânica nova inventada |
| Relíquia, MemorialRelicRules | 8 tipos; tipo depende do dono | Tipo × 720 palavras × 8 marcas × 8 memórias × 8 promessas; teto 2.949.120 para texto completo |
| Evento, CampaignEventText | Núcleo de template/contexto, uma estrutura por template | 8 sujeitos × 8 verbos × 8 modos = 512 aberturas, sem alterar resultado |
| Item gacha, EquipmentGachaRules | 4 variantes de arma/armadura × 10 epítetos por subtipo | Nome anterior + duas palavras (720²); origem/memória por camadas |
| Item fabricado, EquipmentGachaRules | 4 variantes por arma/armadura, título material e até 5/4 nomes de efeito | Nome próprio + memória; manter o objeto/modelo/efeito real |

Esses são **tetos cartesianos**, não contagem de resultados realmente
alcançáveis. Fonética, correlações entre sorteios, filtros e sinergias reduzem
o espaço. Não apresentar 2²⁷ subconjuntos de tags como habilidades possíveis:
muitos são proibidos ou inalcançáveis. CSV de colisões mede resultados reais.

## Aparência já componível — preservada

`CharacterVisualProfile`: 6 tons de pele, 8 cabelos (paleta), 6 olhos,
10 cortes, 6 rostos, 3 corpos, 6 torsos por coorte civil/combate, 6 inferiores,
3 botas; altura em 100 passos e largura em 100 passos. Uma coorte fixa
gênero/função/raridade tem teto discreto 5.598.720, antes de proporções e
regras de compatibilidade. Equipamentos/armadura e acessórios adicionam
camadas, não incluídas nesse teto. Não são milhões de malhas autorais.

`HeroIdentityRules`/`ProceduralHeroGenerator` ainda têm o perfil legado
6 portes × 8 descrições de cabelo × 6 olhos e paletas 6/8/6/4; fallback só
quando o kit não suporta. Código protegido permanece intocado.

Itens já compõem: 4 materiais por faixa de rank (3 faixas), 6 cores,
6 detalhes, 5 condições, 5 origens, 5 memórias e silhueta por equipamento.
São descritores preexistentes; esta versão não inventa novos materiais
visuais apenas em texto. O renderer ainda reutiliza representantes por
família: esse é um limite artístico real, não resolvido por nomes próprios.

## Categorias mecânicas deliberadamente finitas

Não aumentar por sinônimos que só mascaram a mesma regra:

- Heróis: 8 raças; 6 funções-base; 7 posições de equipe; 16 ofícios civis,
  traits/dominios/aptidões/temperamentos e afinidades existentes.
- Mundo: 3 temas, 4 dificuldades, 6 arquétipos de cidade, 6 de reino,
  6 títulos nobres. Raças/biomas coerentes e pesos originais conservados.
- Torre: 7 biomas, 15 objetivos, 10 arcos, 9 especiais tabelados,
  4 opcionais e 4 armadilhas; mapas já combinam seed/forma/terreno/setores.
  Chefe 20: 4 formas, 4 habilidades e 4 fraquezas, stats/faixas existentes.
- Dungeon: 5 tipos; materiais comuns/raros 15/6; níveis/rotas/data e portais
  são regras. 23 materiais classificados não viram o mesmo material com
  rankings aleatórios.
- Equipamentos: 57 armas/23 armaduras; famílias/rank/qualidade/durabilidade
  e efeitos reais 5 ofensivos/4 defensivos. Consumíveis, receitas/alquimia
  e títulos continuam seus catálogos testáveis, não novas mecânicas.
- Base: 28 construções, anexos/fusões/níveis; 10 atividades de residente
  associadas a destinos reais, não nomes diferentes para a mesma rotina.
- Feitos: 30 títulos e 15 despertares; livros, presentes e pesquisa mantêm
  seus efeitos e preços. Música, vozes/cues e VFX são eventos/tags, não
  conteúdo aleatório fictício. A variação de pitch/clipe já é apresentação.

## Bancos que não são geradores livres

Arrays de abas, idiomas, opções de treino, binds, parâmetros do mixer,
nomes de ossos/meshes, ações e símbolos de minigame são vocabulários/API.
Não devem receber sílabas aleatórias. Minigames já compõem sequências sobre
alfabeto de 6 símbolos; variar o alfabeto não melhora a profundidade.

Os 12 papéis e 8 cenas P17, 6 nomes/5 locais do prólogo, objetivos/arcos
autorais e FTUE são roteiros/coerência, não sorteio de flavor intercambiável.
Papéis resolvem identidade pelo mundo; o núcleo da história continua autoral.
Expandir conteúdo de missões, IA, ofícios e efeitos exigiria outro escopo.
