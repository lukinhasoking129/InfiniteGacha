# Auditoria de regressões de ambiente, sem alteração pelo REMAKE12

Data:15/10/2026. Pedido de investigação separado da ficha de equipamentos.
Não é autorização para apagar expectativas, regravar baselines ou substituir
arte protegida. Nenhuma mudança de gameplay é solicitada.

1. V1031DomainChecks.RunCurrentVersionBatch, HostChecks da0.111.0 em
   20261015-095737: após recuperar o input original por SHA256, o teste falha
   em `Assets/Resources/EnvironmentMeshyV103/Rocks/Rocks.fbx.meta`.
   Hash atual BA188B7163CF450A3F430B1044B548AF0E141DBAD64A2273E7E688CE67582D1E.
   LastWriteTime informado pelo filesystem:11/10/2026,02:30:31; isso sozinho
   não substitui uma baseline de execução equivalente. Investigar se é mudança
   legítima de importação posterior à retextura ou alteração indevida.
2. V103PlayModeChecks.RunCurrentVersionHeadlessBatch e RunTextureRevisionBatch
   falham na série geral com `Asset never presented: Wall`. Investigar o
   cenário/adapter e os resolutores atuais antes de atribuir ao renderer.

Evidências em Docs/0.111.0/regression-20261014-211705.json e HostChecks.
O remake não editou esses assets nem removeu os asserts. O teste de hash
continua FAIL, não convertido em PASS pela recuperação do input.
