# Validação — v0.60.0 / P05

Data: 29/09/2026. Unity 2022.3.62f3, Windows. Branch
`feat/hero-progression-v060`; checkpoint anterior `cf8bd6c`, tag
`checkpoint/progression-before-v060-20260928`. Nenhum pacote novo.

## Regras e integração

- [validado] `Tools/ValidateVisualSlice.ps1 -Version 0.60.0`: **69 execuções**
  com exit 0, incluindo compilação, verificações históricas (505+), módulos,
  eventos, localização, toque, base, mortalidade, Torre, áudio e apresentação.
  Lista completa: [suite-results.json](suite-results.json).
- [validado] `V060DomainChecks.RunBatch`: **201 checks**. Receitas/conversão,
  cap de nível, calibrações, classes/adiamento, treino/instrutor/duelo, proteção
  de equipes/favoritos/itens, recuperação, excesso de força e eventos.
  [Resultado dedicado](progression-domain-checks.txt), [calibração](calibration.csv).
- [validado] ★1 nv.9 = Novato, FOR/INT/VIT/DES 23/11/21/21; ★2 forte nv.15
  = Novato, 35/10/32/30, EXP 0/120. Atributos foram obtidos por subidas reais
  desde o nível 1. Sete skills 7/4/4/4/3/2/1 são fixture autorada; não foi
  demonstrada aquisição natural dessa distribuição em uma campanha.
- [validado] Novo bot `V054HeadlessChecks.RunProgressionBatch`: **35 checks**,
  seed 810, andares 1–4, **1.481 ticks**; sem vitórias/recompensas/skills falsas.
  [Resultado](headless-results.txt). Gravação de replays existe no fluxo; este
  bot não reproduziu separadamente seus novos registros.
- [validado] Trocas de equipamento: 60 mudanças reais, seis famílias,
  armaduras alternadas, mesmo corpo modular/cache de construção preservado.
  [Resultado](equipment-stability.txt).

## Determinismo e campanha

- [validado] P02 `V0454GoldenMasterChecks.RunBatch` antes/depois: andares
  **1/2/5/10/20**, mesmas seeds, ticks, comandos, trilhas, hashes finais e
  replays que a [baseline anterior](../0.45.4/golden-baseline.json).
  Dez entradas e 188 golpes observados. A baseline não foi regravada.
- [validado] Save 43→44 em clones; nível/EXP/atributos já conquistados,
  recursos, equipes, equipamentos, base/Torre e replays preservados.
  [Migração](migration-readonly.txt), [hashes pessoais](SAVE_SAFETY.md).
- [validado] Gate econômico histórico final: **57.349 checks**, 127,369 s.
  [Relatório](../Economy/v0.60.0/result.json), sourceHash
  `B5AD39518826AD3F2E905251C6A3FF7187A81855BD54DB0E0A335A0BE0B33D56`.
  Golden histórico de economia e tempo até andar não foi regravado.
  Isso não certifica a nova curva de progressão até o andar 100.

## Interface / evidência visual

- [validado] `V060PlayModeChecks.RunBatch`, mouse e `-v048TouchTest`:
  **8.718 verificações por provedor**. Cliques atravessam EventSystem/raycast
  real da UI; abertura por função da construção, adiamento/escolha,
  confirmação/conversão, seleção de instrutor/alunos, treino, pesos, timer,
  consentimento do duelo e avisos de skills.
- [validado] **136 PNGs por provedor, 272 no total**. PT-BR, EN e pseudo-loc:
  classes, conversão e treinamento em 1280×720, 1366×768, 1920×1080,
  1920×1200, 2340×1080, 2360×1640, 2520×1080, 2556×1179,
  2560×1440 e 3840×2160. Confirmação/instrutor/físico/duelo nas dez
  resoluções; avisos em 1920×1080. [Galeria](REVIEW.html).
- [validado] Checks verificam caracteres visíveis, retângulos de botões sem
  sobreposição e dimensões ≥48 unidades de referência. Inspeção visual:
  três classes em 1280×720, confirmação 1080p, pseudo-loc panorâmica,
  instrutor em tablet e aviso da combinação.
- [parcial] Elementos fora do ScrollRect são recortados intencionalmente;
  não é truncamento de texto. Runner rola programaticamente. Não há prova
  de gesto, DPI/dp/pt, notch ou safe area física por este conjunto de capturas.
- [parcial] 74 chaves PT/EN novas; EN por máquina, revisão humana pendente.
  Termos/nomes procedurais legados ainda podem aparecer em PT-BR.

## Build final e histórico de repetição

- [validado] Windows x64 final: **Succeeded, 0 erros, 0 avisos**,
  **129.389.511 bytes**, 00:01:16.4486963.
  [BuildReport](build-result.txt); executável em
  `Builds/InfiniteGacha-v0.60.0-Windows/InfiniteGacha.exe`.
- Depois da suíte, restaurados apenas fins de linha de um arquivo grande
  (`NexusFacilitiesUI.BaseInteractions.cs`), com igualdade do texto lógico
  verificada. Diff final: nove linhas adicionadas, duas alteradas.
  Golden P02 e os 201 checks de domínio foram repetidos e passaram.
- O primeiro build repetido foi **bloqueado**, com dois erros de gate,
  porque o hash de fontes do relatório econômico ficou desatualizado.
  Não é omitido como sucesso: `Logs/v060-final-windows-build.log`.
  `V056DomainChecks` foi repetido sem alterar limites/goldens, e o build
  seguinte passou: `Logs/v060-final-windows-retry.log`.
  Logs completos são ignorados no Git; métodos/saídas estão documentados aqui.

## Desempenho e limites honestos

Benchmark curto no **Editor**, antes da correção mecânica de fins de linha,
com o mesmo texto lógico: [CSV](Editor-optimized.csv) / [JSON](Editor-optimized.json).
Medianas: Nexus com 12 heróis **95,2 ms**, combate 2×4 **61,4 ms**,
combate 10×20 **92,7–101,8 ms**. Custo ainda elevado; GPU consta indisponível.
Não são métricas do executável nem certificação de 60 FPS/GTX 1060/celular.
Nenhuma sessão de uma hora foi executada nesta versão.

- [parcial] Arte/encenação de Câmara, instrutor e duelo usa o sistema existente;
  [pedido gráfico](../Requests/progression-v060-graphics.md). Pastas protegidas
  não foram modificadas. Nenhuma afirmação de acabamento 3D final.
- [parcial] Classes/atributos antigos são preservados, mesmo fora da nova curva.
  Timer físico UTC não constitui proteção completa contra adulteração de hora.
- [pendente] Loop completo de preguiça/medo pela ausência de síntese.
- [pendente] Android/iOS **[não validado em dispositivo]**; sem aparelhos,
  emulador disponível ou Mac/conta Apple Developer. Capturas Windows não
  substituem teste real. Não houve certificação móvel nesta tarefa.
