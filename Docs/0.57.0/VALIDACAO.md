# Validação final — v0.57.0

Data: 28/09/2026. Unity 2022.3.62f3, Windows, branch `feat/mortality-memories-v057`. Checkpoint anterior recuperável: `checkpoint/mortality-before-v057-20260928`. Nenhum pacote novo, save pessoal ou arquivo protegido de gráficos alterado.

## Resultado de testes

| Grupo | Resultado | Evidência |
| --- | --- | --- |
| Suíte existente + novas entradas | 58 execuções, todas exit 0 | `suite-results.json`, `Tools/ValidateVisualSlice.ps1` |
| Domínio-base | PASS 505 | `Logs/v0570-V0452DomainChecks-RunBatch.log` |
| Mortalidade v1 | PASS 73 | `domain-checks.txt`, `Assets/Editor/V057DomainChecks*` |
| Memorial PC / toque simulado | PASS 680 / 680 | `PC/checks.txt`, `TouchSim/checks.txt` |
| FTUE por mouse / toque | PASS 1.066 / 1.070 | `Docs/0.54.0/PC/checks.txt`, `TouchSim/checks.txt`; runners históricos mantêm seus caminhos |
| FTUE headless v1 | PASS 35, andares 1–4, 1.415 ticks | `headless-results.txt` |
| Economia histórica | PASS 57.349, 139,749 s | `Docs/Economy/v0.57.0/result.json` |
| Golden master | 5 andares e replays idênticos | `Logs/v0570-V0454GoldenMasterChecks-RunBatch.log`; baseline v0.45.4 intacta |
| Build Windows | 0 erros, 0 avisos; 129.221.647 bytes; 77,880 s | `build-result.txt` |
| Executável | Runner completo, capturas não vazias/trocas de equipamento | `Measurements-20260928-111214-552/WindowsPlayer-player-optimized.json` |
| Save pessoal e backup | SHA256 inalterado | `save-integrity.json` |

As contagens são de seus respectivos runners, não uma soma de testes únicos. A suíte foi executada inteira; após correções, o modo resume/retry repetiu os casos afetados e os goldens críticos. Os resultados finais consolidados conservam as 58 entradas. Não houve redução de asserts para ocultar falhas.

### Problemas encontrados e corrigidos durante a validação

- Escrita do relatório de áudio antigo atingia bloqueio de arquivo mapeado no Windows; passou a usar o diretório da versão atual, preservando relatórios antigos.
- O bot clicava antes de a lista da equipe terminar de ser recriada. Agora aguarda o frame, testa e restaura a função original por ponteiro.
- O bot podia apertar a ação secundária após a etapa mudar de treino para social e pular a confirmação esperada. Agora confere a etapa antes de descansar e revisa a habilidade real aprendida na última tentativa.
- O primeiro histórico de estresse ainda cabia no painel. O caso foi ampliado para 25 itens, testando conteúdo maior que o viewport e evento real de rolagem.

Nenhuma habilidade, recompensa, ressurreição ou vitória foi fabricada para o FTUE passar. A coorte econômica v056 permanece explicitamente nas regras 0 para comparação histórica; não certifica o balanceamento da mortalidade v1 até o andar 100. Seu hash determinístico continua `59201B706E7BB838A73D7423E7CA70D0F2AD291AE4BB03616F685DA447CC9FCE`; hash dos fontes medidos: `EB9D85C606C76113A6A746889CF937763E9E7EA9DBF31F7616E5347A6D89D662`.

## Capturas e interação

`PC/` e `TouchSim/` têm capturas reais geradas pela Unity. O Salão foi inspecionado em 1280×720, 1920×1080, 2520×1080 (21:9), 2556×1179 e 2360×1640. Há retrato fixo, EN, modelo 3D, homenagem, histórico/espólio longos, Nexus e avisos de recusa, Desespero e quase-morte. Layouts foram conferidos por texto visível, raycasts e pares de botões. Clipping de conteúdo fora de uma área rolável é intencional; a rolagem foi testada, não substituída por fonte minúscula.

Estas capturas não são Android/iPhone/iPad reais. Android/iOS: **[não validado em dispositivo]**. Não há aparelho, emulador, Mac ou conta Apple Developer disponíveis.

## Medição do executável: não certificado para a meta de hardware

Máquina disponível: i5-10310U / Intel UHD, qualidade Média, composição explícita offscreen em 1920×1080. Não é a GTX 1060/RX 580 mínima especificada. O método mede render/simulação sem vsync, não FPS apresentado na janela. GPU retornou -1 (contador indisponível). CSV/JSON completos e seis capturas estão em `Measurements-20260928-111214-552/`.

| Cenário rápido | Frames | Mediana ms | p95 ms | Draws médios | SetPass médios |
| --- | ---: | ---: | ---: | ---: | ---: |
| Nexus 12 residentes | 143 | 79,871 | 118,176 | 679,57 | 662,13 |
| Combate 2×4 | 286 | 39,416 | 59,743 | 393,75 | 177,92 |
| Combate 10×20, ciclo 1 | 135 | 83,165 | 134,202 | 1.240,21 | 328,67 |
| Combate 10×20, ciclo 2 | 158 | 73,310 | 107,145 | 1.240,96 | 328,55 |
| Nexus após missões | 218 | 43,052 | 64,835 | 614,78 | 600,49 |
| Dez resultados/cartas | 781 | 11,808 | 17,918 | 21,18 | 3,59 |

O contador de GC do Player registrou 0 B nos frames amostrados; isso **não** prova ausência de alocação em todas as regras ou na abertura do Salão. Houve pequenas variações de memória/objetos nos dois ciclos: não certificam vazamento ou estabilidade de uma hora. Não foram medidos temperatura, dispositivos móveis ou a grande batalha inteira nesta rodada. A meta de 60 FPS continua não certificada, e o custo visual elevado permanece um risco conhecido.

## Limitações reais

- Mecânica de perda de membros/visão/empunhadura pronta; desmembramento no rig protegido não produzido.
- Relíquias originais determinísticas com histórico e descrição; props 3D dedicados pendentes em `Docs/Requests/v057-memorial-art.md`.
- Uma lesão grave por unidade, não árvore anatômica multilesão. Corpos de sobreviventes restaurados no retorno a tempo, como solicitado anteriormente; morte irreversível e lesões mentais persistentes.
- Música Luto ligada ao memorial e evento tipado de homenagem disponível; observer P17 de morte preservado, sem novas vozes gravadas.
- EN novo aguarda revisão humana. A coorte antiga de economia não soluciona os softlocks P0 conhecidos nem balanceia automaticamente a nova mortalidade.

## Reproduzir em cinco passos

1. Abra `Assets/Scenes/GachaDemo.unity` na Unity 2022.3.62f3. Use uma cópia de campanha antiga para conferir migração/recursos/replays, nunca apague o save original.
2. Nexus → Construir → Salão de Memórias: pague o custo, posicione, selecione e abra a função. O aviso de morte também abre o arquivo/espólio trazido por sobreviventes antes de construir o Salão.
3. Jogue uma missão, observe sangramento/quase-morte e encerre o objetivo antes do prazo. Sobrevivente é restaurado; prazo esgotado/lesão fatal ou falha especial produz morte definitiva.
4. No memorial, filtre, vire retrato/modelo, preste homenagem e recolha os itens. Aniquilação deixa o espólio perdido, sem botão de resgate; repetir recolhimento não duplica itens.
5. Salve/reabra e confira mortos, espólio, trauma/aprovação e pedidos de afastamento. Para reproduzir a suíte, rode `Tools/ValidateVisualSlice.ps1 -Version 0.57.0`; para medir o Player, `Tools/MeasureGameplay.ps1 -Version 0.57.0 -Quick`.
