# OuO 1.1.1 — revisão em testes

Esta revisão acrescenta à área Navegação segura controles por navegador detectado: login e sincronização da conta do navegador, páginas abertas ao iniciar, execução em segundo plano e início rápido quando compatível. As páginas aceitam apenas endereços HTTP ou HTTPS sem credenciais incorporadas. Cada alteração usa o histórico do OuO para restaurar o valor anterior.

Chrome e Edge recebem as opções de conta, páginas e segundo plano; início rápido é oferecido para Edge. Firefox recebe contas e páginas; Brave recebe páginas e segundo plano. Canais do mesmo navegador podem compartilhar políticas. Vivaldi, Opera, Opera GX e LibreWolf são detectados, mas estes novos controles automáticos só aparecem quando houver uma política documentada para a função.

A visão geral passa a mostrar espaço livre, capacidade e tipo SSD/HD quando a API de armazenamento do Windows permite relacionar a unidade física ao volume. Caso não seja possível confirmar, mostra “Tipo não identificado”.

A revisão de segurança retira cinco ajustes que diminuíam avisos ou a visibilidade de erros e impede que perfis antigos os reapliquem. A compilação foi concluída. Passaram 10 testes isolados das políticas de navegador, 12 testes isolados de segurança, a verificação visual de 26 telas e os testes de aceitação que não exigem alterações administrativas. A suíte completa parou após 244 verificações porque um auxiliar de teste não pôde ser iniciado sob a proteção ativa do computador; nenhuma exceção foi criada. Instalação real de drivers, mudanças de política nos navegadores do usuário, restauração após reinício e análise da distribuição final continuam pendentes.

Esta ramificação é uma candidata para revisão, sem pacote distribuível aprovado. O [tutorial 1.1.0](TUTORIAL-1.1.0.md) e a [matriz de estabilidade](VALIDACAO-ESTAVEL-1.1.0.md) continuam como referência para as funções anteriores.
