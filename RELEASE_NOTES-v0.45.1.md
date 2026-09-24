# v0.45.1 — Empunhadura do machado e acabamento do kit

Sem novas mecânicas. A campanha, o formato do save e o pipeline principal
Built-in continuam os mesmos. Checkpoint completo: ZIP da v0.45.0 preservado.

## Alterações

- Machado: cabeça acima da mão no repouso, corte voltado para a frente e golpe
  no plano da lâmina. O teste compara o lado cortante com seu deslocamento real,
  além do encaixe na palma. A mão secundária mantém uma pose de guarda.
- Martelo aproveita o posicionamento de ferramenta, com seu clip próprio.
- Camada TopLining exclusiva sob armaduras; calças/botas ajustadas sob caneleiras
  médias/pesadas, preservando as peças da seed quando a armadura é retirada.
- Cobertura da pele vestida: faces internas do torso/braço superior não são
  desenhadas. Pesos de mangas alinhados aos braços. Não é física de tecido.
- Placas da armadura média seguem a curvatura do couro, evitando o recorte
  anterior em fragmentos. Material metálico, tecido, couro e cabelo revisados.
- Olhos amendoados, pálpebras/sobrancelhas revisadas e volume das mechas ajustado.
- Ciclos Idle/Walk/Run fecham no último quadro; passada/balanço e transferência
  de peso dos ataques foram refinados, sem mover o personagem da simulação.

## Revisão

Abra `Docs/Visual-v044/REVIEW.html`: comparações v0.45.0/v0.45.1, mãos,
perfil do machado, vídeo das três armas e caminhada. São renders reais,
não conceitos gerados. Os vídeos offline não são medições de FPS.

No Editor: **Infinite Gacha → Visual v044 → Character laboratory**.
Escolha Axe + Chop, Warhammer + Smash e as três armaduras. Alterne frente,
perfil e costas. Trocar armadura/equipamento não deve alterar a seed nem a
frente já registrada da carta. Na cena CharacterVisualSlice, Espaço alterna
armas e 3 mostra o ataque. O laboratório não modifica o save.

Os fontes Blender/Python, FBX, prefabs, materiais e definição ficam nas mesmas
pastas da versão anterior, preservando referências. O relatório exato de
arquivos é `Docs/Visual-v044/FILE_MANIFEST.csv`, comparado com a v0.45.0.

## Limitações

Ainda existem limitações de dedos, ombros, tecido, poses extremas e famílias
de equipamento legadas. O corpo vestido não é um módulo para personagem sem
camisa: uma futura roupa descoberta precisará da cobertura correspondente.
Pés usam o plano/elevação da simulação, sem IK independente em qualquer declive.
Nem anatomia nem animações atingiram acabamento comercial. Não há certificação
de 60 FPS em GTX 1060/RX 580; consultar o perfil e a checklist completos.

A comparação URP continua separada; não ocorreu migração global nesta versão.

## Validação final

505 checks de domínio; 50 seeds/roundtrips; 360 combinações de rosto/cabelo/
porte; 432 de roupas; 576 amostras de lâminas; 1.440 de machado; testes PlayMode
de Nexus/cartas/equipamento/combate/retorno. Build Windows: 0 erros e 0 avisos.
Executável testado com renderização 1920×1080 não vazia, inspecionada em captura.
Save e backup mantiveram seus hashes originais. Os relatórios ficam em
`Docs/Visual-v044/`; logs e artefatos gerados não entram no ZIP do projeto.

Limite do lote: 12.236 triângulos de LOD0 e 11 renderers ativos por personagem.
O perfil local do jogo completo ainda tem custo elevado (Editor 640×480:
mediana 26,42 ms, P95 47,06 ms). Não é benchmark do hardware-alvo nem evidência
de ganho de FPS. A aceitação artística desta revisão depende da avaliação das
capturas/vídeos, não apenas de os testes passarem.
