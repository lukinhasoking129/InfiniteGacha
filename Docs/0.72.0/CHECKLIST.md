# v0.72.0 — Base viva

03/10/2026. Segurança: `checkpoint-pre-v072-living-nexus` em `583e0ed`;
branch `feat/living-nexus`. Nenhuma arte protegida ou dependência editada.

- [validado] P00/documento lidos; compilação inicial e original 505 checks.
- [validado] Planejamento determinístico de relevo e vegetação; reserva de
  circulação/footprints/portas e acessos, incluindo base expandida.
- [validado] Perímetro independente por seção e abertura entre seções;
  Portão respeita a parede escolhida. Geometria em `geometry-plan.csv`.
- [parcial] Piso usa a técnica estocástica/macro e texturas existentes P22;
  árvores/arbustos/pedras/grama agrupados, bordas e bancos integrados. Não
  houve verificação visual da aplicação/escala/iluminação.
- [parcial] Rotinas preservadas, paradas em bancos/fila da cafeteria/reação
  a eventos; ausência em missões/farm. Sem animação final de sentar.
- [parcial] Isel persistente, dicas/Códice, três contextos pós-tutorial,
  marcos de construção/Praça/primeira morte e toast de nível integrados.
- [parcial] “Recolher dica” simplificado para “Ocultar dica”; reabrir por Isel.
- [parcial] Configurações em telas principais reutilizam painel original;
  pausa e tela anterior preservadas, mouse/toque sem atalho obrigatório.
- [validado] Sem aumento de schema (46); apresentação não usa RNG da campanha.
- [validado] 175.380 verificações de domínio da versão e 85 checks de cena
  PlayMode sem GPU (ponteiro de mouse/toque, contextos/marcos, pausa/retorno,
  cache, reação/movimento e exclusão de heróis em missão).
- [validado] 42 métodos de validação passaram na execução mais recente,
  incluindo os 505 originais, P02 (cinco andares/replays), P21 (57.552) e
  localização (9.396). Índice e histórico das falhas em `TESTES.md`.
- [validado] Migração em cópia/round-trip; save pessoal e backup com SHA-256
  idênticos ao início. Nenhum reset, schema novo, golden regravado ou pacote.
- [parcial] Windows gerado: zero erros, dois avisos de Ambient/Reflection
  Probe pelo NullGfxDevice. O gate estrito termina com exit 1; zero avisos
  NÃO cumprido, nenhum aviso suprimido. Ver `build-result.txt`.
- [pendente] Capturas antes/depois, seção2, atividade, Isel, toast e Settings:
  orientação anterior de suspender gráficos continua respeitada.
- [pendente] P03 do executável, FPS/GPU/draw calls/SetPass/GC e comparação.
  Orçamento estrutural não equivale a certificação de desempenho.
- [pendente] Android/iOS [não validado em dispositivo]; EN aguarda revisão.

## Testar em cinco passos

1. Abra a campanha existente (não use Novo Jogo). Visite Base e compare os
   jardins, piso e passagem. Em uma conta com seção2 liberada, foque nela.
2. Observe moradores; abra/feche abas sem resetar sua posição. Em uma base
   com Cafeteria, observe visitas/fila; perto da Praça, paradas nos bancos.
3. Toque em Isel em Heróis, Itens e Torre. Reabra o Códice; feche a ajuda e
   confira que retornou ao mesmo contexto, sem perder os recursos.
4. Abra Ajustes dentro de Base/Itens/Torre/combate; altere uma preferência,
   volte e confira tela/pausa. Suba instalações suficientes para a Praça e
   confira o aviso de nível com novos limites/seções.
5. Rode `Tools/ValidateLivingNexus.ps1 -FullSuite -BuildWindows` para checks
   isolados sem GPU. **Só após liberar testes gráficos e confirmar margem**,
   use `-IncludeGraphics` e o benchmark P03 descrito em `PERFORMANCE.md`.
