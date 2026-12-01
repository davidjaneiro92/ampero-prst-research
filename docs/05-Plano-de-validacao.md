# Plano de continuidade e validação

## Fase A — offline, autorizada

| ID | Tarefa | Evidência de conclusão |
|---|---|---|
| A01 | Clonar upstream, registrar SHA, licença e árvore | commit, árvore, LICENSE, ambiente |
| A02 | Ler todos os fontes, testes, capturas e catálogo integral | índice por arquivo/linha, funções e limitações |
| A03 | Executar verificador fornecido | log, 30 hashes, 45.000 parâmetros, 7.605 distribuições, seis hashes WAV |
| A04 | Executar testes upstream exclusivamente offline | comando, resultados, versão de dependências |
| A05 | Catalogar todos os IDs do corpus | tabela código completo → categoria, nome, parâmetros, defaults, unidade, conversão, versão |
| A06 | Catalogar todos os 609 modelos reportados ou número real | JSON normalizado, contagens, conflitos e cobertura |
| A07 | Comparar dump USB e PRST | mapa explícito de regiões, diferença de 100 bytes, nenhuma translação universal |
| A08 | Investigar cabeçalho e trailer | evidências de comprimento, validação, versionamento, checksums se existirem |
| A09 | Investigar routing, FS, EXP, MIDI, volume, sync, input | matriz confirmado/hipótese, planos de amostras controladas |
| A10 | Investigar IR7, formato e conversão | associação verificável ou declaração de desconhecido |
| A11 | Atualizar SDD, matriz de evidências e changelog | Markdown versionado, sem destruir informações anteriores |

A01–A07, a verificação dos seis WAV e a atualização documental têm resultados locais reproduzíveis. Em A08 e A09, os comprimentos das seções e os campos observáveis estão mapeados. A semântica dos campos variáveis, as regras do editor e a identidade do IR 7 dependem de evidências adicionais. [Registro da rodada](../evidencias/verification_codex.log) · [Matriz](07-Matriz-de-rastreabilidade.md)

## Fase B — amostras controladas, somente após autorização

Pedir ao usuário para informar firmware e versão exata do Editor; backup integral; utilizar um slot de teste, não substituir timbres existentes. Produzir exports pelo editor oficial, não por um gerador experimental. Para cada experimento, manter referência e mudar um único fator, exportar antes/depois, repetir para observar estabilidade. Capturar o nome do parâmetro, unidade, valor mostrado e imagens de tela quando necessário.

| Experimento | Mudança isolada | Objetivo |
|---|---|---|
| E01 | Exportar duas vezes sem mudar | campos voláteis e determinismo |
| E02 | Nome curto e nome de comprimento limite | extensão do campo e padding |
| E03 | Alternar um bloco em uma cena | confirmar flags e índice |
| E04 | Mudar um parâmetro em uma cena | confirmar mapeamento e tipo |
| E05 | Trocar um modelo no mesmo slot | ID, defaults, valores reservados, DSP |
| E06 | Mudar ordem de dois blocos | tabela de ordem versus posição física |
| E07 | Serial / Parallel / Split, uma mudança por export | topologia, splitter, mixer e canais |
| E08 | Mudar BPM de uma cena | unidade, valor e sync |
| E09 | Mudar volume de cena | validar região 6312–6321 |
| E10 | Mudar um FS assignment | função, modo, LED, parâmetros auxiliares |
| E11 | Mudar range e curva EXP | encoding e offsets |
| E12 | Mudar input source / output | canais e parâmetros globais versus preset |
| E13 | Mudar MIDI CC/PC isoladamente | trailer e outros campos |
| E14 | Trocar IR no editor | slot, dependência, nomes e formato |
| E15 | Alternar modelos de alto DSP, sem forçar limite | restrições observadas no editor |
| E16 | Importar/exportar um original sem alteração | equivalência semântica e round-trip do editor |

### Amostras diferenciais para as hipóteses em aberto

- Um PRST de referência exportado duas vezes na mesma versão do editor e firmware. A repetição distingue campos voláteis de alterações intencionais.
- A mesma cadeia com os mesmos modelos, ordem, níveis e cenas em modos serial e paralelo. Em amostras adicionais, mude apenas o ponto de split, o de merge, o pan de uma saída ou a fonte da cadeia A. Isso isola a seção 6 e o candidato 6699.
- Um Dual Delay com valores de Time L visíveis em ms e duas figuras rítmicas conhecidas, mantendo o BPM fixo. Exporte uma amostra por mudança de Sync ou figura, com a tela da edição registrada.
- A mesma atribuição de EXP em exports que alteram, por vez, o slot alvo, ID de parâmetro, mínimo, máximo e curva. Compare com a seção 7. Uma mudança em Quick Access tem seu próprio par de controle.
- Um footswitch mudando entre duas funções conhecidas e um par de PRST com uma única mensagem MIDI do patch passando de OFF para CC com canal, número e valor anotados. Compare as seções 3 e 9 separadamente.
- A lista original de slots do kit ou um backup que vincule o User IR 7 a um WAV. Uma atribuição no dispositivo do proprietário comprova a configuração local e a identidade do kit depende da origem desse vínculo.

Não executar B enquanto a autorização for apenas leitura. Algumas informações podem não existir dentro do PRST, mas em dados globais. Se não houver mudança no export, investigar essa possibilidade e não inventar offset.

## Fase C — writer e validação de importação, futura

1. Preservar original, criar cópia em diretório separado, validar representação de todos os campos conhecidos e desconhecidos. A escrita não pode depender de regras adivinhadas.
2. Testar round-trip sem mudança: bytes descompactados idênticos, hash idêntico; Base64/LZO comprimido pode diferir semântica, mas comparar conteúdo. Verificar cabeçalho/trailer e tamanho conforme versão.
3. Depois, uma mudança inofensiva (nome); comparar todas as posições modificadas. Validar no editor oficial antes de qualquer hardware e manter backups. Em seguida, uma mudança de parâmetro, uma de flag, uma de ordem e só por fim topologia ou modelo.
4. Após autorização explícita e verificação no editor, testar em slot vazio da pedaleira. Fazer leitura pós-escrita, conferir cena por cena, checar nível de saída, ausência de clipping, roteamento L/R e bypass. Evitar operações em lote; interromper se erro/travamento.
5. Validar DSP e compatibilidade por firmware. Não utilizar arquivos de outros modelos Ampero como intercambiáveis por suposição.

## Fase D — timbres, futura

Referência de áudio isolado WAV estéreo, 15–30 s, notas/ritmo, cauda em silêncio. Estimar delay por repetições, reverb por envelope/decay, espectro e dinâmica. Não identificar com certeza modelo de amp ou pedal pelo áudio. Montar hipótese, testar A/B em volume igual, corrigir parâmetros. Para groove, pouca ambiência; para dedilhado e base worship, chorus bonito e cauda definida sem shimmer; solo sem embolar. Não depender de plugins externos incompatíveis.

## Definição de pronto

Para afirmar que a análise offline está concluída: todos os campos conhecidos têm referência, catálogo integral inspecionado, parser comprovado, hipóteses não resolvíveis offline documentadas, cobertura explícita e todos os dados preservados. Para afirmar que o formato foi completamente dominado: não há campos essenciais de semântica desconhecida para o escopo escolhido, writer validado e importação/round-trip comprovados em hardware/firmware alvo. Não confundir os dois marcos. Se não for possível completar uma fase, relatar bloqueio e o menor próximo experimento necessário.

## Matriz de evidência (modelo)

`field_id | format_version | offset | length | endian | type | raw_example | display_example | source_path:line | commit | fixture/hash | test | confidence | limitations | date`

Use níveis: CONFIRMADO OFFLINE, DOCUMENTADO UPSTREAM, HIPÓTESE, VALIDADO NO EDITOR, VALIDADO EM HARDWARE. A leitura de bytes pode ser confirmada sem que a semântica esteja. Nunca promover automaticamente uma hipótese por correlação.
