# Preservação — v0.86.1

- Branch feat/popup-canvas-null.
- Tag checkpoint-pre-v0861-popup-canvas: 7f60e55, anterior ao hotfix.
- Alterações preexistentes de ProjectSettings/InputManager.asset e milhares
  de capturas/logs históricos não são incluídas na correção.
- Fonte protegida de gráficos/Blender/URP, mecânicas, catálogos e schema
  de save não alterados; nenhuma dependência ou asset externo.
- Runners usam -infiniteGachaValidation, nunca a campanha pessoal como saída.

SHA256 antes dos testes (05/10/2026):

- Save e backup pessoais:
  60A3E8059DBB85ABDF35A919E91CD91486E13C201F06267C936DCCA8130C0037.
- Docs/0.45.4/golden-baseline.json:
  27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11.

Conferência final executada: os três hashes continuam idênticos.
Código e testes salvos no commit 42e4543. Nenhum save pessoal foi usado como
destino dos runners. Somente o processo Unity iniciado pelo guarda foi
interrompido por ele, ao exceder a reserva; nenhum aplicativo do dono encerrado.
