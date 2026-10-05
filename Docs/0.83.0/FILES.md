# Arquivos v0.83.0

## Novos

- Assets/Scripts/ResidentLocalAvoidance.cs (+ .meta)
- Assets/Scripts/NexusWorldView.ResidentTraffic.cs (+ .meta)
- Assets/Scripts/NexusWorldView.ResidentTerrain.cs (+ .meta)
- Assets/Editor/V083TrafficChecks.cs (+ .meta)
- Assets/Editor/V083DomainChecks.cs (+ .meta)
- Assets/Editor/V083PlayModeChecks.cs (+ .meta)
- Tools/CheckResidentTraffic.ps1
- Tools/ValidateResidentTraffic.ps1
- RELEASE_NOTES-v0.83.0.md
- Docs/0.83.0/{CHECKLIST,DIAGNOSTICO,TESTES,FILES}.md
- Docs/Perf/RESIDENTS-v0.83.0.md
- Provas geradas em Docs/0.83.0/: lightweight-result.json, LightChecks/ (JSON/CSV),
  ManagedCompile/ (logs e resultados), preservation.json.

## Modificados

- Assets/Scripts/NexusWorldView.cs — substitui a recuperação de trânsito por teleporte.
- Assets/Scripts/NexusWorldView.Residents.cs — controle da saída e distância de spawn.
- Assets/Scripts/PresentationPerformance.cs — flag de validação dedicada, não fluxo normal.
- Assets/Scripts/GachaUI.cs e ProjectSettings/ProjectSettings.asset — versão 0.83.0.
- Tools/InvokeGuardedUnityCheck.ps1 — encaminha flag isolada, limites inalterados.
- README.md, Docs/Decisions.md, Docs/Visual-v044/CHECKLIST.md.

Sem alterações em regras de missão/save, dependências, arte protegida ou input.
Modificações anteriores de InputManager e documentos históricos não pertencem
a esta entrega e não foram revertidas/incorporadas.
