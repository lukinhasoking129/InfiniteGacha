# Checklist v0.66.0 — exigências acionáveis e eventos contextuais

Escopo: explicar o que já existe. Nenhuma regra de consentimento, chance,
recompensa, combate ou treino foi ampliada. P17 já existia e foi reutilizado.

## Pedido

- [validado] Descanso mostra fadiga atual/alvo e pressão mental atual/alvo,
  fórmula e ação Descansar. Treino mostra sessões realizadas/alvo/restantes
  e orienta concluir sessões no Campo de Treino.
- [validado] Confiança mostra opinião **31/53** (e atualização **44/53**),
  presente compatível/aceito e ordens aprovadas; alerta para ferimentos/luto.
  Não promete bônus por qualquer missão.
- [validado] Rival mostra os dois nomes, alvo de ausência viva e explica
  que separar equipes evita confronto, mas não encerra a recusa atual.
  Síntese é irreversível; nenhum consumo é acionado pelo atalho.
- [validado] Aviso visível no card de Heróis, card de Equipe e Preparar
  **antes** de tentar missão. “Como resolver” abre progresso completo;
  “Abrir ação recomendada” leva à tela existente, não executa a ação.
- [validado] Equipe Fora de Controle usa exigências vivas específicas em
  vez de razão genérica legada. Testes incluem vários heróis e ausência da
  lista antiga de rebeldes; falta de dados é reconhecida explicitamente.
- [validado] TemplateTextService compartilhado com P17/WorldIdentity,
  variáveis nomeadas, PT-BR/EN e pseudo-loc. Campanha, Nexus, missão,
  tutorial e relato de necessidades usam pares source/display.
- [validado] Seis eventos antes/depois em `EVENTOS-ANTES-DEPOIS.csv`.
  Novos registros preservam argumentos; mensagens antigas conhecidas têm
  projeção compatível. Ação antiga ambígua não é rotulada incorretamente.
- [validado] Inventário de emissores/leitores/encaminhamentos e prose legada
  reproduzível em `INVENTARIO-TEXTOS.csv`; consulte `TEXTOS.md` para limites.
- [validado] Teste de domínio novo: **633** verificações.
- [validado] Teste UI novo: **467** verificações, **52 PNGs**, PT-BR/EN/pseudo,
  1366×768, 1920×1080, 2340×1080 e 2520×1080. Avisos novos sem truncamento,
  sobreposição com o botão ou alvo lógico abaixo de 48; não audita todo o HUD.
- [validado] Suíte integral de domínio: **31 métodos** aprovados, incluindo
  505 verificações legadas, goldens/replays e P21 (57.349 verificações).
  Build Windows gráfico: **0 erros / 0 avisos**; evidência em `SUITE.md`.

## Segurança / limites

- [validado] Branch `feat/exigencias-eventos-contextuais`; checkpoint
  `checkpoint/demand-context-before-20261001` aponta à v0.65.0 (931de38).
  Arquivos/ZIPs anteriores não sobrescritos. Arte protegida não modificada.
- [validado] Schema de save **46**; clone do save anterior migra sem reset
  de ouro, gemas, heróis e replays. Save pessoal não é saída de testes.
  SHA-256 de save e backup pessoal permaneceu idêntico antes/depois.
- [parcial] EN gerado por IA, revisão humana pendente. Fragmentos de
  recompensa/briefing/epitáfio e validações fora desta migração podem continuar
  em PT-BR; não foi declarada localização global concluída.
- [parcial] Mensagens legadas sem marcador único mantêm o texto original,
  em vez de inferir significado errado. Não há novo diálogo cinematográfico.
- [pendente] Android/iOS **[não validado em dispositivo]**. Capturas Windows
  em paisagem e ponteiros simulados não certificam dp físico/safe area real.
- [pendente] FPS/GC por frame e suíte gráfica integral não medidos nesta
  tarefa. Guarda de memória/tempo não prova a causa da tela azul anterior.

## Como testar em 5 passos

1. Abrir o executável Windows v0.66.0 ou GachaDemo no Unity; continuar o save.
2. Abrir Heróis com uma recusa conhecida. Conferir atual/alvo e sugestão no
   card antes de tocar em Adicionar ou tentar entrar na Torre.
3. Tocar em Como resolver e Abrir ação recomendada; conferir Loja, Campo,
   Preparar ou Equipe conforme o tipo. Não há gasto automático.
4. Atender parcialmente a exigência e reabrir Heróis/Preparar. Conferir
   progresso novo; em Equipe → Ver exigências, conferir o resumo específico.
5. Conferir os eventos de retorno e os seis exemplos da galeria. Para
   reproduzir fixtures sem alterar seu save: executar
   `Tools/ValidateDemandText.ps1 -IncludeUI -BuildWindows` com Unity fechado.
