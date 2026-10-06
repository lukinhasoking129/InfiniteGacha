# Evidências / limites — 06/10/2026

- Baseline gerenciado, antes de editar: ManagedCompile/20261006-151813/result.json.
- Última compilação runtime/Editor: ManagedCompile/20261006-154817/result.json;
  dois assemblies exit 0, logs vazios (0 erros/0 avisos). Inclui tabs, sizing,
  gestão, reflow, collapse e os testes de regressão ajustados.
- Checks leves reais: LayoutChecks/20261006-154709/result.txt, PASS 3.845.
  Compila diretamente HeroRosterLayout/HeroRosterPreferences, não cópia/mock.
  Não mede texto nativo, render, JsonUtility, jogo, input, replay ou desempenho.
- Estrutural final: StaticChecks/20261006-155109/result.json, PASS 727, 112 chaves
  EN; inclui verificação explícita de hashes dos saves observados nesta rodada.
- Unity: HostChecks/20261006-153208-V0911DomainChecks-RunBatch/result.json.
  Exit 125, interrompido após 5,54 s; memória comprometida 79%→81%, reserve
  disponível >4 GiB. Nenhuma execução nativa concluída; não houve retry.
- Capturas: Captures/Before-user.png copia exatamente o print enviado pelo dono,
  referência ANTES. Não há PNG novo do runner; não fabricar “depois” por mockup,
  geração de imagem ou HTML.
- Suite completa, PlayMode, P02/P21 e build não executados nesta rodada pelo
  mesmo bloqueio. Métricas UI/GC/GPU/draw calls/FPS não medidas.
- `git diff --check` global apontou whitespace preexistente em InputManager;
  não corrigido/revertido porque não pertence à tarefa. Conferir diff próprio.

## Preservação

SHA256 antes/depois desta rodada:

- Save pessoal: `4CE63D8C72A7CB256CEFD61F9B68CF80064880F7AE07A830FDF3BAD7DA459E68`.
- Backup pessoal: `4CE63D8C72A7CB256CEFD61F9B68CF80064880F7AE07A830FDF3BAD7DA459E68`.
- P02 baseline: `27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11`.

Hash preservado não substitui nova execução de replay/golden. As preferências
só gravam durante interação em jogo; os testes usam diretório isolado.
