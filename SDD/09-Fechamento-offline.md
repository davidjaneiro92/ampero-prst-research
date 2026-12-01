# Engenharia reversa offline dos PRST

**Versão 0.4.1 · 30/11/2026.** Offsets em decimal e base zero. Os inteiros e Float32 multibyte apresentados usam little-endian.

## Amostras e validação

O acervo inclui 30 presets do kit, três backups locais, 13 ocorrências de dumps USB do upstream e dois presets de Koichi Korenaga publicados pela Hotone Japan como KK Kitchen Sink Live e Rec. Os nomes no arquivo são `KK Basic HT` e `KK Line HT`. O ZIP adicional do GitHub contém os mesmos 62 arquivos do commit `9c868b04d90e4d5a33b3bd2cf7683dc2fedc18f3`. [Publicação das amostras](https://www.hotone.jp/blog/1175) · [Hashes e dados por amostra](../Ampero_II_Stage_SDD/evidencias/variantes_prst_offline.json)

| Formato observado | Tamanho descompactado | Início da seção 0 | Corpo da seção 7 | Início dos corpos 8 e 9 |
|---|---:|---:|---:|---|
| PRST do kit, 30 arquivos | 7.605 | 0 | 170 B | 7425 e 7524 |
| PRST Hotone Japan e backups, cinco arquivos | 7.701 | 0 | 266 B | 7521 e 7620 |
| Dump USB, 13 ocorrências | 7.705 | 4 | 266 B | 7525 e 7624 |

As duas variantes de PRST têm o mesmo envelope Base64 → JSON de bytes → LZO1X e as mesmas dez seções. As seções 0–6 têm os mesmos comprimentos. A variante longa traz 96 bytes extras na seção 7. A partir da seção 8, o deslocamento entre os PRST é 96 bytes. A imagem USB começa com quatro bytes de índice do patch. O campo em 26 vale 2 nos 30 do kit e 3 nos cinco PRST longos. Como o USB longo contém ambos os valores no campo correspondente, o leitor identifica o leiaute pela estrutura e pelo comprimento. **CONFIRMADO OFFLINE nas amostras.**

O inspetor leu os 35 binários, seus nomes, seções, ordens e cenas. Em modo de comparação ele agrupa diferenças por seção, com offsets dos dois arquivos. A rodada voltou a conferir os 30 hashes, os 45.000 valores, as 7.605 distribuições de bytes e os hashes dos seis WAVs. Foram testados arquivos idênticos, variantes de tamanho diferente e entradas inválidas. O teste foi em Windows e Python 3.12 com `lzokay 2.1.0`. Para rodar o inspetor, use o clone local e a biblioteca `lzokay`. [Inspetor somente leitura](../Ampero_II_Stage_SDD/tools/inspect_prst.py) · [Verificador do kit](../Ampero_II_Stage_SDD/tools/verify_readonly.py)

```powershell
python -B -X utf8 Ampero_II_Stage_SDD/tools/inspect_prst.py "arquivo.prst"
python -B -X utf8 Ampero_II_Stage_SDD/tools/inspect_prst.py "antes.prst" "depois.prst"
```

## Backups da pedaleira do proprietário

Após realinhar os corpos das seções, os pares `A04-3 → A55-3 MARSHALL HENDRIX` e `A05-3 → A56-3 VOX WORSHIP` apresentam duas diferenças de corpo. O primeiro byte em 26 passou de `02` para `03` e a seção 7 ganhou 96 bytes `FF` no intervalo `[7417, 7513)`. O campo de comprimento em 7243 passou de 170 para 266. Os parâmetros, as cenas, o roteamento e o restante do conteúdo coincidem byte a byte. O candidato a A Pan em 7203 vale 0 em ambos os lados dos dois pares. **CONFIRMADO OFFLINE.** [Comparação por seção e hashes](../Ampero_II_Stage_SDD/evidencias/variantes_prst_offline.json)

O terceiro backup, `A01-1 Ampero To Stage`, também tem 7.701 bytes. Sua extensão de seção 7 guarda 12 Float32 LE em 0 e 12 em 600, padrão também observado nos KK e no USB. As duas formas de preenchimento mostram que o conteúdo deve ser preservado para cada arquivo. O Quick Access candidato em 135 contém `03 07 08 00 00 00`, primeiro exemplo de PRST do acervo com os três primeiros bytes preenchidos. A associação aos três alvos ainda requer uma alteração isolada. [Dados dos backups](../Ampero_II_Stage_SDD/evidencias/variantes_prst_offline.json)

## Cenas e herança de valores

O manual descreve cenas 2–5 vinculadas à cena 1 até uma alteração individual. A alteração pode envolver on/off, parâmetros, tempo e volume. A região de 319 bytes após o BPM tem a seguinte interpretação candidata. [Manual da Stage, seção Scenes](https://res.hotoneaudio.com/prod/support/Ampero%20II%20Stage_Online%20Manual_EN_Firmware%20V1.5.1.1761815404453.pdf#page=52)

| PRST | USB | Representação observada | Interpretação |
|---|---|---|---|
| 6332–6336 | 6336–6340 | Cinco UInt8 | Candidatos a indicadores de cena configurada |
| 6337 | 6341 | UInt8 | Máscara candidata de volume |
| 6338 | 6342 | UInt8, `FF` nas amostras citadas | Máscara candidata de tempo, a confirmar |
| `6339 + slot` | `6343 + slot` | 12 UInt8 | Máscaras candidatas de estado on/off dos slots |
| `6351 + 25×slot + ID` | `6355 + 25×slot + ID` | 300 UInt8 | Máscaras candidatas de alteração individual de parâmetros |

- Os cinco indicadores são `01 01 00 00 00` no kit, todos `01` nos dois KK, `01 01 01 00 00` no fixture U280 e `01 00 00 00 00` no Empty U286. A semântica é **HIPÓTESE**. A leitura do nome termina no primeiro NUL, como em `Cln\0e 1\0` no KK Live. Os bytes posteriores ao NUL fazem parte da imagem.
- O melhor ajuste das amostras usa o bit `1 << cena_zero_based`, limpo quando há alteração individual. No KK Live, o slot 7, ID 0, muda de 50 para 58 na cena 2 e tem máscara `FD`. Em U280, `FB` no byte USB 6382 acompanha o valor do slot 1, ID 2, que vai de 7 na cena 1 para 10 na cena 3. Nos dois KK, 28 parâmetros divergem da cena 1 com bit limpo e 48 guardam valor diferente com bit setado. Três guardam o mesmo valor com bit limpo. A semântica de edição tem evidência forte e a regra efetiva de reprodução continua em aberto.
- Nos KK, as 21 diferenças de on/off têm bit limpo e outros 11 bits limpos correspondem a um estado igual ao da cena 1. No kit, o byte 6337 é `FD` em todos os 25 presets que guardam 30 como volume candidato da cena 2. Nos outros cinco é `FF`. Preserve as máscaras junto com os valores brutos.

## Quick Access, EXP, footswitches e MIDI

- **Quick Access.** A seção 2 do PRST guarda `FF FF FF 00 00 00` nos 30 originais do kit e nos dois públicos. O USB Pick Strumming (U96, corpo em 139) tem `01 02 07 00 00 00`. Os primeiros três bytes apontam para os slots físicos de Squeezer, Acoustic Pre e Club. A hipótese é de três alvos seguidos de três seletores. Acoustic Pre carece de widget ID 0 no catálogo fixado, e o significado exato do seletor fica em aberto. [Guia USB](02-Repositorio-e-USB.md)
- **EXP.** Dois vetores de 12 UInt8 começam em 7249 e 7261. Nos KK, o alvo de índice 0 é `(6,0)` no Live, alinhado a Custom Trem/Depth, e `(7,0)` no Rec, alinhado a Analog Delay S/Mix. O índice 4 é `(1,3)` em ambos, alinhado a Clay Wah/Position. Três vetores de 12 Float32 começam em 7273, 7321 e 7369, compatíveis com Min, Max e Curve. O último tem `1.0` no índice 4 dos KK e `0.0` nos demais. A ordem candidata é EXP1 nos índices 0–3, EXP2 em 4–7, EXP3 em 8–11. Os códigos de curvas e os alvos especiais requerem amostras anotadas. [Manual, seções EXP e controle](https://res.hotoneaudio.com/prod/support/Ampero%20II%20Stage_Online%20Manual_EN_Firmware%20V1.5.1.1761815404453.pdf)
- **Footswitches.** Os KK contêm `1B 1C 1D 1E 1F 24 0D` em 149–155. As capturas e o upstream sustentam `1B–1F` para Scene 1–5 e `0D` para Tap Tempo. `0F`, `20`, `21`, `22` e `24` permanecem com função indeterminada. A seção 8 mostra repetições em passos de 13 bytes, compatíveis com sete registros. Algumas flags apontariam a slots vazios sob interpretações simples, o que mantém a associação exata de cada flag em aberto. [Códigos no upstream fixado](https://github.com/jpfaria/hotone-ampero-2/blob/9c868b04d90e4d5a33b3bd2cf7683dc2fedc18f3/ampero2/protocol.py#L275-L279)
- **MIDI.** O manual documenta três mensagens para cada um dos sete footswitches em Stomp Mode e seis por patch. Isto explica as 27 triplas da seção 9. As últimas seis são comprovadas no USB, começando em 7687. Em U280 a primeira é `00 38 7F`, canal 1, CC56, valor 127. Os offsets correspondentes em PRST são 7587 e 7683, respectivamente para 7.605 e 7.701 bytes. As primeiras 21 triplas são candidatas a Footswitch MIDI. Os 32 PRST guardam `FF 00 00` nas 27 posições, por isso a ordem dos registros de footswitch segue em aberto. [Manual, seções Footswitch MIDI e Patch MIDI](https://res.hotoneaudio.com/prod/support/Ampero%20II%20Stage_Online%20Manual_EN_Firmware%20V1.5.1.1761815404453.pdf) · [Teste documentado via USB](https://github.com/jpfaria/hotone-ampero-2/commit/93436d7eaf9ad9a4ff6c7be44f87752d1e6311a8)

## Roteamento

- Nos 26 presets do kit com um amp, sete Float32 a partir de 7199 são `[100, 0, 100, 0, 0, 50, 0]`. Nos quatro com amps em linhas separadas são `[100, 50, 100, -50, 0, 60, 0]`. A ordem coincide com os controles descritos para Mixer Node, `A Level`, `A Pan`, `B Level`, `B Pan`, `B Polarity`, `Master` e `Master Sum`. O mapeamento tem evidência forte e ainda requer um par com um controle do mixer alterado. [Manual, Split e Mixer Node](https://res.hotoneaudio.com/prod/support/Ampero%20II%20Stage_Online%20Manual_EN_Firmware%20V1.5.1.1761815404453.pdf#page=37)
- Os bytes 7155–7156 são `[2,4]` nos quatro presets do kit com amps em pistas separadas. Nos KK os dois amps estão na linha A e a dupla é `[6,FF]`. Na imagem USB Empty de U286, o par correspondente é `[FF,FF]`. A hipótese é de posições de fronteira do split e do mixer.
- A seção 6 é byte a byte idêntica nos KK. A versão Live tem FX Loop Send antes do CAB, ligado nas cinco cenas. A versão Rec, publicada para saída balanceada estéreo, guarda outra ordem de efeitos e usa CAB antes dos delays e reverbs da segunda pista. O par permite conferir a posição do bloco SEND. Para identificar o grafo da seção 6 ainda é preciso isolar uma mudança de topologia. [Instruções e saídas dos KK](https://www.hotone.jp/blog/1175)

## Divisão rítmica e resolução de IR

O `SyncDefault` do Infidelay ancora quatro códigos em todas as versões de catálogo consultadas: `4 → 1/4`, `5 → 1/4D`, `7 → 1/8` e `8 → 1/8D`. A ordem da tabela do manual sugere esta sequência de 0 a 10: `1/1`, `1/2`, `1/2D`, `1/2T`, `1/4`, `1/4D`, `1/4T`, `1/8`, `1/8D`, `1/8T` e `1/16`. Os sete demais códigos continuam inferidos pela ordem. [Manual Stage, tabela Tap Divide](https://res.hotoneaudio.com/prod/support/Ampero%20II%20Stage_Online%20Manual_EN_Firmware%20V1.1.0.1719546133651.pdf) · [Lista de efeitos, Infidelay](https://res.hotoneaudio.com/prod/support/Ampero%20II%20Stage_Effect%20List_EN_Firmware%20V1.4.1.1750212624341.pdf)

O Dual Delay usa o mesmo `ValToStr_025`. Em CLEAN WORSHIP, `L Sync=1` e `Time L=8` nas cinco cenas dão evidência forte de colcheia pontuada. Aplique a interpretação candidata apenas quando o valor bruto do controle Sync é 1. Há valores fora do enum no corpus. O tempo em milissegundos depende do BPM efetivo, que pode ser global. Para o User IR, `0 = Normal` e `1 = High` seguem candidatos pela ordem documentada. O kit oferece 170 ocorrências em 0 e falta uma amostra anotada em High. [Metadados do editor oficial](08-Editor-Oficial.md)

## Checagem final do envelope e da integridade

Os 30 originais e três backups locais usam Base64 canônico em uma linha, JSON compacto com uma lista de bytes e um fluxo LZO1X com final `11 00 00`. Nas 30 imagens de 7.605 bytes do kit, verificadas contra os SHA-256, testamos todas as posições candidatas para soma de bytes de 16 e 32 bits, CRC16-CCITT com valor inicial `0` ou `FFFF`, CRC32 e Adler32. O cálculo usou a imagem inteira com a posição candidata excluída e a comparação testou as duas ordens de bytes. A busca retornou zero posições consistentes para esses seis cálculos. Outros escopos ou algoritmos continuam em aberto. [Resultados da checagem](../Ampero_II_Stage_SDD/evidencias/variantes_prst_offline.json)

## Reexportação em .NET

A CLI .NET verificou 30 presets e reexportou o WORSHIP SOLO V2 com zero diferenças nos 7.605 bytes descomprimidos. O resultado é offline. [Evidência e testes pendentes](11-Exportacao-PRST-e-Dependencias-IR.md#evidência-e-aceite)

## Aceitação pelo editor e confirmação no equipamento

A Hotone publica os dois KK como arquivos para importação pela opção Import Patch / Choose Local do software. Isso dá ao leitor duas amostras públicas do formato e um fluxo documentado de importação. As regras de validação de cada campo e a aceitação de um arquivo modificado exigem ensaio específico na versão de destino. A captura de Firmware Settings informa **V1.7.0** no equipamento do proprietário. A lista oficial associa essa versão ao editor 1.5.1 que foi encontrado instalado e o upstream também usou V1.7.0 nas capturas. [Registro da captura](../Ampero_II_Stage_SDD/evidencias/variantes_prst_offline.json) · [Lista oficial de firmware](https://www.hotone.com/support/2?pid=83&tid=1)

O proprietário informou que importou os presets e os IRs originais do kit e que funcionaram na Stage V1.7.0. Os três arquivos de `backupAmpero` conferem com os hashes já registrados. O relato confirma o uso dos originais na configuração atual. A identidade do áudio associado a User IR 7 permanece em aberto. [Relato e hashes](../Ampero_II_Stage_SDD/evidencias/variantes_prst_offline.json) · [IRs](04-IR.md)

O estudo de leitura está fechado para as amostras disponíveis. A primeira criação autorizada usou os campos mapeados e conservou a estrutura do roteamento. O proprietário confirmou a importação e o funcionamento do WORSHIP SOLO na Stage V1.7.0. A avaliação do timbre em execução segue em andamento. [Primeiro teste](06-Historico.md#primeiro-teste-worship-solo) · [Plano de validação](05-Plano-de-validacao.md)
