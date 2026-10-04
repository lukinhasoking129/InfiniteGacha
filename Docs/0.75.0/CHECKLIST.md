# Checklist — v0.75.0

- [validado] Branch `feat/summon-coherence`, segurança no tag
  `checkpoint-pre-v075-summon-coherence` (e73e6ad); baseline 505 e P02 passaram.
- [validado] Auditoria da ordem e causas em GERACAO.md; classificação após
  magia/civil/banner/equipamento, mantendo classe diferente de função.
- [validado] Coerência por perfil em JSON, com referências à taxonomia;
  mago sem machado/esgrima, guarda sem cajado, civil preserva seu ofício.
- [validado] Todas as decisões adicionais em RNG local; mesmas rolagens de
  raridade, garantia, quantidade de habilidades e quantidade de itens.
- [validado] Primeira medição de 30.000 pulls novos sem incoerências, com
  comparação pareada; inclui mundos antigos e gerados e banners nomeados.
- [validado] Casos dos seis perfis em ★1–5 e doze papéis em três mundos;
  soma dos pontos preservada, sem item de entrada para ★1.
- [validado] 48 métodos de regressão headless passaram; baseline 505,
  V075 domínio 33.750, PlayMode 99 e P21 57.552; goldens históricos iguais.
- [validado] 180 casos do gerador direto repetidos por seed (inclui seeds
  negativas), mesma saída e RNG; reload mantém pacote e classe.
- [validado] SHA-256 final do save/backup pessoais igual ao inicial. Preservados
  recursos, heróis, equipamentos, Torre e replays; formato continua 46.
- [parcial] Build Windows gerado: 0 erros, 2 avisos de SkyManager por ausência
  de GPU. Gate de zero avisos reprovado; não silenciado. Ver TESTES.md.
- [parcial] Vinte replays pessoais já têm checksum gravado divergente no
  checkpoint anterior; simulação antes/depois idêntica. Defeito preexistente.
- [pendente] Capturas/aceite visual: testes gráficos continuam suspensos por
  solicitação do dono; nenhum caminho de arte protegido foi editado.
- [pendente] Android/iOS [não validado em dispositivo]; nenhum pacote novo.
- [parcial] Balanceamento da coorte nova por playtest longo/humano. Soma dos
  atributos preservada não prova mesma potência de toda composição.

## Como testar em cinco passos

1. Abra uma campanha de teste; faça invocações nos três altares.
2. Na ficha, compare classe, atributos, habilidades e arma; magos devem ter
   escola mágica e arma da família de cajado, nunca machado de entrada.
3. Veja um civil e um Novato: profissão civil continua válida; ★1 não possui
   arma em casa, e usa a espada emprestada ao entrar em missão.
4. Reinicie a campanha de teste e confirme a mesma classe/arma; abra uma
   cópia de campanha anterior para conferir que heróis antigos não mudaram.
5. Rode `Tools/ValidateSummonCoherence.ps1 -FullSuite`; consulte os CSVs.
   `-BuildWindows` mantém o gate de zero avisos; não executa testes gráficos.
