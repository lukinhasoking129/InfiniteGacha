# Execução — v0.86.1

## Linha inicial

- Branch feat/popup-canvas-null; checkpoint anterior 7f60e55.
- Compilação gerenciada anterior à alteração: runtime/Editor aprovados,
  `ManagedCompile/20261005-162605/`. Não equivale a build Windows.
- Reproduzido no Unity sem GPU: V085DomainChecks.RunBatch exit 1 em
  HostChecks/20261005-162638-V085DomainChecks-RunBatch/unity.log.
  MissingComponentException em UiPopupLayer.Configure:37, WeaponDetails.
  É o mesmo caminho compartilhado do EquipmentDetails informado pelo dono.

## Hotfix

- V0861DomainChecks.RunBatch exit 0: PASS 818, dois wrappers fake null,
  duas exceções antigas reproduzidas e capturadas intencionalmente;
  200 reaberturas, Canvas/raycaster/fundo únicos, save/RNG idênticos.
- Evidência: popup-canvas-domain.txt e
  HostChecks/20261005-162821-V0861DomainChecks-RunBatch/.
- Suite: Tools/ValidatePopupCanvas.ps1 -FullSuite (78 métodos headless únicos).
  Relatório incremental em Regression-*/result.json. Resultado em andamento;
  não reutilizar PASS histórico como execução desta versão.

## Limites

Nenhuma captura, benchmark P03 ou certificação de Android/iOS.
Não reativar a suíte gráfica anteriormente suspensa. Guarda mantém reserva
de 4 GiB, máximo 80% de memória comprometida, Unity privado 5 GiB e dois
workers. Nada de encerrar programas do usuário ou elevar esses limites.
