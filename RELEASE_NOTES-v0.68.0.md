# v0.68.0 — inventário de Heróis por equipe e retratos P23

01/10/2026. Branch `feat/hero-roster-groups-portraits`.
Segurança: tag `checkpoint-pre-v068-roster`, commit `cfbd2f5` (v0.67).
Entrega parcial: implementação e verificações leves; aceite visual pendente.

## Mudanças

- Equipes precedem heróis livres. Cabeçalho por equipe com número, nome e
  quantidade filtrada; seção Sem equipe. Recentes/Estrelas/Nome ordenam
  dentro das seções, sem modificar inventário, equipes ou RNG. A página
  começa com cabeçalho mesmo quando continua uma seção anterior.
- FUNÇÃO passa de seis `HeroRole` para todos os sete `HeroSquadDuty`:
  Vanguarda, Defensor, Atacante, Suporte, Batedor, Longo alcance, Controle.
- Filtro adicional para todas as oito raças; busca também pela classe.
  Filtros em HorizontalLayoutGroup com altura mínima de 48 unidades UI.
  Não exige hover, atalho ou botão direito; reutiliza safe area existente.
- Cache de fotos com revisão `P23kit1` e backend. PNG antigo não é aceito
  como foto atual; recaptura sob demanda em cada página. Cadeia existente:
  `PreviewRenderer → ProceduralAvatarFactory → ModularCharacterFactory`.
  Se a arte suportada falhar, não grava fallback como retrato modular.
- Frente mantém fotografia fixa; virar continua mostrando modelo real.
  Recaptura conserva os IDs de equipamento da fotografia anterior. Item
  removido do inventário não pode ser reconstruído: o slot fica vazio.
  Bolsa/consumível não tinham snapshot antigo e usam o estado disponível.
- PNGs antigos não são apagados. DEMO usa HeroCards no diretório do seu
  próprio save, sem misturar imagens com a campanha completa.
- Eliminado rosto de retângulos da lista: falha real é indicada como
  Retrato pendente, com acesso ao modelo 3D. Fotos carregadas são validadas
  uma vez, não por GetPixels32 em cada leitura do cache quente.
- Novos textos em tabelas PT-BR/EN; revisão humana do EN pendente.

## Arquivos

Modificados:

- `Assets/Scripts/NexusNavigationUI.cs`
- `Assets/Scripts/HeroCardPortraitService.cs`
- `Assets/Scripts/HeroRosterCardFlip.cs`
- `Assets/Scripts/Localization/GameText.cs`
- `Assets/Scripts/GachaUI.cs`
- `Assets/Editor/InfiniteGachaBuild.cs`
- `ProjectSettings/ProjectSettings.asset` (apenas bundleVersion)
- `README.md`, `Docs/Decisions.md`, `Docs/Visual-v044/CHECKLIST.md`
- `Docs/Localization/REVIEW.csv`

Criados (incluindo `.meta` para assets):

- `Assets/Scripts/HeroRosterProjection.cs`
- `Assets/Scripts/NexusNavigationUI.Roster.cs`
- `Assets/Scripts/HeroPortraitRevision.cs`
- `Assets/Resources/Localization/HeroRoster/{pt-BR,en}.json`
- `Assets/Editor/V068DomainChecks.cs`
- `Assets/Editor/V068PlayModeChecks.cs`
- `Tools/ValidateHeroRoster.ps1`
- `Tools/CheckHeroRosterLightweight.ps1`
- `Tools/CompileHeroRosterManaged.ps1`
- `Docs/0.68.0/{CHECKLIST,DIAGNOSTICO,SUITE}.md`
- Resultados de execução em `Docs/0.68.0/HostChecks/`,
  `ManagedCompile/`, `lightweight-results.json`.

## Testes e limites

- PASS: 53 checks do código real de projeção/política de cache em harness
  gerenciado com DTOs, sete funções, oito raças, chaves/argumentos de 31
  traduções. Não é migração/PlayMode nem validação de imagem.
- PASS: Roslyn da Unity compilou runtime e Editor isoladamente com as
  referências locais, exit 0 e logs sem diagnósticos. DLLs de teste ficam
  em Temp; nenhuma DLL da Library substituída. Não equivale a build.
- Unity `V068DomainChecks.RunBatch -nographics` interrompido aos 16,49 s
  por memória comprometida 81% (limite 80%), antes de resultado. Não PASS.
- Suíte integral (505+), goldens, novo domínio/migração em Unity, PlayMode,
  capturas antes/depois e build Windows: pendentes; nenhum teste gráfico
  iniciado, respeitando a opção do dono. Runner gráfico preparado para
  seções, filtros e todos os oito retratos, mas não executado.
- Save pessoal/backup continuam com SHA-256
  `00BFB02B578063CEE087C005D0965F25B3E28E107DD2D1AA44AB4ADF2AC35D2A`.
  Não foram recapturadas fotos na campanha pessoal nesta sessão.
- Sem pacote novo, sem edição de arte protegida, sem alteração de gameplay
  ou schema 46. Android/iOS: [não validado em dispositivo].

Como testar em cinco passos: `Docs/0.68.0/CHECKLIST.md`.
