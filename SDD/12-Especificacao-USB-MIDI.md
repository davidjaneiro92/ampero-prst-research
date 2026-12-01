# 12 · Especificação USB-MIDI da Ampero II Stage

## Escopo e origem

O transporte de controle observado é USB-MIDI SysEx na porta `Ampero II Stage MIDI`, separado do áudio USB. O upstream registrou o editor `com.hotone.mp380` via CoreMIDI e MIDI Monitor em uma Stage V1.7.0. A versão numérica daquele editor não foi registrada. O editor Windows 1.5.1 foi usado na análise local de catálogo. O projeto reconstituiu dumps a partir de arquivos e fixtures, sem enviar mensagens ao equipamento. [Proveniência](02-Repositorio-e-USB.md) · [Referência upstream fixada](https://github.com/jpfaria/hotone-ampero-2/blob/9c868b04d90e4d5a33b3bd2cf7683dc2fedc18f3/docs/protocol.md)

## Envelope SysEx

Offsets zero-based. Comprimento e offset usam dois grupos de sete bits, valor `lo | (hi << 7)`.

| Offset | Campo | Representação observada |
|---:|---|---|
| 0 | Início | `F0` |
| 1–6 | Assinatura | `21 25 4D 50 00 00` |
| 7 | Checksum do frame | Soma dos bytes do offset 10 até antes de `F7`, módulo 128, regra de geração upstream |
| 8 | Comando | `11` consulta, `12` dado |
| 9–10 | LEN | Comprimento total do payload em bytes decodificados |
| 11–12 | OFF | Offset deste fragmento no payload decodificado |
| 13 até penúltimo | Dados | Dois nibbles por byte, primeiro o alto. Decodificação `(alto << 4) \| baixo` |
| Último | Fim | `F7` |

O parser upstream valida a assinatura e exige quantidade par de nibbles. O cálculo de checksum está no caminho de geração. O parser de referência não rejeita todos os frames de resposta por esse checksum. O autor observou valores `01` e `03` no equipamento. A regra do checksum SysEx é uma propriedade do transporte. A integridade do envelope PRST continua uma questão separada. [Implementação upstream](https://github.com/jpfaria/hotone-ampero-2/blob/9c868b04d90e4d5a33b3bd2cf7683dc2fedc18f3/ampero2/protocol.py#L49-L91)

## Remontagem e imagem de patch

1. Selecione os frames da mesma resposta e decodifique os nibbles.
2. Ordene por `OFF`. A primeira janela começa em zero. Cada offset deve coincidir com o total já remontado. Lacunas, sobreposições e comprimento final diferente de `LEN` invalidam a remontagem de referência.
3. O payload de resposta de patch começa com `00 00 00 01` e quatro bytes de comprimento little-endian. O fluxo LZO1X começa no offset 8, depois da remontagem.
4. Ao descomprimir, a imagem USB tem 7.705 bytes no corpus. Os quatro primeiros são o índice de patch UInt32 LE. A partir do offset 4 vêm dez seções, cada qual com tag UInt32 LE e comprimento UInt32 LE, seguidos pelo corpo.

O upstream observou até 185 bytes decodificados por fragmento de dump e usa 183 no caminho de upload. Esses números descrevem o comportamento registrado. O tamanho útil de cada fragmento vem do frame recebido. [Remontagem upstream](https://github.com/jpfaria/hotone-ampero-2/blob/9c868b04d90e4d5a33b3bd2cf7683dc2fedc18f3/ampero2/patch.py#L82-L110)

| Tag | Cabeçalho USB | Corpo USB | Tamanho |
|---:|---:|---:|---:|
| 0 | 4 | 12 | 10 |
| 1 | 22 | 30 | 101 |
| 2 | 131 | 139 | 6 |
| 3 | 145 | 153 | 15 |
| 4 | 168 | 176 | 72 |
| 5 | 248 | 256 | 6439 |
| 6 | 6695 | 6703 | 540 |
| 7 | 7243 | 7251 | 266 |
| 8 | 7517 | 7525 | 91 |
| 9 | 7616 | 7624 | 81 |

### Campos principais e correspondência PRST

- Nome USB em 34–50, ASCII até NUL. Sete códigos de footswitch em 153–159. Ordem em 176–187, categoria em 188–199, códigos UInt32 LE em 200–247. Vazio usa categoria `FF` e código `FFFFFFFF`.
- A tabela de ordem resolve `order[posição] = slot físico`. Posições 0–5 pertencem à primeira linha visual e 6–11 à segunda. O endereço dos parâmetros usa o slot físico.
- Parâmetro Float32 LE em `256 + 1200 × cena + 100 × slot + 4 × parâmetro`. A tabela contém 5 cenas, 12 slots e 25 valores por slot. Flags em `6256 + 12 × cena + slot`.
- Volume candidato UInt16 LE em `6316 + 2 × cena`, BPM UInt16 LE em `6326 + 2 × cena`, nome de cena ASCII/NUL com oito bytes em `6655 + 8 × cena`. Fonte A em 6703. Os seis trios MIDI observados começam em 7687.
- Na seção 7, os 96 bytes após os primeiros 170 são 24 Float32 LE, 12 zeros seguidos de 12 valores 600. A interpretação desses valores ainda está em aberto.
- No PRST exportado longo, remova quatro bytes dos offsets USB correspondentes. No PRST curto, a seção 7 tem 170 bytes e a diferença passa de quatro para 100 bytes a partir da seção 8. O arquivo exportado envolve o fluxo LZO1X numa lista JSON de bytes codificada em Base64. [Tabela de correspondência](02-Repositorio-e-USB.md#usb-versus-arquivo-exportado) · [Especificação PRST](03-Formato-PRST.md)

## Mensagens, globais e recursos

Os códigos abaixo são famílias observadas ou implementadas no upstream. O cabeçalho do payload tem tipo, operação e alvo. Mensagens normais carregam comprimento interno e um fluxo LZO1X. Mensagens curtas normalmente usam uma sequência literal terminada por `11 00 00`. Consultas de cena e inventário têm variantes sem esse trailer. A leitura do patch atual devolve o buffer de edição. O índice linear do patch é `(banco - 1) × 5 + posição - 1`.

| Área | Identificadores de payload hexadecimal | Evidência e limites |
|---|---|---|
| Patch e cena | leitura `00 00 00 01`, seleção de patch `00 00 09 00`, gravação `00 00 00 05`, cena `01 00 00 03` | O dump também pode ser emitido quando há troca pelo footswitch |
| Blocos | parâmetro `03 00 04 01`, modelo `02 00 04 01`, flags `04 00 09 01` | Modelo depende da chave categoria e código. Flags carregam doze estados mais a cena |
| Cena e controles | nome `07 00 09 01`, BPM `02 00 09 01`, volume `01 00 09 01`, footswitch leitura `00 00 03 01` e escrita `01 00 03 01` | Herança de cena, escalas e funções desconhecidas têm evidências específicas no SDD |
| Atribuições | Quick Access `01 00 02 01`, EXP `02 00 06 01`, fonte A `01 00 05 01`, MIDI `02 00 0B 01` | Fonte A 0 entrada, 1 FX Return, 2 USB Out 3/4. Faixa e curva do EXP permanecem abertas |
| Globais | consulta `00 00 PG 00` | Página 0 mestre, 1 I/O, 2 áudio USB, 3 EQ, 6 MIDI, 7 controles, 8 display/seleção, 9 patch atual, 10 com semântica aberta |
| Inventários | patches `00 00 08 01`, IR `03 00 00 04`, CLONE `03 00 00 07`, NAM `03 00 00 08`, firmware `05 00 00 03` | Nomes IR em 50 campos de 32 bytes. CLONE e NAM em 30 campos de 17 bytes |
| Recursos | IR `00 00 00 04`, CLONE `00 00 00 07`, NAM `00 00 00 08`, resposta `00 00 00 06` | São transferências separadas do PRST. Conversão de recursos pertence ao editor e ao upstream |

Na transferência IR, a imagem documentada é índice UInt32 LE, nome de 32 bytes, 2.048 amostras de 24 bits armazenadas em Int32 LE e soma de 16 bits. O editor observado produziu WAV temporário mono a 44,1 kHz e 24 bits. A convenção USB para User IR visível `n` é `30 + n - 1`. O código de modelo PRST usa outra base. NAM e CLONE usam imagens com soma de 16 bits armazenada num campo UInt32, slot UInt32, nome de 20 bytes, marcador `01 00 00 00` e dados do recurso. [Detalhes de páginas, corpos, respostas e handshake no upstream](https://github.com/jpfaria/hotone-ampero-2/blob/9c868b04d90e4d5a33b3bd2cf7683dc2fedc18f3/docs/protocol.md#messages-body-in-brackets) · [Dependências de IR](11-Exportacao-PRST-e-Dependencias-IR.md)

## Material reconstituído offline

O inventário abaixo vem do mapa local de evidências. A contagem é por ocorrência, incluindo dumps repetidos. SHA-256 sobre a imagem descomprimida.

| Captura ou fixture | SHA-256 |
|---|---|
| `tests/fixtures/patch138.hex` | `328b47715d915985d515536845fa49e43d0dd7e2caca4905823765e715732e9a` |
| `tests/fixtures/patch_a57_1_midi_cc56.bin` | `6da317fbda92b745e72f84b74b35142462135742b34ebfe82228efcaf089bb98` |
| `tests/fixtures/patch_input_source_input.bin` | `a9e61e50d4da562dd7ed4f47a1a9b6939e648ccd0a736e9827397db26b8ce50c` |
| `tests/fixtures/patch_input_source_usb34.bin` | `b3a20b8dc7d8e6bbb3e4dcdcc364021163636b6559f510e0d0bbc44660d9251c` |
| `docs/captures/ampero-sysex-capture-2026-09-07.txt:4-6` | `328b47715d915985d515536845fa49e43d0dd7e2caca4905823765e715732e9a` |
| `docs/captures/ampero-sysex-capture-2026-09-07.txt:10-12` | `328b47715d915985d515536845fa49e43d0dd7e2caca4905823765e715732e9a` |
| `docs/captures/ampero-sysex-capture-2026-09-07.txt:16-18` | `700fcccc75210427d7e01e858f1897e0652849f3d99c1f9a039acaf490e55038` |
| `docs/captures/ampero-sysex-capture-2026-09-07.txt:35-37` | `a4daed970a0dc743010a6617f767b1e0017b8470c20c221fbf6bcefbb14c7129` |
| `docs/captures/ampero-sysex-capture-2026-09-07.txt:45-47` | `a4daed970a0dc743010a6617f767b1e0017b8470c20c221fbf6bcefbb14c7129` |
| `docs/captures/ampero-sysex-capture-2026-09-07.txt:52-54` | `a4daed970a0dc743010a6617f767b1e0017b8470c20c221fbf6bcefbb14c7129` |
| `docs/captures/ampero-sysex-capture-2026-09-07.txt:60-62` | `a4daed970a0dc743010a6617f767b1e0017b8470c20c221fbf6bcefbb14c7129` |
| `docs/captures/ampero-sysex-capture2-2026-09-07.txt:42-44` | `9efddaa81d0056c6faba54a1e9ae8829c8b9c8888107007ef6b1de990f5c2a3d` |
| `docs/captures/ampero-sysex-capture2-2026-09-07.txt:53-55` | `4c468fcccdd4237a728b1375b41eb49d10720a9c409c0977a929759c59c8fac9` |

A CLI .NET implementa leitura e exportação de arquivos PRST. O cruzamento de capturas USB, catálogo e corpus está em `tools/map_readonly.py`. A reprodução e seus pré-requisitos estão no [README do projeto](../README.md). Topologia completa, escala de volume, todos os códigos de footswitch, faixa/curva EXP, origem da cadeia B e operações USB não observadas permanecem em aberto. O upstream relatou travamento após certas escritas. O critério atual é reproduzir os resultados por arquivos locais e exigir teste controlado para afirmar compatibilidade no equipamento. [Plano de validação](05-Plano-de-validacao.md) · [Matriz de rastreabilidade](07-Matriz-de-rastreabilidade.md)
