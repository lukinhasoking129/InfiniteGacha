# v0.64.0 — Feitos e títulos como passivas permanentes

Todos os feitos/títulos desbloqueados agora funcionam sem equipar. Sem slots
nem limite por estrelas. Aba de Feitos mostra progresso, status permanente
e gatilho real. Os 30 feitos e 15 despertares conservam seus IDs.

## Regras, save e balanceamento

- Regras de feitos v2; save externo permanece em 46. `equippedTitleIds` é
  metadado histórico, sem seleção nas novas missões. Missões iniciadas e
  replays antigos mantêm versão/snapshot; próximos combates usam todos.
- Nove bônus gerais reduzidos a 1 ponto por título; bônus específicos e
  despertares não reduzidos. CSV e premissas em
  `Docs/Economy/TITULOS-PERMANENTES-v0.64.0.md`.
- Ordem canônica por catálogo, deduplicação por ID e proteção contra overflow.
- Condição de montaria acompanha montar/desmontar durante a missão. Cache
  de categorias evita conversão de enum para string por modificador/golpe.
- Replay normaliza snapshot ausente dos inimigos, evitando divergência de
  contadores de sangramento após desserializar.
- Golden novo deliberado com casos antigos/permanentes em 1/5/10; P02
  histórico preservado. Registro não permite sobrescrever o checkpoint.

## Arquivos criados/modificados

- `Assets/Scripts/Feats/{FeatData,FeatRules,FeatRules.Combat,FeatRules.Progression,HeroFeatsPanel}.cs`
- `Assets/Scripts/MissionReplayRules.cs`, `Assets/Scripts/MissionSimulation.Navigation.cs`, `Assets/Scripts/GachaUI.cs`
- `Assets/Resources/Content/v1/feats.json`, `Assets/Resources/Localization/{pt-BR,en}.json`
- `Assets/Editor/{V062ContentBuildGate,V062DomainChecks,V062PlayModeChecks,InfiniteGachaBuild}.cs`
- `Assets/Editor/V064DomainChecks.cs`, `.Migration.cs`, `V064PlayModeChecks.cs` e metas
- `ProjectSettings/ProjectSettings.asset` (somente versão)
- `Tools/ValidatePermanentFeats.ps1`, `Tools/ValidateVisualSlice.ps1`
- `README.md`, `Docs/Decisions.md`, `Docs/Localization/REVIEW.csv`,
  `Docs/Economy/TITULOS-PERMANENTES-v0.64.0.md`, `Docs/0.64.0/*`

## Testes e limitações

Resultados finais ficam no checklist e relatórios em `Docs/0.64.0/`.
99 verificações novas; 299 dos feitos/despertares; suíte principal 505;
P21 57.349; UI isolada 1.707 e nove capturas. Runner de domínio: 29 etapas
mais build aprovados. Windows: 0 erros/0 avisos. Avaliações dos passivos:
0 B após warmup em 30 mil chamadas (não GC/frame do jogo inteiro).
Verificações sequenciais com reserva de RAM, limite por processo e dois workers.
Não há certificação da suíte gráfica integral nem de 100 andares com veteranos
maximizados; cenas antigas/capturas não são nova evidência. Android/iOS
[não validado em dispositivo]. Traduções EN novas aguardam revisão humana.
Nenhuma arte protegida/pacote novo/save pessoal foi modificado.

Como testar em cinco passos: `Docs/0.64.0/CHECKLIST.md`.
