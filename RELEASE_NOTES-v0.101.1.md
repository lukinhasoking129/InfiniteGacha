# v0.101.1 — Refino visual da ficha

Branch: feat/remake10-details-polish.

## Mudanças

Identidade reunida, retrato com mais presença na visão geral, seções
horizontais no PC e seletor direto em toque/área estreita. Ações junto ao
personagem; favorito explícito e bloqueado em consultas somente leitura.
Removidas legendas técnicas permanentes sem retirar informações de ausência
de retrato, modo3D atual ou contexto somente leitura.

Resumo em módulos responsivos: saúde/EXP com dados oficiais, condição mental
separada, atributos legíveis e equipamentos em células com ícone/slot/rank.
Menus de seção substituem ações redundantes de consultar cada resumo.
Detalhes continuam pelos fluxos existentes, sem equipar ao selecionar.
Estado mental reutiliza os rótulos localizados oficiais existentes; nenhuma
atualização de regras mentais na consulta.

Sem mudanças de regras, economia, equipes, RNG, replays, formato46, arte
protegida ou pacotes. Preferências anteriores mantidas na mesma chave.

## Arquivos

- HeroDetailsView.cs, HeroDetailsView.Sections.cs; novo Overview partial e
  HeroDetailsAdaptiveGrid.cs, com respectivos metas.
- Resources/Localization/HeroDetails PT-BR/EN; quatro rótulos novos.
- Editor/V101PlayModeChecks.cs: pasta versionada e checks de refino opcionais;
  novos V1011DomainChecks e V1011PlayModeChecks/metas.
- GachaUI.UiVersion, ProjectSettings.bundleVersion.
- Tools/ValidateTeamPreparationRemake.ps1: inclui os checks novos para0.101.1.
- README, Decisions, checklist visual e Docs/0.101.1.

## Validação e limites

Compilação C# final e build Windows aprovados com0 erros/0 avisos. Domínio da
ficha571+85.664, gráfico2.390 e headless510 asserções;26 capturas nativas.
Economia57.551 e golden aprovados; SHA256 pessoal idêntico após os testes.
Suíte completa134 métodos:122 PASS/12 FAIL, sem certificação integral.
Falhas, métricas, rodadas finais e limites em Docs/0.101.1/VALIDACAO.md.
Primeira captura detectou asserção inadequada durante preview3D explicitamente
aberto; teste de ausência de preview automático original permanece. Inspeção
visual também identificou distribuição flexível perdida na aplicação de
tipografia: corrigido sem alterar serviços de domínio.

Sem certificação Android/iOS, revisão humana EN ou ganho percentual de
performance. Matrizes/fluxos não executados serão marcados como pendentes.
Instruções em cinco passos: Docs/0.101.1/TESTAR.md.
