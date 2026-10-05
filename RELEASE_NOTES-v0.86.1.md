# v0.86.1 — correção de Canvas ausente em detalhes

## Mudanças

- UiPopupLayer.Install/Configure usam checagem explícita `== null`, compatível
  com wrappers nativos ausentes de UnityEngine.Object. O `??` antigo podia
  manter um Canvas inexistente e lançar MissingComponentException.
- Mantém prioridade compartilhada, backdrop, raycaster, pai e âncoras;
  não obriga cada tela a fornecer um Canvas nem muda a simulação.
- Teste nativo V0861DomainChecks, ciclo real V0861PlayModeChecks e runner
  protegido de regressão completo.
- Corrigida a premissa de lifecycle no teste EditMode v085; callback automático
  é verificado em PlayMode, sem modificar o lifecycle de produção.
- Corrigido GUID de 33 caracteres no .meta do teste Editor v083 (não era
  referenciado por outros assets). Não altera arte ou assets de gameplay.
- Versão de apresentação 0.86.1; formato do save permanece 46.

## Arquivos

- Assets/Scripts/UiPopupLayer.cs, GachaUI.cs.
- Assets/Editor/V0861DomainChecks.cs e .meta.
- Assets/Editor/V0861PlayModeChecks.cs e .meta, V085DomainChecks.cs,
  V085PlayModeChecks.Scenarios.cs, V083PlayModeChecks.cs.meta.
- ProjectSettings/ProjectSettings.asset (somente versão).
- Tools/ValidatePopupCanvas.ps1.
- README.md, Docs/Decisions.md, Docs/Visual-v044/CHECKLIST.md.
- Esta nota e Docs/0.86.1/CHECKLIST.md, TESTES.md, PRESERVACAO.md,
  relatórios de compilação e runners guardados.

## Testes e limites

Reprodução anterior: V085DomainChecks exit 1, Canvas ausente em Configure:37.
Compilação gerenciada inicial runtime/Editor aprovada. Hotfix: teste nativo
PASS 818, dois casos fake null reproduzidos e 200 reaberturas.
PlayMode real v085 PASS 61 e 505 checks principais/P02 aprovados. Suíte
parcial: 25/78 métodos aprovados; uma premissa do teste EditMode corrigida
aguarda reteste, V054 foi interrompido pelo guarda e 51 métodos não iniciados.
Novo teste automático de 500 ciclos preparado, ainda não executado.
Preflight de build bloqueado por memória; nenhum player novo certificado.
Resultados finais/limites em Docs/0.86.1/TESTES.md. Save/backup/golden intactos.
Não há captura nova enquanto a orientação de suspensão gráfica permanece.
Build/aceite visual/dispositivos não são presumidos pelo teste sem GPU.
Nenhum asset/pacote novo. Android/iOS [não validado em dispositivo].
