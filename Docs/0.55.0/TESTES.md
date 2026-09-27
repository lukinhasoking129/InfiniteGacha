# v0.55.0 — Evidências P17

## Diagnóstico e proteção

- Branch `feat/world-identity-story-p17`; tag anterior
  `checkpoint/p17-before-worlds-v054`, commit `76d5ecc`.
- Unity 2022.3.62f3, pipeline URP já instalado; nenhuma dependência adicionada.
- Linha inicial `Logs/v0550-baseline.log`: sem erro de compilação C#. O teste
  V054 encontrou uma premissa antiga: esperava save sem FTUE, mas o save real
  já continha progresso P14. A asserção passou a preservar esse estado legítimo;
  não houve edição do save para satisfazer o teste.
- Toda execução Unity usa `-infiniteGachaValidation`: fixtures em memória,
  nenhuma escrita na campanha pessoal. Migração usa cópia lida em memória.
- Documento de mecânicas e auditoria lidos; o `worldSeed` existente foi reutilizado.

## Domínio

`domain-checks.txt`: **2.520 verificações aprovadas** em V055DomainChecks.
Inclui 200 seeds, bancos/coerência, quatro dificuldades, cadência 5/10,
12 papéis em três mundos, nomes/raças/culturas e slots estáveis, elegibilidade
do destaque sem alterar taxas/magos, oito cenas em três mundos, escolhas
idempotentes, skip, retomada, memorial, migração e preservação do RNG.

Seeds de integração: **55001, 95007, 210011**. As 36 resoluções de papel estão
em `roles-three-worlds.json`. O retrato identifica papel + seed do mundo,
evitando colisão de cache entre contas. A identidade e o texto persistido não
dependem do idioma da UI. Briefings novos resolvem facção e panteão; snapshot
e checksum sobrevivem à cópia serializada.

## Interface e regressões

- `PC/checks.txt`: **2.007 verificações**, 24 cenas/mundos e **90 PNGs**.
- `TouchSim/checks.txt`: **2.007 verificações**, os mesmos 24 casos e **90 PNGs**.
- Cada cena em 1920×1080, 1280×720 e 2556×1179. Primeiro encontro também
  em 2520×1080 e 2360×1640. Log, acesso pelo menu e probabilidades capturados.
- Nenhum texto truncado ou botão sobreposto detectado nos painéis P17
  capturados; alvos >=48 **unidades da referência do Canvas**, não medição
  de dp/pt de um aparelho indisponível.
- Inspeção visual direta: primeiro encontro seed 55001/1920, pré-missão
  95007/1280, probabilidades 210011/2556 e despedida TouchSim 210011/2556.
  Personagens não humanos ainda exibem fallback; não aprovar isso como arte final.
- Golden master P02: andares **1, 2, 5, 10, 20**, estado final/trilha/replays
  idênticos à referência, 10 entradas e 188 golpes observados.

`suite-results.json`: **53 execuções aprovadas / 0 falhas**, incluindo todas
as verificações existentes, golden master, localização (2.580 verificações),
domínio P17, PlayMode mouse/toque, renderização, equipamentos e build Windows.
`build-result.txt`: **Succeeded, 0 erros, 0 avisos, 129.157.978 bytes**,
duração reportada pelo Unity 00:02:20.3122130. Cenas do build: GachaDemo e
CharacterVisualSlice; nenhuma cena foi alterada.

O benchmark curto do Editor existente também passou; seus CSV/JSON/PNGs
estão nesta pasta. PASS significa execução funcional do runner, **não** atingir
60 FPS. Neste host i5-10310U/Intel UHD, Nexus-12 registrou mediana de
84,37 ms no Editor; tempo GPU indisponível (-1). O teste usa render offscreen
e composição de UI, não FPS apresentado/vsync. Há dívida de desempenho;
não certifica hardware alvo nem o novo arco inteiro.
`android-apk-result.txt`: **Succeeded, 0 erros, 0 avisos, 511.821.718 bytes**.
APK IL2CPP ARM64/ASTC gerado; **não** executado em aparelho/emulador.

`Windows-smoke/WindowsPlayer-player-optimized.json`: runner do executável
concluiu seis cenários legados (Nexus, combate, troca de equipamentos, retorno,
invocação), sem erro, e gerou seis capturas não vazias + CSV. Não equivale à
validação das novas cenas P17 no player: essa prova é PlayMode no Editor.
Host i5-10310U/Intel UHD, 1920×1080, Médio. Nexus-12 mediana **39,68 ms**;
combates 10×20 **53,86 / 54,55 ms**; GPU não medida (-1). Render offscreen,
sem medir FPS apresentado. **Não certifica a meta de 60 FPS.**

As verificações de interface usam a cena GachaDemo e eventos de pointer com
raycast real: não apenas chamadas diretas a callbacks. Capturas são produzidas
pelo Canvas/câmera Unity. Toque e formatos móveis aqui são **simulados no
Windows**, não certificação Android/iOS. Testes com campanhas controladas não
substituem uma campanha humana completa até o andar 10.

O runner conserva resultados já aprovados de módulos não alterados ao retomar
uma interrupção (`-ResumePassed`), repetindo golden master, localização,
personagem modular e todos os testes P17. O JSON identifica cada execução pelo
método e arquivo de log, incluindo as variantes mouse e toque.

Arquivo histórico de evidência modular estava bloqueado por memory mapping
Windows (IOException 1224). O teste preservou o original e gravou suas
asserções reais em `validation-<id>.txt` nesta release; nenhuma asserção,
contagem ou geração de arte foi substituída para contornar a falha.

## Save pessoal

SHA256 antes da implementação e iguais nas conferências pós-suíte, APK e player:

| Arquivo | Hash |
| --- | --- |
| principal | `6755A0D547ECFDBC5CD74F896278951401E5F28E4F3F3F495225C292DAC40E39` |
| backup | `9A47E07F26E40AE629FAF29F2235331F584CA70393C7764A0DFB35CE6DECD804` |

Não incluir saves pessoais em Git nem ZIP. Formato da campanha permanece 41;
identidade e história têm schemas próprios. Saves anteriores mantêm narrativa
legada e não recebem retroativamente o novo arco/cenas.

## Reproduzir

1. Abra Unity na branch da entrega, sem apagar a campanha pessoal.
2. Menu `Infinite Gacha > Worlds > Seed inspector`: gere os três seeds acima.
3. Inspecione os 12 papéis e execute `Validate content`; não troca o save.
4. Rode `Tools/ValidateVisualSlice.ps1 -Version 0.55.0` para a suíte completa;
   veja `suite-results.json`, `domain-checks.txt`, `PC` e `TouchSim`.
5. Abra `REVIEW.html` e compare as oito cenas nos três mundos; para a experiência
   de campanha nova, faça antes backup do save fora do projeto.

## Não certificado

Arte exclusiva dos papéis e geometrias raciais, dublagem, ambientação integral
por tema e revisão humana dos textos permanecem pendentes. Os três papéis ★6
são templates inspecionáveis, ainda não vinculados ao avanço. Salão de Memórias
não existe: somente registro persistido e gancho de diálogo. Não houve nova
medição de hardware/temperatura nem aparelhos móveis disponíveis.
iOS: **[não validado em dispositivo]**, sem Mac/conta Apple Developer.

Empacotador exclui Library/Temp/Logs/obj/Builds do ZIP-fonte pela seleção de
pastas, além do DOCX privado da fonte e backups .blend1. O ZIP Windows exclui
pastas BurstDebugInformation_DoNotShip e BackUpThisFolder_ButDontShipItWithYourGame;
símbolos originais continuam no build local. Sintaxe PowerShell validada.

Manter imutáveis os catálogos v1 ao introduzir gerador v2: a reconstrução do
contexto de replay sem cache depende deles. Os textos PT-BR também precisam
de revisão editorial antes de publicação (incluindo artigos de nomes de
panteões); EN está marcado para revisão humana em REVIEW.csv.
