# Validação — v0.74.0 (04/10/2026)

## Resultado

**47 métodos distintos de domínio/integração passaram**, incluindo toda a
suíte headless do runner existente. Não somar execuções repetidas, probes ou
métodos que não encerram o Editor como se fossem verificações adicionais.
Evidências por método em `suite-summary.csv` e `HostChecks/<timestamp>/`.
Logs completos ficam localmente; os resultados e amostras do watchdog
integram o checkpoint. Métodos gráficos não foram executados.

| Verificação | Resultado |
|---|---|
| GachaDomainChecks (baseline e pós-alteração) | PASS 505 |
| V074DomainChecks final | PASS 1.704 |
| V074PlayModeChecks sem GPU | PASS 51 |
| Validador V074 e validador geral de conteúdo no build | PASS |
| Golden P02 | PASS: 5 andares/replays, 10 entradas, 188 golpes |
| Economia P21 final | PASS 57.552; 112,93 s neste host |
| Comparação de pulls com/sem composição | 3.000; zero mudanças de raridade/stats/RNG/custos |
| Replays pessoais, regras do checkpoint versus atuais | 20 resultados/hashes idênticos |
| Medição de conteúdo | 280.000 saídas; 56 linhas/coortes |
| Build Windows | executável gerado; 0 erros / **2 avisos**; gate estrito reprovado |

Domínio cobre seed/idioma/reinício, unicidade do roster, sinergia/oposição,
fontes consumidas, três níveis de fusão sem ciclos, payload persistido,
requisitos de arma, efeito passivo e dano ativo real. Testa ainda restauração
dos atributos temporários e cooldown, diferença entre empréstimo da espada
enferrujada e emergência desarmada, checksum de payload novo, preservação
de papéis nomeados e clonagem de save anterior. PlayMode exercita GachaSystem,
equipamentos, fusão e criação de missão/snapshot; não prova layout ou arte.

Fechamento da medição: 3.282 nomes de técnica distintos, 1.679 assinaturas
tags+payload e **972 projeções de bônus/requisitos reais**, mantendo nível e
ação passiva fixos. A última checagem elimina tags cosméticas da contagem;
mudou somente o ensaio Editor, não regras/conteúdo do player ou hash P21.

P21 mantém a coorte histórica explicitamente (`SimulationContext.Use` com
composição desativada); seus goldens não foram substituídos. A coorte nova
é verificada separadamente nos checks V074. Não apresentar isso como
balanceamento prolongado de toda combinação nova.

Hash P21 histórico, inalterado:
`E31DAD95B7103DCD2E1663730810E7684D93DC624CF5242DAFDEB0D60A0B2CE1`.
Hash das fontes/conteúdo da execução final:
`710A2E4472D8E006958EA17F7C0B587DCE78A9C363E2B2C5F4CBA84C4AC2C7E1`.
Relatórios completos: `../Economy/v0.74.0/`.

## Segurança e save

Save e backup pessoais foram apenas lidos; SHA-256 de ambos antes/depois:
`7443D31D2573807AD41D728D2609CF9B3F68581936EB83BD6C0A6427F83EF647`.
Preservados 22 heróis, 52 equipamentos, 20 replays e 12 construções, sem
reset de recursos/equipes/Torre. Formato continua 46. Não publicar JSON
pessoal ou DLL temporária do comparador junto dos assets.

SHA-256 do baseline P02, inalterado:
`27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11`.
Checkpoint anterior: `checkpoint-pre-v074-compositional-depth`, 779dda4.

Execução sequencial, sem GPU, dois workers, BelowNormal, timeout 600 s,
reserva mínima 4.096 MB, compromisso máximo 80%, Unity privado até 5.120 MB.
Nos 47 resultados finais aprovados: 303 amostras do watchdog, reserva mínima
9.144 MB, compromisso máximo 61%, pico amostrado privado Unity 2.551 MB.
São métricas de segurança do processo Editor, **não** benchmark do gameplay
ou medição de FPS/GC/draw calls. O build tem amostras próprias no HostChecks.

## Build e tentativas não aprovadas

Build final `20261004-022240-InfiniteGachaBuild-BuildWindowsBatch`:
306.794.199 bytes, duração Unity 62,55 s (watchdog/processo 84,72 s).
Player local: `Builds/InfiniteGacha-v0.74.0-Windows/InfiniteGacha.exe`.
Não executado para teste gráfico; build não foi certificado em hardware-alvo.

Os dois avisos são de SkyManager nas cenas `GachaDemo` e
`CharacterVisualSlice`: “GfxDevice renderer is null. Unity cannot update the
Ambient Probe and Reflection Probes that the SkyManager generates.”
O `-nographics` mantém a suspensão solicitada pelo dono. Não silenciamos os
avisos nem relaxamos o gate de zero avisos; ele retorna exit 1. Validar probes
e build sem GPU desativada exige a retomada autorizada da validação gráfica.

Tentativas anteriores ficam registradas, não contam como PASS:

- Primeiro P02 reprovou: novos campos após `feat` alteravam a projeção JSON
  histórica. Campos opcionais movidos antes de `feat`; comparação de legado
  remove somente payload ausente/versão zero. Goldens finais passaram.
- Chamada inicial de `V074ContentValidation.Validate` não era entrypoint de
  batch com encerramento; trocada por `RunBatch`, sem relaxar watchdog.
- P21 às 02:12 reprovou frescor porque o último ajuste de requisito de arma
  mudou fontes durante a medição. Hash de simulação permanecia igual. Código
  congelado e nova execução às 02:20 passou; nenhuma nova baseline gravada.
- Duas tentativas de build geraram o player com os mesmos dois avisos;
  nenhuma é anunciada como build estrito aprovado.

## Defeito histórico de replays

Todos os 20 replays pessoais já divergiam do checksum **gravado** na v073.
O comparador compila as regras daquele checkpoint fora de Assets e usa
somente um adaptador JSON de DTOs no Editor. Reproduzir com regras antigas
e atuais fornece exatamente o mesmo hash e término para os 20 casos:
`replay-before-after.csv`. Assim há ausência de regressão desta mudança,
mas **não** aprovação dos checksums históricos. Dívida P1 no Backlog;
nenhum replay foi apagado ou regravado para esconder o problema.

## Não validado

- Percepção humana de repetição, silhueta e leitura dos nomes/textos na UI.
- Capturas, truncamento/sobreposição e PT/EN/pseudo-loc gráficos.
- FPS, GC/frame, draw calls, sessão longa da coorte nova e equilíbrio de
  todas as fusões possíveis. Assinaturas distintas não são ações inéditas.
- Nova arte, modelos 3D de relíquias e ajustes raciais de cor do factory.
- Android/iOS **[não validado em dispositivo]**; nenhum pacote novo.
- Revisão humana das 175 traduções e adequação fonética por linguista.

## Reproduzir

1. `Tools/InventoryProceduralBanks.ps1` (baseline preservado).
2. `Tools/ValidateComposition.ps1 -FullSuite` (somente headless).
3. Para diagnóstico pessoal opcional, preparar o comparador com
   `Tools/PrepareLegacyReplayComparison.ps1` e executar
   `V074LegacyReplayChecks.RunBatch` pelo runner protegido.
4. `-BuildWindows` mantém o gate estrito; os dois avisos atuais fazem falhar.
5. Não iniciar captura/gráficos/dispositivos como se já estivessem aprovados.
