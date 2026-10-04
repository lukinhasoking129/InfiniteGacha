# Validação — v0.76.0

04/10/2026. Segurança: checkpoint-pre-v076-offline-return, a47a08e.
Branch feat/offline-return-loop. Código de arte protegido intacto.

## Verificações novas

V076DomainChecks PASS 91: mesma seed/data, UTC, segunda-feira, sete visitas,
ausência, rollback, login duplicado, armazenamento cheio, metas rotativas,
recolhimento único, conclusão duplicada, derrota, contrato fixado por dia,
descanso sem bypass e missão atravessando meia-noite. Evento ativo/inativo,
recolhimento após fim, cinco marcos, descoberta de material que depois é
consumido, dedupe de monstros, opt-in padrão desligado, limite 2.000 registros,
escape CSV, exportações únicas, revogar sem apagar exportação anterior,
schema 46, identidade/heróis/RNG preservados, migração idempotente e leitura
do save anterior em clones. Nenhuma escrita no save pessoal.

V076PlayModeChecks.RunHeadlessBatch PASS 27: controles da Agenda na cena
real, login, semana, Códice/categoria, evento, consentimento, quatro eventos
tipados, CSV pelo botão, revogação, bloqueio antes do andar 5 e idiomas.

V076PlayModeChecks.RunBatch PASS 1.796: mesmo roteiro mais raycasts reais
EventSystem, callbacks mouse/toque simulado e checks em cinco tamanhos.
40 capturas atuais em Captures/<tela>-<resolução>.png (oito telas/idiomas,
cinco tamanhos). Capturas anteriores 1536×864 preservadas, não sobrescritas.

1280×720, 1920×1080, 2520×1080 (21:9), 2556×1179 (proporção telefone) e
2360×1640 (proporção tablet). Zero assert de texto truncado, sobreposição
entre botões ou target menor que 48 pixels nas telas novas. Itens abaixo
do viewport são recortados intencionalmente por ScrollRect. Não testa toda
a UI antiga, nem inventa certificação dp/pt, notch ou sistema operacional.
Inspeção visual direta: Nexus1280, Daily1280, Codex1920, Arc2520,
Telemetry2556 e pseudo1280. PT/EN/pseudo ilustrados na galeria REVIEW.html.

## Proteção do host

GuardedUnityCheck sequencial, BelowNormal, dois workers, timeout 600 s,
RAM livre mínima 4.096 MB, compromisso até 80%, privado Unity até 5.120 MB.
No gráfico aprovado: privado máximo amostrado 3.204 MB, compromisso 67%,
RAM livre mínima 7.242 MB. Amostragem host.csv a cada ~5 s: NÃO Profiler,
FPS, pico exato, temperatura, orçamento GPU nem prova de estabilidade longa.
Nenhum aplicativo do dono foi encerrado, limite relaxado ou suíte gráfica
geral reativada. Só capturas pedidas; Android/iOS não validados em aparelho.

## Economia

Tools/ProjectReturnBudget.ps1 passou: consumo dos CSVs P21 publicados,
incremento recorrente de 100 gemas/28 visitas e primeira avançada 7–8 dias
mantida. Premissas e hashes em economy-consumed.json. Não é nova simulação
de progresso humano. Docs/Economy/RETENCAO-v0.76.0.md explicita isso.

## Regressão/build

Suíte headless completa aprovada por Tools/ValidateReturnLoop.ps1 -FullSuite.
50 métodos headless distintos; 52 execuções incluem Gacha e P02 repetidos
no runner aninhado. Mais o PlayMode gráfico específico aprovado = 51 métodos
de teste distintos. JSONs return-suite e guarded-suite, HostChecks e
suite-summary.csv registram cada método (build não contado como teste novo).

GachaDomainChecks PASS 505. P02: andares 1,2,5,10,20 e replays aprovados,
SHA256 da baseline mantido:
27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11.
Nenhum golden regravado. P21 runner existente PASS 57.552, 115,88 segundos
medidos no host (não tempo humano). Hash da trilha igual:
E31DAD95B7103DCD2E1663730810E7684D93DC624CF5242DAFDEB0D60A0B2CE1.
SourceHash atual:
0EE6DC22FBC5884F21EC87F0527085B1EE668CC88CBB5A3C59CA5EE8E3336FB0.
CSV/resultados atuais em ../Economy/v0.76.0, sem substituir versões anteriores.
Essa regressão é separada do consumo para calibração de novas recompensas.

Build Windows com renderer e watchdog aprovado: Succeeded, 0 erros/0 avisos,
307.101.591 bytes. Builds/InfiniteGacha-v0.76.0-Windows/InfiniteGacha.exe.
Job inteiro levou 126,0 segundos; não é duração isolada do BuildSummary.
O builder antigo só grava build-result.txt em versões até 0.75: consolidamos
a linha real 6.850 do log em build-result.txt, com origem explícita. Exit 0
exige os três critérios no builder existente; nenhum aviso suprimido.
52 métodos incluindo build, 51 testes; sem benchmark/soak novo do executável.

## Save

SHA256 inicial primário e backup pessoais:
7443D31D2573807AD41D728D2609CF9B3F68581936EB83BD6C0A6427F83EF647.
Conferência FINAL após terminar todos os jobs: ambos continuam com o SHA256
inicial. Formato 46 mantido, sem reset de moeda/heróis/equipes/equipamentos/
Torre/replays. Migração é do clone testado, não escrita no save do dono.
