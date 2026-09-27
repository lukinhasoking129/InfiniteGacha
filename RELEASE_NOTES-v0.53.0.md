# v0.53.0 — P13: peso visual sem regras novas

## Mudanças

Relógio IPresentationTime separado do tick lógico; hit-stop por família de arma,
shake/zoom dramático, flash por MaterialPropertyBlock e números TMP em pool.
Uma malha de partículas originais: trilhas, impactos, poeira, sangue estilizado,
estilhaços, telegraph e proteção de objetivo. Nove famílias elementais; aviso
de habilidade nova/fusão; momentos de quase-morte, morte, Berserk e chefe.
Configurações PT-BR/EN/pseudo-loc: desligar efeitos, reduzir tremor/câmera lenta,
reduzir flashes e sem sangue. Formato 41 preservado; preferências aditivas.

Nenhuma regra de dano, treino, invocação, skill, morte, recompensa ou RNG mudou.
Nenhum pacote, download ou asset de terceiros. Nenhuma cena/modelo/fonte visual
protegida foi editada. Branch feat/combat-impact-p13; checkpoint anterior v0.52.0.

## Arquivos

Assets/Scripts/CombatPresentation/**; ExpeditionArenaView.Presentation.cs;
NexusStartupUI.CombatPresentation.cs; Assets/Resources/CombatPresentation/**;
Assets/Editor/CombatPresentation/**; V053DomainChecks.cs; V053PlayModeChecks*.cs;
Tools/EncodeCombatReview.py; Docs/0.53.0/**; Docs/Perf/COMBAT_VFX.md e pedido P13.

Edições cirúrgicas: ExpeditionArenaView/Rendering/InputCamera, GachaUI,
GameSaveData, NexusStartupUI.Settings, PresentationPerformance, AnimeUiPolish, InfiniteGachaBuild,
PT-BR/EN JSON, ProjectSettings.asset (versão), ValidateVisualSlice/BuildAndroid,
README, Architecture, Decisions, REVIEW.csv e checklist visual.
Manifesto detalhado em Docs/0.53.0/FILES.md.

## Validação

Consulte Docs/0.53.0/VALIDATION.md, CHECKLIST.md e relatórios gerados. Golden P02
e comparação on/off exercitam regras/replays dos andares 1/2/5/10/20. Captura A/B
reproduz os mesmos estados e eventos gravados. Rajada de 3.740 pedidos/quadro
testa saturação dos perfis; não representa 3.740 personagens desenhados.

Suíte completa: 46/46 métodos aprovados. P13 final: 279 checks de domínio +
628 de PlayMode/captura = 907. Build Windows: Succeeded, zero erros/avisos.
APK e AAB Android IL2CPP ARM64: Succeeded, zero erros/avisos em ambos.
ZIP Windows e hashes dos três pacotes estão em Docs/0.53.0/ARTIFACTS.md.
Pico na captura de combate: 78 partículas vivas / 27 emissões no quadro.
Saturação: PC alcançou exatamente 768/96; perfil móvel 256/32, sem exceder.
Saves real/backup mantiveram seus SHA-256; fontes visuais protegidas intactas.

## Limitações e riscos

Elementos derivam de afinidade conhecida/equipamento/função: SkillCast não
inclui metadados por habilidade. Veneno/imunidade têm hooks de números, sem
novas mecânicas inventadas. Trilhas seguem os atores, não sockets da ponta da
arma; ferrugem utiliza o visual existente. O estilo de partículas é uma primeira
direção funcional original, não aprovação artística de lançamento.

O NavMesh anterior expira cache por relógio real e pode divergir sob cargas
diferentes; não foi alterado. O teste de domínio não certifica determinismo
da navegação nativa. FPS/GPU/GC global/temperatura em hardware-alvo não certificados.
Sem dispositivos Android ou Mac/conta Apple/iOS; iOS **[não validado em dispositivo]**.

## Testar em cinco passos

1. Abra GachaDemo ou o executável; Configurações → Impacto visual.
2. Continue e entre num andar; observe números, trilhas e telegraphs dos inimigos.
3. Alterne efeitos/reduzir tremor/reduzir flashes/sem sangue e compare a apresentação.
4. Confira aviso de skill, quebra/Berserk/quase-morte quando as regras gerarem esses fatos;
   para estímulos repetíveis, rode V053DomainChecks e V053PlayModeChecks.
5. Feche/reabra: preferências e progresso preservados. Veja vídeos/CSV e rode a suíte.
