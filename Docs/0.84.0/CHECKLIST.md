# v0.84.0 — farm e funções ainda não liberadas

- [validado] Branch/tag anterior recuperável; hashes de save/backup pessoais
  e golden histórico inalterados. Sem editar arte protegida ou adicionar pacotes.
- [validado] Diagnóstico pela fonte: runner global já rodava fora de Dungeons;
  cache de moedas pode sobrescrever o ganho. Reprodução em recorte controlado
  com CurrencyManager da v083: 210 ouro/8 gemas perdidos após uma compra.
- [validado] 2.651 checks leves/80 seeds da fonte real: Nexus, pausa/retorno,
  reinício com persistência simulada, compra posterior, XP, limite offline,
  gemas por data, parar, recusa sem entrega parcial e RNG preservado.
- [validado] Tabelas PT/EN: mesmas chaves, sem duplicadas, argumentos equivalentes.
- [validado] Compilação gerenciada runtime/Editor; consultar TESTES.md e o último
  result.json. Não equivale a importação Unity, testes ou build do player.
- [parcial] Reconciliação na inicialização, callbacks e refresco em lugar ligados
  ao jogo; teste PlayMode real preparado, ainda não executado.
- [parcial] Padrão “BLOQUEADO — condição exata” aplicado às telas auditadas.
  Tabela de antes/depois por fonte em DIAGNOSTICO.md; acabamento/layout pendentes.
- [parcial] Save 46 preservado; teste de reinício com arquivo isolado preparado
  no V084DomainChecks. Save pessoal não foi usado como cobaia de escrita.
- [pendente] Suíte Unity integral (73 métodos headless), golden/replays e build
  Windows. Testes novos compilados, mas não declarar seus resultados como PASS.
- [pendente] Capturas reais de pelo menos três telas antes/depois e inspeção de
  truncamento/sobreposição. Nenhuma imagem fictícia entregue como captura.
- [pendente] P03/player/FPS/GC global; não medidos por um teste leve de regras.
- [pendente] EN: revisão humana. Android/iOS [não validado em dispositivo].

## Como testar em cinco passos

1. Executar `pwsh -File Tools/CheckFarmLifecycle.ps1`. Conferir PASS em LightChecks;
   não exige Unity e não escreve no save pessoal.
2. Com memória segura, executar `pwsh -File Tools/ValidateFarmUnlocks.ps1`:
   EditMode usa relógio injetado, disco isolado/restart; PlayMode usa Update real
   no Nexus sem aba Dungeons. Respeitar o bloqueio do guarda, sem elevar limites.
3. Acrescentar `-CaptureUI`: conferir Torre, Itens, Pesquisa bloqueadas e liberadas
   em 1280x720, 1920x1080, 21:9 e formato paisagem móvel. Comparar com v083 numa
   cópia isolada do checkpoint (captura antiga não foi produzida nesta sessão).
4. Em uma campanha de teste após o andar 5, iniciar farm, voltar ao Nexus e
   verificar materiais/EXP/saldo; retornar do segundo plano e reabrir o app.
   Compras posteriores devem preservar o restante ganho; parar não duplica.
5. Executar com `-FullSuite -BuildWindows`, revisar P02/P21 e testar o player.
   Android/iOS exigem aparelho real para certificar pausa/encerramento e toque.

Não há executável, aprovação visual ou certificação móvel nova nesta entrega.
