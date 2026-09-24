# v0.44.3 — Correção da empunhadura invertida

O cabo já cruzava a mão, mas a guarda e a ponta saíam pelo lado do dedo mínimo.
A orientação estava invertida nas lâminas. Os sinais da rotação foram corrigidos
nas duas mãos, preservando o esqueleto e sem espelhar a malha da mão.
O punho em repouso também foi alinhado para que a lâmina aponte para a frente,
em vez de cruzar para dentro do torso.

`ModularGripChecks` verifica que a lâmina sai pelo lado do indicador/polegar:
576 amostras, duas anatomias, duas mãos, três tamanhos de lâmina e quatro
movimentos (idle, caminhada, ataque, defesa). O teste anterior verificava
posição do cabo e fechamento dos dedos, mas não o lado anatômico de saída.

Capturas ampliadas reais, frente e trás: `Docs/Visual-v044/Grip/`.
Galeria atualizada: `Docs/Visual-v044/REVIEW.html`.
Não foi expandido o catálogo nem alterada a lógica de gameplay neste hotfix.
Fontes Blender e FBX são os mesmos da v0.44.2; a correção é na apresentação
da Unity. Save, backup e ZIPs anteriores foram preservados.

## Próxima etapa proposta

1. Separar torso/pernas/acessórios em módulos e produzir os conjuntos civis
   e de combate restantes, com leitura de profissão e raridade.
2. Expandir armaduras leves/médias/pesadas e as famílias de lança, machado e
   martelo; cada peça acompanhada de pose, encaixe e teste de movimento.
3. Polir animações por arma, transições e contato dos pés com terreno; validar
   as trocas no Nexus, cartas e combate.
4. Otimizar o catálogo completo e medir batalhas representativas antes de
   decidir a migração global de pipeline.

A correção de orientação não certifica ausência de toda interseção dos dedos
com todos os equipamentos/poses. Catálogo completo, acabamento comercial e
meta de desempenho permanecem pendentes conforme a checklist.
