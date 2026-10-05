# v0.86.1 — hotfix de Canvas de popup

- [validado] Exceção anterior reproduzida no Unity, linha 37 de Configure.
- [validado] Causa raiz: componente nativo ausente/fake null não é reconhecido
  pelo operador C# `??`. Dois casos nativos confirmados pelo novo teste.
- [validado] Canvas criado/reutilizado com checagem de UnityEngine.Object;
  ativos/inativos, 200 reaberturas e instalação repetida: PASS 818.
- [validado] Compilação gerenciada inicial runtime/Editor, sem erros/avisos.
- [parcial] Suíte headless completa solicitada; execução em andamento.
- [pendente] Build Windows e gate zero erros/avisos desta versão.
- [pendente] Capturas e aceite visual (orientação anterior de suspensão
  gráfica mantida). Android/iOS [não validado em dispositivo].
- [validado] Save schema 46, RNG, regras, arte e dependências não modificados.
  Hashes finais do save/backup serão conferidos no fecho; PRESERVACAO.md.

## Riscos

Um teste sem GPU prova comportamento nativo e caminhos de UI/input, não
aparência final, taxa de quadros ou dispositivo. Alterações preexistentes
de InputManager/capturas históricas permanecem fora do commit deste hotfix.

## Como testar em cinco passos

1. Abrir GachaDemo no Unity 2022.3.62f3, continuar o save sem reiniciá-lo.
2. Em Itens, abrir/fechar os detalhes de uma arma e repetir três vezes.
3. Abrir os detalhes de uma armadura e conferir ausência da exceção no Console.
4. Abrir a ficha de um herói e a confirmação de troca de equipamento;
   cancelar e conferir que a ficha permanece acessível.
5. Abrir detalhes nos resultados de invocação; executar também
   `Tools/ValidatePopupCanvas.ps1 -FullSuite` em sessão isolada e guardada.
