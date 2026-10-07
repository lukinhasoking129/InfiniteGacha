# v0.95.0 — REMAKE 04: Síntese e resultado

07/10/2026. Candidato integrado, **validação parcial autorizada**; não é
aprovação final do visual, dos testes nativos ou do build.

## Mudanças

- Seleção direta para receptor/material, com consulta de retrato, classe,
  estrelas/nível/equipe, filtros, busca, ordenação, grade/lista e tamanho.
- Prévia sobre cópias com ganhos, testes de chance e consequências separados.
- Modal irreversível, cancelamento como foco, liberação após terminar o gesto,
  snapshot/revalidação e uma execução por confirmação. Caminho antigo removido.
- Resultado estruturado de mudanças reais: atributos, EXP/nível, potencial
  revelado, skills finais/combinações, traços revelados e consequências mentais.
- Transferência breve/pulável, áudio pelos eventos existentes, ficha read-only
  e recibo único persistido antes da animação. Nova síntese não escolhe sacrifício.
- Preferências aditivas de apresentação; save 46 preservado. Sem novos custos,
  fórmulas, chances, RNG, regras de recuperação ou mecânicas.

## Arquivos de produção

Modificados:

- `Assets/Scripts/NexusFacilitiesUI.cs`, `NexusRules.cs`, `GameSaveData.cs`.
- `Assets/Scripts/GameSaveService.cs`: indicador de sucesso da gravação existente,
  sem mudar store, checksum, backup, formato ou fórmulas; preservado no scope de QA.
- `Assets/Scripts/HeroPreviewPanel.cs`, `HeroPreviewPanel.Equipment.cs`.
- `Assets/Scripts/Localization/GameText.cs`, `GachaUI.cs`.
- `ProjectSettings/ProjectSettings.asset` (apenas versão).
- `Assets/Editor/GachaUiSmokeChecks.cs`, `V054PlayModeChecks.cs`.
- `README.md`, `Docs/Decisions.md`, `Docs/Backlog.md`,
  `Docs/Visual-v044/CHECKLIST.md`, `Docs/Localization/REVIEW.csv`.

Criados (mais `.meta` dos assets):

- `Assets/Scripts/NexusFacilitiesUI.Synthesis.cs`.
- `Assets/Scripts/SynthesisView.cs`, `.Picker.cs`, `.Result.cs`.
- `Assets/Scripts/SynthesisProjection.cs`, `SynthesisSession.cs`,
  `SynthesisReceipt.cs`, `SynthesisCandidateCard.cs`.
- `Assets/Resources/Localization/SynthesisRemake/{pt-BR,en}.json`.
- `Assets/Editor/V095DomainChecks.cs`, `V095PlayModeChecks.cs`,
  `V095PlayModeChecks.Captures.cs`.
- `Tools/TestSynthesisSources.ps1`, `Tools/ValidateSynthesisRemake.ps1`.
- `Docs/0.95.0/{DIAGNOSTICO,REFERENCIAS,CHECKLIST,TESTAR,VALIDACAO}.md`,
  `source-result.json` e este release notes.
  `Docs/0.95.0/Captures/README.md` explica a ausência de imagens novas.

## Validação

270 checks estáticos de fonte/JSON aprovados, parser PowerShell e diff verificados.
Regras confrontadas **estaticamente** com a tag anterior após reverter a extração
da expressão de EXP; não há golden executado novo. Save principal conserva o hash.

Compilação, domínio/PlayMode, migração nativa, regressão completa, capturas e
Windows build pendentes devido ao guarda de memória (81–82%, limite 80%).
Nenhuma métrica de FPS/GC/GPU/player foi inventada. Android/iOS não validados
em dispositivo. EN novo aguarda revisão humana.

## Limitações e riscos

- Acabamento visual e proporções precisam ser vistos no jogo antes do aceite.
- Animação usa fade e transferência UI; não há áudio específico novo nem
  cena 3D de síntese. Não declarar isso acabamento artístico aprovado.
- Recibo pendente reaparece ao abrir a Câmara, não abre uma tela automática no boot.
- Item pessoal do herói consumido pode continuar vinculado/indisponível;
  aviso explícito e backlog. Não alteramos essa regra neste remake.
- Algumas descrições/propriedades da ficha compartilhada antiga podem permanecer
  PT em EN. Nova UI usa chaves PT/EN/pseudo, sem alegar tradução global completa.
- Atualizações de seleção recompõem o corpo da revisão; seletor é virtualizado.
  Ganho de performance e retorno de scroll não certificados sem teste real.

Estado detalhado e cinco passos em `Docs/0.95.0/CHECKLIST.md` / `TESTAR.md`.
Branch `feat/synthesis-remake-v0950`; checkpoint anterior `afe111e`.
