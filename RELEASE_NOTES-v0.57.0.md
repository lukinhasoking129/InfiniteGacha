# v0.57.0 — Morte permanente e Salão de Memórias

## Mudanças

- Regras de mortalidade v1: causa de morte preservada, relógio de esvaimento sem renovação em reload, restrições éticas de alvo, perda de empunhadura e consequências de luto.
- Salão de Memórias comprado/posicionado pelo catálogo existente. Arquivo filtrável/paginado, registro de causa/data/andar/equipe, retrato fixo e preview do modelo histórico, relíquia determinística, homenagem e espólio.
- Equipamentos, bolsa e doses não usadas de mortos ficam em custódia. Um sobrevivente ou o Salão permite o recolhimento; aniquilação impede a recuperação. Itens não equipados continuam no estoque.
- Morte de colegas afeta sanidade na luta e trauma/aprovação no retorno; amigos que ficaram na base também reagem. Pressão pode gerar pedido de afastamento. Tolerância cresce em crises; Compostura e Resistência à Dor têm efeitos reais.
- Aviso de quase-morte mostra o prazo lógico. A interface não pausa, cura ou resgata o herói.
- Corpo restaurado automaticamente apenas para sobreviventes que chegaram a tempo; mortos nunca são restaurados. Falha especial continua matando todos os membros enviados.

## Persistência e determinismo

Formato 41 → 42 necessário para custódia dos itens: um executável antigo não pode ignorar o espólio e recriar equipamentos. Saves antigos migram sem apagar recursos, heróis, equipes, Torre ou replays. Mortos anteriores ganham arquivo legado sem confiscar retroativamente seus itens, nem inventar data desconhecida.

Expedições/replays anteriores permanecem na versão de regras 0; novas expedições usam versão 1. Campos novos são excluídos somente do checksum legado. Goldens históricos não foram regravados. A coorte P19/v056 fica explicitamente fixada nas regras antigas; os novos testes verificam a mortalidade v1 separadamente.

## Arquivos e testes

Código principal novo em `Assets/Scripts/Mortality/`, `NexusWorldView.Memorial.cs`, `NexusFacilitiesUI.Memorial.cs`; testes `V057DomainChecks*` e `V057PlayModeChecks*`.
Alterações cirúrgicas na simulação/CampaignRules, save, navegação, apresentação, áudio, localização e catálogo de construções. Manifesto completo em `Docs/0.57.0/FILES.md`.

Validação final: 58 execuções aprovadas, incluindo as 505 verificações-base, 73 de mortalidade, 680 de memorial por provedor (PC/toque) e 57.349 da coorte econômica histórica. Goldens/replays anteriores permaneceram idênticos. FTUE por ponteiro aprovado (1.066 PC/1.070 toque); FTUE headless v1 aprovado (35).

Build Windows com 0 erros e 0 avisos. Runner no executável também completado, com capturas e trocas de equipamentos. Saves pessoais e backup conservam seus SHA256 originais. Relatório detalhado, metodologia e limitações em `Docs/0.57.0/VALIDACAO.md` e `CHECKLIST.md`.

O bot de tutorial foi corrigido para aguardar o redesenho da lista, restaurar a função original após testar sua alteração e não acionar o botão da etapa social como se ainda fosse descanso no treino. Nenhuma vitória ou habilidade foi injetada; as regras e o RNG da campanha não foram ajustados para fazer o teste passar.

## Limitações

- Desmembramento gráfico e malhas dedicadas para cada relíquia não produzidos; regras mecânicas e registro persistente implementados. Nenhum arquivo protegido de arte/personagem alterado.
- Uma lesão grave registrada por unidade na missão, mantendo o modelo existente; não é um sistema cirúrgico multilesão por osso.
- Restrições éticas usam categorias humanas/animais disponíveis; não há negociação dinâmica para cada espécie.
- Não certificado em Android/iOS físico; não foram inventadas métricas de hardware.
- Meta de FPS não certificada: Intel UHD disponível, render offscreen medido e contador GPU indisponível; veja CSV do executável. Esta entrega não corrige o custo visual elevado nem certifica sessões de uma hora.
- Problemas de progressão/economia registrados na v0.56.0 não são resolvidos por este escopo.

## Como testar em cinco passos

1. Abra o projeto/cena `GachaDemo`; continue uma **cópia** de campanha antiga para conferir recursos, equipes e replays.
2. No Nexus, Construir → Salão de Memórias. Posicione, selecione e abra sua função; melhorias aumentam o pequeno conforto da primeira homenagem.
3. Entre em uma missão: observe sangramento, estado crítico e contagem regressiva. Terminar a tempo restaura o sobrevivente; esgotar o prazo ou ferimento fatal mata definitivamente.
4. Retorne com sobreviventes, abra o memorial, filtre, vire retrato/modelo e recolha espólio. Repita depois de aniquilação: itens equipados devem constar como perdidos.
5. Examine trauma/aprovação/pedido de afastamento dos colegas, preste homenagem e reabra o save; o registro e a morte devem permanecer, sem duplicar itens.
