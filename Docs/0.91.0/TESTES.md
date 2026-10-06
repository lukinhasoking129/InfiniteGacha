# v0.91.0 — evidências e limites

## Executado

1. Compilação gerenciada de runtime + Editor, 0 erros/avisos, nas revisões
   intermediárias `ManagedCompile/20261006-122948/` e
   `ManagedCompile/20261006-123117/`. Logs vazios e exit 0 das duas assemblies.
   Isso não é build Windows nem certificação do fonte final.
2. Unity 2022.3.62f3, isolado por `-infiniteGachaValidation`, sem GPU:
   `V091DomainChecks.RunBatch`, **PASS 872**, 49,03 s.
   Evidência: `HostChecks/20261006-123140-V091DomainChecks-RunBatch/result.json`,
   `domain-result.txt` e `query-benchmark.csv`.
   Onze amostras: commit máximo 80%, RAM livre mínima 8.906 MB,
   Unity private máximo 1.456 MB. Amostras, não pico contínuo de hardware.
3. Checagem estrutural PowerShell dos JSONs, argumentos, metas, tamanho de
   arquivos, restrições da query/card e hashes observados: `StaticChecks/`.
   Não executa C#, Unity, navegação, renderização, simuladores ou player.
   Última execução: **629 checks**, `StaticChecks/20261006-135824/result.json`.

## Interrompido / não executado

`ManagedCompile/20261006-133106/result.json`: runtime exit **125**, guard de
memória, 1,39 s. Tentativa não foi reexecutada repetidamente; host depois em
84–85%. Autorização do dono para validação parcial mantida; nenhuma nova carga
de Unity/compiler/player foi iniciada no fechamento com o host em 85%.

Depois do PASS de domínio foram ajustados: layout fluido das cartas, proporção
dos retratos, scrollbar/alvos, idioma/acessibilidade, etiquetas, refresh do
resumo móvel, liberação da prévia, sugestão do líder, seletor de equipe e testes.
O domínio recebeu uma chave EN adicional e uma calibração do contador GC.
**Nada disso é apresentado como compilado/testado pela execução anterior.**

V091PlayModeChecks testa controles reais (PointerEventData com IDs PC/toque),
sete funções/oito raças, busca/vazios/favorito, liderança, ficha/scroll,
preferências e pool em 10/50/200/500. Capturas gráficas adicionam raycast e
checagens de captions/alvos. Não executado; ainda pode revelar defeitos.

Suites antigas: V046 (revelar carta virtualizada), V054 (adicionar na consulta),
V066 (aviso compacto + progresso na consulta), V082 (remover/dead/memorial),
smoke e integração modular usam os controles reais novos. V068 gráfico
encaminha ao runner novo porque filtros cíclicos e RT por carta foram removidos;
testes de domínio antigos permanecem. Não são botões fictícios de compatibilidade.

## Retomar com guard (um processo por vez)

```powershell
powershell -NoProfile -File Tools/CheckHeroRosterRemake.ps1
powershell -NoProfile -File Tools/CompileHeroRosterManaged.ps1 -Version 0.91.0
powershell -NoProfile -File Tools/ValidateHeroRosterRemake.ps1 -FullSuite
# Somente com orçamento de memória recuperado e opt-in para renderizar:
powershell -NoProfile -File Tools/ValidateHeroRosterRemake.ps1 -FullSuite -CaptureUI -BuildWindows
```

O runner para no primeiro erro/guard e não eleva limites. Suíte completa agrega
os 84 métodos headless da v0.89.0, v0.90.0/0.90.1 e os checks novos, sem chamar
automaticamente a suíte gráfica global suspensa. P21 roda antes do build e
continua sendo o gate de economia; não rebaseline hashes históricos.

Capturas previstas: PT-BR, EN, pseudo; 1366×768, 1920×1080, 2560×1440,
2520×1080, 2340×1080, 2556×1179 e 2360×1640. Últimas três forçam o provedor
de toque de teste. Isso não certifica hardware móvel, safe area real ou iOS.
