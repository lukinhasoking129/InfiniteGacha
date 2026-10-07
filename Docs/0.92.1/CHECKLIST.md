# v0.92.1 — inventário de equipamentos e materiais

Candidato integrado. Evidência final em `regression-final.json`, `build-result.txt`
e `REVIEW.html`. Aceite artístico pelo dono ainda pendente.

## Apresentação e consulta

- [validado] Grade compacta: nome longo não aumenta todas as células. Nome
  abreviado explicitamente na célula; identidade inteira no resumo/detalhes.
- [validado] Seleção única destacada, placas discretas e rank textual. Removidas
  molduras globais repetidas; duas faixas permanentes, disponibilidade direta,
  etiquetas condicionais e navegação por scroll/ações de rodapé.
- [validado] Resumo mais estreito, proprietário/equipe/slot sem nome duplicado,
  atributos relevantes, condição e efeitos separados; ações principais fixas.
- [validado] Filtros por família, busca, material/usos, grade/lista/visualização,
  seleção e scroll; comparação cancelada sem equipar, RNG ou cobrança indevidos.
- [validado] Retidos não viram disponíveis; manutenção/melhoria preservam gates.
  Teste histórico de popups verifica raycast/camada com os novos acessos reais.
- [validado] Fonte do inventário não é multiplicada pelo adaptador global;
  setas não são pseudo-localizadas. Teste usa a API real de Configurações.
- [parcial] 46 ilustrações originais pintadas, geradas por imagem, em dois atlas
  compartilhados. Melhor distinção visual de couro, metal, tecido e materiais;
  são ilustrações de família, não de todas as 57 variantes/estados reais.
- [pendente] Preview 3D exato e arte individual; pedido em
  `../Requests/items-polish-art-v0921.md`. Popup completo legado mantém seu
  visual anterior; a nova consulta lateral não equivale a redesenhar esse popup.

## Preservação e testes

- [validado] Branch `feat/items-polish-v0921`, checkpoint anterior d90ae11.
  Sem pacotes novos ou edição dos caminhos protegidos de gráficos.
- [validado] Save pessoal, backup, DOCX e baseline golden SHA-256 inalterados;
  formato externo 46 mantido, sem reset de preferências antigas.
- [validado] Golden P02: cinco andares/replays idênticos; dez entradas e 188
  golpes observados. Baseline não atualizado.
- [validado] 1.540 checks estáticos, 2.070 checks de fontes; compilação gerenciada
  runtime/Editor e compilação nativa. Original GachaDomain: 505 verificações.
- [validado] 97 métodos de validação com último resultado aprovado: suíte
  histórica headless, regressões recentes, fixtures gráficas do inventário e
  build. Tentativas falhadas anteriores preservadas e causas documentadas.
  Checks afetados/localização/golden/economia rerodados após ajustes finais.
- [validado] Domínio novo: 667; inventário existente: 108; fluxo novo headless:
  59 verificações. Fluxo gráfico também valida recorte, reciclagem,
  CanvasRenderer, inputs simulados e ausência de RT/modelo por célula.
- [validado] Economia V056 fresca: 57.551 checks; sem mudança de curvas nesta
  tarefa. Resultado em `../Economy/v0.92.1/result.json`.
- [validado] Build Windows: zero erros e zero avisos. Executável em
  `../../Builds/InfiniteGacha-v0.92.1-Windows/InfiniteGacha.exe`.

## Capturas, acessibilidade e desempenho

- [validado] 128 capturas novas e imagem anterior do dono: sete estados,
  PT-BR/EN/pseudo, 1366×768, 1920×1080, 2520×1080, 2340×1080, 2556×1179,
  2360×1640; mais fonte 150% em PC e proporção móvel/pseudo.
- [validado] Inspeção visual de grade, materiais, comparação, filtros,
  personalização, 21:9 e fonte 150%. Checks de altura textual, linhas principais
  sem sobreposição e botões com pelo menos 48 unidades lógicas na fixture.
- [parcial] Esses checks não certificam todos os contextos de UI, notch ou
  medidas físicas em dp/pt. Nome longo recebe reticências deliberadas; recorte
  de células fora da viewport é esperado e não perda do conteúdo selecionado.
- [parcial] UI medida no Editor com 10/50/200/500 itens. Até 40 células ativas
  na amostra; tempos e limites em `PERFORMANCE.md`. Não é benchmark do player.
- [pendente] Alocação por operação/GC por frame não mensurados: sonda mostrou
  contador Mono indisponível; CSV registra -1, não zero. Sem baseline controlado
  anterior, FPS/GPU/draw calls/soak ou certificação em hardware-alvo.
- [parcial] PT-BR/EN/pseudo funcionais; tradução EN gerada por IA aguardando
  revisão humana. Fonte TMP/portabilidade geral não redesenhadas nesta tarefa.
- [pendente] Android/iOS [não validado em dispositivo]. Capturas Windows não
  equivalem a teste em emulador/aparelho ou aprovação iOS por Mac/Xcode.
- [pendente] Aprovação visual do dono; não declarar o kit/catálogo artístico final.

Guardas mantidos: 80% comprometido, reserva 4 GiB, Unity 5 GiB privados,
dois workers. Nenhum programa do dono encerrado nem limite elevado.
Como testar: `TESTAR.md` (cinco passos).
