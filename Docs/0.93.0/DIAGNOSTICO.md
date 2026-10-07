# Diagnóstico — seleção, cerimônias e resultados

Checkpoint anterior: `checkpoint-before-summon-remake-v0930` → `13b3b65`.
Branch: `feat/summon-remake-v0930`. Sem edição dos caminhos de arte protegidos.

## Já existia e foi preservado

- `SummonCeremony.cs` / `.Summary.cs`: portal, silhueta do modelo modular,
  revelação por estrela, frente persistente, verso 3D explícito, resumo, detalhes.
- `EquipmentSummonCeremony.cs`: portal/rank, resumo, detalhe e repetição;
  compartilha `CeremonyFrame`. Não se criou uma terceira cerimônia.
- `GachaUI.SummonExperience.cs` e `EquipmentSummonUI.cs`: pagamento/registro
  pelos sistemas oficiais antes de iniciar a apresentação.
- `SummonSpendConfirmation`: ouro direto; gemas confirmadas; saldo/capacidade
  revalidados; confirmação consumida uma vez.
- Transparência, diário de 100 heróis, álbum, banner existente, nível do portal,
  áudio/eventos, redução de movimento e camada compartilhada de popups.

## Problemas encontrados

| Antes | Intervenção |
| --- | --- |
| Seletor de modalidade, botões de altares, utilidades e listas em faixas independentes | Um hub compartilhado com modalidade, altar, informações e ações; três estados distinguíveis. |
| Texto literal de preço nos controles legados de equipamento (`100`, `1000`) | Novas ações leem `BalanceCatalog` via regras oficiais; controles antigos ocultos, não fonte do novo layout. |
| Possibilidade de confundir contador 300 com custo | Garantia e custo ocupam áreas distintas; apenas quantidades suportadas são oferecidas. |
| Resultado múltiplo em fileira horizontal; detalhes/virar repetidos | Grade responsiva ou lista, scroll, acesso ao melhor e um único verso 3D ativo. |
| Desenho geométrico de item | Atlas original compartilhado do inventário; identificação honesta de ilustração de família, não modelo exato. |
| Aviso de vínculo com apenas um membro de círculo | Aviso exige pelo menos dois resultados que realmente compartilhem o círculo. Não muda relações geradas. |
| Tema/localização globais reprocessavam esses painéis | `SummonUiScope`: aplicação local, sem laço periódico, sem duplicar escala/pseudo. |
| Sem preferências de cerimônia/resumo/altar | DTO aditivo de apresentação; formato externo 46 mantido, nenhum RNG consumido. |

## Captura e compilação inicial

`GachaDomainChecks.RunBatch` inicial: 505 verificações, exit 0.
Fixture gráfica V065 executada antes da alteração: capturas produzidas em
`Docs/0.65.0/Captures-20261007-112218`, mas exit 1 no teste de roll de item.
Esse teste comparava a geração UI com `compose=true` contra a chamada de regras
com valor padrão `false`; a composição P74 já fazia parte da produção anterior.
Corrigida somente a expectativa do teste para chamar a mesma API com o mesmo
argumento. Não se alterou o sorteio para acomodar o teste.

A cópia preservada está em `Before/Captures-20261007-112218/`. Esse runner
antigo capturou a seleção de equipamentos, cerimônias, resumos e detalhes,
mas não a seleção inicial de heróis. A comparação dessa última tela é, portanto,
parcial: não se apresenta uma captura posterior como se fosse o estado anterior.

## Magenta

A captura inicial `SceneBackground-Corrected.png` e as cenas revisadas não
reproduziram um fundo magenta. Não foi realizada troca de cor para mascarar
shader ausente. Mantidos pipeline/material e correção anterior. Essa observação
não certifica todos os materiais de todas as cenas do jogo.

## Lacunas declaradas

- Equipamentos não possuem diário persistente de invocações: `recentEquipmentIds`
  registra último lote, e inventário não é histórico. O hub informa isso e dá
  acesso ao inventário; não inventa datas ou resultados passados.
- Diário de heróis armazena dia de campanha, não horário civil confiável.
  Interface não fabrica timestamps de registros antigos.
- Arte de família não representa todas as formas/ranks/desgastes individuais.
  Detalhes completos legados conservam sua apresentação anterior.
- Sem aparelhos Android, Mac ou conta Apple Developer: não certificado em
  dispositivos. Capturas em proporções móveis são renderizações Windows.
- Aprovação visual pelo dono continua necessária.

## Limite de disco e autorização

O dono autorizou remover exclusivamente `Builds/InfiniteGacha-v0.89.0-Windows`.
O destino foi conferido, mas a operação foi rejeitada pela ferramenta de
segurança. Nada foi apagado e não se utilizou outro mecanismo para contornar
o bloqueio. A pasta mede 307.194.359 bytes; removê-la não liberaria os 3 GiB
inicialmente solicitados. Os testes continuam somente enquanto o guarda
original de disco/memória permitir. Builds, saves, ZIPs e checkpoints anteriores
permanecem preservados.

## Regressão histórica e preferências — revisão final

Na suíte headless, V091/Polish falhou uma vez em `UI race selection Draconid`.
A execução diagnóstica seguinte passou sem modificar consulta/geração de raça
nem a condição de aprovação. Acrescentado somente o dump do filtro/roster ao
assert para permitir diagnóstico caso se repita. Causa não comprovada; não
apresentada como bug resolvido. Ambas as tentativas ficam em `HostChecks/`.

Revisão da apresentação encontrou três casos locais: seleção do Arsenal podia
repor o último altar heroico; o atalho de inventário conservava legenda de
capacidade; mudança de idioma no histórico repunha seu filtro. Corrigidos sem
alterar geração/registro. Restaurar padrão também sincroniza a modalidade da
UI proprietária. V093 testa esses fluxos, submissão de teclado e preservação
de scroll ao consultar detalhes.

O runner `FullSuite` repete a matriz histórica **headless** e os novos checks
gráficos de invocação. Não equivale à matriz gráfica histórica inteira de
`ValidateVisualSlice.ps1`; não se executa o launcher antigo sem os guardas
de memória/duração adotados para este PC.

O V065 gráfico também foi reexecutado no candidato atual. Detectou um defeito
real: detalhes de equipamento ocupavam 10,5% de uma célula de 420 unidades,
ou 44,1, abaixo das 48 exigidas. Aumentado o espaço da ação e reposicionados
rank/nome/ilustração; o tamanho pequeno também passa a reservar 52,65 unidades.
Não se enfraqueceu o teste. Retirados badge e ação de melhor resultado em lote
individual, mantendo ambos no resultado múltiplo. Capturas/build finais foram
regenerados depois desse ajuste: V065 1.685 e V093 gráfico 10.639 verificações,
build zero erros/avisos. As tentativas anteriores ficam registradas.
