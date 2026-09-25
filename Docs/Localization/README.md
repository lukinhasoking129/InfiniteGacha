# Localização v0.47.0

PT-BR é a fonte da verdade. `Assets/Resources/Localization/pt-BR.json` e `en.json`
são `TextAsset` empacotados, lidos por `Resources.Load`, sem rede ou arquivo
gravável em runtime. `es.json` e `ja.json` reservam o mesmo esquema; enquanto
vazios, o fallback explícito é PT-BR. O menu oferece PT-BR, EN e pseudo-loc;
não oferece ES/JA como se estivessem traduzidos.

Cada entrada tem `key` estável e `text`, ou `one`/`other` para plural. Campos
`{name}` são argumentos nomeados. Exemplo: `GameText.Get("currency.summary",
GameText.Arg("gems", 10), ...)`. `GameText.Plural("ui.housing", count)` escolhe
singular/plural e injeta `{count}`. A pseudo-loc mantém tags e placeholders,
alongando o texto visível em aproximadamente 40%. Chaves não traduzidas
caem em PT-BR; chaves ausentes mostram o ID, para facilitar o QA.

`GameText.SetLocale` dispara `Changed` e persiste o idioma no save. O
`LocalizedCanvas` adapta rótulos uGUI existentes com correspondência literal,
sem consumir RNG da campanha. Componentes novos devem usar chaves diretamente;
o adaptador literal é transitório e não traduz frases interpoladas. Testes de
save v41 preservam recursos/progresso e verificam idioma. O formato de save
permanece 41 porque só foram adicionados campos opcionais com defaults.

A janela **Infinite Gacha / Localization / Portuguese Literal Scanner** lista
literais prováveis e gera chaves candidatas. O relatório exportado é
`CSharpStrings.csv`. É inventário, não promessa de que todos sejam texto de
jogador: regras internas, diagnósticos e identificadores também podem aparecer.
As traduções EN iniciais estão individualmente marcadas como **revisão humana
pendente** em `REVIEW.csv`.

TMP 3.0.9 já está no projeto. O `LiberationSans SDF` padrão possui fallback
dinâmico `LiberationSans SDF - Fallback`; o teste Editor verifica `ç`, `Á` e
`ñ`. As telas atuais ainda usam uGUI `Text`, não TMP. JA/ZH exigirão fontes
licenciadas com glifos CJK, fallback e revisão de quebras de linha; nenhuma
fonte CJK foi incorporada nesta versão.

`V047LocalizationPlayModeChecks` captura título, Configurações e oito abas em
PT-BR, EN e pseudo, em alvos de render 16:9 e 21:9. O Canvas do Editor pode
manter a área 16:9 e letterbox no alvo 21:9; isto **não comprova** layout
ultrawide/mobile real. `layout-report.csv` contém suspeitas de
truncamento/sobreposição; confirmação visual continua obrigatória. Entrada
por toque e gamepad não faz parte desta versão (P20).
