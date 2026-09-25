# Exportação iOS — etapas que exigem Mac

Estado em 25/09/2026: o dono não possui Mac nem conta Apple Developer. O host Windows não tem o módulo iOS Build Support. **[não validado em dispositivo]**

1. Instale o módulo iOS Build Support para Unity 2022.3.62f3 e execute `Tools/BuildIOS.ps1` no Windows para exportar `Builds/InfiniteGacha-v0.48.0-iOS-Xcode`. O script falha de modo explícito se o módulo faltar.
2. Em um Mac, instale uma versão do Xcode que contenha o SDK iOS/iPadOS 26 ou posterior. Desde 28/04/2026, a Apple exige Xcode 26+ e SDK 26+ para upload ao App Store Connect. Verifique novamente antes do envio: <https://developer.apple.com/news/upcoming-requirements/?id=04282026a>.
3. Abra o projeto exportado no Xcode. Audite o `PrivacyInfo.xcprivacy` do app e de todas as dependências segundo <https://developer.apple.com/documentation/BundleResources/privacy-manifest-files>. O template atual declara ausência de tracking/coleta; a lista de APIs com motivo obrigatório **não foi auditada em Xcode**. Corrija as declarações se a análise do binário mostrar uso efetivo. Não invente motivos.
4. Com uma conta Apple Developer, defina Bundle Identifier definitivo, equipe de assinatura e provisioning; execute em iPhone e iPad físicos em paisagem. Valide toque, safe area/notch, suspensão, retorno, save, baixa memória, FPS e aquecimento.
5. Faça Archive, validação do Xcode, envio ao TestFlight e teste de instalação/atualização com save antigo. Só então marque iOS como validado e considere publicação.

O Unity 2022.3.62f3 exportar código compatível com Xcode 26 **não foi comprovado** neste host. Não atualizar Unity sem aprovação. Os ícones finais, launch screen e a auditoria de permissões/Privacy Manifest ainda dependem de arte e teste no Mac.
