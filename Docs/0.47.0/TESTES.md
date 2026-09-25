# Validação da v0.47.0

## Automatizada

- Compilação inicial: `V0460DomainChecks.RunBatch`, 237 verificações aprovadas
  antes das mudanças desta versão.
- Localização: `V047LocalizationChecks.RunBatch`, 676 verificações aprovadas,
  incluindo esquema PT/EN, chaves, argumentos, plural, pseudo-loc, fallback
  latino do TMP e migração de um save no formato 41.
- Capturas: `V047LocalizationPlayModeChecks.RunBatch` gerou 60 PNGs e
  `Captures/layout-report.csv`: PT-BR, EN, pseudo; título, Configurações e
  oito abas; alvos de render 16:9 e 21:9.
- Golden master: `V0454GoldenMasterChecks.RunBatch` compara hashes finais,
  trilhas táticas e replays dos andares de referência. Resultado e logs da
  rodada final: aprovado.
- Suíte completa: 32/32 execuções Unity aprovadas; resultado em
  `suite-results.json` e logs em `Logs/v0470-*.log`.
- Build Windows: aprovado, 0 erros e 0 avisos; executável em
  `Builds/InfiniteGacha-v0.47.0-Windows/InfiniteGacha.exe`.

## Inspeção visual e limites

O modal de Configurações agora cobre a aba subjacente. As capturas EN ainda
mostram PT-BR em telas de missão, habilidades e texto procedural. O relatório
de layout aponta 37 possíveis truncamentos em abas antigas; o teste não prova
ausência de sobreposição em todas as resoluções. O alvo 21:9 foi renderizado
com Canvas 16:9 letterboxed, não com layout ultrawide real.

O perfil rápido do Editor variou muito entre repetições no mesmo computador,
inclusive em uma rodada A/B sem o adaptador de localização. Os números não
demonstram causalidade nem a meta de 60 FPS. GPU time não foi disponível; o
executável, Android, iOS e hardware-alvo não foram medidos nesta versão.

## Incidente de validação

Uma primeira repetição da suíte falhou apenas em
`V046ContentPlayModeChecks.RunBatch`: o teste legado tentou regravar uma
captura da v0.46.0 bloqueada pelo Windows (Win32 1224). O destino foi mudado
para `Docs/<versão atual>/Captures/`, preservando as evidências antigas. O
teste isolado e a suíte completa subsequente passaram depois da correção.
