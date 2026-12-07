# v0.123.0 — remoção dos modelos fornecidos pelo dono

04/11/2026. Pedido: excluir os modelos fornecidos para reconstrução do zero.
Branch: feat/remove-user-models-v123. Não retoma a implementação de LODs cancelada.

## Mudanças

- Excluídos os pacotes dos 56 desenhos fornecidos: 24 armas/escudo, 16 props,
  sete criaturas/montarias e nove peças de heróis; derivados, rigs e retexturas
  não são contados como desenhos adicionais.
- Removidos materiais/texturas/prefabs exclusivos, canônicos Vendor, candidatos
  de calça, fonte do goblin animado, fontes/derivados Meshy em AssetSources,
  protótipos de goblin v112 e geometria JSON dos LODs candidatos v122.
- Retiradas as referências dos corpos e peças v1212 em ManhwaSlice; mantidos os
  índices esparsos e todos os vínculos legados. Os contratos sem dados retornam
  aos caminhos legados existentes, sem novo controlador ou alteração de regras.
- A prévia de equipamento só é oferecida quando existe o modelo correspondente;
  uma família de arma sem geometria disponível não oferece mais uma prévia vazia.
- Versão de interface/projeto atualizada para 0.123.0. Formato de save inalterado.

## Escopo preservado

Concepts/imagens, arquivos originais de Downloads e checkpoints/ZIPs históricos
preservados. Não foi feita busca/exclusão global no computador, em backups ou no
histórico Git. Código de integração e animações extraídas permanecem disponíveis
para futuras fontes; nenhum pacote antigo será admitido automaticamente.

As pastas protegidas não precisaram de edição. Foram verificadas 1.297 assinaturas
de arquivos de arte/código/ferramentas preservados, sem diferenças inesperadas.
Outros trabalhos já presentes na árvore foram mantidos, sem reset/commit amplo.

## Arquivos

Exclusões completas e contagens em Docs/0.123.0/removal-manifest.json.
Alterados: ManhwaSlice.asset, MeshyWeaponPresentation.cs, GachaUI.cs e
ProjectSettings.asset. Acrescentados RemoveProvidedModelsV123.ps1,
V123ProvidedModelRemovalChecks.cs, documentação e evidência textual 0.123.0.

## Validação e limitações

- [validado] Remoção dos 34 alvos existentes da lista de 35; o diretório de LODs
  v122 ainda não existia. São 4.119 arquivos / 5.762.761.135 bytes inventariados,
  aproximadamente 5,37 GiB, abrangendo fontes, derivados e recursos exclusivos.
- [validado] Nenhum alvo remanescente; nenhuma referência serializada em Assets
  aos 633 GUIDs retirados; catálogo dos novos corpos/materiais desativado.
- [validado] 1.297 arquivos preservados conferidos por SHA256. Sem escrita em
  saves/replays/regras/RNG nem alteração do documento de mecânicas.
- [parcial] Retorno visual aos modelos legados conferido pelos caminhos de código
  e referências. Não houve captura ou execução Unity nesta entrega.
- [pendente] Compilação, checks Unity novos/núcleo 505, PlayMode, suíte completa e
  build. Host medido em 75% de memória comprometida/5.161 MiB disponíveis; carga
  gráfica anterior acrescentava cerca de 12 pontos. Nenhuma nova importação pesada
  foi iniciada nessas condições. Library e response files necessários à compilação
  leve também estão ausentes. Não elevar guardas nem reconstruir Docs históricos.
- [pendente] Testes históricos que exigem pacotes expressamente excluídos não
  representam o catálogo atual. Expectativas não foram reescritas para obter PASS.
  Build/economia também mantêm dependências históricas ausentes já registradas.
- [não validado em dispositivo] Android/iOS e desempenho coletivo.

Checklist, risco residual e cinco passos em Docs/0.123.0/CHECKLIST.md.
