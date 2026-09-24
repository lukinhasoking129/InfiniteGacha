# Política do repositório

Esta política vale para o projeto Unity `InfiniteGacha`. O checkpoint inicial é
o commit `ee1d38963228a61bfd45b7ff76603d2d3f4d6047`, marcado pela tag
`checkpoint/v0.45.2-before-repo-policy` na branch
`feat/repositorio-checkpoints`. O ZIP `InfiniteGacha-v0.45.2-VisualSlice.zip`
continua como segunda forma local de recuperação; seu SHA256 é
`98DB5C0C95D0AA7A5E35030633E56556FEB5BEB4560CBB29CD1BDC9FE72473F9`.

## Branches e checkpoints

1. Crie uma branch `feat/<identificador>` a partir do estado aprovado antes
   de cada pedido de implementação. `main` recebe somente trabalho revisado.
2. Antes de refatorar sistemas grandes, faça um commit de checkpoint e uma tag
   `checkpoint/v<versão>-<assunto>`. Registre o commit, a tag e a versão do save
   nas notas da tarefa. Tags de checkpoints não são movidas nem reutilizadas.
3. Commits posteriores devem reunir mudanças relacionadas e verificáveis.
   Não misture arte, regras, save e gerados em um único commit de rotina.
4. Antes de integrar na `main`, execute a suíte de domínio, testes afetados e
   build das plataformas autorizadas. Revise o diff e a checklist. Não reescreva
   uma branch compartilhada nem force push para `main`.
5. ZIPs de fonte e executável têm versão no nome. Nunca sobrescreva os antigos;
   registre SHA256 e confirme que não contêm `Library`, `Temp`, `Logs`, `obj`,
   saves nem referências privadas. Arquivos de release são cópias recuperáveis,
   mas a tag é a referência do histórico de código.

O checkpoint desta etapa é **local**. Não foi enviado ao GitHub. Para que outra
máquina recupere a mesma versão, a branch, a tag e todos os objetos Git LFS
precisam ser publicados juntos num repositório autorizado; o ZIP preservado
também pode ser transferido separadamente.

## O que entra no Git

- `Assets`, `Packages`, `ProjectSettings`, `Tools`, código, testes, documentos
  de produção e arquivos `.meta` entram no versionamento.
- `.blend`, `.fbx` e formatos de imagem/áudio/vídeo binários declarados em
  `.gitattributes` usam Git LFS. Os `.meta`, scripts e cenas continuam texto
  normal. Uma cópia nova precisa de Git LFS instalado e `git lfs pull`.
- `Library`, `Temp`, `Logs`, `Builds`, `obj`, `UserSettings`, projetos e soluções
  gerados pela IDE, arquivos `.blend1` e ZIPs versionados ficam fora do Git.
  Ignorar não apaga o arquivo local.
- `Docs/Source/Mecanicas_a_gerar.docx` contém referências privadas e permanece
  local. A auditoria registra seu SHA256, mas o arquivo não é publicado no Git
  nem nos futuros ZIPs de entrega. Não colocar imagens da obra em `Assets`.
- Saves ficam no diretório do usuário, não no projeto. Uma migração deve ser
  testada em cópia e não deve sobrescrever o save real durante a validação.

## Verificação e recuperação

Execute `Tools/VerifyRepository.ps1` para conferir tag, arquivos proibidos,
filtros LFS, integridade dos objetos e ZIP v0.45.2. Use `-RequireClean` após o
commit de uma entrega. O script apenas lê o repositório.

Para inspecionar o checkpoint sem mudar o trabalho atual, use uma nova worktree
em um diretório específico: `git worktree add --detach <diretório> checkpoint/v0.45.2-before-repo-policy`.
Depois execute `git -C <diretório> lfs pull`. Preserve essa worktree ou remova-a
somente depois de confirmar que não contém mudanças próprias. Para comparar,
use `git diff checkpoint/v0.45.2-before-repo-policy..HEAD`.

Não use `git reset --hard` como procedimento de restauração. Escolha primeiro
os arquivos ou commits necessários, confira o diff e faça uma recuperação
reversível numa branch nova.
