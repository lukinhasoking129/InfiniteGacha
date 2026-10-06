# Como testar em cinco passos

Primeiro libere memória por conta própria: commit ≤80%, RAM livre ≥4 GiB.
Não aumente guardas nem encerre apps por automação. Use save de QA separado.

1. Reabra o Play Mode após importar/recompilar. Vá a **Itens**: Equipamentos
   mostra grade/lista e Materiais tem estoque separado; bolsas/poções continuam
   consultáveis. Faça a pesquisa com e sem acentos.
2. Abra **Filtros**. Escolha categoria, Espada/Arco/Adaga e rank diretamente;
   combine com Equipados/herói/equipe. Remova chips e limpe filtros. Confira
   que katana e espada curta compartilham Espada, mas permanecem itens distintos.
3. Selecione um item: consulte proprietário, slot e condição. Compare com um
   herói de equipe, confira ganhos/perdas e alcance; cancele e confirme depois.
   A mudança não pode ocorrer antes da confirmação. Tente um item retido: só o
   Salão construído pode recuperá-lo, sem contornar perda por aniquilação.
4. Na aba Materiais, abra madeira/couro e pedras. Confira estoque e falta da
   receita. A consulta/atalho não consome nada. Salve uma visualização em cada
   aba; reabra e confira filtros/seleção/scroll. Teste detalhes acima da origem.
5. Execute o runner com memória segura:
   `powershell -NoProfile -ExecutionPolicy Bypass -File Tools/ValidateItemInventoryRemake.ps1 -FullSuite -CaptureUI -BuildWindows`.
   Verifique resultados e capturas em Docs/0.92.0 antes de aprovar. Os gráficos
   gerados no Windows são proporções simuladas, não certificação Android/iOS.

## Comandos separados

- Check estático: `Tools/CheckItemInventoryRemake.ps1`.
- Código puro real: `Tools/TestItemCollectionSources.ps1` (não substitui Unity).
- C# completo: `Tools/CompileHeroRosterManaged.ps1 -Version 0.92.0`.
- Domínio: `V092DomainChecks.RunBatch`.
- UI/reciclagem: `V092PlayModeChecks.RunHeadlessBatch`.
- Capturas com idiomas/proporções: `V092PlayModeChecks.RunBatch`.

Use o InvokeGuardedUnityCheck com `-Project` apontando explicitamente para este
projeto e `-infiniteGachaValidation` (injetado pelo runner). Não reexecute uma
carga parada por segurança enquanto a condição do host não mudar.
