# Arquivos e cenas — v0.45.1 (continuação da fundação v0.44.0)

O manifesto completo está em `FILE_MANIFEST.csv`: caminho, tamanho e SHA256 de
cada arquivo novo/modificado em relação ao ZIP preservado da v0.45.0. O Git já
estava com alterações anteriores; elas não foram revertidas nem atribuídas
automaticamente a esta versão.

## Esta continuação

v0.45.1: `ModularCharacterView` corrige o plano de ataque do machado/martelo e
seleciona TopLining/peças ajustadas sob armaduras. `CharacterVisualProfile`
descreve as peças realmente selecionadas. Fontes Blender, FBX, clips, prefabs
e shader refinados. `ModularPolishChecks` e capturas antes/depois são novos.
Versão, runners, galeria e checklist atualizados. Rig compartilhado preservado.

## Expansão anterior — v0.45.0

Fontes `Tools/Blender/build_character_slice.py`, modelos e fontes Blender
regenerados; 12 torsos/6 inferiores/3 botas/cinto e três proteções. Novos FBX e
prefabs Spear/Axe/Hammer, clips Thrust/Chop/Smash. Rig e material compartilhados.

Atualizados: CharacterVisualProfile, ModularCharacterView/Definition/Factory,
CharacterSliceStage, laboratório/importador, HeroPreviewPanel, versão e runners.
Novos: ModularFootPlacement, ModularWardrobeChecks, capturas/vídeo Wardrobe,
CONTINUATION-v045 e notas de release. Mecânicas e save sem alteração.

## Histórico preservado

Hotfix v0.44.3: orientação da lâmina em `ModularCharacterView.cs`, nova suíte
`ModularGripChecks.cs`, runner/versão, documentação e capturas regeneradas.
O punho de lâminas aponta para a frente no repouso; o teste rejeita a direção
invertida e a inclinação lateral para dentro do torso.
Naquele hotfix, fontes Blender/FBX e regras de gameplay permaneceram idênticos à v0.44.2.

Na revisão anterior: `build_character_slice.py`, `ModularCharacterView.cs`,
`CharacterVisualProfile.cs`, importador de blendshapes, controles do laboratório,
definições/versão, modelos/clips/prefabs regenerados e encoder dos vídeos.
Novo: `ModularCatalogChecks.cs`, painéis/vídeo em `Catalog/` e notas v0.44.2.
Shaders e gameplay foram preservados. O restante da lista abaixo registra
a fundação já existente nas versões 0.44.0/0.44.1.

## Cenas

- **Regenerada:** `Assets/Scenes/CharacterVisualSlice.unity`, laboratório independente.
- **Preservada:** `Assets/Scenes/GachaDemo.unity`, idêntica ao checkpoint.
  A fábrica de personagens existente integra o kit sem substituir a cena.
- **Isolado, não distribuído como projeto de produção:** `ValidationProjects/URP-v044`.
  O roteiro para reproduzi-lo está em `Tools/PrepareUrpProbe.ps1`.

## Arquivos existentes modificados

- `Assets/Scripts/GachaUI.cs`: versão exibida.
- `Assets/Scripts/ProceduralAvatarFactory.cs`: encaminhamento para FBX e ponte de animação.
- `Assets/Scripts/NexusWorldView.cs`: atividade dos residentes para o clip de trabalho.
- `Assets/Scripts/HeroPreviewPanel.cs`: descrição visual do mesmo perfil do modelo.
- `Assets/Scripts/HeroCardPortraitService.cs`: fotografia e isolamento dos testes.
- `Assets/Scripts/PreviewRenderer.cs`: bounds somente de renderers visíveis.
- `Assets/Editor/GachaUiSmokeChecks.cs`: reutilização da captura de Canvas.
- `Assets/Editor/ProceduralAvatarBatchChecks.cs`: testes do kit e regressão do legado.
- `Assets/Editor/InfiniteGachaBuild.cs`: build com cena de revisão e relatório.
- `ProjectSettings/ProjectSettings.asset`: versão 0.44.3.
- `README.md` e `.gitignore`: instruções e exclusão dos artefatos do probe/backups Blender.

## Grupos criados

- `Tools/Blender/`: geração da malha/rig/UV/LOD/clips, exportação FBX e renders.
- `Assets/Art/Source/Blender/`: três fontes `.blend` e orçamento de geometria.
- `Assets/Art/Characters/Generated/`, `Assets/Art/Equipment/Generated/`,
  `Assets/Art/Animations/`: FBX, clips importados e Avatars Humanoid.
- `Assets/Art/ModularCharacters/Textures/`: atlas de superfícies.
- `Assets/Materials/Characters/` e `Assets/Resources/ManhwaCharacter.shader`:
  material e shader Built-in.
- `Assets/Prefabs/Characters/` e `Assets/Prefabs/Equipment/`: prefabs reutilizáveis.
- `Assets/Resources/VisualDefinitions/`: definição ScriptableObject acessível em runtime.
- `Assets/Scripts/Visuals/`: perfil determinístico, seleção/instanciação, apresentação e cena de revisão.
- `Assets/Editor/ModularCharacterTools/`: importação, laboratório e validação.
- `Tools/URP/`: shader/probe/manifest exclusivos do teste separado.
- `Tools/ValidateVisualSlice.ps1`, `Tools/WriteVisualManifest.ps1` e
  `Tools/PackageVisualSlice.ps1`: reprodução de testes, manifesto e empacotamento.
- `Docs/Visual-v044/` e `RELEASE_NOTES-v0.44.0.md`: checklist, evidências e instruções.

## Preservação verificada

Save e backup conservaram os hashes registrados na abertura da tarefa:

```text
Save:   0159D5E9054CAEE6938DD09E991F7278FB6BD8F33EDE27370480E698763569A4
Backup: 9CA011AAFAB1ADACEC293FBD0B028164A3564875E9F22EF2225A0AC7E72C7B24
```

O manifest de pacotes e o pipeline do projeto principal não foram migrados.
As regras existentes continuam cobertas pelas 505 verificações de domínio.
