# v0.88.0 — filtros amplos no inventário

## Mudanças

- Armas: filtro por Espada, Adaga, Machado, Lança, Arco, Besta, Impacto, Cajado, Arma de Fogo, Escudo e Arremesso, mais Todos.
- Armaduras: 22 variantes agrupadas nas 11 ArmorFamily existentes. Trocar categoria continua reiniciando o subtipo.
- Nome, enum e detalhes específicos do equipamento não mudam. Nenhuma alteração em gacha, taxonomia, porte, combate, RNG ou save (formato 46).
- Rótulos em PT-BR/EN nas tabelas existentes; pseudo-localização reutilizada.

## Arquivos

- `Assets/Scripts/NexusEquipmentInventoryUI.cs`, `EquipmentInventoryFilter.cs`, `GachaUI.cs`.
- `Assets/Resources/Localization/Items/{pt-BR,en}.json`.
- `Assets/Editor/V088DomainChecks.cs`, `V088PlayModeChecks.cs`, `V088PlayModeChecks.Captures.cs`; expectativa de agrupamento em V070PlayModeChecks.
- `ProjectSettings/ProjectSettings.asset`, `Tools/ValidateEquipmentFamilies.ps1`, README e documentação desta versão/decisões.

## Validação e limites

Domínio PASS 2.076, PlayMode sem GPU PASS 148, gráfico PASS 323 / 16 capturas.
82 métodos headless aprovados, incluindo 505 checks principais, P02/replays
idênticos, P21 PASS 57.552 com hash determinístico igual à v0.87.0.
Windows Succeeded, 0 erros / 0 avisos no BuildReport. Save/backup preservados.
Evidências finais em `Docs/0.88.0/CHECKLIST.md`, `TESTES.md` e HostChecks. Runner:
`Tools/ValidateEquipmentFamilies.ps1 -FullSuite -CaptureUI -BuildWindows`.
Uma tentativa gráfica inicial falhou por scroll incorreto da fixture ao clicar
Katana fora do viewport; reteste corrigido aprovado, histórico preservado.
Capturas delimitadas a Itens;
regressão gráfica global permanece suspensa. Android/iOS [não validado em dispositivo].
EN requer revisão humana. Nenhum caminho de arte protegido editado.
