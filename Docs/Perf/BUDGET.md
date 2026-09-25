# P21 — orçamento de renderização e certificação

`BUDGET.json` contém limites configuráveis do runner. São metas, não resultados já demonstrados. O runner de PC mede 1920×1080 com renderização offscreen, sem apresentação/vsync; portanto seus tempos não equivalem diretamente ao FPS percebido em monitor.

| Plataforma/cenário | Mediana-alvo | P95-alvo | Condição de certificação |
|---|---:|---:|---|
| PC mínimo, Nexus e combate 10×30 | 16,67 ms | 22,22 ms | GTX 1060 6 GB ou RX 580 8 GB, i5-8400 ou Ryzen 5 2600, executável Release em tela |
| PC mínimo, Valemural | 22,22 ms | 28,57 ms | Mesma máquina; 500/3.240 combatentes são grupos abstratos, não malhas individuais |
| Celular mínimo, Nexus e combate normal | 33,33 ms | 40 ms | Android de entrada a definir em aparelho real; iPhone 11 como alvo provisório, não certificado |
| Celular recente, Nexus e combate normal | 16,67 ms | 22,22 ms | Android/iPhone real, Release IL2CPP ARM64 |

O perfil Baixo privilegia render scale, LOD e sombras reduzidas; Médio equilibra esses custos; Alto mantém pós-processamento do mundo. O modo de economia de bateria reduz a meta móvel para 30 FPS. ASTC é o formato-alvo de texturas nos builds móveis. O limite de memória deve ser ajustado a partir de medições reais por aparelho, sem presumir que a memória instalada está toda disponível ao aplicativo.

Certificação móvel exige pelo menos 20 minutos de sessão contínua em um aparelho médio e um de entrada, com temperatura, perda de frequência, memória, GC, draw calls e SetPass registrados. O runner `Tools/BenchmarkAndroidP21.ps1` automatiza a coleta por ADB quando houver um aparelho; o projeto não dispõe hoje de dispositivo Android, Mac, módulo de exportação iOS nem conta Apple Developer. No iOS, exportação, assinatura, FrameTiming e comportamento térmico permanecem **[não validado em dispositivo]**.

Os campos `-1` no CSV significam contador indisponível, não zero. `GC.GetAllocatedBytesForCurrentThread` é um fallback limitado à thread principal; não deve ser interpretado como a alocação total do player. A meta de redução de 60% em draw calls **e** SetPass será comparada contra o mesmo cenário da linha de base Built-in; CPU/GPU/FPS são métricas separadas.
