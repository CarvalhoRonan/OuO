# Catálogo de tweaks do OuO 1.1.0

Este catálogo cobre as **156 preferências e os 23 seletores de alternativas** da **1.1.0 prévia 1**. Os nomes acompanham a interface em português; opções indisponíveis dependem da edição, versão e recursos do Windows.

[Voltar ao guia](TUTORIAL-1.1.0.md#tweaks) · [Testes para a versão estável](VALIDACAO-ESTAVEL-1.1.0.md)

## Como aplicar e restaurar

Use **Checar todos**, leia a descrição ao passar o mouse, escolha somente os ajustes desejados e confirme **Aplicar selecionados**. Em menus, **Manter configuração atual** evita solicitar uma nova alternativa. Em caixas simples, desmarcar uma opção não desfaz uma alteração anterior: use **Restaurar todos** ou o histórico da operação.

O estado **Ativado** indica que a preferência nomeada corresponde à leitura; por exemplo, “Desativar captura” ativado significa que a captura foi desativada. Não significa que todos os recursos do Windows estejam ligados. Um estado não identificado não deve ser tratado como falha ou autorização para corrigir.

As ações de remoção de aplicativos, OneDrive, BitLocker, hibernação, F8 e permissões ficam explicadas no [guia principal](TUTORIAL-1.1.0.md#tweaks). Não fazem parte da contagem de 156 preferências de Registro.

## Compatibilidade e cuidados

Os ajustes deste catálogo permanecem no grupo **Recurso em fase de testes**. Configurações de segurança, rede, serviços e energia podem interromper funções. Prefira manter alertas e registros de falha habilitados. Ajustes legados de Internet Explorer, Bloco de Notas, barra de tarefas e IME só têm efeito nos componentes compatíveis; não são otimizações universais.

## Jogos e periféricos

6 preferências.

| Preferência | O que faz | Alternativas |
|---|---|---|
| Desativar captura de jogos em segundo plano | Desativa as preferências de captura do Game DVR do usuário. A disponibilidade depende da edição e dos aplicativos Xbox instalados. | Aplicar ajuste |
| Desativar aceleração do mouse | Desativa a precisão aprimorada do ponteiro para a conta atual. Pode exigir sair e entrar na sessão. | Aplicar ajuste |
| Ativar Modo de Jogo | Solicita o Modo de Jogo do Windows. O efeito depende do jogo e do sistema. | Aplicar ajuste |
| Desativar atalho das Teclas de Aderência | Evita ativação acidental ao pressionar Shift repetidamente. Altera uma preferência de acessibilidade; mantenha ativa se você depende desse recurso. | Aplicar ajuste |
| Desativar MPO para teste de cintilação | Ajuste avançado de compatibilidade para diagnosticar cintilação de vídeo. Pode aumentar consumo ou piorar reprodução. Requer reinicialização; restaure se não melhorar. | Aplicar ajuste |
| Desabilitar integração do Game Bar | Isto desabilitará a integração do Game Bar com jogos e controles. Isso impede os popups irritantes do ms-gamebar ao iniciar jogos ou conectar um controle. | Aplicar ajuste |

## Privacidade e telemetria

17 preferências.

| Preferência | O que faz | Alternativas |
|---|---|---|
| Reduzir sugestões e instalações promocionais | Desativa uma preferência de conteúdo sugerido do Windows. Nem toda sugestão é controlada por esse valor. | Aplicar ajuste |
| Restringir localização de aplicativos e sistema | Política para negar localização aos aplicativos; aplicativos de mapas e clima podem perder funções. | Aplicar ajuste |
| Ocultar página de componentes de IA nas Configurações | Oculta a página de componentes de IA das Configurações. Não remove todos os modelos ou recursos de IA do Windows. | Aplicar ajuste |
| Desativar identificador de publicidade | Desativa o identificador de publicidade do usuário para aplicativos que utilizam essa preferência. | Aplicar ajuste |
| Reduzir diagnósticos opcionais | Solicita o nível mínimo permitido pela edição. Políticas corporativas podem prevalecer; não elimina toda comunicação com a Microsoft. | Aplicar ajuste |
| Desativar experiências personalizadas | Solicita que dados de diagnóstico não sejam usados para dicas, recomendações e experiências personalizadas. A edição e as políticas podem limitar o efeito. | Aplicar ajuste |
| Desativar experiência de boas-vindas promocional | Reduz a experiência de boas-vindas do Windows após atualizações quando a política é respeitada. | Aplicar ajuste |
| Reduzir aplicativos e conteúdo promocional | Solicita desativar experiências de consumidor. A política é restrita em algumas edições; não remove aplicativos já instalados. | Aplicar ajuste |
| Desativar publicação do histórico de atividades | Impede a publicação e o envio das atividades pela política do Windows; não apaga o histórico já armazenado. | Aplicar ajuste |
| Desativar Copilot onde disponível | Aplica a política de desativação do Copilot em versões que a respeitam; não remove outros recursos de IA. | Aplicar ajuste |
| Desabilitar rastreamento de localização do Encontrar Meu Dispositivo | Isto desabilitará a funcionalidade 'Encontrar Meu Dispositivo', que periodicamente envia a localização do seu dispositivo para a Microsoft. Esta funcionalidade usa políticas, que bloqueiam certas configurações. | Aplicar ajuste |
| Desabilitar dicas e truques na tela de bloqueio | Isto desabilitará a opção de destaque da tela de bloqueio e desabilitará as dicas, truques e fatos divertidos que aparecem na tela de bloqueio. | Aplicar ajuste |
| Desabilitar Windows Recall | Isto desabilitará o Windows Recall, uma funcionalidade de IA que fornece acesso rápido a arquivos, apps e atividades recentemente usados. Esta funcionalidade usa políticas, que bloqueiam certas configurações. | Aplicar ajuste |
| Desabilitar Click To Do, análise de IA de texto e imagem | Isto desabilitará o Click To Do, que fornece funcionalidades de análise de IA de texto e imagem no Windows. Esta funcionalidade usa políticas, que bloqueiam certas configurações. | Aplicar ajuste |
| Impedir que o serviço de IA inicie automaticamente | Isto definirá o serviço WSAIFabricSvc para inicialização manual, impedindo que o serviço inicie automaticamente com o Windows. | Aplicar ajuste |
| Ocultar anúncios do Microsoft 365 Copilot na Página Inicial de Configurações | Isto desabilitará os anúncios do Microsoft 365 Copilot que aparecem na página inicial de Configurações. | Aplicar ajuste |
| Desativar Experiências e Telemetria | Desativa a inicialização do serviço de experiências conectadas e telemetria no próximo boot. Não elimina toda comunicação de diagnóstico. | Aplicar ajuste |

## Iniciar e barra de tarefas

31 preferências.

| Preferência | O que faz | Alternativas |
|---|---|---|
| Pesquisa na barra de tarefas | Define como a pesquisa aparece na barra: oculta, ícone, rótulo ou caixa. Não desativa o serviço de pesquisa. | Oculta; Somente ícone; Ícone com rótulo; Caixa de pesquisa |
| Alinhamento da barra de tarefas | Posiciona os ícones da barra de tarefas no centro ou à esquerda. Requer Windows 11. | Centralizado; À esquerda |
| Seção Todos os aplicativos no Iniciar | Escolhe a apresentação da lista de aplicativos no menu Iniciar. Os modos disponíveis dependem da versão do Windows. | Oculta; Por categorias; Grade; Lista |
| Abas de aplicativos no Alt+Tab | Define quantas abas de aplicativos compatíveis aparecem junto às janelas ao usar Alt+Tab. | Não mostrar abas; Até 3 abas; Até 5 abas; Até 20 abas |
| Combinar botões na tela principal | Define quando janelas do mesmo programa são agrupadas na barra da tela principal. | Sempre; Quando estiver cheia; Nunca |
| Combinar botões nas outras telas | Define o agrupamento das janelas nas barras dos monitores secundários. | Sempre; Quando estiver cheia; Nunca |
| Aplicativos da barra em vários monitores | Escolhe em quais monitores os botões dos aplicativos aparecem. Só afeta configurações com várias telas. | Em todas as telas; Principal e tela do aplicativo; Somente na tela do aplicativo |
| Desativar central de notificações e avisos | Oculta a central e notificações do Windows; pode também afetar o calendário da barra de tarefas. Você poderá deixar de ver avisos importantes. | Aplicar ajuste |
| Página inicial das Configurações | Mostra ou oculta a página inicial do aplicativo Configurações, preservando as restrições de outras páginas. | Mostrar; Ocultar |
| Ocultar sugestões da web na pesquisa do Iniciar | Solicita ocultar sugestões de pesquisa da web no menu Iniciar; políticas da edição podem prevalecer. | Aplicar ajuste |
| Ocultar recomendações do Iniciar | Desativa conteúdo recomendado do Iniciar onde o Windows respeita esta preferência. | Aplicar ajuste |
| Ocultar botão Visão de Tarefas | Esconde o botão da barra de tarefas; o atalho de teclado continua disponível. | Aplicar ajuste |
| Mostrar barras de rolagem sempre | Mantém barras de rolagem visíveis onde o Windows respeita esta preferência. | Aplicar ajuste |
| Ativar Num Lock ao iniciar sessão | Altera a preferência desta conta; não garante o estado na tela anterior ao login. | Aplicar ajuste |
| Mostrar mensagens detalhadas na entrada | Exibe mais detalhes de inicialização e encerramento na tela de login. | Aplicar ajuste |
| Remover desfoque da tela de entrada | Desativa o fundo acrílico da tela de entrada em versões compatíveis. | Aplicar ajuste |
| Ocultar Widgets na barra de tarefas | Oculta o botão Widgets da barra de tarefas. O recurso do Windows continua instalado. | Aplicar ajuste |
| Mostrar Finalizar tarefa no clique direito | Habilita o comando de encerrar aplicativo pelo botão da barra de tarefas em versões que o suportam. | Aplicar ajuste |
| Ocultar tela de bloqueio | Solicita ignorar a tela de bloqueio em edições que respeitam esta política; a autenticação continua obrigatória. | Aplicar ajuste |
| Desabilitar integração do Vincular ao Celular no Menu Iniciar | Isto removerá a integração do Vincular ao Celular no Menu Iniciar quando você tiver um dispositivo móvel conectado ao seu PC. | Aplicar ajuste |
| Ocultar ícone do Chat (meet now) na barra de tarefas | Isto desabilitará o ícone do Chat (meet now) na barra de tarefas. | Aplicar ajuste |
| Habilitar comportamento 'Último clique ativo' para apps da barra de tarefas | Quando habilitado, clicar em um app na barra de tarefas mudará para a última janela ativa desse app, em vez de mostrar apenas a visualização em miniatura. | Aplicar ajuste |
| Solicitar layout anterior do Iniciar (25H2) | Solicita o layout anterior do Iniciar em versões compatíveis da 25H2. O Windows pode ignorar essa preferência. | Aplicar ajuste |
| Mostrar porcentagem de bateria na bandeja | Solicita a porcentagem da bateria na bandeja em versões que oferecem esse recurso. | Aplicar ajuste |
| Sempre mostrar Todos Ícones e Notificações na Barra de Tarefas | Solicita que os ícones e notificações da bandeja fiquem sempre visíveis no modelo de barra compatível. | Aplicar ajuste |
| Bloquear Barra de Tarefas | Bloqueia a posição e o tamanho da barra de tarefas nas versões que permitem movê-la. | Aplicar ajuste |
| Usar Ícones Pequenos na Barra de Tarefas | Solicita ícones menores no modelo de barra de tarefas compatível. Versões recentes podem ignorar o valor. | Aplicar ajuste |
| Ocultar Contatos na Barra de Tarefas | Oculta o botão Contatos da barra nas versões que ainda possuem essa integração. | Aplicar ajuste |
| Relógio da Barra de Tarefas exibe os segundos | Solicita a exibição dos segundos no relógio da barra de tarefas compatível. | Aplicar ajuste |
| Desativar "Programas Recém-Instalados" | Oculta o destaque de programas recém-instalados no menu Iniciar compatível. | Aplicar ajuste |
| Ocultar Barra de Idioma na Barra de Tarefas | Oculta a barra de idioma onde a configuração clássica é respeitada. | Aplicar ajuste |

## Explorador e área de trabalho

30 preferências.

| Preferência | O que faz | Alternativas |
|---|---|---|
| Abrir o Explorador em | Define a pasta inicial ao abrir uma nova janela do Explorador. Não move nem exclui arquivos. | Início; Este Computador; Downloads; OneDrive |
| Letras das unidades | Escolhe a posição das letras C:, D: etc. nos nomes das unidades do Explorador. | Antes do nome; Depois do nome; Antes, somente em unidades de rede; Ocultas |
| Este Computador na área de trabalho | Mostra, oculta ou devolve ao padrão este ícone da área de trabalho. Os arquivos e programas continuam no computador. | Padrão do Windows; Mostrar; Ocultar |
| Lixeira na área de trabalho | Mostra, oculta ou devolve ao padrão este ícone da área de trabalho. Os arquivos e programas continuam no computador. | Padrão do Windows; Mostrar; Ocultar |
| Painel de Controle na área de trabalho | Mostra, oculta ou devolve ao padrão este ícone da área de trabalho. Os arquivos e programas continuam no computador. | Padrão do Windows; Mostrar; Ocultar |
| Pasta do usuário na área de trabalho | Mostra, oculta ou devolve ao padrão este ícone da área de trabalho. Os arquivos e programas continuam no computador. | Padrão do Windows; Mostrar; Ocultar |
| Rede na área de trabalho | Mostra, oculta ou devolve ao padrão este ícone da área de trabalho. Os arquivos e programas continuam no computador. | Padrão do Windows; Mostrar; Ocultar |
| Bibliotecas na área de trabalho | Mostra, oculta ou devolve ao padrão este ícone da área de trabalho. Os arquivos e programas continuam no computador. | Padrão do Windows; Mostrar; Ocultar |
| Arquivos ocultos no Explorador | Controla a exibição de arquivos ocultos e protegidos no Explorador. Mostrar arquivos protegidos aumenta o risco de apagá-los por engano. | Ocultar; Mostrar arquivos ocultos; Mostrar ocultos e protegidos (avançado) |
| Mostrar extensões dos arquivos | Mostra .exe, .pdf e outras extensões no Explorador. Pode exigir reabrir as janelas. | Aplicar ajuste |
| Permitir caminhos longos | Habilita suporte a caminhos longos para aplicativos que também suportam esse recurso. Exige administrador e pode requerer reinicialização. | Aplicar ajuste |
| Usar modelo genérico nas pastas do Explorador | Solicita o modelo genérico para novas pastas. Preserva as visualizações existentes e não promete aplicá-lo a todas elas; encerre a sessão depois. | Aplicar ajuste |
| Ocultar entradas duplicadas de unidades removíveis | Por padrão, o Windows mostra unidades removíveis tanto em 'Este Computador' quanto no painel de navegação com sua própria entrada. Habilite esta configuração para mostrar unidades removíveis apenas em 'Este Computador'. | Aplicar ajuste |
| Ocultar 'Inicial' do painel de navegação | Oculta a seção 'Inicial' do painel de navegação do Explorador de Arquivos. Aviso: os atalhos do Acesso rápido podem não ser atualizados até você reiniciar o PC ou o Explorador de Arquivos. | Aplicar ajuste |
| Ocultar 'Galeria' do painel de navegação | Oculta a seção 'Galeria' do painel de navegação do Explorador de Arquivos. | Aplicar ajuste |
| Ocultar 'OneDrive' do painel de navegação | Oculta a seção 'OneDrive' do painel de navegação do Explorador de Arquivos. | Aplicar ajuste |
| Ocultar pasta 'Objetos 3D' em 'Este Computador' | Oculta a pasta 'Objetos 3D' do painel de navegação do Explorador de Arquivos. | Aplicar ajuste |
| Ocultar pasta 'Músicas' em 'Este Computador' | Oculta a pasta 'Músicas' do painel de navegação do Explorador de Arquivos. | Aplicar ajuste |
| Adicionar pastas comuns de volta à página 'Este Computador' | Esta configuração adicionará pastas comuns como Área de Trabalho, Documentos, Downloads, Músicas, Imagens e Vídeos de volta à página 'Este Computador' no Explorador de Arquivos. | Aplicar ajuste |
| Ocultar opção 'Incluir na biblioteca' no menu de contexto | Oculta a opção 'Incluir na biblioteca' do menu de contexto do Explorador de Arquivos. | Aplicar ajuste |
| Ocultar opção 'Dar acesso a' no menu de contexto | Oculta a opção 'Dar acesso a' do menu de contexto do Explorador de Arquivos. | Aplicar ajuste |
| Ocultar opção 'Compartilhar' no menu de contexto | Oculta a opção 'Compartilhar' do menu de contexto do Explorador de Arquivos. | Aplicar ajuste |
| Evitar adição de texto ao criar um "Atalho" | Impede o acréscimo do texto de atalho ao nome de novos atalhos. Não renomeia os já existentes. | Aplicar ajuste |
| Minimizar Ribbon | Deixa recolhida a faixa de comandos do Explorador clássico. Não modifica a barra de comandos dos Exploradores sem Ribbon. | Aplicar ajuste |
| Desativar Reprodução Automática | Desativa a preferência de Reprodução Automática para mídias/dispositivos abrangidos pela política. | Aplicar ajuste |
| Iniciar janelas de pastas em processo separado | Solicita janelas de pastas em processo separado do Explorador. Pode aumentar o consumo de memória. | Aplicar ajuste |
| Mostrar sempre a Barra de Menus | Mantém visível a barra de menus do Explorador clássico compatível. | Aplicar ajuste |
| Mostrar caminho completo se Windows Explorer estiver minimizado | Solicita o caminho completo no título do Explorador clássico. Não move nem renomeia pastas. | Aplicar ajuste |
| Não exiba Pastas Usadas com Frequência no Acesso Rápido | Oculta as pastas frequentes no Acesso Rápido do Explorador. | Aplicar ajuste |
| Não exiba Arquivos Usados Recentemente em Acesso Rápido | Oculta os arquivos recentes no Acesso Rápido do Explorador; não exclui os arquivos. | Aplicar ajuste |

## Aparência e janelas

13 preferências.

| Preferência | O que faz | Alternativas |
|---|---|---|
| Transparência do Windows | Liga ou desliga transparências do Windows. Desativar pode reduzir o trabalho gráfico em máquinas simples. | Desativada; Ativada |
| Encaixe de janelas | Ativa ou desativa o encaixe automático das janelas ao arrastá-las para as bordas. | Ativado; Desativado |
| Destaques da área de trabalho | Escolhe se o Windows troca o papel de parede e se mostra o atalho de informações da imagem. | Ativados, com atalho; Ativados, sem atalho; Desativados |
| Qualidade do papel de parede JPEG | Escolhe a compressão JPEG usada pelo Windows no papel de parede. 100% pode aumentar o uso de memória da imagem. | 60%; Padrão do Windows; 100% |
| Reduzir animação de janelas | Desativa a preferência de animação de minimizar/maximizar. Encerre a sessão para refletir a mudança em todos os componentes. | Aplicar ajuste |
| Reduzir atraso dos menus | Configura a preferência de abertura dos menus clássicos para 200 ms. É um ajuste de interface, sem promessa de ganho de processamento. | Aplicar ajuste |
| Priorizar desempenho nos efeitos visuais | Solicita o perfil de efeitos visuais de melhor desempenho. Pode reduzir animações e transparência. | Aplicar ajuste |
| Habilitar tema escuro para o sistema e apps | Isto definirá o tema do app e do sistema para o modo escuro. | Aplicar ajuste |
| Desabilitar sugestões de apps ao encaixar janelas | Isto desabilitará as sugestões de apps quando você encaixar janelas nas laterais ou cantos da tela. | Aplicar ajuste |
| Ocultar painel de layouts de snap no topo da tela e no botão de maximizar | Isto desabilitará o painel de layouts de snap que aparece quando você passa o mouse sobre o botão de maximizar ou arrasta janelas para o topo da tela. | Aplicar ajuste |
| Mostrar cor no Menu Iniciar, Barra de Tarefas, Central de Ações e Barra de Título | Solicita a cor de destaque no Iniciar, barra de tarefas, Central de Ações e títulos compatíveis. | Aplicar ajuste |
| Aplicar verde OuO à barra de título inativa | Define o verde previsto pelo OuO para títulos de janelas inativas compatíveis. | Aplicar ajuste |
| Desativar o Foco do Windows na Tela de Bloqueio | Solicita desativar o conteúdo Windows Spotlight na tela de bloqueio compatível. | Aplicar ajuste |

## Energia e inicialização

3 preferências.

| Preferência | O que faz | Alternativas |
|---|---|---|
| Desativar rede durante a suspensão conectada | Por padrão, dispositivos que suportam Modern Standby mantêm conectividade de rede durante o modo de suspensão. Desabilitar a conectividade de rede durante o Modern Standby pode ajudar a economizar bateria. | Aplicar ajuste |
| Desabilitar inicialização rápida | A inicialização rápida ajuda seu PC a iniciar mais rapidamente após o desligamento, salvando uma imagem do sistema em disco. Desabilitar a inicialização rápida pode ajudar com certos problemas, mas pode resultar em tempos de inicialização um pouco mais longos. | Aplicar ajuste |
| Solicitar suspensão S3 (requer firmware compatível) | Solicita suspensão S3 em vez de Modern Standby. Depende do firmware; pode deixar a máquina sem suspensão se S3 não existir. | Aplicar ajuste |

## Windows Update

4 preferências.

| Preferência | O que faz | Alternativas |
|---|---|---|
| Desativar compartilhamento P2P de atualizações | Usa modo HTTP sem compartilhamento por pares na Otimização de Entrega. Mantém o Windows Update e as proteções do sistema ativos. | Aplicar ajuste |
| Impedir que receba atualizações assim que estiverem disponíveis | Isto impedirá que seu PC esteja entre os primeiros a receber novas atualizações que não sejam de segurança. Seu PC ainda receberá essas atualizações eventualmente. | Aplicar ajuste |
| Impedir reinicializações automáticas após atualizações enquanto conectado | Isto impedirá que seu PC reinicie automaticamente após atualizações enquanto qualquer usuário estiver conectado. | Aplicar ajuste |
| Desativar atualizações de drivers pelo Windows Update | Impede que o Windows baixe e instale atualizações de drivers automaticamente por meio das atualizações de qualidade regulares do Windows. O Windows ainda pode instalar drivers automaticamente para novos dispositivos. Os drivers incluídos em atualizações de segurança, críticas ou de recursos ainda podem ser instalados. | Aplicar ajuste |

## Conectividade

2 preferências.

| Preferência | O que faz | Alternativas |
|---|---|---|
| Preferência IPv4 / IPv6 (avançado) | A preferência IPv4 mantém IPv6 disponível. Desativar IPv6 ou Teredo pode afetar rede corporativa, VPN e jogos Xbox. Exige reinicialização. | Ativar IPv4 e IPv6; Preferir IPv4; Desativar IPv6; Desativar somente Teredo |
| Desativar Compartilhamento de Conexão | Desativa a inicialização do Compartilhamento de Conexão. Pode impedir hotspot e compartilhamento de internet. | Aplicar ajuste |

## Aplicativos e navegadores

29 preferências.

| Preferência | O que faz | Alternativas |
|---|---|---|
| Impedir aplicativos acompanhantes de dispositivos | Impede a busca de metadados de dispositivos pela rede. Pode impedir a instalação automática de aplicativos do fabricante; drivers e recursos devem ser revisados depois. | Aplicar ajuste |
| Desativar pré-carregamento e segundo plano do Edge | Desativa Startup Boost e a permanência do Edge em segundo plano. Pode tornar a primeira abertura mais lenta; não desinstala o navegador. | Aplicar ajuste |
| Reduzir personalização e compras no Edge | Solicita desativar relatórios de personalização e o assistente de compras. Políticas podem variar com a versão do navegador. | Aplicar ajuste |
| Ocultar Rewards, carteira e VPN do Brave | Aplica políticas do Brave para esses recursos opcionais. Pode desabilitar funcionalidades utilizadas por você; reinicie o navegador. | Aplicar ajuste |
| Solicitar uso do novo Outlook | Preferência para instalações do Outlook compatíveis. Exige que a versão nova esteja instalada e que sua conta seja suportada; não converte arquivos nem instala o Office. | Aplicar ajuste |
| Desabilitar funcionalidades de IA no Microsoft Edge | Isto desabilitará funcionalidades de IA no Microsoft Edge, como a barra lateral com IA e funcionalidades do Copilot. Esta funcionalidade usa políticas, que bloqueiam certas configurações. | Aplicar ajuste |
| Desabilitar funcionalidades de IA no Google Chrome | Solicita pelas políticas previstas a desativação de integrações de IA do Chrome. O efeito depende da versão; não garante a remoção de todos os modelos locais. | Aplicar ajuste |
| Desabilitar funcionalidades de IA no Paint | Isto desabilitará funcionalidades de IA no Paint, como a geração e edição de imagens com IA. Esta funcionalidade usa políticas, que bloqueiam certas configurações. | Aplicar ajuste |
| Desabilitar funcionalidades de IA no Bloco de Notas | Isto desabilitará funcionalidades de IA no Bloco de Notas, como as sugestões de escrita com IA. Esta funcionalidade usa políticas, que bloqueiam certas configurações. | Aplicar ajuste |
| Restringir coinstaladores de fabricantes | Restringe coinstaladores de fabricantes durante a instalação de dispositivos. Pode impedir complementos necessários; não desinstala programas. | Aplicar ajuste |
| Não alertar ao fechar múltiplas abas | No Internet Explorer legado, reduz a confirmação ao fechar várias abas; pode facilitar o fechamento acidental. | Aplicar ajuste |
| Sempre alternar para abas quando elas são criadas | No Internet Explorer legado, muda o foco para uma aba recém-criada. | Aplicar ajuste |
| Abrir links de outros programas em uma nova aba na janela atual | No Internet Explorer legado, abre links externos em nova aba da janela atual. | Aplicar ajuste |
| Exibir todos os sites em Modo de Compatibilidade | No Internet Explorer legado, solicita o modo de compatibilidade para sites. Pode alterar a apresentação e o funcionamento deles. | Aplicar ajuste |
| Ativar Preenchimento Automático | No Internet Explorer legado, ativa as preferências de preenchimento automático previstas. | Aplicar ajuste |
| Desativar o recurso Sites Sugeridos | No Internet Explorer legado, desativa a preferência de Sites Sugeridos. | Aplicar ajuste |
| Impedir execução do Assistente de primeira execução | No Internet Explorer legado, marca o assistente inicial como concluído para evitar sua abertura. | Aplicar ajuste |
| As informações regionais não salvam em anexos | Solicita não registrar a zona de origem em novos anexos/arquivos abrangidos. Isso pode reduzir avisos de segurança; mantenha desmarcado. | Aplicar ajuste |
| Ativar o Modo de Proteção Avançada | Ativa o Modo de Proteção Avançada do Internet Explorer legado quando ele e seus complementos são compatíveis. | Aplicar ajuste |
| Ativar processos de 64-bits para Modo de Proteção Avançado | Solicita processos de 64 bits no Modo de Proteção Avançada do Internet Explorer compatível. | Aplicar ajuste |
| Bloquear Barra de ferramentas do Internet Explorer | Bloqueia a posição das barras de ferramentas do Internet Explorer legado. | Aplicar ajuste |
| Ajuste o número de downloads simultâneos para 10 | Define o limite previsto de conexões/downloads simultâneos do Internet Explorer legado em 10. | Aplicar ajuste |
| Sempre exibir janelas pop-up em nova guia | Solicita que janelas pop-up do Internet Explorer legado sejam abertas em novas abas. | Aplicar ajuste |
| Desativar Atualizações Automáticas | Controla a atualização automática do Internet Explorer legado. Não é uma opção geral de desligamento do Windows Update. | Aplicar ajuste |
| Ocultar smiley de feedback no Internet Explorer | Oculta o botão de feedback do Internet Explorer legado. | Aplicar ajuste |
| Ativar Quebra Automática de Linha | Ativa a quebra automática de linha no Bloco de Notas clássico compatível. | Aplicar ajuste |
| Mostrar Barra de Status | Solicita a barra de status no Bloco de Notas clássico compatível. | Aplicar ajuste |
| Bloquear Barra de Ferramentas do WinRAR | Bloqueia a posição da barra de ferramentas do WinRAR compatível. | Aplicar ajuste |
| Ocultar menu de contexto "Comprimir e enviar por e-mail..." adicionado pelo WinRAR | Oculta a opção de comprimir e enviar por e-mail do WinRAR no menu de contexto compatível. | Aplicar ajuste |

## Segurança e avisos

6 preferências.

| Preferência | O que faz | Alternativas |
|---|---|---|
| Desativar execução via tabela de firmware WPBT | Solicita ao Windows não executar programas anunciados pela WPBT. Pode afetar recursos do fabricante; requer reinicialização e não altera o firmware. | Aplicar ajuste |
| Reduzir aviso de arquivo RDP não assinado | Avançado: reduz uma confirmação de segurança ao abrir arquivos RDP. Use apenas arquivos de origem confiável; essa mudança não torna uma conexão remota segura. | Aplicar ajuste |
| Desabilitar criptografia automática de dispositivos do BitLocker | Para dispositivos que suportam, o Windows 11 habilita automaticamente a criptografia de dispositivos BitLocker. Desabilitar isso desligará a criptografia automática do dispositivo, mas você ainda pode habilitar manualmente a criptografia BitLocker se desejar. Unidades que já estão criptografadas com BitLocker permanecerão criptografadas quando esta configuração for aplicada. | Aplicar ajuste |
| Ocultar avisos de segurança na bandeja (legado) | Oculta avisos antigos da Central de Segurança na bandeja. Pode esconder alertas importantes; não é recomendado como otimização. | Aplicar ajuste |
| Desativar o Aviso de Segurança ao abrir programas | Reduz o aviso de abertura para extensões executáveis e scripts previstas. Diminui uma proteção de arquivos; mantenha desmarcado. | Aplicar ajuste |
| Desativar log do sistema | Desativa o registro de erros previsto no Windows Error Reporting desta conta. Prejudica o diagnóstico; não desliga todos os logs de eventos. | Aplicar ajuste |

## Serviços e desempenho

5 preferências.

| Preferência | O que faz | Alternativas |
|---|---|---|
| Restringir aplicativos em segundo plano | Preferência para aplicativos compatíveis do Windows 10; pode interromper notificações e tarefas desses aplicativos. Não se aplica ao Windows 11. | Aplicar ajuste |
| Desativar Arquivos Offline | Desativa a inicialização do serviço Arquivos Offline no próximo boot. Pode interromper acesso e sincronização de arquivos de rede offline. | Aplicar ajuste |
| Definir como manual: Mapas baixados | Define o serviço de mapas baixados como manual. Funções de mapas offline podem ser afetadas. | Aplicar ajuste |
| Definir como manual: Serviço de Armazenamento | Define o Serviço de Armazenamento como manual. Verifique os efeitos sobre manutenção e opções de armazenamento. | Aplicar ajuste |
| Agrupar serviços em menos processos svchost (avançado) | Ajusta o limite de separação acima da RAM física. Pode reduzir o número de processos, mas diminui o isolamento de serviços e pode afetar Xbox e diagnósticos. Reinicie após aplicar ou restaurar. | Aplicar ajuste |

## Sistema e entrada de texto

10 preferências.

| Preferência | O que faz | Alternativas |
|---|---|---|
| Modo do teclado IME | Escolhe o modo inicial do editor de entrada chinês IME. Não altera o idioma de todo o sistema. | Chinês; Alfanumérico |
| Desativar Limpeza Inteligente automática | Desativa a limpeza automática do Armazenamento. A limpeza manual continua disponível. | Aplicar ajuste |
| Mostrar detalhes técnicos na tela azul | Mostra parâmetros técnicos em falhas graves. Não melhora a recuperação nem evita falhas. | Aplicar ajuste |
| Interpretar relógio do hardware como UTC | Opção para cenários de dual boot. Pode mudar a interpretação da hora após reiniciar; confira fuso horário e sincronização. Não é uma otimização de desempenho. | Aplicar ajuste |
| Usar estilo clássico de menu de contexto do Windows 10 | Isto restaurará o estilo clássico do menu de contexto do Windows 10, que normalmente fica oculto atrás da entrada 'Mostrar mais opções' no novo menu de contexto do Windows 11. | Aplicar ajuste |
| \*Remover marca d'água da Edição de Educação | Solicita ocultar a identificação visual prevista para a edição Education. Não altera edição, licença ou ativação. | Aplicar ajuste |
| Ocultar botão Ajuda na Barra de Idiomas | Oculta o botão de ajuda do modelo clássico da barra de idiomas. | Aplicar ajuste |
| Definir IME padrão como Inglês | Solicita o modo alfanumérico inicial do editor chinês IME compatível. Não troca todo o idioma do Windows. | Aplicar ajuste |
| Desativar o Método de Entrada de nuvem | Desativa a preferência de sugestões de entrada em nuvem do IME compatível. | Aplicar ajuste |
| Ativar Suporte fuzzy | Ativa a correspondência aproximada de pronúncia no IME chinês compatível; não é um ajuste para jogos. | Aplicar ajuste |

Documentação de **02/12/2026**, correspondente ao catálogo compilado da versão 1.1.0.0. Uma preferência disponível e gravada não comprova efeito em todas as versões do Windows.
