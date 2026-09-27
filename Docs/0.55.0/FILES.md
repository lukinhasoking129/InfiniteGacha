# Arquivos v0.55.0 — P17

Caminhos relativos à raiz. Novos assets acompanham seus `.meta` gerados pela Unity.
Nenhuma cena, rig, modelo, shader ou asset protegido foi alterado.
Lista individual de todos os caminhos do commit, incluindo metadados e
capturas, em `FILES.txt`. Builds/ZIPs são artefatos separados do Git.

## Novos

- Assets/Scripts/Worlds/WorldIdentityData.cs — schemas, papéis, estado e loader.
- Assets/Scripts/Worlds/WorldIdentityRules.cs — identidade/cultura/nomes determinísticos.
- Assets/Scripts/Worlds/WorldNamedHeroRules.cs — template, resolução e destaque.
- Assets/Scripts/Worlds/WorldStoryRules.cs — elegibilidade, comandos, log e memorial.
- Assets/Scripts/Worlds/WorldDialogueController.cs e .UI.cs — VN e log mouse/toque.
- Assets/Resources/Worlds/world-generation-v1.json, named-roles-v1.json, story-v1.json.
- Assets/Editor/WorldContentValidator.cs, WorldInspectorWindow.cs.
- Assets/Editor/V055DomainChecks.cs, V055PlayModeChecks.cs e .Capture.cs.
- Docs/Story/STORY_BIBLE.md, WORLD_GENERATION.md.
- Docs/Balance/DIFICULDADE_POR_MUNDO.md, Docs/Requests/p17-role-visuals.md.
- Docs/0.55.0 — checklist, galeria, provas/testes, inventário e capturas.
- RELEASE_NOTES-v0.55.0.md.

## Alterados

- Assets/Scripts/GameSaveData.cs, GameSaveService.cs, HeroInstance.cs,
  HeroIdentityRules.cs, ProceduralHeroGenerator.cs, WorldGenerationRules.cs,
  SummonBannerRules.cs, TowerRules.cs, Onboarding/FtueRules.cs e GachaUI.cs.
- Assets/Scripts/SummonArchiveUI.cs — mostra que chances de destaque são
  condicionais à raridade/classe elegível, sem fabricar magos em altar comum.
- Assets/Scripts/MissionSimulation.cs, MissionObjectiveRules.cs: binding de
  contexto/texto original para mundos novos, sem alterar o caminho legado;
  Localization/GameText.cs: fonte explícita para textos persistidos.
- Assets/Editor/InfiniteGachaBuild.cs; V054DomainChecks.cs (corrige uma premissa
  de teste, não o save real nem o comportamento da campanha anterior).
- Assets/Resources/Localization/pt-BR.json e en.json; Assets/link.xml.
- ProjectSettings/ProjectSettings.asset (versão; não o InputManager pré-existente).
- Tools/ValidateVisualSlice.ps1; README.md; Docs/Decisions.md, Architecture.md,
  Localization/REVIEW.csv e Visual-v044/CHECKLIST.md.
- Tools/PackageVisualSlice.ps1 — exclui diretórios DoNotShip do ZIP Windows;
  preserva os símbolos junto ao build para diagnóstico, sem remover arquivos.
- Assets/Editor/EditorEvidenceWriter.cs e ModularCharacterTools/ModularCharacterChecks.cs:
  fallback de evidência sem truncar arquivo histórico bloqueado por memory mapping
  Windows (1224); modelos, geração e asserções do teste preservados.

Capturas/documentos/registros antigos já modificados antes do P17 foram
preservados e não fazem parte do commit desta implementação. Executar a suíte
existente pode regenerar suas provas históricas; não confundir isso com uma
nova revisão de arte.
