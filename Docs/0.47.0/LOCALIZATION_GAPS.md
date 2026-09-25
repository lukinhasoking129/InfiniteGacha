# Lacunas de localização após a primeira migração

O scanner de 25/09/2026 exportou **1.866 candidatos** a literais portugueses
em C#: **1.231** com nomes de arquivo associados a UI, tutorial, regras de
herói, missões ou base; **635** para revisão. Estes números **não** equivalem
exatamente a strings visíveis: a heurística inclui diagnósticos, nomes de
domínio e trechos internos. Ainda assim, as capturas EN comprovam PT-BR em
missões, habilidades e descrições.

| Arquivo | Candidatos | Próxima migração |
|---|---:|---|
| `EquipmentGachaRules.cs` | 128 | Nomes, efeitos e descrição de equipamento |
| `HeroSkillRules.cs` | 114 | Templates de habilidades e efeitos reais |
| `NexusRules.cs` | 89 | Mensagens de base e instalações |
| `NexusExpeditionUI.cs` | 78 | Preparação, Torre e missões |
| `NexusFacilitiesUI.cs` | 70 | Construções, síntese e contexto |
| `TowerRules.cs` | 69 | Andares, arcos e informações descobertas |
| `NexusBaseRules.cs` | 55 | Validações de construção |
| `MissionObjectiveRules.cs` | 52 | Objetivos e falhas |
| `NexusFacilitiesUI.BaseInteractions.cs` | 41 | Interação com instalações |
| `ExpeditionArenaView.cs` | 40 | HUD do combate |
| `NexusBuildingCatalog.cs` | 39 | Nomes e descrições legados |
| `NexusNavigationUI.cs` | 29 | Lista, equipe e detalhes dinâmicos |
| `TutorialRules.cs` | 24 | Tutoriais e chamadas para ação |

`NexusStartupUI.cs` já não apresenta candidatos na varredura inicial. Os
arquivos de conteúdo JSON também precisam de chaves de localização; a
localização de C# sozinha não completa o produto. Os IDs de habilidade,
classe, missão e item devem permanecer estáveis; traduzir apenas a camada de
exibição evita alterar saves e hashes de replay.

## Problemas visuais encontrados

- O modal de Configurações mostrava a aba subjacente; corrigido e recapturado.
- O runner registrou possíveis cortes de texto em abas antigas, sobretudo
  missões, inventário e preparação. Alguns são falsos positivos do
  `TextGenerator` (`-1` antes da geração); a revisão manual das capturas e a
  migração das telas ainda são necessárias.
- Pseudo-loc em 21:9 evidencia comprimento maior, mas a tela de Configurações
  permanece legível após o modal opaco. Outras abas ainda não têm aprovação
  visual para 80–150% de escala de fonte.

## Prioridade sugerida

1. Migrar textos dinâmicos da Torre/preparação e do HUD de combate por
   templates com argumentos nomeados.
2. Migrar habilidades/equipamentos e conteúdo JSON para chaves; traduzir EN
   com revisão humana antes de publicar.
3. Migrar tutorial, base e mensagens de erro; zerar o scanner nas áreas
   declaradas migradas.
4. Corrigir cortes e verificar 80/100/150% em 16:9, 21:9 e aparelhos móveis.
