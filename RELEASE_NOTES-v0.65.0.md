# v0.65.0 — Cerimônias de heróis e equipamentos

Refino da cerimônia existente, não substituição do P11. Portal, silhueta,
prévia modular, carta fixa/verso 3D, fileira ×10, melhor resultado, vínculos,
pular tudo e áudio já existiam. O ritmo e o momento da revelação agora crescem
explicitamente por raridade; modo de movimento reduzido mantém revelação curta.

## Entregas

- Resultado de herói abre ficha completa acima da cerimônia e retorna sem
  mudar de aba; virar a carta continua disponível.
- Invocar novamente repete o último altar e quantidade, mostra o custo e
  pede confirmação. Saldo/capacidade/tutorial revalidados; cancelar não gasta,
  dupla confirmação não sorteia duas vezes.
- Cerimônia de equipamentos mais curta: portal, revelação por rank, nome,
  ícone vetorial real, fileira ×10, melhor resultado, ficha completa e repetição.
  Reutiliza a moldura/portal/ritmo/confirmação, sem duplicar a cerimônia inteira.
- Cues de áudio de equipamentos dirigidos por eventos de apresentação,
  reutilizando os sons originais sintetizados do P12.
- Magenta reproduzido no `Ground` da cena principal: `Default-Material`
  com shader `Standard` não compatível com URP. Referência serializada
  substituída por material com o shader toon URP existente.

## Segurança

Branch `feat/cerimonias-herois-equipamentos`; checkpoint anterior
`checkpoint/summon-refinement-before-20260930`. Sem taxas/custos/garantia/RNG
novos, sem mecânica, pacote ou arte protegida alterados. Save externo 46,
nenhuma necessidade de migração de formato. Testes usam isolamento; save
pessoal preservado. Execução sequencial limitada por RAM/tempo, dois workers.

## Arquivos criados/modificados

- `Assets/Scripts/{CeremonyFrame,SummonSpendConfirmation,EquipmentRevealCard,EquipmentSummonCeremony}.cs` e metas.
- `Assets/Scripts/{SummonCeremony,SummonCeremony.Summary,SummonHeroCard,SummonPortalGraphic}.cs`.
- `Assets/Scripts/{GachaUI,GachaUI.SummonExperience,HeroPreviewPanel,EquipmentSummonUI,EquipmentDetailsUI}.cs`.
- `Assets/Scripts/Audio/GameAudioEventRouter.cs`.
- `Assets/Resources/Rendering/SummonStageGround.mat` e meta; `Assets/Scenes/GachaDemo.unity` (referência do Ground).
- `Assets/Resources/Localization/{pt-BR,en}.json` (19 chaves); `Docs/Localization/REVIEW.csv`.
- `Assets/Editor/{V065DomainChecks,V065VisualDiagnostics,V065PlayModeChecks,V065PlayModeChecks.Flows,V065PlayModeChecks.Captures}.cs` e metas.
- `Assets/Editor/InfiniteGachaBuild.cs` (destino de evidência v0.65); `ProjectSettings/ProjectSettings.asset` (versão).
- `Tools/ValidateSummonCeremonies.ps1`, `README.md`, `Docs/Decisions.md`, `Docs/Architecture.md`, `Docs/Audio/AUDIO_BIBLE.md`, `Docs/0.65.0/*`.

## Testes e limitações

Resultados finais e contagens em `Docs/0.65.0/CHECKLIST.md` e `SUITE.md`.
30 etapas de domínio + build aprovados; 505 verificações principais,
154 novas de domínio, 1.633 de UI, 57.349 P21. Windows: 0 erros/0 avisos.
Sequências de capturas reais em duas raridades por tipo; não são vídeos.
Raridades fixadas no runner apenas para revisão, sem manipular o gacha.
Equipamentos usam ícones, não novos modelos 3D. Áudio sintetizado ainda
placeholder; composição/sound design profissional e revisão humana EN pendentes.
Layout de celular capturado no Windows não certifica aparelho: Android/iOS
[não validado em dispositivo]. A suíte gráfica integral pesada não foi repetida.
Sem certificação nova de FPS/temperatura ou de correção da tela azul do host.
Limitação dos shaders verificada por material/captura usando runner Unity;
CLI/adaptador da skill de diagnóstico visual indisponíveis, sem bundle selado.

Como testar em cinco passos: `Docs/0.65.0/CHECKLIST.md`.
