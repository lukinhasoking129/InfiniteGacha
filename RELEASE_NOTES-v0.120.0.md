# v0.120.0 — GAME-FEEL04: vida e dano com leitura imediata

Implementação integrada no HUD102 e barras dos atores; sem redesenhar inventário,
combate, câmera ou modelos. Save46 mantido. Branch `feat/gamefeel-04-health-readability`.

## Mudanças

- Barra principal/texto acompanham o HP oficial no próximo Refresh, sem throttle0,1s.
- Faixa hachurada apenas visual; retenção/convergência limitadas. Cura, capacidade,
  incapacitação/morte, identidade, replay/pausa, reuso e FX/redução de movimento tratados.
- Capacidade de HP alterada não é apresentada como cura inferida pelo observer.
- Números no pool existente, fonte80–150%, críticos/curas priorizados, sem agregação.
  Retângulos impedem sobreposição entre números e reservam painéis do HUD/safe area.
  Projeção respeita a RawImage ajustada da arena, não só Screen.width/height.
  Contador de ativos correto também durante substituição de um slot ocupado.
- HP do alvo separado do nome no mesmo cabeçalho; espaçamento adaptável e texto
  ampliado/pseudo. Linhas do grupo crescem quando necessário, preservando scroll.
- Comandos retornam aceitação pelo mesmo caminho oficial; confirmação não significa
  obediência. Recusas usam × e texto, aceitação ✓. Seleção mantém marcador/consulta/foco.
- Legenda acessível por Mais. EN novo requer revisão humana.

## Arquivos de implementação

- `Assets/Scripts/CombatPresentation/CombatHealthLossState.cs`,
  `CombatHealthLossGraphic.cs`, `CombatHealthReadout.cs`, `CombatNumberPlacement.cs`.
- `Assets/Scripts/CombatPresentation/CombatPresentationController.Numbers.cs`,
  `.NumberLayout.cs`, `.Events.cs`, `.Observer.cs`.
- `Assets/Scripts/CombatHudView.cs`, `.Layout.cs`, `.Health.cs`, `.NumberExclusions.cs`.
- `Assets/Scripts/ExpeditionArenaView.cs` (três pontos cirúrgicos), `.Health.cs`,
  `.CombatHud.cs`; `Assets/Scripts/ExpeditionController.cs` (wrappers de retorno),
  `Assets/Scripts/GachaUI.cs`, `ProjectSettings/ProjectSettings.asset`.
- `Assets/Resources/Localization/{pt-BR,en}.json` (somente duas entradas novas).
- `Assets/Editor/V120DomainChecks.cs`, `V120PlayModeChecks.cs`,
  `V120PlayModeChecks.Validation.cs` e metas geradas pela Unity.
- `Tools/GameFeel/AuditHealthV120.ps1`, `EncodeHealthV120.py`; README, Decisions,
  release notes e evidências compactas exclusivamente em `Docs/0.120.0`.

## Validação e limites

Resultados finais: domínio5021 +505 núcleo, regressão119 separada4121,
localização24068, PlayMode PC230 e toque simulado64. Compilação C#/Editor
final com0 diagnósticos; auditoria3331 sem mudanças inesperadas. MP4 real16s
em `Docs/0.120.0/Media/GameFeel04-vida-antes-depois.mp4`, com mesma fita A/B.
Contagens não equivalem a testes únicos ou a aprovação de toda a suíte.
As capturas precedem somente a correção final do contador de slots; esse ajuste
sem alteração visual tem teste nativo de domínio específico e recompilação final.

Estado por execução em `Docs/0.120.0/CHECKLIST.md`. Domínio/nativo, captura própria,
hashes, regressão direcionada e métricas não certificam a suíte histórica inteira.
Golden/economia/build continuam pendentes por dependências históricas removidas;
nenhuma foi restaurada ou substituída por nova expectativa. Não há build Windows
aprovado nesta entrega. Android/iOS não validados em dispositivo.

Vídeo silencioso, real da Unity, com fatos controlados e câmera estável em condições
equivalentes; não é uma partida completa nem medição de FPS. Reprodução20fps/1×.
Limites de simultaneidade podem ocultar números decorativos; HP permanece factual.
Referências foram classificadas, não copiadas; aprovação estética final do dono pendente.
