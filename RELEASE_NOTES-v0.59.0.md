# v0.59.0 — Praça e gestão da Sala de Espera

## Mudanças

- Praça substitui o nome Centro da Cidade, conserva ID e sobe pelas melhorias
  das instalações. Sem renda passiva. XP de conta mais lento abre seções da base.
- Portão fixo da Torre muda visualmente pela Praça; nova seção com portão
  dimensional selado. Não foi introduzida viagem/multiplayer.
- Casa de Banho/Saguão anexos ao Dormitório; encadeamento e movimento/giro
  atômicos, prévia de todos os anexos e manutenção dos ofícios ao fundir Oficina.
  Benefícios mentais progridem por nível; corredores permanecem contínuos
  quando a segunda seção abre com Praça nível 2.
- Gestão em seis abas: Praça, moradores, conforto, comida, acesso, Saguão.
  Dormitório lv.3 comporta 45 pessoas em dois pisos, capacidade imediata.
- Cozinheiro por piso, alimento permitido/proibido, conforto/mobiliário,
  concentração, restrições por origem e seção, protestos/esforço mecânicos.
- Pesquisa de Performance libera instalações/customizador. Antes dela,
  construções recebem posição válida automática; tipos já construídos ficam.
- +50% de materiais de construção nos retornos da nova coorte. Fontes novas
  de carne/trigo restritas às dungeons diárias. Frutas/vegetais básicos ilimitados.
- Save externo 43 sem reset; estado aditivo versionado de base. Snapshots de
  missão/replay e fixtures históricas não recebem retrofits da simulação.

## Testes e arquivos

Novos: `Settlement/*`, `NexusBaseRules.Settlement.cs`,
`NexusFacilitiesUI.Settlement.cs`, `NexusWorldView.Settlement.cs`,
`Content/v1/settlement.json`, `Localization/Settlement/{pt-BR,en}.json`,
`V059DomainChecks*`, `V059PlayModeChecks*`, `V059ContentBuildGate`.
Edições cirúrgicas de integração nos saves, base, pesquisa, economia,
navegação, treino/trabalho e views existentes. Manifesto final em
`Docs/0.59.0/FILES.md`. Resultados/capturas/checklist: `Docs/0.59.0/`.
65 execuções da suíte passaram (inclui a base histórica de 505 verificações).
Novos testes: 136 de regras, 35 do bot FTUE com quatro andares/replays reais,
20.779 verificações por provedor de PlayMode (PC e toque simulado).
386 capturas da base/gestão; dez resoluções e PT-BR/EN/pseudo.
P02 e trilhas/replays permaneceram idênticos; economia histórica passou em
57.349 checks com o mesmo hash. Build Windows final: sucesso, zero erros,
zero avisos, 129.337.191 bytes, duração 00:01:08.340 segundo o BuildReport.
Os testes afetados foram repetidos após os dois ajustes finais; golden não
foi regravado e limiares não foram relaxados. Saves pessoais intactos, prova
em `Docs/0.59.0/SAVE_SAFETY.md`.

## Limitações e riscos

Câmara de Conversão depende do P05. Móveis têm tipos/qualidades, sem editor
de posição 3D. Pisos internos não são espaços visitáveis. Saguão abre gravações,
mas não tem encenação coletiva de moradores. Novas seções/anexos precisam de
aprovação artística; arquivos de arte protegidos não foram alterados.
Tradução EN por IA, revisão humana pendente. Economia da nova base requer
playtest; golden econômico histórico não é certificação de todas as curvas.
Validação espacial cobre limites, colisões e anexos; não certifica todas as
portas alcançáveis em qualquer disposição. Girar/reposicionar pode ser necessário.
Não abrir/gravar o save migrado em executáveis anteriores, que desconhecem
os campos aditivos da base. Migração é de versões antigas para esta versão.
Android/iOS **não validados em dispositivo**; nenhum pacote novo.

## Como testar em cinco passos

1. Abra uma cópia da campanha antiga: moedas, roster, itens, equipes,
   construções e replays devem permanecer. Entre na Praça para ver progressão.
2. Melhore metade das instalações para 2, depois a maioria para 3;
   confira Praça/limite/XP da conta e visita da nova seção quando liberada.
3. Leve o Dormitório a 3. Abra Gestão: 45 vagas/dois pisos; atribua moradores,
   ajuste camas/sofás, comida e acesso. Compare concentração entre pisos.
4. Conecte Cafeteria/Banho/Saguão ao dormitório ou cadeia de anexos, aloque
   cozinheiro após Oficina e sirva pão/carne com os ingredientes das diárias.
   Abra replays no Saguão. Herói em missão conserva seu ofício.
5. Pesquise Performance 1, mova/gire principal com anexos e cancele/confirme;
   colisão deve bloquear o grupo inteiro. Rode `Tools/ValidateVisualSlice.ps1`
   com PowerShell `-ExecutionPolicy Bypass` para repetir provas isoladas.
