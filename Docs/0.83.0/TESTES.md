# Validação parcial v0.83.0

## Executado

`Tools/CheckResidentTraffic.ps1` compila os dois arquivos reais com a DLL
UnityEngine.CoreModule da instalação 2022.3.62f3 e os executa em .NET/PowerShell.
Não usa substituto de Vector3 nem cópia do controlador. Resultado canônico:
`lightweight-result.json`; execuções finais preservadas em `LightChecks/`.

- 1.533.443 assertivas (maior parte: todos os pares em cada passo).
- 50 residentes, cinco fluxos bidirecionais de dez agentes, 1.200 passos;
  50 chegaram, mínimo 0,7200791, limite 0,72. Verifica continuidade do movimento.
- 220 esperas e 6.865 passos de desvio; máximo observado 3.582 comparações/quadro.
- Aquecimento seguido de 1.000 iterações do controlador: 0 bytes na thread medida.
- Caso legado isolado reproduz 73 passos bloqueados e salto de 2,4 unidades.
- Durante refinamento, a primeira estratégia lateral não completava o lote denso
  (14, depois 18/26 chegadas); não era suficiente. Manter faixa ao contornar também
  um agente parado corrigiu o caso. O resultado final é 50/50, não teste enfraquecido.

Compilação gerenciada runtime/Editor: logs/result.json em `ManagedCompile/`.
Esse compilador não abre o Editor e usa as referências Unity existentes em Bee,
regenerando a lista de fontes em Temp sem substituir artefatos Library.
Zero erros/avisos C#, **não** equivale a importar/renderizar assets ou build do player.

## Não executado / não certificado

O dono respondeu “Continuar com validação parcial”. Não abrir Unity com commit
de 75–77%, após interrupções recentes em 81%; não relaxar guarda, fechar apps do
dono, executar cargas concorrentes nem fazer soak. Nenhum Unity/Blender foi lançado.

- V083DomainChecks e V083PlayModeChecks no Editor/PlayMode.
- Suíte integral: 71 métodos esperados, **0 executados nesta versão**.
- P02/replays e P21 runtime. Arquivo golden não foi regravado; hash do arquivo
  preservado NÃO é prova de que a execução atual gera o mesmo resultado.
- Captura/vídeo do Nexus com 20+ residentes, review perceptual, P03 executável,
  FPS/GPU/draw calls/SetPass e Windows build.
- Android/iOS [não validado em dispositivo].

Runner `ValidateResidentTraffic.ps1 -FullSuite -CaptureNexus -BuildWindows`
reconstrói a suíte completa a partir de v081 + v082 + v083, não dos poucos PASS
do relatório parcial v082. Gráficos são opt-in e restritos ao Nexus desta tarefa.
Save externo permanece 46; dados pessoais só foram lidos para SHA256.
