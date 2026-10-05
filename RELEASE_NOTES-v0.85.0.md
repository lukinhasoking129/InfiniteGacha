# v0.85.0 — prioridade compartilhada de popups

## Mudanças

- Detalhes de arma/armadura e ficha de herói compartilham uma camada própria,
  acima dos Canvas ativos da mesma UI. Vale no inventário, Nexus e resultados
  de invocação; não há mais atalhos que rebaixam a ficha para 200/350.
- Canvas e GraphicRaycaster são reutilizados. Fundo gráfico fica como filho
  dentro do Canvas do popup; Image antigo desativado, referências preservadas.
- Seletor/confirmar troca de equipamento, treino/pesquisa/trabalhadores,
  fabricação/alquimia, capacidade/replays, ajuda/FTUE/diálogo/Agenda/ritual,
  Configurações e gestores auditados usam a mesma abertura. Confirmação filha
  continua acima do pai; fechar retorna à tela existente.
- A prioridade é calculada na abertura; sem Update/scanner por quadro.
  Camadas ocultas não interferem e reabrir não acumula sortingOrder.
- Não modifica preços, resultados, regras, campanha, NavMesh, replays ou arte.

## Segurança e arquivos

Branch feat/popup-layering. Tag checkpoint-pre-v085-popup-layering em 814633b
antes da alteração. Save/envelope 46, IDs e baseline histórico preservados.
Sem novo pacote/asset de terceiro; InputManager/capturas/logs preexistentes
não incorporados. Lista de arquivos: Docs/0.85.0/FILES.md.
Causa e auditoria: Docs/0.85.0/DIAGNOSTICO.md. Testes: TESTES.md.

## Validação parcial

PASS 30.088 checks de ordenação + 15 checks de binding na fonte. Não são
execução Unity nem screenshots. Runtime compilou sem diagnóstico; teste
Editor corrigido após erro de enum. Recompilação bloqueada por memória.
Pendente: compilação final Editor, 75 métodos Unity/golden, PlayMode, captura
real de arma e três outros popups, build Windows 0 erros/avisos e P03.
Não há novo executável certificado. O guarda não foi contornado; host chegou
a 85% comprometido. Nenhum programa do dono encerrado.

Runner: Tools/ValidatePopupLayers.ps1 -FullSuite -CaptureUI -BuildWindows.
Ordenação customizada em 32767 é configuração inválida, com diagnóstico
explícito em vez de overflow. Certificação de sorting layers personalizadas,
raycast nativo e aparência depende de executar o runner seguro.
Android/iOS [não validado em dispositivo]. Não foi retomada a suíte gráfica
geral; somente o recorte pedido está preparado. Cinco passos: CHECKLIST.md.
