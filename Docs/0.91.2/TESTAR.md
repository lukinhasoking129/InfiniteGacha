# Como verificar em cinco passos

1. Pare o Play Mode, aguarde a recompilação da Unity e só então entre de novo.
   Não apague/reset o save. A sessão antiga pode guardar cartas sem renderer.
2. Abra Heróis e role a coleção até reciclar cartas; confirme que não aparece
   MissingComponentException para PooledHero, moldura ou medalhão na Console.
3. Alterne Cartas/Lista, tamanho, filtros e equipes; selecione cartas e abra/
   feche a ficha. Confira clipping, seleção e medalhões, sem objetos duplicados.
4. Com reserva de memória, rode o teste isolado sem GPU:
   `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/InvokeGuardedUnityCheck.ps1 -Project "C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/InfiniteGacha" -Version 0.91.2 -Method V0912PlayModeChecks.RunHeadlessBatch -NoGraphics -TimeoutSeconds 180`.
   Ele cobre criação, recorte e 200 ciclos de duas cartas reais; não a UI inteira.
5. Só depois, e com guardas respeitados, execute o runner completo da coleção
   e build Windows. A captura deve vir de Unity real, não mockup. Este hotfix
   não entregou nem certificou um executável novo ou aparelho móvel.
