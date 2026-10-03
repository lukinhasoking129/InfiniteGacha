# Nexus — orçamento estrutural e certificação P03

As adições são agrupadas em: terreno (duas submalhas), muralha, troncos,
folhagem e rochas por seção, mais um lote de bancos. Até **5 renderers/seção
+ 1** e seis materiais compartilhados; superfícies novas usam ToonLite,
sem contorno/passe extra nem sombras dinâmicas de prop. Na qualidade Baixa,
até 22 grupos de vegetação/seção; demais, até 42. Relatório de geometria
em `geometry-plan.csv`, com contagens e tempo de planejamento no Editor.
Esse tempo **não** mede frame time. A malha/piso só regenera quando mudam
seed, qualidade, posição/rotação/conjunto de instalações ou área da base;
trocar de aba não refaz a decoração.

Os 12 renderers antigos de muralha são desligados. Ter menos renderers não
prova menor draw calls total: câmeras, materiais, culling e personagens também
contam. Não houve medição GPU/draw calls/SetPass/FPS/temperatura nesta versão.
Não certificado: meta 60 FPS PC / 30–60 celular e ausência de regressão P03.

## Runner quando gráficos forem liberados

1. Use `Tools/InvokeGuardedUnityCheck.ps1 -Method V072PlayModeChecks.RunBatch
   -Version 0.72.0` para capturas/UI (explicitamente com GPU).
2. Compare a camada antiga/atual no mesmo save de teste: runner gera
   `Nexus-previous-layer` e `Nexus-living-layer`. É comparação controlada de
   apresentação, não alegação de execução do binário anterior.
3. Build Windows com GPU, 0 erros/0 avisos, e então execute
   `Tools/BenchmarkLivingNexus.ps1 -Player <exe-v072> -BaselineCsv <csv-v071>`.
   Runner reutiliza a probe P03/P21 (Nexus 48, combate, multidão, invocação),
   com isolamento de save e watchdog. CSV deve vir de hardware/resolução/
   perfil equivalentes; não compare Editor com player ou hardware diferente.
4. Preserve CSVs em diretórios novos. `comparison.csv` informa diferenças;
   critério Nexus é não aumentar draws/SetPass e p95 em mais de 5% (ruído
   inicial, confirmar com três repetições), além do orçamento P03 configurado.
5. Android/iOS requerem runners/aparelhos próprios. Tela paisagem no Editor
   e NullGfxDevice não substituem dispositivo nem certificação térmica.

O runner gráfico não foi executado nesta entrega; nenhuma métrica fabricada.
