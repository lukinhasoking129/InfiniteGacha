# Inventário: causa e correção

## Equipes e função

Antes: `NexusNavigationUI.RefreshHeroes` ordenava inventário globalmente;
`AddHeroRow` acrescentava Equipe N ao nome. Isso não separava equipes.
`BuildHeroes` ciclava 0–5 e filtrava `hero.role`, uma classe-base histórica,
não `hero.squadDuty`. Longo alcance, Controle e Defensor não eram os
filtros reais. Agora `HeroRosterProjection` projeta a mesma associação de
`partyPresets` usada por `PartyManager.TeamForHero`, sem mudar membros.

Headers pertencem à lista de layout, não ao nome do herói. Filtros,
contadores, ordenação e paginação usam a mesma projeção. Busca não muda
equipes: uma equipe pode aparecer com menos membros **encontrados**.

## Retratos

Antes: `HeroCardPortraitService.GetOrCapture/LoadCurrent` aceitava qualquer
PNG com mesmo número de estrelas e luminância variada, incluindo os
anteriores ao kit P23. Reiniciar o jogo preservava a imagem desatualizada.
Além disso, `BuildHeroCardPortrait` desenhava um rosto 2D de retângulos
atrás da imagem; uma captura inválida revelava esse placeholder.

Agora: `HeroPortraitRevision` inclui revisão visual e backend no nome.
Não há versão nova de save: os campos de foto existentes recebem o novo
arquivo somente após render bem-sucedido. O retrato passa pelo mesmo
PreviewRenderer usado pelo verso/Detalhes e pela fábrica modular P23.
Um corpo legado não é certificado como modular se o kit declarar suporte.
Raça/arma realmente sem suporte ainda têm fallback identificado como
legacy, de acordo com a política P23; nada força arte inexistente.

Fotos são atualizadas **sob demanda**, oito heróis por página, não por
troca de equipamento nem a cada release. `P23kit1` não usa RNG da campanha.
O kit artístico não foi modificado. Os PNGs anteriores permanecem no disco.
No caso de uma migração da fotografia, usa-se o equipamento registrado
nos três IDs de snapshot (quando ainda existe). Não é possível recuperar
aparência detalhada de itens perdidos ou snapshot de bolsa inexistente.

## Prova visual

Não foi produzida nova captura, por orientação do dono e segurança do PC.
Logo, **não certificado**: ausência de retratos legados em render real,
layout responsivo e comparação antes/depois. Não confundir a prevenção
de cache antigo testada em código com aprovação da arte renderizada.

`V068PlayModeChecks` prepara oito raças em duas equipes + livres, testa
clique/toque nos sete filtros, vira cada carta para verificar o modelo
modular e registra topo/meio/fim da lista. É execução futura, não evidência.
Skill de diagnóstico visual usada para orientar investigação/cache;
CLI `game-dev` e adaptador local indisponíveis, sem instalação. Runners
Unity existentes reutilizados, com gráficos explicitamente desligados.
