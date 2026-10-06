# v0.92.0 — REMAKE 02 (candidato, validação parcial)

## Validado nesta sessão

- [validado] Checkpoint e branch própria; alterações preexistentes do dono preservadas.
- [validado] JSON PT-BR/EN, argumentos nomeados, metadados/GUIDs e invariantes
  de fonte: **1.423 checks estáticos**. Isso NÃO prova compilação ou runtime.
- [validado] Arquivos novos menores que 60 KB; nenhum caminho protegido de arte
  alterado; nenhuma dependência/pacote adicionado.
- [validado] Save pessoal, backup e golden histórico mantiveram SHA-256; formato
  externo continua 46. Nenhuma execução com o save pessoal.

## Implementado, mas execução/aceite ainda parcial

- [parcial] Equipamentos/Materiais integrados no fluxo normal de Itens.
- [parcial] Grade/lista com ícones originais por família/tipo, rank real,
  melhoria, localização e avisos; nenhuma câmera/RenderTexture por célula.
- [parcial] Busca sem acentos/case, filtros diretos combináveis, ordenação
  oficial de ranks e desempate por ID; limpar filtros/estados vazios.
- [parcial] Projeção de livres/equipados/retidos, herói/equipe/slot/vínculo;
  escrow só recuperável pelo Salão. Itens perdidos não viram estoque livre.
- [parcial] Bolsas/consumíveis presentes; preparação continua no fluxo existente.
- [parcial] Pilhas de poções mostram todos os portadores e doses disponíveis;
  filtros por herói/equipe consultam todos os portadores, sem duplicar a pilha.
- [parcial] Comparação read-only, deltas/alcance/condição/efeitos, slots,
  confirmação e revalidação; cancelamento sem troca.
- [parcial] Materiais completos pela projeção existente, descrições específicas,
  usos, receitas exatas de bolsas/pedras, origens já registradas; sem inventar
  obtenção desconhecida ou reservas de material.
- [parcial] Layout por anchors/LayoutGroups/safe area, drawer móvel, alvo mínimo
  de toque, navegação por botões/teclado/toque; falta provar layout renderizado.
- [parcial] Preferências por aba, visualizações nomeadas, seleção/scroll; nenhuma
  preferência lida por combate/Torre/replays.
- [parcial] CanvasRenderer explícito no gráfico de ícone; testes reais de
  criação/recorte/reciclagem preparados, não executados.
- [parcial] PT-BR/EN/pseudo pelo StringTable existente; 159 traduções EN geradas
  por IA registradas como revisão humana pendente. Descrições livres antigas
  ainda dependem da cobertura do serviço de localização existente.

## Pendente / não certificado

- [pendente] Compilação C# completa: bloqueada **antes de iniciar** por memória.
- [pendente] Testes de fonte executáveis, domínio, PlayMode, suíte histórica e
  hashes P02 antes/depois. O arquivo golden inalterado não substitui executá-lo.
- [pendente] Build Windows sem erros/avisos. Nenhum binário v0.92.0 entregue.
- [pendente] Capturas novas antes/depois, zero truncamento/sobreposição e aceite
  visual. Não houve captura inventada nem mockup tratado como resultado real.
- [pendente] Benchmarks reais de abertura, scroll, filtro, abas, memória/GC/
  elementos ativos e desempenho do executável; não há métricas de FPS novas.
- [pendente] Android/iOS: **[não validado em dispositivo]**. Windows com
  proporção de aparelho não certifica aparelho, safe area física ou iOS.
- [pendente] Arte individual por variante, previews 3D de itens e roteamento
  direto de toda receita à instalação selecionada (alguns atalhos vão à base).

Não considerar o remake finalizado ou visualmente aprovado com este checklist.
