# Testar em cinco passos

1. Abra Itens → Equipamentos: confirme a grade compacta, seleção visível e nome
   completo no resumo ao selecionar um nome longo.
2. Abra o seletor Todos/Disponíveis/Equipados/Retidos e combine filtros de família
   e rank. Limpe filtros; altere grade/lista/tamanho em Visualização.
3. Selecione um item equipado: confira proprietário/equipe/slot, detalhes,
   comparação antes/depois e cancelamento sem mudar equipamento.
4. Abra Materiais: confira estoque, filtro e receitas/usos. Abra detalhes e volte;
   seleção e posição devem permanecer. Itens retidos não podem ser equipados.
5. Salve uma visualização nomeada, reinicie e confira as preferências de cada
   aba. Teste fonte 150% e troca de idioma nas Configurações; volte aos itens.

QA isolado: `Tools/ValidateItemInventoryPolish.ps1 -FullSuite -CaptureUI -BuildWindows`,
sem Unity/Blender abertos. `Tools/SummarizeItemInventoryPolish.ps1` consolida
resultados, sem apagar tentativas anteriores. O guarda interrompe por memória/
disco sem relaxar limites. Capturas móveis no Windows não certificam Android/iOS.
