# v0.79.0 — porte das armas guardadas

## Mudanças

- Revisão das 57 entradas (56 armas + Sem arma). Chakram e Grimório agora
  podem ser guardados. Restante conserva a restrição por porte.
- Validador de conteúdo impede a regressão em novas armas Thrown compactas.
- Feedback PT/EN e orientação no arsenal citam Chakram e explicam porte ≠ mãos.
- Formato de save 46, raridades, itens, atributos e RNG preservados.

## Arquivos

`Content/v1/equipment-taxonomy.json`, `EquipmentGachaRules`,
`NexusEquipmentSelectionUI`, tabelas PT/EN, versão UI/ProjectSettings,
`V046ContentValidation`, assert de texto em `V034DomainChecks`; novos `V079DomainChecks`, `V079PlayModeChecks`
e runner `Tools/ValidateStoredWeapons.ps1`. Documentação, revisão EN e
checklist atualizados. Manifesto completo em `Docs/0.79.0/FILES.md`.

## Testes e limites

Linha de base e Gacha após mudança PASS 505. Novo domínio PASS 392, todas
as 57 entradas; PlayMode PASS 17 headless / 23 gráfico, duas capturas reais.
62 métodos headless finais aprovados, incluindo os 60 históricos. P02/replays
idênticos, P21 PASS 57.552 com hash preservado. Save pessoal e backup intactos.
Build Windows Succeeded, 0 erros / 0 avisos. Provas em `Docs/0.79.0/TESTES.md`,
regression-final.json e HostChecks; captura em REVIEW.html.
Somente captura específica do slot, sem benchmarks gráficos gerais.
Ícone legado do Chakram genérico, registrado no Backlog; não houve redesenho
de arte protegida/pacotes novos. Android/iOS [não validado em dispositivo].
Tradução EN aguarda revisão humana. Formato 46 e itens existentes preservados.
