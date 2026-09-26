# v0.50.0 — P22: sistema visual, primeira entrega

Esta versão é uma **fatia parcial do pedido**, não uma aprovação de acabamento
para publicação. Estados abaixo distinguem implementação de validação.

## Sistema de design

- [parcial] Tema `AnimeUiThemeP22` em ScriptableObject: cores por contexto,
  raridade, vida/mana/energia, espaçamento e alvo mínimo configurável de 48.
  Tipografia, biblioteca de ícones e molduras artísticas ainda não estão completas.
- [parcial] Oito prefabs editáveis de botão, painel, carta, barra, modal, aba,
  lista e bloco vital. Botões da arena e blocos vitais usam os prefabs; os outros
  são bases para migração, não telas prontas.
- [parcial] Listas vitais usam VerticalLayoutGroup; foco móvel usa
  HorizontalLayoutGroup, ContentSizeFitter e ScrollRect. Muitas telas legadas
  ainda usam coordenadas normalizadas manuais.
- [validado] CanvasScaler da cena principal e configuração runtime adotam
  Scale With Screen Size / 1920×1080, match 0,5.
- [parcial] Polling de polimento a cada 0,65 s removido. Observadores marcam a
  hierarquia como suja; mudanças são coalescidas no callback do Canvas.
  Ainda existe uma varredura completa quando a hierarquia muda. Não é um sistema
  incremental de tema totalmente concluído.
- [parcial] Preenchimento sólido dos botões/painéis e bordas reais substituem
  os sprites sliced cujo preenchimento desaparecia nas capturas URP.
- [parcial] Estados de pressionado, foco e desabilitado; hover visual só no PC.
  Acesso por teclado/gamepad a todas as telas e foco universal precisam revisão.

## HUD, informações e cartas

- [parcial] Lista PC com blocos compactos e barras de vida, mana e energia,
  rolagem e indicador de foco/morte/sangramento.
- [parcial] Cartas de foco móvel com barras, largura mínima de layout e rolagem
  horizontal. Layout móvel simulado; tamanho físico em dp/pt não certificado.
- [parcial] Briefing central compacto mostra tipo, objetivo, opcional e fracasso;
  “Ver mais” expande informações conhecidas e registro de replay.
- [parcial] Controles móveis reduzidos e enquadrados, sem retirar ações existentes.
- [pendente] Biblioteca de ícones originais completa, transições e log refinado.
- [pendente] Cartas de inventário/invocação com layout final de baralho,
  emblemas definitivos e retrato pintado/halftone. O comportamento de retrato
  fixo existente não foi alterado nesta entrega.

## Cenários

- [parcial] Duas texturas originais geradas para floresta/solo e pântano,
  integradas em Resources. Proveniência em `ART_PROVENANCE.md`.
- [parcial] Shader URP do chão com mistura estocástica de quatro amostras e
  variação macro. Não é um sistema completo de splat/triplanar nem prova de
  ausência de repetição em qualquer escala/bioma.
- [parcial] Malhas compartilhadas próprias para tronco, copa, rocha, coluna,
  casa e tufo de vegetação; as peças correspondentes deixam de desenhar a malha
  da primitiva Unity. Colliders/navegação e dados determinísticos são preservados.
- [pendente] Kit final completo para os seis grupos de biomas, pontes, interiores,
  muros e decals. Ainda há primitivas visíveis em plataformas, cristais, objetivos,
  montarias e outras peças; não chamar este cenário de arte final.
- [parcial] Composição da RenderTexture do mundo recebe grade por horário e
  chuva, sem tingir o HUD. Dia/noite/chuva capturados para revisão.
- [pendente] Skybox, luz, sombras e neblina finais por bioma/clima/hora.
  O grade de cor não substitui essa integração de iluminação.
- [pendente] Novo kit artístico do Nexus em pedra clara/jardins/luz mágica e
  progressão visual autoral até nível 10. O kit existente não foi substituído.
  Pedido ao proprietário de gráficos em `../Requests/P22-Environment-Nexus-Cards.md`.
- [validado] Nenhum pacote ou asset de terceiros adicionado. Caminhos de arte
  protegidos pelas diretrizes não foram editados.

## Segurança, testes e desempenho

- [validado] Branch `feat/visual-system-p22`; checkpoint recuperável
  `checkpoint/p22-before-visual`, commit `e25feab`.
- [validado] Formato de save permanece v41; nenhum save real foi alterado.
  Runners usam sessão efêmera `-infiniteGachaValidation`.
- [validado] Golden master P02: cinco fixtures de andares/replays idênticos,
  log `Logs/v0500-V0454GoldenMasterChecks-RunBatch.log`.
- [validado] Suíte completa: 39/39 invocações passaram após correção/repetição
  do teste GPU de chão, sem relaxar a tolerância periódica. Checks visuais novos:
  29. Passagem final: 6/6, build Windows com 0 erros/0 avisos.
  Evidências em `TESTES.md`, `suite-results.json` e `final-pass.json`.
- [parcial] Runner captura sete telas em dez dimensões: Nexus, cartas,
  síntese, briefing e combate diurno/noturno/chuva. Capturas móveis são TouchSim
  no Unity Windows; **não são capturas de aparelhos ou Device Simulator**.
- [parcial] Auditoria de texto e pares críticos de controles no runner. Não
  cobre toda interseção de textos/modelos nem todas as opções de fonte/idioma.
  “Zero truncamento/sobreposição no jogo inteiro” ainda não está certificado.
- [validado] Benchmark rápido do executável e comparação com v0.49.0 registrados
  em `PERF.md` e `../Perf/Release-p22-v0500/`. Cinco cenários, sem certificação.
- [pendente] Meta de FPS e redução de draw calls/SetPass. Nexus com 48 heróis:
  mediana 155,49 ms nesta rodada (+16,8% contra a linha de base). Combate normal:
  87,95 ms; draw calls +0,20% e SetPass +1,24%, sem a redução solicitada.
  Uma rodada curta não isola causas. As quatro amostras do chão acrescentam
  custo GPU não medido isoladamente. Não anunciar 60 FPS nem zero alocação.
- [pendente] Android em aparelho/emulador e safe area/notch real.
- [pendente] iPhone/iPad: **[não validado em dispositivo]**; não há Mac,
  conta Apple Developer ou aparelho disponíveis.

## Como testar em cinco passos

1. Abra `GachaDemo`, entre no Nexus e selecione/mova uma construção. Verifique
   que sair e voltar dos menus mantém câmera, residentes e estado da campanha.
2. Abra Heróis e Síntese. Compare legibilidade e preenchimento dos botões com
   as capturas; não confirme síntese se estiver usando um save importante.
3. Entre em um andar conhecido. Leia o briefing compacto, use “Ver mais” e
   confira que entrar continua a missão existente, sem novas regras.
4. No combate, confira barras vitais, rolagem, foco, câmera e comandos. No teste
   `-v048TouchTest`, role as cartas de foco e toque nos controles correspondentes.
5. Reproduza `Tools/ValidateVisualSlice.ps1 -Version 0.50.0` e examine
   `Docs/0.50.0/Captures/` / `suite-results.json`. Para benchmark, use o runner
   documentado em `TESTES.md`; ensaio de PC não certifica aparelho móvel.
