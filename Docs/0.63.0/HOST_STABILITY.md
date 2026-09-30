# Retomada após tela azul — 30/09/2026

O Windows registrou evento 1001 às 14:04:26 (horário local): bugcheck
`0x0000003B`, primeiro parâmetro `0xC0000005`. A Microsoft identifica esses
códigos como SYSTEM_SERVICE_EXCEPTION e violação de acesso. O código não
identifica sozinho o processo ou driver causador. Referência:
https://learn.microsoft.com/en-us/windows-hardware/drivers/debugger/bug-check-0x3b--system-service-exception

O dump local `C:\Windows\MEMORY.DMP` tem aproximadamente 3,17 GB. Ele não foi
copiado para o projeto nem analisado, pois não há WinDbg/CDB instalado. Não
foram alterados drivers, serviços, configurações de energia ou Windows.
Não há prova de que a falta de RAM, o Unity ou o projeto causou a queda.

O último log da suíte era `V043PlayModeChecks.RunBatch`, modificado às
14:00:51; o Windows reiniciou às 14:04:09. A suíte deixou 27 aprovações e
uma falha de captura (Win32 1224, arquivo mapeado em uso). As demais entradas
ainda não certificam esta revisão. A cobertura estrita dos novos prefabs
havia passado antes da queda.

Após a reinicialização não havia Unity ou Blender ativo. O preflight mediu
8.530 MB de RAM disponível e 56% de memória comprometida. Temperatura e
memória no instante da queda não foram medidas; esses valores atuais não
explicam a falha anterior.

## Limites da retomada

`Tools/InvokeGuardedUnityCheck.ps1` executa um método de Editor por chamada:

- Não inicia com Unity/Blender já ativo ou menos de 10 GiB livres em disco.
- Reserva pelo menos 4.096 MB de RAM livre; memória comprometida até 80%.
- Interrompe a instância iniciada se ultrapassar 5.120 MB de memória privada.
- Usa dois workers, prioridade BelowNormal e prazo de 300 segundos por padrão.
- Amostra a memória a cada cinco segundos, sem repetir falhas automaticamente.
- Registra `host.csv`, `result.json` e log por execução com timestamp.

Esses limites reduzem pressão de recursos; não previnem falhas de driver
nem substituem análise do dump. Depois da queda, a retomada inicial usa
testes de domínio com `-NoGraphics`. Testes gráficos prolongados e benchmark
de estresse permanecem pendentes, em vez de serem apresentados como validados.

Análise sintática, preflight e teste de rejeição com limite de RAM impossível
passaram sem iniciar Unity. O hash do save e backup permanece
`00BFB02B578063CEE087C005D0965F25B3E28E107DD2D1AA44AB4ADF2AC35D2A`.

## Verificações concluídas após a queda

Todas usaram `-NoGraphics`, dois workers e terminaram com exit 0, sem atingir
o limite de memória. Valores amostrados a cada cinco segundos:

| Método | Verificações | Duração | Menor RAM livre | Maior memória privada Unity | Maior commit do host |
| --- | --- | --- | --- | --- | --- |
| V055DomainChecks | 2.520 | 128,71 s | 7.083 MB | 1.459 MB | 62% |
| V061DomainChecks | 1.207 | 34,73 s | 7.172 MB | 1.490 MB | 62% |
| V0454GoldenMasterChecks | 5 andares/replays, 10 entradas, 188 golpes | 44,61 s | 7.091 MB | 1.547 MB | 63% |

Os CSVs e resultados estão em `HostChecks/`. Esses três resultados são
complementares à rodada incompleta, não uma suíte gráfica completa. Os picos
entre as amostras e a temperatura não foram medidos. O save e backup foram
conferidos novamente após os três testes, com o mesmo hash.
