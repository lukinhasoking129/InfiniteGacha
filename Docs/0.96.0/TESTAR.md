# Como testar em cinco passos

1. Abra `Assets/Scenes/GachaDemo.unity` na Unity 2022.3.62f3. Use uma cópia isolada de save para testes destrutivos; não resete sua campanha pessoal. Entre na Base e confira ouro/gemas, nome e os três indicadores distintos.
2. Use os atalhos e **Mais**; volte de Heróis/Itens. Confira câmera, seção e seleção. Selecione duas construções do mesmo tipo e verifique nome, nível e ações da instância correta. Abra/feche os detalhes.
3. Selecione um residente, consulte sua ficha e volte. Abra atividades e próximos passos; compare os valores com as instalações. Consulte ajuda e Ajustes sem sair para o menu inicial.
4. Em **HUD**, altere objetivos, atividades, rótulos, ancoragem e ordem dos atalhos. Saia e reabra a Base; reinicie o jogo e confira persistência. Restaure o padrão. Use Observar/Mostrar HUD.
5. Teste mouse e toque simulado, fonte ampliada e EN/pseudo-localização. Arraste/role sobre os painéis: o mundo não deve receber a mesma entrada. Para regressão automatizada execute `Tools/ValidateBaseHud.ps1 -FullSuite -CaptureUI -BuildWindows` com memória/disco suficientes. O guarda não encerra programas seus.

Capturas com proporções de Android/iPhone/iPad no Windows são testes de layout, não validação em aparelho. Android/iOS: **[não validado em dispositivo]**. Não há Mac nem conta Apple Developer disponíveis nesta máquina.
