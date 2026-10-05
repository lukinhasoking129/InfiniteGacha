# Causa raiz e alcance — v0.80.0

## Repetir invocação

A v0.65.0 aplicou a confirmação de gasto aos dois fluxos por pedido anterior.
GachaUI.SummonExperience.RequestRepeatHeroSummon e EquipmentSummonUI.RequestRepeat
chamavam SummonSpendConfirmation.Show incondicionalmente. Não era um erro no
cálculo da moeda, mas uma política mais ampla que a agora solicitada.
Equipamentos usam somente ouro; não foi inventado um novo altar em gemas.

Busca nos scripts por RequestRepeat/SummonAgain/summon.ceremony.again encontrou
duas entradas: os callbacks do CeremonyFrame e os dois métodos públicos acima.
Ambos agora usam SummonSpendConfirmation.Request: ouro verifica disponibilidade
e executa; gemas abrem confirmação. Botões iniciais não são atalhos de repetição
e não mudaram. Até recusa por saldo conserva o preço do pedido no diálogo.

Os novos 32 pares de sorteio detectaram também um caminho antigo que não
terminava: WeaponAppearance(Chakram/Pistol) chamava WeaponAppearance do mesmo
representante, produzindo StackOverflowException. Término explícito e guarda
evitam a recursão; somente descrições dos resultados desse caminho mudam.
Taxas, RNG, rank, atributos e dados históricos permanecem intactos.

As capturas iniciais revelaram Isel/Ajustes sobrepostos a “Pular tudo” nos itens:
NexusCompanionUI ocultava esses atalhos somente durante SummonCeremony de heróis.
SummonPresentationBusy agora inclui a cerimônia de equipamentos e confirmação.
O teste clica no botão real, com raycast, em vez de pular apenas por método.
Falta de ouro também é mostrada no subtítulo visível do resultado, não somente
no log/aba escondida; o resultado permanece aberto, sem modal nem cobrança.

## Preparação

NexusNavigationUI.BuildParty/RefreshParty preservava CycleDuty, MakeLeader e
ShowLeaderSuggestion; TabParty permanece oculto na navegação principal.
No commit **8f4efe5**, v0.69.0, NexusExpeditionUI.BuildPreparation mudou
PartySubtab de Show(NexusPage.Party) para Show(NexusPage.Heroes), enquanto
criava a lista restrita à equipe atual. Heróis permite selecionar membros,
mas não expunha os três controles existentes em Party. A regressão é de
acesso à interface, não ausência de regras.

PreparationLeadership expõe as ações sem admitir heróis livres/de outra equipe.
CycleDuty percorre as sete funções; MakeLeader conserva a seleção por ID ao
reordenar a equipe. O líder é indicado na lista. Sugestões abrem painel rolável,
não alteram a composição automaticamente. ShowLeaderSuggestion antes escrevia
em partyMessage, invisível na Preparação; agora escolhe o destino pela tela.
Bloqueios durante missão e Fora de Controle continuam nas regras existentes.
O acesso a Heróis para editar integrantes foi conservado.

Não há relação causal com confirmar gemas: arquivos/fluxos distintos, ruptura
de navegação anterior à presente correção.

## Provas e limites

Antes visual preservado: ../0.79.0/Captures/Chakram-arma-guardada.png mostra
Preparar sem esses controles. Capturas novas não são mockups; o rótulo “antes”
no runner é o estado antes das ações do teste, não captura retroativa da v0.79.0.
Execuções em CHECKLIST/TESTES; sem certificação de aparelho ou FPS.
