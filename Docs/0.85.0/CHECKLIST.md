# v0.85.0 — popups acima da tela de origem

Estado: implementação com **validação parcial**. Não há captura nova aprovada.

- [validado] Branch `feat/popup-layering`, checkpoint anterior
  `checkpoint-pre-v085-popup-layering` em 814633b. Não sobrescreveu ZIP/tag antigo.
- [validado] Inspeção das entradas de equipamento/herói e dos Canvas 120–960;
  quatro conflitos de prioridade reproduzidos numericamente, não graficamente.
- [validado] Ordenação de produção: 30.088 verificações leves, incluindo
  10.000 reaberturas simuladas, 32 níveis e ordem saturada; 15 checks de fonte.
- [parcial] Camada integrada em detalhes, confirmação e demais famílias
  auditadas. Fundo/raycaster próprios; nenhuma varredura por quadro.
- [parcial] Compilação gerenciada: runtime passou. Primeira compilação Editor
  apontou nome de enum incorreto no teste; fonte corrigida para NexusPage.Altar.
  Nova tentativa bloqueada antes de compilar por memória. Ver TESTES.
- [validado] Save/backup pessoais, formato 46, IDs, baseline P02 e arte
  protegida preservados (hashes pós-edição em PRESERVACAO.md).
- [pendente] Reprodução/captura real do detalhe de arma na frente. Preparado
  em V085PlayModeChecks; não usar o teste numérico como screenshot.
- [pendente] Execução Unity de arma/armadura/herói, confirmação de troca,
  capacidade, Configurações e cerimônias; raycasts mouse/toque reais do runner.
- [pendente] Aceite de pelo menos três outros popups: conferir ficha de herói,
  confirmação de equipamento, capacidade e Configurações. Roteiro abaixo.
- [pendente] Suíte Unity completa: 75 métodos headless previstos, incluindo
  novos checks, 505 principais, P02/replays e regressão das cerimônias.
- [pendente] Build Windows 0 erros/avisos, layout/capturas, P03/GC de UI.
- [pendente] Android/iOS [não validado em dispositivo]. Não há pacote novo.

## Como testar em cinco passos

1. Com margem de memória, abra GachaDemo e o inventário Itens. Escolha uma
   arma existente → DETALHES. A ficha e seu fundo devem cobrir a tela, e FECHAR
   deve voltar ao mesmo inventário. Não precisa gastar moedas.
2. Repita para armadura e abra a ficha de um herói em Heróis. Confirme nome,
   preview e controles legíveis sobre a lista, não atrás dela.
3. Na ficha de integrante de equipe, TROCAR ARMA → EQUIPAR. A comparação deve
   cobrir o seletor; CANCELAR volta ao seletor e MANTER E VOLTAR à ficha.
4. Abra a explicação de materiais/capacidade e Configurações dentro do jogo.
   Depois repita ajuda/treino/pesquisa. Confirme cliques no popup e retorno ao
   painel de origem. Reabra várias vezes; não pode perder prioridade.
5. Rode `pwsh -File Tools/ValidatePopupLayers.ps1 -FullSuite -CaptureUI
   -BuildWindows`. Inspecione os PNGs datados em Docs/0.85.0, especialmente
   `02-detalhe-arma-frente`, e os relatórios PASS/FAIL. O runner isola o save;
   não remove o guarda de 4 GiB livres/80% commit/10 GiB disco. Capturas em
   proporção de celular no Windows não validam aparelhos.

Teste leve independente de Unity: `pwsh -File Tools/CheckPopupLayers.ps1`.
Não executá-lo se o guarda de memória também estiver excedido.
