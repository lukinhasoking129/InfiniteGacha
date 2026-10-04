# Ensaio de repetição — v0.74.0

Dados primários: `collisions.csv`, `bank-inventory.csv`, `summon-rolls.csv`.
Gerados pelo runner, não calculados a partir dos tetos teóricos. Não há
pesquisa com jogadores nem captura/avaliação artística nesta medição.

## Método reproduzível

- 5.000 saídas por sistema/coorte; sementes base 74001, passos 97 ou 104729,
  publicados em `V074CollisionSurvey`. Não é amostra de saves reais.
- Nomes P17 antigos são sorteados no banco cultural bruto, sem a busca de
  nome livre. Os novos também são medidos brutos. Anti-repetição real é
  testada separadamente com 1.000 nomes no mesmo inventário: zero duplicados.
  Não afirmar que 98,72% dos heróis de uma conta real tinham nomes repetidos:
  o algoritmo anterior também procurava nome livre, até esgotar 64 por raça.
- Mundos/locais/facções usam sementes pareadas. Tema/dificuldade originais
  são mantidos. Resultados canônicos de banner não entram nesse ensaio.
- Habilidades: sorteio uniforme dos 21 pares de referência, mesma sequência
  antes/depois. Não é a frequência real de aquisição do jogador. Inclui
  stress separado de 5.000 repetições da MESMA dupla espada/escudo.
- Relíquias: mesmo dono, ofício e arma em todas as saídas; variar nome do
  falecido ou seu ID não pode mascarar uma relíquia textual repetida.
- Itens: mesma espada rank D, materiais, artesão e qualidade; só seed varia.
- Personalidade: 5.000 gerações reais pareadas, um arquétipo fixo,
  sem considerar o nome do herói como diversidade da biografia.
- Aparência: gênero/função/raridade fixos; mede assinatura exata, com
  proporções, e uma chave grosseira de módulos/paleta sem altura/largura/olhos.
  Há também uma chave só de módulos, sem paleta, para não mascarar repetição
  de silhueta com variação de cor; continua não sendo estudo perceptual.
  É diversidade de parâmetros, não reconhecimento perceptual humano.
- Evento: um núcleo semântico fixo. Mede estrutura de redação, não quantidade
  de acontecimentos nem diversidade narrativa.

`repeat_draws_percent = (N − distintos)/N × 100` mede duplicações globais,
naturais ao exceder um banco finito. `neighbor_pairs_percent` mede pares
iguais em janelas NÃO sobrepostas de dez saídas: 500 × 45 = 22.500 pares.
Não equivale à probabilidade de "alguma repetição na janela" ou à chance
de reconhecer silhuetas semelhantes. Ordem/sorteio afeta a medida local.

O gate da amostra nova aceita no máximo 0,5% dos pares locais iguais por
sistema expandido; não exige que um banco de 512 saídas dê 5.000 únicas.
Além do CSV final, testes verificam determinismo, fontes consumidas,
oposição, efeito mecânico, requisitos de equipamento e save antigo intacto.

## Resultado medido

56 linhas/coortes × 5.000 saídas = **280.000 saídas**, incluindo os controles
que já eram componíveis. Percentuais arredondados; valores completos no CSV.
"Local" é a fração de pares iguais nas janelas de dez, não a probabilidade
de uma janela conter alguma duplicação. "Global" é saída duplicada no total.

| Sistema | Distintos novos / 5.000 | Global nova | Local antes → depois |
|---|---:|---:|---:|
| Nome Humano | 4.998 | 0,04% | 1,6844% → 0% |
| Nome Sylvan | 4.995 | 0,10% | 1,5333% → 0% |
| Nome Beastkin | 4.996 | 0,08% | 1,5111% → 0% |
| Nome Dwarf | 4.996 | 0,08% | 1,6889% → 0% |
| Nome Fae | 4.993 | 0,14% | 1,5867% → 0% |
| Nome Demonkin | 4.998 | 0,04% | 1,7289% → 0% |
| Nome Draconid | 4.997 | 0,06% | 1,6444% → 0% |
| Nome Revenant | 4.997 | 0,06% | 1,4533% → 0% |
| Mundo | 4.729 | 5,42% | 1,1600% → 0% |
| Local | 4.981 | 0,38% | 0,8133% → 0% |
| Facção | 4.996 | 0,08% | 2,4044% → 0% |
| Panteão | 4.996 | 0,08% | 16,1689% → 0% |
| Nome do chefe 20 | 4.992 | 0,16% | 2,1422% → 0% |
| Nome da relíquia | 3.357 | 32,86% | 100% → 0,0533% |
| Texto completo da relíquia | 4.965 | 0,70% | 100% → 0% |
| Estrutura de evento | 512 | 89,76% | 100% → 0,1200% |
| Habilidade visível, 21 pares de referência | 3.282 | 34,36% | 4,8667% → 0,0089% |
| Habilidade, assinatura tags + payload | 1.679 | 66,42% | não medido antes → 0,0311% |
| Habilidade, só bônus e requisitos reais de arma | 972 | 80,56% | não medido antes → 0,2444% |
| Mesmo par espada/escudo, stress | 256 | 94,88% | não medido antes → 0,2756% |
| Objetivo pessoal | 512 | 89,76% | 16,1067% → 0,1911% |
| Hábito | 512 | 89,76% | 12,6578% → 0,1556% |
| Medo | 384 | 92,32% | 16,7778% → 0,2667% |
| Motivação | 512 | 89,76% | 16,1067% → 0,2000% |
| Biografia | 4.899 | 2,02% | 6,8311% → 0% |
| Círculo social | 4.999 | 0,02% | 19,6356% → 0% |
| Nome de espada D fabricada | 4.976 | 0,48% | 20,8489% → 0% |
| Texto de espada D fabricada | 4.999 | 0,02% | 4,2489% → 0% |

Os nomes culturais brutos antigos tinham 64 resultados por raça, ou 98,72%
de saídas repetidas na amostra global; isso **não** significa que o roster
antigo repetia nomes nessa taxa. O anti-repetição de produção é explicado
acima. A amostra de 1.000 nomes novos num mesmo roster não repetiu nenhum.

As 1.679 assinaturas incluem tags que podem não mudar o resultado numérico.
A projeção mais rigorosa elimina essas tags e conserva só os bônus aplicados
e as oito tags efetivamente consultadas por `Requirements`: 972 assinaturas.
Nível e ação passiva são fixos; não contabiliza ações inéditas ou diferenças
de duração/recursos de outras habilidades. Ambos os números estão no CSV;
nenhum é usado para afirmar que há milhares de ações de combate distintas.

Controle de aparência: assinatura completa 5.000 distintas/0% global;
módulos+paleta 4.891/2,18%; módulos sem paleta 3.908/21,84%, com 0,0133%
de pares locais iguais. Os três controles são **antes = depois**. Não há
resultado visual melhor novo escondido nesses números. Distinção humana
entre corpos semelhantes não foi medida.

## Limites observados

Espada/escudo possui 256 variações visíveis neste gerador: muitas repetições
globais são inevitáveis no stress de 5.000, ainda que coincidências locais
sejam raras. Efeitos são mais restritos do que os nomes; duas técnicas podem
ser equivalentes mecanicamente. Isso é medido à parte, não escondido.

Perfil de aparência já era componível; o antes/depois é **igual**. Não houve
melhoria de malhas/paleta neste escopo. Hábito/medo/objetivo têm núcleos
reconhecíveis compartilhados: variar contexto não transforma todos em
personalidades radicalmente diferentes. Roteiros, tipos de objetivo, materiais
e efeitos especiais canônicos permanecem catálogos mecânicos finitos.

## Executar

1. Feche Unity/Blender; mantenha margem de RAM, sem encerrar apps alheios.
2. `Tools/InventoryProceduralBanks.ps1` produz o levantamento de fontes.
3. `Tools/ValidateComposition.ps1` mede colisões e roda domínio, integração
   PlayMode sem GPU, golden P02 e localização.
4. `-FullSuite` inclui a regressão/P21; `-BuildWindows` tenta o build estrito.
5. Compare os CSVs e leia `TESTES.md`/CHECKLIST; não usar contagens como FPS
   ou aprovação visual. Android/iOS não validados em dispositivo.
