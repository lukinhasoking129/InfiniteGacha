# v0.61.0 — Dungeons, viagens e farm automático

## Mudanças

- Masmorra semanal no andar 20, coleta/portal e recompensas melhores; diária
  após o 5. Rotações UTC, relógio injetável e gemas limitadas por período.
- Exploração autônoma por marco de dez andares: carteiras individuais, foco,
  duração ampliada por informação, resultados variáveis e relatório de retorno.
- Masmorras internas: tesouro, equipamento e Pedra de Advento persistida;
  reservada para uso futuro, sem efeito inventado.
- Farm periódico por grupo fixo enquanto outro joga a Torre; ofícios conservados,
  bloqueio de reutilização dos viajantes, limite de ausência e crédito idempotente.
- Morte em diária/semanal nova retorna à base, sem retirar morte permanente
  da Torre. Save 45; campanhas/replays antigos não são reequilibrados.
- Painel com abas Coleta, Exploração, Farm e Relatórios; mouse/toque.
- Layout de coleta determinístico separado da Torre: portal/depósitos livres,
  centro dentro do terreno e NavMesh nativo. Snapshots antigos não são alterados.
- Desvio lateral local para coletores frente a frente, sem remover colisão
  nem teleportar. Movimento histórico da Torre continua intocado.

## Arquivos e testes

`Assets/Scripts/Dungeons/*`, `NexusExpeditionUI.Dungeons.cs`, dados/localização
e testes `V061DomainChecks`/`V061PlayModeChecks`. Integrações cirúrgicas em
save, campanha, roster, treinamento, materiais e navegação. Inventário exato
e resultados em `Docs/0.61.0/FILES.md` e `VALIDATION.md`.

Validação: 1.211 checks de domínio e 12.675 por modo PC/TouchSim; NavMesh
nativo conclui 20/20 e recebe pelo botão real. Golden P02 preservado.
Golden econômico preservado (57.349 verificações). Suíte consolidada:
72 execuções aprovadas; build Windows com zero erros e zero avisos.
386 capturas PC/TouchSim, mais oito de regressão/Editor. CHECKLIST e VALIDATION
registram evidências e limites, sem certificação de FPS/aparelho.
O executável final também passou no smoke isolado de áudio/eventos.

## Limitações e riscos

Exploração é abstrata, sem câmera (conforme documento); não há regiões 3D
novas nesta entrega. EN gerado por IA/revisão humana pendente. Nomes antigos
de material/bioma podem permanecer PT-BR. High-water não impede fraude de
relógio para a frente. Gemas da Torre repetível preservadas: escassez global
não certificada. Android/iOS [não validado em dispositivo]. Arte e FPS final
dependem de trabalho/validação próprios. Nenhuma dependência nova.

## Como testar em cinco passos

1. Carregue cópia do save v0.60.0; confira moedas, heróis, equipes e replays.
2. Após o 5, abra Torre → Dungeons e Expedições; entre na diária e deposite.
3. Após o 20, entre na semanal; repita e confira o limite de gemas do período.
4. Na aba Farm envie um grupo; outro pode ir à Torre. Aguarde 15 min ou use
   o relógio injetável no runner isolado, sem alterar o relógio do computador.
5. Na Exploração escolha marco, grupo, foco, tempo e carteiras; ao retornar
   confira o relatório, saldo devolvido e possível Pedra de Advento.
