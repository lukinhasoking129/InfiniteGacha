# v0.119.0 — refinamento GAME-FEEL01–03

21/10/2026. Branch feat/gamefeel-123-refinement. Aceite **[parcial]**.
Formato46 preservado; sem mudança de regras, economia, IA, dano, tempos ou RNG.

## Implementado

- Contatos estimados por volume exibido e direção conhecida, sem colisão inventada.
  Câmera só considera fatos visíveis; crítico comum não para o relógio coletivo.
  Final oficial de chefe visível mantém parada excepcional limitada.
- Release no primeiro sample pós-IK, expiração100ms em vez de espera1,2s por fase
  inferida. Ações consecutivas iguais independentes, backoff de binds inválidos.
  Trilhas usam deslocamento relativo observado, sem trocar malha/escala/roll.
- Ticket/emissor/papel de áudio evitam cooldown compartilhado entre contatos
  diferentes. Descarga no emissor separada de contato no receptor; material proxy
  confiável. Clique/confirmar UI funcionam na pausa sem duck indevido da batalha.
-36 camadas/216 variantes sintéticas originais24kHz, seis variantes por shuffle
  bag privado, assinaturas/envelopes próprios e endpoints PCM com fade.
  Biblioteca opcional de dados no manager existente, sem outro controlador.
  Original catálogo/mixer/WAVs intactos;7.733.288B PCM combinado<8MiB.

## Verificação atual

[validado]4.125checks atuais +505núcleo; replay/simulação ON/OFF andares1/2/5/20,
lotes1/2/3 iguais.0B/1.000pedidos aquecidos.723checks por captura A/B720p20fpsLow,
mesma fita lógica, saída real do mixer.2.866hashes preservados no inventário atual.
Fixture46 antiga existente passou no store isolado, não certifica save povoado118.
Resultado limpo final:Domain/20261022-012136, zero logs Error/Exception/Assert
durante checks. Resultados anteriores com exceções de teardown não são aceite;
falhas de fixture/compilação e a correção estão preservadas e documentadas.

[parcial] A/B com oito unidades e fatos controlados, não batalha completa.
Sons continuam provisórios; fase anatômica/ergonomia/contato pé/queda e hit-stop
local dependem do responsável gráfico. Nenhuma nova animação produzida/integrada.

[validado] MP4 A/B24s com RMS equivalente (diferença decodificada0,01146dB),
galeria12s com seis armas e14checks nativos de lifecycle.723checks na galeria.
[parcial] Besta:quatro vetos por desalinhamento,0virotes na galeria, sem homing
inventado. Revisão gráfica de mira/pose pendente. Conferir checklist corrente.
Build/suíte histórica/goldens/economia dependem de Docs apagados, não restaurados.
Sem bypass ou novas expectativas. Fontes técnicas oficiais lidas; gameplay externo
e escuta humana não certificados. FPS/P95/DSP CPU/latência/mobile não certificados.

## Arquivos

CombatPresentationController{,.ContactPolicy,.Impacts,.ImpactCamera,.WeaponMotion};
CombatPresentationController.Events congela o proxy de material no fato;
ExpeditionArenaView.PresentationContact; GameAudio{Manager,Manager.Mix,Manager.Layers,
LayerLibrary,Catalog,MixPolicy,EventRouter.Contacts,EventRouter.Presentation};
GachaUI.UiVersion/ProjectSettings.bundleVersion. Nenhum caminho gráfico protegido.
GameFeel119SoundBuilder{,.Synthesis},V119DomainChecks{,.Pool,.Refinement},
AudioCatalogValidator{,.Layers} valida o orçamento combinado no pipeline existente;
V119PlayModeChecks{,.Capture,.Fixture,.Lifecycle,.Gallery}; WAVs/biblioteca119;
Tools/GameFeel/{AuditAudioV119,EncodeRefinementV119,FinalizeRefinementV119};
README/CHECKLIST/Decisions/Licenses/pedido técnico e documentação compacta atual119.
Manifesto exato com metadados e métricas em Docs/0.119.0/Delivery.

Relatório, limitações, evidências e cinco passos:Docs/0.119.0/REVIEW.md.
Não é certificação AAA nem autorização para iniciar outra etapa.
