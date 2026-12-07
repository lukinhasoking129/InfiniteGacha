# Remoção dos modelos fornecidos

04/11/2026. Autorização do dono: “exclua todos os modelos 3d feitos por mim,
vou refazer do 0”. Remoção no projeto e nas pastas de trabalho identificadas.

- [validado] Inventário prévio explícito, sem cópia binária dos modelos removidos.
- [validado] Caminhos absolutos limitados a raízes nomeadas; links/junctions rejeitados.
- [validado] Nenhuma exclusão de pasta protegida, Downloads, Concept ou Checkpoints.
- [validado] 4.119 arquivos removidos, 5.762.761.135 bytes de conteúdo inventariado;
  não é medição de espaço físico ocupado considerando compressão/cluster/Git.
- [validado] 35 alvos conferidos ausentes; 34 existiam antes da operação.
- [validado] 633 GUIDs retirados sem referências serializadas remanescentes em Assets.
- [validado] 1.297 SHA256 de arte/código/ferramentas preservados sem diferenças.
- [validado] Corpos/políticas de material v1212 sem vínculos; listas esparsas mantidas.
- [validado] Prévia de arma depende de geometria real, evitando botão para prévia vazia.
- [parcial] Caminhos existentes de fallback mantidos; aparência em execução pendente.
- [pendente] V123ProvidedModelRemovalChecks.RunBatch e núcleo 505: implementados,
  ainda não compilados/executados. Nenhum resultado Unity foi registrado como PASS.
- [pendente] PlayMode, capturas, suíte completa e build. Memória 75% de comprometimento
  e ausência de Library/response files impedem a alternativa de compilação leve.
  Não iniciar importação completa nas mesmas condições conhecidas de interrupção.
- [pendente] Reavaliação futura dos checks que dependem dos pacotes removidos.
  Não excluir/reformular testes antigos nem recuperar suas evidências para passar.
- [não validado em dispositivo] Android/iOS.

## Evidência

- removal-manifest.json: raízes, contagem e bytes anteriores por alvo.
- plan-summary.json: dependências externas localizadas antes da limpeza.
- removed-guids.txt / removed-guid-patterns.txt: identificadores retirados.
- preserved-files.json: assinaturas das fontes que deveriam permanecer intactas.
- ApplyProject.json / ApplySources.json: execução das duas partes da remoção.
- verification.json: resultado de arquivos/referências/preservação, não execução Unity.

## Risco residual

As representações dos modelos específicos voltam às opções legadas disponíveis.
Variações de pose, materiais e acabamento desse retorno ainda precisam de revisão
visual. Arquivos originais em Downloads e checkpoints ainda contêm os modelos;
eles foram preservados, assim como histórico Git e cache, sem limpeza global.

## Como testar em cinco passos

1. Com margem de memória diferente, abrir o projeto no Unity 2022.3.62f3 e aguardar
   a importação; conferir erros/avisos antes de executar cenas.
2. Executar V123ProvidedModelRemovalChecks.RunBatch com
   -infiniteGachaValidation: contrato de fallback, recursos ausentes, identidade/RNG
   e núcleo 505. Usar o runner guardado e sua reserva original.
3. Verificar heróis masculinos/femininos, três portes, armaduras e armas; confirmar
   modelos legados visíveis e ausência de peças fornecidas ou prévias vazias.
4. Conferir Nexus, biomas, criaturas/montarias e replay isolado. Não salvar sobre
   a campanha pessoal durante validação automatizada.
5. Executar a validação completa/build quando as guardas permitirem; registrar
   separadamente dependências históricas ausentes e testes de pacotes retirados,
   sem novos goldens ou expectativas substitutas.
