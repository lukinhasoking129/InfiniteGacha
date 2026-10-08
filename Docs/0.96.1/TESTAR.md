# Testar em cinco passos

1. Abra GachaDemo no Unity 2022.3.62f3 e continue seu save: confira identidade,
   níveis separados, moedas e o Nexus ocupando o centro. Não use Novo Jogo
   sobre uma campanha que deseja preservar.
2. Selecione construção/residente; confira rótulo horizontal e painel contextual.
   Em HUD, habilite todas as construções e depois restaure o padrão.
3. Abra Mais → Histórias (mundo gerado, tutorial concluído), consulte o log e
   feche. Abra Próximo desafio → Preparar minha equipe; volte à Base.
4. Abra Câmera e teste zoom, movimento, giro e centralização. Ocultar HUD deve
   preservar um botão visível Mostrar HUD. Teste também com toque simulado.
5. Troque idioma/fonte/qualidade, redimensione a janela e confira proporção,
   legibilidade e navegação. Runner isolado:
   `Tools/ValidateBaseHudPolish.ps1 -FullSuite -CaptureUI -BuildWindows`.

Alternativa leve sem iniciar o Editor: `Tools/CheckNexusHudPolish.ps1`.
O parâmetro opcional `-VerifyObservedPersonalSave` compara o save à observação
de 08/10/2026; não use essa comparação como motivo para restaurar um save antigo
depois de jogar. O teste não altera os arquivos de campanha.

O runner respeita guardas de memória e usa save isolado. Proporções móveis no
Windows não certificam Android/iOS reais. Consulte CHECKLIST antes de usar
qualquer resultado como certificado de release ou desempenho.
