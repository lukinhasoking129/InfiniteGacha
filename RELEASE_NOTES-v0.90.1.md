# v0.90.1 — correção de compilação do NavMesh

06/10/2026. Branch `feat/navmesh-cleanup-v0901`. Base recuperável: `d7154ed`
e tag `checkpoint-v0900-partial`. Save permanece em 46.

## Correção

CS0103 em `TacticalNavMeshRuntime.cs:116`: o teardown ainda chamava
`paths.Clear()` depois da remoção do cache na v0.90.0. Removida essa linha;
conservada a limpeza do singleton ativo. Não muda regras de navegação,
resultados, RNG, equipamentos, arte ou dados persistidos.

## Arquivos

- `Assets/Scripts/TacticalNavMeshRuntime.cs`: remoção da chamada órfã.
- `Assets/Scripts/GachaUI.cs` e `ProjectSettings/ProjectSettings.asset`: 0.90.1.
- `Assets/Editor/V0901DomainChecks.cs` e `.meta`: regressão de destruição do
  componente não construído, componente substituído e componente ativo;
  fallback sem superfície e ausência de mutação do save isolado.
- README, Docs/Decisions, checklist visual e `Docs/0.90.1/`: diagnóstico e provas.

## Testes e limites

Runtime e Editor compilados pelo Roslyn fornecido com Unity 2022.3.62f3,
zero erros/avisos. Evidência: `Docs/0.90.1/ManagedCompile/20261006-111529/`.
Tentativa nativa interrompida durante a importação: memória comprometida 81%,
guarda de 80%, exit 125. O teste de teardown não chegou a executar; não há
certificação nativa/build nova. Save/backup/golden pessoal preservados por hash.
Detalhes em `Docs/0.90.1/CHECKLIST.md` e `PRESERVACAO.md`.

Não confundir compilação gerenciada com build Windows, execução de toda a
suíte ou validação gráfica. Este hotfix não encerra as pendências de replays,
portas, balanceamento, desempenho e PlayMode da v0.90.0. Sem capturas novas,
sem mudança visual; Android/iOS [não validado em dispositivo].
