# Testes — v0.73.0

## Isolamento

Runners usam `-infiniteGachaValidation`, dois workers, execução sequencial,
4096 MB livres, limite de commit 80% e Unity private 5120 MB. Nenhum limite
foi relaxado. Checkpoint anterior e alterações preexistentes preservados.

Save pessoal/backup observados com SHA256
`7443D31D2573807AD41D728D2609CF9B3F68581936EB83BD6C0A6427F83EF647`
(ambos), 22 heróis, 52 equipamentos, 20 replays. Última gravação dos dois:
03/10/2026 22:41:17, anterior ao primeiro Unity da tarefa (22:45:43).
O hash da entrega anterior era diferente: não foi regravado pelos runners
desta tarefa. Comparação de fechamento: ambos os hashes acima continuam
idênticos após a suíte, build e repetição dos checks novos. Nenhum reset.

## Linha de base

- `GachaDomainChecks.RunBatch`: 505 checks, saída 0.
- `V0454GoldenMasterChecks.RunBatch`: cinco andares/replays, saída 0.
- Primeira tentativa usou nome inexistente `InfiniteGachaDomainChecks`;
  saída 1 registrada, corrigida para o entrypoint real, sem alteração de regra.

## Desenvolvimento

Primeira compilação dos testes novos encontrou nome de propriedade errado
e variável local em curto-circuito; ambos corrigidos. Falhas não ocultadas:
logs em HostChecks. Rodada seguinte domínio 405/PlayMode 23 passaram.
Após incluir dado órfão: domínio 406; após reforçar construção/fusão real na
segunda seção: 407. Rodada final: 452 ms agregados em
`fusion-domain-checks.txt`; não é medição de GPU/FPS ou latência por construção.

## Fechamento

- `guarded-fusion-20261003-225959.json`: 12 métodos de teste aprovados;
  `guarded-suite-20261003-230447.json`: 34 aprovados. Três se repetem entre
  os runners: 43 métodos distintos, 46 execuções. Inclui os 505 checks
  legados e suites de dados, eventos, localização, mobile, visual sem GPU,
  áudio, VFX, FTUE, morte, Torre, base, progressão, feitos e inventários.
- `V073DomainChecks.RunBatch`: PASS 407. Adjacência principal–anexo,
  anexo–anexo/cadeia, casos negativos, 12 ordens de sete instalações alheias,
  rotação, múltiplas seções, ambas as receitas construídas/fundidas, falha
  sem gasto, dado órfão e reload. Resultado próprio, sem conflitar com o
  `domain-checks.txt` que o runner legado escreve nesta mesma pasta.
- `V073PlayModeChecks.RunHeadlessBatch`: PASS 23; entrada real BeginPlacement
  com seis construções alheias, Oficina e sugestões confirmadas do Salão.
  O ghost é fixado por reflexão no teste sem GPU; não certifica raycast/toque.
- Golden P02: estados/trilhas/replays dos andares 1, 2, 5, 10 e 20 idênticos.
  Arquivo de baseline não regravado, SHA256
  `27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11`.
- P21: PASS 57.552 checks, 101,640 s, em `../Economy/v0.73.0/result.json`.
  Hash econômico igual à v0.72.0:
  `E31DAD95B7103DCD2E1663730810E7684D93DC624CF5242DAFDEB0D60A0B2CE1`.
  Hash de fontes validado pelo build:
  `9A8829E13D29F18B62ACAB3B4F2A17FD0CB2662AAD6EFA857B8193BEFB3605F7`.

## Build Windows — parcial

`build-result.txt`: Succeeded, 0 erros, 2 avisos, 306.738.279 bytes,
64,131 s. Executável: `Builds/InfiniteGacha-v0.73.0-Windows/InfiniteGacha.exe`.
O gate estrito preservado retorna **1** porque exige zero avisos.
Não declarar esse gate aprovado, nem confundir artefato gerado com execução.

Os dois avisos são do SkyManager: NullGfxDevice não pode atualizar Ambient
Probe e Reflection Probes ao construir GachaDemo e CharacterVisualSlice
com `-nographics`. Causa/diagnósticos no HostChecks do BuildWindowsBatch,
linhas 6845 e 6855 de unity.log. Não desabilitamos warnings, gráficos de
cena, shaders ou limites de memória para contornar o gate. Executável não
foi aberto; teste gráfico/capturas/P03 continuam suspensos pelo dono.

CSV geométrico não é prova visual. Não há captura nova, resultado de FPS,
certificação P03 ou validação em Android/iOS [não validado em dispositivo].
