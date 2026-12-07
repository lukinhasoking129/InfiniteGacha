# v0.100.0 — REMAKE 09: navegação global compartilhada

## Implementado

- Faixa compacta de identidade/saldo/ajuda/ajustes e um dock inferior nas
  oito páginas não-combate. Destino ativo identificado por texto/marcador;
  Equipes tem acesso próprio; nenhuma cor concorrente da Loja.
- Mais com todos os destinos, requisitos oficiais, acesso a ferramentas da
  Base e personalização. Atalhos configuráveis/reordenáveis; Base preservada.
- Preferências locais separadas para mouse/toque, sem campos novos no save,
  RNG ou alterações nos inventários. Ordem antiga da Base mapeada por cópia.
- Contrato comum da área disponível, safe area não duplicada e integração
  cirúrgica dos remakes. Câmera, construção, metas/atividades e instalações
  continuam pertencendo à Base. Combate não foi redesenhado.
- IDs Tab*, Build e Síntese mantidos; seleção de Party deixa de marcar
  Preparar. Repetir o destino atual não reinicia a consulta.
- Saldo atualiza por integração aos eventos existentes, sem reconstruir o
  menu. Campos antigos preservados ocultos por compatibilidade.
- Fonte PT-BR/EN/pseudo; tradução EN assistida requer revisão humana.

## Arquivos desta etapa

Novos: NexusNavigationPreferences, NexusPageRegion, NexusGlobalNavigationView
e partials Layout/Menu, NexusNavigationUI.Shared, NexusBaseHudView.Shared;
pack Localization/NavigationRemake; V100DomainChecks, V100PlayModeChecks,
V100NavigationBaseline, métricas; Tools/TestNavigationRemakeSource.ps1 e
ValidateNavigationRemake.ps1; metas e Docs/0.100.0.

Integrações: GachaUI e SummonExperience; NexusNavigationUI, TutorialGate,
BaseHud, TeamRemake, TowerRemake; NexusCombatShopUI; HeroRosterView.Chrome,
ItemInventoryView.Chrome; NexusFacilitiesUI.Synthesis; NexusBaseHudView,
Layout/Details; NexusCompanionUI/Layout; NexusWorldView (somente guardas de
entrada nos handlers da Base); SafeAreaInset; GameText; V054PlayModeChecks
(somente acesso pelos novos controles); ProjectSettings.bundleVersion;
README, Decisions e checklist visual. Alterações anteriores do worktree
foram preservadas, não incorporadas como autoria deste remake.

## Validação e limites

Compilação gerenciada runtime/Editor final sem erros/avisos. Checks leves:
1.000 ciclos de preferências usando métodos reais C# mais inspeção de fonte
e JSON; 2.036 asserções totais, não testes Unity. 25 chaves pareadas.

Unity gráfico foi interrompido na tentativa de baseline: 81% de memória
comprometida contra guarda de80%, saída125. Nenhuma captura foi gerada;
nenhuma nova carga Unity foi repetida nessas condições. Um aviso CS0414 na
compilação intermediária foi corrigido; os logs antigos foram preservados.

Pendentes: testes nativos de domínio/PlayMode, full suite/golden/FTUE, build,
capturas, reflow/raycast real e métricas comparativas. Android/iOS não
certificados. Sem novos pacotes, arte protegida, goldens ou formato de save.

Não declarar o remake visualmente concluído. Ver Docs/0.100.0/CHECKLIST.md,
MAPA_E_DIAGNOSTICO.md, REFERENCIAS.md, ANTES_DEPOIS.md e TESTAR.md.
