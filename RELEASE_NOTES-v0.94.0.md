# v0.94.0 — refinamento visual da Invocação

07/10/2026. Branch `feat/summon-polish-v0940`; segurança:
`checkpoint-before-summon-polish-v0940` → 5b804a3d8101d76abe256c963612bf132c87e459.
Entrega candidata, com validação parcial aprovada pelo dono. Não declarar final.

## Mudanças integradas

- Três pinturas originais representativas dos altares heroicos. Sem silhueta
  genérica/círculos gigantes; recorte do atlas por modalidade/aspecto, textura
  compartilhada sem modelos/RenderTextures na seleção. Arte não promete heróis.
- Seletor horizontal compacto, identidades bronze/prata/amethyst e Arsenal
  sem seletor/coluna redundante. Quatro ilustrações existentes de famílias
  no modo equipamento, declaradas como não sendo variantes exatas.
- Hierarquia entre título, frase curta, resultados possíveis e garantia.
  "Sobre este altar" guarda explicações completas e acesso às probabilidades.
- Barra normalizada ao contador oficial, garantias de lote distintas do pity.
  Comum sem barra fictícia. Custos/moeda em CTA de duas linhas e símbolo;
  botão bloqueado conserva forma e legibilidade. Single-only tem CTA destacado.
- Situação de capacidade/saldo por ação: x1 e x10 mostram necessidade correta;
  atalhos de dormitórios/inventário preservados. Nenhum gate novo na regra.
- Aviso representativo sempre presente; altura medida no rodapé em vez de
  percentagem do banner, após falha real em ultrawide. **Ainda não capturado
  novamente após a correção** por interrupção de memória.
- 31 chaves novas PT-BR/EN + pseudo; EN marcado revisão humana pendente.
- Margem horizontal configurável no medidor de botão, padrão antigo preservado.
  Preview/detalhes/cerimônias, confirmação de gemas/repetição de ouro existentes
  continuam pelos proprietários atuais. Nada em caminhos protegidos alterado.

## Preservação

Sem mudança de formato (46), economia, taxas, garantias, geração, equipamentos,
RNG ou replays. Nenhum save pessoal apagado/resetado/escrito pelos fixtures.
Saves/backup finais e DOCX/golden registrados em preservation-final.csv; datas
de save pessoal anteriores ao início da tarefa. Sem pacotes/dependências novos.

## Validação real

- Compilação inicial gerenciada: aprovada.
- Golden **antes** da edição: 5 andares/replays, 10 entradas, 188 golpes, aprovado.
- V094DomainChecks: 918 checks aprovados (atlas, recorte, importador ASTC,
  localização, ausência de mutação), na revisão pré-último ajuste.
- V094PlayModeChecks headless, reaproveitando fluxos V093: 149 checks aprovados
  com mouse/toque simulados, repetição 3×, cancelamento/gasto, contexto de
  detalhes, preferências e ciclos de cerimônia; na revisão pré-último ajuste.
- Primeiro gráfico falhou: aviso do atlas cortado em 21:9, após duas capturas
  intermediárias. Falha mantida no relatório, não contada como aprovação.
- Tentativa diagnóstica: interrompida por guard a 81% (limite 80%). Nenhum app
  do dono encerrado. Dono escolheu validação parcial; não repetir essa carga.
- Correção final compilada: runtime + Editor, logs/stderr vazios, zero diagnósticos
  (ManagedCompile/20261007-133008). Isso NÃO é build nem teste nativo final.
- Pós-correção gráfico/golden, matriz completa, 97 métodos ainda não executados
  e build Windows pendentes. Ver regression-partial.json, não usar v0.93 como
  aprovação desta versão. Android/iOS [não validado em dispositivo].

## Arquivos criados/modificados

Código:

- Assets/Scripts/SummonHubView.cs, .Dialogs.cs; novo .Layout.cs.
- Assets/Scripts/SummonHubStatus.cs, SummonBannerArt.cs, SummonSurfaceGraphic.cs.
- Assets/Scripts/RosterButtonLabelSizer.cs, GachaUI.cs.
- Assets/Editor/V094DomainChecks.cs, V094PlayModeChecks.cs (+ metas).
- Assets/Editor/V093DomainChecks.cs, V093PlayModeChecks.cs, .Captures.cs:
  redirecionamento opt-in de evidência, sem sobrescrever capturas v0.93.

Dados/arte/configuração:

- Assets/Resources/Localization/SummonRemake/pt-BR.json, en.json.
- Assets/Resources/UI/Summon94/HeroAltarIllustrations.png (+ folder/asset metas).
- ProjectSettings/ProjectSettings.asset: bundleVersion somente.

Ferramentas/documentação:

- Tools/ValidateSummonPolish.ps1, SummarizeSummonPolish.ps1.
- README.md, Docs/Decisions.md, Licenses.md, Localization/REVIEW.csv,
  Visual-v044/CHECKLIST.md, esta release e Docs/0.94.0/** (fontes de arte,
  referência, checklist, passos, revisão, logs e capturas intermediárias).
- Manifesto detalhado em Docs/0.94.0/FILES.txt. Alterações preexistentes,
  incluindo InputManager e renderer High, não pertencem a esta entrega.

## Limitações/riscos

Layout após correção precisa de captura/inspeção em todas as proporções e
fontes, inclusive área ilustrada e ações. Não há prova de zero truncamentos
finais. Desempenho no executável/FPS/GPU/GC não medido; uma chamada de abertura
no Editor não é frame time nem baseline controlado. Histórico persistente de
equipamentos continua ausente por regra do escopo. EN precisa de revisão.
Arte original gerada com IA, origem/prompts registrados; aceite artístico é do
dono. Não produzidos novos modelos protegidos ou alteração de animação.

Como testar: Docs/0.94.0/TESTAR.md (cinco passos). Só retomar cargas nativas
quando houver RAM/disco suficiente; nunca elevar o limite de segurança.
