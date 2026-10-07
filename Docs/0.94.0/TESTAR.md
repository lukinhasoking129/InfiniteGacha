# Como testar em cinco passos

1. Abra o projeto no Unity 2022.3.62f3 e confirme v0.94.0. Use um save de teste;
   não apague/reinicie o save pessoal. Feche por conta própria aplicativos
   pesados antes dos runners. Não relaxe os guardas.
2. Em Invocar → Heróis, selecione Comum, Avançado e Premium. Confira as três
   ilustrações, nome/seleção, moeda/custo e regras em "Sobre este altar".
   Arsenal deve remover o seletor redundante e mostrar famílias de equipamentos.
3. Confira probabilidades e garantia: Comum tem a garantia do lote; Avançado e
   Premium compartilham contador real. Arsenal tem seu contador B+. Teste um
   dormitório cheio em save isolado: x1 e x10 mostram vagas necessárias distintas.
4. Invoque e repita nos dois fluxos: ouro direto, gemas com confirmação exata;
   cancele, abra detalhes e retorne ao resultado. Teste teclado/mouse e toque
   simulado, idioma EN/pseudo e fonte 150%. Nada pode gastar só ao consultar.
5. Com folga de RAM/disco, execute `Tools/ValidateSummonPolish.ps1 -FullSuite
   -CaptureUI -BuildWindows`. Confira logs/PNGs em Docs/0.94.0, especialmente
   o aviso da ilustração em 21:9 após a correção. Só aprove após inspeção real.

Windows não certifica Android/iOS; ambos [não validado em dispositivo].
O runner foi interrompido por memória nesta entrega; não existe build v0.94.0
validado. Compilação gerenciada não substitui testes nativos/build.
