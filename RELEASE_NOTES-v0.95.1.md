# v0.95.1 — refino visual da Síntese

07/10/2026. Candidato integrado com validação parcial autorizada. Sem aceite
visual final ou certificação de compilação/build.

## Mudanças

- Participantes maiores: molduras por estrela, classe, transferência explícita,
  equipe/função sem duplicar nome padrão da equipe e retratos existentes preservados.
- Pesos explícitos de layout evitam texto comprimindo cartões. Composição vertical
  para área estreita/toque, scroll, safe area e controles compactos.
- Resumo só dos atributos alterados, EXP destacada, comparação completa recolhível.
  Chances, estresse/trauma/opinião e perda permanente não foram escondidos.
- Uma revisão principal, ficha por participante e aviso fixo de perda também no
  modal. Confirmação irreversível, cancelamento como foco e proteção de gesto mantidos.
- Resultado centrado no receptor, registro compacto do consumido, mudanças reais,
  efeitos/componentes e reações sociais acessíveis em seções recolhíveis.
- Cabeçalho contextual da Câmara/Resultado, sem afetar outras telas quando escondida.
- Preferências novas compactas; preferências antigas detailed=true preservadas.
  Save 46, regras/transação, RNG, equipamentos e fórmulas não alterados.

## Arquivos

Modificados:

- Assets/Scripts/SynthesisView.cs, SynthesisView.Result.cs, SynthesisReceipt.cs,
  NexusFacilitiesUI.Synthesis.cs e GachaUI.cs (versão).
- Assets/Resources/Localization/SynthesisRemake/pt-BR.json e en.json.
- Assets/Editor/V095DomainChecks.cs, V095PlayModeChecks.cs e
  V095PlayModeChecks.Captures.cs (destino de relatório e ganchos V0951).
- ProjectSettings/ProjectSettings.asset (somente bundleVersion).
- Tools/TestSynthesisSources.ps1.
- README.md, Docs/Decisions.md, Docs/Visual-v044/CHECKLIST.md e
  Docs/Localization/REVIEW.csv (33 EN novos aguardam revisão humana).

Criados (mais .meta dos scripts):

- Assets/Scripts/SynthesisView.Layout.cs, SynthesisView.Preview.cs,
  SynthesisView.Outcome.cs, SynthesisDisplaySummary.cs e SynthesisSealGraphic.cs.
- Assets/Editor/V0951DomainChecks.cs e V0951PlayModeChecks.cs.
- Tools/ValidateSynthesisPolish.ps1.
- Docs/0.95.1/CHECKLIST.md, DIAGNOSTICO.md, TESTAR.md, VALIDACAO.md,
  Captures/README.md e Before-user.png (captura anterior enviada pelo dono).
- Docs/0.95.1/source-result.json, ARQUIVOS.md e
  ManagedCompile/20261007-162949/{result.json,Assembly-CSharp.log,
  Assembly-CSharp.stderr.log,Assembly-CSharp-host.csv}, referentes à tentativa,
  e este release notes.

## Validação e limitações

375 checks estáticos aprovados, PowerShell e diff verificados. Save principal,
DOCX e baseline golden com hashes preservados. Nenhum asset/pacote externo,
arquivo protegido ou checkpoint anterior alterado.

Única tentativa de compilação inicial interrompida pelo guarda de memória
(exit 125, 1,36 s). NÃO equivale a zero erros/avisos. Compilação final, testes
nativos, golden, suíte completa, build, capturas atuais e benchmark pendentes.
Memória depois em 81%, limite 80%; sem retry forçado. Android/iOS não validados
em dispositivo. Não há métricas de performance certificadas nesta etapa.

Riscos antigos mantidos: item pessoal de consumido pode continuar vinculado,
subficha antiga/descrições podem permanecer PT em EN, e recibo pendente reaparece
ao abrir a Câmara em vez de abrir automaticamente no boot. Retratos/modelos/arte
e animação breve existentes não foram substituídos ou declarados acabamento final.

Branch feat/synthesis-polish-v0951; checkpoint anterior 5e70fe8.
Checklist e instruções em cinco passos: Docs/0.95.1/CHECKLIST.md / TESTAR.md.
