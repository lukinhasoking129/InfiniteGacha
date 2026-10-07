# Cinco passos — v0.95.0

Não use heróis do save pessoal para experimentar uma ação irreversível.
Faça a inspeção em campanha isolada de QA, iniciando o Editor com
`-infiniteGachaValidation` (sem gravação da campanha pessoal). O runner prepara
os fixtures/construção e isola também o teste de disco.

1. Com a memória segura, execute `Tools/ValidateSynthesisRemake.ps1 -CaptureUI`.
   Ele roda fontes, compilação gerenciada e testes específicos/golden em stores
   isolados. Se o guarda interromper, pare: isso não é sucesso nem permite retry
   nas mesmas condições. Para toda a regressão/build, use também `-FullSuite -BuildWindows`.
2. Na campanha de QA com Câmara, abra Síntese. Confira slots “permanece” e
   “será consumido”, ausência de material automático, busca “ARIA” encontrando
   “Ária”, filtros diretos e motivos de favorito/equipe ativa.
3. Escolha receptor/material, confira garantidos × possibilidades × consequências.
   Abra/feche a ficha e cancele a revisão: nenhuma síntese pode acontecer.
   A confirmação deve abrir com foco no cancelamento e mostrar os dois nomes.
4. Confirme somente no fixture. Confira perdas/ganhos efetivos, habilidades finais,
   EXP/nível e estado mental; pule a animação. Reabra o resultado pendente,
   depois use Nova síntese: receptor conservado, material obrigatoriamente vazio.
5. Alterne grade/lista, tamanho e resultado compacto/detalhado; PT/EN/pseudo.
   Consulte as capturas geradas em `Docs/0.95.0/Captures` e relatórios do runner.
   Confira retorno da ficha, scroll, confirmação visível e alvos por toque.

Neste momento esses passos nativos e imagens **ainda não foram executados**.
Capturas em proporção móvel no Windows não certificam Android/iOS.
