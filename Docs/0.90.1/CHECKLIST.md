# v0.90.1 — CS0103 / TacticalNavMeshRuntime

## Resultado

- [validado] Causa identificada: única referência ao cache removido em
  `OnDestroy()`. Corrigida sem recriar o cache ou modificar a navegação lógica.
- [validado] Runtime e Editor recompilados com referências reais da Unity,
  0 erros / 0 avisos; ManagedCompile/20261006-111529/result.json.
- [parcial] Teste nativo de teardown criado e compilado, mas não executado:
  Unity foi interrompido durante a importação por commit de memória de 81%
  (limite 80%). Exit 125, 128,21 s; não é falha de assertion nem PASS.
  `HostChecks/20261006-111607-V0901DomainChecks-RunBatch/result.json` e host.csv.
- [pendente] Suíte integral, PlayMode geral, P21, Windows build e P03 da
  v0.90.0 continuam sem certificação. Não são abrangidos pela compilação acima.
- [pendente] Android/iOS [não validado em dispositivo].

Sem arte, UI ou gameplay novo; captura visual não se aplica à correção.
Nenhum save pessoal escrito; envelope 46 inalterado. Hashes de preservação
registrados em `PRESERVACAO.md`. Sem dependências ou ajustes de limites
de memória. Mudanças preexistentes do dono preservadas.

## Como testar em cinco passos

1. Abrir o projeto com Unity 2022.3.62f3 e aguardar a recompilação dos scripts.
2. Confirmar no Console a ausência de CS0103 sobre `paths`.
3. Com margem de memória e sem outro Unity aberto, executar o teste isolado:
   `Tools/InvokeGuardedUnityCheck.ps1 -Project "<pasta do projeto>" -Method V0901DomainChecks.RunBatch -Version 0.90.1 -NoGraphics`.
4. Conferir `navmesh-cleanup-domain.txt` e o resultado do guard em HostChecks;
   destruição da superfície antiga não pode limpar a substituta ativa.
5. Antes de distribuir a v0.90.x, completar separadamente o runner
   `Tools/ValidateProductionStability.ps1 -Native -FullSuite -BuildWindows`.
   Nenhum PASS parcial substitui essa validação.
