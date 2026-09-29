# v0.60.0 — Progressão, Conversão e treino

Evidências de 29/09/2026 em `VALIDATION.md`, `suite-results.json` e `REVIEW.html`.

- [validado] Checkpoint `checkpoint/progression-before-v060-20260928` em `cf8bd6c`; branch `feat/hero-progression-v060`. Nenhum save pessoal usado como saída.
- [validado] Câmara de Conversão em dados; anexo conectado à Síntese, confirmação explícita, favoritos/equipes/equipamentos protegidos, conversão irreversível.
- [validado] Pedra do Espírito básica e receita da Pedra de Evolução Intermediária. ★2→★3 consome o catalisador correto sem resetar nível.
- [validado] Três opções de classe, adiar, alteração determinística posterior, persistência e efeito real na curva/combate. Função da equipe não é classe.
- [validado] Calibração ★1 nv.9 e ★2 forte nv.15 partindo de níveis anteriores; EXP 120, limites 10/20/99. A distribuição de sete habilidades é uma fixture autorada, não uma garantia de invocação.
- [validado] Treino de armas/guarda/mobilidade usa suprimentos e não EXP; treino físico solo com conclusão persistida, pesos e penalidade por excesso de força.
- [validado] Instrutor/campo de duelo nv.3; bônus de prática, consentimento do duelo, bloqueio de cura acelerada no Campo, inclusive condicionamento autônomo.
- [validado] Eventos de nova habilidade e combinação com identificação final; fontes assimiladas não ficam na lista.
- [validado] PlayMode por ponteiro de mouse e toque simulado: 8.718 verificações por modo; 272 capturas reais, PT/EN/pseudo-loc em dez resoluções. Três classes legíveis em 1280×720; confirmação, instrutor e avisos revisados visualmente. Rolagem do runner é programática, não prova de gesto em aparelho.
- [validado] Suíte inteira: 69 execuções, nenhuma falha. Golden P02 dos andares 1/2/5/10/20 e replays idênticos. Bot FTUE da nova coorte: 35 checks, 1.481 ticks, andares 1–4. Não reproduziu separadamente os novos replays desse bot.
- [validado] Migração em clones somente-leitura; hashes do save pessoal e backup continuam idênticos após a suíte. Envelope 43→44, sem perda de progresso.
- [validado] Build Windows final: sucesso, 0 erros, 0 avisos, 129.389.511 bytes. Após restauração mecânica dos fins de linha, P02/V060 foram repetidos; gate econômico renovado (57.349 checks) e build repetido sem relaxar critérios. Um build intermediário foi corretamente bloqueado por relatório de fontes desatualizado; histórico em `VALIDATION.md`.
- [parcial] Curvas futuras mudam para a nova coorte; atributos/EXP/classes previamente obtidos não são recalculados. Não certificado balanceamento 1–100 da coorte nova.
- [parcial] Arte da Câmara/campo de duelo/animação de instrutor: integração usa a apresentação existente; acabamento solicitado em `Docs/Requests/progression-v060-graphics.md`.
- [parcial] EN por IA; revisão humana pendente. Nomes de classes/habilidades procedurais preexistentes ainda têm segmentos PT-BR.
- [parcial] Benchmark curto do Editor executado; custo ainda alto (Nexus de 12: mediana 95,2 ms; combate 10×20: 92,7–101,8 ms). GPU indisponível no contador. Não certifica 60 FPS no executável/hardware mínimo; não houve sessão de uma hora nesta versão.
- [pendente] Preguiça/fear loop por ausência de síntese: não foi implementado neste pacote de tarefas; há consequências mentais da síntese, mas não equivalem à regra completa.
- [pendente] Android/iOS [não validado em dispositivo]. TouchSim e proporções móveis no Windows não substituem aparelhos.

Formato externo do save sobe 43→44 para que binários anteriores não regravem
e descartem os novos tipos de materiais. Esquema de progressão é 1; snapshots
históricos permanecem com suas regras. Novas regras não são retrofits de replays.

## Como testar em cinco passos

1. Carregue uma cópia de campanha v0.59.0. Confira moedas, equipes, nível/EXP dos ★2, equipamentos e replays.
2. Conecte a Câmara de Conversão à Síntese/anexo conectado. Remova um herói não favorito de todas as equipes e desequipe seus itens. Converta com confirmação.
3. No Salão do Avanço, sintetize Vento+Fogo+Água de baixo nível; combine Pedra de Avanço + Espírito. Avance ★2 nv.20 com os custos restantes atendidos.
4. Escolha uma das três classes ou adie; após dias da campanha, opções podem mudar. Confira que o nível continua 20 e a função da equipe não muda.
5. No Campo nv.3, designe instrutor e selecione alunos; treine armas em grupo, depois físico com um aluno. Confira aviso de habilidade/combinação e confirmação do duelo. Runner: `Tools/ValidateVisualSlice.ps1 -Version 0.60.0`.
