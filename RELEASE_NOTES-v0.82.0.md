# v0.82.0 — equipamentos e Salão de Memórias

## Mudanças

- REMOVER um herói vivo da equipe libera arma principal, secundária, arma
  guardada e armadura sem apagar o herói nem duplicar equipamentos.
- Heróis mortos saem da lista normal e de seu contador, mas continuam no save
  e no arquivo de memórias. Recolhimento manual mantém a morte permanente.
- O Salão precisa estar construído para abrir; seu atalho fica oculto antes
  disso. Registros/espólios recuperáveis continuam retidos até a construção.
- Equipamentos legados presos a mortos passam à custódia recuperável na base;
  perda por aniquilação e registros já recolhidos não são revertidos.

## Arquivos

Manifesto em Docs/0.82.0/FILES.md. Regras: PartyManager,
HeroEquipmentLifecycleRules, HeroRosterProjection e MemorialRules. UI:
NexusNavigationUI, NexusFacilitiesUI/Memorial e MemorialHallView. Textos PT/EN,
V082DomainChecks/V082PlayModeChecks, runner e versão atualizados.

## Testes e limitações

Domínio 50 e PlayMode sem GPU 20 passaram; 505 verificações principais e P02
golden master também. Suíte completa ficou em 20/69 métodos: V048 foi parado
pelo guarda a 81% de memória comprometida, 48 métodos não foram executados.
Dono escolheu continuar com validação parcial. P21/P29, capturas e build
Windows pendentes; não há release Windows certificada desta versão.
Evidência/checklist em Docs/0.82.0/. Save e backup pessoais preservados,
envelope 46. Sem pacote novo ou edição de arte protegida. Arma Pessoal de vivo
mantém seu vínculo; aniquilação mantém perda definitiva. EN aguarda revisão
humana. Mobile [não validado em dispositivo].

## Como testar em cinco passos

1. Em Heróis, selecione a equipe de um herói vivo com quatro slots preenchidos.
2. Clique REMOVER; confirme slots vazios e peças disponíveis em Itens.
3. Em conta de teste, conclua uma missão com uma baixa e ao menos um sobrevivente.
4. Confirme que o morto sumiu de Heróis e o Salão sem construção não abre.
5. Construa o Salão, selecione o registro e clique Recolher; confira os itens
   em Itens e que não é possível recolher de novo. Uma aniquilação não permite coleta.
