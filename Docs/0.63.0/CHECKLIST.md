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
- [pendente] Build Windows e benchmark comparável estão em execução.
- [pendente] Suíte completa (75 métodos na v0.62.0) ainda não foi repetida
  nesta versão. Capturas antigas já modificadas serão preservadas.
- [pendente] Certificação de desempenho no hardware P03 e em Android/iOS
  reais: nenhum aparelho disponível neste host.

O CLI `game-dev` do fluxo padronizado não está instalado; o dono autorizou
Blender 4.4 local. Há fontes `.blend`, scripts e FBX, mas não pacote canônico
desse CLI. Nenhum asset de terceiros foi baixado. Capturas estáticas e
instanciação não constituem aprovação artística final em sessão longa.
