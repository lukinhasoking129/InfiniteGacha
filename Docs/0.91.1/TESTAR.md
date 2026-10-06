# Testar em cinco passos

1. Abra GachaDemo na Unity 2022.3.62f3, usando cópia de QA do save; vá a Heróis.
   Compare coleção e resumo com o print anterior; primeira fileira deve ter
   nome/estrelas/nível/rodapé visíveis sem depender de abrir cada ficha.
2. Experimente Todos/Em equipe/Sem equipe/Favoritos, busca sem acentos e filtros
   combinados. Remova etiquetas. Equipes com nome próprio devem aparecer nas
   seções; nomes padrão não devem ser duplicados.
3. Selecione uma carta, veja resumo, 3D e ficha completa. Volte à coleção: seleção,
   busca e scroll permanecem. Abra “Gerenciar herói e equipe” e teste função,
   liderança/sugestão e favorito com as proteções existentes.
4. Recolha o resumo, escolha cartas/lista/tamanho/grupo, salve uma visualização,
   reinicie e restaure-a. Trocar equipamento não recaptura fotografia fixa.
   Teste fonte 150%, EN/pseudo e proporções pequenas/21:9/toque simulado.
5. Com memória comprometida abaixo de 80% e sem outra sessão Unity/Blender,
   execute `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/ValidateHeroRosterPolish.ps1 -FullSuite -CaptureUI -BuildWindows`.
   Capturas móveis no Windows NÃO certificam aparelho Android/iOS. Se o guard
   interromper, manter parcial e não elevar limites nem encerrar seus programas.
