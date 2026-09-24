# Gerar, inspecionar e ampliar o kit

## Jogar e revisar

Abra normalmente `Assets/Scenes/GachaDemo.unity`: humanos com as famílias
de equipamento suportadas usam os FBX no Nexus, nos previews e nas missões.
Personagens/famílias ainda fora da fatia usam o renderer anterior; isto é
compatibilidade, não arte finalizada. Retratos antigos continuam fixos até
o próximo avanço de estrela.

Para revisão sem campanha, abra `Assets/Scenes/CharacterVisualSlice.unity`:
botão direito gira, Espaço alterna armas, 1/2/3/4/5 alternam Idle/caminhada/
ataque/dano/queda. Esta cena usa pessoas de teste e não salva o jogo.

Menu Editor: **Infinite Gacha → Visual v044 → Character laboratory**.
Escolha seed, anatomia, função, estrelas e equipamento. Na v0.44.2 há controles
de rosto (0–5), cabelo (0–9) e porte (0 equilibrado, 1 esguio, 2 musculoso).
Use -1 para seleção pela seed; as substituições são apenas do laboratório.
Na v0.45.0 também há torso (0–5 civil, 6–11 combate), calças (0–5) e botas (0–2).
Armadura equipada escolhe automaticamente camada leve/média/pesada e camisa
ajustada em vez de aventais/mantos, para evitar sobreposição grosseira.
Selecione Lança, Machado ou Martelo e use Thrust, Chop ou Smash para inspecionar
os novos movimentos. Essas escolhas no laboratório não alteram o inventário.
Frente/Perfil/Costas
mostram a geometria real. “Gerar outra seed” só muda a amostra local.

## Reproduzir arte

Na raiz do projeto, PowerShell:

```powershell
& 'C:\Program Files\Blender Foundation\Blender 4.4\blender.exe' --background --python Tools/Blender/build_character_slice.py
```

Espere o Blender terminar antes de abrir/reimportar na Unity. Depois use
**Infinite Gacha → Visual v044 → Rebuild imported kit**. Os FBX são usados pelo
jogo; os `.blend` são fontes editáveis. O script é idempotente sobre os arquivos
da fatia, então faça checkpoint de alterações manuais antes de regenerá-los.

## Adicionar módulos

1. Preserve o rig e os nomes de ossos. Modele em Blender com Z para cima e
   frente em -Y; a conversão FBX é -Z/Y, já compensada pelo renderer Unity.
2. Use pesos normalizados e UVs. A cor de vértice `Palette.r` codifica
   `(categoria + 0.5)/16`, não é a cor final pintada.
3. Categorias: 0 pele, 1 cabelo, 2 tecido principal, 3 tecido escuro, 4 couro,
   5 metal, 6 latão, 7 íris, 8 linho claro, 9 linha/sola, 10 lábio, 11 emissão.
4. Exporte LOD0/1/2. Os módulos atuais são selecionados por prefixo em
   `ModularCharacterView.ConfigureModules`; ampliar o catálogo requer registrar
   o novo prefixo e a seleção no perfil. Não basta jogar um FBX na pasta.
5. Registre novas famílias em `ModularCharacterDefinition`, no importador e
   na resolução de equipamentos da view; ajuste sockets e poses com capturas.
   Use prefabs em `Assets/Prefabs/Equipment` com o material final serializado.
   Referenciar apenas o FBX sem material pode fazer a otimização do build
   remover UVs/cores que o shader atribuído em runtime precisa.
6. A lâmina cresce em Z no Blender; o centro físico de cada cabo é especificado
   em `MakeWeapon`, compensando a origem autoral do FBX.
   Preserve o transform de conversão do FBX; ajuste o socket, não o arquivo
   importado gerado pela Unity.
7. Malhas `Face0_LOD0` até `Face5_LOD2` e `Hair0_LOD0` até `Hair9_LOD2`
   são selecionadas por nome exato de variante + sufixo. Nos módulos de corpo,
   roupa e armadura, mantenha blendshapes `Slender` e `Powerful`, com a mesma
   deformação nas três LODs. Cabeça/cabelo não recebem esses canais.
8. Reexecute as verificações e confira as capturas. A aprovação provisória da
   fatia permitiu esta expansão; não representa aprovação de todo módulo futuro.

Slots novos: `Top0_`…`Top11_`, `Bottom0_`…`Bottom5_`, `Boots0_`…`Boots2_`,
`Belt_`, `ArmorLight_`, `ArmorMedium_`, `ArmorHeavy_`, todos com sufixos LOD0/1/2.
O perfil separa `top`, `bottom` e `boots`; não altere o fluxo RNG de cores/cabelo.
`outfit` permanece como valor legado usado pelos fixtures de revisão.
Para lanças, o socket de apoio usa o espaço da malha FBX, não o objeto raiz do
prefab, que tem conversão de eixos. `ModularWardrobeChecks` verifica essa relação.
As famílias históricas do inventário compartilham uma representação por categoria;
não existe ainda uma malha autoral específica para cada arma histórica.

## Reproduzir testes sem tocar no save

Todos os comandos Unity de validação devem conter **`-infiniteGachaValidation`**.
Para executar a sequência completa, incluindo build e captura do executável:

```powershell
& 'Tools/ValidateVisualSlice.ps1'
```

Exemplo:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\2022.3.62f3\Editor\Unity.exe' -batchmode -projectPath . -infiniteGachaValidation -executeMethod ModularCharacterBuild.ReleaseChecks -quit -logFile Logs/v044-release-checks.log
```

`ModularGameplayChecks.Run` e `GachaPlayModeBatchChecks.Run` usam PlayMode:
neles **não** passe `-quit`, pois o próprio runner encerra depois do teste.
Não execute duas instâncias Unity sobre a mesma pasta simultaneamente.

O probe URP é criado por `Tools/PrepareUrpProbe.ps1`, dentro de
`ValidationProjects/URP-v044`. Não distribua essa Library nem substitua o
manifest/pipeline do projeto principal pelos do probe. URP 14 é compatível
com a família Unity 2022.x conforme a [documentação Unity](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@14.0/manual/requirements.html).

## Orçamentos e limitações

Use `validation.txt` para o maior LOD0 e número de renderers realmente medidos.
O material Built-in tem passe de superfície + contorno, além de sombras quando
aplicáveis; **renderer não equivale a draw call**. `gameplay-profile.txt` mede o
jogo inteiro em Editor, incluindo cenário e UI legados.

`player-profile.txt` mede a cena isolada de dois personagens com renderização
explícita em RenderTexture 1920×1080 no executável. Isso valida que malhas e
shader sobreviveram ao build. O tempo desse loop não é FPS de apresentação nem
benchmark de uma batalha; contadores indisponíveis são identificados como tal.

`FILE_MANIFEST.csv` compara arquivos distribuíveis desta revisão contra o ZIP v0.45.0.
Ele não é uma comparação contra o HEAD do Git, que já possuía alterações antigas.
Para reempacotar, use `Tools/PackageVisualSlice.ps1` (não sobrescreve ZIP existente).

Há acabamento pendente de mãos, cabelo, roupas em poses extremas, LODs de rosto,
animações/transições e variedade. As capturas devem ser avaliadas como uma fatia
em revisão, não como promessa de equivalência artística a um jogo comercial.

## Evidência de movimento e catálogo da v0.44.2

O runner inclui `ModularRefinementChecks.Batch`: verifica transição, duração
do ataque, restauração de socket após IK e prioridade da morte; captura detalhes
e 300 quadros do controlador real em `ReviewWork/v044-motion` (não distribuídos).
`Tools/Blender/encode_motion_review.py` monta esses quadros no MP4 da galeria.
Não use esse filme offline para medir FPS do jogo.

O runner também inclui `ModularCatalogChecks.Batch`: 360 combinações de
anatomia/rosto/cabelo/porte, cobertura de 500 seeds, sentido dos joelhos e
flexão dos dedos. Captura os painéis em `Catalog/` e 60 quadros laterais da
caminhada. Para gerar os dois vídeos após a validação:

```powershell
& 'C:/Program Files/Blender Foundation/Blender 4.4/blender.exe' --background --python Tools/Blender/encode_motion_review.py
& 'C:/Program Files/Blender Foundation/Blender 4.4/blender.exe' --background --python Tools/Blender/encode_motion_review.py -- --walk
```

A seleção de rosto/porte/cabelo foi ampliada nesta revisão. As mesmas seeds
continuam reproduzíveis nesta versão, sem consumir o RNG do jogo ou modificar
o save, mas podem gerar um modelo diferente da v0.44.1. As paletas e proporções
anteriores foram preservadas. Cartas já fotografadas não são recapturadas pela
migração: seguem fixas até o avanço de estrela.

Na v0.44.3, `ModularGripChecks.Batch` também verifica o lado anatômico de
saída da lâmina (indicador/polegar). A galeria apresenta quatro closes de
frente/trás das duas mãos em `Grip/`; são 576 amostras de orientação testadas.
