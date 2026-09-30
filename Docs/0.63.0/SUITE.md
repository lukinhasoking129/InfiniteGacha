# Regressão completa v0.63.0

Executada em 30/09/2026 com `Tools/ValidateVisualSlice.ps1 -Version 0.63.0`
num worktree isolado da branch `feat/kit-racas-montarias`. A Unity reimportou
os assets LFS locais; nenhum screenshot antigo modificado no checkout
principal foi sobrescrito.

Resultado da repetição interrompida pela tela azul: **27 métodos com exit 0,
1 falha operacional e 48 entradas ainda não concluídas**, de 76 previstas.
`suite-results.json` contém somente entradas que terminaram. O teste
`V043PlayModeChecks` estava ativo no último log, sem resultado conclusivo.
Isso indica o ponto da interrupção, não a causa da tela azul.

A rodada anterior terminou com 76/76, mas foi rejeitada como evidência final
ao descobrir que 21 prefabs gerados não estavam no commit usado pelo
worktree. Seu resultado foi preservado em
`rejected-suite-results-before-prefabs.json`. Os prefabs foram incluídos no
commit `f17b7c5`; a cobertura estrita passou no checkout isolado tanto numa
execução própria quanto na repetição da suíte: 3.000/3.000 a pé e 600/600
montados, checksum `1738411824`.

Os logs integrais permanecem no worktree de validação indicado pelos campos
`Log` do JSON. Não entram no repositório porque incluem identificadores
locais do Editor. O build válido do checkout principal incluiu os prefabs
presentes ali e terminou com 0 erros e 0 avisos. O build anterior do worktree
sem esses prefabs não certifica os novos assets.

A primeira passagem encontrou duas falhas de **teste**, não de regra:
`V055DomainChecks.Migration` supunha que o save pessoal ainda não tinha
WorldIdentity, e `V061DomainChecks.Migration` supunha que ainda não tinha
estado de dungeons. Esses testes foram alterados para fixtures seriadas de
versões anteriores; `-RetryFailed` repetiu os dois e ambos passaram.
Nenhuma regra de gameplay nem formato de save mudou nessa correção. O
SHA-256 do save pessoal e de seu backup foi verificado igual ao inicial,
inclusive após a reinicialização do Windows.

A retomada usa `Tools/InvokeGuardedUnityCheck.ps1`, uma verificação por vez,
sem repetição automática. Estado e limites estão em `HOST_STABILITY.md`;
resultados e amostras de memória ficam em `HostChecks/`. Uma execução
interrompida pelo limite não conta como aprovação de teste.

Após a queda, V055 (2.520 verificações), V061 (1.207) e golden master
(5 andares/replays, 10 entradas e 188 golpes) passaram sem renderização.
Essas execuções limitadas têm resultados separados em `HostChecks/`; o
`suite-results.json` conserva a rodada interrompida para não confundir
as duas evidências. Nenhum stress test foi repetido nessa retomada.

Esta suíte é Editor/Windows e toque simulado; não substitui teste em Android
ou iOS reais. A meta P03 de FPS continua não certificada no hardware-alvo.
