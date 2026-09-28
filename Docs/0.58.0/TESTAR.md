# Testar v0.58.0 em cinco passos

Use uma sessão isolada para testar vitória **e derrota**. O modo de teste com
recursos infinitos não torna a morte reversível.

1. Com o Editor fechado e sem um runner usando o projeto, abra Unity 2022.3.62f3
   com os argumentos `-projectPath "<pasta do projeto>" -infiniteGachaValidation`.
   Selecione **Infinite Gacha → Validation → v058 → Floor 20 — isolated manual scene**.
   O menu cria/abre `Assets/Scenes/Tower20Review.unity`, entra em Play e injeta
   três equipes preparadas. Gravações na campanha pessoal ficam bloqueadas.
2. Confira o dossiê e os três grupos de cinco; inicie a missão e aceite o
   briefing. A primeira equipe enfrenta o guardião imune. A segunda pode entrar
   após 12 segundos **ou** 15 golpes bloqueados; a terceira, após 30 segundos
   **ou** a captura do primeiro selo. Os botões mostram a disponibilidade.
3. Envie as reservas. No automático, grupo 2 ocupa o selo esquerdo; grupo 3
   divide sustentação e estátua divina. Em 60% HP o segundo selo também passa
   a sustentar a imunidade; em 25% os golpes do chefe aceleram. Inimigos podem
   retomar os pontos. Manual e troca de foco continuam disponíveis para os
   heróis enviados; quem está em reserva não anda, gasta energia ou recebe dano.
4. Domine a estátua divina e use **Abençoar armas**. Arraste por cinco nós, ou
   toque neles na ordem mostrada. Erro reinicia. O buff dura 18 s e aumenta
   dano em 65%, sem atravessar imunidade; pode repetir após 24 s do último uso.
   Vença, retorne ao Nexus e selecione o andar 20 novamente: custa uma pedra,
   mantém o chefe e paga a mesma recompensa base. O marco só dá pedras uma vez.
5. Confira a gravação no arquivo de replays. Pedidos de observação de herói
   em chefe consomem uma pedra; observação diagnóstica pelo Mestre não consome
   nem dá recompensa. Reinicie a fixture para testar derrota: todos os quinze
   mobilizados morrem, **inclusive reservas**. Para testar veneno, use a fórmula
   **Veneno de revestimento** na alquimia existente e equipe a dose na Preparação.

## Na campanha normal

Conclua o 19, melhore a Praça/Centro para nível 2 e organize quinze heróis
vivos, com fadiga abaixo de 80 e consentimento. Selecione as três equipes na
Torre. O modo DEMO continua até o 10: o andar 20 só está na versão completa.
O chefe é resolvido pelo seed do save, não pela força do grupo.

## Limites da evidência

Os testes de interface usam render e raycast reais do Unity, com entrada por
ponteiro/toque simulado. Não representam teste físico Android/iOS. A cena
permite avaliação manual, mas aprovação por playtest humano ainda é pendente.
O chefe usa arte provisória das famílias existentes; a entrega não certifica
acabamento artístico exclusivo nem a progressão inteira do 1 ao 100.
