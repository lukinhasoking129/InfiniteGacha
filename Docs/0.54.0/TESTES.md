# Validação P14

## Resultados finais — 27/09/2026

- Suíte completa: 50 execuções, todas com código de saída zero
  (`suite-results.json`). Depois do último refinamento do aviso de habilidade e
  da verificação de migração, oito execuções afetadas também passaram
  (`final-checks.json`).
- P14: domínio 434; headless 35; PlayMode PC 1.057; toque simulado 1.061.
- 140 PNGs dos passos do fluxo em cinco proporções por modo; auditoria de
  visibilidade/sobreposição dos controles P14. Não cobre toda a UI herdada.
- Golden P02 e localização novamente aprovados; nenhum novo pacote.
- Windows normal e DEMO: `Succeeded`, zero erros/avisos. Executável DEMO:
  smoke aprovado (define, save separado, limite 10 e CTA). A captura do final
  usa fixture controlada, não finge vitória em dez andares.
- Save anterior comparado integralmente em memória, incluindo contexto de
  equipes, presets, construções, andares e materiais ranqueados. Arquivos reais
  não alterados; hashes em `save-integrity.txt`.
- APK Android IL2CPP ARM64: `Succeeded`, zero erros/avisos em
  `android-apk-result.txt`; execução em aparelho/emulador não validada.

## Execução segura

Todos os comandos Unity usam `-infiniteGachaValidation`: gravação de campanha
real é suprimida. Fixtures possuem seed 810 e perfis novos de introdução.
Nenhum bot seta vitória, HP ou concede habilidades fictícias. Os bots usam
invocação Comum, regras de construção, equipe, síntese, treino e combate reais.

`Tools/ValidateVisualSlice.ps1 -Version 0.54.0` executa toda a suíte anterior,
domínio P14, bot headless, bots PlayMode PC/toque e build Windows. Resultado de
cada método em `suite-results.json`; uma falha não omite os demais métodos.

Reprodução isolada:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\2022.3.62f3\Editor\Unity.exe' -batchmode -nographics -projectPath . -infiniteGachaValidation -executeMethod V054HeadlessChecks.RunBatch -logFile Logs/p14-headless.log
& 'C:\Program Files\Unity\Hub\Editor\2022.3.62f3\Editor\Unity.exe' -batchmode -projectPath . -infiniteGachaValidation -executeMethod V054PlayModeChecks.RunBatch -v048TouchTest -logFile Logs/p14-touch.log
```

## O que é observado

- Domínio: 20 seeds de estado/salvamento, custos, consentimento, skip e
  transições; save anterior é lido/migrado apenas em memória e conferido.
- Headless: primeira invocação real, construção e equipe; missões 1–4,
  síntese real, descoberta e quatro replays. Sem contexto gráfico/navmesh nativo.
- PlayMode: pointer handlers de mouse ou toque; raycast confirma que botões não
  estão bloqueados. Posicionamento usa a projeção real da base. Missões avançam
  por ticks acelerados da simulação existente; briefing, formação, descanso e
  retorno usam os botões reais, sem chamadas diretas dessas ações pelo bot.
- Capturas: abertura, chamado, cartas, Câmara, equipe, briefing, combate,
  síntese, habilidade, confiança, pista, Códice e final da demo; cinco proporções.
  Auditoria automática de textos/botões novos. Limites de UI antiga permanecem
  separados da aprovação visual manual.
- Métricas: somente após aceitar. Segundos do bot são tempo de execução
  automatizada, **não** tempo de jogador; fases de combate são aceleradas.
  `firstSummonSeconds` marca o recebimento da primeira chamada gratuita;
  `firstCombatSeconds` marca a abertura do estado/arena do andar 1, não o
  primeiro dano. `activeSeconds` acumula somente com consentimento. Pausa/skip
  são indicadores locais, não prova de abandono real. Opt-out apaga métricas.
- Replay/golden: suíte P02 compara hashes antigos sem contexto NavMesh nativo.
  Cache nativo legado dependente do relógio real continua limitação registrada.

A formação inicial testada é Linha, a única disponível sem pesquisa; outras
formações continuam sujeitas ao desbloqueio existente. O roteiro para antes do
andar 5, com pista e explicação das diárias liberadas após vencê-lo. A fixture
810 completa o percurso; outras estratégias e derrotas precisam de playtest.

## Migração anterior

O arquivo anterior é somente lido; a migração ocorre numa cópia em memória.
Compara ouro, gemas, RNG, garantia, Torre e serialização completa dos heróis,
equipamentos e replays. Hashes SHA-256 do arquivo real/backup também são
conferidos antes/depois. `ftueCreated` distingue uma conta P14 de um objeto
inline criado automaticamente por JsonUtility ao ler um campo ausente.
Formato permanece 41. A suíte inclui a preservação de dados FTUE futuros
e impede que "Retomar dicas" contorne o bloqueio de um schema incompatível.

## DEMO

`Tools/BuildDemo.ps1` gera executável separado, define somente no player e save
em subpasta `DEMO`, sem tocar a campanha normal. O teste do executável usa
`-infiniteGachaValidation -p14DemoSmoke -p14DemoOutput <pasta>`: valida define,
isolamento, bloqueio real do andar 11 e criação da tela/CTA final. A aparência
do final é capturada no Editor com os mesmos controles. O smoke não substitui
um playthrough humano completo dos dez andares.

Sem aparelhos/emulador Android, Mac ou conta Apple disponíveis. Capturas de
proporções são simulações Windows; iOS **[não validado em dispositivo]**.
O módulo iOS não está instalado neste Windows; não houve exportação Xcode
desta versão. Não se presume validação iOS a partir da compilação Android.
