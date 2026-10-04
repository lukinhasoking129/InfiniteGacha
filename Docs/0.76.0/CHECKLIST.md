# Checklist — v0.76.0 / retorno offline

## Entrega

- [validado] Branch feat/offline-return-loop, checkpoint-pre-v076-offline-return
  no commit a47a08e; arquivos/ZIPs/checkpoints anteriores não substituídos.
- [validado] Entrega recuperável em checkpoint-v076-offline-return (8cc363e),
  com código, dados, fontes, testes, capturas e relatórios da versão.
- [validado] Agenda diária/semanal após andar 5 e tutorial; duas metas de cada
  período sorteadas por seed do mundo/data UTC. Contrato existente passa a
  renovar por UTC para contas com o novo módulo, não por apertar Descansar.
- [validado] Semana UTC começa segunda; login com recolhimento explícito,
  sequência de sete visitas, uma recompensa por data; falha de capacidade
  não consome direito de recolher. Não requer servidor ou rede.
- [validado] Relógio IDungeonClock injetável; volta do relógio não cria
  direitos novos; missão que cruza meia-noite não paga as metas do novo dia.
- [validado] Nexus mostra próximo especial, construção disponível e herói
  mais perto do avanço; painel é ocultado durante tutorial/combate/overlays.
- [validado] Códice reutiliza o journal e reúne heróis, monstros, materiais,
  andares, feitos e equipamentos; cinco marcos com recolhimento único.
- [validado] Evento de exemplo ativo nos andares 5–10, três vitórias nessa
  faixa, recompensa única; concluído ainda pode ser recolhido após o arco.
- [validado] Catálogo JSON versionado, validado também antes de build:
  IDs, referências de idioma, gatilhos, faixas, recompensas e bancos.
- [validado] Telemetria local opt-in, desligada inicialmente, limite 2.000
  linhas, nenhum identificador/nome/rede; etapas FTUE, progresso, mortes,
  gasto de gemas. Revogar apaga o ledger, não os CSVs já exportados.
- [validado] CSV UTF-8 com escape e neutralização de fórmulas; novo arquivo
  por exportação, gravação temporária e rename; acesso por mouse/toque.
- [validado] Projeção consome relatórios P21: recorrência adicional máxima
  de 100 gemas/28 visitas; 3,43–4,89% dos ganhos brutos dos cenários publicados.
- [validado] Domínio PASS 91; PlayMode sem GPU PASS 27; PlayMode gráfico
  PASS 1.796, 40 capturas novas em cinco resoluções/idiomas.
- [validado] 51 métodos de teste distintos aprovados (50 headless + gráfico
  específico), incluindo 505 e P21 PASS 57.552; goldens idênticos.
- [validado] Build Windows aprovado pelo gate estrito: 0 erros/0 avisos,
  307.101.591 bytes. Executável e evidência em TESTES.md/build-result.txt.
- [validado] Hash final do save pessoal e backup igual ao inicial; nenhuma
  escrita nesses arquivos. Formato 46 mantido.

## Limites honestos

- [parcial] Rotação offline resiste ao relógio voltando para trás, não a
  avançar arbitrariamente a data, restauração de backup antigo ou edição
  manual do save. Não há promessa de anti-cheat sem servidor.
- [parcial] Códice migra o que o save já conhece; não inventa descobertas
  de monstros mortos antes de existir registro. Tipos observados na entrada
  e no encerramento; não é uma câmera onisciente da missão.
- [parcial] Texto PT/EN e pseudo-loc das telas novas coberto; descrições
  antigas do journal mantidas. Traduções EN aguardam revisão humana.
- [não validado em dispositivo] Android/iOS: sem aparelhos/emulador/Mac.
  Safe area existente reutilizada; proporções em Windows não provam dp/pt,
  barra de gestos, interrupções ou compartilhar arquivo no sistema móvel.
- [pendente] Teste humano de retenção/tempo de sessão, soak e FPS do player.
  Nenhuma métrica de amanhã real, temperatura ou taxa de retorno inventada.

## Como testar em cinco passos

1. Abra o projeto/build atual com uma campanha após o tutorial e andar 5.
   No Nexus confira as três metas e toque/clique em AGENDA · CÓDICE.
2. Em Missões, recolha a visita e conclua uma meta indicada; alterne para
   semanais. Confira valores e que não há recolhimento repetido.
3. No Códice alterne categorias, veja as descobertas; em Eventos veja
   Suprimentos da travessia ativo somente na faixa 5–10.
4. Em Dados locais ative o registro, faça uma ação e exporte CSV. O arquivo
   fica em Exports dentro dos dados persistentes; desativar limpa o ledger.
5. Para datas/saves isolados sem mexer no relógio do PC, execute
   Tools/ValidateReturnLoop.ps1 e Tools/ProjectReturnBudget.ps1. A opção
   -CaptureUI é específica destas telas e mantém o watchdog de memória.
