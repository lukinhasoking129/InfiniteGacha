# REMAKE 03 — checklist v0.93.0

Data: 07/10/2026. Candidato integrado; não é aceite visual definitivo.

## Segurança e diagnóstico

- [validado] Branch `feat/summon-remake-v0930`, checkpoint recuperável
  `checkpoint-before-summon-remake-v0930` → `13b3b65`.
- [validado] Compilação inicial + 505 verificações originais antes da intervenção.
- [validado] Leitura das duas cerimônias, fontes oficiais de custo/chances,
  fluxo de confirmação, tutorial, diário, álbum, ícones e camada de popup.
- [validado] Referências visuais reais inspecionadas; princípios/proveniência
  em `REFERENCIAS.md`. Nenhum asset de terceiro incorporado.
- [parcial] Baseline gráfica preservada em `Before/`: seleção de equipamentos,
  cerimônias e resultados. Faltou seleção inicial de heróis no runner anterior.
- [validado] Sem pacotes ou alterações nos caminhos protegidos de arte.
- [validado] Sem aumento do formato externo 46; preferências aditivas.
- [parcial] Remoção autorizada da build v0.89.0 bloqueada pela ferramenta;
  nada apagado. Limites originais de disco/RAM mantidos.

## Seleção

- [validado] Um hub com Heróis/Equipamentos, altar identificado, contexto,
  ação/quantidade/moeda/custo, saldo e motivo de indisponibilidade.
- [validado] Comum 1/10, Avançado/Premium 1, Arsenal 1/10: quantidades reais.
- [validado] Probabilidades extraídas das regras/catálogos, não rótulos fixos.
- [validado] Pity heroico, garantia x10 comum e pity de equipamento separados.
- [validado] Chance base e próxima garantida diferenciadas; portal considerado.
- [validado] Tutorial, missão ativa, capacidade e saldo revalidados sem bypass.
- [validado] Sem ofertas de moeda real ou criação de altar/desconto/garantia.
- [validado] Última modalidade/altar persistem sem autoinvocar; visitar o
  Arsenal não substitui o último altar heroico. Restauração sincroniza o modo.

## Cerimônias e resultado

- [validado] Refinadas as duas cerimônias existentes, compartilhando frame,
  layout e preferências. Nenhuma terceira cerimônia paralela.
- [validado] Portal/revelação por raridade, controles explícitos de animação
  e resumo, ritmo completo/rápido/direto ao resumo.
- [validado] Heróis pelo pipeline modular já existente; front fixo, verso 3D
  sob demanda; no máximo um verso ativo por resumo.
- [validado] Molduras bronze ★1–2, prata ★3–4, ouro ★5–6, diamante ★7 preservadas.
- [validado] Equipamentos mostram rank próprio, não estrelas de herói.
- [parcial] Atlas original por família: não representa forma/rank/desgaste exato
  de cada instância. Limitação indicada na própria interface.
- [validado] Resumo individual/múltiplo, grade/lista, melhor resultado, ordem
  visual estável opcional sem reordenar prêmios persistidos.
- [validado] Melhor resultado apenas no lote; sem controle redundante no
  individual. Ação de detalhe de item alcança 48 unidades nos três tamanhos.
- [validado] Aviso de vínculo somente com dois ou mais heróis do mesmo círculo.
- [validado] Detalhes abrem sobre o resumo e retornam preservando o scroll.
- [validado] Três repetições nos dois fluxos com mouse e toque simulado.
- [validado] Ouro direto; gemas confirmadas com valor exato; cancelar imutável.
- [validado] Clique duplo/confirmar duas vezes e saldo/capacidade alterados
  não cobram indevidamente.
- [validado] Pagamento/resultado persistidos pelas regras antes da apresentação.
- [parcial] JSON/disco/reinício isolado testados; não foi executado encerramento
  real por sistema operacional durante a cerimônia em aparelho móvel.
- [validado] Sem fundo magenta nas amostras iniciais/finais revisadas; não houve
  troca de cor mascarando shader. Não certifica todos os materiais do jogo.

## Transparência e personalização

- [validado] Diário real de heróis, filtro por altar/todos, retenção original 100;
  troca de idioma não repõe o filtro escolhido.
- [parcial] Equipamentos NÃO têm diário persistente; aviso + atalho para estoque,
  sem simular histórico a partir do inventário ou inventar timestamps.
- [validado] Preferências de ritmo, resumo, tamanho, ordem e informações
  secundárias; restauração padrão, sem RNG/autoinvocação ao carregar.
- [validado] Acessibilidade/áudio globais continuam superiores às preferências.
- [parcial] Detalhes completos/álbum legados conservam parte do visual anterior.

## Layout, localização e desempenho

- [validado] Tema local sem polimento periódico, fonte/pseudo sem aplicação dupla.
- [validado] Capturas Unity PT-BR/EN/pseudo em 1366×768, 1920×1080, 2520×1080,
  2340×1080, 2556×1179 e 2360×1640; seleção/probabilidades/preferências.
- [validado] Recorte/CanvasRenderer, raycast de popups, controles e layout
  automatizados nas amostras. Fonte 150% + pseudo coberta em seleção/opções.
- [validado] Submissão de teclado nos controles de modalidade/probabilidades;
  ações por ponteiro/toque simulado. Não é teste de teclado móvel real.
- [parcial] Mínimo de 48 unidades de layout testado; dp/pt físicos, safe area
  real/notch e comportamento de teclado móvel precisam de aparelho.
- [parcial] Reações de áudio/VFX pelos eventos existentes preservadas;
  inspeção auditiva humana ainda necessária.
- [parcial] Tempos de chamadas UI/objetos/memória no Editor medidos em CSV;
  sem baseline controlado para percentuais, player FPS ou GC por operação.
- [validado] 20 aberturas/fechamentos por cerimônia sem crescimento final de
  câmeras/RenderTextures; nenhum modelo 3D ativo por célula do resumo.
- [pendente] Certificação Windows no hardware mínimo e Android/iOS
  [não validado em dispositivo]. Não se confunde proporção com aparelho real.
- [pendente] Revisão humana EN (`Docs/Localization/REVIEW.csv`).

## Validação final

- [validado] Domínio novo: 5.719 verificações, incluindo save 46/disco/pity.
- [validado] PlayMode headless atual: 149 verificações.
- [validado] Golden P02: cinco andares/replays, 10 entradas e 188 golpes;
  hashes preservados, sem regravação do baseline.
- [validado] V093 gráfico final: 10.639 verificações e 154 imagens. Contagem
  inclui verificações de elementos repetidas por idioma/resolução, não 10.639
  mecânicas distintas. V065 gráfico: 1.685 verificações dos fluxos existentes.
- [validado] Matriz histórica headless executada, incluindo as 505 originais.
  Retomadas reaproveitaram sucessos da mesma sessão; goldens/checks novos/capturas
  foram refeitos após o ajuste final. Tentativas falhadas não foram apagadas.
- [validado] Economia fresca V056: 57.551 verificações, mesmas premissas
  anteriores; relatórios em `Docs/Economy/v0.93.0/`, sem mudar tabelas.
- [validado] Rebuild Windows final: zero erros/avisos, 319.985.951 bytes no
  BuildReport. `Builds/InfiniteGacha-v0.93.0-Windows/InfiniteGacha.exe`.
- [validado] Consolidação: 100 métodos previstos/100 com último resultado
  aprovado, nenhum faltante. Escopo exato e falhas anteriores registrados
  em `regression-final.json`; não é certificação de todos os gráficos históricos.
- [validado] SHA-256 final do save pessoal, backup, DOCX e golden iguais
  ao início (`preservation-final.csv`). Guardas não relaxados: pico de 75%
  de memória comprometida, mínimo 4.954 MiB disponíveis e Unity até 3.426 MiB.
- [parcial] Uma falha transitória histórica de filtro Draconid não se repetiu
  na execução diagnóstica. Causa não comprovada; assert/dump/evidência mantidos.
- [pendente] Matriz gráfica histórica inteira do VisualSlice não repetida;
  foram executados os gráficos relevantes V065/V093, além dos headless.
- [pendente] Aceite visual do dono — botões funcionando não bastam para aprovação.

Como testar: `TESTAR.md`. Revisão visual: `REVIEW.html`. Diagnóstico:
`DIAGNOSTICO.md`. Relatório de cada método: `regression-final.json`.
