# v0.50.0 — executável: desempenho não certificado

Ensaio de 26/09/2026, Windows Player Release, qualidade Média. Host: Intel
Core i5-10310U / Intel UHD, abaixo de GTX 1060/RX 580. Runner
`Tools/BenchmarkP21.ps1 -Quick`, uma execução, 10–12 segundos por cenário,
trocas de equipamento e dois ciclos de retorno. Não é ensaio de 20 minutos.

Composição offscreen 1920×1080 sem vsync; mundo interno em RenderTextures
1024×640. Tempos não representam FPS apresentado em uma janela nativa.
Comparação com `Release-p21-URP-v049-run2` no mesmo host/família de fixtures.
Variação térmica/carga de fundo não foi isolada; repetir antes de atribuir causa.

| Cenário | Mediana (ms) | P95 (ms) | Draw calls médios | SetPass médios |
|---|---:|---:|---:|---:|
| Nexus, 48 residentes | 155,49 | 180,64 | 1.463,39 | 1.412,59 |
| Combate, 10×30 | 87,95 | 133,80 | 1.678,44 | 337,25 |
| Valemural, exércitos abstratos | 75,31 | 108,88 | 518,05 | 229,89 |
| Nexus após missões | 110,32 | 146,30 | 1.473,30 | 1.422,47 |
| Dez resultados de invocação/cartas | 7,48 | 9,47 | 15,98 | 1,00 |

Valemural simula os contingentes por abstração existente; não desenha 3.740
GameObjects. O cenário de cartas não mede toda a sequência/VFX de invocação.

## Comparação e riscos

- Nexus 48 passou de 133,15 para 155,49 ms de mediana: regressão de **16,8%**
  nesta rodada. Draw calls −0,35%; SetPass +0,33%: praticamente inalterados.
- Combate 10×30 passou de 134,20 para 87,95 ms, mas draw calls **+0,20%** e
  SetPass **+1,24%**. A queda de tempo não demonstra redução de submissões nem
  pode ser atribuída ao novo HUD com uma execução curta.
- Meta de redução de 60% e metas de 60/45 FPS **não cumpridas/certificadas**.
- Novas quatro amostras do shader do chão têm custo adicional não isolado.
  Contadores GPU retornaram −1 (indisponível); temperatura não medida.
- GC/frame reportou 0 B pelo fallback de **thread principal**, mas houve uma
  coleta em cada geração nos quatro cenários de mundo. Isso **não prova zero
  alocação**; o contador não cobre todas as threads nem todo o intervalo.
- Memória Unity ao fim: Nexus 108.626.659 B; combate 153.070.731 B;
  Valemural 139.793.827 B. Não são working set total nem orçamento móvel.
- Contagem pós-cenário de Transforms/materiais: Nexus 4.430/176; combate
  8.374/735; Valemural 7.015/497. Custo de objetos/material continua elevado.

O runner terminou com exit 0; **não** foi ativado `-EnforceBudget`. Isso valida
geração dos dados, não aprovação de orçamento. Dados JSON/CSV, comparação e
capturas: `../Perf/Release-p22-v0500/`. Android não testado em aparelho/emulador;
iPhone/iPad **[não validado em dispositivo]**.

## Próximo trabalho de desempenho

1. Repetir linha de base/candidato no mesmo estado e medir chamadas de
   atualização, Canvas, geração e animação para isolar a regressão do Nexus.
2. Consolidar materiais/draws e migrar layouts restantes sem alterar gameplay.
3. Comparar shader periódico/estocástico em aparelho com contador GPU.
4. Rodar duração longa e orçamentos estritos no hardware-alvo real.
