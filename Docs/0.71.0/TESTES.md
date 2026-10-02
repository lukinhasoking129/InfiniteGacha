# Resultado final — v0.71.0

01/10/2026, host Windows. Não foram rodados testes gráficos/capturas.
Fontes finais do P21:
`7589991CA123D855E9829FE56DFBCAE9CB58390063C9BF859729BE08EF946056`.
`Economy/v0.71.0/result.json` confirma evidência fresca para essas fontes.

| Verificação | Resultado |
|---|---|
| P21 antes | PASS 57.349; 107,1974197 s no teste |
| P21 após, comparação final | PASS 57.552; 96,0823865 s no teste |
| Produção + gemas + migração V071 | PASS 5.384 |
| Projeção de gemas isolada | PASS 203 |
| GachaDomainChecks original | PASS 505 |
| V0452: legado V032–V039 | PASS, incluindo 110 de V034 e calibrações antigas |
| Golden P02 | PASS, 5 andares/replays, 10 entradas, 188 golpes |
| Localização PT/EN/argumentos | PASS 9.260 |
| V068 / V069 / V070 | PASS, fixtures corrigidas, disk/migração exercitados |
| Demais headless/bots do runner | PASS, ver índice/logs |
| Windows final | Succeeded, 0 erros, **2 avisos**, gate estrito retorna 1 |
| Capturas/PlayMode gráfico | PENDENTE, suspensos pelo dono |
| Android/iOS em dispositivo | NÃO VALIDADO |

Índice dos resultados mais recentes por método em `headless-latest-results.json`:
43 entry points, 42 retornos zero e um não zero (build por warnings).
Isso não equivale a 43 suítes independentes nem à suíte gráfica completa.
Todas as tentativas, inclusive cinco falhas de asserts/fixtures e os builds
parciais anteriores, permanecem em `HostChecks/`; nenhum resultado falho apagado.
Não houve interrupção por orçamento de memória nem relaxamento de limites.

## Antes/depois P21

Mesmas 246 transações de campanha, gemas positivas 622 → 874; ouro 37.530
mantido. CSVs `summons`, `teams`, `save-fuzz` e `time-to-floor` idênticos.
Novo hash econômico E31DAD95… já registrado/comparado; original 59201B70…
preservado. A hipótese de tempo do bot e seus bloqueios no 10 não mudaram.
Não foi feito soak de uma hora nem medição humana nesta tarefa de balanceamento.

## Warnings reais do build

As duas cenas (`GachaDemo` e `CharacterVisualSlice`) emitem:
GfxDevice nulo; SkyManager não pode atualizar Ambient/Reflection Probe.
O build usa `-nographics`, respeitando a suspensão gráfica. Não suprimimos
avisos nem mudamos iluminação para obter zero no contador. Resultado completo
em `build-result.txt` e `HostChecks/20261001-220627-InfiniteGachaBuild-BuildWindowsBatch/`.
Binário gerado: `Builds/InfiniteGacha-v0.71.0-Windows/InfiniteGacha.exe`.
306.704.423 bytes no pacote, duração do build final 53,7214599 s.
Render/gameplay no player e requisito zero avisos permanecem não certificados.

## Segurança medida

Nos samples do watchdog de todos os processos desta tarefa:
máximo de commit 63%, máximo privado do Unity 2.614 MB, menor memória
disponível 8.162 MB. Amostragem a cada cinco segundos, não profiler de frame
nem prova de ausência de pico entre samples. Temperatura não medida.
Save e backup pessoais terminaram com o SHA-256 de entrada 00BFB02B…D2A.
Versão de save 46 mantida; fixtures antigas, item Z e corpus fuzz preservados.
