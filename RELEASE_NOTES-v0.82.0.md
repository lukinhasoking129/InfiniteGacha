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

Estado rastreado em Docs/0.82.0/CHECKLIST.md. Validação em andamento; não declarar
build/capturas aprovados sem evidência. Testes gráficos continuam suspensos
por escolha do dono e segurança do host. Arte protegida não editada, nenhum
pacote novo. Save 46; EN aguarda revisão humana. Mobile [não validado em dispositivo].

## Como testar em cinco passos

1. Em Heróis, selecione a equipe de um herói vivo com quatro slots preenchidos.
2. Clique REMOVER; confirme slots vazios e peças disponíveis em Itens.
3. Em conta de teste, conclua uma missão com uma baixa e ao menos um sobrevivente.
4. Confirme que o morto sumiu de Heróis e o Salão sem construção não abre.
5. Construa o Salão, selecione o registro e clique Recolher; confira os itens
   em Itens e que não é possível recolher de novo. Uma aniquilação não permite coleta.
