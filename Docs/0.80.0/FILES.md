# Arquivos — v0.80.0

## Runtime modificado

- `Assets/Scripts/SummonSpendConfirmation.cs`: política compartilhada de repetir
  por moeda e preço conservado em caso de saldo insuficiente.
- `Assets/Scripts/GachaUI.SummonExperience.cs`: repetição de herói, recusa visível,
  estado compartilhado de cerimônias para os atalhos flutuantes.
- `Assets/Scripts/EquipmentSummonUI.cs`: repetição direta de itens com ouro.
- `Assets/Scripts/SummonCeremony.cs` e `EquipmentSummonCeremony.cs`: aviso de
  repetição indisponível na própria tela de resultado.
- `Assets/Scripts/NexusCompanionUI.cs`: oculta Isel/Ajustes também na cerimônia
  de itens para não cobrir “Pular tudo”.
- `Assets/Scripts/NexusNavigationUI.cs`: direciona o conselho à Preparação e
  limpa o modal ao navegar.
- `Assets/Scripts/NexusNavigationUI.PreparationTeam.cs`: lista compacta,
  identificação do líder, criação/atualização dos controles.
- `Assets/Scripts/NexusExpeditionUI.cs`: reserva vertical da coluna direita
  para não cortar o segundo integrante ao inserir os controles de liderança.
- `Assets/Scripts/EquipmentGachaRules.cs`: termina a descrição de Pistol/Chakram,
  evitando recursão infinita descoberta pelos novos sorteios de regressão.
- `Assets/Scripts/GachaUI.cs`: versão 0.80.0.

## Runtime criado

- `Assets/Scripts/NexusNavigationUI.PreparationLeadership.cs` e `.meta`: acesso
  às regras existentes de função/liderança e conselho rolável da equipe atual.

## Editor e runner

- Novos `Assets/Editor/V080DomainChecks.cs`, `V080PlayModeChecks.cs`,
  `V080PlayModeChecks.Flows.cs`, `V080PlayModeChecks.Capture.cs`, com os `.meta`.
- `Assets/Editor/V065PlayModeChecks.Flows.cs`: atualiza o teste legado de
  confirmação universal para a nova política, mantendo saldo/quantidade.
- Novo `Tools/ValidateRepeatPreparation.ps1`: testes atuais, regressão histórica,
  capturas delimitadas e build pelo watchdog já existente.

## Dados e versão

- `Assets/Resources/Localization/pt-BR.json` e `en.json`: oito chaves originais.
- `Docs/Localization/REVIEW.csv`: oito traduções EN aguardando revisão humana.
- `ProjectSettings/ProjectSettings.asset`: somente bundleVersion 0.80.0.

## Documentação e provas

- `README.md`, `RELEASE_NOTES-v0.80.0.md`, `Docs/Decisions.md` e adendo em
  `Docs/Visual-v044/CHECKLIST.md`.
- `Docs/0.80.0/`: CHECKLIST, DIAGNOSTICO, TESTES, FILES e REVIEW.html;
  resultados de domínio/PlayMode/UI, manifesto de regressão, prova do build.
- `Docs/0.80.0/Captures/`: estados de Preparar e repetir invocação em quatro
  tamanhos; o nome `Preparacao-antes` é o estado antes das ações do bot, já
  na versão corrigida. A comparação anterior usa a captura preservada v0.79.0.
- `Docs/0.80.0/HostChecks/`: logs Unity, amostras de memória do host e resultados
  das execuções; inclui a tentativa inicial que revelou StackOverflowException.
- `Docs/Economy/v0.80.0/`: relatórios P21 gerados pelo simulador existente.

Nenhum fonte de arte protegido, dependência ou save pessoal foi editado.
`ProjectSettings/InputManager.asset` e mudanças antigas de relatórios/capturas
não fazem parte desta entrega. Builds ficam fora do Git, como já previsto.
