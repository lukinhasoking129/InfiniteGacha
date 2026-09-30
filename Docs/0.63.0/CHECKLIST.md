# v0.63.0 — cobertura visual modular

- [validado] Checkpoint `checkpoint/kit-races-before-20260929` e branch
  `feat/kit-racas-montarias`; saves existentes não foram alterados.
- [validado] 50 mundos P17 × 3 altares × 20 invocações: 3.000/3.000
  heróis a pé no kit; linha de base 2.042/3.000. Contagem por raça e altar
  em `modular-coverage-final.csv`.
- [validado] Coorte **sintética** montada: 600/600 no kit, contra 0/600
  na linha de base. Não representa incidência real de montarias no jogo.
- [validado] As oito raças têm módulos raciais ativos e capturas de
  frente/perfil/costas. Dwarf e Fae aparecem em Nexus/combate.
- [validado] `Pistol`, `Musket`, `Rifle`, `Chakram`: FBX original,
  importação, gate 3/3 Firearm e 1/1 Thrown, capturas idle/ataque.
- [validado] Capturas de montados não-humanos mostram sela, pernas em pose
  sentada e traços raciais; captura PlayMode final usou renderização ativa.
- [validado] Checksum de identidades `1738411824`; golden master de 5
  andares/replays passou com 10 entradas e 188 golpes.
- [validado] `V056_ECONOMY`: 57.349 verificações aprovadas e evidência
  `Docs/Economy/v0.63.0/result.json` para o gate de build.
- [parcial] Mãos/rédeas não encaixam em todas as ações; animação montada
  prolongada não foi revista. Beastkin sem focinho; chakram sem projétil
  visual de arremesso. Subtipos de outras famílias compartilham modelos.
- [validado] Build Windows v0.63.0 com renderização ativa: 0 erros,
  0 avisos, 306.799.207 bytes (`build-result.txt`). A tentativa anterior
  com `-nographics` teve 2 avisos de probes do Editor e foi rejeitada.
- [parcial] Benchmark rápido comparável do executável rodou duas vezes,
  além de duas bases v0.62.0. A variação do host impediu afirmar ausência
  de regressão; ver `PERFORMANCE.md`.
- [parcial] Repetição da suíte com todos os prefabs versionados: 27 métodos
  aprovados e 1 falha operacional de gravação de captura antes da tela azul
  do host. A rodada anterior 76/76 não certifica esta entrega, pois ainda
  faltavam prefabs no checkout. A cobertura estrita v063 passou duas vezes
  depois da inclusão deles. Ver `SUITE.md` e `HOST_STABILITY.md`.
- [validado] Runner de verificação limitada por memória: análise sintática,
  preflight e rejeição de pouca RAM passaram sem abrir Unity. Testes após
  a queda usam uma instância, dois workers e telemetria de memória.
- [validado] Retomada headless: V055 (2.520 verificações), V061 (1.207) e
  golden master (5 andares/replays, 188 golpes) passaram. Menor RAM livre
  amostrada: 7.083 MB; maior memória privada Unity: 1.547 MB. Não certifica
  os testes gráficos pendentes nem identifica a causa da tela azul.
- [validado] SHA-256 do save pessoal e backup permaneceu
  `00BFB02B578063CEE087C005D0965F25B3E28E107DD2D1AA44AB4ADF2AC35D2A`.
- [pendente] Certificação de desempenho no hardware P03 e em Android/iOS
  reais: nenhum aparelho disponível neste host.
- [pendente] Diagnóstico da causa da tela azul e conclusão dos testes
  gráficos restantes. Nenhum benchmark prolongado foi repetido após a queda.

O CLI `game-dev` do fluxo padronizado não está instalado; o dono autorizou
Blender 4.4 local. Há fontes `.blend`, scripts e FBX, mas não pacote canônico
desse CLI. Nenhum asset de terceiros foi baixado. Capturas estáticas e
instanciação não constituem aprovação artística final em sessão longa.
