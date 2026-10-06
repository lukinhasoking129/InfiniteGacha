# Verificação — v0.89.0

## Reprodução e comportamento

Baseline anterior à alteração: GachaDomainChecks 505, V089TrafficProbe com
fonte real antiga, V089PlayModeChecks.RunBaselineBatch com Nexus real/48.
Esses métodos de reprodução agora recusam versão já corrigida, para não
sobrescrever evidências anteriores com resultados da candidata.

Os testes novos verificam proprietário de célula persistente (inclusive índice
posterior recebendo prioridade antes dos demais), disputa de 50 solicitantes,
mudança de waypoint, cancelamento, ocultação/roster e crescimento dos buffers.
Destinos externos concorrentes escolhem células livres; porta concorrente espera.
Ocupação de endpoint não produz passos laterais/órbitas durante 1.200 tentativas.

Domínio aprovado: 7.854 checks novos, além dos 1.533.443 checks do controlador
V083. Em 1.200 passos/50 agentes, 50 chegadas, mínimo 0,720079 e nenhum
teleporte/sobreposição. Cenários legado de cruzamento/corredor/parede/porta e
separação de overlap preexistente continuam passando.

PlayMode gráfico inicial aprovado: 110.558 checks, oito capturas. A sequência
comprova espera sem cirandinha no caso ocupado e circulação dos demais.
PlayMode sem GPU inicial: 555.078 checks; na janela ocupada inicial cinco
segundos, 0°/0° de giros; após o prazo de bloqueio, novas rotinas podem girar
normalmente em outra rota (não confundir soma de giros de esquina com órbita).
Reteste final aprovado: gráfico 99.001 checks/27 moradores distintos em movimento;
sem GPU 863.051 checks/39 distintos. O gráfico mediu mínimo 0,7208 e 0°/0° de
giros nos dois envolvidos. Ambos verificam unicidade dos destinos ativos e limite
angular por quadro, ausência de teleporte e RNG preservado; relatórios em After/.

## P03 — alcance da medição

Intervalo separado do coletor existente GameplayPerformanceMetrics, oito
segundos sem PNG encoding, reflexão ou asserções por residente. Cena real no
Editor, RT interna original 1024×640, Intel i5-10310U/Intel UHD. Não é player
1920×1080 apresentado, nem PC mínimo/celular, nem sessão de uma hora.

Baseline: 1.942 draws, 1.891 SetPass, 4.479 objetos, 189 materiais; CPU média
115,51 ms, P95 de quadro 131,33 ms. GPU indisponível (-1). Esses custos já
excedem a meta global; uma correção de trânsito não certifica 60 FPS.
Relatório gráfico final comparado ao arquivo Baseline/p03-nexus-editor.json.
Relatórios sem GPU possuem sufixo -headless e não valem como renderização.

| Métrica | Antes | Depois final |
|---|---:|---:|
| Frames em ~8 s | 70 | 56 |
| Draw calls médios | 1.942 | 1.942 |
| SetPass médios | 1.891 | 1.891 |
| GameObjects | 4.479 | 4.479 |
| Materiais | 189 | 189 |
| CPU média (ms) | 115,51 | 143,05 |
| Quadro mediano / P95 (ms) | 114,63 / 131,33 | 137,61 / 178,15 |
| GC médio (bytes/frame) | 14.650 | 20.659 |
| GC pico (bytes/frame) | 69.818 | 111.500 |
| Memória antes/depois (bytes) | 489.098.579 / 489.014.840 | 489.024.074 / 488.941.649 |
| GPU (ms) | indisponível (-1) | indisponível (-1) |

**Aceite de não regressão global permanece parcial.** A última janela piorou
CPU/P95/GC. Não atribuir a variação somente ao host nem afirmar que não houve
regressão com esses dados. A primeira janela candidata havia sido mais rápida;
há variabilidade entre sessões. É necessário um perfil controlado do player no
hardware-alvo para separar apresentação geral/host/custo da nova coordenação.
O microbenchmark pareado abaixo certifica apenas o controlador local.

A primeira medição gráfica candidata indicou draws/SetPass/objetos/materiais
iguais, CPU 101,53 ms e P95 116,87 ms. GC global variou 14.650→19.193 bytes/
frame; **não** declarar zero GC global nem atribuir toda a variação ao lease.
O runner inicialmente usava o mesmo nome para gráficos/headless; isso foi
corrigido, e o recorte gráfico foi refeito com relatórios separados. Não usar
o arquivo sem sufixo After/p03-nexus-editor.json como prova de GPU/renderer.

Microbenchmark pareado das fontes antiga/atual NO MESMO PROCESSO (.NET,
UnityEngine vetores reais), 50 agentes, 100 aquecimentos, 300 amostras de dez
passos; ordem alternada. Primeiro resultado: mediana 0,52974→0,52115 ms,
P95 0,72777→0,76018 ms; zero bytes aquecido. Gate tolera ruído de host
(P95 ≤ anterior ×1,15 +0,02 ms), ainda exige P95 <1 ms e zero bytes. PASS.
Reteste pareado sem Unity concorrente: mediana 0,39989→0,39748 ms; P95
0,45776→0,47604 ms (acréscimo pequeno, dentro do gate, não zero overhead).
Ambas as execuções PASS/zero bytes. Isso não equivale a Profiler de
personagens/terreno/GPU; ver PairedPerf-*. Reservas isoladas: 50×1.000 frames,
zero bytes, média 0,008447 ms no último domínio.

## Build, regressão e preservação

Build Windows de runtime final já aprovado no BuildReport: Succeeded,
0 erros, 0 avisos, 307.177.399 bytes totais. Executável em
Builds/InfiniteGacha-v0.89.0-Windows/InfiniteGacha.exe.
Não houve alteração de runtime depois desse build; só testes/documentação.

P02: cinco andares/replays, dez entradas, 188 golpes, hashes idênticos.
P21: 57.552 checks, 112,35 s, hash determinístico
E31DAD95B7103DCD2E1663730810E7684D93DC624CF5242DAFDEB0D60A0B2CE1,
idêntico à v0.88.0. SourceHash da nova apresentação:
C11A174281EC68E86136C96317DE2F8D137A391B9E05D6855F12BD8C5D410566.

Suíte completa sem GPU concluída: 84 métodos, além do build Windows e captura
delimitada = 86 métodos distintos com último resultado PASS, nenhum faltante.
95 invocações totais incluem repetições e reprodução anterior; não somar isso
como 95 testes diferentes. Resultado em regression-final.json. A regressão
gráfica global continua suspensa: só o novo runner gráfico foi executado.

V068 foi interrompido pelo guarda ao detectar commit 82% (>80%); depois da
recuperação do orçamento, foi reexecutado e passou junto com todo o restante.
658 amostras do host: mínimo livre 5.497 MB, Unity privado máximo 2.680 MB;
esses são valores amostrados, não picos contínuos de hardware. Interrupção e
falha inicial de fixture permanecem no histórico. Nenhum limite elevado.
Logs brutos ficam locais, fora do commit, por metadados de host/licenciamento;
result.json/host.csv são evidências versionadas.

## Riscos restantes

- Não certifica ausência de contato artístico de braços/armas em toda pose.
- Não é ORCA/replanejador de multidão; layout sem passagem pode exigir espera.
- GC global, player em hardware-alvo, aparelhos/soak térmico não certificados.
- Android/iOS [não validado em dispositivo]. Limite visual normal mantido.
- Sequência amostrada é evidência de reprodução/correção, não aprovação artística
  final ou garantia de nenhum congestionamento possível em qualquer base.
