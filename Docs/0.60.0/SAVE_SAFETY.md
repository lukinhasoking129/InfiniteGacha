# Preservação de campanha — v0.60.0

Todos os runners usam `-infiniteGachaValidation`. A UI testada usa uma fixture
injetada; `Save()` não escreve no perfil pessoal nesse modo. Migração lê
clones em memória do save/backup e compara todos os campos de campanha,
retirando somente os novos metadados de progressão da comparação.

SHA-256 antes do trabalho e novamente em 29/09/2026:

- Principal: `6755A0D547ECFDBC5CD74F896278951401E5F28E4F3F3F495225C292DAC40E39`
- Backup: `9A47E07F26E40AE629FAF29F2235331F584CA70393C7764A0DFB35CE6DECD804`

As duas comparações são idênticas, incluindo a checagem após a suíte completa
e o último build/renovação do gate econômico em 29/09/2026.
Nenhum arquivo pessoal foi alterado ou
apagado por este trabalho. O envelope 44 só será gravado quando o jogador
abrir a versão nova normalmente e salvar sua campanha. Uma cópia de backup
é recomendada antes de experimentar builds; não é permitido voltar a gravar
uma campanha nova com um binário antigo.

Checkpoint de código: `checkpoint/progression-before-v060-20260928` (`cf8bd6c`).
Migração conserva recursos, níveis/EXP, heróis, equipamentos, equipes, base,
Torre e replays. Missões/replays históricos conservam a coorte de regras zero.
Classes/atributos já obtidos podem permanecer fora das novas curvas.
