# Bíblia de áudio — P12 / v0.52.0

## Direção e escopo

Fantasia sombria com tecnologia mágica: interface precisa e discreta; combate
legível sem fadiga auditiva; invocação cresce de bronze a diamante. A música
provisória é uma composição sintética original curta, não a trilha final.
Nenhuma gravação, música ou pacote de terceiros foi baixado.

O catálogo autoritativo está em `Assets/Resources/Audio/GameAudioCatalog.asset`.
O inventário completo com ID, grupo, prioridade e importação fica em
`Docs/Audio/CUES.csv`, gerado pelo validador. Números menores indicam maior
prioridade. Toda entrada tem variações de volume/pitch, cooldown e clips
substituíveis no Inspector. Vozes vazias são explicitamente opcionais.

## Infraestrutura

`GameEventBus → GameAudioEventRouter/WorldObserver → AudioCueRequested →
GameAudioManager → pool → GameAudio.mixer → dispositivo`.

O mixer tem Master/Music/SFX/UI/Voice/Ambience. Os rótulos apresentados são
Geral/Música/Efeitos/Interface/Vozes/Ambiente. Música: dois sources para
crossfade equal-power agendado na próxima batida; ambiente: um source em loop.
Pool: 24 efeitos no PC, 12 no celular, mais os três sources de música/ambiente.
Sem Instantiate, PlayOneShot ou novos sources por disparo. Efeitos importantes
podem roubar a voz de menor prioridade; cues iguais respeitam cooldown global.
O fallback dos botões solicita apenas áudio: não duplica UiClick de builders
já instrumentados, e usa o mesmo ID/cooldown do router.

A câmera governa orientação e foco do listener, projetado a dois metros do
terreno; câmera tática alta não silencia todos os golpes por distância vertical.

A variação sonora usa um gerador local privado. Não usa DeterministicRandom da
campanha nem UnityEngine.Random. A posição 3D vem do ator apresentado e o
listener acompanha a câmera real do Nexus/combate. Câmeras de cartas não
recebem listeners. O disparo de áudio jamais determina dano, saque ou ordem.

Eventos importantes e reações abaixam MusicVolume em até 9 dB: ataque rápido,
retorno gradual. Volume zero equivale a -80 dB, não altera o saldo do save.

## Lista de cues para produção

Há um limitador DSP final no listener: sinais abaixo de 0,8 são preservados e
os demais recebem soft-knee, com amplitude limitada a 1. Sem chamadas Unity/RNG
nem alocação no thread de áudio. O runner mede callbacks e saída observada.

| IDs | Quando / referência de tom | Prioridade |
|---|---|---|
| ui.click, ui.tab, ui.confirm, ui.deny, ui.favorite | Toque seco, troca leve, aceite cristalino, negação grave, favorito suave. Mouse/toque/submit; sem hover obrigatório. | 64 |
| step.grass, step.stone, step.mud, step.snow, step.wood | Passadas leves diferenciadas; emitidas por distância percorrida, não por frame. Madeira tem hook preparado, sem detecção específica de interiores nesta versão. | 220 |
| weapon.sword, weapon.dagger, weapon.axe, weapon.polearm | Corte, golpe rápido, impacto pesado, haste/corte longo. Usar família real da taxonomia. | 110 |
| weapon.bow, weapon.crossbow, weapon.thrown, weapon.firearm | Corda elástica, mecanismo seco, deslocamento, estampido contido. | 110 |
| weapon.impact, weapon.staff, weapon.shield, weapon.unarmed | Pancada grave, madeira, proteção, impacto corporal emergencial. | 110 |
| weapon.break | Ruptura observada no estado da arma. Sem mudar durabilidade. | 110 |
| impact.cloth, impact.leather, impact.metal | Abafado, pele rígida, ressonância metálica seletiva; camada conforme armadura atingida. | 110 |
| combat.damage, combat.critical, combat.bleed | Dano, acento de crítico e início de sangramento; evitar pulsação a cada perda de HP. | 110 |
| combat.death, combat.near-death | Peso/fim do fôlego, tensão baixa; nada triunfal. Death 24; near-death 110. | 24/110 |
| skill.fire, skill.water, skill.wind, skill.earth | Crepitação, fluxo, ar, pedra; seleção pela afinidade conhecida do herói, neutro para habilidades sem elemento. | 110 |
| skill.light, skill.shadow, skill.space, skill.neutral | Cristal/brilho, sombra abafada, deslocamento espacial, impulso genérico. | 110 |
| skill.awakened | Aviso cristalino curto de habilidade nova, com ducking. | 110 |
| mission.enter, mission.progress | Entrada solene; progresso discreto limitado a um cue por dois segundos, não todos os ticks. | 110 |
| mission.victory, mission.defeat | Resolução clara e breve, sem cobrir o resumo. | 110 |
| summon.portal, summon.bronze, summon.silver, summon.gold, summon.diamond | Portal e ressonância crescente; bronze ★1–2, prata ★3–4, ouro ★5–6, diamante ★7. Cue na revelação visual, não no sorteio. | 110 |
| craft.hammer, craft.rhythm-beat, craft.rhythm-good, craft.rhythm-bad | Martelo, metrônomo, acerto e erro. Ritmo acompanha o relógio do minigame, não uma regra nova. | 110 |
| craft.success, craft.excellent, craft.failure | Resultado real do artesanato/alquimia: sucesso, super sucesso, falha total. | 110 |
| kitchen.prepare | Preparo da refeição somente quando a ação existente tem sucesso. | 110 |
| building.complete, building.upgrade | Construção terminada e melhoria efetuada, sem sons de compra recusada como sucesso. | 110 |
| tutorial.complete, achievement.unlock | Marco breve. AchievementUnlocked ainda não tem emissor de conquistas no jogo: cue preparado, não mecânica adicionada. | 110 |
| divine.blessing | Bênção: acorde luminoso raro. Hook observa bênçãos do andar 20; a missão completa de bênção/estátua não está implementada. Não alegar que o cue toca num fluxo inexistente. | 24 |
| ambience.nexus, ambience.wind, ambience.rain, ambience.storm | Base tranquila, vento, chuva, tempestade: loops de ruído filtrado provisórios. A produção final precisa de loops naturais/artesanais. | 110, source reservado |
| voice.pain, voice.effort, voice.death, voice.victory, voice.refusal | Sem dublagem: clip arrays vazios; reações PT-BR/EN com três perfis de personalidade. Compositor/ator deverá fornecer vozes originais licenciadas. | hook opcional |

## Estados musicais

| Estado | Entrada / tom |
|---|---|
| Menu | Tela inicial e configurações; expectativa tranquila. |
| NexusDay / NexusNight | Base, tom claro/contido. Não existe relógio visual autoritativo da base; hora local é usada apenas na apresentação musical. |
| Preparation | Preparação, equipes e seleção da missão; foco estratégico. |
| Exploration | Dungeon diária/exploração; descoberta. |
| Combat | Missão normal ativa, saúde coletiva suficiente. |
| Intense | Saúde média abaixo de 40% ou baixas; volta acima de 55% sem baixas, com histerese de três segundos. |
| Boss | Sala de chefe ou missão especial; gravidade maior. |
| Summon | Cerimônia; arpejo cresce por seção e cues de revelação crescem por raridade. |
| Victory / Defeat | Resultado do andar enquanto sua tela estiver aberta. |
| Mourning | Hook pronto para Salão de Memórias; instalação ainda ausente. |

Todos os loops originais: 120 BPM, 16 batidas / oito segundos. Não se pretende
que esses doze loops substituam uma encomenda musical final. Ao trocar rápido
de abas, a transição anterior é resolvida e nenhum terceiro source é criado.
Tonalidade e ordem das notas distinguem os doze arquivos, com hashes únicos
verificados pelo teste; não são doze referências para a mesma gravação.

## Cobertura dos eventos P02

Os vinte tipos P02 têm mapeamento em `GameAudioMappings.EventNames/EventCues`
e assinantes simétricos em GameAudioEventRouter. HeroHit usa arma + material;
HeroDamaged/died/nearDeath também solicitam reação; SkillCast usa elemento;
FloorCleared/Failed alteram música. SummonRevealed em uma cerimônia visível é
deliberadamente silencioso até SummonPresentationCue. Sem cerimônia, o adapter
isolado apresenta o cue imediatamente. ObjectiveProgress é rate-limited.
AchievementUnlocked e divine.blessing são hooks dormentes pelos motivos acima.

## Mobile, memória e interrupções

- Curtos: WAV mono 22.050 Hz, importação ADPCM, DecompressOnLoad. Música e
  ambiente: Vorbis Streaming. Overrides idênticos Android/iOS. Voz futura:
  preferir Vorbis por fala longa; não carregar todas as falas simultaneamente.
- Orçamento inicial: clips curtos decodificados abaixo de 8 MiB; áudio total
  abaixo de 16 MiB no aparelho. A soma medida de objetos AudioClip no Windows
  não substitui memória total do subsistema no celular.
  No Release, GetRuntimeMemorySizeLong pode retornar zero por contador
  indisponível: o CSV registra `unavailable`, nunca certifica uso nulo.
- Ao pausar/perder foco: interromper one-shots e pausar loops. Ao retomar:
  reagendar música numa batida nova, sem tocar novamente efeitos antigos.
  Reconfiguração do dispositivo também reagenda a música.
- Android consulta ringer mode sem permissão adicional. iOS prepara
  AudioSettings.Mobile.stopAudioOutputOnMute. Configuração pode desligar o
  respeito ao modo silencioso. Ligações, Bluetooth, fones e encerramento real
  ainda exigem testes: Android sem aparelho; iOS **[não validado em dispositivo]**.

## Fluxo para substituir placeholders

1. Gere somente se necessário: Tools/GenerateAudio.ps1 ou menu Infinite Gacha/Audio.
2. Abra GameAudioCatalog no Inspector; conserve IDs e troque os clips.
3. Ajuste grupo/prioridade/cooldown/volume/pitch; rode Validate catalog.
4. Não chame AudioSource nem manager nas regras: publique um fato tipado no bus.
5. Rode a suíte, o smoke do executável e depois faça revisão auditiva em aparelho.

Nenhuma referência musical protegida é embutida no build. Referências de tom
acima descrevem intenção e não pedem reprodução de trilhas de outros jogos.

## v0.65 — cerimônia de equipamento

`EquipmentSummonPresentationStarted` toca `summon.portal` e pede o estado
musical Invocação; `EquipmentSummonPresentationCue` só é emitido ao revelar
e escolhe bronze/prata/ouro/diamante por rank convertido em intensidade 1–7.
Não há novo cue órfão nem evento de herói/artesanato falsificado. Som de heróis
continua pelo `SummonPresentationCue` já existente. Pular não repete prêmio
nem consome RNG. Estes cues ainda são WAVs sintetizados: direção auditiva
profissional e comportamento real mobile continuam pendentes.

## v0.118 — peso e clareza, aceite parcial

O roteador consolida Hit/Damaged/Critical no LateUpdate do mesmo frame.
Uma camada primária, cauda discreta só com material de proteção conhecido como
proxy tonal, zero neutro. Preparação só em windup inimigo oficial; sem prever dano.
Pool24/12, reserva2, caps de passos/movimento/caudas, variação privada sem repetição
imediata, distância e redução do fundo preservam espaço para UI/alerta/voz audível.
Legenda sem clip não faz duck; retomada de dispositivo limpa deadlines DSP antigos.

Não usar o gerador para “atualizar” os originais durante uma revisão de mix.
Todos os WAVs atuais continuam síntese original PROVISÓRIA; não foley final.
Passos por distância/bioma são aproximação, não leitura de apoio. Sem passos
humanos em anatomia desconhecida/montaria e sem contato de queda inventado.
Lista de gravações e limites: Docs/0.118.0/ASSETS_NECESSARIOS.md e DIAGNOSTICO.md.
O contrato atual proíbe recriar Docs históricos apagados para liberar testes.
