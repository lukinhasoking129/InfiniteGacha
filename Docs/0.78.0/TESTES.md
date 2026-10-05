# Validação — treino coerente v0.78.0

## Recorte e segurança

Unity 2022.3.62f3 no Windows. Branch `feat/training-coherence`, checkpoint
`checkpoint-pre-v078-training-coherence` no commit fc87945 (v0.77.0).
Save externo 46, sem novos campos nem alteração de progresso anterior.
Arte/input preexistente fora do recorte. Sem dependências novas.

Execuções sequenciais com `Tools/InvokeGuardedUnityCheck.ps1`: dois workers,
prioridade BelowNormal, reserva 4096 MB, commit máximo 80%, Unity privado
máximo 5120 MB. Não relaxar esses limites. A suíte gráfica geral permanece
suspensa pelo dono; não houve capturas/benchmark/soak nesta tarefa.

## Novo domínio e comparação

- `domain-result.txt`: **PASS 40.935** na execução final
  `HostChecks/20261004-191826-V078DomainChecks-RunBatch`.
- Quatro focos × duas coortes × skills legadas/compostas × 32 seeds × três
  sessões = **1.536 sessões de lote**, com zero violações em `training-batch.csv`.
- **56 armas não vazias**, onze famílias, oito seeds e doze sessões por arma:
  proficiência exata, atributos preparados e nenhuma arma alheia aprendida.
- Testes incluem filtros por nome/origem/tag mecânica, mana, fusões, ambas
  as mãos, item guardado/arma ausente, parceiros e nv.4+, custo/EXP,
  persistência de jobs e ganhos antigos, determinismo após reload.
- Gate de conteúdo aceita o currículo e rejeita IDs/tags/famílias órfãos ou
  duplicados. A mesma validação também roda no build.

`training-before-pair.csv` foi gerado antes das mudanças; o ensaio posterior
usa o mesmo fixture e seeds em `training-after-pair.csv`. São 256 sessões
por foco/coorte, 512 candidatos (Físico atual usa só um participante).
Mobilidade: prática de arma **512 → 0**, skills de arma avançadas **71 → 0**,
Compostura **26 → 0**, mobilidade **267 → 379**, fusões alheias **512 → 0**.
Guarda e Armas mantêm avanço legítimo, sem aprender a disciplina errada.

Não inferir porcentagens de chance/população dessas contagens: o fixture
adversarial usa skills misturadas e uma seed visual correlacionada à do mundo.
Contagem de nível só de skills sobreviventes; fusões são contadas à parte.
O ensaio inicial `training-before.csv` (Campo nv.3) é preliminar e não integra
a comparação, pois a coorte antiga tinha capacidade de um participante.

## Regressão concluída

Logs e manifestos em `HostChecks/`, `training-suite-*.json`,
`prologue-suite-*.json` e `guarded-suite-*.json`.
O primeiro lote parou em V064 ao escrever um relatório, por IOException
Win32 1224 (arquivo mapeado/em uso), não por asserção de gameplay.
Log original preservado em
`HostChecks/20261004-191702-V064DomainChecks-RunBatch/unity.log`.
O restante foi executado isoladamente, com os mesmos limites de segurança;
sem fingir sucesso da execução interrompida ou regravar goldens.

A repetição V064 em `HostChecks/20261004-192038-V064DomainChecks-RunBatch`
passou (124 checks). Duas falhas exploratórias anteriores de V078
(`185702` e `185827`) eram do fixture: JsonUtility transformava `activeMission`
nulo em objeto inline vazio e a cópia era recusada como missão ativa.
A cópia explicitamente ociosa agora restaura null e compara roundtrips
canônicos; nenhum guard de missão da produção foi enfraquecido.
Logs de tentativas falhas foram mantidos, não substituídos pelo PASS final.

`regression-final.json` consolida **60 métodos headless**, selecionando a
última execução completa de cada método (baseline e build separados).
Nenhum resultado final falhou. Inclui domínio, gates de dados/localização/
mobile, fluxos headless/mouse/toque e FTUE. A suíte gráfica inteira não foi
executada e não é alegada como aprovada.

- GachaDomainChecks **PASS 505**. V060 calibração/instrutor/pesos/solo/duelo
  e todos os outros testes antigos de treino passaram, sem editar seus asserts.
- P02 **PASS**: andares 1, 2, 5, 10, 20 e seus replays, dez entradas e 188
  golpes observados; execução final `20261004-192126`. Baseline intacto.
- P21 **PASS 57.552**, tempo interno 112,9187803 s (não tempo de gameplay),
  `Docs/Economy/v0.78.0/result.json`. Hash determinístico inalterado:
  `E31DAD95B7103DCD2E1663730810E7684D93DC624CF5242DAFDEB0D60A0B2CE1`.
  Fonte/content hash medido:
  `AE012223110169EECB9855E15B6EDF09BA72505111C343966B7E203CEF439087`.
  A simulação é a existente, com premissas/softlocks registrados no P21;
  não é certificado de conclusão humana dos cem andares.

## Saves e goldens

Save pessoal e backup, SHA256 antes/depois:
`7443D31D2573807AD41D728D2609CF9B3F68581936EB83BD6C0A6427F83EF647`.
P02 baseline:
`27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11`.
Formato 46, nenhum golden regravado. Não executar QA sobre o save pessoal.

## Build e limitações

Build Windows **Succeeded, 0 erros / 0 avisos**, 307.118.279 bytes no
BuildSummary. Log: `HostChecks/20261004-205245-InfiniteGachaBuild-BuildWindowsBatch/unity.log:6855`.
Watchdog: exit 0, sem StopReason; 239,33 s de processo (inclui abrir/importar
o Editor, não apenas compilar). Executável:
`Builds/InfiniteGacha-v0.78.0-Windows/InfiniteGacha.exe`.
Esse build usa renderer limitado para evitar avisos das probes com -nographics;
não retoma a suíte gráfica nem certifica aparência/desempenho do executável.
Nenhuma métrica de FPS foi medida aqui. Android/iOS
**[não validado em dispositivo]**. EN: revisão humana pendente.
Skills sem tags/nome/origens reconhecidos ficam fora do currículo, em vez
de avançarem por sorte. Isso pode exigir metadados para conteúdo futuro.
