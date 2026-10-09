# Teste em cinco passos

Use save isolado/QA; não sacrificar ou alterar a campanha pessoal para testes.

1. Abra a Loja pela Base. Confira cabeçalho único, saldo, ajuda/configurações,
   abas e destinatário. Troque de herói e abra/feche a ficha sem perder contexto.
2. Consulte Livros, use busca/categoria/ordenação e alterne grade/lista/tamanho.
   Limpar filtros aparece somente quando necessário; confira seleção e scroll.
3. Selecione Hipismo. Confira efeito, capacidade e custo. Comprar e ensinar
   abre revisão; Cancelar não cobra. Confirme uma vez e verifique aprendizado.
4. Em Presentes, consulte flores, estojo e ferramentas (ícones diferentes).
   Confira o aviso de recusa paga, destinatário e ouro antes/depois. Verifique
   resultado aceito/recusado em fixtures, sem prever a próxima oferta no save.
5. Teste mouse/teclado e toque, EN/pseudo/fonte150%, proporção ampla e tablet.
   Retorne à Base e reabra: preferências persistem, regras/desbloqueios iguais.

Runner: `Tools/ValidateCombatShopRemake.ps1 -Version 0.97.1 -FullSuite -CaptureUI -BuildWindows`.
Ele preserva relatórios antigos e usa os mesmos guardas80%/4GiB/5GiB. Não repetir
carga interrompida sem margem nova. Não certifica Android/iOS em aparelho.
Resultados efetivamente executados, limitações e paths estão em TESTES.md.
