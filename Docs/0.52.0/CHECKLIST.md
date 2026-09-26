# P12 — áudio / v0.52.0

- [validado] Mixer e seis grupos/sliders; parâmetros expostos verificados no PlayMode.
- [validado] Pool PC 24 / perfil mobile 12, prioridades, variações e cooldown.
- [validado] Doze estados musicais com WAVs diferentes, crossfade na batida e ducking.
- [validado] Vinte eventos P02 exercitados individualmente e catálogo sem IDs órfãos.
- [validado] Reações dor/esforço/morte/vitória/recusa por personalidade; três slots textuais,
  limite de repetição, ordenação/camada corrigidas e captura real no combate.
- [validado] Gerador original executado: 71 cues, 12 estados, 140 WAVs; sem downloads.
- [validado] Clique/confirmar/negar/aba; um fato e um som por gesto, sem duplicar UiClick.
- [validado] Passos por bioma e pedra na base; golpes por família de arma e armadura.
- [parcial] Skills por afinidade conhecida; metadados de elemento por habilidade não existem.
- [validado] Quebra de arma e início de sangramento observados sem alterar regras.
- [validado] Forja/minigames, metrônomo/acerto/erro do ritmo, cozinha, construção e nova skill.
- [validado] AudioMixer/ScriptableObject reutilizáveis; validator de IDs, clips, referências,
  importação, ranges e orçamento roda no build e rejeita dados inválidos.
- [validado] Preferências aditivas, formato 41; volume legado e campanha/replays preservados no fixture anterior.
- [validado] Rajada de 3.740 cues em domínio e executável; limite respeitado, descarte e roubo por prioridade.
- [validado] GC: 0 B/10.000 despachos aquecidos e 0 B/1.000 reproduções ativas no caminho medido.
- [validado] Golden P02 com assinantes ativos: hashes finais, trilhas táticas e replays idênticos.
- [validado] 18 capturas do painel PT-BR/EN/pseudo-loc e sliders por ponteiro mouse/toque no Windows.
- [validado] 352 checks de domínio e 686 de PlayMode/capturas: 1.038 verificações de áudio.
- [validado] Suíte completa: 44/44 métodos com ExitCode 0, após corrigir e repetir
  o build que havia falhado no singleton ShaderGraph. Diagnóstico inicial preservado.
- [validado] Build Windows: zero erros e avisos na repetição limpa.
- [validado] Builds APK/AAB finais: IL2CPP ARM64, zero erros e avisos; sem teste em aparelho.
- [validado] Saída real Windows detectada; limitador DSP processou áudio; amplitude dentro de [-1,1].
- [parcial] Estimativa dos clips curtos: 4.755.968 B (<8 MiB); memória total do backend não medida.
- [validado] Curtos mono/ADPCM e loops Vorbis/Streaming; overrides Android/iOS.
- [validado] Pausa/foco/reconfiguração simulados no Windows; loops retomam sem repetir efeitos antigos.
- [validado] Fontes visuais protegidas e hashes dos saves reais preservados; checkpoint anterior disponível.
- [validado] Bíblia com IDs, gatilhos, intenção de tom, prioridades e fluxo de substituição.
- [pendente] Avaliação artística/auditiva final por compositor/sound designer.
- [pendente] Madeira/interiores: cue preparado, classificação específica não implementada.
- [pendente] Salão de Memórias/conquistas/bênção completa do andar 20: hooks;
  mecânicas ausentes não foram criadas fora do escopo.
- [pendente] Android: chamadas, silencioso, Bluetooth, memória/temperatura reais.
- [pendente] iOS: **[não validado em dispositivo]**; sem Mac/conta/aparelho.

Não confundir saturação sintética de eventos com certificação de CPU/FPS de
uma batalha renderizada com milhares de personagens. O limite de sources é
testado; temperatura/memória/dispositivo e revisão auditiva artística não são.
