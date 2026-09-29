# Validação da v0.61.0

## Escopo e isolamento

A suíte inteira de 72 execuções foi rodada com `-infiniteGachaValidation`.
Casos com falha foram corrigidos e repetidos, sem regravar golden masters.
Resultado consolidado: **72 execuções aprovadas, zero falhas** em
`suite-results.json`. Após a rodada completa, os casos corrigidos e os gates
afetados foram repetidos; PC/TouchSim, golden P02, economia e build também
passaram novamente na rodada final. Não foram regravadas referências golden.

`Tools/ValidateVisualSlice.ps1 -Version 0.61.0` roda tudo e build.
`-DungeonsOnly` repete golden P02, domínio/PlayMode P06, economia e build,
preservando os resultados anteriores da suíte completa. `-SkipBuild` retém
o resultado anterior de build/economia para uma revisão somente dos testes.

## Evidências de regras

- `domain-checks.txt`: 1.211 checks. Rotações UTC diária/semanal, cinco tipos,
  identidade/rank fixo do material, relógio injetável, retrocesso, reserva de
  roster/ofício, farm simultâneo à Torre, escrow, retorno vazio/raro, persistência,
  gemas limitadas e segurança de coleta versus morte permanente na Torre.
- `migration-readonly.txt`: clones de leitura do save pessoal e backup;
  nenhuma gravação nos arquivos originais. Envelope 44→45 e instalação aditiva.
- `gathering-bots.csv`: diária 6/6 em 817 chamadas, semanal 20/20 em 1.962 chamadas
  a Step. O runner solicita 0,1 s, mas a simulação limita cada passo a 0,05 s;
  cinco heróis fortalecidos só no teste. Não é prova de balanceamento.
- `PC/TouchSim/gathering-native.txt` e `navigation-diagnostic.txt`: NavMesh
  da Unity, chegada aos depósitos e retorno ao portal. O bot nativo avança dez
  ticks por frame para permitir a expiração normal do cache de caminhos.
  Vitória com dois coletores em 3.173 passos no PC e 3.178 no TouchSim,
  seguida de recebimento por raycast/click real. O teste nativo usa cache
  dependente de frames e não deve ser usado como golden lógico entre plataformas.

## Regressão

Golden P02: andares 1, 2, 5, 10 e 20, hashes do estado e trilha preservados.
Golden econômico: `Docs/Economy/v0.61.0/result.json`, 57.349 checks, hash
`59201B706E7BB838A73D7423E7CA70D0F2AD291AE4BB03616F685DA447CC9FCE`.
Seu universo é histórico; não certifica mortalidade/progresso 1–100 da coorte nova.
Rodada final em 29/09/2026, 15:02 UTC: 171,951 s; sourceHash
`8661991154D21EB046D14B4CC4F3D02271830FFE390653EDCB1925023E044167`.
352 checks de áudio também passaram: despacho de 10.000 eventos e 1.000
eventos durante playback alocaram 0 B no contador, com máximo de 12 vozes.

Build Windows: `build-result.txt`, zero erros e zero avisos no BuildReport.
Player completo: 129.433.807 bytes, duração de build 87,828 s.
Não inclui certificação de desempenho no hardware mínimo, Android ou iOS.
`Tools/ValidateAudioPlayer.ps1 -Version 0.61.0` iniciou o player final e
passou no smoke de saída de áudio/eventos; evidência em `audio-executable.csv`.
Não é um benchmark de desempenho nem playtest integral de dungeons no player.
Logs do Editor podem conter mensagens dos serviços de licença e resolução
de tipos do pacote de cobertura já existente, distintas do resultado do player.

## UI e capturas

Galeria `REVIEW.html`; 193 PNGs por modo PC/TouchSim (386 no total), incluindo
Coleta, Exploração, Farm, Relatórios, retorno vazio/com suprimentos, tesouro
interno obtido pelas regras e semanal em jogo/vitória. Outros oito PNGs vêm
dos runners de regressão/Editor, totalizando 394. Dez resoluções: 1280×720,
1366×768, 1920×1080, 1920×1200, 2340×1080, 2360×1640, 2520×1080,
2556×1179, 2560×1440, 3840×2160; PT-BR/EN/pseudo nas abas/relatórios.

12.675 verificações por modo. O runner verifica truncamento de texto visível, sobreposição de botões,
alvos mínimos, raycast/click de mouse e ponteiro de toque, carteira individual,
farm e retorno. Casos de densidade física usam métricas de 48 dp na suíte
de domínio; TouchSim de Windows não mede a densidade real de um aparelho.
O HUD legado de combate não recebeu novo revamp nesta tarefa.

## Falhas encontradas e correções

1. Campo de versão inicializado como 1 era criado pela JsonUtility em snapshots
   legados. Tornou-se zero por padrão; coorte 1 é instalada explicitamente.
2. Coleta herdava centro (34, -17,5) de um mapa maior, fora da metade de 30 m.
   Layout próprio mantém centro, obstáculos, recursos e portal dentro do terreno.
3. Bot nativo síncrono congelava o relógio de frames/cache: passou a avançar
   entre frames. O teste também espera o estado terminal do HUD antes do clique.
4. Persistiu um travamento real em 14/20: dois coletores frente a frente,
   ambos vivos e com energia, não conseguiam se cruzar. A coorte nova passou
   a evitar colegas localmente, sem remover colisão/teleportar. Crédito final
   continua obrigatório por botão real de retorno.
5. Teste V060 tinha envelope fixado em 44: expectativa atualizada para
   `GameSaveData.LatestVersion`, mantendo suas asserções de conteúdo/moedas.

## Limitações

Regiões/masmorras internas são resolvidas abstratamente (Mestre sem câmera).
Não há anticheat completo contra relógio adiantado offline. Recompensas integrais
de replays da Torre permitem renda ilimitada: escassez global não certificada.
EN gerado por IA, revisão humana pendente; nomes legados de materiais/biomas
podem continuar em PT-BR. Android/iOS **[não validado em dispositivo]**.
