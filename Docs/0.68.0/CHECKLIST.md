# v0.68.0 — checklist honesto

- [validado] Branch própria e checkpoint anterior recuperável.
- [validado] Projeção real testada com duas equipes e heróis livres,
  três ordenações, sete funções e oito raças (53 verificações leves).
- [validado] Política de cache rejeita nome pré-P23, distingue backend
  e invalida no avanço de estrela; fonte real testada em harness com DTOs.
- [validado] 31 chaves PT-BR/EN com argumentos nomeados correspondentes.
- [validado] Compilação C# isolada de runtime e Editor: exit 0, sem
  diagnósticos nos logs. Não substitui compilação/build da Unity.
- [validado] Save pessoal e backup preservados byte a byte (SHA em SUITE).
- [validado] Nenhuma arte protegida editada ou dependência adicionada.
- [parcial] Seções, cabeçalhos, filtros, busca e controle de páginas
  integrados à UI; funcionalidade pelo clique real ainda sem PlayMode.
- [parcial] Recaptura P23 automática por página integrada ao serviço
  compartilhado; nenhuma fotografia pessoal gerada nesta sessão.
- [parcial] Fotografia mantém equipamento do snapshot quando encontrado;
  item perdido não reconstruível, bolsa não possuía snapshot antigo.
- [pendente] V068DomainChecks em Unity (inclui projeção de snapshot e
  round-trip do schema 46). Primeira execução interrompida por watchdog.
- [pendente] Suíte integral, 505+ verificações, P02/goldens e replays
  novamente executados. Resultados da v0.67 não são resultado desta versão.
- [pendente] Build Windows com zero erros/avisos; não iniciado nesta entrega.
- [pendente] Capturas de seções, ≥3 funções, antes/depois de retratos,
  virada 3D e layout PC/mobile. Não certificado o aceite visual.
- [pendente] Android/iOS [não validado em dispositivo].

## Como testar em 5 passos

1. Use um slot isolado/runner, preservando sua campanha. Rode
   `Tools/CheckHeroRosterLightweight.ps1` para a validação leve.
2. Com margem de memória, rode `Tools/ValidateHeroRoster.ps1 -CoreOnly`;
   sem CoreOnly inclui a suíte de domínio/economia. O watchdog não pode
   ser relaxado; interromper significa pendente, não aprovado.
3. Quando os testes gráficos forem autorizados, use `-IncludeUI` no runner:
   gera capturas de duas equipes + livres e das sete funções por raycast.
4. Confira as oito cartas/versos. PNGs antigos não devem reaparecer; trocar
   equipamento altera verso, não frente. Avançar estrela deve gerar foto nova.
5. Execute build pelo runner com `-BuildWindows`; numa conta de teste,
   reinicie e confira mesma foto, nomes das equipes, filtro e scroll.
   Validar toque em dispositivo é um passo posterior separado.
