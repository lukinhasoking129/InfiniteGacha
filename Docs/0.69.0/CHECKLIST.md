# Preparar — checklist v0.69.0

- [validado] Branch própria e tag de segurança da v0.68.0.
- [validado] Causa identificada: seletor anterior incluía todo inventário.
- [validado] 39 verificações leves de seleção/remoção/escopo de descanso
  usando fontes reais com doubles (não Unity). Ver `SUITE.md`.
- [validado] 17 chaves novas PT-BR/EN e sete funções traduzidas, sem pacote.
- [validado] Save pessoal e backup preservados; formato continua 46.
- [validado] Nenhum arquivo de arte protegida alterado.
- [parcial] Cinco abas e lista exclusiva da equipe selecionada integradas;
  linhas mostram nome, nível e função atribuída, não apenas classe.
- [parcial] Vazio bloqueia ações e oferece Heróis para formar a equipe.
  Troca/remoção fecha arsenal obsoleto; nenhuma inclusão automática.
- [parcial] Descanso na tela restrito à equipe; dia da base/eventos globais
  continuam existindo. Descanso global anterior mantido para outros fluxos.
- [parcial] Integração oficial com equipe enviada à Torre/dungeons revisada
  estaticamente e coberta por testes escritos, ainda sem executar em Unity.
- [pendente] Executar os 12 checks adicionais do harness de PartyManager
  (última tentativa barrada no preflight de memória).
- [pendente] Compilação Unity/runtime/Editor: tentativa C# interrompida
  pelo limite de 80% de commit; build Windows não foi iniciado.
- [pendente] V069DomainChecks, migração real em store isolado, toda suíte
  existente, 505+ checks e goldens/replays novamente executados.
- [pendente] PlayMode de troca de equipe, vazio e exclusão de livres;
  screenshots e aprovação de layout/legibilidade. Não há captura nova.
- [pendente] Mouse/toque em dispositivo, Android/iOS
  **[não validado em dispositivo]**.

## Como testar em 5 passos

1. Com margem de memória, rode `Tools/CheckPreparationTeamLightweight.ps1`;
   depois `Tools/ValidatePreparationTeam.ps1 -CoreOnly` em save isolado.
2. Em Preparar, selecione Equipe 1 e Equipe 2: confirme lista, nome do
   grupo e função por integrante. Anterior/próximo nunca mostra livres.
3. Escolha uma equipe vazia: aviso, ações bloqueadas e botão Heróis.
   Adicione alguém em Heróis e volte: somente ele deve aparecer.
4. Troque equipamento/descanso e confira que heróis de fora não receberam
   recuperação direta. Entre na Torre e dungeon com a seleção escolhida;
   missão ativa não permite trocar equipe. Especiais mantêm deploy adicional.
5. Quando autorizados os gráficos, use `-IncludeUI` para PlayMode/capturas,
   suíte integral sem CoreOnly e `-BuildWindows` para novo executável.
   Reinicie um save de teste e confira seleção/inventário/progresso intactos.

## Riscos conhecidos

O aceite visual e os critérios de PlayMode ainda não estão certificados.
A compilação completa não foi concluída. Não foi medida performance nem
provado o layout mobile desta tela; há controles legados no painel de
equipamento que não foram redesenhados neste escopo.
