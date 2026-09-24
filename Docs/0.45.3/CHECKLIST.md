# v0.45.3 — Segurança do repositório

Escopo: recuperação do projeto, Git LFS e política de trabalho. Nenhuma regra
de gameplay ou arte foi alterada. Formato de save permanece 41.

## Checkpoint

- [validado] Branch `feat/repositorio-checkpoints` criada sobre a v0.45.2.
- [validado] Commit e tag de segurança antes da limpeza do índice; tag e commit
  registrados em `Docs/RepositoryPolicy.md`.
- [validado] ZIP v0.45.2 preservado; SHA256 conferido.
- [validado] `git lfs fsck` passou e os `.blend`, `.fbx` e imagens da versão
  foram indexados por LFS.
- [validado] Save real e backup permanecem fora do repositório.

## Higiene e política

- [validado] `.gitignore` exclui gerados da Unity, IDE, ZIPs e referência privada.
- [validado] Sete arquivos já rastreados de IDE/UserSettings removidos apenas
  do índice; os arquivos locais continuam presentes.
- [validado] Política de branch, tag, checkpoint, revisão e recuperação escrita.
- [validado] Validador do repositório adicionado em `Tools/VerifyRepository.ps1`.

## Validação da versão

- [validado] 23 execuções da suíte Unity passaram, incluindo a nova verificação
  V0453 do repositório, 697 verificações históricas de domínio, Play Mode e
  troca de equipamentos.
- [validado] Build Windows v0.45.3 com 0 erros e 0 avisos.
- [validado] Capturas reais do Editor v0.45.3 inspecionadas; interface e arte
  continuam como na v0.45.2, sem alterações de apresentação nesta etapa.
- [validado] Smoke da build final Windows: sem erro, três retornos ao Nexus,
  save 41; cinco capturas reais em `Windows-Smoke-r1/`.
- [parcial] 60 FPS não foi demonstrado no Intel UHD da máquina de validação;
  esta versão não contém otimização de desempenho.
- [validado] ZIPs finais v0.45.3-r1: 822 arquivos de fonte e 139 de Windows;
  nenhum arquivo proibido ou divergente na conferência SHA256 por entrada.
  Os primeiros ZIPs v0.45.3 foram preservados como snapshot anterior ao novo teste.
- [pendente] Publicação remota da branch, tag e objetos LFS; não foi solicitada.
- [pendente] Build e teste em Android físico; nenhum dispositivo foi fornecido.
- [parcial] Objetos antigos inalcançáveis em `.git/objects` foram observados;
  conectividade dos commits passou. Nada foi apagado ou compactado à força.
