# v0.72.0 — Nexus como lugar

03/10/2026. Baseline `583e0ed` (v0.71.0); branch `feat/living-nexus`,
tag recuperável `checkpoint-pre-v072-living-nexus`. O estado anterior já
continha alterações de documentação/capturas e de InputManager do dono;
esses arquivos não fazem parte desta implementação.

## O que já existia

- `NexusWorldView.Buildings.cs::BuildIsland`: ilha plana texturada, peças
  isoladas de muralha, placas decorativas. As novas camadas não alteram saves.
- `NexusWorldView.Settlement.cs::BuildSettlementSections`: terraços e ponte;
  expansões apenas ocultavam trechos norte/leste da muralha original. Não
  existia perímetro independente nas expansões.
- `NexusWorldView.Residents.cs`: rotinas com BFS, porta/interior, separação
  física, ofícios/Oficina, treino e acesso. Reutilizadas, não substituídas.
- `GameAudioWorldObserver`: ambiente/música dia-noite do Nexus; observador
  de passos no `NexusWorldView.Audio.cs`. Não adicionamos outro AudioManager.
- P22: `StylizedBiomeMeshesP22` e `BattlefieldGroundURP` já produzem malhas
  de árvore/pedra/vegetação e UV estocástico com variação macro. Reuso sem
  editar shaders ou arte protegida. A técnica atual **não é triplanar real**.
- `FtueController`/Códice: ajuda existia, mas como botão de tutorial. Ação
  “Recolher dica” alternava expandido/compacto; renomeada “Ocultar dica”,
  sem coletar recompensas. Isel reabre dica contextual e Códice.
- `NexusStartupUI.Settings.cs`: preferências completas existentes somente
  no menu inicial. Agora o mesmo painel abre dentro do jogo e volta à tela
  anterior, sem recarregar cena/resetar campanha.

## Implementação e limites

`NexusEnvironmentLayout` planeja relevo/props sem consumir `randomState`.
Circulação e áreas possíveis de construção permanecem planas; relevo externo
máximo 15,5 cm. Margem de jardim puramente visual, fora da grade lógica,
evita vegetação em caminhos/construções, inclusive em contas nv. alto.
Perímetros dodecagonais completos por seção, com abertura para a ponte e
para a parede escolhida do Portão. Sem colliders novos sobre rotas.

`NexusSceneryBatch` combina malhas autorais P22 por material; terreno com UV
em escala mundial, submalhas solo/pavimento e borda lateral. Nenhuma árvore
ou rocha nova usa uma primitiva Unity como modelo final. Bancos/perímetros
são malhas construídas pelo código, não instâncias de primitivas.

Rotinas acrescentam parada junto aos bancos, fila em cafeterias existentes
e reação visual à construção/Praça. Heróis em missão/farm não aparecem como
residentes. Não altera renda, treino, sanidade, resultados ou RNG. Parar junto
ao banco **não significa animação de sentar finalizada**; isso permanece um
pedido ao responsável pela arte. O áudio de Nexus/pegadas P12 foi preservado.

Isel/Configurações têm botões persistentes, sem hover, safe area, via ponteiro
de mouse/toque. Uma dica contextual por vez e fila de avisos de oito entradas,
coalescendo repetições. Eventos tipados de construção/Praça/morte são apenas
observados. Primeira morte é inferida dos registros existentes, sem campo
novo no save. O modal de ajuda impede comandos/steps da arena enquanto aberto;
Configurações preserva a pausa anterior. A simulação em si não foi alterada.

## Validação e segurança

Compilação inicial e original 505 passaram antes de editar, em processo
isolado sem GPU. O teste novo valida geometria, seeds, circulação, idiomas,
fila de avisos e round-trip de schema 46. Golden/suíte/PlayMode/build estão
indexados em `CHECKLIST.md` após execução; testes reprovados não são apagados.

Gráficos continuam suspensos pela orientação anterior do dono. Não há
capturas novas aprovadas, medição de FPS/draw calls/GPU ou certificação P03.
Contagem de malhas/renderers não equivale a draw calls medidos. Android/iOS
não validados em dispositivo; não há aparelho/Mac disponível.
