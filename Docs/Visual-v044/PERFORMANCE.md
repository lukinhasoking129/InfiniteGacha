# Medições locais — v0.45.1, não certificação do hardware-alvo

Máquina usada: Intel Core i5-10310U, Intel UHD Graphics, Windows, D3D11.
Ela **não corresponde** à GTX 1060/RX 580 solicitada. Amostras curtas locais
ajudam a encontrar problemas, mas não substituem um benchmark em batalha grande.

## Geração e orçamento

`validation.txt`, lote de 50 perfis:

- Maior LOD0 ativo no lote: **12.236 triângulos** (limite de 15 mil).
- Maior quantidade de renderers de LOD0: **11 por personagem** (limite de 14).
- Até **189 GameObjects** contando rig, sockets e módulos inativos.
- 50 criações + inspeções + destruições: **600,2 ms** (média de 12,00 ms por
  iteração, não tempo puro de geração).
- Delta de memória alocada do Editor: **1.213.951 bytes**; não é pico de memória
  de cada personagem nem memória GPU.

## Cena isolada no executável

`player-profile.txt`, dois personagens, RenderTexture 1920×1080:

- Loop com `Camera.Render`: mediana **9,45 ms**, percentil 95 **20,12 ms**.
- Pico de draw calls: **39**; SetPass: **5**.
- GC: contador indisponível nessa build; não reportado como zero.
- A captura foi validada para conter geometria, e não apenas uma tela preta.

Esse teste é offscreen. **Não é FPS de apresentação, jogo completo ou batalha.**

## Jogo completo no Editor

`gameplay-profile.txt`, fluxo de combate com dois heróis, 640×480:

- Mediana de frame: **26,42 ms**; percentil 95: **47,06 ms**.
- Pico: **1.053 draw calls**, **674 SetPass**.
- Pico de alocação: **861.664 bytes/frame** no jogo inteiro.
- Pico do contador Main Thread: **59,78 ms**.
- Memória alocada reportada: cerca de **178 MiB**.
- GameObjects ativos no momento da leitura: **1.171**.
- GPU frame time não disponível.

Os picos de draw calls/SetPass/GC continuam altos. Esta medição inclui UI,
cenário e inimigos legados; não atribui todo esse custo ao novo kit. Uma
investigação com timeline por componente ainda é necessária para atribuição
confiável dos gargalos e para testar lotes maiores de personagens.

A amostra desta revisão teve frame times maiores que a amostra curta da
v0.45.0. Não apresentar a redução de triângulos como ganho comprovado de FPS.
Os timings não são uma comparação A/B controlada nem atingem a meta solicitada.

As leituras variam entre execuções curtas e não são uma comparação controlada
de performance entre versões. O catálogo ampliado mantém os módulos não
escolhidos inativos: aumenta a quantidade total de objetos/memória, sem
aumentar o limite de 14 renderers ativos; a separação das roupas aumenta a
contagem medida de 8 para 11. Remover os módulos permanentemente
incompatíveis e medir um lote grande são próximos trabalhos de otimização.
Não houve promessa de otimização global nem certificação de ausência de picos.

## Pendências para aceitar as metas

- Perfil GPU e memória GPU em máquina com a placa mínima/recomendada.
- Batalhas representativas em 1920×1080, qualidades média e alta.
- Medições longas de frame time, picos de GC e troca de equipamentos.
- Redução de custo global, LOD de animação e avaliação de batching.
- Confirmar 60 FPS normais e pelo menos 45 FPS em batalhas grandes.

**Essas metas ainda não foram demonstradas.**
