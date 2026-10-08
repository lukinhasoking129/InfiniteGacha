# Como testar em cinco passos

Use um save isolado/QA; não altere sua campanha para produzir amostras.

1. Abra Loja de Combate pelo HUD. Alterne Livros/Presentes, busque sem acentos,
   combine filtros, remova etiquetas e mude grade/lista/tamanho/ordem. Volte à
   Base e reabra: cada aba conserva sua visualização.
2. Escolha um destinatário diretamente. Confira equipe/função, estrelas,
   classe e habilidades/capacidade. Mortos não aparecem. Abra a ficha e volte:
   o produto e o scroll devem permanecer. O atalho de exigência de Confiança
   deve manter o herói que originou o pedido.
3. Selecione um livro ainda desconhecido. Confira preço em gemas e aplicação
   direta. Cancele a confirmação: saldo/habilidades permanecem. Confirme uma
   vez e tente clicar novamente: há um débito e um resultado final. Aprendido,
   assimilado, capacidade e saldo insuficiente devem bloquear novas compras.
4. Confira um presente social e um funcional. A confirmação avisa que recusa
   gasta ouro. Compare aceito/recusado em fixtures isoladas; rejeição não é
   erro nem oferta grátis. O único já recebido não pode ser comprado novamente.
   Ferramentas sem aptidão aplicável não prometem ganho funcional.
5. Rode `Tools/ValidateCombatShopRemake.ps1` para domínio/PlayMode/golden.
   Com memória segura, acrescente `-CaptureUI -FullSuite -BuildWindows`.
   Consulte os relatórios e capturas, não apenas o status do comando. Verifique
   PT-BR/EN/pseudo, fonte 150%, proporções móveis, mouse e toque simulado.

Android/iOS: capturas no Windows não certificam aparelho. Ambos permanecem
[não validado em dispositivo]. Sem Mac/Apple Developer/aparelho disponível,
não há validação iOS real ou publicação.
