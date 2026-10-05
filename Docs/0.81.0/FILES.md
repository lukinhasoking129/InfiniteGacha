# Arquivos da revisão v0.81.0

## Regras e dados

- Assets/Scripts/NexusEconomyRules.cs: coleta/produção sem teto de ouro;
  guarda int32 sem descarte, avisos específicos de materiais.
- Assets/Scripts/Retention/ReturnRules.cs: login/Agenda/evento/Códice liberados
  por saldo de ouro; idempotência e materiais preservados.
- Assets/Scripts/NexusBuildingCatalog.cs e Content/ContentCatalogDocuments.cs:
  sem campos/benefícios de capacidade de ouro.
- Assets/Resources/Content/v1/buildings.json e balance.json: campos obsoletos
  removidos; descrição do Armazém legado corrigida.

## Interface e versão

- Assets/Scripts/GachaUI.cs e GachaUI.ResourceCapacity.cs: saldo simples,
  sem alerta/link; versão 0.81.0.
- Assets/Scripts/NexusNavigationUI.ResourceCapacity.cs e NexusBaseRules.cs:
  capacidade apenas de materiais.
- Assets/Resources/Localization/{pt-BR,en}.json e Items/{pt-BR,en}.json;
  Docs/Localization/REVIEW.csv: textos atualizados e revisão humana EN marcada.
- ProjectSettings/ProjectSettings.asset: bundleVersion; InputManager não incluído.

## Testes/ferramentas

- Novos Assets/Editor/V081DomainChecks, V081EconomyChecks, V081PlayModeChecks
  (.cs/.meta): domínio, comparação pareada e interface delimitada.
- V046ContentValidation, V0463DomainChecks, V047LocalizationChecks,
  V070DomainChecks/PlayModeChecks e V076DomainChecks: expectativas antigas do
  teto substituídas pela regra pedida, sem retirar cobertura de materiais.
- Tools/CheckItemsData.ps1 e novos ValidateUncappedGold.ps1 e
  WriteUncappedGoldReport.ps1 (consolida evidências, não executa Unity).

## Documentação/provas

- README.md, RELEASE_NOTES-v0.81.0.md, Docs/Decisions.md e adendo no
  Docs/Visual-v044/CHECKLIST.md.
- Docs/0.81.0/: checklist, diagnóstico, manifesto, testes, baseline JSON,
  logs/host/results, galeria e capturas delimitadas.
- Docs/Economy/v0.81.0/: CSVs P21/P29 e modelo pareado; OURO-v0.81.0.md.

Não editar arte/visual protegida, saves pessoais, InputManager preexistente,
ZIPs/checkpoints ou incorporar relatórios antigos modificados pelo runner.
