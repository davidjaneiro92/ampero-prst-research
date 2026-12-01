# Instruções do projeto Ampero II Stage

## Regra principal
O usuário autorizou exclusivamente estudo, documentação e engenharia reversa em modo leitura. NÃO gerar, editar, importar ou enviar presets, IRs, NAMs, CLONEs, SysEx ou comandos MIDI ao equipamento sem autorização explícita posterior. Não instalar firmware. Não sobrescrever arquivos originais. Não utilizar o kit comercial como material para redistribuição.

## Procedimento
- Leia README, SDD e documentação técnica antes de implementar.
- Compare o upstream com o corpus, não assuma que o protocolo USB é igual ao arquivo exportado.
- Fixe o SHA do commit, versão do firmware, versão do editor, modelo Stage e ambiente de teste. Não adivinhe o firmware do proprietário.
- Mantenha evidências, offset zero-based, endianness, tipo, tamanho, origem e nível de confiança por campo. Use CONFIRMADO OFFLINE, DOCUMENTADO UPSTREAM, HIPÓTESE, NÃO VALIDADO EM HARDWARE.
- Não confunda valores reservados com parâmetros ativos. Não confunda códigos armazenados com unidades de exibição, enums, flags, estados ou posição na cadeia.
- Preserve todos os bytes ainda sem semântica; nenhum zero arbitrário nem preenchimento especulativo.
- Teste o leitor offline e reproduza hashes e todos os parâmetros. Só depois proponha experimentos controlados e aguarde autorização.
- Atualize Markdown, JSON de mapeamento, fixtures, evidências e changelog a cada descoberta. Registre divergências e não declare 100% se campos importantes estiverem desconhecidos.
- Não publique corpus/originais. Adicione corpus, dados derivados privados e vendor ao .gitignore conforme necessidade.

## Objetivo futuro (não autorizado nesta fase)
Gerador/editor C#/.NET, preferência por código tipado, SOLID, Strategy, Factory e testes; interface futura a decidir. Presets de worship para Les Paul, estéreo, sem shimmer, chorus bonito, reverb natural com cauda definida, delay moderado; groove com pouca ambiência. A qualidade sonora será aferida com áudio A/B, não apenas pela leitura de parâmetros.
