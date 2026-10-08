# v0.96.0 — HUD da Base e navegação do Nexus

## Mudanças

HUD local compacto, navegação principal com Mais, recursos consultáveis,
contexto de construção/residente, atividades/objetivos existentes, ajuda e
configurações compartilhadas. Personalização persistente de densidade,
objetivos, atividades, rótulos, ancoragem e ordem dos atalhos. Controles de
câmera por botões delegam aos handlers atuais; seleção/edição são distintas.

Nenhuma alteração de economia, geração, combate, residentes, NavMesh, anexos,
fusões, produção, coleta ou progresso. Save continua no envelope 46. Nenhuma
dependência nova, arte externa ou edição de caminhos protegidos de gráficos.
Correção defensiva na reabertura da Síntese: recibo inline vazio materializado
pelo JSON não é uma operação pendente. Recibos reais e as fórmulas são preservados.

## Arquivos criados

- `Assets/Scripts/NexusBaseHudView.cs` e partials `.Layout`, `.Details`, `.Refresh`, `.Camera`.
- `Assets/Scripts/NexusHudProjection.cs`, `NexusHudContextLayout.cs`, `NexusHudInputShield.cs`, `NexusHudGlyph.cs`.
- `Assets/Scripts/NexusNavigationUI.BaseHud.cs`, `.BaseHudCatalog.cs`, `.BaseHudLanguage.cs`, `NexusWorldView.Hud.cs`.
- `Assets/Resources/Localization/BaseHudRemake/pt-BR.json`, `en.json`.
- `Assets/Editor/V096BaselineChecks.cs`, `V096DomainChecks.cs`, `V096PlayModeChecks.cs`, `.Captures.cs`.
- Metas Unity correspondentes; `Tools/ValidateBaseHud.ps1`.
- `Docs/0.96.0/`: diagnóstico, referências, checklist, instruções, galeria e relatórios/capturas.
  Lista explícita de fontes e documentos compartilhados em `Docs/0.96.0/ARQUIVOS.md`.

## Arquivos modificados

- `Assets/Scripts/GachaUI.cs`, `GameSaveData.cs`, `Localization/GameText.cs`.
- `Assets/Scripts/SynthesisSession.cs`, `SynthesisView.cs`: distinção entre
  recibo vazio e resultado confirmado na reabertura.
- `Assets/Scripts/NexusFacilitiesUI.cs`, `.BaseInteractions.cs`, `NexusCompanionUI.cs`.
- `Assets/Scripts/NexusWorldView.Touch.cs`, `Retention/ReturnHubUI.cs`.
- `Assets/Scripts/NexusNavigationUI.cs`, `.TutorialGate.cs`: atualização dos
  contextos ao trocar idioma e chaves estáveis nos atalhos do tutorial.
- `ProjectSettings/ProjectSettings.asset`, `Tools/InvokeGuardedUnityCheck.ps1`.
- `Assets/Editor/V076PlayModeChecks.cs`: teste da agenda segue a navegação nova
  quando o dock antigo está incorporado ao HUD, sem contornar a interface.
- `Assets/Editor/V091PlayModeChecks.cs`: fixture explícito de todas as raças
  marcado como migrado para não ser ressorteado pela inicialização da equipe.
- `Assets/Editor/V095DomainChecks.cs`: cobertura do recibo vazio/real e clone
  respeitando a flag oficial de presença da missão.
- `Assets/Editor/V095PlayModeChecks.cs`: isolamento dos updaters de relógio
  durante comparações estritas de transação, com restauração em finally.
  Reprodução confirmou alteração apenas dos horários de produção, não síntese.
- `Assets/Editor/V054PlayModeChecks.Prologue.cs`: bot de conta nova reconhece
  o resumo de retorno do prólogo pela UI antes de seguir o tutorial.
- `Assets/Editor/V054PlayModeChecks.cs`: primeiro prédio usa a colocação oficial
  automática enquanto o customizador estiver bloqueado; ramo manual preservado;
  gestão rola a ação até o viewport e reforço usa o botão do hub atual de invocação.
  O aviso de morte é reconhecido pela interface e o Códice abre pelo assistente;
  o resumo de gestão por toque é fechado antes de navegar, sem desativar camadas.
- `README.md`, `Docs/Decisions.md`, `Docs/Localization/REVIEW.csv`, `Docs/Visual-v044/CHECKLIST.md`.

## Testes e limitações

Entrega parcial em 08/10/2026: 1.205 verificações de domínio e 155 de PlayMode
headless passaram. Compilação managed das duas assemblies sem diagnósticos;
golden passou e baseline não foi alterada. Última suíte cobriu 106 métodos
aprovados dos 111 registrados (sete executados/aprovados e 99 evidências
reutilizadas sob verificação de runtime inalterado). O oitavo job executado,
FTUE PC, foi interrompido por memória; quatro jobs não foram alcançados.

A rodada anterior gerou capturas nativas, passou 13.593 checks gráficos e
build Windows com zero erros/avisos. Ela antecede o último ajuste da altura do
contexto: novas capturas e build atualizado permanecem pendentes. 98 PNGs
nativos e seis Before preservados. Sete PNGs vazios de chamadas headless foram
separados; o guard agora impede sua geração. A contagem headless antiga de 973
incluía checagens indevidas de captura; 155 é o número do runner corrigido.
Não houve retry gráfico após a interrupção nem aumento dos limites do host.

Tentativas de QA que falharam estão preservadas. Foram corrigidos escala do
runner, largura útil dos glifos e referência de inventário do fixture. A
baseline Before renderizava um residente; a rodada nova usa dez e o stress
usa 50 heróis/48 residentes. Isso impede afirmar ganhos comparativos de FPS
ou carga de residentes. Métricas disponíveis têm escopo de Editor, não
certificação do executável/hardware mínimo.

Arte antiga permanece visível e fora do escopo. Validação de interiores
legados, matriz completa de notch/idioma/fonte e revisão humana EN ainda
necessitam cobertura específica. Android/iOS [não validado em dispositivo].

## Testar

Cinco passos em `Docs/0.96.0/TESTAR.md`; galeria `Docs/0.96.0/REVIEW.html`.
Runner: `Tools/ValidateBaseHud.ps1 -FullSuite -CaptureUI -BuildWindows`.
Estado por evidência em `Docs/0.96.0/VALIDACAO_FINAL.json`; build em BUILD.md.
Limites de segurança não foram elevados; programas do dono não foram encerrados.
