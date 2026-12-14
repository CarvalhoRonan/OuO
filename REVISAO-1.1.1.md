# OuO 1.1.1 — prévia

Esta versão acrescenta à área Navegação segura controles por navegador detectado: login e sincronização da conta do navegador, páginas abertas ao iniciar, execução em segundo plano e início rápido quando compatível. As páginas aceitam apenas endereços HTTP ou HTTPS sem credenciais incorporadas. Cada alteração registra o valor anterior para restauração.

Chrome e Edge recebem as opções de conta, páginas e segundo plano; início rápido é oferecido para Edge. Firefox recebe contas e páginas; Brave recebe páginas e segundo plano. Canais do mesmo navegador podem compartilhar políticas. Vivaldi, Opera, Opera GX e LibreWolf são detectados, mas estas novas funções só são oferecidas quando há política documentada para elas.

A visão geral mostra espaço livre, capacidade e tipo SSD/HD quando a API de armazenamento do Windows permite relacionar a unidade física ao volume. Caso não seja possível confirmar, mostra “Tipo não identificado”.

A revisão de segurança retira cinco ajustes que diminuíam avisos ou a visibilidade de erros e impede que perfis antigos os reapliquem.

Validação em 14/12/2026: compilação com o cadastro existente do Google Drive, 422 verificações internas aprovadas, 10 testes isolados das políticas de navegador, 12 testes isolados de segurança e verificação visual de 26 telas. O auxiliar x86 foi recompilado a partir do código-fonte incluído. O Microsoft Defender não encontrou ameaças na compilação nem no ZIP. A resposta do Malwarebytes em 02/12/2026 informou correção heurística da detecção referente à versão anterior, sem avaliar esta nova compilação.

Esta é uma prévia. Aplicação real de políticas em múltiplos navegadores, recursos administrativos de maior impacto e classificação por outros antivírus ainda precisam de testes. O [tutorial 1.1.0](TUTORIAL-1.1.0.md) e a [matriz de estabilidade](VALIDACAO-ESTAVEL-1.1.0.md) continuam como referência para as funções anteriores.
