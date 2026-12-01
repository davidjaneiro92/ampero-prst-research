# Especificação do formato PRST — evidência offline

## Envelope

Cada arquivo do corpus contém texto Base64. Após a decodificação, a lista JSON de inteiros de 0 a 255 representa o fluxo LZO1X. A descompactação consome o fluxo desde o primeiro byte. Os 30 arquivos do kit produzem 7.605 bytes. Os dois da Hotone Japan e os três backups locais produzem 7.701 bytes. O verificador original usa o tamanho do kit. O inspetor valida os dois leiautes. [Inspetor](../Ampero_II_Stage_SDD/tools/inspect_prst.py)

Resumo da leitura dos dois leiautes.

```
base64_str = read_bytes(file).strip()
compressed = bytes(json.loads(base64_decode(base64_str)))
raw = decompress_bounded_lzo1x(compressed)
validate_section_tags_and_lengths(raw, known_layout_for_size(len(raw)))
```

A representação de escrita e a aceitação pelo editor permanecem em aberto. [Verificador de leitura](../Ampero_II_Stage_SDD/tools/verify_readonly.py)

## Estrutura das seções

CONFIRMADO OFFLINE nos 35 PRST inspecionados. A imagem descompactada tem dez seções consecutivas. Cada cabeçalho contém dois `UInt32 LE`, primeiro o identificador de 0 a 9 e depois o comprimento do corpo em bytes. O próximo cabeçalho começa em `offset + 8 + comprimento`. A tabela abaixo usa os offsets dos 30 arquivos do kit. Na variante de 7.701, o comprimento do corpo da seção 7 passa a 266, deslocando as seções 8 e 9 em 96 bytes. [Comparação das variantes](09-Fechamento-offline.md#amostras-e-validação) · [Mapa do kit e USB](../Ampero_II_Stage_SDD/evidencias/mapeamento_codex.json)

| ID | Cabeçalho | Início do corpo | Fim exclusivo | Bytes | Evidência do corpo |
|---:|---:|---:|---:|---:|---|
| 0 | 0 | 8 | 18 | 10 | `07 01 0C 03 07 05 02 02 03 06` constante |
| 1 | 18 | 26 | 127 | 101 | Quatro bytes `02 00 00 00` seguidos pelo nome |
| 2 | 127 | 135 | 141 | 6 | `FF FF FF 00 00 00` constante |
| 3 | 141 | 149 | 164 | 15 | Sete códigos de footswitch candidatos e oito bytes constantes |
| 4 | 164 | 172 | 244 | 72 | Ordem de exibição, categorias e códigos de modelo |
| 5 | 244 | 252 | 6691 | 6.439 | Parâmetros, flags e campos por cena |
| 6 | 6691 | 6699 | 7239 | 540 | Candidatos de entrada e roteamento |
| 7 | 7239 | 7247 | 7417 | 170 | Candidatos de atribuição EXP, com duas variantes |
| 8 | 7417 | 7425 | 7516 | 91 | 11 variantes, semântica a determinar |
| 9 | 7516 | 7524 | 7605 | 81 | 27 triplas `FF 00 00` em todos os PRST |

Os comprimentos conferem até o fim da imagem. A interpretação dos marcadores constantes nas seções 0, 1 e 2, a compatibilidade entre versões e as regras de aceitação pelo editor requerem evidência adicional.

## Campos dentro das seções

Offsets começam em zero, com limites finais inclusivos. Os tipos multibyte usam little-endian.

| Início | Fim | Comprimento | Representação | Status |
|---:|---:|---:|---|---|
| 30 | 46 | 17 | ASCII terminado por NUL, resíduos possíveis | leitura confirmada. Limite de nome no editor a validar. |
| 149 | 155 | 7 | bytes, candidato FS | leitura confirmada, semântica parcial |
| 156 | 163 | 8 | `FF FF FF FF FF 10 0F 12` | constante no corpus |
| 172 | 183 | 12 | UInt8[12], permutação 0..11 | leitura confirmada |
| 184 | 195 | 12 | UInt8[12], categoria por slot físico | 360 posições conciliadas com o catálogo |
| 196 | 243 | 48 | UInt32[12], IDs com FFFFFFFF para vazio | leitura confirmada |
| 252 | 6251 | 6000 | Float32[5][12][25] | leitura confirmada |
| 6252 | 6311 | 60 | UInt8[5][12], 0/1 | leitura confirmada, com nove flags 1 em slots vazios |
| 6312 | 6321 | 10 | UInt16[5], candidato volume | hipótese semântica |
| 6322 | 6331 | 10 | UInt16[5], tempos candidatos BPM | alinhamento USB |
| 6332 | 6650 | 319 | Cinco indicadores e 314 bytes candidatos a máscaras de cena | evidência diferencial, interpretação parcial |
| 6651 | 6690 | 40 | 5 × ASCII[8] | leitura confirmada |
| 6699 | 6699 | 1 | candidato fonte de entrada | todos zero |
| 7249 | 7272 | 24 | duas tabelas candidatas de 12 UInt8 | associação EXP em investigação |
| 7524 | 7604 | 81 | 27 triplas FF 00 00 | correspondência estrutural com seção 9 USB |

Leia o nome até NUL e preserve os bytes posteriores no campo. `order[posição]` retorna o slot físico e inclui posições vazias. Os pares `(0xFF, 0xFFFFFFFF)` identificam os 85 slots vazios. Os 275 pares preenchidos são compartilhados pelas cinco cenas, que armazenam parâmetros e flags próprios. A categoria resolve códigos repetidos. Por exemplo, `0x07000083` aparece quatro vezes como `AMP` (4) no corpus e também consta como `PRE AMP` (5) no catálogo. [Catálogo e ocorrências](../Ampero_II_Stage_SDD/evidencias/mapeamento_codex.json)

## Fórmulas e leitura

```
categoryOffset(slot) = 184 + slot
modelOffset(slot) = 196 + 4*slot
parameterOffset(scene, slot, parameter) = 252 + 1200*scene + 100*slot + 4*parameter
powerOffset(scene, slot) = 6252 + 12*scene + slot
volumeCandidateOffset(scene) = 6312 + 2*scene
tempoOffset(scene) = 6322 + 2*scene
sceneNameOffset(scene) = 6651 + 8*scene
```

`scene ∈ [0,4]`, `slot ∈ [0,11]`, `parameter ∈ [0,24]`. São 100 bytes por slot e 1.200 por cena. Use o `ID` do widget do catálogo ao localizar um parâmetro. Por exemplo, os quatro widgets de User IR ocupam os IDs 1, 5, 6 e 7. O catálogo cobre 6.940 ocorrências de valores com widgets nas cinco cenas dos 30 presets.

Há 185 valores diferentes de zero sem widget correspondente, sendo 24 em slots vazios e 161 em slots preenchidos. Há também 238 valores brutos fora de `DisplayMin/DisplayMax` (tolerância de 0,00001). Esses números incluem parâmetros com sincronização e possíveis dados de cenas herdados de outros modelos. Use os limites do catálogo para interpretar a interface após confirmar a conversão. Preserve os bytes na leitura e registre as divergências. Os dumps e as tabelas preservam os 45.000 valores.

## Comparação de corpus

- 30 × 7.605 = 228.150 bytes descompactados.
- 6.348 offsets constantes; 1.257 variáveis.
- Todas as 30 ordens são permutações; todos os valores Float32 finitos; flags 0/1 no corpus.
- Constância não prova que um campo seja reservado. Variação não prova significado.
- Os quatro presets de dois amplificadores compartilham `[6, 0, 3]` nos offsets 6701, 6703 e 6705, `[2, 4]` em 7155–7156 e Float32 `[50, -50, 60]` em 7203, 7211 e 7219. Os outros 26 têm `[5, 2, 0]`, `[6, 255]` e `[0, 0, 50]` nessas posições. A identidade de cada campo de roteamento é HIPÓTESE.
- As tabelas da seção 7 nos offsets 7249 e 7261 começam com `6` e `0` nos cinco presets A01, respectivamente. Os demais elementos são `FF`. O modelo do slot físico 6 varia entre Aozora Chorus e Modern Stereolizer nesse grupo. É plausível que o par indique slot e parâmetro de um alvo EXP. Um par de exports com mudança isolada é necessário para atribuir o significado.
- As distribuições completas estão no Markdown e no JSON histórico. Os 30 dumps hexadecimais e as 1.800 linhas de cena/slot dos anexos também foram confrontados com os binários neste ambiente. [Distribuições](evidencias/Mapa-byte-a-byte.md)

## Estudo musical anterior: A02-1 CLEAN WORSHIP

Ordem de exibição dos slots preenchidos na tabela do preset: Pristine Boost → Micro Boost → Brown Super → User IR 1 → Volume → Pulser → Modern Stereolizer → Dual Delay → Cloud. As conexões de áudio requerem a leitura do roteamento da seção 6.

| Efeito | Identificação reportada | Valores da cena 1 (interpretação preliminar) |
|---|---|---|
| Brown Super | 0x0700007F | Volume 26; Presence 50; Output 60; Bass 42; Treble 62 |
| Modern Stereolizer | 0x0400002C | Width 100, Depth 50, Low Cut 50, High Cut 50, Output 50. Flag 1 na primeira cena e 0 nas outras quatro. |
| Dual Delay | 0x0B000022 | Mix 48, FB L→L 46, L→R 10, R→R 43, R→L 10, Level 50, Time R 376, Low Cut 400, High Cut 10000, L Sync 1, R Sync 0, Trail 1. Time L bruto 8. |
| Cloud | 0x0C000015 | Mix 39; Pre Delay 100; Decay 95; Low Damp 0; Hi Damp 0; Mod 100; Trail ON |

O catálogo liga `L Sync` (ID 10) ao `Time L` (ID 1). A descrição oficial confirma que Time passa a selecionar uma divisão rítmica quando Sync está ligado. No CLEAN WORSHIP, o valor bruto 8 tem evidência forte de colcheia pontuada pelo mesmo codificador usado no Infidelay. `Decay` do Cloud tem faixa de exibição 0–100. O modelo está em nove presets, Modern Stereolizer em 24 e Dual Delay em cinco. Essas contagens são de presença do modelo. [Divisão rítmica](09-Fechamento-offline.md#divisão-rítmica-e-resolução-de-ir)

## Hipóteses pendentes

Em aberto: significado dos marcadores de versão, grafo de roteamento, atribuições completas de footswitch e EXP, MIDI no PRST, escalas de volume e parâmetro, seleção e herança de cenas, limites por DSP e critérios de importação. O plano especifica mudanças isoladas para obter as evidências faltantes. [Plano de validação](05-Plano-de-validacao.md) · [Matriz de rastreabilidade](07-Matriz-de-rastreabilidade.md)
