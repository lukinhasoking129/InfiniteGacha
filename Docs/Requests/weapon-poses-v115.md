# Pedido de gráficos — escudo e poses específicas V115

Não editar silenciosamente Assets/Scripts/Visuals ou rigs protegidos.

## Escudo em Guard — evidência inicial

Novo modelo Shield segue o socket e preserva o mesmo frame do escudo anterior,
mas o clipe Guard deixa a placa quase horizontal, parecendo uma bandeja.
Foto real parcial (job cortado, NÃO aprovação):
Docs/0.115.0/Captures/20261020-220606/Shield-Male-Action-1280x720.png.

Auditoria V115ShieldAxesAudit compara a malha original mantida sob Equipped.Shield
com a nova: eixo longo original no frame Equipped=(0,0,1), fino=(0,1,0),
iguais à convenção da nova malha. Idle: eixo longo mundial≈(-.01,1,.03);
Guard:≈(-.67,.05,.74). Portanto não é resolvido por girar o FBX inteiro:
isso estragaria o repouso que já está vertical. Investigar a pose do punho/braço
secundário para escudo e retestar transições, duas anatomias e lâminas junto.
O painel do Meshy não recebeu uma alça inventada; contato dos dedos não certificado.

Rodada posterior aprovada confirmou o defeito, não apenas o job cortado:
Docs/0.115.0/Captures/20261020-221829/Shield-Male-Action-1280x720.png;
mesma pasta contém Idle/Grip e feminino. Pistol-Male-Action nessa pasta mostra
o apoio herdado perto do cano. REVIEW.md tem links e classificação de limites.

## Outros limites a verificar

Pistola reutiliza o clipe Crossbow/Firearm de duas mãos; nodachi reutiliza Slash
sem autoria específica de duas mãos. Não alterar tempos de dano/regras/RNG.
Nodachi tem dois cabos na própria concept/fonte; nenhum deve ser removido sem
decisão explícita do dono. A origem derivada agora usa o cabo principal.

## Adendo21/10 — face corrigida na v0.115.1, Guard ainda pendente

O dono apontou que o escudo expunha o verso. A comparação de eixos acima
não certificava o sinal da face: longitude/espessura iguais não provam que
o umbo decorado está para fora. Isso foi corrigido no adaptador não protegido
MeshyEquippedOrientation, giro180° longitudinal da geometria equipada, mantendo
topo e ponta. Não alterou FBX, rig ou pose. Prova final:
Docs/0.115.1/Captures/20261021-111502/Shield-Male-Front.png e Shield-Male-Back.png.
Guard ainda inclina a placa. Ao revisar o punho/braço protegido, não duplicar
o giro da face nem desfazer a correção das lâminas por mão. Ver DIAGNOSTICO.md
da0.115.1. Capturas/fonte V115 anteriores permanecem preservadas.
