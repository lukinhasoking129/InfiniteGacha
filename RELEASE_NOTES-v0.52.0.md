# v0.52.0 — P12: fundação de áudio offline

## Mudanças

Mixer Master/Music/SFX/UI/Voice/Ambience; painel de seis sliders PT-BR/EN;
preferências aditivas no save 41. Pool limitado, prioridades, cooldown,
posicionamento 3D e listener da câmera apresentada. Música em doze estados,
crossfade na batida e ducking. Reações textuais por personalidade; hooks de voz
sem dublagem. 71 cues / 12 loops musicais, todos sintetizados originalmente no
Editor. Nenhum pacote novo ou áudio de terceiros.

## Arquivos

Novos: Assets/Scripts/Audio/**; NexusStartupUI.Audio.cs;
NexusNavigationUI.Audio.cs; NexusWorldView.Audio.cs;
ExpeditionArenaView.Audio.cs; Assets/Editor/Audio/**;
V052DomainChecks.cs e V052PlayModeChecks*.cs; Assets/Audio/**;
Assets/Resources/Audio/**; Tools/GenerateAudio.ps1; Docs/Audio/**;
Docs/0.52.0/**.

Edições cirúrgicas: GachaUI, GameSaveData, SummonPresentationAudio,
NexusStartupUI/Settings, NexusFacilitiesUI, NexusCraftingUI, NexusBaseRules,
ExpeditionController, AnimeUiPolish, InfiniteGachaBuild, link.xml,
PT-BR/EN JSON, Tools/ValidateVisualSlice.ps1, ProjectSettings.asset,
README, Decisions, Architecture, checklist visual e REVIEW.csv.
Fontes/modelos/shaders protegidos e saves reais não são modificados.
Manifesto completo em `Docs/0.52.0/FILES.md`; nenhuma cena foi editada.

## Testes

Diagnóstico inicial: compilação e golden P02 passaram antes das alterações.
352 verificações de domínio e 686 de PlayMode/capturas passaram (1.038).
Golden P02 com assinantes ativos manteve hashes/trilhas/replays idênticos.
Catálogo sem IDs órfãos; migração aditiva do formato 41 e seis volumes salvos
no roundtrip. Clique instrumentado gera um fato e um som, não dois.

Pool testado com 3.740 cues; 24 vozes PC e 12 no perfil mobile, com descarte
e roubo por prioridade. 0 B/10.000 despachos aquecidos e 0 B/1.000 reproduções
ativas no caminho medido. Estimativa PCM dos clips curtos: 4.755.968 B (<8 MiB).
Executável Windows Release emitiu saída não silenciosa, dentro de [-1,1],
com callbacks do limitador; RNG da campanha inalterado. Memória do backend
indisponível no contador Release é registrada como unavailable, não zero.

Evidências em Docs/0.52.0: suite-results.json, audio-final-results.json,
audio-domain-results.txt, audio-playmode-results.txt, build-result.txt,
audio-executable.csv, resultados Android e 18 capturas do painel em
PT-BR/EN/pseudo-loc mais reações no Nexus/combate. Consulte VALIDATION.md.
Proporções mobile são simuladas no Windows, não capturas de aparelhos.
Build Windows e APK/AAB Android finais: zero erros e avisos nos relatórios.
Suíte completa: 44/44 métodos com ExitCode 0 após repetir o build com falha;
o smoke de áudio foi repetido também no último executável produzido.

## Limitações

Placeholder é testável, não mix/trilha/dublagem de lançamento. Madeira tem cue,
mas não detecção específica de todos os pisos interiores. Salão de Memórias,
conquistas e bênção completa do andar 20 não receberam gameplay novo: hooks
dormentes. Fonte elemental é a afinidade conhecida do herói; sistema por
material/elemento detalhado de cada habilidade requer metadados futuros.

Sem aparelhos Android ou Mac/Apple Developer/iOS. Compressão/API preparada e
build não validam chamadas, modo silencioso, fones, temperatura ou memória real.
iOS **[não validado em dispositivo]**. O relógio dia/noite do Nexus é apenas
contexto sonoro local, não alteração da simulação/clima.
O workaround Editor para o singleton do ShaderGraph 14.0.12 precisa ser
revalidado ao atualizar Unity/pacote; não é uma alteração em PackageCache.
Saturação sonora não certifica FPS de uma batalha renderizada com milhares
de unidades; revisão de mix/trilha e memória total no aparelho permanecem.

## Teste em cinco passos

1. Abra GachaDemo; Configurações → Áudio; ajuste os seis grupos.
2. Continue; observe música da base, passos, cliques e confirmações.
3. Faça uma invocação; compare bronze/prata/ouro; pule sem resultado diferente.
4. Entre em combate; escute impactos/skills/reação; pause e retome a aplicação.
5. Feche/reabra: volumes/progresso preservados; rode a suíte e smoke para QA.
