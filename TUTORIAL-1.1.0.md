# Guia do OuO 1.1.0

O **Overclock's Utility Optimizer**, ou **OuO**, reúne consultas, instalação de programas e manutenção do Windows. Este guia explica os menus da **1.1.0 prévia 1**, o que cada opção faz e quando ela altera o computador.

[Baixar o programa](https://github.com/CarvalhoRonan/OuO/releases/tag/v1.1.0-preview1) · [Catálogo dos 156 tweaks](TWEAKS-1.1.0.md) · [Testes pendentes para a versão estável](VALIDACAO-ESTAVEL-1.1.0.md)

**Verificação de antivírus em revisão:** o executável desta prévia apresentou 5 detecções entre 69 motores no VirusTotal em 02/12/2026. O resultado não foi classificado como falso positivo confirmado. Veja o [registro da análise](https://www.virustotal.com/gui/file/47604a8ac6c4ff5d1e6048866506ce466043b9787fa85f02cdecebc3789fd337/detection) e preserve as proteções do computador.

## Primeiros passos

1. Extraia **todo o ZIP** e abra **OuO.exe** dentro da pasta extraída.
2. Leia o aviso inicial e clique em **Entendi, continuar**. **Sair** encerra a abertura.
3. Confira a **Visão geral**. Temperatura indisponível significa que não houve leitura confiável daquele sensor.
4. Abra a categoria desejada no menu esquerdo ou use **Buscar função**. Comece por **Checar**, **Consultar** ou **Analisar**.
5. Revise a confirmação antes de aplicar alterações. Use **Abrir como administrador** quando uma função solicitar essa permissão.

O OuO abre sem conta. Somente conexões opcionais de nuvem usam o login do respectivo serviço. Os recursos marcados **Recurso em fase de testes** ainda têm os limites descritos na [lista de validação](VALIDACAO-ESTAVEL-1.1.0.md).

## Controles usados em várias telas

| Controle | Para que serve |
|---|---|
| Checar, consultar ou analisar | Lê informações ou prepara uma lista. Analise o resultado antes de escolher uma ação de alteração. |
| Caixas de seleção e menus de alternativas | Escolhem itens ou estados desejados. Leia a descrição ao passar o mouse; o botão de aplicar confirma o conjunto. |
| Resultados e Ver detalhes técnicos | Mostram o resumo e a saída completa da ferramenta. **Limpar** apaga o texto exibido, preservando eventos do Windows e backups. |
| Atividades e resultados | Mostra a tarefa em execução, etapas, progresso e resultados. Tarefas independentes podem ocorrer juntas; operações conflitantes aguardam a sua vez. |
| Porcentagem | Aparece quando existe total conhecido ou progresso fornecido pela ferramenta. Uma barra sem porcentagem não permite calcular o tempo restante com precisão. |
| Cores e mensagens | Verde acompanha sucesso ou estado positivo; vermelho acompanha falha ou desativação; avisos e estados desconhecidos precisam ser lidos. A cor não substitui o texto. |
| Relatar problema ou Preparar relatório | Prepara texto que você pode revisar, copiar ou salvar. O envio a terceiros é uma decisão sua. |
| Reinicialização pendente | Permite deixar para depois, agendar em 60 segundos ou cancelar um reinício agendado pelo OuO. Salve o trabalho antes de reiniciar. |
| Teclado | **Ctrl+L** leva à busca de funções e **F6** alterna o foco da navegação. Use Tab para percorrer controles. |

Ao trocar de tela, controles e resultados permanecem nesta sessão. Isso não significa que todos os resultados sejam gravados para uma próxima abertura.

## Início

### Visão geral

| Opção | O que faz |
|---|---|
| Informações do computador | Identifica Windows, processador, placa de vídeo, placa-mãe, RAM e espaço das unidades. |
| Uso e temperaturas | Mostra as leituras disponíveis de CPU, memória, GPU, CPU/GPU/VRM e discos. Sensores dependem do equipamento e das permissões. |
| Reiniciar sensores | Reinicia o leitor de sensores do OuO e tenta obter novas leituras. |
| Preparar driver de sensores | Oferece o driver oficial PawnIO quando necessário. A instalação é confirmada pelo usuário; não cria sensores que o hardware não fornece. |
| Atualizar diagnóstico | Refaz a identificação do sistema. |
| Abrir como administrador | Reabre o aplicativo com a permissão necessária às funções administrativas. |
| Liberar memória dos aplicativos | Reduz a memória residente de aplicativos elegíveis; o Windows pode carregar essas páginas novamente depois. |
| Boost de desempenho | Ativa o plano **Alto desempenho** e permite restaurar o plano anterior. Pode aumentar consumo e temperatura; não faz overclock. |
| Resolução da tela | Escolhe um modo informado pelo monitor/driver. A alteração temporária volta em 15 segundos sem confirmação; também há **Manter**, **Reverter** e **Restaurar resolução original**. |
| Criar ponto agora | Solicita um ponto de restauração. **Configurar proteção** abre a Proteção do Sistema, necessária para criar pontos. |

### Recomendações

Marque **Jogos, Estudo, Trabalho, Streaming, Programação, Criação de conteúdo** ou **Uso básico** e clique em **Analisar este PC**. O OuO combina esses usos com verificações como memória e espaço livre. **Analisar agora** atualiza o diagnóstico do centro de recomendações.

As sugestões não são aplicadas automaticamente. **Adicionar programas à fila** coloca os aplicativos sugeridos na instalação para você revisar.

## Desempenho

### Memória e desempenho

| Opção | O que faz |
|---|---|
| Perfil para pouca memória | Orienta a revisão de inicialização, efeitos visuais e paginação. Os botões abrem as ferramentas do Windows e o Gerenciador de Tarefas. |
| Ver planos de energia | Lista os planos disponíveis. **Alto desempenho**, **Equilibrado** e **Restaurar plano anterior** alteram ou recuperam a seleção. |
| Compactação de memória | Consulta, ativa ou desativa a compactação gerenciada pelo Windows; permite restaurar o estado anterior salvo. |
| Liberação automática de memória | Opção voluntária que atua em aplicativos minimizados e ociosos após uso elevado de RAM por 30 segundos. Escolha o limite de 80%, 85%, 90% ou 95% e o intervalo mínimo de 5, 10, 15, 30 ou 60 minutos; clique em **Salvar configuração**. |
| Limpeza de disco do Windows | Abre o utilitário nativo de limpeza. |

A liberação automática funciona enquanto o OuO estiver aberto, inclusive na bandeja. Ela não aumenta a RAM física e não garante melhora de desempenho.

### Tweaks

1. Use **Buscar ajuste** e o filtro de categoria.
2. Clique em **Checar todos** para ler os estados. A checagem atualiza as caixas e os seletores e mostra um resumo no OuO.
3. Escolha os ajustes. **Manter configuração atual** não solicita uma nova alternativa; desmarcar uma caixa, por si só, não restaura um ajuste já aplicado.
4. Clique em **Aplicar selecionados**, revise a lista e confirme.
5. Para voltar, use **Restaurar todos** ou a restauração por operação em **Histórico e restauração**.

**Selecionar recomendados** marca uma seleção inicial para revisão; **Limpar seleção** retira as escolhas. A barra de ações acompanha a rolagem.

As 156 preferências ficam em 12 categorias: jogos e periféricos; privacidade e telemetria; Iniciar e barra de tarefas; Explorador e área de trabalho; aparência e janelas; energia e inicialização; Windows Update; conectividade; aplicativos e navegadores; segurança e avisos; serviços e desempenho; sistema e entrada de texto. Veja [cada ajuste e suas alternativas no catálogo](TWEAKS-1.1.0.md).

Além das preferências, há estas ações:

| Opção | O que faz |
|---|---|
| OneDrive | Checa arquivos locais e solicita a remoção do cliente. Se encontrar arquivos somente online, permite cancelar, continuar sem baixá-los ou baixar antes de remover. Continuar sem baixar não cria cópias locais desses arquivos. |
| Hibernação | Consulta os modos de suspensão disponíveis e ativa/desativa a hibernação. Desativar pode afetar a Inicialização Rápida. |
| Armazenamento reservado | Consulta, ativa ou desativa a reserva usada pelo Windows, quando suportada. |
| BitLocker | Consulta a criptografia, abre o gerenciamento nativo ou inicia a descriptografia da unidade Windows. Guarde a chave de recuperação antes de alterar. |
| Bloqueios Razer e Logitech | Restringem a gravação nos locais de instalação automática previstos. Não desinstalam programas existentes; as permissões anteriores são guardadas. |
| Busca da Store pelo cache | Restringe a atualização de um cache específico. Pode prejudicar seu uso até restaurar as permissões. |
| Remover Widgets | Solicita a remoção dos pacotes correspondentes do usuário atual. |
| Copilot e Recall | Solicita a remoção dos apps Copilot previstos e desativa Recall quando esse recurso existe e está habilitado. |
| Desinstalação do Edge | Aciona o desinstalador do fabricante e preserva o perfil pelo fluxo do OuO. O Windows pode recusar ou reinstalar o navegador. |
| Telemetria Adobe | Acrescenta os domínios previstos à lista de bloqueio, que pode ser revisada em **Navegação segura**. Pode afetar funções online. |
| Desempenho Máximo | Adiciona o plano quando o Windows aceita. A ativação do plano é feita em **Memória e desempenho**. |
| F8 e recuperação | Consulta o menu de inicialização e o ambiente de recuperação; ativa/desativa o menu F8 legado quando disponível. A mudança de boot salva BCD, mas não salva a chave BitLocker. |
| Perfis de manutenção | Salva a seleção de tweaks, carrega uma seleção para revisão e abre a pasta dos perfis. Carregar não aplica automaticamente. |

**Restaurar todos** recupera ajustes de Registro e permissões registrados pelo OuO. Não reinstala aplicativos removidos nem desfaz universalmente ações de disco, boot, criptografia ou OneDrive.

### Inicialização

| Opção | O que faz |
|---|---|
| Aplicativos ao entrar no Windows | Ativa/desativa entradas Run do usuário atual por checkbox, com confirmação. Entradas de máquina aparecem somente para consulta. |
| Atalhos da pasta Inicializar | Lista atalhos, abre a pasta e permite remover o atalho selecionado. Isso não desinstala o aplicativo. |
| Adicionar à inicialização | Escolha um arquivo/atalho/aplicativo ou informe uma página da web e crie seu atalho de abertura ao entrar no Windows. |
| OuO na bandeja | Configura a abertura minimizada e o monitoramento disponível na bandeja. O menu da bandeja permite **Abrir OuO** e **Encerrar**. |
| Atualizar lista ou atalhos | Refaz a consulta; **Ferramenta nativa** abre o gerenciador de inicialização do Windows. |

## Armazenamento

### Armazenamento

| Opção | O que faz |
|---|---|
| Estado das unidades | Exibe uso em gráfico, capacidade, fabricante, modelo, firmware, saúde, temperatura e outros indicadores fornecidos pelo disco. Campos podem estar indisponíveis em USB, RAID ou controladores sem suporte. |
| Suporte oficial do fabricante | Abre a página do fabricante identificado. Se não houver identificação confiável, permite pesquisar o modelo. |
| Analisar unidade | Cria o mapa de ocupação. O índice NTFS é usado quando possível; outros casos usam a leitura disponível. Resultados parciais são identificados. |
| Blocos + lista ou Blocos + pastas | Mantém o mapa de blocos e muda o modo do navegador de arquivos. Blocos maiores representam mais espaço nos resultados analisados. |
| Árvore, duplo clique e navegação | Entram em pastas; **Voltar**, **Avançar**, **Subir**, a entrada **..** e o menu de contexto permitem retornar. |
| Atualizar análise ou Cancelar | Recalcula os resultados ou pede a interrupção da análise atual. Voltar a uma pasta pode usar o cache existente. |
| Botão direito | Abre a pasta, navega, marca para exclusão ou solicita envio à Lixeira/exclusão permanente. Caminhos protegidos são bloqueados. |
| Exclusão em lote | Envia os itens marcados à Lixeira ou exclui permanentemente; o mapa admite até 20 itens por lote. A exclusão permanente não usa a Lixeira. |
| Consultar unidades e SMART | Lê os indicadores expostos pelo Windows/dispositivo. Um estado de saúde positivo não substitui backup. |
| Consultar, ativar ou desativar TRIM | Consulta ou altera a preferência global do Windows. Não é uma configuração exclusiva do disco selecionado. |
| Otimização e agendamento | Abre **Otimizar Unidades** ou executa a manutenção apropriada ao tipo da unidade, quando suportada. |
| Imagem do sistema | Checa outro disco físico como destino e cria uma imagem de recuperação pelo Windows. A imagem não torna o destino inicializável por si só. |
| Clonagem direta de disco | Seleciona origem e destino, prepara os discos offline e copia a origem para o destino. **Apaga o conteúdo do destino.** A origem ativa do Windows/OuO e destinos menores são bloqueados; inicialização da cópia ainda exige validação. |
| Reativar origem ou Cancelar clonagem | Reativa a origem preparada offline ou pede o cancelamento da cópia. Cancelar não restaura o conteúdo anterior do destino. |

### Armazenamento em nuvem

Escolha **Conta na nuvem** para consultar o serviço ou **Pasta sincronizada** para analisar os tamanhos informados pelos arquivos locais.

| Opção | O que faz |
|---|---|
| Conectar Google Drive ou OneDrive | Abre a autorização no navegador e salva a conexão neste PC. O cadastro Google integrado desta prévia está em testes; algumas contas podem não estar autorizadas. O modo avançado permite usar cadastro próprio. |
| Analisar espaço | Lista arquivos e pastas por tamanho. A primeira conexão online pode obter o rclone oficial; conexão e permissões do serviço são necessárias. |
| Escolher pasta | Seleciona uma pasta sincronizada/montada. A análise preserva os itens somente online, sem baixá-los para medir. |
| Atualizar uso por serviço ou cota e lixeira | Consulta novamente os totais fornecidos pelo serviço, separados da lista de arquivos. |
| Todos, Fotos e imagens, Vídeos ou Outros arquivos | Filtra a lista por tipo; a busca por nome/caminho restringe os resultados. Os maiores aparecem primeiro. |
| Pastas e navegação | Abre a pasta escolhida, sobe um nível ou mostra todas as pastas analisadas. A lista de arquivos tem páginas de 100 itens. |
| Copiar caminho ou Abrir arquivo no Drive | Copia a identificação ou abre o item no serviço pelo navegador. |
| Checar histórico do arquivo | Consulta versões do arquivo selecionado no OneDrive. Os tamanhos das versões não são somados como consumo adicional exato. |
| Cancelar ou Desconectar neste PC | Interrompe a consulta ou remove a autorização local salva pelo OuO. Desconectar não exclui os arquivos da nuvem. |

No Google, **Fotos, Gmail e outros serviços** podem aparecer como totais por serviço; a lista individual continua sendo do **Drive**. Ela não enumera a biblioteca do Google Fotos. Veja [as opções para Google Fotos](GOOGLE-FOTOS-OPCOES.md).

No OneDrive, os filtros e o histórico ajudam a investigar a diferença entre arquivos listados, lixeira e cota. **Saldo não explicado** continua sem causa atribuída quando os dados disponíveis não o esclarecem. A análise não apaga arquivos da conta.

### Limpeza

| Opção | O que faz |
|---|---|
| Arquivos temporários e caches | Procura nas áreas temporárias e caches conhecidos. **Analisar** prepara a lista; não limpa todos os programas possíveis. |
| Selecionar todos ou Limpar seleção | Marca os resultados encontrados ou retira as marcas. |
| Abrir pasta do arquivo | Permite conferir o item antes da exclusão. |
| Enviar à Lixeira ou Excluir permanentemente | Remove os arquivos selecionados depois da confirmação. Itens modificados, protegidos ou em uso podem ser ignorados e aparecem no relatório. |
| Limpeza do Windows | Abre a ferramenta nativa para categorias adicionais. |
| Entradas órfãs do Registro | Analisa as referências previstas, permitindo revisar e excluir somente as selecionadas. |
| Análise ampliada do Registro | Examina inicialização, caminhos de aplicativos, associações, COM, TypeLib, SharedDLLs e MuiCache nas áreas suportadas. Permite filtrar, cancelar e marcar os itens exibidos. |
| Excluir referências selecionadas | Reconfere o estado e guarda backup antes de remover as referências escolhidas. Referência sem arquivo não é, por si só, prova de erro. |
| Restaurar backup de referência ou Abrir backups | Recupera um backup compatível da análise ampliada ou abre sua pasta. A limpeza não promete ganho de velocidade. |

## Programas

### Instalar programas

| Opção | O que faz |
|---|---|
| Instalar ou corrigir o WinGet | Obtém os componentes oficiais necessários em Windows compatível. Pode solicitar administrador. |
| Busca e Mais baixados | Pesquisam o catálogo ou mostram sugestões. O ranking usa o Chocolatey quando disponível; não é uma contagem global de downloads do WinGet. Passe o mouse para a descrição. |
| Selecionar um resultado | Adiciona o programa à fila. Confira o nome e o identificador antes de instalar. |
| Detalhes e licença | Consulta as informações disponíveis do pacote selecionado. **Sites oficiais** e **Instalador de Aplicativo** abrem os respectivos destinos. |
| Fila de instalação | **Instalar fila** processa os itens; **Remover selecionados** tira itens da fila. O programa em execução aparece no progresso. Instalação silenciosa depende do pacote. |
| Termos da fonte e dos pacotes | As opções controlam o aceite automático usado nas consultas/instalações. Cabe ao usuário ler e aceitar as licenças aplicáveis. |
| Salvar lista ou Importar lista | Guarda os identificadores para reutilizar uma seleção em outro cenário ou computador. Importar prepara a fila, sem instalar imediatamente. |
| Atualizar ranking | Atualiza as sugestões quando a fonte responde. |

Na aba **Atualizar instalados**, use **Buscar atualizações**, selecione os programas e clique em **Atualizar selecionados**. **Buscar no Chocolatey** usa essa fonte quando seu gerenciador está instalado. **Fontes WinGet** permite listar e adicionar uma fonte informada pelo usuário; escolha fontes confiáveis.

### Instalar Office

| Opção | O que faz |
|---|---|
| Office encontrado neste computador | Resume os produtos detectados. **Atualizar detecção** ou **Checar Office existente** refaz a leitura. |
| Versão e aplicativos | Escolhe edição, aplicativos, arquitetura, idioma e, opcionalmente, uma build. A edição deve corresponder à sua licença. |
| Download e instalação automática | Obtém o ODT oficial, confere sua assinatura e solicita download/instalação da configuração escolhida. Aceite os termos antes de prosseguir. |
| Remover Office anterior | Solicita a remoção da versão conflitante antes da instalação automática; pode incluir Visio e Project. Revise a confirmação e guarde seus documentos. |
| Prévia XML e Salvar configuração | Mostram ou salvam as instruções de instalação. Não ativam o Office. |
| Modo manual do ODT | Selecione o setup.exe extraído e a pasta dos arquivos. **Baixar arquivos** e **Instalar Office** executam etapas separadas. |
| Ferramenta e guias oficiais | Abrem o download do ODT, a consulta do Office instalado e a documentação de configuração. |

O OuO não fornece licença ou ativação do Office. Instalação, remoção e conflitos de edições continuam em testes.

### Remover Programas

1. Pesquise e marque os programas na lista; **Atualizar lista** refaz o inventário.
2. Clique em **Desinstalar selecionados** e acompanhe o desinstalador do fabricante.
3. Após a remoção confirmada, revise **Rastros para revisar**. Use **Procurar rastros novamente** se necessário.
4. Marque apenas remanescentes reconhecidos e clique em **Excluir rastros selecionados**.

**Desinstalação forçada** tenta uma rota alternativa suportada por MSI/WinGet. Não significa apagar indiscriminadamente uma pasta de programa. Apps Store, nomes, ícones e detalhes dependem das informações fornecidas pelo pacote.

### Componentes e bibliotecas

| Opção | O que faz |
|---|---|
| Bibliotecas para aplicativos e jogos | Consulta e instala os componentes selecionados: .NET Desktop Runtime, Visual C++ x86/x64 e WebView2, conforme a lista da versão. |
| DirectX para jogos antigos | Abre o pacote legado oficial. Ele atende dependências antigas e não substitui o DirectX do Windows. |
| .NET Framework | Consulta as versões, abre downloads oficiais/Recursos do Windows e solicita habilitar o .NET Framework 3.5 quando disponível. |
| Recursos opcionais do Windows | Consulta e aplica as mudanças escolhidas em DirectPlay, WSL, Plataforma de Máquina Virtual, Sandbox, Cliente NFS e Media Player clássico. A disponibilidade depende da edição/versão e pode exigir reinício. |

## Drivers

| Opção | O que faz |
|---|---|
| Atualizações disponíveis | Consulta ofertas aplicáveis do Windows Update. Marque as desejadas e use **Baixar e instalar selecionados**; **Refazer busca online** renova a consulta. |
| Drivers instalados | **Checar dispositivos** lista hardware e versões. Os botões abrem o Gerenciador de Dispositivos, o Windows Update ou pesquisam o ID no Catálogo Microsoft. |
| Revisar pacote INF baixado | Confere um arquivo INF escolhido para o dispositivo selecionado antes de propor sua instalação. |
| Pacotes de drivers baixados | Pesquisa uma pasta de INF extraídos, mostra candidatos e instala o candidato escolhido após as verificações previstas. |
| Outras fontes de drivers | Consulta o Catálogo Microsoft e os catálogos oficiais Dell/HP quando o equipamento corresponde ao fabricante. **Mostrar outras versões** inclui opções de reinstalação. |
| Baixar e instalar marcados | Baixa os candidatos, verifica correspondência e assinatura e usa os INF aceitos. Escolha somente uma versão por dispositivo. |
| Ponto de restauração | O fluxo tenta criá-lo; a opção de continuar sem um novo ponto precisa ser escolhida explicitamente. |
| Limpeza de vídeo e áudio | Lista pacotes OEM elegíveis. **Fazer backup e remover selecionados** exporta os pacotes e solicita a remoção nativa, sem forçar pacotes protegidos/compartilhados. |
| Backups e DDU oficial | Abre os backups ou o guia do DDU. O OuO não inclui o motor DDU e sua limpeza nativa não equivale a ele. |

Instalação e remoção reais, reinicialização e retorno ao driver anterior ainda exigem testes com o hardware correspondente.

## Windows e diagnóstico

### Análise de processos

| Opção | O que faz |
|---|---|
| Analisar / atualizar | Lista processos e consumo observado. Os atalhos abrem o Gerenciador de Tarefas e o Monitor de Recursos. |
| Identificar o processo | Ajuda a interpretar nome, localização e finalidade. **Verificar assinatura** examina o editor; **Abrir localização** mostra o arquivo. Nome ou assinatura sozinhos não garantem segurança. |
| Defender | Solicita exame do arquivo do processo. O antivírus pode agir conforme suas próprias configurações. |
| AdwCleaner | Permite selecionar o utilitário oficial como segunda opinião; ele não acompanha o pacote. |
| ClamAV | Permite obter o motor externo, atualizar suas assinaturas e examinar o arquivo. Os binários não acompanham o ZIP. |
| Reputação online por hash | Consulta o hash no VirusTotal com a chave de API informada. Essa opção não envia o conteúdo do arquivo; leia a política da API. |
| Solicitar fechamento ou Finalizar à força | Tenta fechar normalmente ou encerrar um processo elegível após revisão. Encerrar à força pode perder dados; processos críticos, de outros usuários ou sem identificação suficiente são bloqueados. |
| Desativar inicialização deste aplicativo | Tenta evitar a abertura automática por uma entrada identificada. Não desinstala o programa. |

A checagem por IA local/online foi removida. Nenhuma indicação do OuO deve ser interpretada como garantia de que um arquivo é inofensivo.

### Estabilidade e eventos

**Analisar eventos** reúne casos; selecione um para ver o resumo, hipóteses e investigação sugerida. **Pesquisar orientação oficial** abre a pesquisa com o contexto do evento. **Abrir Monitor de Confiabilidade** mostra o histórico nativo.

Um botão de reparo só é oferecido quando existe uma ação prevista para aquele caso. **Sem reparo automático** significa que o evento não sustenta uma correção confiável. A descrição de uma possível causa não confirma o diagnóstico.

### Reparo do sistema

| Aba ou opção | O que faz |
|---|---|
| SFC somente verificar | Procura problemas nos arquivos protegidos sem solicitar o modo de reparo. |
| SFC verificar e reparar | Executa o modo scannow. Escolha apenas um modo de SFC. |
| DISM CheckHealth | Consulta se há corrupção já registrada no repositório do Windows. |
| DISM ScanHealth | Faz uma análise mais detalhada desse repositório. |
| DISM RestoreHealth | Solicita seu reparo, usando a origem configurada ou o Windows Update quando permitido. |
| Fonte WIM/ESD, pasta e índice | Indica os arquivos compatíveis usados no reparo. **LimitAccess** restringe a reparação à fonte local e exige que ela seja informada. |
| DISM / SFC offline | Atua em outra instalação Windows que não está em uso. Informe raiz, pasta de boot e fonte correspondentes. **Consultar índices** ajuda a identificar a imagem da mídia. |
| CHKDSK verificação | Analisa o sistema de arquivos da unidade selecionada. **/scan** é a verificação online NTFS, quando disponível. |
| CHKDSK /F | Solicita reparo em console interativo; pode pedir desmontagem ou agendamento no próximo boot. |
| Avançado: repositório de componentes | Analisa tamanho ou limpa componentes substituídos. O fluxo não usa ResetBase. |
| Diagnóstico avançado | Abre o Diagnóstico de Memória, Monitor de Confiabilidade e Visualizador de Eventos selecionados. |
| Recuperação e logs | Abre a Restauração do Sistema e os arquivos CBS.log/DISM.log. |
| CHKDSK /R | Abre uma verificação longa que inclui /F e procura setores defeituosos. Pode levar horas; copie os dados antes se houver suspeita de falha física. |
| Redefinir Windows Update | Reinicia/reconfigura os componentes e caches previstos pelo fluxo de reparo, com cópias. Pode exigir uma nova busca de atualizações. |
| Políticas locais | **Restaurar políticas ao padrão** salva uma cópia e redefine as políticas locais previstas; **Recuperar última cópia** tenta restaurá-las. Domínio e MDM não são redefinidos. |
| Recuperação de conta local | Lista contas e permite definir nova senha de uma conta local, com administrador. Isso não recupera a senha antiga. |
| Conta em outro Windows | Lê uma instalação offline, desbloqueia uma conta ou remove sua senha local após aviso e backup. Não recupera conta Microsoft/domínio, PIN ou arquivos EFS; dados protegidos da conta podem ficar inacessíveis. |

Em DISM, **online** significa o Windows em uso, não obrigatoriamente internet. Se o repositório estiver corrompido, o próprio fluxo orienta usar RestoreHealth antes do SFC. Leia o resultado e os logs; não repita reparos sem entender a falha.

### Proteção e recursos

| Opção | O que faz |
|---|---|
| Hyper-V | Consulta os requisitos e solicita habilitar/desabilitar o recurso completo em edição/hardware compatíveis. Não altera BIOS/UEFI nem força instalação em Home. |
| Backup diário do Registro | Agenda cópias do Registro em pasta protegida; escolha a hora digitando HH:mm ou pelo relógio. |
| Ponto de restauração diário | Agenda a solicitação de pontos. A Proteção do Sistema precisa estar habilitada e o Windows pode limitar a frequência. |
| Aplicar agendas | Cria/atualiza as opções marcadas e remove apenas as tarefas do OuO que foram desmarcadas. Backups existentes são preservados; cópias do Registro têm retenção prevista de 14 dias. Os pontos seguem a gestão do Windows. |
| Consultar agendas | Lê o estado e os horários registrados e atualiza os controles. |
| Backup e proteção agora | Executa **Salvar Registro**, **Criar ponto** e/ou **Habilitar Proteção do Sistema** selecionados. |
| Abrir backups protegidos | Abre a pasta com permissão de administrador. Um backup do Registro não substitui a cópia dos seus documentos. |

### Atualizar Windows

| Opção | O que faz |
|---|---|
| Versão de referência e Atualizar lista | Escolhe uma versão conhecida para consulta/preparação. Estar na lista não comprova suporte, compatibilidade nem oferta pelo Windows Update. |
| Checar requisitos | Faz a análise inicial do computador. A verificação não confirma sozinha CPU, firmware, drivers e preservação de aplicativos. |
| Verificar com mídia oficial | Usa o instalador da mídia escolhida para uma pré-checagem, sem iniciar a instalação pelo fluxo de análise. |
| Preparar versão e verificar no Windows Update | Configura a versão desejada e consulta a oferta. O Windows pode não oferecer aquela versão; não faz downgrade de 11 para 10. |
| Contorno limitado de TPM/CPU | Prepara a configuração MoSetup prevista. Não remove todos os requisitos, não instala o Windows e não garante suporte ou atualizações. |
| Baixar mídia, diagnóstico e suporte | Abre a fonte oficial e os resultados de compatibilidade. |
| Atualização de Windows antigo | Orienta a rota em etapas, com mídia oficial e verificações de compatibilidade. Não promete Windows 7 → 11 direto preservando todos os programas e arquivos. |

### Impressão

| Opção | O que faz |
|---|---|
| Checar spooler e impressoras | Consulta o serviço de impressão e as filas detectadas. |
| Reiniciar spooler | Reinicia o serviço preservando a fila pelo fluxo previsto. |
| Limpar fila e reiniciar | Guarda cópia dos arquivos de trabalhos antes de removê-los da fila. Os documentos pendentes deixam de ser impressos por aquela fila. |
| Listar e selecionar impressora | Define o equipamento/fila das próximas consultas. |
| Checar, aplicar ou restaurar preferências | Lê e altera as opções suportadas pela fila, guardando o estado para restauração. |
| Reinstalar fila local | Recria uma fila local suportada com os dados previstos; não é uma reinstalação universal do driver da impressora. |
| Abrir impressoras | Abre a configuração nativa. |

## Rede e navegação

Abra **Navegação segura** e escolha uma de suas quatro abas.

### Extensões

**Atualizar navegadores detectados** refaz o inventário. Selecione os navegadores e as extensões desejadas e use **Preparar instalação automática**. O OuO usa políticas onde implementadas; o navegador pode mostrar que é gerenciado e pedir reinicialização. Nas demais situações, **uBlock na loja oficial** e **WOT na loja oficial** abrem a instalação assistida. WOT é opcional; leia **Privacidade do WOT**.

A detecção de um navegador não significa que sua versão aceite a instalação por política.

### Conexão e DNS

| Opção | O que faz |
|---|---|
| Checar configuração | Lê adaptadores, endereços, gateway e DNS; **Diagnóstico de rede** abre a ferramenta nativa. |
| Limpar cache DNS | Descarta respostas DNS guardadas pelo Windows. |
| Renovar DHCP do adaptador | Solicita uma nova configuração da conexão escolhida; pode interromper a rede por alguns instantes. |
| Conexão e perfil | Permite conferir a conexão ativa e escolher um perfil de DNS, como velocidade, segurança ou família. |
| Atualizar DNS atual | Mostra os servidores consultados no adaptador; confira essa leitura após aplicar. VPN e DNS seguro do navegador podem usar outra rota. |
| Testar minha conexão | Compara respostas dos perfis, informa o mais rápido no teste e os que responderam. O teste não muda a configuração nem comprova a qualidade da filtragem. |
| Aplicar DNS | Salva o estado anterior e aplica o perfil escolhido à conexão selecionada. |
| Aplicar em todas as conexões ativas | Solicita a mudança nas conexões elegíveis ativas; revise a seleção e o resultado por adaptador. |
| Restaurar DNS anterior | Recupera os endereços ou o modo automático guardados no backup correspondente. |

### Sites bloqueados

Informe o endereço/domínio, confira **Bloquear também www** e clique em **Bloquear site**. A lista reúne as regras; **Remover bloqueio** retira a selecionada e **Verificar bloqueio** consulta sua aplicação.

**Aplicar regras também nos navegadores detectados** acrescenta as políticas compatíveis. O arquivo hosts cobre os nomes cadastrados; regras de navegador podem cobrir subdomínios. VPN, DNS seguro, cache e perfis precisam ser considerados ao conferir o resultado.

Em **Página exibida ao bloquear**, escolha título, mensagem e cor e clique em **Salvar aparência da página**. **Preparar página de bloqueio** gera a extensão local; **Abrir pasta da extensão** mostra os arquivos e **Voltar ao bloqueio padrão** retira essa personalização.

A página personalizada depende da instalação/aceitação da extensão e das regras do navegador. O preparo corporativo exige publicação HTTPS válida e políticas compatíveis; o OuO não instala uma extensão universalmente oculta ou impossível de remover. Somente hosts/DNS não permitem substituir uma página HTTPS por conteúdo local sem restrições do navegador.

### Notificações

Os botões para **Chrome, Edge, Brave e Firefox** configuram as políticas previstas para reduzir pedidos de notificações de sites. **Instruções do Firefox** mostra a orientação específica. Reinicie o navegador; políticas da organização podem prevalecer.

## Configurações

### Idioma e aparência

Escolha tema claro/escuro, **Tema compacto**, cor dos destaques e idioma. São opções da interface do OuO; a troca manual de idioma vale para a sessão. **Aplicativos claros/escuros** e **Sistema claro/escuro** alteram as preferências do próprio Windows compatível, com registro no histórico.

### Histórico e restauração

| Opção | O que faz |
|---|---|
| Histórico e resultados | Permite revisar operações, duração e medidas observadas antes/depois. Uma diferença de RAM ou espaço não comprova ganho permanente. |
| Gerar relatório | Prepara um diagnóstico local para revisão, cópia ou salvamento. Confira se o texto está adequado antes de compartilhar. |
| Desfazer esta operação | Recupera as mudanças de Registro registradas para uma operação, verificando conflitos com alterações posteriores. |
| Restaurar último valor | Recupera um valor de Registro por vez, do mais recente para o mais antigo. |
| Abrir pasta ou Atualizar histórico | Mostra os arquivos locais ou relê os registros. |

Histórico não é um desfazer universal: programas removidos, arquivos excluídos permanentemente, clonagem, TRIM, BCD e outras ações têm procedimentos próprios.

### Sobre e atualização do OuO

**Sobre** reúne versão, finalidade, licença, referências, componentes de terceiros, recursos em testes e relatórios de validação. Os links e QR codes abrem os canais da Overclock Informática; as doações por Pix/Ko-fi são opcionais.

Em **Atualização do OuO**, escolha o canal e clique em **Checar agora**. **Ver novidades** abre as notas; **Baixar e preparar atualização** confere tamanho e SHA-256, guarda a cópia anterior e extrai a nova em outra pasta. **Cancelar download** interrompe a transferência; **Versões anteriores salvas** abre os backups. Feche a cópia atual antes de abrir a nova preparada. O fluxo não substitui automaticamente o programa em execução.

Ao encerrar, a tela de agradecimento mostra os links/QR codes e fecha após 15 segundos ou ao clicar em **Fechar**. Se houver tarefas ativas, o OuO informa que precisam terminar; downloads canceláveis têm seu controle na própria tela.

## Como relatar um problema

Anote a versão do OuO, o Windows, a função escolhida e o resultado esperado. Use **Relatar problema**, revise o texto e envie pelo canal desejado. Para alertas de antivírus, acrescente o produto, o nome exato da detecção, o momento do alerta e o hash do arquivo. Não desative a proteção do computador para testar.

Documentação publicada em **02/12/2026** para a 1.1.0 prévia 1. [Notas da versão](NOVIDADES-1.1.0.md) · [Validação da compilação](HOMOLOGACAO-1.1.0.md).
