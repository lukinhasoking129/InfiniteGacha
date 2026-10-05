# Validação v0.81.0 — fonte pronta, release Windows pendente

Execução em 05/10/2026, Unity 2022.3.62f3/Windows, contas isoladas.
Nenhum teste escreveu no save ou backup pessoal. Sem pacotes novos ou
modificação dos caminhos de arte/visual protegidos.

## Resultados

| Verificação | Resultado |
| --- | --- |
| CheckItemsData.ps1 | PASS 206, dados/ausência de campos obsoletos |
| V081DomainChecks | PASS 204, ouro integral/produção/materiais/direitos/migração |
| V081EconomyChecks | PASS 5.934, 48 cenários × 28 dias, 1.344 linhas |
| V081PlayModeChecks.RunHeadlessBatch | PASS 17, saldo/coleta/material-only PT/EN |
| Suíte histórica + novos métodos sem GPU | 67 entry points passaram (64 anteriores + 3 novos) |
| GachaDomainChecks | PASS 505, incluído na suíte acima |
| P02 golden master | Cinco andares/replays preservados, baseline não regravada |
| P21/P29 completo | PASS 57.552 em 129,711578 s; golden econômico preservado |
| V081PlayModeChecks.RunBatch | Interrompido por segurança, exit 125; NÃO PASS |
| BuildWindowsBatch | Interrompido por segurança, exit 125; NÃO concluído |

CSV de softlocks, time-to-floor, gem-summary, gem-rhythm, transactions e
resource-ledger são byte a byte iguais aos da v080. Não houve alerta novo
nesses modelos. A extensão pareada cobre direitos de Agenda/login e depósito
legado que o P29 antigo não modela: +9.240 ouro/+100 gemas em 28 dias sob
as hipóteses documentadas, mais 4.500 ouro de depósito injetado uma única vez.
Não representa renda passiva nova ou velocidade humana medida.

Hash P21 de estado/trilha:
`E31DAD95B7103DCD2E1663730810E7684D93DC624CF5242DAFDEB0D60A0B2CE1`.
Hash das fontes auditadas no P21:
`D47CEF5403B42DB3A948C914AF4C75AF854D7C3A831B6DC8FA6702825DD00F18`.
SHA256 da baseline P02, intacta:
`27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11`.
SHA256 do save E backup pessoal, intactos antes/depois:
`7443D31D2573807AD41D728D2609CF9B3F68581936EB83BD6C0A6427F83EF647`.

## Capturas e segurança

Três imagens reais do saldo, 1280×720, 1920×1080 e 2520×1080, revisadas:
500.000 ouro sem denominador/alerta/link. Mundo 3D não renderizado nesse
recorte; não são prova do visual do Nexus ou de um dispositivo móvel.
Capturas da coleta, modal PT/EN e proporção móvel não foram concluídas.

Captura interrompida a 81% de memória comprometida (limite 80%), 4.513 MiB
livres, Unity privado 2.839 MiB. Build também interrompido a 81%, 5.350 MiB
livres, Unity privado 1.931 MiB. Guardas de 4 GiB livres, commit 80%, Unity
privado 5 GiB, dois workers e 600 s foram mantidos. Amostras a cada 5 s não
são medição de pico instantâneo, FPS, GPU ou desempenho no executável.
Nenhum app do dono foi encerrado; não houve retry pesado após o segundo
bloqueio. P03, soak e certificação 60 FPS continuam fora desta revisão.

Tentativas anteriores de fixture econômica e compilação temporária de teste
falharam, foram corrigidas e reexecutadas com PASS; logs preservados. A
retomada headless aproveitou resultados apenas após revisar que runtime/dados
não tinham mudado. Não esconder essas tentativas em uma contagem de PASS.

## Pendências e como retomar

- [pendente] Build Windows utilizável com zero erros/avisos, após liberar RAM
  comprometida. Saída parcial em Builds não deve ser distribuída.
- [parcial] Aceite visual restrito ao saldo; modal/coleta aguardam captura.
- [parcial] int32 preservado: overflow na coleta/direitos recusa sem consumir.
  Não certificamos overflow em todas as transações históricas.
- [pendente] EN revisão humana; Android/iOS [não validado em dispositivo].
- [pendente] Riscos P21 antigos (perda total sem recrutamento, dez membros,
  recusa geral, catalisadores e exploração da saída diária) não corrigidos aqui.

Com host seguro, `Tools/ValidateUncappedGold.ps1 -FullSuite -BuildWindows`
valida sem captura; acrescente `-CaptureUI` somente se houver folga de memória.
Use `-Resume` apenas se runtime/dados/testes permanecerem exatamente iguais.
Relatório parcial é explícito: `WriteUncappedGoldReport.ps1
-AllowIncompleteGraphics -AllowIncompleteBuild`; não equivale a liberar build.
Como testar manualmente em cinco passos: veja CHECKLIST.md.
