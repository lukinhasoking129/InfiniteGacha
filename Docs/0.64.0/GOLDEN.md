# Alteração deliberada do golden — v0.64.0

O dono pediu remoção de slots e aplicação permanente de todos os feitos
desbloqueados. Portanto a simulação das **novas** missões com veteranos precisa
mudar: títulos antes não equipados agora fornecem efeitos. Preservar o mesmo
hash nesse cenário significaria não implementar o pedido.

`V064DomainChecks` usa coorte extrema declarada com todos os 30 desbloqueios,
andar 1/5/10, seeds 64401/64405/64410, 120 ticks de 0,05 s e retirada forçada
se ainda ativa. Para cada andar grava regras v1 (seleção antiga) e v2
(permanentes), trilha por tick, hash final e hash de reprodução. Replay é
gravado pela API real; reprodução começa do snapshot, não da campanha atual.

- `permanent-feats-golden.json`: primeiro candidato preservado, antes de
  tornar o gatilho de montaria reativo durante a missão. Não é o gate final.
- `permanent-feats-golden-final.json`: referência final utilizada pelo teste.
  Inclui o modificador condicional no snapshot. Não sobrescreve o primeiro.
- `../0.45.4/golden-baseline.json`: referência P02 original, **não alterada**;
  fixtures históricas sem feitos continuam reproduzindo seus hashes.

Mudanças esperadas em v2: todos os bônus desbloqueados, intensidades gerais
reduzidas, condição de montaria gravada. v1 mantém suas intensidades e seleção;
missões iniciadas/replays existentes não são reconstruídos pela regra v2.

O novo teste também expôs um erro de desserialização já presente: snapshots
nulos dos inimigos viravam objetos vazios, recebendo contadores de sangramento
durante playback. A normalização restaura a ausência, sem apagar snapshots
reais de heróis ou modificar o conteúdo persistido dos replays.

`RecordGoldenBatch` só registra quando o destino não existe; não integra
geração automática no runner de regressão. Qualquer futura divergência exige
revisão explícita de causa/escopo, nunca substituir a referência para obter PASS.
