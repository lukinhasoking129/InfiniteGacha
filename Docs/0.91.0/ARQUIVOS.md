# v0.91.0 — arquivos da entrega

Lista das alterações deste remake, sem as centenas de mudanças preexistentes
em capturas/documentos, GameRenderer-High e InputManager. `.meta` mantidos com
GUIDs estáveis. Fontes temporários de compilação ficam em Temp (fora do Git).

## Modificados

- Assets/Editor/GachaUiSmokeChecks.cs
- Assets/Editor/ModularCharacterTools/ModularGameplayChecks.cs
- Assets/Editor/V046ContentPlayModeChecks.cs
- Assets/Editor/V054PlayModeChecks.cs
- Assets/Editor/V066PlayModeChecks.cs
- Assets/Editor/V068PlayModeChecks.cs
- Assets/Editor/V082PlayModeChecks.cs
- Assets/Scripts/AnimeUiPolish.cs
- Assets/Scripts/GachaUI.cs
- Assets/Scripts/GameSaveData.cs
- Assets/Scripts/HeroClassBadgeUI.cs
- Assets/Scripts/Localization/GameText.cs
- Assets/Scripts/NexusNavigationUI.cs
- Assets/Scripts/PartyManager.cs
- Docs/Decisions.md
- Docs/Visual-v044/CHECKLIST.md
- ProjectSettings/ProjectSettings.asset
- README.md

## Criados

- Assets/Editor/HeroRosterTestAccess.cs
- Assets/Editor/HeroRosterTestAccess.cs.meta
- Assets/Editor/V091DomainChecks.cs
- Assets/Editor/V091DomainChecks.cs.meta
- Assets/Editor/V091PlayModeChecks.Captures.cs
- Assets/Editor/V091PlayModeChecks.Captures.cs.meta
- Assets/Editor/V091PlayModeChecks.cs
- Assets/Editor/V091PlayModeChecks.cs.meta
- Assets/Resources/Localization/HeroRosterRemake.meta
- Assets/Resources/Localization/HeroRosterRemake/en.json
- Assets/Resources/Localization/HeroRosterRemake/en.json.meta
- Assets/Resources/Localization/HeroRosterRemake/pt-BR.json
- Assets/Resources/Localization/HeroRosterRemake/pt-BR.json.meta
- Assets/Scripts/HeroRosterCardView.cs
- Assets/Scripts/HeroRosterCardView.cs.meta
- Assets/Scripts/HeroRosterPreferences.cs
- Assets/Scripts/HeroRosterPreferences.cs.meta
- Assets/Scripts/HeroRosterQuery.cs
- Assets/Scripts/HeroRosterQuery.cs.meta
- Assets/Scripts/HeroRosterView.Collection.cs
- Assets/Scripts/HeroRosterView.Collection.cs.meta
- Assets/Scripts/HeroRosterView.Details.cs
- Assets/Scripts/HeroRosterView.Details.cs.meta
- Assets/Scripts/HeroRosterView.Options.cs
- Assets/Scripts/HeroRosterView.Options.cs.meta
- Assets/Scripts/HeroRosterView.cs
- Assets/Scripts/HeroRosterView.cs.meta
- Assets/Scripts/NexusNavigationUI.HeroCollection.cs
- Assets/Scripts/NexusNavigationUI.HeroCollection.cs.meta
- Assets/Scripts/RosterUiElements.cs
- Assets/Scripts/RosterUiElements.cs.meta
- Docs/0.91.0/CHECKLIST.md
- Docs/0.91.0/Captures/README.md
- Docs/0.91.0/DESEMPENHO.md
- Docs/0.91.0/DIAGNOSTICO.md
- Docs/0.91.0/ENTREGA.md
- Docs/0.91.0/HostChecks/20261006-123140-V091DomainChecks-RunBatch/host.csv
- Docs/0.91.0/HostChecks/20261006-123140-V091DomainChecks-RunBatch/result.json
- Docs/0.91.0/HostChecks/20261006-123140-V091DomainChecks-RunBatch/unity.log
- Docs/0.91.0/ManagedCompile/20261006-122857/Assembly-CSharp-host.csv
- Docs/0.91.0/ManagedCompile/20261006-122857/Assembly-CSharp.log
- Docs/0.91.0/ManagedCompile/20261006-122857/Assembly-CSharp.stderr.log
- Docs/0.91.0/ManagedCompile/20261006-122857/result.json
- Docs/0.91.0/ManagedCompile/20261006-122948/Assembly-CSharp-Editor-host.csv
- Docs/0.91.0/ManagedCompile/20261006-122948/Assembly-CSharp-Editor.log
- Docs/0.91.0/ManagedCompile/20261006-122948/Assembly-CSharp-Editor.stderr.log
- Docs/0.91.0/ManagedCompile/20261006-122948/Assembly-CSharp-host.csv
- Docs/0.91.0/ManagedCompile/20261006-122948/Assembly-CSharp.log
- Docs/0.91.0/ManagedCompile/20261006-122948/Assembly-CSharp.stderr.log
- Docs/0.91.0/ManagedCompile/20261006-122948/result.json
- Docs/0.91.0/ManagedCompile/20261006-123117/Assembly-CSharp-Editor-host.csv
- Docs/0.91.0/ManagedCompile/20261006-123117/Assembly-CSharp-Editor.log
- Docs/0.91.0/ManagedCompile/20261006-123117/Assembly-CSharp-Editor.stderr.log
- Docs/0.91.0/ManagedCompile/20261006-123117/Assembly-CSharp-host.csv
- Docs/0.91.0/ManagedCompile/20261006-123117/Assembly-CSharp.log
- Docs/0.91.0/ManagedCompile/20261006-123117/Assembly-CSharp.stderr.log
- Docs/0.91.0/ManagedCompile/20261006-123117/result.json
- Docs/0.91.0/ManagedCompile/20261006-133106/Assembly-CSharp-host.csv
- Docs/0.91.0/ManagedCompile/20261006-133106/Assembly-CSharp.log
- Docs/0.91.0/ManagedCompile/20261006-133106/Assembly-CSharp.stderr.log
- Docs/0.91.0/ManagedCompile/20261006-133106/result.json
- Docs/0.91.0/PRESERVACAO.md
- Docs/0.91.0/REFERENCIAS.md
- Docs/0.91.0/StaticChecks/20261006-134805/result.json
- Docs/0.91.0/StaticChecks/20261006-135824/result.json
- Docs/0.91.0/TESTES.md
- Docs/0.91.0/domain-result.txt
- Docs/0.91.0/query-benchmark.csv
- Docs/Localization/REVIEW-v0.91.0.csv
- RELEASE_NOTES-v0.91.0.md
- Tools/CheckHeroRosterRemake.ps1
- Tools/ValidateHeroRosterRemake.ps1
- Docs/0.91.0/ARQUIVOS.md

Os relatórios timestampados preservam inclusive tentativa interrompida. Novas
execuções podem adicionar evidências sem sobrescrever as anteriores. Nenhum
PNG de captura foi criado nesta etapa; Captures/ contém somente o aviso.
O `HostChecks/.../unity.log` bruto é preservado localmente, fora do commit
por conter identificadores da instalação/licenciamento. Resultados/CSV e
logs do compilador gerenciado integram o checkpoint; nenhuma evidência foi apagada.
