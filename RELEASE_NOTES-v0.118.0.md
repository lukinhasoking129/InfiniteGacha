# v0.118.0 — GAME-FEEL03: áudio com peso, identidade e clareza

21/10/2026 — feat/gamefeel-03-audio. Entrega integrada, aceite **[parcial]**.
Formato de save46 mantido. Sem alteração de combate, economia, IA, RNG ou replays.

## Mudanças

- Roteador consolida Hit/Damaged/Critical no mesmo frame. Contato preserva família,
  posição e material registrados no fato, inclusive se a arma quebrar/trocar depois.
- Crítico com pitch/envelope distintos, zero neutro, dano independente preservado.
  Material de proteção conhecido é proxy tonal, não colisão anatômica comprovada.
- Pool existente com caps/reserva/prioridade, cooldown por emissor, variação privada
  sem repetição imediata, descarte distante e espaço de mix para informação.
- Legenda sem voz gravada não faz duck. Pausa preserva UI; reinício de áudio limpa
  deadlines DSP obsoletos. Sem novo controlador, pacote ou importação de som.
- Passos bípedes por porte/distância. Sem passo humano em montaria/anatomia inadequada;
  contato de queda não é inventado. Lista objetiva de gravações e pedido de sinais.

## Arquivos

Assets/Scripts/Audio: GameAudioManager e partials Music/Lifecycle/Mix; GameAudioEventRouter
e Contacts; GameAudioCatalog; GameAudioMappings; GameAudioMixPolicy; GameAudioWorldObserver;
GameAudio.Validation (Editor somente); HeroAudioReactionView. SafetyLimiter foi auditado,
não alterado. GachaUI.UiVersion e ProjectSettings.bundleVersion atualizados.

Assets/Editor/V118DomainChecks{,.Pool}.cs e V118PlayModeChecks{,.Capture,.Fixture,.Lifecycle}.cs.
Tools/GameFeel/{AuditAudioV118.ps1,EncodeAudioReviewV118.py,FinalizeAudioV118.ps1}.
README, CHECKLIST, Docs/Decisions, Docs/Audio/AUDIO_BIBLE e pedido técnico atualizados.
Docs/0.118.0 contém diagnóstico, referências classificadas, checklist, relatório,
lista de assets, capturas/mixer nativo, MP4, testes, hashes e métricas.
Delivery/*/files.csv registra os caminhos/hashes, inclusive metadados gerados pela Unity.

## Testes e evidência

[validado] 3.118 checks atuais +505 núcleo. Replay/simulação ON/OFF andares1/2/5/20,
lotes de1/2/3 passos de apresentação; hashes iguais. 0B gerenciados/1.000 pedidos ativos
aquecidos, fontes constantes; lifecycle PlayMode10 checks. 723 checks por captura A/B.
Vídeo real24s/720p com áudio nativo e RMS equivalente, decodificado; pico de vozes11→8
nesta fixture. 2.875 hashes inventariados preservados, incluindo originais de áudio,
catálogo/mixer, áreas protegidas, DOCX e saves pessoais encontrados.

[parcial] Vídeo cobre política de mix com fatos controlados, não batalha completa.
Defesa posterior contra troca/quebra no mesmo frame foi testada, não filmada. Fixture46
existente não certifica save povoado da0.117.0. C# sem diagnósticos não equivale a build.

## Limitações / riscos

- Catálogo SINTÉTICO/PROVISÓRIO, cinco IDs de voz vazios; sem foley/atuação final.
- Passos por bioma/distância, material por proteção registrada, não colisões físicas.
  Quedas e preparação dos heróis dependem de sinais apropriados. Não editar áreas protegidas.
- Referências técnicas oficiais lidas; vídeos/escuta não examinados por falha de ferramenta.
  Naturalidade, inteligibilidade humana, latência, CPU DSP, FPS/P95 e dispositivos pendentes.
- Suíte histórica integral/economia/goldens/build bloqueados por dependências removidas.
  Nenhum Doc restaurado, nova expectativa ou bypass. Expectativas temporais V052 precisam
  revisão separada, sem apagar testes para forçar aprovação.
- Sem testes reais de mouse/toque, Bluetooth, Android/iOS ou4K. Captura Windows não certifica dispositivos.

Cinco passos, vídeo e escopo completo: Docs/0.118.0/REVIEW.md. Não avançar para outra etapa.
