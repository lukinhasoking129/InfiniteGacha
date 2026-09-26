# P23 — checklist v0.51.0

Evidências: `suite-results.json`, `final-pass.json`, `TESTES.md` e `REVIEW.html`.
Nada nesta lista certifica acabamento comercial ou aparelho não disponível.

## Cerimônia

- [parcial] Portal original em composição UI, câmera real de preview/dolly,
  silhueta, suspense por raridade e carta girando. Não existe percurso 3D pelo
  Altar físico no Nexus; requer integração com arte do proprietário.
- [validado] Próximo/Pular tudo, fileira x10, melhor resultado e vínculo.
- [validado] Frente fixa, retrato clicável e verso 3D com lifecycle próprio.
- [validado] Molduras originais pelas faixas corretas de estrelas, sem perder
  desenho dentro da máscara da lista rolável.
- [parcial] Áudio/VFX respondem a eventos; hook P12 disponível. Som final,
  poses e composição artística precisam aprovação humana.
- [validado] Reduzir movimento/flashes sem flashes de tela cheia.

## Regras, transparência e coleção

- [validado] Custos Comum 250 ouro, Avançado 500 gemas, Premium 1000 gemas;
  garantia compartilhada 300 e x10 comum com pelo menos ★2 preservados.
- [validado] Magia proibida no Comum; probabilidades avançada/premium existentes.
- [validado] Probabilidades calculadas das regras reais e nível do Altar.
- [validado] Histórico limitado a 100, incluindo tipo, nome/classe/origem,
  raridade, vínculo, pity após pull e identidade de destaque.
- [validado] Banner nomeado por dados, rotação por arco, chance condicional
  somente na raridade correspondente. Três identidades ciclam nos demais arcos.
- [parcial] Álbum de heróis vistos e equipamentos/materiais raros, com filtros.
  Silhuetas para identidades de destaque não obtidas. Não enumera previamente
  todos os heróis possíveis do gerador procedural; apresentação é lista.
- [validado] Projeção de gemas/pulls por hora por script, com hipóteses explícitas;
  não confundir com telemetria ou primeira sessão do tutorial.
- [pendente] Recompensas de gemas por conquistas: inexistentes no código atual,
  contribuição zero na projeção, sem ajustar economia silenciosamente.

## Segurança e evidência

- [validado] Branch `feat/summon-ceremony-p23`; checkpoint
  `checkpoint/p23-before-summon-v050` em `804fd29`.
- [validado] Save v41, listas aditivas, contador preservado; migração lê save
  anterior sem gravá-lo. Histórico antigo não reconstruído.
- [validado] Determinismo com/sem assinantes e skip; golden P02 idêntico.
- [validado] Suíte completa 42/42 após corrigir os dois testes visuais novos;
  passagem final 5/5, com 34 checks P23 incluindo evolução da entrada do álbum.
  Build Windows 0 erros/0 avisos.
- [validado] Capturas por estrela/etapa, PC e TouchSim; ★6–7 são fixtures.
- [validado] Auditoria de textos e botões das telas novas. Não certifica todas
  as telas/idiomas/fontes do jogo.
- [validado] Sem pacotes/downloads externos e sem edição de arte protegida.
- [validado] Executável Windows: smoke de seis cenários e três retornos,
  sem exceções no log do runner. Não é certificação de FPS.
- [validado] APK/AAB Android compilados IL2CPP/ARM64/ASTC, 0 erros/0 avisos.
- [pendente] Android em aparelho/emulador; iOS **[não validado em dispositivo]**.
- [pendente] Performance/háptico/áudio perceptivo e tamanho físico dp/pt.

Instruções em cinco passos e relação de arquivos: release notes da versão.
