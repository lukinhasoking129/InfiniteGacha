# Arquivos — v0.89.0

## Código de jogo

- `Assets/Scripts/ResidentDestinationReservations.cs` (+ `.meta`): leases de célula.
- `Assets/Scripts/NexusWorldView.ResidentDestinations.cs` (+ `.meta`): destinos de
  atividade, liberação e suavização da rotação.
- `Assets/Scripts/NexusWorldView.cs`: aquisição antes do passo/porta e esperas.
- `Assets/Scripts/NexusWorldView.Residents.cs`: seleção/liberação de destino.
- `Assets/Scripts/NexusWorldView.ResidentTraffic.cs`: snapshot em duas fases.
- `Assets/Scripts/NexusWorldView.LivingResidents.cs`: reserva de bancos/filas.
- `Assets/Scripts/ResidentLocalAvoidance.cs`: espera em endpoint ocupado.
- `Assets/Scripts/GachaUI.cs`, `ProjectSettings/ProjectSettings.asset`: versão.

## Testes e ferramentas

- `Assets/Editor/V089DomainChecks.cs` (+ `.meta`).
- `Assets/Editor/V089PlayModeChecks.cs` (+ `.meta`).
- `Assets/Editor/V089TrafficProbe.cs` (+ `.meta`): reprodução anterior à correção.
- `Tools/ValidateResidentDestinations.ps1`: suíte, build, captura opt-in e retomada
  por relatório depois de uma interrupção segura; não ignora métodos reprovados.
- `Tools/CompareResidentTraffic.ps1`: microbenchmark pareado das fontes reais.
- `Tools/FinalizeResidentValidation.ps1`: consolidação por último resultado,
  cobertura esperada, histórico de interrupções e hashes de preservação.
- `Tools/InvokeGuardedUnityCheck.ps1`: whitelist de stress do runner V089;
  limites de memória e prioridade mantidos.

## Documentação e provas

- `README.md`, `RELEASE_NOTES-v0.89.0.md`, `Docs/Decisions.md`.
- `Docs/Visual-v044/CHECKLIST.md`: adendo da correção.
- `Docs/0.89.0/`: checklist, diagnóstico, preservação, testes, esta lista, review
  antes/depois e resultados consolidados.
- `Docs/0.89.0/Baseline/`, `After/`: PNGs reais, trajetórias, contadores e perf.
- `Docs/0.89.0/HostChecks/`: `result.json`/`host.csv` por invocação, incluindo
  tentativas interrompidas/falhas preliminares. Logs brutos ficam locais, pois
  contêm metadados de host/licenciamento.
- `Docs/0.89.0/Regression-*`, `PairedPerf-*`: relatórios de execução preservados.
- `Docs/Economy/v0.89.0/`: saídas novas da suíte P21, sem alterar relatórios antigos
  no commit da tarefa.

Não foram editados assets de arte protegidos, pacotes, formato de save ou o save
pessoal. Alterações preexistentes em InputManager, capturas históricas e release
notes antigas ficam fora dos commits da tarefa. O build fica em `Builds/`, fora
do Git; não substitui builds/checkpoints anteriores.
