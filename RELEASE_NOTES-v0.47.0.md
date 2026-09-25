# v0.47.0 — fundação de localização e acessibilidade (parcial)

## Mudanças

- Tabelas JSON PT-BR/EN offline com chaves estáveis, argumentos nomeados,
  plural, fallback e pseudo-loc. Estrutura vazia para ES/JA.
- Troca de idioma em Configurações sem reiniciar; idioma e opções de
  acessibilidade adicionados ao save existente sem alterar o formato 41.
- Tela inicial, Configurações, navegação, títulos e invocações principais
  passaram a usar a tabela. Um adaptador temporário traduz rótulos uGUI
  literais com correspondência exata.
- Escala de fonte, paletas alternativas, opção de legendas, redução parcial
  de movimento, tamanho de botões e remapeamento das ações principais do
  combate no PC.
- Scanner de literais em C# com exportação de chaves candidatas; traduções EN
  iniciais sinalizadas para revisão humana.
- Modal de Configurações agora oculta a aba subjacente.

## Arquivos

Criados: `Assets/Scripts/Localization/*.cs`,
`Assets/Scripts/NexusStartupUI.Settings.cs`,
`Assets/Resources/Localization/*.json`, `Assets/Editor/V047*.cs`,
`Docs/Localization/*`, `Docs/0.47.0/*`,
`Docs/Requests/v047-visual-accessibility.md`.
Alterados: `Assets/Scripts/GachaUI.cs`, `GameSaveData.cs`, `NexusStartupUI.cs`,
`NexusNavigationUI.cs`, `ExpeditionController.cs`, `ExpeditionArenaView.cs`,
`AnimeUiPolish.cs`, `Assets/Editor/InfiniteGachaBuild.cs`,
`Assets/Editor/V046ContentPlayModeChecks.cs` (capturas por versão),
`Tools/ValidateVisualSlice.ps1`, `ProjectSettings/ProjectSettings.asset`,
`README.md`, `Docs/Decisions.md`. A alteração preexistente em
`Docs/Audit/CONFORMIDADE.csv` foi preservada e não integra esta entrega.

## Testes

Compilação inicial: `V0460DomainChecks` passou em 237 verificações.
`V047LocalizationChecks` passou em 676 verificações, inclusive tabela EN,
placeholders, plural, pseudo-loc, fallback TMP latino e migração de save v41.
O runner Play Mode gerou 60 capturas (PT-BR/EN/pseudo; título, Configurações e
oito abas; alvos 16:9/21:9) e `layout-report.csv` com 37 possíveis cortes.
A área do Canvas ficou letterboxed no alvo 21:9, portanto isso não valida
ultrawide real. A suíte final passou em 32/32 execuções Unity, incluindo os
golden masters; o build Windows terminou com 0 erros e 0 avisos. Evidência em
`Docs/0.47.0/suite-results.json`, `build-result.txt` e `TESTES.md`.

## Limitações conhecidas

Esta não é uma localização EN completa. O scanner registrou 1.866 literais
candidatos e 1.231 em arquivos possivelmente vistos pelo jogador. Missões,
habilidades, tutorial, descrições procedurais e várias abas ainda exibem
PT-BR em EN. `layout-report.csv` registra possíveis textos cortados fora do
modal. UI usa majoritariamente uGUI `Text` (não TMP), e não há fonte CJK.
Redução de flashes/VFX é parcial; legendas aguardam conteúdo de áudio;
acessibilidade não foi certificada por usuários; toque/gamepad, Android/iOS e
hardware-alvo não foram testados nesta versão. A renderização em 21:9 foi
capturada no Editor, não em aparelho físico. O perfil rápido do Editor foi
instável entre repetições; não demonstra 60 FPS nem desempenho do executável.
