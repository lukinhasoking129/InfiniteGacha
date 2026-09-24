PICK ME UP INFINITE GACHA
Versão: v0.43.0
Unity: 2022.3.62f3

INSTALAÇÃO

1. Extraia o ZIP completo em uma pasta nova.
2. No Unity Hub, adicione a pasta que contém Assets, Packages e ProjectSettings.
3. Abra Assets/Scenes/GachaDemo.unity e aguarde a compilação.
4. Pressione Play. A tela inicial deve exibir v0.43.0.

Use o projeto completo. Não copie somente Scripts: o jogo também utiliza assets,
metadados, shader e texturas dentro de Assets/Resources. Saves antigos são
migrados sem apagar o original automaticamente.

RESUMO

- Novo jogo: 0 gemas e 1000 ouro.
- Base inicial: Centro da Cidade, Sala de Invocação, Câmara de Síntese, Campo de
  Treino, Portão do Espaço-Tempo, Dormitório e Arsenal.
- Construções e melhorias usam materiais e gemas, alcançam o Nível 10 e mudam
  visualmente nos marcos de expansão e segundo andar.
- Cafeteria, Forja, Carpintaria e Reforço são anexos. Podem encostar na instalação
  principal ou continuar uma cadeia conectada por outros anexos. Os três anexos do
  Arsenal permitem formar a Oficina 3x3.
- A fabricação mostra chance e penalidades antes de confirmar. Pode ser automática
  ou manual, com dificuldade, minigame, tempo, vidas e super sucesso.
- Combinações de habilidade exigem sinergia, rejeitam opostos e assimilam as duas
  habilidades de origem. A linhagem impede ciclos; o limite é 10 para ★1, 15 para
  ★2 e cresce em cinco espaços por estrela.
- Heróis ★1 param no nível 10 e precisam evoluir para ★2; cada estrela amplia o
  limite até o máximo absoluto 99. Dormitórios determinam o limite real de pessoas no
  inventário, e equipamentos podem receber um vínculo pessoal.
- O nível não é reiniciado ao subir de estrela. Estrelas maiores elevam a EXP
  necessária para cada nível, além de ampliarem o limite máximo.
- Referência de balanceamento: um ★2 forte no nível 15 precisa de 120 XP para o
  próximo nível e pode alcançar 35 FOR, 32 RES, 10 INT, 30 AGI e sete skills
  7/4/4/4/3/2/1. Isso não aparece como uma estatística única de poder.
- Cartas exibem no topo um emblema próprio da classe; o retrato só é recapturado
  ao subir de estrela, como antes.
- Cada herói carrega 1 consumível pequeno por padrão. A bolsa de cintura de couro,
  fabricada na Carpintaria ou Oficina, comporta 3 pequenos ou 1 médio e 2 itens
  gerais. Frascos podem quebrar por impacto ou durante o manuseio.
- Botão direito + arrasto gira a câmera 360°; esquerdo arrasta; roda aplica zoom.
- No modo de construção, clique para fixar a prévia antes de usar Confirmar.
- Pessoas sem arma forjada recebem somente uma Espada enferrujada temporária na
  missão. Profissões civis podem lutar e treinar; trabalhar na base é uma escolha
  de eficiência do jogador, não uma proibição rígida.
- Itens possuem durabilidade, fio e ferrugem; podem quebrar em missão. A Forja
  libera fabricação metálica, a Carpintaria libera arcos/bestas/cajados e a
  Instalação de Reforço libera MELHORAR e MANUTENÇÃO. A Oficina reúne as três.
- A Oficina fundida mantém departamentos independentes de Ferraria, Carpintaria
  e Armaria, cada um com chefe e assistentes.
- Funções de Longo alcance e Controle entram na rotação da equipe e ocupam posições
  diferentes nas formações. Alcance de arma e terreno elevado alteram o combate.
- Plataformas com rampas entram no NavMesh e concedem vantagem de terreno.
- Compostura, Resistência à Dor e Berserk interagem com Sanidade e podem despertar
  ou subir de nível em situações extremas.
- Até cinco equipes podem ser montadas; um herói só pertence a uma por vez.
- Após o andar 5, dungeons diárias repetíveis mudam de tipo, dificuldade e material.
  Existem Minas, Florestas, Planaltos, Aleatória e Mista, de Fácil a Infernal.
  A equipe coleta depósitos e os leva ao portal; fauna neutra só revida se caçada.
- Missões diárias são contratos de combate únicos do dia e aparecem separadas das
  dungeons diárias. A primeira conclusão diária da dungeon dá 4 gemas; repetições
  completas dão 1 gema, além da coleta.
- A cada dez andares surge uma Dungeon de Exploração de conclusão única. Ela possui
  inimigos ativos, materiais raros, Pedras de Avanço e recompensa elevada em gemas.
  Ao contrário da dungeon diária, a equipe não pode sair livremente após entrar.
- Rejogar um andar preserva inimigos, objetivo, mapa e recompensas integrais. Andares
  mais altos pagam mais e missões especiais recebem bônus adicional.
- A Torre arquiva até 20 replays gravados. Assistir reproduz estado e comandos em
  uma cópia isolada, sem gastar itens, alterar heróis ou conceder recompensas.
- Até o décimo andar a base é chamada SALA DE ESPERA. Ao concluir o marco, seu nome
  verdadeiro persistente é revelado na tela inicial, na base e nos menus.
- A sala de recuperação apenas oferece um ambiente seguro. Condicionamento por dor
  ou fogo é uma decisão autônoma de cada herói durante o descanso, não um comando.
- Materiais têm rank imutável: Madeira Comum é F, Pedras de Atributo básicas são
  D- e Madeira da Árvore da Vida é S. Carne de caça pode ser cozinhada na Cafeteria.
- Equipamentos altos podem possuir fogo, raio, retorno espacial, gelo, roubo de
  vida ou proteções especiais; itens fabricados não usam mais nomes “da Oficina”.
- Andares concluídos podem revelar uma pista e um objetivo ligado ao próximo andar.
- Heróis ★1 sempre chegam sem equipamento; invocados de raridade maior podem trazer
  armas e armaduras coerentes com sua função.
- Ferimentos físicos e fadiga são curados ao retornar. Trauma, cicatrizes mentais
  e mortes continuam persistentes.
- A invocação comum gera ★1–★3 em 82,3% / 15% / 2,7%. ★4/★5 exigem o altar
  avançado ou condição especial.
- Cada andar novo da Torre possui um objetivo persistente, dividido em uma ou
  mais fases no mesmo território contínuo, sem telas de escolha entre etapas.
- Um NavMesh tático é gerado em runtime. Heróis e inimigos contornam árvores,
  rochas, cristais, ruínas e limites enquanto cumprem as ordens.
- A arena usa câmera elevada em perspectiva, terreno contínuo, shader toon,
  pós-processamento anime e paisagem que ultrapassa os limites navegáveis.
- No combate, segure o botão direito e arraste para girar livremente, use a roda
  para zoom e Tab para alternar o herói seguido. No automático, também é possível
  clicar diretamente no herói que deve ser o foco da câmera.
- Todos os PNGs de bioma e NexusStoneAnimeV2 aparecem nos pisos 3D. Na arena,
  a malha usa UV contínua por célula e textura repetível, sem esticar um único PNG.
- Avatares procedurais possuem rosto, cabelo e proporções anime refinados. Armas,
  escudos e armaduras equipados aparecem no modelo e variam visualmente por rank.
- A separação entre agentes respeita os 50×36 do andar e não os antigos 10×7,
  eliminando o salto ocasional para o centro do mapa.
- A Síntese concede apenas EXP residual baixa, proporcional às estrelas do
  material. Atributos e heranças dependem da pessoa consumida, e o resultado
  mostra exatamente o que o receptáculo recebeu.
- Ao invocar uma pessoa, seu nome, classe e número de estrelas aparecem no cartão
  imediatamente; informações ocultas continuam reservadas aos detalhes.

Consulte RELEASE_NOTES-v0.38.0.md para roteiro de teste, arquivos alterados,
validações e limitações conhecidas.
