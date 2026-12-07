# v0.102.0 — HUD de combate e ordens em tempo real

## Mudanças

- HUD integrado à arena, sem menu global do Nexus. Objetivo, alvo, elenco e controles separados.
- Oito ordens diretas no PC; quatro atalhos configuráveis no toque e paleta completa não modal. Formações por seleção direta, sem ciclo obrigatório.
- Feedback de envio separado de obediência. Disponibilidade oficial revalidada no comando; repetição deliberada preservada.
- HP e condições do elenco; líder, controle e câmera identificados separadamente. Consultas usam a camada compartilhada.
- Controles de ataque por ponteiro com liberação ao soltar, desabilitar ou perder foco.
- Preferências locais PC/toque e PT-BR/EN/pseudo-localização; sem modificar os dados da missão.
- Aviso existente de quase-morte reposicionado, sem mudar suas regras.

## Arquivos

Novos: CombatHudState.cs, CombatHudView.cs, CombatHudView.Layout.cs, CombatHudHoldAction.cs, ExpeditionArenaView.CombatHud.cs; Assets/Resources/Localization/CombatHud; V102DomainChecks.cs e V102CombatHudChecks.cs; Tools/EncodeCombatHudReview.py; documentação/capturas em Docs/0.102.0.

Integrações cirúrgicas: ExpeditionArenaView.cs, ExpeditionArenaView.InputCamera.cs, ExpeditionController.cs, NexusCompanionUI.cs, Mortality/MortalityHud.cs, TowerChoicePopup.cs (alvos responsivos opt-in apenas no combate), Localization/GameText.cs, GachaUI.cs, ProjectSettings/ProjectSettings.asset e V054PlayModeChecks.cs (caminho do bot para a paleta nova, sem remover asserções). Runner ValidateTeamPreparationRemake inclui também os testes0.101 ao validar0.102.

Manifesto por responsabilidade: Docs/0.102.0/FILES.md. Comparação de organização e limites do baseline: Docs/0.102.0/COMPARISON.md.

## Validação e limitações

Estado detalhado em Docs/0.102.0/CHECKLIST.md, VALIDATION.md e regression-final.json. Domínio:265 verificações; PlayMode PC/toque passaram, incluindo controlador ativo com paleta aberta, liberação de ataque e retorno de foco. Economia:57.551 verificações, golden preservado. Build Windows final:0 erros/0 avisos,321.337.895 bytes. Save pessoal manteve SHA256.

Suíte histórica executada, com retake explícito de tutorial/build:125 PASS/12 FAIL em137 entradas. As12 falhas finais reproduzem asserções da versão anterior; NÃO são aprovação. A tentativa interrompida por CS0117 e o build inicialmente bloqueado por evidência econômica antiga permanecem nos logs. Compilação gerenciada final passou após adaptação do bot. Não há certificação integral do projeto.

Baseline visual não controla cenário/objetivo; não foi usado para inventar ganhos de performance. Tempos de callbacks com save real em pasta isolada não são garantias universais de latência. Sem Android/iOS físico ou smoke manual do player. Tradução EN aguarda revisão humana. Consultas detalhadas são modais e podem ocultar a batalha em andamento: pausar explicitamente antes de leituras longas. Referências com limitações estão documentadas.

Entrega visual:22 capturas próprias por modo, em Captures/TouchCaptures; Before para comparação de organização; vídeos Orders-Final-PC.mp4 e Orders-Final-Touch.mp4. Vídeos montados de frames reais de fixtures, não gravação de entrada humana em aparelho. Soak longo, chefes/múltiplas equipes, latência física, GC e baseline controlado continuam pendentes.

## Testar em cinco passos

1. Abra uma missão usando uma campanha de teste; confirme objetivo, modo e identificação do líder/controle/câmera.
2. Durante movimento e ataque, envie Avançar, Concentrar ataque e Defender posição; confira a ordem e o feedback, sem abrir um modal.
3. Selecione formação e tente uma opção ainda bloqueada/retirada da Torre; verifique motivo e ausência de execução indevida.
4. Abra Mais, consultas e Personalizar HUD; pause explicitamente antes de consultas longas. Reabra para verificar preferências e restaure o padrão.
5. Use toque simulado e replay: mova/ataque enquanto envia ordem, solte o toque, confira que o replay não aceita comandos e retorne pelo fluxo oficial.
