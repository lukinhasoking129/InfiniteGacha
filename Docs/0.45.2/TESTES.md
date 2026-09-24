# Testes v0.45.2

## Regressões e regras

- 505 verificações principais passaram antes e depois das otimizações.
- Suítes independentes V032–V039 executadas, totalizando **697 verificações**
  com a suíte principal; mais os novos contratos específicos da v0.45.2.
- `V0452DomainChecks` verifica preservação do RNG/estado, amostragem distante,
  resposta imediata a dano, arma e ataque, migração em memória e integridade
  do arquivo real. Save de entrada: formato 41, 5 heróis, 12 equipamentos,
  5 equipes, 5 registros da Torre e 20 replays. Nenhum write no save real.
- `PerformanceRuntimeChecks` verifica UVs, geometria e transformações da
  combinação estática, preservação de colisores/objetivos e pureza do estado.
- Testes existentes de catálogo, roupas, joelhos, empunhadura, animação,
  cartas/equipamentos/gameplay, navegação, tutorial/chão, carga e replay
  executados. Resultado consolidado em `suite-results-final.json`.
- `V0452PlayModeChecks`: 12 residentes, mudanças repetidas de arma, grupos
  ampliados, três retornos, atualização sem reconstruções desnecessárias e
  capturas não vazias do jogo completo. Perfil bruto `Editor-optimized.json`.
- Build Windows: `build-result.txt`, **0 erros e 0 avisos**.

## Três verificações antigas atualizadas, sem mudar as regras

1. **V032:** esperava dois espaços de treino no nível 3 e gasto ao selecionar.
   Desde a implementação anterior, o segundo espaço é no nível 4 e o consumo
   ocorre ao iniciar a sessão. O teste agora verifica seleção sem gasto,
   início da sessão, consumo correto e ausência de EXP.
2. **V033:** escrevia diretamente no alias antigo `equippedConsumableId`
   de um herói cujo formato de carga já estava migrado. O teste agora equipa
   pela mesma API usada na preparação e confere a entrada do item na missão.
3. **V036:** cobrava `drowned_bells`/eclusa no segundo arco; o código anterior
   já implementava `grave_dawn`/coração funerário. Continuam obrigatórios os
   três andares de pistas e a operação simultânea final.

As falhas originais estão preservadas em `domain-checks-before-fixture-refresh.txt`
e no resultado inicial do runner. Não foram simplesmente removidas ou ignoradas.
Hashes anteriores demonstram que regras e testes eram idênticos ao ZIP v0.45.1.

## Falha da instrumentação detectada no executável

O primeiro par em `Rendered-AB` não é uma comparação concluída: a referência
renderizou, mas a candidata parou antes da medição ao criar o material do teste
de batching. `Unlit/Color` estava disponível no Editor, mas não no player.
O teste passou a carregar `Resources/ArenaFlat`, já incluído no jogo. Nenhum
novo shader foi adicionado. O par final é produzido em `Rendered-Final`.

O benchmark prolongado solicita trocas periódicas para exercitar geração e
descarte; a inspeção de cada arma efetivamente visível é adicionalmente coberta
por `V0452EquipmentChecks`: 60 trocas de seis famílias, alternância de armadura,
identidade do corpo preservada e retorno à base. A fixture remove explicitamente
a espada emprestada para que ela não esconda a arma de teste.
Também verifica 12 invalidações do cache da base por nível, posição e rotação,
além de uma atualização inalterada sem reconstrução.

O par final Windows (`Rendered-Final`) e o par adicional no Editor (`Editor-GC`)
terminaram com `V0452_PERFORMANCE_PASS`. O segundo torna visível o contador de
alocações ausente no player release. Ver `PERFORMANCE.md` para os resultados
mistos e as limitações, sem confundir suas resoluções e durações.

## Limites

Preservar os 20 registros de replay byte a byte durante a migração não equivale
a assistir e comparar integralmente cada gravação histórica. O teste de reprodução
executado é o cenário sintético da suíte V043. Campanha e NavMesh não foram alterados.
Testes automáticos de geometria não substituem aprovação artística de todas as poses.
Capturas de carga ampliada também não certificam todo o layout de lançamento.
