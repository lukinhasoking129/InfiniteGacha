# v0.45.0 — roupas, armaduras e movimento

## Escopo

Continuação dos três passos autorizados após a v0.44.3. Sem novas regras de
combate, economia, progressão, navegação ou migração de save. O projeto segue
Built-in; a comparação URP continua isolada.

## Catálogo produzido

- Torso: 6 variantes civis e 6 de combate. Camisa/colete, túnica, sobrevestes,
  aventais de linho/couro, gola e mantos curtos. Reutilizam cortes compatíveis;
  não são doze personagens inteiramente diferentes.
- Inferiores: 6 variantes de calças/calções, cintas e reforços.
- Botas: 3 variantes; cinto independente. Bolsa/frasco permanecem agrupados.
- Armadura leve de couro, média com lâminas e pesada de placas. São três
  representações visuais de famílias, não todos os modelos históricos.
- Novos FBX de lança, machado e martelo; oito famílias geométricas ao total.
- Estocada, golpe de machado e impacto de martelo, além dos 12 clips anteriores.

Todos os módulos de roupa possuem LOD0/1/2 e os mesmos deformadores de porte
das bases masculina/feminina. O perfil escolhe peças por stream determinístico
independente. A descrição dos detalhes usa essas peças e a armadura equipada.
Armaduras substituem o torso externo por uma camisa ajustada para não sobrepor
aventais/capas à couraça. As cartas existentes não são recapturadas pela atualização.

## Como testar

1. Menu Unity **Infinite Gacha → Visual v044 → Character laboratory**.
2. Use Torso 0–11, Calças 0–5, Botas 0–2; -1 restaura a escolha da seed.
3. Alterne Leather, Chainmail e Plate; a proteção deve mudar de geometria.
4. Selecione Spear, Axe ou Warhammer e Thrust, Chop ou Smash.
5. Confira frente, perfil, costas e caminhada nas duas anatomias.
6. Em `CharacterVisualSlice`, Espaço alterna as oito armas; 3 aciona o ataque
   da família atual. A cena de revisão não escreve campanha.
7. No jogo, troque equipamento e abra o verso da carta. O modelo deve mudar;
   a frente permanece fixa até o avanço de estrela existente.

## Fontes e extensão

`Tools/Blender/build_character_slice.py` gera os `.blend` editáveis e FBX em
`Assets/Art/Source/Blender`, `Assets/Art/Characters/Generated` e
`Assets/Art/Equipment/Generated`. Os nomes dos arquivos v044 foram mantidos
para conservar suas referências; a revisão da definição é 0.45.0.

Slots: `Top{0..11}_LOD{0..2}`, `Bottom{0..5}_LOD{0..2}`,
`Boots{0..2}_LOD{0..2}`, `Belt_LOD{0..2}` e
`ArmorLight/Medium/Heavy_LOD{0..2}`. Preserve o rig, UVs, palette e blendshapes.
Registre extensões em CharacterVisualProfile/ModularCharacterView e reexecute
`ModularCharacterBuild.Build`. Não edite Library, Temp ou obj.

## Limitações honestas

- Contato de pés usa o plano de apoio/elevacão da simulação, não terreno
  arbitrário com inclinação por pé. Não altera o NavMesh nem a posição do herói.
- Roupa acompanha os ossos; não há simulação física de tecido ou garantia de
  zero interseção em todas as poses. Há curvas/IK, não captura de movimento.
- A lista de armas do gameplay é maior que as oito famílias visuais. Várias
  armas de uma família compartilham uma representação; raças/montarias e
  equipamentos não suportados continuam no visual legado.
- Terceira anatomia independente, cabelo dividido por regiões, expressões,
  luvas independentes, catálogo completo de acessórios e animações especiais
  continuam pendentes no pedido original.
- Não é certificação de acabamento comercial nem de 60 FPS no hardware-alvo.

## Evidência e segurança

Checkpoint: `InfiniteGacha-v0.44.3-VisualSlice.zip`, SHA256
`5A6F0E3FF5F18BC2E6B111EE77B0843EC387C8909F08F7E24E37B1937405A611`.
Todos os testes usam `-infiniteGachaValidation`.

O CLI `game-dev` não está disponível neste ambiente. Nenhum adaptador foi
instalado; as evidências são produzidas pelos runners Unity/Blender do projeto,
não por recibos selados de Game Development Studio. Nenhum serviço pago usado.

### Resultados finais

- 505 verificações de domínio; 50 gerações/roundtrips de seed.
- 432 combinações de roupas e 360 combinações de rosto/cabelo/porte.
- 576 amostras de orientação de lâminas; caminhada/corrida e novos ataques.
- 480 poses com medição de botas: nenhuma penetração negativa na amostra.
  Não é validação de todos os terrenos, roupas e poses possíveis.
- PlayMode: Nexus, equipamento ao vivo (incluindo lança), carta fixa/verso,
  entrada no combate e retorno; smoke de navegação, construção e NavMesh.
- Build Windows: 0 erros, 0 avisos; captura não vazia no executável a 1920×1080.
- Máximo do lote de 50: 14.154 triângulos de LOD0, 11 renderers por personagem.
- Medições locais em PERFORMANCE.md; hardware-alvo não certificado.
- Save SHA256 após testes:
  `0159D5E9054CAEE6938DD09E991F7278FB6BD8F33EDE27370480E698763569A4`.
- Backup SHA256 após testes:
  `9CA011AAFAB1ADACEC293FBD0B028164A3564875E9F22EF2225A0AC7E72C7B24`.

Ambos coincidem com o início da continuação. O checkpoint v0.44.3 também
permanece idêntico. A cena GachaDemo e as regras de gameplay não foram substituídas.
