# Evidências v0.58.0

## Escopo do teste

As novas regras do andar 20 são testadas com quinze heróis preparados, não
com uma campanha humana completa desde o novo jogo. O teste não injeta vitória,
vida ou bônus durante o combate integral. Envio e bênção são comandos reais,
gravados pelo sistema de replay. Há também derrota natural por negligenciar
os objetivos e um teste unitário de derrota com vida zerada deliberadamente.

- `domain-checks.txt`: 141 verificações; três vitórias por seed, fases,
  lacaios, imunidade, fraqueza, buff, veneno, selos, mortes e replay.
- `PC/checks.txt` e `TouchSim/checks.txt`: 175 verificações cada, raycast de
  botões e arrasto do padrão reais no Unity; entrada → combate → retorno → replay.
- `personal-migration-readonly.txt`: save pessoal e backup reais (41→43)
  migrados somente em objetos destacados na memória, com originais intactos.
- `suite-results.json`: 61 execuções da suíte completa, inclusive build,
  todas com ExitCode 0 após corrigir e repetir os casos reprovados.
- `build-result.txt`: Windows completo, zero erros/avisos, 129.271.847 bytes,
  duração 00:01:41.9739722. GachaDemo/CharacterVisualSlice no player; cena de
  revisão manual somente no Editor. Não é a compilação DEMO limitada ao 10.

Capturas PC e TouchSim: 1280×720, 1920×1080, 2520×1080, 2556×1179 e 2360×1640.
O verificador aplica truncamento/sobreposição/alvo mínimo aos novos painéis,
não certifica a totalidade da interface legada. Toque simulado não substitui
aparelho físico. A cena manual isolada permite avaliação humana separada.

## Golden e correções da regressão

P02 antes/depois: cinco andares e replays, dez entradas e 188 golpes, mesmos
hashes. Logs locais `Logs/v058-baseline-golden.log` / `Logs/v058-final-golden.log`.
Os goldens históricos não foram alterados. Regras v1 têm seus próprios testes.

O primeiro fechamento encontrou duas causas distintas:

1. A coorte histórica econômica fixava mortalidade v0, mas ainda admitia o
   novo encontro v1 do andar 5. Foi fixada também a versão histórica de encontro,
   preservando a comparação da mesma coorte; não representa a economia v058.
2. O teste de migração v057 exigia literalmente formato 42. Passou a exigir
   `LatestVersion`, mantendo todas as verificações de integridade e regras
   antigas na missão ativa.

O build inicialmente recusou a evidência econômica reprovada, como previsto.
Os logs `.initial` foram mantidos para diagnóstico, fora dos ZIPs de entrega.
Após a correção, a coorte econômica histórica passou com 57.349 verificações
em 175,7931 s. Golden: `59201B706E7BB838A73D7423E7CA70D0F2AD291AE4BB03616F685DA447CC9FCE`.
O tempo até andar também preservou sua referência. A suíte v057 passou na
repetição, sem remover nenhuma verificação de integridade.

## Segurança do save

Hashes SHA-256 dos arquivos pessoais antes/depois (não foram gravados):

- Principal: `6755A0D547ECFDBC5CD74F896278951401E5F28E4F3F3F495225C292DAC40E39`
- Backup: `9A47E07F26E40AE629FAF29F2235331F584CA70393C7764A0DFB35CE6DECD804`

Não se arquiva o conteúdo da campanha pessoal neste relatório ou nos ZIPs.
Branch `feat/tower20-v058`; checkpoint anterior
`checkpoint/tower20-before-v058-20260928`. Arte protegida não foi alterada.

## Não certificado

Arte exclusiva do guardião, Saguão físico de observação coletiva, playtest
humano de balanceamento e campanha inteira até 100 permanecem incompletos.
Android/iOS: **[não validado em dispositivo]**. Sem Mac/aparelhos disponíveis.
O benchmark local não certifica os 60 FPS do hardware-alvo nem métricas GPU
quando o contador retorna -1. Player Windows terminou o teste rápido sem falha;
resultados em `PERFORMANCE.md`, JSON/CSV e capturas na pasta
`Measurements-20260928-152820-861/`. Não é benchmark específico do andar 20.
