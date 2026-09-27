# P17 — Mundo por conta

0.55.0 / identidade schema 1 / gerador 1 / Trilha B original.

## Diagnóstico P01

Já existiam `GameSaveData.worldSeed`, nome/dificuldade/raças e perfil v3 em
`WorldGenerationRules`. O audit P01 (`Docs/Audit/CONFORMIDADE.md`) não descrevia
uma WorldIdentity persistida nem um catálogo de papéis nomeados. P17 reutiliza
esse seed e acrescenta identidade explícita; não cria um segundo RNG de campanha.

## Dados e sorteio

`Assets/Resources/Worlds/world-generation-v1.json`: pesos de três temas, quatro
tiers, oito culturas/raças; bancos de nomes de mundo, lugares, facções, títulos
e panteões. JSON dentro de Resources funciona offline em PC/mobile, sem acesso
a caminhos de StreamingAssets em runtime. Reflection do loader tem `link.xml`.

- Mundo: 12 prefixos × 6 qualificadores originais.
- Cidade, ponte, reino e praça: 12 × 8; quatro nomes distintos por mundo.
- Três facções: 8 × 8; nomes não se repetem dentro do mundo.
- Seis panteões e seis títulos originais.
- Seis arquétipos originais de cidade e seis de reino (IDs persistidos para
  futuras variações de ambientação; não novas mecânicas de governo).
- Cada cultura tem bancos próprios de prenomes e famílias, e peso de raça.
- Temas filtram as raças compatíveis e os biomas; os pesos operam dentro desse
  subconjunto. O sobrevivente inicial permanece humano para o kit aprovado.
- Altura/roupa/retrato continuam usando o seed visual individual existente.

Tema Âmbar/Jardins (40): humanos, veirinos, granitinos e vélicos;
floresta/planalto. Aurora de Ferro (35): humanos, peloritas, granitinos e
cineritas; ruínas/planalto. Véu das Marés (25): humanos, vélicos, brasinos e
ecos-vivos; pântano/floresta. Esses são aliases originais dos tipos internos
existentes, não novos modelos de raça. A paleta sugerida é persistida para o
pipeline de ambientes; o diálogo já a usa na moldura.

`WorldIdentityRules.Generate(seed)` usa `DeterministicRandom(seed ^ salt)` local.
Não lê hora, idioma, Unity Random nem posição da câmera; não altera randomState.
`InitializeNew` persiste o resultado apenas na criação de conta nova. Carregar
não reexecuta sorteios para uma identidade válida. Futuro schema é preservado
e fica inativo, sem reroll silencioso. Alterar bancos exige generatorVersion e
migração explícita; não mudar o mundo existente por reload do catálogo.
Briefings novos resolvem facção e panteão do mundo. A missão leva uma chave
versionada/seed no campo já serializado. Preservar o catálogo v1 para replays ao
criar v2, não substituir seus bancos. Texto persistido é PT-BR mesmo com UI EN.

## Compatibilidade

Save permanece formato 41. Campos adicionais têm marcador próprio de versão.
Campanhas anteriores recebem uma identidade **legada**, retendo seu nome,
dificuldade, elenco, economia e registros. Não recebem os novos papéis/cenas
automaticamente: seria uma alteração de história e potencialmente de replays.
Todos os registros de andar atuais continuam imutáveis. Nenhum save é apagado.
Somente contas realmente novas recebem o mundo original completo.

## Papéis nomeados

`named-roles-v1.json` separa função narrativa e assinatura da identidade resolvida.
`WorldNamedHeroRules.Resolve` usa seed do mundo + hash estável do papel. Nome,
cultura e raça variam; classe, atributos de template, arco, gênero/persona e
slots `role/<id>` são estáveis. Destaque roda pelo arco da Torre, com offset da
conta. Sorteio dentro da mesma raridade: tabelas e garantia 300 continuam intactas.
Magos não são introduzidos pelo destaque se o sorteio original não era mágico.
O painel explica a elegibilidade; a porcentagem de destaque não é uma taxa
adicional de magia. IDs de prévia incluem seed para separar cache de retratos.

## Editor

Menu **Infinite Gacha > Worlds > Seed inspector**: seed → Validate + generate.
Inspecione JSON e os 12 papéis, sem substituir save. **Validate content** valida
schemas, IDs, pesos/faixas, referências, textos PT/EN, nomes suficientes,
coerência raça/tema/bioma, gatilhos, escolhas e ciclos de pré-requisitos.
O mesmo validador bloqueia qualquer build com conteúdo inválido.

JSONs de worlds e Story são source of truth; textos em Localization/pt-BR.json.
Adicionar categoria/efeito estrutural novo ainda exige código: o schema não é
um interpretador arbitrário. Novos módulos de arte devem usar slots e ser
solicitados em Docs/Requests (pastas de gráficos protegidas).
