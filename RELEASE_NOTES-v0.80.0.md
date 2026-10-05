# v0.80.0 — repetir invocação e organizar equipe

## Mudanças

- Invocar novamente confirma somente gastos em gemas; ouro repete direto,
  tanto heróis quanto itens. Preserva altar/quantidade, saldo e garantia.
- Gemas mostram preço exato mesmo em recusa; cancelamento não gasta.
- Preparar restaura Alterar Função, Definir Líder e Sugestão do Líder na
  equipe selecionada, reaproveitando regras existentes e seus bloqueios.
- Causa raiz de acesso após a v0.69.0 documentada em Docs/Decisions.md.
- Isel/Ajustes deixam de cobrir Pular tudo na cerimônia de itens; recusa por
  falta de ouro aparece no próprio resultado, sem modal nem cobrança.
- Corrigida recursão antiga nas descrições de Pistol/Chakram, descoberta pelo
  teste de repetir itens. Todos os representantes têm término testado.
- Save 46, resultados determinísticos e arte protegida preservados.

## Arquivos

GachaUI.SummonExperience, EquipmentSummonUI, SummonSpendConfirmation,
SummonCeremony, EquipmentSummonCeremony, NexusCompanionUI, EquipmentGachaRules,
NexusNavigationUI, NexusExpeditionUI, PreparationTeam e novo PreparationLeadership;
versão GachaUI/ProjectSettings, tabelas PT/EN e revisão EN.
V080DomainChecks, V080PlayModeChecks (fluxos/capturas), ajuste do teste legado
V065 à política pedida; runner ValidateRepeatPreparation.ps1.
Documentação/revisão em Docs/0.80.0.
Manifesto por responsabilidade em Docs/0.80.0/FILES.md.

## Testes e limitações

Domínio PASS 198, PlayMode headless PASS 214 e gráfico PASS 658; 52 capturas.
64 métodos headless distintos sem falhas finais; Gacha PASS 505, P02/replays e
P21 PASS 57.552 preservados. Build Windows Succeeded, 0 erros / 0 avisos.
Save/backup pessoal intactos. Provas em Docs/0.80.0/TESTES.md e CHECKLIST.md.
Capturas limitadas ao pedido, sem retomar benchmark gráfico global ou certificar
Android/iOS reais. EN aguarda revisão humana; conselho procedural legado usa
o serviço de localização literal existente.
