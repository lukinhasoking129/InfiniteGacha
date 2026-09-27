# P17 — Bíblia narrativa independente de mundo

Versão 0.55.0 / conteúdo schema 1 / Trilha B original. Nenhuma licença da obra
de referência foi apresentada. Os bancos novos não incluem seus personagens,
locais, facções ou eventos. Saves históricos não são renomeados retroativamente.

## Estrutura

O Mestre encontra pessoas cujas vidas foram interrompidas. Cada papel é um ID,
não uma celebridade com nome fixo. Nome, cultura, raça e lugares são resolvidos
na identidade persistida do mundo. O texto usa chaves PT-BR do P18, com EN
marcado para revisão humana. Arte e voz usam `role/<id>`, nunca o nome gerado.

## Papéis da primeira leva

| ID | Estrelas | Assinatura | Personalidade / arco individual |
| --- | --- | --- | --- |
| pathfinder | 3 | Cartógrafa de Fronteira | Curiosa; recuperar rotas sem reduzir refugiados a números. |
| oathguard | 3 | Guardião de Juramento | Disciplinado; lealdade às pessoas acima de uma coroa. |
| glassblade | 3 | Duelista do Vidro | Compassiva; vencer sem repetir a violência do passado. |
| tidewarden | 4 | Custódio de Rotas | Compassivo; compreender o custo de proteger uma cidade. |
| ironwitness | 4 | Vanguarda do Farol | Disciplinada; reconhecer sua responsabilidade na crise. |
| sigilreader | 4 | Leitor de Marcas | Curioso; perguntar quem controla a infraestrutura mágica. |
| crownless | 5 | Espadachim sem Coroa | Corajoso; liderança sem direito hereditário. |
| stormscribe | 5 | Escriba da Tempestade | Curiosa; reparar conhecimento que antes destruiu. |
| nightkeeper | 5 | Sentinela do Último Farol | Cautelosa; aceitar confiança sem abandonar vigilância. |
| dawnbearer | 6 | Portador do Horizonte | Disciplinado; repartir o peso da esperança. |
| weavermind | 6 | Tecelã de Pactos | Compassiva; ouvir memórias sem apropriar-se delas. |
| freevoyager | 6 | Navegante das Rotas Livres | Curioso; liberdade com responsabilidade coletiva. |

As assinaturas, atributos e slots constam de `named-roles-v1.json`. Faixa ★6
nunca entra nas tabelas de invocação atuais: os três templates dessa faixa
existem para autoria/inspeção e futura ligação ao avanço. Essa ligação não
está implementada nesta entrega. Não criar chances de ★6 para aparentar completude.
Os nove papéis ★3–5 participam do destaque por arco, após o sorteio de raridade.
Magos nomeados só substituem um resultado já mágico; não furam as regras do altar.

## Arco dos dez primeiros andares — Os Faróis Interrompidos

Uma cidade depende de canais e faróis alimentados por um pacto antigo. A
facção sorteada alterou os selos para monopolizar a água. Mapas incompletos,
depósitos secos e sinais contraditórios mostram que a crise é deliberada.
O panteão sorteado representa os compromissos públicos do reino, não uma cópia
das divindades da obra de referência.

1–3: primeiros vestígios e suspeita de sabotagem. 4–5: preparação para um
obstáculo e descoberta de sinais interrompidos. 6–8: responsabilidade coletiva
e conversa no Nexus. 9–10: união dos indícios e preservação da cidade.
Objetivos, clima e inimigos continuam sendo gerados pelos sistemas existentes;
a camada narrativa contextualiza os registros sem redesenhar a simulação.
Esta versão não replica o exército numerado/ponte da operação legada.

## Oito cenas e gatilhos

| Cena | Gatilho | Condição |
| --- | --- | --- |
| first-encounter | primeiro encontro nomeado | Uma vez por herói nomeado vivo. |
| arc-opening | retorno do andar 1 concluído | Uma vez no mundo. |
| broken-signal | retorno do andar 3 concluído | Após arc-opening. |
| before-barrier | preparação do andar 5 | Após arc-opening. |
| nexus-reflection | Nexus após andar 8 | Após broken-signal. |
| refusal | reação real de recusa | Fora de combate, uma vez por mundo. |
| arc-ending | retorno do andar 10 concluído | Após arc-opening. |
| named-farewell | morte de nomeado | Uma vez por herói morto; registra memorial. |

Duas linhas e duas escolhas por cena: escutar aumenta confiança/aprovação;
impor a decisão reduz ambas. Valores estão nos dados. Pular não muda esses
atributos. A escolha é um comando de domínio explícito, não efeito de um
assinante do barramento. Nenhuma cena pode liquidar recompensa, ressuscitar
herói ou consumir RNG da campanha.

O log e a linha ativa persistem. Reabrir/retomar não reaplica escolhas já feitas.
Morte registra nome resolvido, papel, seed visual, aparência, dia e andar.
Salão de Memórias ainda não existe: registro e acesso pelo log são a ponte,
não uma instalação ficticiamente concluída. `StoryLinePresented` oferece o slot
ao sistema de voz; esta versão não cria dublagem nem retratos exclusivos novos.

## Limites de autoria

- História específica desta entrega cobre andares 1–10; arcos 11–100 existentes
  não foram reescritos integralmente por mundo.
- As cenas compartilham estrutura/decisões; arcos pessoais completos são futuros.
- Biografias e texto usam os mesmos nomes da identidade. Aparência racial usa
  o kit/fallback já disponível; arte específica por papel depende do agente gráfico.
- Testes de cena usam campanhas controladas; não equivalem a playtest humano
  de uma campanha inteira até o andar 10.
