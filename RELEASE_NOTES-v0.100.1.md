# v0.100.1 — correções da entrada no Play Mode

## Mudanças

- NexusPageRegion deixa de reentrar ao receber notificações síncronas de
  dimensão causadas por seus próprios setters. Layout idêntico não escreve
  novamente anchors/offsets. Margens e regra de safe area preservadas.
- SafeAreaInset não consulta um pai inexistente durante a criação de um
  objeto ativo. Mudança de pai recalcula quem é responsável pela safe area.
- Teste nativo isolado cobre callbacks, repetição idempotente, alteração
  de margens, ativação/desativação, Canvas ausente e criação antes de SetParent.

## Diagnóstico e validação

O primeiro Editor.log tinha 37 StackOverflowException com a sequência
NexusPageRegion.Apply → setters de RectTransform → evento de dimensão →
Apply. O log posterior do teste do usuário (09/10 às17:09) tinha três
NullReferenceException, todos em SafeAreaInset.Apply: MortalityHud,
TowerEncounterHud e HeroAudioReactionView construíam o componente antes
de ligar o objeto ao pai. Não são três causas independentes.

Checks leves: 1.010 asserções passaram executando os arquivos C# reais
contra um modelo limitado de callbacks síncronos, incluindo reprodução
limitada da recursão antiga. Não é execução de Unity nem benchmark.

Compilação gerenciada inicial runtime/Editor sem erros/avisos; Unity também
compilou as assemblies na tentativa nativa. Essa tentativa foi interrompida
após26,95s pela memória comprometida acima de80%, antes das asserções.
Resultado nativo não aprovado. Evidências em Docs/0.100.1/ManagedCompile
e HostChecks. Não houve repetição de carga pesada nas mesmas condições.

Compilação gerenciada FINAL após a correção dos três erros também passou
sem erros/avisos: ManagedCompile/20261009-171440 (runtime9,5s, Editor6,04s).
São tempos de compilação isolada, não de entrada no jogo.

Pendentes: PlayMode nativo atualizado com o caso de criação sem pai,
tempo real até interação após a correção, suíte completa, goldens, build,
capturas e Android/iOS em dispositivo. Não prometemos um tempo novo de
entrada. Não removemos Library, logs, checkpoints ou programas do usuário.

## Arquivos desta correção

- Assets/Scripts/NexusPageRegion.cs.
- Assets/Scripts/Input/SafeAreaInset.cs.
- Assets/Editor/V1001PlayModeChecks.cs e .meta.
- Tools/TestNexusPageRegionSource.ps1.
- Assets/Scripts/GachaUI.cs e ProjectSettings/ProjectSettings.asset:
  somente identificador de versão nesta etapa.
- README.md, Docs/Decisions.md, Docs/Visual-v044/CHECKLIST.md,
  Docs/0.100.1 e estas release notes.

Branch feat/remake09-playmode-entry-fix. Mudanças anteriores e de terceiros
preservadas; nenhum arquivo de propriedade gráfica alterado nesta correção.
Formato46 mantido; nenhum comando de save, RNG ou migração introduzido.
Instruções em cinco passos: Docs/0.100.1/TESTAR.md.
