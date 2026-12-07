# 0.106.0 — criaturas e montaria Meshy / validação parcial

Implementação integrada, não aprovação integral. Sem regras novas, mudança de
economia, RNG, save46, IA, dano, navegação, replays ou capacidade.

## Mudanças

- Seis pacotes do dono: Goblin, Werewolf, Mantis, Beetle, Ogre e Horse, PBR2K,
  rigs genéricos preservados e três LODs. Originais e assets anteriores mantidos.
- Factory oficial de combate usa Goblin e Ogre nas identidades reais; Werewolf
  apenas em PackAlpha da família Wolves. Lobos comuns continuam quadrúpedes.
- Mantis/Beetle pelas espécies explicitamente nomeadas nos dados atuais; vespas
  e insetos sem representante compatível continuam no fallback.
- Horse substitui participantes já montados em Cavalo/Corcel e oportunidades
  desses tipos, nos caminhos modular e legado. Wolf/boar mantêm fallback;
  sem nova montaria ou alteração do movimento lógico.
- Poses genéricas provisórias amostradas pelo relógio de apresentação existente.
  Os FBXs têm somente pose no frame2, não clips completos de animação.
- Humanoides usam os representantes de armas existentes no punho do rig;
  mudanças de estado visual não editam equipamentos nem criam instâncias no save.
- Grip final pela palma/dedos, não pelo centro do antebraço. Pose de pegada
  ainda provisória: os arquivos fornecidos têm mãos abertas.

## Arquivos

- `Vendor/MeshyCreaturesV106`, lock receipt e derivados nativos `Assets/Resources/CreaturesMeshyV106`.
- `Assets/Scripts/MeshyCreature{Set,Presentation,View,Equipment}.cs`.
- Edições cirúrgicas em `ProceduralAvatarFactory.cs` e `ExpeditionArenaView.Landmarks.cs`; versão em `GachaUI.cs`.
- `Assets/Editor/MeshyCreatures{Import,Builder}.cs`, `V106DomainChecks.cs`, `V106PlayModeChecks.cs` e integração do build.
- `Tools/AssetIntegration/{Stage,Inspect,Prepare,Package,Admit}MeshyCreaturesV106`, `DeriveUnityCreaturesV106.py` e `RecordCreaturePreservationV106.ps1`.
- Wrapper de regressão, Docs0.106.0, decisões, licença e pedido gráfico.
- `VerifyCreatureDeliveryV106.ps1` e consolidação de regressão parametrizada.

## Testes e limitações

Processamento local:72 checks estáticos, seis pacotes verificados,20 FBXs
inspecionados. Domínio final179 e gráfico113 aprovados;43 capturas finais em
sete resoluções/proporções. Economia/golden/determinismo57.551 e Gacha505
aprovados. Save pessoal/backup e510 arquivos anteriores inventariados iguais.
Primeiro gráfico interrompido pelo guarda de commit81%; logs e imagens
preliminares preservados. Fixture mudou para readbacks entre frames; retake
gráfico113 passou e capturas foram inspecionadas. Não relaxar guardas ou ocultar
a interrupção. Build Windows final0 erros/0 avisos,348.701.126bytes. Primeiro
build preservado como candidato anterior ao grip; nenhum arquivo excluído.

Suíte registrada151 executada:136 PASS/15 FAIL;14 assinaturas repetem0.105.0,
mais falha de Wall registrada em resultado específico. Não são aprovações
dos fluxos. Ajuste final da palma seguido por subset4/4 (domínio, GPU, economia
e build), não nova execução dos151. Ambos os wrappers certificaram restauração
de relatórios antigos. Performance não certificada pelo tempo da fixture.

Não são animações autorais finais: retarget, deformação completa, todas as poses,
grips, transições de LOD e montarias exigem revisão. Caminhos de gráficos
protegidos intactos na comparação final. Nenhum aplicativo do dono encerrado, guarda aumentada
ou chamada paga. Android/iOS não validados em dispositivo.

Estado atualizado: `Docs/0.106.0/CHECKLIST.md`; relatório em VALIDACAO.md,
capturas reunidas em REVIEW.html e cinco passos em TESTAR.md.
