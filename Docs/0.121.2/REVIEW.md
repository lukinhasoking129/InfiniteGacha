# Conjunto de heróis — v0.121.2

Os nove modelos fornecidos estão integrados ao catálogo de humanos a pé.
Fontes/rigs completos e versões detalhadas preservados fora de Assets; nenhum
ZIP/master/progresso foi substituído. Corpo coberto pelo vestuário é eliminado
da cópia modular para evitar duplicação; colants não viram armadura de gameplay.

## Implementação

Treze peças de produção: dois corpos expostos, duas faces, um cabelo rígido e
superior/calça/par de botas/armadura leve em duas anatomias. Um rig42 e os clipes
existentes. Dados dos novos corpos aplicam o conjunto só à vista, sem gravar
estilo novo no herói nem alterar os fluxos determinísticos antigos. Se o conjunto
estiver incompleto/incompatível, fallback atômico para o kit anterior.

Materiais PBR fornecidos preservados e compartilhados, com máscaras numéricas
para cores de identidade e shader local compatível com o flash existente. Não
há outro controlador de animação/LOD/efeitos, pipeline novo ou pacote instalado.
Armamentos reais usam o mesmo código/sockets e três LODs já existentes.

## Provas atuais

- [Galeria real espada/escudo](UnityReview/20261023-042241/Factory-Sword.png)
- [Pistola e anatomias](UnityReview/20261023-042241/Factory-Pistol.png)
- [Arena real, fixture pausada](UnityReview/20261023-042241/Actual-Arena.png)
- [Antes atual](UnityReview/20261023-042241/01-Before-current-reference.png)
- [Depois equivalente](UnityReview/20261023-042241/02-After-current-reference.png)
- [Costas/coroa](UnityReview/20261023-042241/Female-Civil-Back.png)
- [Revisão artística e limites](ART_REVIEW.md)

Galeria usa cenas nativas Unity/renderer real. Comparação antes/depois é nova,
mesmo enquadramento/perfis/poses, não substitui histórico. Factory-* usa a fábrica
com armas Meshy; a comparação clínica usa placeholders iguais nos dois lados.
Arena é ExpeditionArenaView real com fixture descartável já existente, pausada;
não prova FPS, HUD completo, input, uma campanha jogada ou certificação de aparelho.

## Testes

Domain/20261023-041920:238.348asserções atuais, contrato anterior1.209, core505,
V1204.767, V1201 93, localização24.116; por vértice/mesh não são cenários independentes.
Save real pré-edição carregado em cópia isolada, formato46;5heróis,11equipamentos,
5equipes,5registros da Torre.5/5replays terminam e conferem com checksums gravados.
Nenhuma expectativa histórica regenerada. RevisãoPlayMode83.002asserções e PNGs.
Fábrica real mede todos os enums suportados, duas anatomias, três famílias de
vestuário e até pares de escudo não equipáveis, só como envelope conservador:
máximo14.695triLOD0, <=14renderers. Custos em FactoryCosts; não são draw calls/FPS.

Falhas das primeiras preparações/importações/capturas e custos altos permanecem
registradas, sem conversão em PASS. Produção é Pieces-r11 + HeroFallbacks-r01;
corpos completos convertidos são Bodies-r05. Fallbacks antigos só foram reduzidos
em cópias dos novos prefabs; morfos interpolados, LOD1/2 e masters preservados.

A primeira verificação de HeroInstance identificou a normalização de identidade
que já existia no início de ProceduralAvatarFactory.Build. A fixture sintética
antiga Sample foi explicitamente atualizada pela mesma regra antes de comparar
o estado canônico. Não foi alterada a regra, ocultada a falha nem relaxada a
preservação do save real; a nova vista deve deixar o herói canônico inalterado.

## Limites

[parcial] Articulação/contato visual em close, geometria angular de dedos/rostos,
dobras/UVs e LOD2 muito perto ainda admitem polimento. Uma silhueta de cabelo com
cores da identidade, não penteados inexistentes. Referências vanguarda/maga não
foram transformadas em dois modelos completos adicionais.

[pendente] BuildWindows/suíte histórica completa: gate exige evidência econômica
apagada; não restaurada, substituída ou ignorada. Compilar C# não é gerar player.
Nexus/roster completos em todos os tamanhos, sessão longa/GPU/FPS e Android/iOS
continuam sem nova certificação; [não validado em dispositivo]. Nenhuma promessa AAA.

## Como testar em cinco passos

1. Abra o projeto no Unity2022.3.62f3 e execute Assets/Scenes/GachaDemo.unity.
2. Abra um humano e uma humana na inspeção3D: corpo, rosto, cabelo, colete,
   calça e botas devem vir do conjunto novo. A frente antiga do cartão fica fixa.
3. Equipe/remova uma armadura da família leve: mostrar a peça marfim e voltar
   ao colete, sem mudar defesa, seed ou fotografia persistida.
4. Confira espada/escudo, maça, lança, besta, pistola e varinha na arena;
   distância normal, pausa/retomada e retorno à tela anterior.
5. Rode V1212HeroDomainChecks, V1212HeroPlayModeChecks e a verificação de
   ativação pelo runner guardado. Respeite80%commit/reservas; não recupere goldens.

Ativação persistida e versão0.121.2 verificáveis em Activation/Verify-*.
Verificação final passou em processo novo. Auditoria de preservação:3.368caminhos,
12alterações previstas e0inesperadas; fontes64arquivos/trêsZIPs/saves intactos.
Evidências atuais ocupam aproximadamente45MiB, incluindo falhas e backups de texto,
sem capturas4K ou recriação de históricos.
