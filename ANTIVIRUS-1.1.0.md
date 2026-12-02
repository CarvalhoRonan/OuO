# Resultados públicos de antivírus do OuO 1.1.0

Registro de **02/12/2026** para a **1.1.0 prévia 1**, baseado nos relatórios públicos do VirusTotal. **Os resultados incluem detecções e não foram confirmados como falsos positivos.**

## Arquivos analisados

| Arquivo | SHA-256 | Resultado observado |
|---|---|---|
| OuO.exe, 1.808.896 bytes | `47604A8AC6C4FF5D1E6048866506CE466043B9787FA85F02CDECEBC3789FD337` | [5 de 69 motores detectaram](https://www.virustotal.com/gui/file/47604a8ac6c4ff5d1e6048866506ce466043b9787fa85f02cdecebc3789fd337/detection), análise de 02/12/2026 08:32 no horário de Brasília. |
| OuO-1.1.0-previa1.zip, 14.484.373 bytes | `8ACCB35B77B0CD5CBBA5F757C61B436C09EC61C480B12435269915361752D146` | [12 de 66 motores detectaram](https://www.virustotal.com/gui/file/8accb35b77b0cd5cbba5f757c61b436c09ec61c480b12435269915361752d146/detection), análise de 02/12/2026 08:48 no horário de Brasília. |

Os resultados pertencem aos arquivos e às rodadas indicadas. O serviço advertiu sobre limites de análise do conteúdo do ZIP; a listagem de relações disponível não comprova que todos os seus 603 itens foram analisados individualmente. Resultados históricos de dependências também não substituem uma nova análise individual.

## Detecções do executável

| Motor | Rótulo observado |
|---|---|
| Bkav Pro | W32.Malware.4AFFA29 |
| Elastic | Malicious (moderate Confidence) |
| Malwarebytes | MachineLearning/Anomalous.100% |
| SecureAge | Malicious |
| VBA32 | Trojan.MSIL.RansomX.gen |

Microsoft retornou **sem detecção** nessa rodada do VirusTotal. Um resultado externo não elimina a possibilidade de alerta comportamental durante o uso do programa e não comprova compatibilidade com todos os produtos de proteção.

## Detecções adicionais do pacote

O ZIP teve alertas de **ALYac, Arcabit, BitDefender, Bkav Pro, CTX, Elastic, Emsisoft, GData, Malwarebytes, VBA32, VIPRE e WithSecure**. SecureAge não processou o ZIP nessa rodada. O rótulo WithSecure foi `Exploit:W32/Vuln3C39.AB`; ainda não foi identificado qual componente originou esse resultado.

A diferença entre os relatórios do executável e do pacote exige análise dos componentes. Não é correto declarar todo alerta como falso positivo, nem usar a análise de um executável como aprovação de todos os arquivos distribuídos.

## Próximos passos

1. Identificar e revisar os componentes que explicam os alertas adicionais do pacote, conferindo origem, versão, assinatura quando disponível e integridade.
2. Encaminhar as amostras e o código aos fornecedores responsáveis para avaliar uma possível detecção indevida.
3. Validar as mudanças de segurança e repetir os testes completos antes de distribuir uma revisão como correção.
4. Repetir a análise dos arquivos exatos a distribuir, registrar os hashes e manter as limitações na página do projeto.

O VirusTotal agrega decisões dos fornecedores; a revisão de uma possível detecção indevida é feita com o motor responsável, conforme a [orientação oficial do serviço](https://docs.virustotal.com/docs/false-positive). A Microsoft descreve o [envio como desenvolvedor para análise](https://learn.microsoft.com/en-us/defender-xdr/submission-guide). Não há parecer favorável registrado nesta revisão.

[Guia de uso](TUTORIAL-1.1.0.md) · [25 grupos em testes](VALIDACAO-ESTAVEL-1.1.0.md) · [Dados dos relatórios públicos](VIRUSTOTAL-1.1.0.json).
