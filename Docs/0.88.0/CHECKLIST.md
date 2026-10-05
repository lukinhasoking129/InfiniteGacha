# v0.88.0 — filtro de equipamentos por família

- [validado] Diagnóstico: o ciclo usava 56 armas específicas e 22 armaduras específicas.
- [validado] Checkpoint `checkpoint-pre-v0880-equipment-family-filter` e branch `feat/equipment-family-filter`; alterações preexistentes preservadas.
- [validado] Linha de base: GachaDomainChecks passou antes da alteração (ver HostChecks).
- [parcial] Ciclo por 11 WeaponFamily e 11 ArmorFamily + TODOS. Tipos/IDs específicos preservados.
- [parcial] Rótulos PT-BR/EN; tradução inglesa aguardando revisão humana.
- [pendente] Testes novos de domínio/PlayMode e capturas reais do filtro.
- [pendente] Suíte headless existente, golden/replays P02, P21 e build Windows.
- [pendente] Android/iOS [não validado em dispositivo]. Não reativada a suíte gráfica global; apenas capturas deste pedido.

## Testar em 5 passos

1. Abra Itens → Equipamentos, com diferentes armas no estoque.
2. Escolha CATEGORIA: ARMAS; toque/clique em SUBTIPO até ESPADA.
3. Confira katana, espada curta e demais espadas juntas; DETALHES mantém o tipo específico.
4. Percorra 11 famílias até TODOS; troque para ARMADURAS, que reinicia em TODOS e agrupa por família.
5. Em Preparar, teste Chakram como ARMA GUARDADA e a recusa de arco longo; regras e mensagens permanecem iguais.
