# OuO 1.1.1 — prévia 2

Inclui controles de conta, sincronização e inicialização para navegadores detectados. As opções variam conforme o suporte de cada navegador. A visão geral mostra capacidade, espaço livre e tipo SSD/HD quando o Windows fornece identificação confiável. Cinco ajustes que reduziam avisos de segurança ou registros de falhas foram removidos.

Esta prévia corrige o nome exibido no seletor de navegadores e a ordem dos registros usados para desfazer alterações feitas quase no mesmo instante.

Validação em 14/12/2026: 422 verificações internas passaram no Windows Sandbox e em três execuções locais consecutivas após a correção do histórico; 26 telas passaram na inspeção automatizada. No Edge do Sandbox, a opção para desativar execução em segundo plano apareceu como política efetiva com status OK e a restauração retirou o valor do registro. O seletor passou a mostrar “Microsoft Edge”.

O Sandbox não expõe uma configuração de boot normal nem uma interface de rede ativa; F8 e DNS exigem validação em outro ambiente. O Microsoft Defender não encontrou ameaças na pasta desta compilação. O parecer anterior do Malwarebytes não cobre este executável. Funções administrativas de maior impacto continuam em fase de testes.
