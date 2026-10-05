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
- Evidência: V0861_DOMAIN_PASS 818 nos logs de
  HostChecks/20261005-162821-V0861DomainChecks-RunBatch/ e
  HostChecks/20261005-162958-V0861DomainChecks-RunBatch/.
  O texto original com dois casos fake null foi observado antes de
  V0452DomainChecks sobrescrever domain-checks.txt com seu agregado legado.
  A saída futura do teste foi separada para popup-canvas-domain.txt; não
  apresentar o agregado de V0452 como relatório desse novo teste.
- Suite: Tools/ValidatePopupCanvas.ps1 -FullSuite (78 métodos headless únicos).
  Relatório final parcial: Regression-20261005-162957/result.json.

## Resultado final parcial

- 25 métodos headless aprovados de 78 planejados; 27 tentados.
- V085PlayModeChecks.RunHeadlessBatch PASS 61, caminhos reais de arma/
  armadura/herói/confirmação/Configurações/invocação, incluindo raycasts.
  Este PASS ocorreu ANTES da adição do teste de 500 ciclos de lifecycle.
  Cópia do resultado original em popup-playmode-headless.txt.
- GachaDomainChecks: 505 verificações aprovadas. Golden P02: cinco andares
  e replays aprovados, sem alterar hashes do fixture ou da trilha.
- V085DomainChecks: falha de fixture (Native reopen ratchets) em EditMode.
  Causa: callback OnDisable de MonoBehaviour comum não dispara automaticamente
  nesse modo. Corrigido o teste, sem mexer na produção; novo
  V0861PlayModeChecks verifica 500 ciclos com callback nativo automático.
  Os dois ainda aguardam reteste: preflight final recusou lançar Unity.
- V054DomainChecks: guarda de memória interrompeu o processo (exit 125).
  Embora o log tenha V054_DOMAIN_PASS 434, NÃO considerar aprovado: o
  processo não encerrou normalmente. 51 métodos restantes não iniciados.
- Build Windows: preflight explícito bloqueado, nenhum player novo gerado.
- Sem error CS/warning CS nos logs da execução Unity desta versão.
  GUID inválido do .meta v083 corrigido antes das últimas compilações.
- Hashes finais de save/backup/golden iguais aos iniciais. Código: 42e4543.

## Limites

Nenhuma captura, benchmark P03 ou certificação de Android/iOS.
Não reativar a suíte gráfica anteriormente suspensa. Guarda mantém reserva
de 4 GiB, máximo 80% de memória comprometida, Unity privado 5 GiB e dois
workers. Nada de encerrar programas do usuário ou elevar esses limites.
O host começou com 61% comprometido; terminou a 87%, já sem Unity ativo.
Nos CSVs do guarda: pico 81% de commit, reserva mínima 6.270 MiB livres e
máximo 1.759 MiB privados do Unity. São métricas de segurança do host,
não benchmark do jogo nem demonstração de desempenho ou vazamento.
Não atribuir essa pressão a um aplicativo específico sem diagnóstico.
Também não apresentar a compilação/teste sem GPU como build visual aprovado.
