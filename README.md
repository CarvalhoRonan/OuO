# OuO — Overclock's Utility Optimizer

Utilitário portátil de diagnóstico e manutenção do Windows, desenvolvido pela **Overclock Informática**. [OuO 1.1.1 — prévia 9](https://github.com/CarvalhoRonan/OuO/releases/tag/v1.1.1-preview9)

## Executar pelo terminal sem instalar

Abra o **Terminal do Windows** em uma aba do **PowerShell**, cole o comando abaixo e pressione **Enter**. Você também pode usar o Windows PowerShell diretamente.

```powershell
irm https://raw.githubusercontent.com/CarvalhoRonan/OuO/main/o.ps1 | iex
```

O comando executa o [iniciador deste repositório](o.ps1). Ele baixa o pacote automaticamente em uma pasta temporária, confere o SHA-256 do ZIP e do executável e solicita ao Windows a abertura do **OuO.exe** como administrador. Você não precisa baixar nem extrair o ZIP manualmente.

Se o Windows pedir confirmação, confira o nome **OuO.exe**. Se o PowerShell já estiver elevado, o aviso pode não aparecer. Confira se o rodapé do OuO mostra **Administrador**.

**Mantenha o terminal aberto até sair do OuO.** Ao encerrar o programa, o iniciador tenta apagar a cópia temporária. Configurações, backups e alterações feitas no Windows permanecem. O comando usa a versão do iniciador publicada em `main`, que pode mudar a cada atualização.

## Baixar para usar novamente

[**Baixar o ZIP completo da prévia 9**](https://github.com/CarvalhoRonan/OuO/releases/download/v1.1.1-preview9/OuO-1.1.1-previa9.zip) · [Notas da versão](https://github.com/CarvalhoRonan/OuO/releases/tag/v1.1.1-preview9)

Extraia a pasta inteira e abra **OuO.exe**. O programa dispensa cadastro. A conexão com cada serviço de nuvem é opcional.

<details>
<summary>Conferir o SHA-256 do ZIP</summary>

```text
B71CF258A5F5867D2BE9CC85EC2A15AD525595F1F66C557E0E225323A94F413D
```

</details>

## Novidades da prévia 9

- **Google Drive e OneDrive** — Clique com o botão direito em um arquivo ou pasta e escolha **Abrir no navegador** para acessar o item diretamente.
- **Edição na nuvem** — Em **Armazenamento em nuvem**, escolha o serviço, clique em **Autorizar edição** e confirme a conta no navegador. A conexão padrão é de leitura. Com a edição autorizada, use o botão direito para renomear, recortar, copiar, colar ou enviar arquivos à lixeira da conta.
- **Mapa de disco e pastas sincronizadas** — Use o menu do botão direito para organizar arquivos locais e localizar o item no Explorador do Windows. No mapa, o menu funciona na lista e nos blocos.

Para mover ou copiar um item, escolha **Recortar** ou **Copiar** e depois **Colar** na pasta de destino dentro da mesma análise. Alterações em pastas sincronizadas podem aparecer nos outros dispositivos. A cópia de pastas inteiras do Google Drive está indisponível. No OneDrive, uma cópia pode demorar alguns minutos para aparecer.

> **Se você criou um backup diário do Registro antes da prévia 8**, mantenha a tarefa antiga `Aurora-Registry-Daily` desabilitada. Para voltar a usar o backup, abra **Agendas diárias**, consulte os horários e aplique a agenda pela nova versão. Substituir o executável não atualiza a tarefa antiga. A [correção da prévia 8](https://github.com/CarvalhoRonan/OuO/releases/tag/v1.1.1-preview8) limita o backup diário a SYSTEM, SOFTWARE e DEFAULT.

## Outros recursos

- Visão geral de hardware, sensores, desempenho, espaço livre e saúde dos discos.
- Instalação, atualização e remoção de programas, Office e bibliotecas para aplicativos e jogos.
- Diagnóstico de processos, estabilidade, eventos, rede e DNS, com opções de bloqueio de sites e configuração de navegadores.
- Tweaks por categoria, reparos do Windows, drivers, proteção, recuperação e histórico de alterações.
- Consulta de atualizações do OuO diretamente neste repositório.

## Validação e limites

A prévia 9 passou em **438 verificações internas** e na checagem de **26 telas**. Os testes usaram arquivos locais de exemplo e respostas simuladas do Google Drive e do OneDrive. **A edição em contas reais ainda precisa de validação.** O asterisco `*` no título identifica recursos em teste. Passe o mouse sobre ele para ver os detalhes.

O OuO ainda é uma prévia sem assinatura digital. O Microsoft Defender não encontrou ameaças na análise local deste ZIP. O [relatório do VirusTotal da versão 1.1.0](ANTIVIRUS-1.1.0.md) se refere à versão anterior. Há alertas anteriores sem confirmação de falso positivo.

Em testes anteriores, o Controle Inteligente de Aplicativos bloqueou a execução sem assinatura no Windows Sandbox. Mantenha essa proteção ativa. Ainda há testes pendentes em diferentes versões do Windows e em equipamentos físicos.

## Documentação

- [Guia de menus e funções](TUTORIAL-1.1.0.md) — criado para a 1.1.0. Alguns nomes e posições podem ter mudado.
- [Catálogo de tweaks](TWEAKS-1.1.0.md) — referência da 1.1.0.
- [Critérios de validação](VALIDACAO-ESTAVEL-1.1.0.md) e [estado dos grupos](HOMOLOGACAO-1.1.0.md) — registros da rodada anterior.
- [Notas da versão 1.1.1](https://github.com/CarvalhoRonan/OuO/releases/tag/v1.1.1-preview9).

## Código e licença

O código próprio está em [source](source). O ZIP completo inclui as dependências e as fontes de componentes distribuídos. [Compilar.ps1](Compilar.ps1) usa o compilador .NET Framework do Windows. A [licença de uso gratuito e código visível](LICENSE.md) permite usar e compartilhar gratuitamente o pacote oficial íntegro. A reutilização do código próprio e a criação de versões derivadas exigem autorização. Consulte também as [licenças dos componentes de terceiros](THIRD-PARTY.md).

[Overclock Informática — contato e links](https://linkme.bio/overclockinformatica) · [Instagram](https://www.instagram.com/oc.informatica/).
