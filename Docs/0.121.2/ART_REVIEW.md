# Revisão de admissão — 23/10/2026

[validado] Amostra admitida para integração dos humanos a pé. Não é declaração
de acabamento artístico final/AAA, de aparelho ou de player compilado.

Fontes reais examinadas: PNGs Unity em `UnityReview/20261023-042241`, incluindo
frente/lado/costas dos dois corpos, dois rostos/cabelo, corrida, cortes, estocada,
armadura leve, mãos, LOD1/2, seis pares Factory-* e Actual-Arena.png. Referência
atual antes/depois criada nesta versão, sem recuperar baseline histórico.

- Cabelo: removida a cabeça embutida; coroa/nuca ajustadas ao envelope dos dois
  rostos. As falhas de couro cabeludo vistas nas primeiras rodadas foram corrigidas.
- Corpos/colants: cópias anatômicas distintas, não escala de um único corpo. Só
  áreas expostas entram no corpo modular; colant coberto não é armadura equipada.
- Superior, calça, par de botas e armadura: versões feminina/masculina, pesos no
  mesmo rig42 e três geometrias LOD. Botas espelhadas nos dados, sem escala negativa
  no skin. Redução de sobreposição sob mangas/braçadeiras por cobertura explícita.
- Armas reais: fábrica ProceduralAvatarFactory/Meshy, não só placeholders. Espada,
  maça, lança, besta, pistola e varinha comparadas ao rig anterior na mesma pose;
  posição/rotação físicas preservadas dentro das tolerâncias do teste. Escudo não
  foi invertido, nem alterados os modelos/eixos/clipes existentes.
- Rig feminina original70 não foi sobrescrita. A cópia jogável foi adaptada e
  reponderada no esqueleto42; diagnóstico nativo separado em BodiesReview-r05.

[parcial] Mãos/rostos, dobras e costuras ainda são angulosos em close. A fonte
Meshy e os LODs de produção têm limite de detalhe; inspeção numérica de vértices
finitos não prova ausência de toda interpenetração. Há pequenas irregularidades
de UV/silhueta e perda perceptível de detalhe ao forçar LOD2 perto da câmera.
Não foram escondidas com partículas, inventadas poses novas ou declaradas perfeitas.

Versões de preparação detalhadas preservadas fora de Assets; r11 foi otimizada
para o conjunto real com armas/escudo. Seis cópias de módulos antigos de armadura/
forro LOD0 também foram otimizadas SOMENTE nos novos prefabs; masters e LOD1/2
originais intactos. Morfos interpolados da superfície original, não nomes vazios.

[validado] Envelope conservador da fábrica real: máximo14.695triângulos LOD0,
contra limite15.000. Inclui pares de escudo até incompatíveis com regras de
equipamento, não autorização de novas combinações. Contagens não são draw calls,
FPS, memória de uma batalha longa ou certificação P03.

Escopo: novo conjunto padrão humano a pé, uma silhueta de cabelo em cores da
identidade, dois rostos e três portes. Outras raças/montarias mantêm o kit anterior.
Vanguarda/maga fornecidos em imagem são direção visual, não dois modelos completos
adicionais; não foram inventados cabelo curto, coque ou manto não presentes no pacote.
