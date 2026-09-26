# P22 — evidências e reprodução

## Suíte completa

`Tools/ValidateVisualSlice.ps1 -Version 0.50.0` executou **39 invocações** de
testes/build. Resultado final: **39/39 com exit 0**, após correção e repetição
da regressão de chão. O JSON completo está em `suite-results.json`.

A primeira rodada teve 38/39. O teste antigo exigia igualdade entre amostras
separadas por 3,5 m; o shader novo remove intencionalmente essa repetição.
Falha inicial: `Ground OpenPlains: repeated GPU samples mismatch 0,0396,
contrast 0,327`. O log original foi preservado em
`Logs/v0500-ground-first-attempt.log`; não foi escondido alterando a tolerância.

O shader agora expõe `_StochasticTiling`. O teste desliga mistura/macro somente
no fixture para manter a antiga prova de UV periódico, depois restaura o modo
de produção e mede variação/gradiente de borda. Os limites originais de erro
periódico (≤0,025) e contraste (≥0,08) permanecem; o passe adicional exige
variação ≥0,003 e gradiente médio ≤0,08. Essa checagem por amostras não certifica
ausência de toda repetição/seam em qualquer escala/câmera.

| Bioma | Variação estocástica média | Gradiente médio de borda |
|---|---:|---:|
| Planaltos | 0,04007 | 0,01101 |
| Floresta | 0,03945 | 0,01086 |
| Ruínas | 0,07280 | 0,02410 |
| Vila em chamas | 0,05498 | 0,01906 |
| Minas/caverna | 0,07285 | 0,01822 |
| Pântano | 0,04956 | 0,01946 |
| Passagem congelada | 0,11975 | 0,01603 |

Outras provas: 32 seeds do tutorial resolvem com dano real; ataque manual,
checkpoint serializado e arma quebrada passaram. No fixture vivo de NavMesh,
vitória em 4,7 s de simulação, dano 44. Não são métricas de dificuldade de toda
a campanha, nem FPS.

## Verificações novas

`V050VisualChecks`: **29 verificações** de tema, oito prefabs, texturas/shader,
silhuetas distintas e bounds preservados em malhas de cubo/cilindro. A suíte
também testa o foco móvel na nova lista rolável, presença das três barras,
largura mínima de layout, modo manual/automático, joystick e ataque.

O golden master P02 passou: cinco fixtures de andares/replays com hashes
idênticos. Fonte de save continua v41; fixtures de migração da suíte preservam
gemas/ouro/heróis/itens/equipes/Torre/replays. Runners usam campanha efêmera e
nunca escrevem no save real do dono.

## Passagem final

`Tools/ValidateP22.ps1` repete golden, checks de render/visual, capturas PC/toque
e build após as correções finais: **6/6 com exit 0**, em `final-pass.json`.
Esta passagem inclui 1280×720, 1366×768, 1920×1080, 1920×1200, 2560×1440,
2520×1080 e 3840×2160 no PC, além das três proporções móveis requisitadas.
Sete telas por dimensão, total gerado **70 capturas**, além de duas imagens
auxiliares de outras verificações. Ambos os relatórios de layout estão sem
ocorrências nos elementos efetivamente examinados, não na interface inteira.

Capturas: Nexus, Heróis/cartas, Síntese, briefing e combate dia/noite/chuva.
Seed fixa 452001 no runner final. As imagens são renders do Unity em
RenderTexture; o mundo interno mantém seu alvo de render separado, não
equivale a renderizar a geometria nativamente em 4K.

Os CSVs `Captures/layout-desktop.csv` e `layout-touch.csv` registram possíveis
truncamentos. Sobreposição bloqueante cobre câmera/girar, cabeçalho/lista vital
e botões do briefing. Não verifica todas as interseções da UI, cenários com
qualquer número de personagens ou todas as escalas/idiomas. O requisito de
zero problemas no jogo inteiro permanece parcial.

## Build e desempenho

Build Windows final: **0 erros/0 avisos**, 127.952.912 bytes, duração
00:01:04,9227714. Resultado definitivo em `build-result.txt`.
`Logs/p22-final-windows.log` é o log da compilação final.

Pacote para execução: `InfiniteGacha-v0.50.0-Windows.zip` (59.471.220 bytes),
na raiz do projeto. Inclui executável, DLLs, dados e runtime Mono; não inclui
Library, Temp, Logs, obj, fontes privadas ou BurstDebugInformation_DoNotShip.
Não é um ZIP do projeto-fonte; fontes e assets deste escopo estão na branch.

Para medir o executável final:

```powershell
./Tools/BenchmarkP21.ps1 `
  -Player './Builds/InfiniteGacha-v0.50.0-Windows/InfiniteGacha.exe' `
  -Output './Docs/Perf/Release-p22-v0500' `
  -BaselineCsv './Docs/Perf/Release-p21-URP-v049-run2/WindowsPlayer-player-optimized.csv' `
  -Quick
```

O benchmark deve ser rodado em pasta nova; o runner preserva dados existentes.
Executado com exit 0, cinco cenários, em `Docs/Perf/Release-p22-v0500/`.
Resumo e limites em `PERF.md`. Não foi usado `-EnforceBudget`: exit 0 indica
execução do runner, não aprovação dos orçamentos. O host é i5-10310U /
Intel UHD, não GTX 1060/RX 580. Offscreen, não FPS apresentado. GPU/temperatura
sem contador são indisponíveis; não inventar certificação.

## Limites de plataforma

TouchSim não é Android real/emulador nem Device Simulator do iOS. Não há
certificação de notch, Dynamic Island, interrupções reais, memória/temperatura
ou desempenho móvel. iOS: **[não validado em dispositivo]**. Nenhum pacote
novo foi adicionado. Essa versão não gera fontes Blender/FBX novos.
