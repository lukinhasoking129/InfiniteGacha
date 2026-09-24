# Checklist da auditoria atômica

Base executável: v0.45.3. Este checklist documenta **somente a auditoria**; não substitui `Docs/0.45.3/CHECKLIST.md`.

- [validado] DOCX encontrado, texto do corpo e imagens embutidas inspecionados; hash registrado em `CONFORMIDADE.md`.
- [validado] 315 IDs sequenciais e únicos `R-001`–`R-315`, agrupados em A–L; quatro estados e colunas solicitadas presentes no CSV.
- [validado] Todos os caminhos C# e números de linha citados na coluna evidência existem na branch; nomes dos arquivos de teste citados foram conferidos.
- [validado] Busca por nomes exatos e sinônimos dos recursos específicos registrada no resumo e na matriz.
- [validado] Contagem de linhas dos maiores arquivos e busca heurística de literais em português registradas.
- [validado] Vinte lacunas/contradições do documento possuem proposta espelhada em `Docs/Decisions.md`, sem aprovação presumida.
- [validado] Nenhum script de jogo, save, prefab, material ou cena alterado pela auditoria.
- [parcial] Cobertura de testes: a matriz aponta testes existentes e marca `sem teste específico` onde necessário; não se executou Play Mode agora.
- [pendente] Executar novamente suíte Unity completa, build Windows e teste Android quando houver próxima mudança de implementação. O resultado histórico v0.45.3 está em `Docs/0.45.3/suite-results.json`.
- [pendente] Capturas novas de UI/gameplay: não aplicáveis a uma auditoria estática e não foram produzidas. Capturas históricas estão em `Docs/0.45.3/Windows-Smoke-r1/`; não foram usadas para declarar aceite visual atual.
- [pendente] Decisão do dono para DL-01–DL-20 antes de qualquer migração ou implementação das revisões conflitantes.

## Como conferir em cinco passos

1. Compare o SHA256 do DOCX com o valor de `CONFORMIDADE.md`.
2. Abra `CONFORMIDADE.csv` e filtre por `bloco`, `estado` ou `prioridade sugerida`.
3. Abra a linha `arquivo:linha` da evidência e o teste associado; se estiver `sem teste específico`, não presuma cobertura.
4. Leia o resumo e a lista de confirmações específicas em `CONFORMIDADE.md`.
5. Decida cada DL em `DOCUMENTO_LACUNAS.md`; só então converter propostas em backlog de implementação.
