# v0.93.0 — REMAKE 03 / Invocação de Heróis e Equipamentos

Data: 07/10/2026. Candidato integrado; não é aprovação artística definitiva.
Branch `feat/summon-remake-v0930`; checkpoint anterior
`checkpoint-before-summon-remake-v0930` → `13b3b65`.

## Mudanças

- Hub compartilhado com modalidade, seleção direta de altar, cena central,
  informação essencial e ações junto da quantidade/moeda/custo real.
- Comum e Arsenal 1/10, Avançado/Premium 1, conforme as regras existentes.
  Último altar heroico é preservado ao visitar Equipamentos; nenhum sorteio
  automático ao carregar preferências.
- Probabilidades reais, garantia separada do custo, chance base/próxima
  garantida e nível do portal. Diário real de heróis com filtro por altar/todos.
  Equipamentos declaram a ausência de diário, sem inventar histórico.
- Refinadas as duas cerimônias existentes, compartilhando frame/layout.
  Portal, revelação, ritmo por raridade, pular animação/todas e resultado
  persistente com grade/lista responsivas, detalhes e melhor resultado.
- Detalhes de equipamento têm alvo mínimo de toque também no resumo pequeno;
  rank/nome/ilustração não disputam o espaço da ação. Melhor resultado aparece
  somente em lotes, sem botão redundante na invocação individual.
- Retrato persistente e medalhão de classe; um único verso 3D sob demanda
  no resumo heroico. Atlas original de itens reutilizado por família.
- Repetir mantém modalidade/altar/quantidade: ouro direto, gemas com
  confirmação de valor exato e revalidação de saldo/capacidade/tutorial.
  A confirmação é consumida uma vez para impedir gasto duplicado.
- Preferências de ritmo, resumo, tamanho, ordem visual e informações
  secundárias, com restauração padrão. Somente índices visuais são ordenados.
- Tema/localização aplicados localmente, sem varredura periódica dessas telas
  ou escala/pseudo duplicados. Cinquenta chaves PT-BR/EN; revisão humana pendente.
- Save externo 46 mantido, preferências aditivas. Não altera taxas, custos,
  garantias, geração, economia, relações, RNG ou resultados de replay.

## Arquivos

Inventário completo de criados/modificados e evidências: `Docs/0.93.0/FILES.md`.
Runtime concentrado em `SummonHubView` e partial, projeção/preferências,
`SummonResultLayout`, cerimônias/cards e integração existente. Nenhum pacote,
asset de terceiro ou alteração dos caminhos de propriedade do agente de arte.

## Testes e evidências

- Compilação inicial e 505 verificações originais executadas antes da alteração.
- V093 domínio: 5.719 verificações, incluindo dados oficiais, apresentação
  imutável, save 46 em disco, reinício, garantia e recursos preservados.
- PlayMode cobre seleção, repetição em ambos os fluxos, cancelamento,
  confirmação duplicada, mudança de saldo/capacidade, detalhes/scroll,
  preferências, submissão de teclado e eventos de ponteiro/toque simulados.
  V093 headless: 149; gráfico: 10.639; V065 gráfico: 1.685 verificações.
- Cento e cinquenta e quatro imagens novas de seis proporções; seleção/opções
  PT-BR/EN/pseudo, fonte 150%, duas raridades heroicas e dois ranks de itens.
- Golden P02 permanece idêntico: cinco andares/replays, dez entradas e
  188 golpes observados; baseline histórico não regravado.
- Regressão histórica **headless**, gráficos V065/V093 e build Windows:
  consultar `regression-final.json`, `ui-result.txt` e `build-result.txt`.
  Cem métodos previstos/aprovados; rebuild final com zero erros/avisos,
  319.985.951 bytes segundo BuildReport, depois da correção de alvo de toque.
  A matriz gráfica histórica inteira do VisualSlice não foi repetida.
- Câmeras/RenderTextures sem crescimento final após quarenta cerimônias.
  CSV de chamadas do Editor não é medição de FPS, GPU ou GC por quadro.
- Saves pessoais/backup/DOCX/golden protegidos por comparação SHA-256.
  Não se removeu o build antigo: operação autorizada foi bloqueada pela ferramenta.
  Host: pico de 75% comprometido, reserva mínima de 4.954 MiB e máximo Unity
  de 3.426 MiB nos jobs, sem elevar guardas ou encerrar aplicativos do dono.

## Limitações e riscos

- Aceite visual do dono pendente. Capturas reais não substituem revisão humana
  do ritmo, áudio ou qualidade artística.
- Não há histórico persistente de gacha de equipamento; mantida a lacuna,
  pois a tarefa não autoriza inventar um registro retroativo.
- Ilustrações representam famílias, não cada variante/rank/desgaste exato.
  Fichas completas/álbum legados conservam parte da apresentação anterior.
- Baseline gráfica inicial não contém seleção de heróis. Antes/depois
  equivalente disponível para seleção de equipamentos e cerimônias.
- Falha transitória no teste histórico de filtro Draconid não reproduzida
  na execução diagnóstica; mantida evidência e assert rigoroso, sem atribuir
  causa não comprovada nem modificar gameplay para acomodar o teste.
- Sem certificação no hardware mínimo, player FPS, baseline controlado de
  desempenho, GC por operação ou sessão de uma hora nesta tarefa.
- Android/iOS **[não validado em dispositivo]**. Não há aparelho Android,
  Mac ou conta Apple Developer; proporções móveis renderizadas no Windows.
  Interrupção real pelo sistema operacional durante cerimônia não testada.
- Traduções EN geradas aguardam revisão humana. Capturas PT/EN/pseudo cobrem
  seleção/probabilidades/preferências; cerimônias/fichas capturadas em PT-BR.

Revisão antes/depois: `Docs/0.93.0/REVIEW.html`. Checklist granular:
`Docs/0.93.0/CHECKLIST.md`. Cinco passos: `Docs/0.93.0/TESTAR.md`.
