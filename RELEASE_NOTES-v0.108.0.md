# v0.108.0 — peças modulares externas (regressão geral parcial)

## Implementação

- Socket Hair em Head e `hairPrefabs` esparso na definição; índice10 de exemplo,
  estilos0–9 embutidos preservados. Peça rígida reutiliza material/paleta e LOD
  do personagem; nenhuma submalha de cabelo fica duplicada.
- Attach alternativo Face/Top/Bottom/Boots: valida bind original, remapeia bones
  e rootBone para o Model existente, clona apenas skins, não um segundo rig.
  Falha de importação mantém a peça anterior. Armor lining/fallback preservados.
- Dois prefabs de camisa separada (masculino/feminino) e cabelo rígido técnico.
  Não é arte final nem remoção da necessidade de transferência manual de pesos.
- Cena isolada `Assets/Scenes/ModularAttachmentsV108.unity` para consulta visual;
  não adicionada à campanha/build scenes. Nenhum cadastro/gameplay novo.
- Sem alteração no formato46 de save, geração padrão de aparência ou RNG.
  Versionamento UI/bundleVersion0.108.0; build e runner registrados.

## Arquivos desta mudança

Exceção autorizada: `Assets/Scripts/Visuals/{ModularCharacterView,
ModularCharacterDefinition,CharacterVisualProfile}.cs`.
Helpers: `Assets/Scripts/{ModularSocketPiece,ModularSkinnedAttachments,
ModularAttachmentPalette,ModularAttachmentsDemo,ModularAttachmentsReviewRunner}.cs`.
Fixture: `Assets/Editor/V108AttachmentFixtures*.cs`; verificações
`V108HairDomainChecks`, `V108HairPlayModeChecks`, `V108AttachmentsDomainChecks`,
`V108AttachmentsPlayModeChecks` e `V108DemoSceneChecks`.
Nativos gerados por APIs: `Assets/Resources/ModularAttachmentsV108/*`, definição
`ManhwaSlice.asset`, cena `ModularAttachmentsV108.unity` e metas.
Integração: `GachaUI.cs`, `InfiniteGachaBuild.cs`,
`Tools/ValidateTeamPreparationRemake.ps1`; evidência:
`Tools/RecordModularAttachmentsPreservationV108.ps1` e
`Tools/RecordModularAttachmentsArtifactsV108.ps1`,
`Tools/ValidateModularAttachmentsFinalV108.ps1` e `Tools/EncodeModularAttachmentsReview.py`.
Documentos: README, checklist, Decisions, Licenses, pedido de exceção e
`Docs/Art/ModularAttachments-v108.md`, `Docs/0.108.0/*`.
Alterações antigas/deleções feitas pelo dono no checkout não pertencem a esta etapa.

## Validação já executada

- Hair domínio59/PlayMode867 PASS finais;15clips, revisão frontal/lateral.
- Attach domínio344/PlayMode887 PASS, ambos gêneros, três corpos no domínio,
  15 clips, transições, LOD compartilhado e 20 ciclos diferidos sem crescimento.
- Compilação gerenciada e Editor nas execuções específicas passaram.
- Demo nativa12PASS, Start/Update e alternância equivalente ao Inspector.
- Vídeos finais de21s cada e capturas Unity reais,960×720. São amostras de poses,
  não métricas de FPS/latência nem gravação da entrada do jogador.
- Primeira tentativa negativa do domínio preservada: o teste esperava a
  mensagem de osso ausente, mas recebeu rootBone incompatível. Implementação
  já rejeitava; corrigida a expectativa do teste, sem afrouxar o contrato.

## Limitações / pendências atuais

Refinamento de paleta: Rust0 para corpo/cabelo externos, sem apagar ferrugem
da arma; teste dedicado PASS no domínio344. Capturas preliminares627/887 e
domínio296 preservados; são anteriores ao refinamento/revisão de capturas.

Suíte157/157 executada, mais subset final demo/economia/build: consolidação
158métodos,143PASS/15FAIL. Onze mensagens iguais à0.107, uma igual à0.106,
uma igual ao resultado headless de ambiente0.107. Duas sem baseline equivalente
(tutorial toque e ambiente gráfico); não classificadas como aprovação/históricas.
Golden/replay PASS, economia57.551PASS com hash determinístico preservado;
save46 sem mudança de formato. Não há aprovação integral da regressão.
Build finalWindows:0erros/0avisos,413.554.999bytes,2m52,637s; smoke isoladoPASS.
Primeiro build barrado por assinatura da economia anterior à correção de paleta:
preservado em BuildAttempts/RejectedGate e pasta Builds renomeada, sem exclusão.
Fonte/gate revalidados, nenhum gate desativado.906arquivos e dois saves comparados:
902inalterados e4mudanças autorizadas,0diferenças inesperadas. Nova comparação
PostPlayer confirmou preservação. Não certificados em aparelhos Android/iOS.
O attach não corrige pesos/UV/rest pose de arte externa nem remodela anatomia.
Face/bottom/boots possuem caminho genérico, mas a peça ponta a ponta testada
é Top; arte real nesses outros slots ainda exige validação própria.
Raças e montarias não são certificadas pelo teste humano. Roupas antigas
apresentam interseções em poses; o novo top mantém a deformação oficial, não
promete resolver defeitos artísticos preexistentes.

Cinco passos de teste: `Docs/0.108.0/TESTAR.md`.
