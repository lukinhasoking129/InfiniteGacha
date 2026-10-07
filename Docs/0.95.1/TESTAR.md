# Cinco passos — v0.95.1

Use somente campanha isolada de QA (`-infiniteGachaValidation`), não heróis do
save pessoal: a ação é permanente. Estes passos nativos ainda estão pendentes.

1. Com margem de memória segura, rode `Tools/ValidateSynthesisPolish.ps1 -CaptureUI`.
   Para regressão completa/build, acrescente `-FullSuite -BuildWindows`. Se o
   guarda interromper, não repetir nas mesmas condições nem tratar como sucesso.
2. Abra Câmara de Síntese no fixture. Escolha diretamente receptor e material;
   confira retratos, classe, nível, equipe/função, molduras, destino e transferência.
   Não deve haver material automaticamente escolhido.
3. Confira deltas reais, EXP, chances e consequências. Expanda/recolha comparação
   completa e detalhes; consulte a ficha. Nada pode alterar campanha/RNG na consulta.
   Role a tela: o aviso de perda permanece no rodapé.
4. Revise e cancele. Reabra, espere soltar o gesto e confirme somente no fixture.
   Confira receptor, perda, atributos, nível, skills e consequências no resultado;
   pular animação não altera nada. Nova síntese deve limpar o material.
5. Teste PT/EN/pseudo, grade/lista e preferências; reabra ficha/resultado e alterne
   tamanhos/resoluções. Inspecione capturas e relatórios em Docs/0.95.1. Simulação
   por toque no Windows NÃO certifica Android/iOS, notch ou dispositivo real.
