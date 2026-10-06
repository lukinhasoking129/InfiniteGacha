# v0.88.0 — filtro de equipamentos por família

- [validado] Diagnóstico: o ciclo usava 56 armas específicas e 22 armaduras específicas.
- [validado] Checkpoint `checkpoint-pre-v0880-equipment-family-filter` e branch `feat/equipment-family-filter`; alterações preexistentes preservadas.
- [validado] Linha de base: GachaDomainChecks passou antes da alteração (ver HostChecks).
- [validado] Ciclo por 11 WeaponFamily e 11 ArmorFamily + TODOS. Tipos/IDs específicos preservados; 2.076 checks de domínio e 148 de PlayMode sem GPU.
- [parcial] Rótulos PT-BR/EN; tradução inglesa aguardando revisão humana.
- [validado] Reteste gráfico PASS 323; 16 capturas reais, todas as famílias de armas, variações da mesma família, armadura e detalhes específicos.
- [validado] Golden/replays P02 idênticos; P21 57.552 checks, hash determinístico inalterado; Windows 0 erros/avisos no BuildReport.
- [validado] 82 métodos headless existentes/novos aprovados; nenhuma falha de regras. Histórico da tentativa gráfica inicial preservado em HostChecks.
- [validado] Save, backup pessoais e baseline golden com SHA256 idêntico ao início; nenhum reset/migração de formato.
- [pendente] Android/iOS [não validado em dispositivo]. Não reativada a suíte gráfica global; apenas capturas deste pedido.
- [pendente] Playtest manual prolongado do executável e certificação de desempenho/dispositivos; sem contadores novos ou alegação de FPS.

## Testar em 5 passos

1. Abra Itens → Equipamentos, com diferentes armas no estoque.
2. Escolha CATEGORIA: ARMAS; toque/clique em SUBTIPO até ESPADA.
3. Confira katana, espada curta e demais espadas juntas; DETALHES mantém o tipo específico.
4. Percorra 11 famílias até TODOS; troque para ARMADURAS, que reinicia em TODOS e agrupa por família.
5. Em Preparar, teste Chakram como ARMA GUARDADA e a recusa de arco longo; regras e mensagens permanecem iguais.
