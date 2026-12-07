# v0.98.0 — REMAKE 07: Preparação e gestão de equipes

## Mudanças

Equipes como página própria acessível sem inventário; consulta de grupos não
altera a equipe ativa. Preparar usa exclusivamente o grupo oficial, com consulta
do integrante, condição/recusa, equipamento e retorno ao contexto da atividade.
Seleção direta de candidatos, funções, liderança e renomeação. Remover equipado
informa o desequipamento, descanso informa passagem de tempo. Comparação de
equipamentos reutiliza regras oficiais e virtualiza linhas. Preferências de
apresentação aditivas no save46, sem nova fonte de composição ou economia.

## Arquivos principais

TeamPreparationView e partials Layout/Dialogs/Candidates; TeamPreparationProjection;
NexusNavigationUI.TeamRemake/TeamEquipment; DungeonManagementView.Preparation;
integrações cirúrgicas NavigationUI, ExpeditionUI, EquipmentSelectionUI,
EquipmentConfirm, Demands, BaseHud e DungeonManagementView; GameSaveData,
GameText e TeamRemake PT-BR/EN. V098DomainChecks/V098PlayModeChecks/partials;
HeroDeploymentRules com predicado compartilhado/consulta read-only;
adaptações dos bots V054/V069/V070/V079/V080 ao contrato visual novo;
runner protegido. Inventário e serviços existentes continuam reutilizados.
Versão de apresentação/bundle0.98.0. Arquivos de arte protegida não editados.

## Testes e entrega

Domínio401, PlayMode headless62, robustez424 e matriz gráfica15.566 aprovados
na fonte final.165 capturas reais em Windows (duas baselines vazias,144 estados
de páginas/idiomas/fontes/resoluções, seis estados cheios e ações nativas).
Recorte, componentes, caracteres de função, execução única, consultas puras,
exigências atendidas, remoção/descanso e comparação foram exercitados.

Regressão direcionada20/20,505-base/golden e FTUE PC/toque aprovados; só o
último enquadramento da comparação é posterior e foi retestado no módulo.
Suíte histórica118/118 executada,116 aprovações naquela fonte. Uma falha de
fixture de migração V098 foi corrigida/retestada; a outra é o Ajustes global
preexistente em pseudo/fonte150%, registrado no backlog. Não declarar118/118
aprovados nem equivalência entre fonte intermediária e final.

Reteste final6/6 e compilação C# runtime/Editor aprovados; economia P21 com
57.551 verificações e goldens de progresso/tempo iguais. Build Windows final
Succeeded,0 erros/0 avisos no BuildReport,321.047.199 bytes. Log/data/fonte em
Docs/0.98.0/BUILD.md e TESTES.md; não foi feita sessão longa no executável.
Diagnóstico, referências, galeria e cinco passos em Docs/0.98.0/; escopo de
arquivos em ARQUIVOS.md. Nenhum ZIP/checkpoint anterior foi sobrescrito.

## Limitações

Windows com fixtures isoladas; simulação de toque não certifica Android/iOS.
Sem baseline controlada de desempenho anterior, não declarar melhoria percentual.
EN aguarda revisão humana. Falhas de tentativas são preservadas; nenhuma condição
de segurança foi relaxada. Saves pessoais, checkpoints e alterações anteriores
do dono não foram substituídos.

