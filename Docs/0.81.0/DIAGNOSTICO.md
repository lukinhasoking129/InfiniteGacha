# Diagnóstico e alcance — v0.81.0

Baseline recuperável: checkpoint-pre-v081-uncapped-gold, commit 3a646d1
(v0.80.0). Branch feat/uncapped-gold. Save externo continua 46.

## Caminhos encontrados

| Local | Antes | Agora |
| --- | --- | --- |
| NexusEconomyRules.TryCollect | Min(ouro pronto, capacidade - saldo); restante aguardava no prédio | Ouro inteiro recolhido; fração preservada |
| NexusEconomyRules.Accrue | Depósito local de ouro limitado | Sem capacidade local de ouro; janela offline de 8 h preservada |
| ReturnRules.Grant / CanGrant | Limitava ouro e impedia resgatar direitos por saldo alto | Ouro integral; só espaço de materiais e representação numérica são verificados |
| GachaUI.RefreshGems / ResourceCapacity | Ouro saldo/capacidade; alerta e botão no saldo | Apenas saldo, sem alerta ou botão de capacidade |
| NexusNavigationUI.ResourceCapacity | Modal de limite de ouro | Modal exclusivamente de materiais |
| NexusBuildingCatalog.BenefitAt / NexusBaseRules.SelectionSummary | Arsenal/Oficina/Armazém prometiam capacidade de ouro | Só capacidade de materiais |
| buildings / balance / ContentCatalogDocuments | Campos de capacidade de ouro compilados/JSON | Removidos dos dados ativos e schemas C#; IDs/versão de catálogo mantidos |

A pesquisa por GoldCapacity/BaseGoldCapacity/localGoldCapacity/
globalGoldCapacityPerLevel em Scripts e Resources não encontra mais usos
ativos. Nomes antigos aparecem apenas no leitor da **baseline histórica**
do teste pareado e em verificações estáticas de ausência, não em gameplay.

Avisos de depósito cheio/aguar­dando espaço passam a nomear materiais.
Loja, invocação, fabricação, exploração e recompensas da Torre não consultavam
esse teto. Não foram alterados preços, regras de pagamento ou tabelas de taxa.
Os produtores de ouro atualmente publicados têm taxa zero; remover o limite
local não ressuscita produção passiva. Um catálogo temporário **só no teste**
confirma que conteúdo futuro de produção também não depende de capacidade.

## Compatibilidade e riscos

Gold é int32 no save e nas regras existentes. A guarda da coleta/recompensas
tocadas recusa transações além da representação, sem descarte, deixando o
depósito/direito para outra tentativa. Não se afirma proteção de overflow
em todas as outras transações históricas; a revisão global é outra tarefa.

Materiais conservam limites: um prêmio conjunto aguarda se seus materiais
não couberem. Gold-only pode ser recolhido com materiais cheios. Não houve
reset de ouro/gemas/inventário/equipe/Torre/replays. Não editar o save pessoal.
P02 combate e P21 econômico são verificados, não reregravados por conveniência.

## Tentativas e segurança

A primeira chamada Unity foi bloqueada antes de iniciar por espaço em disco.
A exclusão de builds antigos autorizada pelo dono foi recusada pela ferramenta;
não houve exclusão pelo agente. Após o dono liberar espaço, host tinha 18,21 GiB.

A primeira extensão econômica revelou uma fixture JSON que reintroduzia FTUE
no clone e bloqueava login. Corrigida a criação pareada de contas elegíveis,
sem tocar nas regras do tutorial. Uma compilação temporária durante adição do
teste Production viu a declaração ainda ausente; execução parada e retomada
após completar o arquivo. Logs dessas tentativas permanecem no HostChecks.

O runner -Resume foi usado nesta retomada **apenas após revisar que nenhum
runtime/dado mudou** desde os checks anteriores. Use o comando sem -Resume
para validação completa depois de qualquer mudança de código/conteúdo.
Testes gráficos globais/soak/P03 continuam suspensos; só ouro/materiais
capturados. Traduções EN aguardam revisão; mobile não validado em dispositivo.

A captura delimitada também foi interrompida pelo guarda: às 09:05 locais,
memória comprometida chegou a 81% (limite 80%), RAM disponível 4.513 MiB,
Unity privado 2.839 MiB. Nenhum limite foi relaxado; nenhum programa do dono
foi encerrado. Três imagens do saldo foram preservadas; mundo 3D não foi
renderizado nesse recorte. Não repetimos a captura nem declaramos PASS gráfico.
Após parar esse Unity, preflight do P21 sem GPU mediu 8.166 MiB livres/69%
comprometidos; apenas essa validação leve foi retomada naquele momento.

P21/P29 passou; preflight do build às 09:09 mediu 8.946 MiB livres/68%
comprometidos. Mesmo assim, o build foi interrompido após 121,24 s a 81%
(5.350 MiB livres, Unity privado 1.931 MiB). Não foi reexecutado e não há
resumo de build Succeeded ou certificação de zero erros/avisos. Após parar,
nenhum Unity/Bee/compiler filho permanecia ativo; nenhum app do dono foi
encerrado. A entrega fica parcial em captura/build, com código e domínio
preservados. O disco deixou de bloquear; memória comprometida é o bloqueio.
