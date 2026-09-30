# Regressão completa v0.63.0

Executada em 30/09/2026 com `Tools/ValidateVisualSlice.ps1 -Version 0.63.0`
num worktree isolado da branch `feat/kit-racas-montarias`. A Unity reimportou
os assets LFS locais; nenhum screenshot antigo modificado no checkout
principal foi sobrescrito.

Resultado final: **76/76 métodos com exit 0** em `suite-results.json`.
Os logs integrais permanecem no worktree de validação indicado pelos campos
`Log` do JSON; não foram copiados ao repositório porque incluem endereços de
rede e identificadores locais do Editor. O build Windows do worktree também
terminou com 0 erros e 0 avisos. O build do checkout principal foi repetido
separadamente.

A primeira passagem encontrou duas falhas de **teste**, não de regra:
`V055DomainChecks.Migration` supunha que o save pessoal ainda não tinha
WorldIdentity, e `V061DomainChecks.Migration` supunha que ainda não tinha
estado de dungeons. Esses testes foram alterados para fixtures seriadas de
versões anteriores; `-RetryFailed` repetiu os dois e ambos passaram.
Nenhuma regra de gameplay nem formato de save mudou nessa correção. O
SHA-256 do save pessoal e de seu backup foi verificado igual ao inicial.

Esta suíte é Editor/Windows e toque simulado; não substitui teste em Android
ou iOS reais. A meta P03 de FPS continua não certificada no hardware-alvo.
