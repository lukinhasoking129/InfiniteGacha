# Evidências P12 — áudio / v0.52.0

## Segurança e reprodução

Branch `feat/audio-foundation-p12`; checkpoint anterior
`checkpoint/p12-before-audio-v051` em `45357ad`. Sem mudanças nos caminhos de
arte protegidos, sem pacote novo e sem download de áudio externo.

Todas as execuções usam `-infiniteGachaValidation`: fixtures independentes e
Save() suprimido. `save-isolation.txt` registra hashes e metadados reais somente
para leitura; sua última gravação é anterior à tarefa. Não se apresenta esse
registro como um hash coletado antes da implementação.

Formato do save continua 41. A migração é aditiva e testada com um fixture da
campanha anterior serializado sem audioPreferences: saldos, heróis, equipes,
equipamentos, garantia e replays preservados. O teste também cobre o volume
legado em PlayerPrefs e a materialização de campos ausentes pelo JsonUtility.

## Como repetir

```powershell
./Tools/GenerateAudio.ps1
./Tools/ValidateAudio.ps1 -SkipGeneration
./Tools/ValidateVisualSlice.ps1 -Version 0.52.0
./Tools/ValidateAudioPlayer.ps1 -Version 0.52.0
```

Não regenere placeholders sobre gravações definitivas sem checkpoint.
Os runners não são scripts de certificação mobile em dispositivo.

## Resultados de código e apresentação

- `audio-domain-results.txt`: 352 verificações. Catálogo, referências,
  importação Android/iOS, migração, limites, prioridades e golden P02.
- `audio-playmode-results.txt`: 686 verificações. Seis sliders, ponteiro
  compartilhado mouse/toque, parâmetros do mixer, estados musicais, ducking,
  interrupção simulada, listener, reações e auditoria do layout.
- Um botão com UiClick preexistente e fallback sonoro emite um fato e toca um
  som; controle desabilitado solicita negação sem alegar uma ação efetuada.
- Doze músicas têm fontes WAV diferentes, mono e Streaming, com SHA-256 único.
- Golden com assinantes de áudio realmente ativos mantém hashes finais,
  trilhas táticas e replays dos andares 1, 2, 5, 10 e 20.
- `suite-results.json`: execução de toda a suíte, com repetição explícita dos
  casos que falharam: 44/44 métodos com ExitCode 0. Os testes de áudio foram
  repetidos sobre a fonte final. Consulte ExitCode, não apenas um log PASS.

O primeiro teste revelou que o router não assinava eventos em EditMode; a
fixture foi corrigida e a inicialização passou a ser idempotente. Capturas
iniciais revelaram modal transparente e balões ocultos pela ordem/camada do
canvas; esses defeitos foram corrigidos e incluídos nas verificações.

## Custo medido

`audio-executable.csv` vem do executável Windows Release em 1920×1080, não
somente do Editor. Mede saída não silenciosa, pico/RMS, callbacks do limitador,
vozes e invariância do RNG. A rajada de 3.740 cues é uma saturação sonora
sintética; não certifica FPS da batalha grande renderizada.

Pool: 24 vozes PC / 12 perfil mobile, mais dois sources musicais e um ambiente.
Excesso é descartado; um cue prioritário pode roubar uma voz inferior.
No teste de domínio: 0 B / 10.000 despachos aquecidos e 0 B / 1.000 reproduções
ativas no caminho medido. Não significa zero alocação em textos/reação/UI ou
no backend nativo. Clips curtos: estimativa PCM de 4.755.968 B, orçamento 8 MiB.
GetRuntimeMemorySizeLong indisponível no Release é `unavailable`, não memória
zero. Memória total de áudio e temperatura mobile não foram medidas.

## Builds e falhas encontradas

`build-result.txt`, `android-apk-result.txt`, `android-aab-result.txt` e
`audio-final-results.json` registram o resultado efetivo. A política é falhar
com qualquer totalErrors ou totalWarnings; não filtrar o relatório.

Um erro preexistente/intermitente de singleton do ShaderGraph 14.0.12 reapareceu
depois de trocar alvo/recompilar. A simples consulta no preprocessador não
bastou: os entry points agora preparam o singleton antes do BuildPipeline e
reutilizam uma instância nativa já carregada. Sem apagar Library, destruir
objetos, editar o pacote ou suprimir erros. A preparação falha se encontrar
instâncias múltiplas ou API incompatível.
Quando o cache está vazio, cria exatamente uma instância nativa e restaura os
três inteiros do arquivo existente, evitando o getter que voltava a duplicar
objetos no AAB. Teste de idempotência e preservação do arquivo passou. A API
interna é específica deste Editor/ShaderGraph e precisa ser revalidada em uma
futura atualização. `initial-build-diagnostic.txt` preserva a falha encontrada.

## O que não está certificado

Android: APK/AAB e importações não substituem aparelho; chamadas, modo
silencioso, Bluetooth, fones, encerramento real, dp físico, memória e
temperatura precisam ser testados. Nenhum aparelho/emulador disponível.
iOS: **[não validado em dispositivo]**; sem Mac, conta Apple Developer ou
aparelho. Não foi emitida certificação nem novo build iOS nesta entrega.

Placeholder não é trilha/mix/dublagem de lançamento. Revisão auditiva artística
fica pendente. Madeira/interiores, Salão de Memórias, conquistas e a bênção
completa do andar 20 têm cues/hooks, mas os fluxos inexistentes não foram
criados fora do escopo. Elemento usa a afinidade conhecida do herói, não novos
metadados elementais por habilidade.
