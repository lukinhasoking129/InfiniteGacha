# P23 — evidências e reprodução

## Suíte completa

`Tools/ValidateVisualSlice.ps1 -Version 0.51.0` executou 42 invocações de
testes/build (as 39 anteriores mais três P23). A primeira rodada passou 40/42;
os dois casos visuais novos falharam por ausência de CanvasRenderer no graphic
customizado da carta dentro de RectMask2D. O componente obrigatório foi
adicionado a moldura/portal/silhueta; também foi protegida a referência do
toolbar durante o encerramento da UI.

Logs iniciais preservados em `Logs/p23-summon-desktop-first-missing-renderer.log`
e `Logs/p23-summon-touch-first-missing-renderer.log`. Não houve relaxamento dos
asserts para esconder a falha. Retry dos dois métodos: exit 0; resultado final
42/42 em `suite-results.json`.

`domain-checks.txt` inclui os 505 checks históricos, demais versões e prova
read-only contra o save anterior do dono: gemas/ouro, heróis/equipamentos,
equipes/Torre/replays e arquivo original preservados. Novas listas não mudam
o formato v41. Os checks P23 comprovam:

- taxas exatas do nível 1 e soma 100% em nível 1/10;
- magia ausente no Comum e custo Premium 1000;
- JSON anterior sem listas novas mantém contador 298, saldos e RNG;
- Avançado/Premium no pull 300 entregam ★5 e zeram a garantia compartilhada;
- x10 comum contém ao menos um ★2;
- mesmos resultados/RNG com ou sem listeners de apresentação;
- 140 pulls guardam somente os 100 mais recentes, em ordem; roundtrip do journal;
- banner com ids únicos, rotação, identidade dentro da mesma estrela e sem
  alterar atributos, nível, classe ou RNG.
- avanço de estrela atualiza a classe no álbum sem duplicar o herói visto.

A passagem específica P23 mais recente validou **34 checks de regras**. A
suíte completa tinha 32 checks P23; os dois adicionais cobrem a atualização do
álbum após avanço de estrela, sem mudança na simulação de combate.

Golden master P02 passou antes e depois: andares 1, 2, 5, 10 e 20,
replays/trilha tática idênticos; cinco fixtures, dez entradas, 188 golpes.

## PlayMode e capturas

Runner P23 paga um Premium real no fixture com contador 299; recebe ★5,
abre cerimônia e verifica que skip não muda RNG, total ou journal. Apresenta
★1–7, frente fixa e clique no retrato para verso 3D; valida x10, vínculo,
reduzir movimento/flashes, taxas/histórico/álbum e retorno ao Nexus.
★6–7 são fixtures visuais: NÃO foram obtidos por sorteio.

Capturas offscreen em 1280×720, 1920×1080 e 2520×1080 PC, e
2340×1080, 2556×1179 e 2360×1640 TouchSim. Não são captura de aparelhos,
Device Simulator, safe area real nem prova de render nativo do mundo nessa
resolução. A câmera de preview e a UI são as do jogo.

Auditoria bloqueante no runner: textos efetivamente renderizados não
truncados e botões do modal sem interseção, ignorando conteúdo culled fora do
ScrollRect. Verifica também separação entre toolbar e seletor do Altar.
CSV em `Captures/layout-PC.csv` e `layout-TouchSim.csv`. Não é prova de
ausência universal de sobreposição, contraste WCAG ou tamanho físico dp/pt.

São 182 PNGs da apresentação nova e 176 linhas de auditoria de modais;
as seis capturas do Altar não entram no contador dos modais.

Galeria: `REVIEW.html`. A aprovação artística humana continua pendente.

## Builds e desempenho

Windows: `build-result.txt` informa 0 erros/0 avisos; o relatório de build é
mais preciso que o ruído do carregamento de assemblies Editor de CodeCoverage.
Artefatos de Library/Bee e diagnóstico desse pacote não foram editados nem
incluídos na entrega.

O benchmark rápido do Editor passou e gravou `Editor-optimized.json/csv`.
CPU/GPU do host: i5-10310U/Intel UHD. Não é certificação do hardware mínimo.
O cenário antigo `summon-ten-results-cards` agora também atravessa parte da
cerimônia; não comparar seus tempos como workload idêntico ao P22 nem inferir
melhoria percentual. Não foi medido custo isolado de cada novo listener/VFX.

O executável Windows também passou no smoke rápido: seis cenários, duas
trocas de equipamentos por cenário Nexus e três retornos de missão. JSON/CSV
e seis capturas em `PlayerSmoke/WindowsPlayer-player-optimized.*`. Medianas
de frame do host: Nexus 25,76 ms; combate 2×4 26,85 ms; combate 10×20
51,51/50,77 ms; Nexus após missões 38,81 ms; apresentação de invocação
9,14 ms. São medições offscreen, sem vsync, não FPS apresentados nem aprovação
da meta de hardware. GPU timing indisponível; contador de GC restrito à thread
principal. A medição precede apenas o último ajuste de classe no álbum, caminho
que esse runner não percorre.

APK/AAB Android IL2CPP/ARM64 compilaram com 0 erros/0 avisos. A última
recompilação e `android-apk-result.txt` / `android-aab-result.txt` identificam
os artefatos de entrega; isso
não valida execução em aparelho. Sem aparelho ou emulador disponível, não foi
possível verificar toque, áudio ou temperatura nativos.

Android real/emulador e iOS **[não validado em dispositivo]**. Builds móveis,
quando produzidos, não substituem teste de toque, áudio e memória no aparelho.

## Reprodução

- Suíte completa: `Tools/ValidateVisualSlice.ps1 -Version 0.51.0`.
- Passagem final: `Tools/ValidateP23.ps1`.
- Projeção: `Tools/SimulateSummonEconomy.ps1`.
- Todos usam `-infiniteGachaValidation`; gravação de campanha real suprimida.
