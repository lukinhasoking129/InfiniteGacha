# v0.70.0 — Itens, ficha e estoque

01/10/2026. Branch `feat/items-details-materials`; checkpoint recuperável
`checkpoint-pre-v070-items-details` em `8f4efe5`. Nenhuma arte protegida editada.

- [validado] Leitura obrigatória do P00, incluindo DOCX; diagnóstico do `/500`.
- [validado] 206 checks de dados/estrutura em `data-static-results.json`.
  **Não executam C# nem gameplay.**
- [validado] Compilação gerenciada de runtime e Editor: zero erros/avisos,
  `ManagedCompile/20261001-155923/result.json` e quatro logs vazios.
  **Não equivale a compilação/importação completa do Unity ou player.**
- [validado] Arsenal e Oficina não aposentados têm +1.500 ouro/nível no
  catálogo; capacidade de materiais permanece +100/+200, respectivamente.
  Regra de coleta/recompensa não foi reescrita. A capacidade não corta saldo.
- [validado] Save pessoal e backup preservados por SHA-256:
  `00BFB02B578063CEE087C005D0965F25B3E28E107DD2D1AA44AB4ADF2AC35D2A`.
  Schema continua 46; não há novas propriedades persistentes.
- [parcial] Equipar arma/armadura pela ficha: seletor compartilhado, qualquer
  equipe (sem trocar a equipe ativa), antes/depois com delta assinado/colorido,
  confirmar/cancelar e atualização da ficha. Implementado/compilado;
  testes de domínio e PlayMode escritos, ainda não executados no Unity.
- [parcial] Revalidação de saldo de atributos, propriedade, associação à equipe
  e missão antes de confirmar; alerta de remoção automática da mão secundária.
  Prévia usa `Equip/Unequip` sobre cópias, nunca o herói do save ao cancelar.
- [parcial] Subtipo visível/destacado ao escolher categoria. Mesmas funções de
  categoria/subtipo/ordenação e IDs existentes, sem lógica de filtro paralela.
- [parcial] Aba Materiais: ingredientes ranqueados (pilhas por identidade),
  materiais de construção, suprimentos, essência, selos, núcleos e regeneração.
  Filtros tipo/rank/uso, limpar filtros e indicação de receita. Advento continua
  reservado; estoques gerais/ranqueados não são somados nem convertidos.
- [parcial] Ouro: cabeçalho clicável explica capacidade, excedente preservado,
  coleta bloqueada, produção aguardando espaço; atalho seleciona Arsenal/Oficina
  ou abre catálogo se ausentes. Benefício também mostrado na construção.
- [parcial] Mouse e toque têm os mesmos botões, sem hover/atalho obrigatório.
  Runner verifica raycast/oclusão e pointer IDs, mas ainda não executado.
- [pendente] V070DomainChecks, migração no Unity e golden P02; toda a suíte.
- [pendente] V070PlayModeChecks, comparação antes/depois e capturas reais nas
  resoluções do P00. Testes gráficos continuam suspensos a pedido do dono.
- [pendente] Build Windows com 0 erros/avisos. Não há executável novo certificado.
- [pendente] Android em aparelho/emulador e iOS [não validado em dispositivo].
- [pendente] Revisão humana das traduções EN em `Docs/Localization/REVIEW.csv`.

## Segurança e tentativas

A suíte sem gráficos iniciou quando o host caiu a 77%, mas foi encerrada pelo
watchdog a 81% de memória comprometida, após 29,54 s, ainda compilando scripts.
Não foi repetida nem tiveram seus limites relaxados. Evidência em
`HostChecks/20261001-155347-V070DomainChecks-RunBatch/`.

Primeira compilação isolada gerou DLL mas o runner perdeu o ExitCode (null).
Esse resultado não foi considerado sucesso. Corrigido o cache do handle no
runner, compilações isoladas posteriores retornaram explicitamente zero, com
memória do host dentro do limite. Não houve instalação de pacote/asset.

## Como testar em 5 passos (quando houver margem de memória)

1. Abra uma cópia do save no projeto; em Heróis abra a ficha de um integrante
   de outra equipe que não a ativa. Toque em Trocar arma.
2. Escolha equipamento, confira FOR/INT/VIT/AGI antes → depois; cancele, confira
   que nada mudou, repita e confirme. Repita com armadura; equipe ativa não muda.
3. Em Itens → Equipamentos, escolha Armas/Armaduras e toque em Subtipo para
   percorrer modelos; confirme que o botão fica claro/ativo.
4. Em Itens → Materiais, confira quantidades contra o save; filtre tipo, rank e
   uso. Limpe filtros para recuperar o estoque completo e consulte as receitas.
5. Toque no contador de ouro; veja a explicação e use Ir ao Arsenal/Oficina.
   Melhore a construção pelas regras normais e confira a capacidade. Com saldo
   acima dela, confirme que o ouro não desaparece e a produção aguarda espaço.

Runners: `Tools/CheckItemsData.ps1` (leve); `Tools/ValidateItemsDetails.ps1`
(suíte sequencial); flags `-IncludeUI` e `-BuildWindows` são opt-in e só devem
ser usadas após a suspensão gráfica ser revogada e a margem ser suficiente.
