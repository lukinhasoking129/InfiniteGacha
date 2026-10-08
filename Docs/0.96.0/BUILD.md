# Build Windows — validação parcial

O build de 07/10/2026 passou com **0 erros e 0 avisos**, 320.889.807 bytes
reportados pelo BuildPipeline. Evidência:
`HostChecks/20261007-222618-InfiniteGachaBuild-BuildWindowsBatch/unity.log`.

Executável preservado em `Builds/InfiniteGacha-v0.96.0-Windows/InfiniteGacha.exe`.
Ele antecede o último ajuste da altura compacta do contexto de construção.
Não é build certificado das fontes finais e não foi substituído nesta retomada.

A suíte de 08/10 parou no FTUE PC por memória comprometida de 81%, acima do
limite seguro de 80%; não chegou ao novo build. Não houve retry gráfico nem
aumento de limites. A compilação managed final das fontes passou sem diagnósticos
nas duas assemblies: `ManagedCompile/20261008-090838/result.json`.

Pendência: concluir FTUE PC/toque, captura nativa final, gate econômico e novo
build numa sessão com memória suficiente. Usar o runner protegido existente,
sem sobrescrever ZIPs/checkpoints de versões anteriores. Android/iOS:
**[não validado em dispositivo]**.
