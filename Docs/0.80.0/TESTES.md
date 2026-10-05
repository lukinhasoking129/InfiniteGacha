# Testes — v0.80.0

## Segurança e linha de base

- Anterior `0bf8ed0`, v0.79.0; tag `checkpoint-pre-v080-repeat-preparation`.
- Branch `feat/repeat-gems-preparation`. GachaDomainChecks PASS 505 antes das
  alterações. InputManager e capturas/relatórios antigos preexistentes preservados.
- Execuções sequenciais pelo watchdog: dois workers, BelowNormal, reserva de
  4096 MiB, commit até 80%, memória privada Unity até 5120 MiB, timeout 600 s.
- Save e backup pessoais são protegidos, não fixtures; ambos conservaram SHA256
  `7443D31D2573807AD41D728D2609CF9B3F68581936EB83BD6C0A6427F83EF647`.
- Baseline P02 não regravado; SHA256
  `27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11`.
- Migração/reload testam fixture anterior, formato 46: saldo, heróis, itens,
  equipes/função, garantia, Torre, replays e estados RNG. Não houve novo campo.

## Cobertura nova

- 32 pares de sorteios de itens: repetir por ouro versus regra direta, mesmo
  estado inicial. JSON completo do resultado e RNG iguais.
- Descrições de todas as 57 entradas HeroWeapon terminam sem recursão.
- Heróis comuns e itens, quantidades 1 e 10: três repetições consecutivas,
  botão real mouse/toque e atalho público. Nenhum modal; preço/quantidade corretos.
- Avançado/Premium: três repetições, modal com valor exato, cancelamento sem
  cobrança, proteção contra clique duplo e mudança de saldo antes de confirmar.
- Ouro insuficiente: resultado conserva-se aberto, aviso visível, nenhuma cobrança.
- Preparar: sete funções, seleção, troca de líder persistida, conselho exato
  da equipe atual, equipe 2 independente, equipe vazia e missão bloqueadas.
- Capturas limitadas a estes fluxos em 1280×720, 1920×1080, 2520×1080 e
  2556×1179, PT/EN/pseudo. Raycast confirma que controles reais não estão cobertos.
  Validador mede os controles novos e seus modais; não certifica a UI inteira.

## Execução final

| Teste | Resultado final | Prova |
| --- | --- | --- |
| V080DomainChecks | PASS 198 | 32 pares determinísticos; 57 descrições; reload anterior; PT/EN |
| V080PlayModeChecks headless | PASS 214 | Repetições 3×, sete funções, liderança, conselho e bloqueios |
| V080PlayModeChecks gráfico | PASS 658 | 52 capturas; raycasts; controles ≥48 pixels; dois primeiros integrantes não cortados |
| Regressão histórica | 64 métodos headless distintos, zero falhas finais | Inclui Gacha PASS 505 e suítes de conteúdo/save/economia/treino/feitos |
| P02 | PASS, 5 andares/replays, 10 entradas, 188 golpes | Baseline não regravado; hashes idênticos |
| P21 | PASS 57.552 | Hash determinístico E31DAD95B7103DCD2E1663730810E7684D93DC624CF5242DAFDEB0D60A0B2CE1 inalterado |
| Windows atualizado | Succeeded — 0 erros / 0 avisos | BuildSummary reporta 307.123.343 bytes; renderer habilitado |

Manifesto `regression-final.json`: 64 métodos headless + um método gráfico
delimitado + build, selecionando a última execução de cada método, sem contar
repetições como testes novos. 91 execuções registradas, uma tentativa inicial
malsucedida preservada, nenhuma falha final. V069 e V077 mouse/toque foram
reexecutados após o layout final; nenhum desvio do fluxo de Preparar/FTUE.
As demais suítes gráficas históricas/global/P03 não foram retomadas.

P21 final: `Docs/Economy/v0.80.0/result.json`, 124,75 s medidos no simulador,
sourceHash `DF9ECD77F43203F8EFB55FC142CD87DFE546FD4C88DC9A1E5F1AD83112ABA966`.
O hash de fontes mudou pelas correções; o hash da simulação não mudou.
Isso não é FPS. Build final em
`HostChecks/20261004-230759-InfiniteGachaBuild-BuildWindowsBatch`, exit 0,
86,85 s de processo medidos pelo watchdog, sem parada de segurança.

Amostras de host das execuções finais, em intervalos de 5 s: mínimo livre
6.825 MiB, máximo de commit 71%, máximo privado Unity 2.977 MiB. Não são
picos instantâneos certificados nem medidas de GPU/dispositivo. Save/backup
pessoais e baseline foram novamente conferidos ao fim e mantêm os hashes acima.

Capturas finais: `HostChecks/20261004-231922-V080PlayModeChecks-RunBatch`,
PASS 658; inspeção amostral confirma ouro sem modal, Avançado 500/Premium 1000 gemas,
função/novo líder/conselho e Pular tudo acessível nos itens. A lista passou a
validar os dois primeiros integrantes por inteiro, mantendo alvos de 48 pixels
nas quatro resoluções renderizadas. Captura adicional mostra DEFINIR LÍDER
habilitado antes do clique e LÍDER ATUAL depois. Nenhuma alteração runtime
após o build; esta última mudança é somente do runner Editor, fora do sourceHash
do P21/build. Não é certificação de dp/pt em aparelho.

## Tentativas preservadas

A primeira execução V080DomainChecks falhou com StackOverflowException nos
sorteios de Pistol/Chakram. WeaponAppearance tentava descrever o representante
da família chamando a si mesma com o mesmo valor. Causa antiga, agora com
término explícito e guarda. Log preservado em
`HostChecks/20261004-221532-V080DomainChecks-RunBatch/unity.log`.
Isso não foi estouro de memória do host. A correção não altera rank, taxas,
atributos, RNG, IDs ou resultados já persistidos.

As primeiras capturas revelaram Isel/Ajustes sobre “Pular tudo” nos itens.
O teste passou a clicar nesse botão com raycast; a visibilidade compartilhada
inclui itens e confirmação, não apenas a cerimônia de heróis. A lista também
recebeu ajuste de altura para não cortar o segundo integrante no recorte testado.

## Limites de prova

Sem Android/emulador disponível ou Mac/Apple Developer: Android/iOS
[não validado em dispositivo]. Sem certificação de FPS, P03, soak ou nova arte.
A suíte gráfica global continua suspensa pelo dono após a tela azul; somente
as capturas delimitadas por este pedido foram autorizadas. Tradução EN nova
e textos procedurais legados continuam aguardando revisão humana/migração geral.

Runner: `Tools/ValidateRepeatPreparation.ps1 -FullSuite -CaptureUI -BuildWindows`.
Build entregue: `Builds/InfiniteGacha-v0.80.0-Windows/InfiniteGacha.exe`.
