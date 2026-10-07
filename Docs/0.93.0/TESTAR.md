# Como testar em cinco passos

1. Abra **Invocar** em um save com tutorial concluído. Alterne Heróis/Equipamentos
   e Comum/Avançado/Premium. Confira moeda, preço real e x10 somente onde existe.
2. Abra **Probabilidades** e **Histórico**. Confira nível do portal/garantia,
   filtros do histórico de heróis e aviso honesto do histórico de equipamentos.
3. Invoque com ouro; no resumo consulte detalhes e volte, vire uma carta e
   selecione outra. Use **Invocar novamente** três vezes: ouro não pede diálogo.
4. Repita uma invocação de gemas. Confira quantidade, altar e preço; cancele
   antes de confirmar. Depois confirme e confira que clique/toque repetido não
   cobra duas vezes. Teste saldo insuficiente e capacidade ocupada.
5. Em **Apresentação**, teste rápida/pular, grade/lista, tamanho e ordem.
   Saia/retorne e reinicie: preferências persistem sem invocar automaticamente.
   Confira teclado/mouse, toque simulado, PT/EN, fonte 150% e proporção ampla.

Não use o save pessoal como fixture nem force sua capacidade para testes.
Runner isolado: `Tools/ValidateSummonRemake.ps1 -FullSuite -CaptureUI -BuildWindows`.
Arte final e uso real de Android/iOS dependem de validação humana/aparelhos.
