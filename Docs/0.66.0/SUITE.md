# Validação v0.66.0 — 01/10/2026

## Resultado aceito

- **31 métodos de domínio aprovados**, sequencialmente, em
  `guarded-suite-20261001-094909.json`. A última entrada desse arquivo é a
  tentativa de build interrompida; não foi reescrita para parecer aprovada.
  O build aceito foi executado depois, isoladamente.
- V066: **633 verificações** (`domain-checks.txt`), progresso, condições reais,
  Fora de Controle específico, templates, idiomas, checksum e save anterior.
- UI V066: **467 verificações**, **52 PNGs**, em
  `Captures-20261001-133528/`, `layout.csv` e `ui-checks.txt`.
  PT-BR/EN/pseudo; 1366×768, 1920×1080, 2340×1080 e 2520×1080.
  Clique pelo EventSystem com raycast (ponteiros mouse/toque), quatro ações
  recomendadas e equipe Fora de Controle. Não há gasto automático.
- Legado principal: **505 verificações**; V062: 299; V064: 99; V065: 154.
  P02 golden: **5 andares e replays (1, 2, 5, 10, 20)**, 10 entradas e 188
  golpes; hashes históricos idênticos, sem regravar o golden.
- P21: **57.349 verificações**, **98,4261145 s** de execução da simulação.
  Relatórios em `../Economy/v0.66.0/`; `result.json` registra o hash e premissas
  dos simuladores existentes. Isso não mede FPS do executável.
- Build Windows: **Succeeded, 0 erros, 0 avisos**, 306.906.719 bytes,
  BuildSummary **90,1152051 s** (guard total 162,88 s).
  `../../Builds/InfiniteGacha-v0.66.0-Windows/InfiniteGacha.exe`.

## Métodos de domínio executados

Todos com exit 0. Evidência por método: `HostChecks/<timestamp>-<método>/result.json`
e `host.csv`. Logs brutos permanecem no workspace local.

```
V066DomainChecks.RunBatch
V065DomainChecks.RunBatch
V064DomainChecks.RunBatch
V062DomainChecks.RunBatch
V0454GoldenMasterChecks.RunBatch
GachaDomainChecks.RunBatch
V032DomainChecks.RunBatch
V033DomainChecks.RunBatch
V036DomainChecks.RunBatch
V0454EventBusChecks.RunBatch
V0460DomainChecks.RunBatch
V0461DomainChecks.RunBatch
V0462DomainChecks.RunBatch
V0463DomainChecks.RunBatch
V047LocalizationChecks.RunBatch
V048MobileChecks.RunBatch
V049DomainChecks.RunBatch
V051DomainChecks.RunBatch
V052DomainChecks.RunBatch
V053DomainChecks.RunBatch
V054DomainChecks.RunBatch
V054HeadlessChecks.RunBatch
V055DomainChecks.RunBatch
V057DomainChecks.RunBatch
V058DomainChecks.RunBatch
V059DomainChecks.RunBatch
V060DomainChecks.RunBatch
V061DomainChecks.RunBatch
V054HeadlessChecks.RunSettlementBatch
V054HeadlessChecks.RunProgressionBatch
V056DomainChecks.RunBatch
```

## Tentativas, segurança e correções de teste

Guard sem relaxar limites: dois workers, prioridade BelowNormal, mínimo
4 GiB livre, commit máximo 80%, memória privada Unity máxima 5 GiB.
Nenhum aplicativo do usuário foi encerrado. Nenhum BSOD observado nesta rodada;
a causa do episódio anterior continua não diagnosticada.

- `100500` build gráfico: exit 125, interrompido ao observar commit **82%**.
  Memória privada Unity 2.484 MB; mínimo livre 4.971 MB. Não foi aceito.
- `100910` build headless: exit 1; artefato gerado mas **2 avisos** de
  ambiente/reflection probes sem GfxDevice. `headless-build-result.txt`
  preservado; avisos não foram silenciados ou tratados como sucesso.
- `101410` build gráfico aceito: exit 0, máximo commit **80%**, memória
  privada Unity **1.939 MB**, mínimo livre **5.265 MB**.
- `102117` UI: teste procurava o estado Fora de Controle no Summary, mas ele
  está no Heading. Corrigido o seletor do teste, não o gameplay.
- `102603` UI: esperava fadiga fixa 56; o tick de alojamento existente já a
  reduzira para 54. Corrigido para validar herói selecionado + estado vivo,
  sem desligar a recuperação nem enfraquecer a verificação do atalho.
- `103452` UI final: exit 0, 467 verificações; máximo commit **80%**, memória
  privada Unity **3.026 MB**, mínimo livre **5.111 MB**.

Os últimos ajustes após o build foram somente no teste Editor e documentos;
código runtime, tabelas e arte do build aceito são os validados.

## Save, escopo e limitações

Schema externo **46** mantido. Migração usa clone desserializado do save
anterior, verificando ouro/gemas/quantidade de heróis/replays. Save e backup
pessoais não foram gravados: SHA-256 antes/depois de ambos:

`00BFB02B578063CEE087C005D0965F25B3E28E107DD2D1AA44AB4ADF2AC35D2A`

Layout cobre os avisos e controles novos, não a suíte gráfica histórica inteira.
Nenhum teste físico Android/iOS: **[não validado em dispositivo]**. Não houve
medição nova de FPS, GC/frame ou certificação térmica. EN gerado por IA:
revisão humana pendente; fragmentos legados podem continuar em PT-BR.
Capturas são da cena real em PlayMode; não se declara nova validação manual
do executável nem performance certificada.

Reproduzir com Unity fechado: `Tools/ValidateDemandText.ps1 -IncludeUI -BuildWindows`.
Cada execução cria evidências com timestamp; o guard pode interromper caso
a máquina esteja acima dos limites. Não reexecutar automaticamente sem
verificar o motivo da interrupção.
