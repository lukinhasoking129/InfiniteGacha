# v0.86.1 — hotfix de Canvas de popup

- [validado] Exceção anterior reproduzida no Unity, linha 37 de Configure.
- [validado] Causa raiz: componente nativo ausente/fake null não é reconhecido
  pelo operador C# `??`. Dois casos nativos confirmados pelo novo teste.
- [validado] Canvas criado/reutilizado com checagem de UnityEngine.Object;
  ativos/inativos, 200 reaberturas e instalação repetida: PASS 818.
- [validado] Compilação gerenciada inicial runtime/Editor, sem erros/avisos.
- [validado] PlayMode real v085 PASS 61: arma, armadura, herói, confirmação
  aninhada, Configurações, capacidade e detalhes nas duas cerimônias; raycasts
  de mouse/toque simulado. Executado após corrigir a fonte de produção.
- [validado] 505 verificações principais; P02 com cinco andares/replays
  e hashes finais/trilha tática idênticos. C# runtime/Editor compilados no
  Unity durante os runners, nenhuma ocorrência de error CS/warning CS.
- [parcial] Suíte completa: 25 métodos aprovados de 78 planejados.
  V085DomainChecks revelou premissa inválida de lifecycle em EditMode;
  fixture corrigida, mas reteste e novo ciclo automático de 500 reaberturas
  bloqueados no preflight por memória. Não declarar esse teste aprovado.
- [pendente] V054 interrompido pelo guarda (exit 125); mais 51 métodos
  não iniciados. Não contar seu marcador PASS no log como aprovação do runner.
- [pendente] Build Windows/zero erros e avisos: preflight bloqueou a execução.
- [pendente] Capturas e aceite visual (orientação anterior de suspensão
  gráfica mantida). Android/iOS [não validado em dispositivo].
- [validado] Save schema 46, RNG, regras, arte e dependências não modificados.
  Hashes finais de save/backup/golden idênticos; PRESERVACAO.md.

Código salvo no commit 42e4543. Resultados finais em TESTES.md;
Regression-20261005-162957/result.json preserva inclusive falha/stop.

## Riscos

Um teste sem GPU prova comportamento nativo e caminhos de UI/input, não
aparência final, taxa de quadros ou dispositivo. Alterações preexistentes
de InputManager/capturas históricas permanecem fora do commit deste hotfix.
O conjunto completo e o novo teste de lifecycle ainda precisam de execução;
não há player novo certificado. Última leitura do host: 87% comprometido.

## Como testar em cinco passos

1. Abrir GachaDemo no Unity 2022.3.62f3, continuar o save sem reiniciá-lo.
2. Em Itens, abrir/fechar os detalhes de uma arma e repetir três vezes.
3. Abrir os detalhes de uma armadura e conferir ausência da exceção no Console.
4. Abrir a ficha de um herói e a confirmação de troca de equipamento;
   cancelar e conferir que a ficha permanece acessível.
5. Abrir detalhes nos resultados de invocação; executar também
   `Tools/ValidatePopupCanvas.ps1 -FullSuite` em sessão isolada e guardada.
