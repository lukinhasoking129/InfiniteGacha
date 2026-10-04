# v0.74.0 — Profundidade por composição

Branch `feat/compositional-depth`; checkpoint anterior
`checkpoint-pre-v074-compositional-depth` (779dda4/v0.73.0).
Nenhum checkpoint/ZIP anterior sobrescrito. Alterações preexistentes de
InputManager e capturas/documentos de outras versões não pertencem à entrega.

## Mudanças

- Fonética por raça, partículas e busca de nome livre; personalidade por
  objetivo/método/motivo/contexto, com componentes persistidos e PT-BR/EN.
- Nomes de mundo/local/facção/panteão e chefe ainda não gerado em mundos v2.
  Temas, pesos, stats e dificuldade não são rerrolados. Papéis preservados.
- Habilidades por tags de fundamento/efeito/elemento, intensidade/cadência,
  sinergia/oposição e requisitos, sem fontes duplicadas ou recursão infinita.
  Payloads numéricos testáveis; não só nomes aleatórios diferentes.
- Relíquias textuais, círculos e nomes/memórias de equipamentos compostos.
  Objetos, qualidade, rank, bônus e efeitos especiais continuam os reais.
- Abertura componível de eventos em apresentação; núcleo coerente P17,
  logs/replays/estado e RNG preservados. Combate continua conciso.
- Arte existente reaproveitada e medida; nenhuma alteração de caminhos
  protegidos, asset externo ou dependência nova.

## Dados e compatibilidade

Formato do save continua 46, novos campos opcionais versionados. Não há
retroação em identidades salvas. Mundo v1 continua v1; heróis antigos mantêm
suas fusões históricas. Produção opta explicitamente pela coorte nova;
APIs históricas continuam disponíveis para simuladores/replays. Equivalências
mecânicas e limites finitos estão publicados, sem alegação de infinitude.

## Evidências e arquivos

Inventário, CSV de milhares de gerações antes/depois, simulação dos três
altares, metodologia e limiares em `Docs/0.74.0/`. Arquitetura em
`COMPOSICAO.md`, tabela em `LEVANTAMENTO.md`, resultado final em `TESTES.md`
e checklist em `CHECKLIST.md`. Manifesto exato em `FILES.txt`.

Novos módulos em `Assets/Scripts/Composition/`, dados JSON/localização,
validator e checks V074, scanner/runner e comparador read-only do checkpoint.
Edições cirúrgicas nos entrypoints de geração/fusão/memorial/campanha,
checksum de legado, inspector e versão UI/PlayerSettings.

## Limitações

Fechamento: 47 métodos headless aprovados; baseline 505, domínio V074 1.704,
PlayMode 51 e P21 57.552. Goldens mantidos; 280.000 saídas medidas.
Build Windows gerado (306.794.199 bytes), 0 erros, **2 avisos** de probes
SkyManager em modo sem GPU; o gate estrito de zero avisos permanece reprovado.
Player não foi executado para teste visual. Save/backup pessoais inalterados.

Não houve validação gráfica/capturas (suspensas pelo dono), benchmark de FPS
ou teste em Android/iOS. Aparência já era componível; não foram produzidas
malhas/texturas novas. Tons raciais finais precisam de API pública de gráficos.
175 chaves EN têm revisão humana pendente. Nenhuma métrica inventada.

Vinte replays pessoais já tinham divergência entre checksum gravado e
reprodução na v073; os resultados antes/depois desta versão são idênticos.
Não apagar/regravar o histórico para esconder esse defeito preexistente.
Novas fusões têm benefícios limitados/testados, mas equivalências e playtest
de longo prazo permanecem. Roteiros e categorias mecânicas não viram
inúmeros sinônimos para regras idênticas.
