# P21 — protocolo de certificação em aparelho

Este documento descreve ensaios **pendentes**. Nenhum FPS/temperatura de celular foi medido nesta entrega.

## Matriz mínima

- PC alvo: i5-8400 ou Ryzen 5 2600, GTX 1060 6 GB ou RX 580 8 GB, 1080p em tela, perfil Médio; repetir em perfil Alto.
- Android: um aparelho médio e outro de entrada, ARM64, Android 8+; executar em perfil Médio/Baixo, respectivamente. Registrar modelo, SoC, RAM e versão do SO.
- iOS provisório: iPhone 11 com iOS 15+ como mínimo de planejamento; mais um iPhone recente e, se disponível, iPad. Sem Mac/Xcode/Apple Developer, todos permanecem **[não validados em dispositivo]**.

## Procedimento

1. Instalar build Release IL2CPP ARM64 assinado para teste. No Android, o APK atual usa identificador provisório `com.DefaultCompany.InfiniteGacha` e assinatura de desenvolvimento; não é pacote de loja. Verificar o identificador com `aapt dump badging` antes do runner.
2. Rodar Nexus 48 residentes, combate 10×30, Valemural abstrata e invocação de dez cartas. O runner usa save de validação isolado e não apaga o save real. Repetir em modo normal e em economia de bateria.
3. No Android, com ADB autorizado e um único aparelho: `Tools/BenchmarkAndroidP21.ps1 -PackageId com.DefaultCompany.InfiniteGacha -Output Docs/Perf/Android-<modelo>-<data> -Thermal`. O script exporta CSV/capturas e consultas térmicas antes/depois. Acrescentar amostras de temperatura/frequência a cada minuto com ferramenta adequada ao aparelho; duas consultas isoladas não provam ausência de throttling.
4. Para iOS, após obter Mac e módulo iOS da mesma Unity, exportar o Xcode, assinar e instalar no dispositivo conforme `Docs/Release/IOS_MAC_STEPS.md`; passar ao app os mesmos argumentos de benchmark e recolher o CSV em `Application.persistentDataPath/Benchmarks/0.49.0`. Medir CPU/GPU/memória/temperatura pelo Xcode Instruments e logs do aparelho. O script automatizado de instalação/coleta iOS ainda está pendente.
5. Manter cada combate por 20 minutos e registrar mediana/P95, draw calls, SetPass, memória residente, GC, temperatura e redução de frequência. Um aparelho que encerra por memória ou perde desempenho térmico reprova mesmo que um teste curto passe. Comparar com `BUDGET.json`; o alvo deve ser recalibrado a partir de dados, não de estimativa do Editor.

O benchmark de 500/3.240 mede o combate abstrato implementado; não demonstra VAT, GPU instancing ou milhares de malhas animadas. Estas técnicas continuam pendentes.
