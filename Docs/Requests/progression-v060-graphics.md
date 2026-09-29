# Pedido ao responsável gráfico — P05 / v0.60.0

Não editar caminhos gráficos protegidos neste pacote de regras/UI.

Precisamos de arte original integrada para a Câmara de Conversão (ID estável
`ConversionChamber`, enum 27, anexo 1×1 à Síntese), arena de duelos do Campo
nv.3 e sinalização/poses do instrutor. A Câmara consome definitivamente um
herói em Pedra do Espírito; direção inquietante sem efeitos que obscureçam
a confirmação. O Salão do Avanço precisa comunicar duas receitas distintas.

Reusar rig/socket/atlas aprovados. Nada de primitivas genéricas como resultado
final, nenhum pacote de terceiros. Eventos `SkillAwakened` e `SkillCombined`
já expõem heroId/skillId; apresentação não consome o RNG da campanha.

Critérios de arte: capturas de Nexus/porta/interior e Campo, materiais coerentes,
animação de alunos/instrutor e duelo legível, LOD compatível com P03. Esta
implementação usa a apresentação existente e não certifica esse acabamento.
