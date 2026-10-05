# Preservação — v0.85.0

Base: 814633b, tag checkpoint-pre-v085-popup-layering.
Branch própria: feat/popup-layering. Versão de apresentação 0.85.0;
envelope do save continua 46. Nenhuma migração necessária para ordenação de UI.

SHA256 iguais antes/depois:

| Arquivo | SHA256 |
| --- | --- |
| infinite_gacha_save.json (LocalLow/DefaultCompany/InfiniteGacha) | 7443D31D2573807AD41D728D2609CF9B3F68581936EB83BD6C0A6427F83EF647 |
| infinite_gacha_save.backup.json (mesma pasta) | 7443D31D2573807AD41D728D2609CF9B3F68581936EB83BD6C0A6427F83EF647 |
| Docs/0.45.4/golden-baseline.json | 27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11 |

Esta igualdade prova não edição desses arquivos, não execução dos replays.
Goldens não atualizados; suite P02 atual ainda pendente. Runners exigem a
flag de validação/armazenamento isolado, nunca o save pessoal como saída.

Diff vazio nos caminhos protegidos Assets/Art, Assets/Scripts/Visuals,
Tools/Blender, Tools/URP, ManhwaCharacter.shader e Materials/Characters.
Sem alteração de Packages. InputManager.asset já estava modificado antes
da tarefa e foi excluído. Capturas/logs/ZIPs preexistentes preservados.

Checagem de host posterior: 3597 MiB livres / 86% comprometido. Nenhum Unity,
Blender, build ou captura iniciado. A pressão de memória não foi atribuída
a um programa sem medição e não foram encerrados aplicativos do dono.
