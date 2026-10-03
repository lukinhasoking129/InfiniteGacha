# v0.72.0 — evidências de execução

03/10/2026, Unity 2022.3.62f3, Windows, processos sequenciais **sem GPU**.
Não são certificação visual, de dispositivo ou de desempenho de gameplay.

## Resultados

| Verificação | Resultado | Evidência dentro de HostChecks/ |
| --- | --- | --- |
| Domínio novo: seeds, relevo/UV/normais, circulação, perímetros, margens, touch density, textos, inbox, migração | PASS 175.380 | 20261003-200116-V072DomainChecks-RunBatch |
| Cena real: ambiente/cache/seção2, Isel em Heróis/Itens/Torre, construção/primeira morte, toast, moradores, mouse/toque simulado e Settings/pausa no combate | PASS 85 | 20261003-200310-V072PlayModeChecks-RunHeadlessBatch |
| P02: hashes de estado/trilha/replay em 1, 2, 5, 10, 20 | PASS, sem regravar golden | 20261003-200413-V0454GoldenMasterChecks-RunBatch |
| Base/anexos/save anterior em cópia | PASS 136 | 20261003-200444-V059DomainChecks-RunBatch |
| Localização PT-BR/EN/pseudo | PASS 9.396 | 20261003-200512-V047LocalizationChecks-RunBatch |
| P21: gacha/economia/progressão/softlocks/fuzz/tempo até andar | PASS 57.552 em 105,883 s | 20261003-200541-V056DomainChecks-RunBatch |
| Build Windows | Succeeded, 0 erros, **2 avisos**, gate exit 1 | 20261003-200749-InfiniteGachaBuild-BuildWindowsBatch |

42 métodos distintos de validação passaram na execução mais recente. O 43º
é o build, reprovado pelo critério estrito de zero avisos. Suíte original de
505 checks também passou após integração. Não confundir esta lista com todos
os testes gráficos antigos: estes permanecem suspensos pelo dono.

Roteiro integral de domínio em `guarded-living-nexus-20261003-193109.json`
e `guarded-suite-20261003-193619.json`. Esta primeira passagem termina no P21
com FAIL porque uma edição de apresentação ocorreu durante o teste: o gate
de frescor detectou hash de fontes diferente. Arquivos estabilizados e P21
reexecutado, com PASS e o mesmo hash econômico histórico:
`E31DAD95B7103DCD2E1663730810E7684D93DC624CF5242DAFDEB0D60A0B2CE1`.
Fontes/conteúdo da passagem final:
`32D1B8CFB96E66F9EC117028B2C473C1A0A7F2B1C168516A9127604D2A000942`.
Os CSVs estão em `Docs/Economy/v0.72.0/`; nenhuma curva alterada nesta tarefa.

## Falhas intermediárias preservadas

Os diretórios HostChecks não foram apagados. A integração corrigiu Canvas
inexistente ao abrir Settings, conflito do chrome com o Canvas da arena e
nome ambíguo de label de toast. A fixture teve de instalar SettlementState.
As verificações adicionais aguardam o rebuild de Canvas após fechar o preview
e isolam a reação do morador do cooldown do marco anterior. Asserções de
raycast/oclusão foram mantidas. A passagem final completa da cena é a de 20:03.

## Build e segurança

`build-result.txt`: 306.734.535 bytes, duração 1m25,154s. Estes números medem
**build**, não memória/FPS do jogador. Executável:
`Builds/InfiniteGacha-v0.72.0-Windows/InfiniteGacha.exe`.
Os dois warnings são de Ambient Probe/Reflection Probes sem GfxDevice, um
por cena. Não alterar iluminação nem suprimir warnings para simular aceite;
um build com GPU continua pendente após liberação do dono.

Watchdog: reserva ≥4.096 MB, commit ≤80%, processo Unity ≤5.120 MB, 2 workers,
amostragem de 5 s, timeout limitado. Somente processos próprios; nenhum app
do dono encerrado. Cada método conserva `host.csv`, `result.json`, `unity.log`.

Save pessoal/backup conferidos antes/depois, leitura e testes em cópia,
schema 46. SHA-256:

- infinite_gacha_save.json: `49C2157ADF32223DA2F45535868DD461DBDE6B9599D1F4E7D281030CE5693EDD`
- infinite_gacha_save.backup.json: `1C5C67FAC57FA23A432C377F2ACB57E5C0ECAE65023ACBB6ABB2CD8A510788FF`

## Não validado

Capturas antes/depois e UI em todas as resoluções, iluminação/textura real,
clipping/poses finais, áudio ouvido, FPS/GPU/GC/draw calls/SetPass, sessão
longa e comparação P03. Runners entregues, não executados com gráficos.
Android/iOS **[não validado em dispositivo]**. Animação final de sentar ainda
depende do responsável pela arte; hoje há paradas junto aos bancos.
