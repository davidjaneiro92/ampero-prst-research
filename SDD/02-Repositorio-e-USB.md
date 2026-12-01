# Repositório de referência e protocolo USB

## Identidade e proveniência

- Nome exato: `jpfaria/hotone-ampero-2`.
- URL: https://github.com/jpfaria/hotone-ampero-2
- Clone: `git clone https://github.com/jpfaria/hotone-ampero-2.git`.
- Branch observada: `main`. Licença MIT. Arquivado em 28/10/2026 (somente leitura no GitHub; fork/clone possível).
- Clonado em `vendor/hotone-ampero-2` no commit `9c868b04d90e4d5a33b3bd2cf7683dc2fedc18f3`, com 62 arquivos rastreados. [Commit de referência](https://github.com/jpfaria/hotone-ampero-2/tree/9c868b04d90e4d5a33b3bd2cf7683dc2fedc18f3)
- As capturas do autor usam a Stage com firmware V1.7.0, editor `com.hotone.mp380` e macOS/CoreMIDI. A versão numérica do editor usado nas capturas e o firmware que gerou o kit permanecem desconhecidos. A validação no Codex usou Windows e arquivos locais. [Protocolo do autor](https://github.com/jpfaria/hotone-ampero-2/blob/9c868b04d90e4d5a33b3bd2cf7683dc2fedc18f3/docs/protocol.md)

## Fontes e cobertura

| Arquivo / diretório no commit | Evidência |
|---|---|
| `README.md` | Escopo, recursos, comandos disponíveis e limitações |
| `docs/protocol.md:72` | Imagem binária, offsets e experimentos documentados |
| `docs/captures/*.txt` | 152 mensagens de duas capturas, com nove dumps de patch reconstituídos |
| `ampero2/patch.py:122` | Estrutura do dump USB, campos de preset e inventários |
| `ampero2/catalog.py:39` e `resolve.py:75` | Acesso a modelos e resolução por nomes e aliases |
| `ampero2/catalog_build.py:18` | Origem e transformação do catálogo |
| `ampero2/protocol.py:49` e `protocol.py:69` | Checksum e leitura do frame. Funções `msg_*` para o protocolo. |
| `ampero2/device.py:64` | Reconstituição do dump a partir de múltiplas mensagens |
| `ampero2/cli.py:164` e `cli.py:192` | Operações locais do catálogo e entrada do CLI |
| `ampero2/ir.py:18` e `namb.py:14` | A biblioteca do editor converte WAV e NAM no macOS. Os vetores de teste exercitam o empacotamento já convertido. |
| `ampero2/state.py:52` e `reamp.py:48` | Estado de entrada e áudio USB no upstream, com portas e fluxo simulados nos testes |
| `ampero2/mmon_export.py:27` | Leitura de capturas MIDI Monitor e decodificação de frames |
| `tests/fixtures/patch*` | Quatro dumps, incluindo o par de entrada A58-2 e a mensagem CC56 em A57-1 |
| `tests/` | Vetores USB, catálogo, estado de entrada, reamp simulado e planejamento com transporte simulado |
| `tools/build_reference.py:17` | Geração da referência de comandos, catálogo e EQ global |
| `skills/`, `.claude-plugin/` e `docs/superpowers/` | Guia do CLI e projeto do fluxo de timbre. O script `build_patch.py` monta planos para o CLI USB. |

Os 13 dumps examinados representam oito imagens binárias diferentes. O mapa inclui o arquivo, as linhas da captura quando aplicável e o SHA-256 da imagem de cada ocorrência. A suíte offline passou em 135 testes. Dois testes de entrega de sinais POSIX ao próprio processo foram excluídos no Windows. [Mapa dos dumps](../Ampero_II_Stage_SDD/evidencias/mapeamento_codex.json) · [Registro dos testes](../Ampero_II_Stage_SDD/evidencias/verification_codex.log)

## Catálogo

O catálogo integral tem 39.099 linhas, 609 entradas em 18 categorias, 603 códigos distintos e 3.214 widgets. O conversor usa o asset `v1.0.9_alg_data.json` e conserva `Name`, `ID`, `knobID`, `Type`, `SubType`, `DefaultValue`, `DisplayMin`, `DisplayMax`, `Step`, `Codeing`, `Sync` e `SyncDefault` quando presentes. A execução do conversor sobre o asset da instalação oficial 1.5.1 reproduziu integralmente o JSON do upstream. O asset original ajuda a interpretar os efeitos pelas descrições mais longas. [Editor oficial](08-Editor-Oficial.md) · [Catálogo normalizado](../Ampero_II_Stage_SDD/vendor/hotone-ampero-2/ampero2/catalog.json)

Seis códigos HQ são compartilhados entre AMP e PRE AMP. A chave `(categoria, código)` evita que uma entrada sobrescreva outra como acontece no dicionário por código de `Catalog.__init__`. No corpus, os 275 slots preenchidos e seus 63 códigos foram resolvidos usando a categoria armazenada. Os metadados de todos os modelos observados, incluindo IDs não contíguos, estão no mapa JSON com linha do catálogo e ocorrências por preset.

O catálogo contém 99 nomes de codificador `ValToStr_*`. Tipos brutos dos widgets são `0`, `2`, `3` e `4`. A implementação das conversões, a tabela de figuras rítmicas, o significado de todos os enums, as unidades e os limites de DSP ainda exigem evidência específica. `Sync` no widget de controle identifica o ID do parâmetro afetado nos exemplos observados, como `L Sync` e `Time L` no Dual Delay. [Mapa de parâmetros](../Ampero_II_Stage_SDD/evidencias/mapeamento_codex.json)

## USB versus arquivo exportado

| Campo | Offset USB | Offset PRST | Observação |
|---|---:|---:|---|
| Nome | 34 | 30 | alinhamento local -4 |
| Footswitch | 153 | 149 | candidato, interpretação não validada |
| Ordem | 176 | 172 | permutação |
| Categoria | 188 | 184 | 12 bytes por slot físico, `FF` vazio |
| IDs de modelos | 200 | 196 | UInt32 LE |
| Parâmetros | 256 | 252 | Float32 LE |
| Flags | 6256 | 6252 | 5 × 12 |
| Volume candidato | 6316 | 6312 | 5 × UInt16 LE. Valor no PRST varia entre 28 e 97. |
| Tempos | 6326 | 6322 | UInt16 LE |
| Nomes de cena | 6655 | 6651 | campos de 8 bytes |
| Fonte de entrada A | 6703 | 6699 | par USB comprova 0 → 2; campo PRST constante em 0 |
| Cabeçalho da seção 7 | 7243 | 7239 | tag 7 em ambos, corpo com 266 ou 170 bytes |
| Cabeçalho da seção 8 | 7517 | 7417 | alinhamento de 100 bytes a partir daqui |
| Cabeçalho da seção 9 | 7616 | 7516 | corpo de 81 bytes em ambos |
| Seis mensagens MIDI do patch | 7687 | 7587, candidato | últimas seis triplas da seção 9 |
| Comprimento total | 7.705 | 7.605 | índice inicial USB de 4 bytes e extensão de 96 bytes na seção 7 |

As dez seções foram percorridas até o fim das duas amostragens. As seções 0 a 6 têm comprimentos idênticos e os primeiros 170 bytes da seção 7 mantêm o alinhamento estrutural de quatro bytes. Nos 13 dumps, a extensão após esses 170 bytes guarda duas séries de 12 Float32 LE, a primeira toda 0 e a segunda toda 600. O significado físico dessas séries permanece em aberto. [Especificação PRST](03-Formato-PRST.md) · [Matriz de rastreabilidade](07-Matriz-de-rastreabilidade.md)

O PRST público de 7.701 bytes também contém essas duas séries, com 266 bytes na seção 7. Seus cabeçalhos mantêm a diferença de quatro bytes em relação ao USB até o final. A diferença de 100 bytes da tabela se aplica ao PRST do kit. [Comparação das três imagens](09-Fechamento-offline.md#amostras-e-validação)

## Transporte e controles

O enquadramento SysEx tem comprimento e deslocamento de 14 bits, bytes representados por nibbles e checksum próprio do frame. Após montar os chunks do dump, o decodificador lê o fluxo LZO1X a partir do offset 8 do payload. O envelope de arquivo aplica Base64 e JSON antes do LZO1X. `protocol.py:49` calcula o checksum do transporte. A pesquisa ainda precisa confirmar qualquer regra de integridade adicional exigida pelo editor nos PRST.

Dos dez códigos de footswitch observados em PRST, o upstream identifica `0C` (A2), `0D` (Tap Tempo), `10` (Bank−), `1B` (Scene 1), `1C` (Scene 2) e `29` (EXP 1/2). Restam `0F`, `20`, `21` e `22`. Os sete bytes do PRST se alinham aos da imagem USB. A ordem de exibição distribui as posições 0–5 na primeira linha e 6–11 na segunda. A seção 6 tem os candidatos de roteamento a validar. [Códigos USB](https://github.com/jpfaria/hotone-ampero-2/blob/9c868b04d90e4d5a33b3bd2cf7683dc2fedc18f3/ampero2/protocol.py#L275-L279)

| Área | Cobertura da implementação USB | Pendente para PRST |
|---|---|---|
| Presets e cenas | Listagem, leitura, seleção, save, nomes, parâmetros, modelo, on/off, tempo e templates | Aceitação pelo editor, herança de valores e extensão do nome |
| Controles | Footswitch, volume, Quick Access, EXP, fonte de entrada A, seis mensagens MIDI | Códigos restantes, intervalo e curva EXP, escala de volume e demais canais |
| Roteamento e globais | Leitura da entrada A e das páginas de I/O, USB, MIDI, controle e EQ. Setters para os campos documentados. | Nós de entrada e saída, splitter e mixer, distinção entre estado global e exportado |
| Arquivos externos | Inventários, carregamento de IR, NAM e CLONE, rename/delete de NAM, delete de CLONE | Dependência de slots, conversão exata e compatibilidade por firmware |

O autor registrou diferenças de disponibilidade entre leitura e edição e a condição de cena 1 no caminho de edição do CLI. Esses dados pertencem ao protocolo do autor. A verificação do Codex se limitou a amostras salvas e aos testes offline. [Notas do autor](https://github.com/jpfaria/hotone-ampero-2/blob/9c868b04d90e4d5a33b3bd2cf7683dc2fedc18f3/docs/learnings.md) · [Plano de validação](05-Plano-de-validacao.md)
