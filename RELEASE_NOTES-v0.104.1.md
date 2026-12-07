# v0.104.1 — modelos de armas compartilhados por família

12/10/2026. Branch feat/meshy-weapons-families-v1041. Validação parcial.

## Mudanças

- A restrição de seis enums exatos de0.104.0 foi ampliada, conforme o pedido
  do dono, para43 tipos das seis famílias oficiais compatíveis. Funciona tanto
  com equipamentos antigos quanto novos, sem mudar IDs ou dados do save.
- Espada, adaga, machado, lança, martelo e cajado são representantes provisórios
  compartilhados. Comprimento/espessura por variante, origem física na mão e
  correção de eixos mantidas. Main/off-hand e refresh existentes integrados.
- Armas de fogo, escudos, arcos, bestas, arremesso e estado sem arma conservam
  a apresentação anterior. Emergência enferrujada/quebrada/desarmada intacta.
- Nenhuma mudança de gameplay, taxonomia, RNG, licença ou formato46. Sem novos
  modelos/texturas/RenderTextures de runtime. Retratos não recapturados.

## Arquivos desta etapa

- Assets/Scripts/MeshyWeaponFamilyProfile.cs (novo, e meta).
- Assets/Scripts/MeshyWeaponPresentation.cs e MeshyWeaponSocket.cs.
- Assets/Scripts/GachaUI.cs: somente identificação de versão nesta etapa.
- Assets/Editor/V1041DomainChecks.cs, V1041PlayModeChecks.cs e seu partial
  Captures.cs (novos, e metas).
- Assets/Editor/V104DomainChecks.cs: cobertura esperada passa de enums exatos
  para famílias autorizadas; validações anteriores de assets/LODs mantidas.
- ProjectSettings/ProjectSettings.asset: bundleVersion0.104.1 pelo Editor API.
- README.md, Docs/Decisions.md, Docs/Visual-v044/CHECKLIST.md,
  Docs/Requests/meshy-weapon-families-v1041.md e evidências Docs/0.104.1.

O worktree já tinha numerosas alterações anteriores; não foram descartadas,
reatribuídas a este patch ou incluídas em um commit global.

## Testes e limites

Domínio710 e PlayMode final55 aprovados; cinco capturas finais reais, compilação
C# sem erros/avisos. Save/backup pessoais e474 arquivos inventariados idênticos.
Guardas mantidas. Primeira fixture de domínio falhou por esperar escala mundial1;
ajuste de referência documentado e resultado original preservado.

Suíte completa, golden/replays, novo build e matriz extensa dispensados pelo
dono nesta etapa. Build0.104.0 existente não contém o patch0.104.1. Sem aprovação
integral, certificação Android/iOS ou medição de FPS da arena.

Representantes não são arte específica: maça/clava/mangual usam martelo; grimório
usa cajado; variantes de haste usam lança. Correntes, curvaturas e cabeças
particulares pendentes de modelos futuros. Revisão artística de todas as poses,
raças/montarias continua parcial. Detalhes, comparação e teste em cinco passos:
Docs/0.104.1/VALIDACAO.md, DIAGNOSTICO.md, CHECKLIST.md e TESTAR.md.
