# OuO — Overclock's Utility Optimizer

Utilitário portátil de manutenção e diagnóstico do Windows, desenvolvido pela **Overclock Informática**.

**Versão mais recente: 1.1.1 — prévia 7 completa.** A interface marca com `*` os recursos que funcionam, mas ainda precisam de validação adicional; passe o mouse no símbolo para ver os limites de cada teste. A distribuição continua sem assinatura de código e ainda não foi qualificada como versão estável.

## Download

[**Baixar o pacote completo do OuO 1.1.1 — prévia 7**](https://github.com/CarvalhoRonan/OuO/releases/download/v1.1.1-preview7/OuO-1.1.1-previa7.zip)

Extraia o ZIP inteiro e abra **OuO.exe**. Não é necessário criar conta para usar o programa. As conexões com Google Drive e OneDrive são opcionais e separadas.

SHA-256 do ZIP:

```text
E836BAABD5745627BD9791FD4FE04CD9A0F97833F60D9657C48B63589E87A6E8
```

## O que inclui

- Visão geral de hardware e discos, sensores, desempenho, armazenamento e mapa de arquivos.
- Instalação, atualização e remoção de programas; Office; bibliotecas para aplicativos e jogos.
- Diagnóstico de processos, estabilidade, eventos, rede, DNS, bloqueio de sites e navegadores.
- Tweaks organizados, reparos do Windows, drivers, proteção, recuperação e histórico de alterações.
- Análise de espaço no Google Drive e OneDrive, com conexão opcional.
- Atualização do próprio OuO a partir das versões publicadas neste repositório.

A prévia 7 substitui os avisos grandes de teste por um asterisco no título e um balão explicativo. Também inclui uma janela compacta de resultados e evita listar duas vezes o mesmo valor do Registro do usuário durante a limpeza.

## Validação e limites

Passaram **422 verificações internas**, a abertura de **26 telas** e a conferência dos **25 grupos de balões**. O Windows Defender não encontrou ameaças no ZIP desta versão durante a verificação local. Isso não equivale à homologação de todos os recursos nem garante que outros antivírus deixarão de alertar.

O **Controle Inteligente de Aplicativos** do Windows Sandbox bloqueou a execução do OuO sem assinatura. Não desative essa proteção para testar. Operações administrativas, diferentes versões do Windows e hardware físico ainda precisam de ensaios específicos. O envio à Microsoft Store permanece em rascunho, sem publicação.

Os resultados do [VirusTotal da versão 1.1.0](ANTIVIRUS-1.1.0.md) pertencem àquela versão e **não** representam uma análise da prévia 7. Alertas de segurança anteriores ainda não foram confirmados como falsos positivos.

## Documentação

- [Guia de menus e funções](TUTORIAL-1.1.0.md) — criado para a 1.1.0; alguns nomes e posições podem ter mudado.
- [Catálogo de tweaks](TWEAKS-1.1.0.md) — referência da 1.1.0.
- [Critérios de validação](VALIDACAO-ESTAVEL-1.1.0.md) e [estado dos grupos](HOMOLOGACAO-1.1.0.md) — registros da rodada anterior.
- [Notas da versão 1.1.1](https://github.com/CarvalhoRonan/OuO/releases/tag/v1.1.1-preview7).

## Código e licença

O código próprio está em [source](source). O ZIP completo inclui as dependências e as fontes de componentes distribuídos. [Compilar.ps1](Compilar.ps1) usa o compilador .NET Framework do Windows. A [licença de uso gratuito e código visível](LICENSE.md) permite usar e compartilhar gratuitamente o pacote oficial íntegro; reutilização do código próprio e versões derivadas exigem autorização. Componentes de terceiros mantêm suas licenças: [THIRD-PARTY.md](THIRD-PARTY.md).

[Overclock Informática — contato e links](https://linkme.bio/overclockinformatica) · [Instagram](https://www.instagram.com/oc.informatica/).
