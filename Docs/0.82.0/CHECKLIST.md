# v0.82.0 — ciclo de vida e equipamentos

- [validado] REMOVER limpa quatro slots/alias e bônus; itens existentes não são duplicados. Domínio e clique real em PlayMode.
- [validado] Mortos fora da lista Heróis/contador; registros persistentes mantidos.
- [validado] Navegação/Show do Salão exigem construção; atalho do aviso de morte oculto antes dela.
- [validado] Custódia até clicar Recolher no Salão; construção libera os registros retidos; coleta repetida bloqueada; aniquilação não recuperável.
- [validado] Equipamentos antigos presos a mortos migrados de modo idempotente, com roundtrip de disco isolado; save continua 46.
- [validado] Novos testes: 50 domínio + 20 PlayMode sem GPU. GachaDomainChecks: 505. P02: cinco andares/replays, baseline não regravada.
- [parcial] Suíte completa: 20/69 métodos passaram; V048MobileChecks interrompido pelo guarda a 81% de commit, 48 métodos não executados. Dono pediu continuar com validação parcial.
- [pendente] P21/P29 nesta versão: não executado; não alegar curva econômica revalidada.
- [pendente] Capturas reais e inspeção visual: testes gráficos suspensos pelo dono; runner opt-in disponível.
- [pendente] Build Windows 0 erros/0 avisos: não certificado nesta etapa.
- [parcial] Toque/mouse usam o mesmo Button, sem atalho obrigatório novo. Android/iOS [não validado em dispositivo].
- [parcial] Traduções EN geradas — revisão humana pendente.
- [validado] Branch/checkpoint antes das alterações; nenhum pacote novo ou caminho de arte protegido editado.
- [validado] Save e backup pessoais com SHA-256 original preservado; nenhum processo Unity/Blender de teste remanescente.

Evidências: TESTES.md, regression-final.json, domain-result.txt, playmode-result.txt e HostChecks/.
