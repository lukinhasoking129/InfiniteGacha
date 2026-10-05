# Arquivos — v0.86.1

## Código/configuração

- Assets/Scripts/UiPopupLayer.cs — checagem de componente Unity.
- Assets/Scripts/GachaUI.cs — versão 0.86.1.
- ProjectSettings/ProjectSettings.asset — somente bundleVersion.
- Assets/Editor/V0861DomainChecks.cs e .meta — casos nativos/200 aberturas.
- Assets/Editor/V0861PlayModeChecks.cs e .meta — 500 ciclos preparados.
- Assets/Editor/V085DomainChecks.cs — premissa correta de EditMode.
- Assets/Editor/V085PlayModeChecks.Scenarios.cs — integrar teste novo.
- Assets/Editor/V083PlayModeChecks.cs.meta — corrigir GUID inválido do teste.
- Tools/ValidatePopupCanvas.ps1 — suíte guardada, relatório e flags opt-in.

## Documentação

README.md, RELEASE_NOTES-v0.86.1.md, Docs/Decisions.md,
Docs/Visual-v044/CHECKLIST.md e os arquivos CHECKLIST.md, TESTES.md,
PRESERVACAO.md, FILES.md e REPRODUCAO.txt desta pasta.

## Evidências geradas

- ManagedCompile/20261005-162605/: compilação inicial runtime/Editor.
- HostChecks/*/result.json e host.csv: 29 processos guardados, incluindo
  reprodução anterior e teste isolado antes das 27 tentativas da suíte.
- Regression-20261005-162957/result.json: 25 PASS, uma falha de fixture,
  um stop de segurança e 51 métodos não iniciados.
- popup-playmode-headless.txt: resultado real PASS 61 copiado do runner v085.
- domain-checks.txt: agregado legado V0452, NÃO relatório de V0861DomainChecks.
- audio-domain-results.txt e repository-checks.txt: saídas dos runners antigos
  que usam a versão corrente como pasta de evidência.

Logs integrais do Unity permanecem localmente em HostChecks, não incluídos
no commit para evitar duplicação; o trecho da reprodução é preservado nesta entrega.
Sem arquivos de arte alterados, capturas novas ou build Windows certificado.
InputManager e relatórios históricos preexistentes não pertencem a este commit.
