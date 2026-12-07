# v0.111.0 — REMAKE 12: ficha compartilhada de equipamentos

Estado: implementação integrada, validação específica/build/smoke aprovados;
aceite global parcial. Falhas gerais e validações não realizadas declaradas.

## Mudanças

- Cinco seções diretas, identidade persistente e texto sem redução automática
  do nome. Rank/modificador e melhoria são conceitos separados; sem estrelas
  legadas nem índice de poder.
- Bônus oficiais, explicações de atributos e efeitos descritos pelos branches
  existentes da simulação; descrição histórica preservada e identificada.
- Comparação com herói/posição explícitos, totais antes/depois alinhados e
  bônus próprios separados; confirmação pelo ExpeditionController.
- Revisão de melhoria, manutenção e ascensão usando o comando oficial numa
  cópia isolada. Custos/consumo reais, revalidação, cancelamento sem gasto e
  proteção contra callbacks repetidos de uma revisão encerrada.
- Condição consultada em cópia; vínculo, portador e posições identificados.
  Consultas destacadas/somente leitura não autorizam operações na campanha.
- Preferências em PlayerPrefs separado; restauração acessível; preview3D
  explícito reutiliza serviço existente e libera recursos ao fechar.
- Entrada compartilhada no seletor de preparação sem fechar/recriar sua busca.
  APIs de inventário, herói e invocação preservadas.
- Removida reatribuição redundante de mipmaps após criar RenderTexture no
  PreviewRenderer, que gerava erro nativo ao abrir a prévia nesta versão.

## Arquivos

Novos: EquipmentDetailsView e partials Sections/Dialogs/Comparison/Model,
EquipmentDetailsProjection, EquipmentDistinctIcon,
EquipmentModelDrag (órbita por arrasto, com botões alternativos),
NexusNavigationUI.EquipmentRecord, tabelas EquipmentDetails PT-BR/EN,
V111BaselineChecks, V111DomainChecks, V111PlayModeChecks e partials
Metrics/States/Integration, Tools/RecordEquipmentDetailsPreservation.ps1 e Docs0.111.
Integrações: EquipmentDetailsUI, HeroDetailsView.Dialogs,
NexusNavigationUI.TeamEquipment, GameText, GachaUI, PreviewRenderer,
InfiniteGachaBuild e ValidateTeamPreparationRemake.ps1. Metas geradas pelo Unity.
InvokeGuardedUnityCheck.ps1 também monitora disco durante cada processo, além
do preflight, mantendo a mesma reserva de10GiB.
ConsolidateEquipmentDetailsValidation.ps1 reúne os resultados mais recentes
sem apagar tentativas anteriores. O restaurador usa só arquivos presentes no
início da rodada e backups complementares, sem recriar o acervo excluído.

## Validação e limitações

Retomada15/10: preflight com19,8GiB livres; tentativa gráfica139,35s, saída125
por memória comprometida, antes de novas capturas. Resultado preservado em
Docs/0.111.0/HostChecks/20261015-093637-V111PlayModeChecks-RunBatch. Não houve
repetição nas mesmas condições, exclusão de arquivos ou relaxamento de guardas.

Resultados e tentativas interrompidas/falhas ficam preservados em Docs/0.111.0.
Após o dono fechar aplicativos: domínio final334, visual final2484 e
integração191 PASS. Capturas finais em Captures/20261015-125335 e125457,
galeria antes/depois em REVIEW.md. Retestes V0453/V0861 PASS.
Consolidação:169 métodos com resultado,154 PASS/15 FAIL; não é reexecução
completa depois das últimas edições. Falhas não apagadas nem convertidas em PASS.
Golden final:5 andares/replays,10 entradas/188 golpes. Economia57.551 PASS,
seguida do build Windows:0 erros/0 avisos,454315799bytes. Smoke do executável
PASS em110,31s, Base12/três arenas/retorno/invocação; não é teste humano da ficha.
Tentativas de build/economia anteriores falharam corretamente no gate ou por
inputs apagados. Recuperados apenas quatro inputs econômicos originais por
SHA256,3058bytes; nada recalculado. Falhas e escopos em RESULTADO.md.
Formato do save46, regras, economia, RNG e replays não foram alterados.
Auditoria final726 hashes após o player, incluindo dois saves pessoais, sem
diferenças; Preservation/after-player-20261015-1017.json. Formato46 mantido.

Medição de abertura: a ficha nova é mais cara que a anterior no ensaio isolado;
ver METRICAS.md para hardware, amostragem e limites. EN automático requer revisão
humana. Capturas e toque Windows não certificam Android/iOS. Nem todos os estados
foram cruzados com todas as resoluções/fontes. Não houve edição de assets
protegidos, novas dependências ou uso de imagens externas no build.
Continuam pendentes o snapshot isolado especificamente0.110, todos os retornos
via memorial/portador, métricas de outras operações/GPU/picos e aceite estético.

Cinco passos: Docs/0.111.0/COMO_TESTAR.md. Referências classificadas e diagnóstico
em REFERENCIAS.md e DIAGNOSTICO.md.
