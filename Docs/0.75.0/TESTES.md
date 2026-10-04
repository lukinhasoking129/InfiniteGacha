# Validação — v0.75.0 (04/10/2026)

## Executado

**48 métodos distintos de domínio/integração passaram**, incluindo toda a
suíte headless existente do runner. Não somar execuções repetidas ou tratar
uma invocação como uma verificação única sem descrever o teste. Detalhes em
suite-summary.csv e HostChecks/<timestamp>/result.json/host.csv; logs completos
ficam localmente. Testes gráficos continuam suspensos por solicitação do dono.

| Ensaio | Resultado |
|---|---|
| Baseline GachaDomainChecks e pós-alteração | PASS 505 |
| Baseline P02 e pós-alteração | PASS: 5 andares/replays, hashes preservados |
| V075DomainChecks final | PASS 33.750 |
| V075PlayModeChecks sem GPU | PASS 99 |
| Validador de dados V075 | PASS no domínio; também é gate obrigatório do build |
| Amostra de novos pulls | 30.000, zero incoerências; pares antigos com mesmas estrelas/RNG/pity |
| Papéis nomeados | 12 × 3 mundos; classes, histórias e famílias preservadas |
| Gerador direto | 180 casos repetidos por seed; RNG/orçamento iguais ao gerador antigo |
| P21 histórico | PASS 57.552; 104,29 s de execução medida neste host |
| Replays pessoais vs checkpoint | PASS 20 mesmos resultados/hashes; dívida de checksum gravado abaixo |
| Build Windows | executável gerado; 0 erros / **2 avisos**; gate estrito reprovado |

PlayMode percorre o serviço real de invocação, registro no roster,
RefreshHeroBonuses, recarga de save e snapshot de missão, incluindo a espada
enferrujada temporária. Não prova render, moldura, layout, animação ou arte.
Domínio injeta arma/skill/atributo incorretos para confirmar reprovação do
auditor, testa civis, ★1 sem arma própria, mages sem altar comum, banner
mundano sem escola vazada, assinaturas de espadachim e preservação de saves.

O último ajuste foi somente no teste V075: incluiu repetição do gerador direto
e verificação dos recursos/Torre/replays da migração em memória. As regras de
jogo já tinham sido congeladas na execução da suíte completa; o domínio novo
e P21 foram executados novamente depois disso. Nenhum golden foi regravado.

## Goldens e coortes

P02 SHA-256, inalterado:
`27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11`.

P21 deterministicHash, inalterado:
`E31DAD95B7103DCD2E1663730810E7684D93DC624CF5242DAFDEB0D60A0B2CE1`.

sourceHash da execução P21 final:
`56E0C0C8339A0CFFE1F6DA80FC7EBC43BFA5F384B127A31FFD4F2E986B622008`.

P21 mede sua coorte histórica explicitamente, não a potência de todos os
heróis novos reorientados. V075 mede a nova coorte separadamente com o mesmo
serviço real de geração do P21. Fonte/detalhes em ../Economy/v0.75.0/.
Os bins do ensaio pareado incluem x10 e garantia dirigida; não são taxas
naturais anunciadas. A soma dos pontos preservada não prova mesmo DPS.

## Segurança e persistência

Save/backup pessoais apenas lidos, SHA-256 antes/depois:
`7443D31D2573807AD41D728D2609CF9B3F68581936EB83BD6C0A6427F83EF647`.
22 heróis, 52 equipamentos, 20 replays, 12 construções; formato 46 mantido.
Metadados de nascimento novos não são instalados por Upgrade de heróis antigos.

Todos os jobs em sequência, sem GPU, dois workers, BelowNormal, timeout 600 s,
reserva mínima 4.096 MB, compromisso até 80%, Unity privado até 5.120 MB.
Nos resultados finais dos 48 métodos: 337 amostras; RAM disponível mínima
8.533 MB, compromisso máximo 62%, pico privado Unity amostrado 2.636 MB.
São métricas de **segurança do Editor**, não FPS/GC/draw calls do jogo.
O build tem amostras separadas; nenhum aplicativo do dono foi encerrado.

## Dívida anterior de replay

Os 20 replays pessoais já divergiam do checksum **gravado** no checkpoint
v073. O comparador read-only V074LegacyReplayChecks reproduziu cada registro
com as regras do checkpoint e atuais: mesmos hashes e término nos 20 casos.
Assim não há regressão desta alteração, mas não há aprovação do checksum
histórico. Não se apagou/regravou snapshot para fazer o teste passar.
Evidência do comparador em HostChecks/20261004-095411-V074LegacyReplayChecks-RunBatch.

## Não certificado

- Capturas, arte, animação, leitura da UI, comprimento dos novos nomes de classe.
- FPS, GC/frame, draw calls, sessões longas e equilíbrio humano da coorte nova.
- Android/iOS [não validado em dispositivo]; nenhum pacote novo.
- As regras se referem à invocação, não vetam equipamento/treino posterior
  escolhido pelo jogador. Heróis antigos podem conservar pacotes incoerentes.

## Build Windows

`Builds/InfiniteGacha-v0.75.0-Windows/InfiniteGacha.exe` gerado, 306.801.871
bytes; duração Unity 80,60 s (processo/watchdog 104,68 s). Não executado para
teste gráfico. Gates de conteúdo, incluindo V075ContentValidation, passaram.

Os dois avisos são SkyManager nas cenas GachaDemo e CharacterVisualSlice:
renderer GfxDevice nulo impede atualização dos Ambient/Reflection Probes.
É o mesmo problema registrado no build v074 sem GPU. Mantida a suspensão de
gráficos e o gate de **zero avisos**, que retorna exit 1. Não interpretar
Succeeded do compilador como aceite estrito; não silenciar o diagnóstico.
Evidência em HostChecks/20261004-095809-InfiniteGachaBuild-BuildWindowsBatch.
