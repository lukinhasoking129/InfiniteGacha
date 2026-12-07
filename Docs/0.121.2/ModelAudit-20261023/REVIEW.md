# Revisão dos modelos 3D fornecidos

23/10/2026. Auditoria, não implementação. Branch existente `feat/hero-modules-v121`.

## Conclusão

Não recomendo refazer todos os modelos. A coleção tem silhuetas aproveitáveis,
mas o acabamento não está pronto para lançamento. Os maiores problemas estão
nos **LODs derivados, mãos e encaixe das roupas, deformação e animação**.
Parte importante não é defeito da sua fonte: foi introduzida ou permaneceu sem
solução na preparação/integração. Ter importação e testes numéricos aprovados
não equivale a aprovação artística.

Foram inventariados 56 desenhos/modelos distintos: 24 armas/escudo, 16 props,
7 criaturas/montarias e 9 peças de heróis. O pinheiro retexturizado é o mesmo
modelo, não um 57º. As duas rigs de heróis e as variantes derivadas também não
foram contadas como novos desenhos. Vanguarda/maga em PNG são referências,
não dois personagens 3D adicionais.

[validado] Leitura nativa de 48 pacotes GLB, incluindo a retextura do pinheiro,
mais 24 FBXs de heróis: nove fontes texturizadas, dois corpos rigados e treze
derivados de produção. Métricas em `NativeSmall/inventory.json` e
`HeroGeometry/hero-inventory.json`. Os widgets Icosphere criados pelo importador
Blender não pertencem ao modelo: são excluídos das contagens deste relatório.
Não foram reprocessadas todas as variantes brutas sem textura.

[parcial] Inspeção visual de frente/costas dos 47 modelos canônicos distintos,
comparações dos três LODs das sete criaturas e capturas Unity atuais dos heróis.
Os novos renders são diagnósticos Blender, não prova nova de gameplay Unity.
Não é garantia de encontrar toda interpenetração em todos os quadros/equipamentos.

## O que precisa ser corrigido primeiro

### 1 LODs das sete criaturas e montarias

**Falha confirmada, prioridade alta.** Os LODs reduzidos ficam fragmentados e
com aberturas. Não é só menos detalhe ou apenas um problema do goblin.
As vistas novas mostram o defeito mesmo em repouso, antes de uma animação.

Contagem após soldar somente posições coincidentes em uma cópia diagnóstica:

| Modelo | Partes conectadas LOD0 → LOD1 → LOD2 | Bordas abertas LOD0 → LOD1 → LOD2 |
|---|---:|---:|
| Goblin | 1 → 13 → 121 | 0 → 1709 → 1124 |
| Lobisomem | 1 → 21 → 164 | 0 → 1858 → 1167 |
| Louva-a-deus | 3 → 35 → 145 | 10 → 1893 → 1162 |
| Besouro | 1 → 33 → 119 | 0 → 1683 → 1091 |
| Ogro | 1 → 11 → 105 | 9 → 1620 → 1092 |
| Cavalo | 4 → 39 → 130 | 0 → 1870 → 1129 |
| Lobo de montaria | 8 → 40 → 146 | 5 → 1917 → 1187 |

Partes desconectadas podem ser legítimas em olhos/armaduras; a falha aqui é o
aumento acompanhado das rupturas visíveis. Não aplicar a regra de malha fechada
indiscriminadamente a folhas, roupas abertas e conjuntos de objetos.

Provas: [goblin e cavalo](NativeSmall/CreatureLODs-2-25.png),
[lobo e besouro](NativeSmall/CreatureLODs-1-25.png),
[louva-a-deus e ogro](NativeSmall/CreatureLODs-3-25.png),
[lobisomem](NativeSmall/CreatureLODs-4-25.png). Nos três primeiros painéis as
colunas 3/4 repetem 1/2 como controle; as linhas são LOD0/1/2. No último painel,
seguir os rótulos, pois há somente uma criatura restante.

Posso refazer os LODs a partir do LOD0, com redução que preserve continuidade,
UVs, silhueta e skin, e conferir novamente em repouso e movimento. Só aumentar
o número de polígonos ou esconder o LOD2 não resolve a causa. A etapa antiga
usa decimação automática `.45/.18`; atribuir a origem exata de cada ruptura à
operação exigiria reproduzir a derivação. Isso não foi feito nesta auditoria.

### 2 Mãos e rigs dos heróis

**Falha visual confirmada; solução parcial atual.** Os dedos perdem volume,
terminam em formas pontudas e não produzem uma pegada convincente em todos os
closes. A posição correta de um socket não prova contato anatômico correto.

- Masculino original: 36 ossos, sem cadeias independentes completas dos dedos.
  Não é uma fonte suficiente para pegadas articuladas apenas renomeando ossos.
- Feminino original: 70 ossos, até quatro pesos e nenhum vértice sem peso,
  mas a revisão original mostrou estiramento da axila/tórax e colapso do joelho.
  A hierarquia não está simplesmente quebrada; a deformação é que precisa de
  revisão conjunta de topologia, pesos e pose.
- Produção atual: cópias adaptadas ao rig42 existente. Os originais não foram
  corrigidos ou substituídos. O rig42 tem flexão proximal/distal e polegar;
  mais ossos, isoladamente, não corrigiriam a malha e a pose.
- O fechamento atual usa ângulos por família e uma pose geral do polegar, não
  um ajuste de contato para cada cabo. Cabos grossos, guarda fechada, gatilho,
  haste e borda de chakram precisam de soluções diferentes.

Provas atuais: [pegada feminina sem arma no diagnóstico](../BodiesReview-r05/Female-RightGrip-front.png),
[close Unity masculino](../UnityReview/20261023-042241/Male-SwordGrip.png) e
[fábrica com armas reais](../UnityReview/20261023-042241/Factory-Crossbow.png).
O close de espada usa o equipamento de controle legado, não certifica sozinho
o contato de todos os modelos Meshy.

Posso refazer topologia local da palma/polegar e articulações dos dedos,
redistribuir pesos, calibrar repouso e criar dados de pegada por geometria.
Recomendo primeiro aproveitar o rig42 para manter os clipes; reconstruir todo
o esqueleto requer retarget e revisão ampla, além das aprovações de animação.

### 3 Roupas e corpo visível no conjunto atual

**Problemas confirmados de acabamento e LOD; clipping completo não quantificado.**
Há contornos serrilhados em gola, ombros/cavas, mangas, joelhos e barras, além de
facetas e manchas triangulares que quebram costuras. O LOD2 forçado perto
da câmera agrava a perda de detalhes e apresenta recortes visíveis.

O corpo modular feminino passa de 3 partes conectadas no LOD0 para 13/59 nos
LODs1/2; o masculino, de 3 para 7/52. Três partes no LOD0 são esperadas pelo
recorte modular de pescoço/antebraços; o crescimento acompanhado de rupturas
nas versões baixas precisa de reparo. A calça e o superior já têm ilhas e bordas
abertas na fonte, portanto nem todo defeito foi criado pela integração.

A armadura feminina derivada tem seis triângulos de área zero em cada LOD
na leitura nativa. Isso é uma limpeza geométrica objetiva, não prova de que
esses seis triângulos causem todos os artefatos visíveis.

Provas: [frente civil](../UnityReview/20261023-042241/Female-Civil-Front.png),
[costas masculinas](../UnityReview/20261023-042241/Male-Civil-Back.png),
[armadura](../UnityReview/20261023-042241/Female-LightArmor.png),
[LOD2 próximo](../UnityReview/20261023-042241/Pair-LOD2.png).

Posso refazer bordas/loops importantes, forros e transições e transferir pesos
novamente a partir de uma malha adequada. Depois conferir corrida, elevação
de braços, flexão, ataque e morte nos três portes. Ocultar o corpo sob roupa
é normal em um kit modular; não deve substituir a correção de uma cava aberta
ou de uma roupa que atravessa outra parte.

### 4 Orçamento mal distribuído entre as peças

O envelope atual da fábrica real chegou a 14.695 triângulos LOD0 contra 15.000:
há apenas 305 de margem nesse caso conservador. Não é orçamento para simplesmente
subdividir todas as mãos/rostos. A varinha usa 4.214 triângulos LOD0 e a maça
4.191; cada rosto de produção tem cerca de 1.250. Várias armas de forma simples
podem ser remodeladas com distribuição mais eficiente e detalhes transferidos
para textura/normal, preservando a silhueta. A economia real precisa ser medida,
não prometida por porcentagem antes da reconstrução.

Não confundir os primeiros ensaios de 20.097/16.192 com o resultado admitido de
14.695. Contagem de triângulos não certifica FPS, GPU, draw calls ou aparelhos.

## Revisão das nove peças de heróis

| Peça | Estado e melhoria proposta |
|---|---|
| Corpo masculino | Fonte fechada/finita, 4.128 triângulos; rig36 limita dedos. Refazer mãos e pesos de contato; revisar ombro/cotovelo no rig42, sem tratar colant como equipamento. |
| Corpo feminino | Fonte fechada/finita, 4.210 triângulos; rig70 não implica boa deformação. Axila/joelho originais já diagnosticados; melhorar loops e volume articular e LODs da cópia atual. |
| Rosto oval | Aproveitável, mas angular no conjunto atual. Melhorar pálpebras, nariz, lábios, mandíbula e junção do pescoço com redução orientada à silhueta. |
| Rosto estreito | A fonte tem 27 ilhas e 106 bordas abertas; não classificar cada uma como buraco visível. Limpar zonas de olho/contorno e investigar as separações antes de nova redução. |
| Cabelo assimétrico | A fonte incluía cabeça/pescoço, já separados. Coroa/nuca foram ajustadas e as antigas falhas de couro cabeludo não devem ser reabertas como atuais. Ainda é uma massa rígida com poucas mechas e somente uma silhueta usada por ambos os sexos. Melhorar mechas/encaixe; movimento secundário seria etapa adicional. |
| Camisa/colete | Gola, lapelas, cavas, botões e borda inferior perdem definição; recortes irregulares em close. Refazer bordas e separar partes somente se o orçamento/necessidade justificar, mantendo materiais compartilhados. |
| Calça | Integrada, não é a única peça pronta. Revisar virilha, joelho, bolsos e entrada da bota; a textura não deve tentar corrigir sozinha uma silhueta quebrada. |
| Bota curta | A fonte era uma bota; o par já foi derivado sem escala negativa no skin. Solado/cano/fivela perderam definição; refazer LODs e junção com calça, preservar lateralidade. |
| Armadura leve | Silhueta reconhecível, mas mangas/cava/braçadeiras precisam de acabamento e há faces degeneradas na cópia feminina. Refinar rigidez das placas e flexibilidade do tecido sem inventar física. |

As duas faces fornecidas e as duas rigs originais não têm blendshapes faciais
na inspeção. A cópia atual também não tem controles faciais de expressão;
Slender/Powerful são morfos corporais, não atuação facial. Piscar/olhar/expressões
seriam uma melhoria adicional de malha/rig/apresentação, não algo já pronto.
Os dados atuais reduzem a variedade humana a dois rostos e um penteado nesses
prefabs, apesar de preservar os dados de identidade antigos. Vanguarda com cabelo
curto e maga com coque/manto ainda exigem peças que não vieram como 3D.

## Revisão das 24 armas e escudo

As formas principais são aproveitáveis. A auditoria nativa não encontrou vértices
não finitos, triângulos de área zero ou arestas com mais de duas faces nesses
pacotes. Isso não garante toda normal/UV/cabo perfeito. Algumas peças têm bordas
abertas; fechar indiscriminadamente guarda vazada ou ornamento não é uma solução.
Os renders de bancada não mostram orientação equipada nem ergonomia real.

| Modelo | O que manter e o que revisar |
|---|---|
| Espada padrão | Silhueta e ornamentos aproveitáveis; priorizar contato mão/cabo e preservação do fio e da guarda nos LODs. |
| Adaga | Forma clara; limpar bordas/espessura da lâmina e otimizar o detalhe pequeno antes de sacrificar dedos do herói. |
| Machado | Aproveitável; calibrar leitura do gume/cabeça versus cabo e pegada de duas mãos quando oficialmente compatível. |
| Lança | Haste/ponta reconhecíveis; revisar apoio das duas mãos e estabilidade de uma haste fina a distância. Não criar trajetória/colisão nova. |
| Martelo | 837 bordas abertas no LOD0 diagnóstico: merece close técnico de cabeça/cabo. Várias ilhas podem ser ferragens legítimas; reconstrução hard-surface local é preferível a correção cega. |
| Cajado | Boa leitura geral; preservar foco e punho, revisar ergonomia e simplificar ornamento sem converter todas as armas mágicas no mesmo modelo. |
| Espada curta | Aproveitável; diferenciar comprimento/silhueta no conjunto real e limpar lâmina/guarda nos LODs. |
| Espada longa | Ornamentação tem muitas separações/bordas; revisão localizada da guarda e espessura do fio, sem refazer o desenho inteiro. |
| Mosquete | Corpo/cano reconhecíveis; modelo estático e pose Crossbow reutilizada. Encaixe das mãos/mira e leitura do cano têm prioridade sobre inventar recarga/mecanismos. |
| Besta | Silhueta clara; conferir gatilho, apoio, corda/trilho e virote visual nos clipes reais. O conjunto fornecido é estático, não uma besta rigada com ciclo mecânico. |
| Maça | Boa silhueta; otimizar esfera/cravos e preservar cabeça/empunhadura. Acabamento material pode distinguir metal e couro sem brilho excessivo. |
| Varinha | Principal candidata a remodelagem eficiente: 4.214 triângulos para uma peça simples. Preservar ponta/cristal e reduzir geometria que não altera a leitura. |
| Chakram | Anel/dentes aproveitáveis; contato atual na borda requer validação dedicada. Não certificar pegada com a pose de espada nem inventar um cabo não fornecido. |
| Grimório | Fechado e sem rig/páginas articuladas. Isso não é bug se for usado fechado; abrir/folhear pede reconstrução de capa/lombada/páginas e animação aprovada. Melhorar apoio da mão. |
| Escudo | Face decorada para fora está preservada na captura atual. O verso não mostra uma pega/correias convincentes nas vistas de bancada; revisar seu interior e contato mão/antebraço em close, sem inverter a face novamente. |
| Katana | Fio/orientação corrigidos não são defeito atual comprovado. Revisar espessura, continuidade e guarda: 523 bordas abertas no LOD0 merecem investigação localizada. |
| Wakizashi | LOD0 sem bordas abertas no diagnóstico; manter desenho. Diferenciar escala real da katana e revisar pegada/guarda nos movimentos. |
| Pistola | Forma aproveitável; ergonomia de cabo/gatilho e mira precisam de close com as mãos novas. Não adicionar cartucho/ejeção de arma moderna. |
| Jian | Silhueta clara; limpar separações na guarda, simetria desejada e espessura da lâmina, sem confundir ornamento separado com malha inválida. |
| Dao | Manter curvatura e fio corrigido; otimizar superfícies largas e conferir os dois lados na luz do jogo. |
| Nodachi | Dois cabos existem no modelo e na referência, não são uma nova inversão do runtime. Se a intenção for uma nodachi convencional, eu refaria essa região com um cabo; isso é decisão artística sua, não correção silenciosa. |
| Rapieira | Guarda vazada e lâmina fina exigem LOD próprio para não desaparecer ou virar um bloco. Revisar passagem dos dedos pela guarda. |
| Cimitarra | Forma identificável; limpar bordas/espessura e preservar a orientação já corrigida. |
| Falcata | Curvatura extrema se aproxima de uma foice na leitura; acompanha sua referência. Posso redesenhar se você quiser maior leitura de falcata, mas não classifico fidelidade à referência como erro técnico. |

Galerias: [primeiras doze](Native/Weapons-1-25.png),
[versos](Native/Weapons-1-205.png), [demais doze](Native/Weapons-2-25.png),
[versos](Native/Weapons-2-205.png). Esses PNGs têm amostragem baixa de diagnóstico;
o ruído de render não é defeito da textura.

## Revisão das sete criaturas e montarias

Todas precisam do reparo de LODs descrito acima. Os pesos inspecionados têm
zero vértices sem peso e no máximo quatro influências; isso não valida anatomia
ou animação. Nenhuma hierarquia original foi modificada nesta auditoria.

| Modelo | Rig e movimento que ainda precisam de trabalho |
|---|---|
| Goblin 45 ossos | Tem seis clipes locais admitidos, mas somente na combinação compatível de espada/desmontado. Outras armas e montaria caem no provisório. Refinar mãos, apoio dos pés e LODs; não prometer todas as armas animadas. |
| Lobisomem 45 ossos | Movimento ainda genérico/provisório. Criar linguagem de corpo, garras, coluna/ombros e ciclos próprios; não tratá-lo como lobo quadrúpede. |
| Louva-a-deus 42 ossos | Revisar amplitudes e contato das pernas, pinças e distribuição de apoio específica de inseto; o balanço genérico não resolve sua anatomia. |
| Besouro 53 ossos | Revisar seis patas, apoio e rigidez da carapaça; preservar articulações finas na redução. |
| Ogro 69 ossos | Mãos abertas na fonte e ataques provisórios; resolver pegada e sensação de massa na pose/animação, sem alterar dano/velocidade oficial. |
| Cavalo 55 ossos | Fonte tem pose de referência, não ciclos completos. Passo/trote/corrida, casco apoiado, transições e relação sela/cavaleiro precisam de trabalho próprio. |
| Lobo de montaria 51 ossos | Marcha e cavaleiro ainda provisórios. Revisar patas/coluna/cauda e contato pélvis/pernas/sela, sem mudar a lógica da montaria. |

O fallback atual oscila alguns ossos por seno e inclina o conjunto ao morrer;
não é uma biblioteca final de locomoção/ataques por espécie. Novos clipes
continuam sujeitos à aprovação individual. A auditoria não executou poses novas
de todas as articulações destas criaturas nem certificou IK em terreno arbitrário.

## Revisão das 16 peças de cenário

O objetivo aqui é polimento e reutilização, não transformar decoração em mecânica.

| Modelo | Melhoria possível ou limite confirmado |
|---|---|
| Árvore de copa larga | Silhueta aproveitável; melhorar agrupamento de folhas, normais e continuidade de estilo entre copa/tronco. Revisar LOD na distância efetiva. |
| Pinheiro retexturizado | Textura atual V1031 foi examinada no lote pequeno. Manter melhoria de material; revisar degraus das camadas da copa e leitura/LOD, não voltar à textura antiga. |
| Muralha | 185 ilhas já no LOD0; pedras separadas podem ser intencionais. Refazer LOD2/bordas e módulos de ponta/canto para evitar repetição e emendas evidentes. |
| Pedras do Nexus | Massa principal utilizável; simplificar detritos pequenos e criar variações de conjunto/encaixe no chão. Sem problema bloqueador de rig, pois é estático. |
| Poço | Aproveitável; revisar espessura da cobertura, corda/balde e contato da base. Continua decorativo: não inventar produção de água. |
| Árvore da Floresta | Copa tem massas arredondadas que diferem das árvores facetadas mais recentes. Harmonizar folhas/materiais sem apagar a identidade do bioma. |
| Tronco da Floresta | Musgo/cogumelos finos pedem LOD com preservação seletiva; melhorar borda do corte e encaixe no chão. |
| Grama da Planície | 298 ilhas no LOD0 e muitos elementos minúsculos. Reorganizar tufos e redução por importância; examinar faces de verso e distância de descarte. Não confundir ilhas de folhas com erro automático. |
| Pedras da Planície | Base verde funciona como uma placa pronta e pode denunciar repetição. Separar rochas/vegetação em variantes e ajustar transição do solo; não criar obstáculo lógico novo. |
| Cristal da Mina | Boa leitura; dividir visualmente cristal/rocha e calibrar normal/rugosidade. A existência de veios azuis na textura não prova iluminação emissiva ou luz real. |
| Carrinho da Mina | Rodas/trilhos/carga estão num conjunto estático. Separar peças apenas para reutilização/animação realmente necessária; hoje não é veículo funcional. |
| Torre da Mina | Escada/travessas finas sofrem na distância. LOD específico e limpeza das junções; uma torre decorativa não implica acesso jogável. |
| Pilar das Ruínas | Forma aproveitável; revisar quinas, espessura dos trechos quebrados e repetição do musgo/rachaduras. |
| Árvore do Pântano | Cipós e musgo pendente merecem redução própria e limpeza de interseções; manter leitura da copa/raízes sem formar uma massa escura. |
| Plantas aquáticas | É um agrupamento estático. Separar folhas/flor/juncos para variação e encaixe na água; revisar espessura/verso e LOD. Não exige rig de criatura. |
| Poste/parede urbana | Parede/base/poste são um único conjunto. Separá-los tornaria o poste reutilizável no interior/cidade; conferir verso, vidro e lanterna. A integração atual não adiciona luz real. |

As vistas de bancada não certificam repetição na arena, oclusão de alvos ou toda
interseção com terrenos. Galerias com a textura atual do pinheiro e os 16 props:
`NativeSmall/World-{1,2,3,4}-{25,205}.png`.

## Materiais e integração

- [parcial] Há diferença entre PBR das armas/cenário e o tratamento dos heróis.
  Recomendo calibrar metal/couro/tecido/pele sob a mesma iluminação, com sombra
  e brilho coerentes com a direção anime/manhwa. Não é autorização de reforma
  global de shader ou troca de render pipeline.
- [validado por código; efeito visual não medido] HeroAuthoredSurface recorta
  cobertura de antebraço no Forward, mas reutiliza ShadowCaster/DepthOnly/
  DepthNormals do Lit sem a mesma lógica de cobertura. Existe risco de divergência
  de sombra/profundidade; precisa de uma captura dirigida antes de atribuir um
  artefato específico a isso.
- [parcial] Mapas compartilhados/mipmaps existem, mas texturas por peça, cache
  de Resources, compressão por plataforma e custo com muitos personagens precisam
  de medição. Não estimei VRAM/FPS a partir do tamanho dos PNGs.
- [limite de escopo] Os humanos novos a pé e as outras raças/montarias ainda
  podem ter acabamento distinto por manterem kits diferentes. Retratos históricos
  fixos preservados não são erro: a regra do projeto exige atualização em avanço.

## O que eu faria ou refaria

1. Refazer os LODs quebrados de criaturas e corpos, preservando os mestres e
   comparando por distância real, não só contagem de triângulos.
2. Remodelar primeiro peças simples caras, principalmente varinha e volumes
   de contusão, para liberar orçamento medido para mãos e rostos.
3. Refazer localmente mãos/polegar, pesos e dados de pegada. Conferir cabos,
   gatilhos e escudo com a geometria real nas duas anatomias e três portes.
4. Reparar bordas/encaixe e pesos de superior, calça, bota e armadura, removendo
   degenerações. Depois polir rosto/cabelo/material sob luz comum.
5. Produzir/validar clipes específicos de criaturas e montarias, um por vez,
   mediante as aprovações estabelecidas. Modularizar os props de maior reutilização
   e só redesenhar nodachi/falcata se você escolher mudar esses desenhos.

Consigo preparar os derivados, malhas locais, pesos, LODs, materiais e testes em
caminhos permitidos. Alterações em rig/pose/arte protegida ou nos controladores
gráficos fora da autorização anterior exigem pedido técnico ao responsável.
Não comecei essas correções nesta revisão.

## Evidência e limitações

- [validado] Hash antes/depois dos 72 arquivos lidos igual, conferido por
  comparação entre campos; originais, modelos e dados de jogo não exportados.
- [validado] Zero vértice não finito/sem peso nas malhas skinned inspecionadas;
  degenerações da armadura feminina registradas, sem transformar o lote em PASS
  artístico. Nem toda borda aberta é erro.
- [parcial] Primeiro lote gráfico interrompido pela guarda em 81% de commit;
  preservado em Run. Após queda do uso do host e mudança para lotes menores com
  texturas512 só na RAM de diagnóstico, RunSmall terminou em104,7s, máximo
  amostrado57%/612MBprivados. RunHeroes terminou em7,1s. Sem elevar guardas.
- [parcial] Primeira prancha grande World-1 mostra o pinheiro anterior; o
  relatório usa o pinheiro atual de NativeSmall/World-3. Nenhuma expectativa
  histórica foi recuperada ou recriada.
- [pendente] Teste exaustivo de colisão de mãos/roupas, todas as poses de todas
  as criaturas, escala de toda combinação racial/montada, transições de câmera,
  sessão longa, profiling GPU e dispositivos Android/iOS.
- Não executei build ou a suíte inteira: esta etapa não mudou o jogo. O bloqueio
  econômico de evidência histórica ausente permanece separado da qualidade 3D.
  Android/iOS continuam não validados em dispositivo.

Os scripts e estas evidências novas estão somente na etapa atual; não houve
recriação dos Docs apagados, instalação, upload, serviço pago ou geração de arte
por IA como prova.

## Conferir em cinco passos

1. Compare as linhas LOD0/1/2 do goblin/cavalo no painel CreatureLODs-2.
2. Abra os closes Unity de mão/rosto e as costas do superior; diferencie fonte,
   derivado atual e equipamento de controle legado.
3. Compare as pranchas das 24 armas e decida se os dois cabos da nodachi e a
   curvatura da falcata são desenhos a preservar ou redesenhar.
4. Veja as quatro pranchas World pequenas para identificar os props que podem
   virar módulos reutilizáveis; elas não provam navegação/colisão.
5. Consulte inventory/hero-inventory e as limitações antes de aprovar uma etapa
   de correção. Priorize LODs e mãos, não novas partículas para encobrir defeitos.
