# Testes v0.79.0

## Linha de base e segurança

- Commit anterior `d71b006`, tag `checkpoint-pre-v079-stored-weapons`.
- GachaDomainChecks antes de alterações: exit 0, PASS 505.
- Todas as execuções em sequência por InvokeGuardedUnityCheck, dois workers,
  prioridade BelowNormal, reserva RAM 4 GiB, commit até 80%, Unity até 5 GiB.
- Save pessoal e backup não são fixtures; SHA256 de ambos antes/depois final:
  `7443D31D2573807AD41D728D2609CF9B3F68581936EB83BD6C0A6427F83EF647`.
- Baseline P02 histórico não regravado; SHA256
  `27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11`.

## Novos testes

| Teste | Resultado atual | Escopo |
| --- | --- | --- |
| V079DomainChecks | PASS 392 | Todas as 57 entradas; slot/filtro/erro/posse/vínculo; reload/migração; PT/EN/pseudo; gate de conteúdo |
| V079PlayModeChecks headless | PASS 17 | Botões reais, toque/mouse simulado, confirmação e rótulo |
| Captura delimitada | PASS 23 | Dois estados reais 1536×864, raycast, clique/toque; inspeção visual do nome/slot/EQUIPADO |
| Suíte completa / P02 | 62 métodos headless, zero falhas finais | Inclui os 60 métodos históricos; P02/replays idênticos |
| P21 | PASS 57.552 | Hash determinístico E31DAD95B7103DCD2E1663730810E7684D93DC624CF5242DAFDEB0D60A0B2CE1 inalterado |
| Build Windows | Succeeded — 0 erros / 0 avisos | Renderer habilitado, 307.118.991 bytes reportados pelo BuildSummary |

Manifesto final: `regression-final.json` (62 headless + um gráfico limitado,
sem substituir histórico de tentativas). Gacha PASS 505 após alterações;
v034 PASS 110 com o texto esperado atualizado. Nenhum baseline regravado.
Compilação em `HostChecks/20261004-215343-InfiniteGachaBuild-BuildWindowsBatch`,
exit 0, sem parada de segurança, 88,52 s de processo medidos pelo watchdog.
Build em `Builds/InfiniteGacha-v0.79.0-Windows/InfiniteGacha.exe`.

P21 final em `Docs/Economy/v0.79.0/result.json`: 113,50 s medidos;
sourceHash 735264883B796B653E2F308E3E1EB90170E1A27310498B587BDFA1C68D26EBB2.
Isso não é FPS nem certificação de aparelho. Capturas em `Captures/`,
galeria `REVIEW.html`. Ícone legado genérico do Chakram observado e registrado
no Backlog; correção canStore não implica arte remodelada.

Uma tentativa inicial do domínio falhou no assert literal `Contains("chakram")`
em pseudo-loc, que acentua deliberadamente a palavra. O teste agora compara
com o template pseudo real, mantendo a checagem dos exemplos em PT/EN. Não
era falha de equipamento. Log malsucedido preservado; resultado final não
esconde tentativas exploratórias.

V0452 também encontrou um assert v034 preso ao fragmento antigo `grande demais`.
A tentativa de guardar lança longa continuava bloqueada. O teste compara agora
com a mensagem exata da chave `equipment79.notStorable`, mantendo os asserts
de rejeição da longa e aceitação da curta. Não alterar golden para isso.

Migração usa fixture anterior formato 46: conserva os itens e contas; grande
sai apenas do slot inválido; Chakram/Grimório permitidos permanecem guardados.
Não há novo campo de save, recalibração de atributos ou consumo de RNG.

## Limites de prova

Não há Android/emulador disponível nem Mac/Apple Developer; Android/iOS
[não validado em dispositivo]. Sem medição nova de FPS/P03 ou sessão longa;
catálogo, mensagem e teste da UI não alteram malhas/shaders/render pipeline.
