# P21 — medição URP v0.49.0

## Método

Builds Windows Release isolados, tela lógica de 1920×1080, canvas e mundo renderizados em RenderTexture offscreen, sem vsync. Mesmo fixture determinístico: 48 heróis no Nexus, 10×30 em combate, Valemural com 500 guardas e 3.240 invasores como contagens abstratas e 12 inimigos com avatar, retorno ao Nexus. Invocação: dez resultados/cartas; a apresentação atual não tem partículas animadas nesse instante. Cada cenário troca equipamentos durante a amostra. Os dados completos, capturas e logs estão nas subpastas de `Docs/Perf/`.

O host de medição é Intel Core i5-10310U e Intel UHD Graphics, abaixo do PC mínimo proposto. Os tempos são do player completo offscreen, **não FPS apresentado**, nem certificação em GTX 1060/RX 580. CPU vem de `ProfilerRecorder` quando disponível; GPU/temperatura sem contador são marcados `-1`/indisponível. A alocação por frame obtida de `GC.GetAllocatedBytesForCurrentThread` cobre apenas a thread principal quando o contador do Unity não está disponível.

## Linha de base Built-in (v0.48.0)

| Cenário | Mediana | P95 | Draw calls | SetPass |
|---|---:|---:|---:|---:|
| Nexus, 48 residentes | 162,07 ms | 247,64 ms | 1.648 | 929 |
| Combate 10×30 | 241,98 ms | 561,85 ms | 4.216 | 1.214 |
| Valemural abstrata | 94,28 ms | 182,49 ms | 1.143 | 407 |
| Nexus após missões | 156,30 ms | 269,59 ms | 1.847 | 1.012 |

## URP antes do pooling (v0.49.0, perfil Médio)

Foram feitas **duas execuções isoladas** do mesmo player. A primeira está em `Final-p21-URP-v049`; a segunda, em `Final-p21-URP-v049-repeat`. A segunda é a comparação abaixo; a primeira é mantida porque evidencia variabilidade relevante.

| Cenário | Mediana URP | P95 URP | Draw calls | SetPass | Mudança draw / SetPass vs Built-in |
|---|---:|---:|---:|---:|---:|
| Nexus, 48 residentes | 145,33 ms | 189,57 ms | 1.469 | 1.409 | −10,8% / **+51,6%** |
| Combate 10×30 | 122,30 ms | 166,56 ms | 1.681 | 334 | **−60,1% / −72,5%** |
| Valemural abstrata | 111,68 ms | 168,52 ms | 529 | 229 | −53,8% / −43,8% |
| Nexus após missões | 144,22 ms | 219,89 ms | 1.472 | 1.412 | −20,3% / **+39,6%** |
| Dez cartas de invocação | 9,40 ms | 15,12 ms | 22 | 1 | Sem linha de base equivalente |

Na primeira execução final, as medianas foram 207,87 ms no Nexus, 165,56 ms no 10×30, 117,06 ms em Valemural e 184,69 ms no Nexus de retorno. A diferença entre execuções, especialmente no Nexus, impede declarar estabilidade. A redução pedida de 60% em draw calls **e** SetPass foi atingida no combate 10×30 deste fixture (margem pequena em draws), mas **não** no Nexus nem na Valemural. O Nexus tem regressão de SetPass; exige análise antes de certificar o pipeline como otimizado para produção.

Uma candidata posterior, `Candidate-p21-URP5-pooled`, compartilhou materiais de cor idêntica em peças estáticas do Nexus sem compartilhar materiais que são alterados pelo customizador ou pela emissão. No Nexus, o número de materiais carregados caiu de 338 para 176 (−47,9%) e a captura visual manteve o piso/edifícios. Draw calls e SetPass permaneceram praticamente iguais. Portanto, a redução de materiais melhora o orçamento de objetos de render, **mas não resolve** a regressão de SetPass nem demonstra a meta de FPS.

## Build Windows Release final após pooling

O executável foi reconstruído após essa alteração com **0 erros e 0 avisos**. A suíte completa passou com **35/35 métodos**. A medição reproduzível está em `Release-p21-URP-v049-run2` (CSV, JSON, log e cinco capturas); uma execução anterior está preservada em `Release-p21-URP-v049`, mas seu comparador foi interrompido por um caminho de CSV incorreto. O runner agora valida esse caminho antes de iniciar o player.

| Cenário | Mediana | P95 | Draw calls | SetPass | Mudança draw / SetPass vs Built-in |
|---|---:|---:|---:|---:|---:|
| Nexus, 48 residentes | 133,15 ms | 201,10 ms | 1.469 | 1.408 | −10,9% / **+51,6%** |
| Combate 10×30 | 134,20 ms | 173,10 ms | 1.675 | 333 | **−60,3% / −72,6%** |
| Valemural abstrata | 91,41 ms | 129,24 ms | 529 | 227 | −53,7% / −44,2% |
| Nexus após missões | 126,45 ms | 170,45 ms | 1.479 | 1.418 | −19,9% / **+40,2%** |
| Dez cartas de invocação | 8,54 ms | 10,65 ms | 22 | 1 | Sem linha de base equivalente |

Essas medianas correspondem aproximadamente a 7,5 quadros/s no Nexus e 7,5 no combate no host Intel UHD, mas o teste usa RenderTexture offscreen e não equivale a FPS de apresentação em tela. A meta de 60 FPS **não foi atingida neste host nem certificada no hardware mínimo proposto**. As capturas de estresse ainda mostram nomes/indicadores sobrepostos com 48 residentes e 30 inimigos; esse problema já aparece na linha de base e permanece como dívida visual.

O gate `Tools/BenchmarkP21.ps1 -EnforceBudget` compara os limites de `BUDGET.json` e falha se excedidos. Neste host ele reprovará as metas de frame time, como deve ocorrer. Não usar esse gate como prova de hardware-alvo até executá-lo numa GTX 1060/RX 580 e em dispositivos móveis com apresentação em tela.

Na segunda execução, o contador de CPU indicou 140,62 ms médios no Nexus e 121,56 ms no combate 10×30. A memória alocada reportada pelo Unity foi aproximadamente 108,5 MB no Nexus e 151,8 MB no combate ao final de cada amostra; não inclui toda a memória residente do processo/SO. A cena tinha 4.430 `Transform`s após o Nexus e 8.253 após o combate; `Resources.FindObjectsOfTypeAll<Material>` encontrou 338 e 897 materiais respectivamente. O contador GPU não retornou tempo (`-1`). O fallback de GC na thread principal retornou 0 B/quadro, mas ocorreram 2 coleções Gen0/Gen1/Gen2 nesses cenários; isso **não** prova ausência de alocação ou coleta durante gameplay. Perfil profundo de CPU, GPU e GC ainda é necessário antes de fechar o orçamento.

## Limitações e próximos experimentos

- LOD1/LOD2 já existem no kit importado e o perfil ajusta `lodBias`; a contagem final de triângulos efetivamente desenhados em cada cenário ainda não tem contador automatizado. A validação do kit original reportou até 14.154 triângulos LOD0 em lote de 50; não tratar esse valor como custo de todas as unidades da Valemural.
- A horda do andar 10 é simulada em grupos. VAT/GPU instancing, impostores e culling por câmera para milhares de modelos distantes não estão implementados nem devem ser declarados concluídos.
- Android sem aparelho conectado: runner ADB não executado; temperatura/20 minutos e memória do SO pendentes. iOS sem Mac/módulo/conta: **[não validado em dispositivo]**.
- Comparação de capturas Built-in/URP verifica presença de solo, personagens, HUD, retrato/RenderTexture e efeitos. Não garante paridade pixel a pixel porque a simulação avança entre as capturas; eventuais diferenças precisam ser julgadas visualmente e registradas no checklist.
