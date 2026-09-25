# P21 — checklist da v0.49.0

Legenda: **[validado]** medido/testado nas condições descritas; **[parcial]** implementação existente sem cobertura integral; **[pendente]** não entregue ou não demonstrado; **[não validado em dispositivo]** requer aparelho/host indisponível.

| Critério | Estado | Evidência e limite |
|---|---|---|
| Checkpoint recuperável e branch isolada | [validado] | `checkpoint/p21-before-urp` em `ea93050`; branch `feat/urp-performance-p21`. |
| Linha de base Built-in no player | [validado] | `Docs/Perf/Baseline-p21-48-10v30-Valemural/`: CSV, JSON, capturas, build isolado. |
| URP 14.0.12 e reversibilidade | [validado] | Perfis/renderer assets, `V049UrpSetup.RestoreBuiltIn`; volta ao Built-in por Editor sem apagar fontes. |
| SRP Batcher e shaders de compatibilidade | [parcial] | Ativados e testados para render; incompatibilidades de todos os materiais do catálogo não foram auditadas individualmente. |
| Sombras, contorno, rim, emissão, solo | [parcial] | Capturas lado a lado Built-in/URP; qualidade artística e paridade fina dependem da revisão visual. |
| UI, RenderTextures, câmeras, portraits e NavMesh | [parcial] | Nexus e combate capturados em player; checks existentes; todos os estados de UI/replays visuais não foram inspecionados quadro a quadro. |
| Perfis Baixo/Médio/Alto, automático/manual | [parcial] | Configuração URP e botão em Configurações; heurística automática por memória disponível. O Intel UHD deste host foi selecionado como Médio apesar do frame time alto; calibração por GPU/dispositivo e capturas de todos os perfis pendentes. |
| ASTC Android e IL2CPP ARM64 | [parcial] | `V048MobileBuild` seleciona ASTC; APK e AAB finais após pooling gerados com 0 erros/0 avisos. APK contém `lib/arm64-v8a/libil2cpp.so`, versão 49/minSdk 26/targetSdk 36. Ensaio físico pendente. |
| Kit Blender no URP | [parcial] | Testes existentes de importação, catálogo, vestuário, empunhadura e gameplay passaram; sem gerar arte nova nesta branch. |
| LOD0/LOD1/LOD2 | [parcial] | Kit importado possui três LODs, perfil altera `lodBias`; contagem de triângulos renderizados por cenário não medida. |
| Redução de objetos/materiais/draw calls/SetPass | [parcial] | Batching rígido preserva pivôs; pooling estático do Nexus reduziu materiais 338→176, mas não SetPass. No player Release final: 10×30 −60,3% draw e −72,6% SetPass; Nexus SetPass **+51,6%**. Relatório em `Docs/Perf/REPORT-v0.49.0.md`. |
| Valemural 500 vs 3.240 | [parcial] | Contagens lógicas em grupos; 12 inimigos próximos com modelo no benchmark. VAT, impostores e culling específicos da multidão pendentes. |
| Benchmark CPU/GPU/GC/memória/temperatura | [parcial] | CSV/player registra o que os contadores suportam; GPU e temperatura indisponíveis neste host. |
| Runner PC com orçamento configurável | [parcial] | `Tools/BenchmarkP21.ps1`, `Docs/Perf/BUDGET.json`; `-EnforceBudget` retorna falha quando ultrapassa limites, mas ainda não é gate obrigatório do build Windows. |
| Runner Android em aparelho real e 20 min térmicos | [não validado em dispositivo] | Script ADB preparado; nenhum dispositivo/emulador conectado. |
| Runner iPhone e 20 min térmicos | [não validado em dispositivo] | Runtime probe exporta CSV; sem Mac, iOS Build Support, Apple Developer ou dispositivo. Automação Mac pendente. |
| Meta 60 FPS PC mínimo, 45 FPS Valemural | [pendente] | Hardware-alvo GTX 1060/RX 580 não disponível; Intel UHD não certifica. |
| Meta 30/60 FPS celular, limites térmicos/memória | [não validado em dispositivo] | Nenhum aparelho Android/iOS; não inferir do Windows. |
| Save/replays e regras de campanha inalterados | [validado] | Golden master dos andares 1, 5, 10 e replays passou; save v41 preservado; teste de migração com ouro/gemas/Torre passou. |
| Suíte completa 505+ | [validado] | Após pooling, 35 métodos, 0 falhas; golden master, chão, conteúdo, mobile e Blender incluídos. Scanner de localização executou 828 verificações. |
| Windows build 0 erros/0 avisos | [validado] | `build-result.txt`: release v0.49.0 recompilado após pooling, 0 erros/0 avisos. |
| Player Release medido e capturado | [validado] | `Docs/Perf/Release-p21-URP-v049-run2`: cinco cenários, CSV/JSON/log/capturas. Medição offscreen em Intel UHD, não certificação do hardware-alvo. |
| Legibilidade da multidão e HUD | [pendente] | Capturas com 48 residentes/30 inimigos mostram rótulos sobrepostos; também ocorre na linha de base. Precisa de LOD de informações e revisão de layout. |

## Como testar em 5 passos

1. Na Unity 2022.3.62f3, abra `Assets/Scenes/GachaDemo.unity`; em Configurações alterne o perfil automático/baixo/médio/alto e confira Nexus, cartas e combate.
2. Rode `Tools/ValidateVisualSlice.ps1 -Version 0.49.0 -SkipBuild` e confira `suite-results.json` e os logs, especialmente golden master e testes do kit modular.
3. Gere o player Windows com `InfiniteGachaBuild.BuildWindowsBatch`; confira `build-result.txt` e abra o executável para verificar materiais, UI, câmera e retratos.
4. Rode `Tools/BenchmarkP21.ps1` com o executável isolado; compare `comparison.csv` e as capturas com a linha de base, sem interpretar Intel UHD como hardware mínimo certificado.
5. Quando houver aparelhos, gere APK/AAB e execute `Tools/BenchmarkAndroidP21.ps1` por ADB por 20 minutos; no Mac/iPhone, exporte o projeto Xcode e repita a medição. Até lá, mantenha móvel **[não validado em dispositivo]**.
