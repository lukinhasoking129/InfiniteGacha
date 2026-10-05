# Testes — v0.84.0

## Executados sem Unity

- `Tools/CheckFarmLifecycle.ps1`: 2.651 PASS, 80 seeds. Fonte real de Start/
  Stop/Accrue, runner/callbacks, Now, PayGems, moeda e DeterministicRandom.
- Fronteiras simuladas: MonoBehaviour/Time, DTOs, persistência em memória,
  identidade/adição de material e desenvolvimento/EXP. Estes últimos confirmam
  que o método é chamado com o valor correto, não certificam crescimento real.
- Reprodução com CurrencyManager v083: 210 ouro/8 gemas sobrescritos ao gastar.
  Versão nova conserva créditos em SpendGold, Spend, Add e AddGold.
- 92 chaves PT/EN em Dungeons, sem duplicadas e com argumentos iguais.
- Compilação gerenciada runtime/Editor: result.json e logs em ManagedCompile.
  O relatório final deve apontar o último diretório, não uma compilação anterior.
  Resultado final: `ManagedCompile/20261005-134425/result.json`, ambas as
  assemblies com exit code 0 e stdout/stderr sem erro nem aviso. Não é player.
- Save/backup pessoais e golden histórico: SHA256 preservados (PRESERVACAO.md).

## Preparados, NÃO executados

- V084DomainChecks: runner real em EditMode, Save/Reload isolados e reinício;
  XP/coleta reais, pausa/retorno/foco, limites, stop/refusal, RNG e checksum da
  Torre, CurrencyManager real e projeções de desbloqueio por nível/prédio.
- V084PlayModeChecks: GachaDemo, 30 min no relógio injetado, Update natural
  fora de Dungeons; dinheiro/XP/UI e compra. Sem chamar Accrue manualmente.
- Três telas: Torre, Itens, Pesquisa. Condição no próprio botão, sem hover,
  bloqueado/liberado; planner com botão real Start/Stop e resumo sem rebuild.
- Capturas reais em 1280x720, 1920x1080, 2520x1080 e 2340x1080, opt-in.
  São resoluções simuladas no Editor, não execução Android/iOS em aparelho.
- Suíte integral: 67 métodos headless da v081 + 2 da v082 + 2 da v083 + 2
  novos = 73. Inclui 505 principais/P02. Nenhum resultado anterior é reciclado
  como PASS atual. P21, migração de disco, render/performance e player pendentes.

Memória observada 75–79% comprometida; orientação anterior do dono: validação
parcial. Não lançado Unity/Blender, não elevado nenhum limite, não encerrados
programas do usuário. Runner opt-in conserva guarda de memória/disco/timeout.

## Riscos restantes

UI com requisito em várias linhas precisa de inspeção visual/pseudo-loc e
toque; não há prova de zero truncamento. Mobile precisa teste real de lifecycle
e encerramento pelo sistema. Offline depende de relógio local: não há servidor
para provar tempo absoluto/impedir avanço deliberado da data. High-water evita
repetir ganhos por retrocesso, mas pode atrasar farm até a hora corrigida.
