# v0.75.0 — invocações coerentes

04/10/2026. Branch `feat/summon-coherence`. Segurança antes da edição:
`checkpoint-pre-v075-summon-coherence`, commit e73e6ad.

## Mudanças

- Auditoria da geração identificou classe cunhada antes de magia/civil/item e
  banner trocando identidade sem trocar as técnicas. Ordem e política em
  `Docs/0.75.0/GERACAO.md`.
- Perfil de nascimento fecha arquétipo, família, distribuição de atributos e
  técnicas antes de escolher o item. Classe de texto/signatura finalizada
  antes da revelação/carta. Taxonomia existente, sem pacote novo.
- Magos recebem técnicas arcanas e família de cajado; guarda não recebe cajado;
  apoio comum é socorrista, não mago por carregar um cajado. Banners mundanos
  deixam de herdar a escola arcana do roll substituído.
- Banners nomeados preservam história, nome e classe. Doze assinaturas em dados
  restringem armas quando necessário, incluindo espadachins que não devem
  receber adagas só porque ambos preenchem a função Atacante.
- Valores básicos são redistribuídos conservando a soma. Não muda potencial,
  saúde máxima, quantidade/nível/roll ativa-passiva de skills ou chances/ranks
  e quantidade de itens de entrada. Civis mantêm atributos e classe do ofício.
- ★1 continua sem item próprio na base; missão empresta espada enferrujada.
  Trocar função/equipamento ou treinar depois não reinstala a classe inicial.
- Coorte persistida apenas para heróis novos, save schema 46. Nenhum herói,
  equipamento, carta, recurso ou replay anterior é recalculado/resetado.
- Canal local DeterministicRandom, mesma ordem de rolagens antigas. As
  probabilidades e a sequência de estrelas/garantia não foram alteradas.

## Arquivos de código/dados

Criados (+ `.meta` Unity):

- `Assets/Scripts/SummonCoherenceRules.cs`
- `Assets/Resources/Content/v1/summon-coherence.json`
- `Assets/Editor/V075ContentValidation.cs`
- `Assets/Editor/V075DomainChecks.cs`
- `Assets/Editor/V075PlayModeChecks.cs`
- `Assets/Editor/EconomyRobustness/V075SummonSurvey.cs`
- `Tools/ValidateSummonCoherence.ps1`

Modificados:

- `Assets/Scripts/GachaSystem.cs`: produção opta por Prepare/Complete.
- `Assets/Scripts/ProceduralHeroGenerator.cs`: opção explícita para geração
  direta da coorte; default histórico preservado.
- `Assets/Scripts/HeroInstance.cs`: dois campos opcionais de nascimento.
- `Assets/Scripts/HeroClassRules.cs`: apoio comum sem classe arcana implícita.
- `Assets/Scripts/HeroSkillRules.cs`: reconstrução inicial compatível, sem
  sorteio extra de skills e sem eventos falsos de aprendizado.
- `Assets/Scripts/EquipmentGachaRules.cs`: item obedece ao arquétipo final.
- `Assets/Editor/EconomyRobustness/SimulationSupport.cs`: coorte nova opt-in
  no simulador, sem substituir goldens históricos P21.
- `Assets/Editor/InfiniteGachaBuild.cs`: evidência da versão atual.
- `Assets/Scripts/GachaUI.cs`, `ProjectSettings/ProjectSettings.asset`: versão.
- `README.md`, `Docs/Decisions.md`, `Docs/Visual-v044/CHECKLIST.md` e documentação
  nova em `Docs/0.75.0/` (regras, medições, checklist e testes).

Não editados caminhos de arte/Visuals/Blender/URP protegidos, documento fonte,
manifest de pacotes, save pessoal ou ZIPs/checkpoints anteriores. A alteração
preexistente em InputManager.asset não pertence a esta entrega.

## Testes

Resultados finais e limitações: `Docs/0.75.0/TESTES.md` e CHECKLIST.
48 métodos headless aprovados; V075 domínio 33.750, PlayMode 99, baseline
505 e P21 57.552. Goldens P02/P21 e vinte resultados de replay preservados.
Build Windows gerado com 0 erros e 2 avisos de SkyManager sem GPU; gate estrito
de zero avisos reprovado. Nenhum aviso foi ocultado.
Medição própria: 30.000 novos pulls + seus pares históricos; **0 incoerências**
pelas regras declaradas, sem mudança de raridade, RNG, garantia, orçamento de
pontos, número de skills/itens ou quantidade de personagens arcanos.
Metade dos mundos é anterior, metade usa o gerador atual; 143 resultados
nomeados apareceram na amostra. Não interpretar bins com x10/pity forçado como
taxas naturais anunciadas. Casos forçados cobrem 12 papéis em três mundos.

## Limitações conhecidas

- Somente nascimento novo corrigido: combinações antigas podem permanecer
  incoerentes por preservação do save, sem rerrolar personagens do jogador.
- Classificação do “antes” inclui a nova ordem preferencial de atributos;
  não significa que todos esses casos eram magos com armas pesadas.
- Amostra não é prova matemática, balanceamento de campanha longa ou aceite
  de arte/UI. Distribuição melhor direcionada muda a potência contextual de
  alguns heróis, mesmo sem pontos adicionais. Playtest humano pendente.
- Gráficos continuam suspensos pelo dono; capturas e FPS não medidos.
  Android/iOS [não validado em dispositivo].
- Replays pessoais têm divergência de checksum gravado já no checkpoint
  anterior; não se apagam ou regravam registros para fabricar aprovação.
- Build Windows headless mantém gate de zero avisos; eventual aviso não é
  silenciado. Estado real do build está em TESTES, não presumido aqui.
