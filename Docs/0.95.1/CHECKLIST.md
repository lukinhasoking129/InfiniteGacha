# v0.95.1 — refino da Síntese

07/10/2026. Candidato integrado, validação parcial autorizada pelo dono.
Não considerar aceite visual final nem versão certificada do executável.

## Segurança

- [validado] Branch `feat/synthesis-polish-v0951`; checkpoint anterior
  `checkpoint-before-synthesis-polish-v0951` em `5e70fe8`.
- [validado] 375 verificações estáticas de fonte/JSON aprovadas em source-result.json.
  Elas NÃO são checks de domínio, PlayMode ou desempenho.
- [validado] Fonte integral de regras, session, projection, GameSaveData e
  GameSaveService igual ao checkpoint. Fórmulas, chances e esquema 46 não mudaram.
- [validado] Save pessoal principal e baseline histórico SHA-256 conservados.
- [parcial] Backup pessoal tem o mesmo SHA do principal ao ser observado nesta
  etapa, sem baseline independente do início. Não foi aberto por serviços de save.
- [validado] Sem assets externos, pacotes, exclusão ou edição de arte protegida.

## Organização e apresentação

- [parcial] Cartas maiores com molduras de estrelas, classe, nível, equipe/função
  e destino escrito. Material nunca escolhido automaticamente.
- [parcial] Selo original e seta de transferência entre os participantes.
- [parcial] Painéis com pesos explícitos; texto não determina a largura das cartas.
- [parcial] Ganhos não nulos no resumo; comparação completa acessível; EXP destacada.
- [parcial] Chances e compatibilidade legíveis, sem prometer herança.
- [parcial] Estresse/trauma/opinião e remoção permanente continuam visíveis.
- [parcial] Botões compactos e revisão como ação principal; sem ficha duplicada
  no rodapé durante seleção/revisão.
- [parcial] Confirmação conserva os dois nomes, foco em Cancelar, bloqueio do
  gesto de abertura e aviso de perda fora do scroll.
- [parcial] Resultado centrado no receptor com mudanças reais e registro compacto
  do consumido, sem ressuscitá-lo ou reexecutar a transação.
- [parcial] Efeitos/componentes e reações sociais recolhíveis mas acessíveis.
- [parcial] Cabeçalho global identifica Câmara/Resultado somente quando visível.
- [parcial] Scroll do mesmo estado conservado; operações novas começam no topo.
- [parcial] Novo padrão compacto; preferências antigas explícitas não resetadas.
- [validado] 33 novas chaves PT/EN têm argumentos correspondentes; EN marcado
  "revisão humana pendente". Aparência em pseudo-loc ainda não foi capturada.

## Testes, capturas e desempenho

- [validado] Parser PowerShell do runner e diff verificados.
- [pendente] Compilação inicial não concluída: guarda interrompeu o runtime em
  1,36 s (exit 125). Log vazio não é compilação aprovada/zero erros.
- [pendente] Compilação final, Editor e build Windows.
- [pendente] V0951DomainChecks (100 seeds de resumo, cap, sigilo, layout, preferências)
  e suíte original V095 (60 seeds, migração, transação) escritos, NÃO executados.
- [pendente] V0951PlayModeChecks: composição, foldout, confirmação e resultado,
  junto ao fluxo original mouse/toque, filtros, proteção, reabertura e reciclagem.
- [pendente] Golden e regressão completa; baseline apenas preservado, não reexecutado.
- [validado] Captura anterior do dono arquivada com procedência em Captures/README.md.
- [pendente] Capturas atuais reais antes/depois, vídeo e aprovação visual.
- [pendente] Inspeção de clipping, sobreposição, truncamento e fonte 80–150% em
  1366×768, 1920×1080, 21:9 e proporções celulares/tablets.
- [pendente] Medições nativas de 10/50/200/500 heróis, benchmark antes/depois,
  GC/frame, FPS, GPU, draw calls e player. Nenhum número foi estimado como medição.
- [pendente] Android/iOS [não validado em dispositivo]. Windows em proporção
  móvel não certifica aparelhos, notch, safe area real ou ciclo de vida móvel.

Riscos: compilação ainda pendente; posicionamento/enquadramento não inspecionados
no Unity; efeitos artísticos e retratos existentes não refinados nesta etapa;
equipamento pessoal de consumido pode continuar vinculado/indisponível conforme
regra antiga. Descrições procedurais da subficha podem permanecer PT em EN.

[Validação](VALIDACAO.md) · [Diagnóstico/referências](DIAGNOSTICO.md) ·
[Cinco passos](TESTAR.md).
