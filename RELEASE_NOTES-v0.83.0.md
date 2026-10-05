# v0.83.0 — circulação local dos residentes

## Mudanças

- Preserva o caminho BFS em quatro direções e waypoints de 2,05 unidades.
- Snapshot de posições, antecipação, preferência pela direita, espera limitada
  por prioridade e teste contínuo do próximo deslocamento contra os demais.
- Distância entre centros de 0,72; desvios respeitam terreno e footprint dos
  edifícios. Não substitui NavMesh/pathfinding, nem afeta multidões de combate.
- Porta tem um ocupante por vez, inclusive ao sair do interior oculto. Quem
  aguarda permanece dentro, sem aparecer empilhado ou atravessar paredes.
- Bloqueios não reposicionam mais o residente em outra célula. Um destino
  persistentemente ocupado pode ser tentado novamente pelo planejador existente.
- Save 46, equipes, regras, RNG, arte protegida e limite visual normal preservados.

## Segurança

Branch `feat/resident-local-avoidance`; tag `checkpoint-pre-v083-resident-avoidance`
preserva `1ae9717`/v082. InputManager e demais alterações preexistentes não foram
incorporados. Save e backup pessoais não modificados. Nenhuma dependência nova.

## Arquivos

Lista completa em `Docs/0.83.0/FILES.md`: controlador, partial de integração,
três testes, runners, metadados, versão e documentação. Não houve edição nos
caminhos do agente de gráficos ou nas regras de simulação/combate.

## Testes e limitações

- Teste leve executa a fonte real do controlador com a DLL UnityEngine real.
  50 residentes, 1.200 passos: todos chegam; nenhuma distância abaixo do limite,
  nenhum salto, 0 bytes no laço aquecido. Testa cruzamento, frente a frente,
  destino ocupado, parede, porta, waypoint exato e sobreposição legada.
- Reproduz em um recorte matemático as condições antigas de bloqueio/recuperação;
  **não** é gravação do jogo antigo. Diagnóstico em `DIAGNOSTICO.md`.
- Compilação gerenciada runtime/Editor com 0 erros/avisos: `ManagedCompile/`.
  Isso não equivale a build Windows ou execução no Unity.
- Dono confirmou **validação parcial** por memória. Nenhum Unity foi lançado
  nesta etapa. Suíte integral (71 métodos), golden/replays em runtime, PlayMode,
  sequência de capturas com 20+ residentes e P03/player Windows **pendentes**.
- Benchmark local apenas do controlador: `Docs/Perf/RESIDENTS-v0.83.0.md`.
  Ele tem custo adicional frente à checagem matemática antiga; não promete
  ausência de regressão no jogo completo, 60 FPS ou orçamento móvel certificado.
- Android/iOS **[não validado em dispositivo]**. Sem novas telas/interações.

## Como testar

Os cinco passos estão em `Docs/0.83.0/CHECKLIST.md`. Não executar captura/build
sem memória livre suficiente; os limites anteriores do guarda não foram elevados.
