# REMAKE 04 — diagnóstico e preservação

07/10/2026. Base: v0.94.1 / commit `afe111e`. Branch
`feat/synthesis-remake-v0950`; tag recuperável
`checkpoint-before-synthesis-remake-v0950`. Mudanças antigas não relacionadas
não foram incluídas. Sem download de assets/pacotes ou edição dos caminhos de arte.

## Fluxos existentes

- `NexusFacilitiesUI.cs`: entrada `OpenSynthesisTemple`, seleção cíclica por
  `ChangeSynthesisDonor`, armar/confirmar no mesmo botão, resultado em texto.
- `NexusRules.cs`: `Synthesize`, `CalculateSynthesisTransfer`, `SynthesisPreview`,
  `SynthesisMentalCost`; únicos cálculos oficiais. A regra publica `SkillAwakened`.
- `HeroSkillRules.cs`: herança/desenvolvimento, traços e combinações.
- `HeroRosterQuery`, `HeroRosterLayout`, `RosterUiElements`: consulta e tema existentes.
- `HeroCardPortraitService.LoadCurrent`: foto persistente sem recaptura;
  `HeroPreviewPanel`/`PreviewRenderer`: ficha/modelo sob demanda.
- `UiPopupLayer`: camada compartilhada; `GameText`: localização;
  `GameSaveService`/`GameSaveDiskStore`: save atômico existente.

Conversão (`NexusFacilitiesUI.Progression.cs`), avanço, pedras, alquimia e
produção continuam em seus acessos. Não foram reunidos à síntese de heróis.

## Antes → alteração integrada (ainda sem aceite visual)

| Defeito identificado no código | Alteração |
| --- | --- |
| Receptor dependia da seleção geral; material era um ciclo | Dois slots explícitos e seletor direto para ambos |
| Papéis apresentados como descrição dentro de pedras | Retratos, nome/estrelas/nível/classe/equipe; permanece × consumido |
| Prévia concatenada e texto legado de EXP incorreto | Garantido × possibilidades × consequências; EXP oficial e deltas |
| `CalculateSynthesisTransfer` atualiza identidade dos participantes | Recebe cópias; nunca executa a síntese nem sorteia a herança para prever |
| Mesmo botão armava e executava; caminho alternativo legado | Modal separado; cancelamento com foco inicial; guard de estado/execução única |
| Resultado apenas em `nexusMessage` | Recibo de alterações reais; sem interpretar a mensagem concatenada |
| Contexto podia selecionar outro sacrifício | Nova síntese limpa material; preferências não guardam IDs de participantes |
| Interrupção podia perder a consulta da operação | Um recibo pendente salvo pelo host antes da animação; reabre na Câmara |

A captura [histórica v0.50.0](../0.50.0/Captures/Sintese-1920x1080-PC.png)
foi inspecionada, mas NÃO é baseline fresco da v0.94.1. Não há comparação visual
antes/depois certificada nesta entrega: o dono autorizou validação parcial
devido ao guarda de memória. Nenhum mockup substitui a captura do jogo.

## Regras confirmadas e mantidas

- A restrição oficial bloqueia material na **equipe ativa**, não em todo preset;
  a exceção de `TutorialStage.Synthesis` continua deliberada. O novo seletor não
  amplia nem remove essa regra. Favoritos e missão ativa continuam protegidos.
- A construção é verificada pela interface. A API de domínio permanece compatível
  com fixtures históricas; não recebeu requisitos novos.
- EXP: a expressão existente foi extraída para `NexusRules.SynthesisExperience`.
  Os 270 checks estáticos revertem essa extração e comparam todo `NexusRules.cs`
  com a tag anterior, desconsiderando somente espaços. Não é um golden executado.
- Chances mostradas são chances do **teste**, não garantia de aprendizado;
  capacidade, compatibilidade e habilidades assimiladas podem impedir resultado.
- Ganhos próprios ao passar de nível não são incluídos falsamente nos deltas
  garantidos. Resultado mostra o nível e estado efetivos após a operação.
- Traços ocultos e potencial não revelado não são apresentados. O host recebe
  um texto neutro localizado, não o texto legado que pode mencionar traço oculto.

## Equipamentos: não confundir com morte/conversão

`Synthesize` remove o material do inventário de heróis e dos grupos, mas não
chama o recolhimento do Salão de Memórias. Equipamentos comuns continuam na
lista de itens; a exclusão do usuário encerra a ocupação de seus slots.
**`personalHeroId` não é apagado**: um item pessoal do consumido pode ficar
indisponível. O aviso está na revisão e na confirmação; correção da regra é
backlog, pois este remake não autoriza alterar vínculos/recuperação.

O resultado pendente guarda uma cópia temporária do material apenas para sua
identidade/retrato; não a recoloca em `save.heroes`, não dá acesso a ações e não
permite recuperação. O recibo é apagado ao reconhecer o resultado. Não é histórico.

## Arquitetura nova

`SynthesisView` / `.Picker` / `.Result` → `SynthesisSession` → `NexusRules.Synthesize`
→ `SynthesisReceipt` → save oficial → apresentação → reconhecimento.

`SynthesisProjection` usa cópias e fórmulas existentes para consulta.
`SynthesisSession` verifica participantes, construção, tutorial, favoritos,
missão e snapshot de revisão (inclui equipes/equipamentos). Não aceita operação
nova se existe resultado pendente. A apresentação não é dona da transação.

As células do seletor são recicladas, usam `LoadCurrent`, declaram
`CanvasRenderer` e só atualizam texto quando os campos visíveis mudam. Nenhum
modelo/RenderTexture é criado por candidato. A ficha recebe clone e desabilita
troca de equipamento durante a consulta. Busca salva preferências com debounce.

## Pendências reais

Compilação gerenciada/nativa, regressão completa, hashes executados, migração
nativa, capturas atuais, GIF/vídeo, avaliação artística e desempenho não
executados/certificados nesta revisão. Ver [checklist](CHECKLIST.md).
