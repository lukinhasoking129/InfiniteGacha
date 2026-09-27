# v0.54.0 — Primeiro contato, Códice e DEMO (P14)

## Mudanças

- Fluxo guiado somente em novas campanhas, com duas cenas estáticas de abertura
  usando arte original existente e cerimônia P11 do primeiro sobrevivente + dois
  acompanhantes da tabela Comum. Bônus único explícito de construção/treino.
- Câmara construída com custo, prévia, posição e rotação reais. Montagem da
  equipe pelos controles existentes, briefing e missão; nenhuma vitória forçada.
- Síntese real com dupla confirmação ou recusa; treino por recursos e chance
  real de habilidade; confiança do primeiro herói e gancho do andar 5.
- Primeiros quatro andares novos possuem objetivos curtos definidos em dados,
  sem modificar andares/registros de saves anteriores.
- Orientações recolhíveis, puláveis e Códice reabrível. PT-BR/EN com revisão
  humana da tradução pendente. Métricas opt-in exclusivamente locais.
- Compilação DEMO separada por define, limite da Torre 10 e CTA de interesse;
  página de loja ainda não fornecida. Nenhum serviço ou moeda paga adicionado.
- Correção de acesso nulo às preferências de áudio ao trocar de campanha durante
  um crossfade; apresentação somente, sem consumir RNG.

## Arquivos

Novos: `Assets/Scripts/Onboarding/*`, `NexusNavigationUI.Onboarding.cs`,
`Assets/Resources/Onboarding/ftue-v1.json`, `Assets/Editor/V054*`,
`Tools/BuildDemo.ps1`, documentação/capturas em `Docs/0.54.0/`.
Alterados: `GameSaveData.cs`, `GameSaveService.cs`, `GachaUI.cs`,
`CampaignRules.cs`, `GameAudioManager.Music.cs`, `InfiniteGachaBuild.cs`,
localizações PT-BR/EN, `Tools/ValidateVisualSlice.ps1`, `Tools/PackageVisualSlice.ps1`
(compatibilidade Windows PowerShell 5.1), versão em ProjectSettings,
README, Decisions, Architecture, Backlog, checklist visual e revisão de tradução.
Inventário final em `Docs/0.54.0/FILES.md`; evidências no checklist da versão.

## Testes

Diagnóstico inicial: domínio P13 279 verificações. Suíte completa: 50 execuções
aprovadas; após o último refinamento, oito execuções afetadas aprovadas novamente.
P14 final: domínio 434, headless 35, PlayMode PC 1.057, toque simulado 1.061.
Golden P02/replays e localização passaram. Foram geradas 140 capturas do fluxo.
Build Windows normal e DEMO: zero erros/avisos. Smoke no executável DEMO aprovado
(flag, save separado, limite 10, tela final); não substitui dez andares humanos.
Save anterior comparado em memória e hashes dos arquivos reais preservados.
APK Android IL2CPP ARM64 compilado com zero erros/avisos; não testado em aparelho.
Detalhes, comandos e limites em `Docs/0.54.0/TESTES.md` e `CHECKLIST.md`.

## Limitações conhecidas

- 15 minutos é meta de roteiro; velocidade/emoção do primeiro contato exigem
  playtest humano. O tutorial não promete raridades ou habilidades inexistentes.
- Chance de habilidade continua real; escassez de recursos e perdas seguem as
  regras do jogo. É possível pular orientação/reabri-la pelo Códice.
- Percurso certificado pelo bot usa seed 810; vinte seeds adicionais cobrem
  domínio, não todas as estratégias/derrotas. A primeira indicação social mostra
  confiança real sem forçar recusa/relação. Formação inicial disponível é Linha.
- Aprovação artística da cerimônia/arte anterior e URL real de wishlist pendentes.
- Proporções de celular no Windows não são aparelhos. Android não certificado;
  iOS **[não validado em dispositivo]**. Sem pacotes/dependências novas.
- Sem Mac, conta Apple ou módulo iOS instalado nesta máquina: exportação Xcode
  e validação iOS desta versão não executadas.
- Cache legado do NavMesh usa relógio real; limitação de determinismo sob carga
  registrada no P13, não mascarada nem refatorada fora deste escopo.
- Save permanece 41 com estado aditivo; contas existentes não são reiniciadas.

## Testar em cinco passos

1. Use Novo Jogo no executável DEMO (save separado da campanha normal); veja
   abertura, consentimento opcional e cerimônia. Não resete seu save normal.
2. Construa a Câmara: toque/clique terreno, gire e confirme. Verifique gastos.
3. Abra equipe, escolha duas pessoas/funções, confirme e entre no andar 1;
   leia/aceite briefing, vença e retorne.
4. Experimente síntese com reserva e dupla confirmação (ou recuse); treine,
   descanse e leia a confiança do herói. Confira a habilidade real/aviso.
5. Conclua andares 2–4, leia a pista do 5 e reabra o Códice. Na DEMO, limite
   10/tela final e replay; sem URL de loja, interesse é somente local.
