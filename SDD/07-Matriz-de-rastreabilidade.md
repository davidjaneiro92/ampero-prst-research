# Matriz de rastreabilidade da Ampero II Stage

**Rodada:** 30/11/2026, SDD 0.4.1. Offsets decimais, base zero, relativos à imagem descompactada. Parâmetros multibyte em little-endian. Os offsets PRST usam o leiaute do kit, com deslocamento de 96 bytes a partir da seção 8 no PRST longo. [Comparação dos leiautes](09-Fechamento-offline.md#amostras-e-validação)

## Fontes

| Referência | Amostra |
|---|---|
| PRST | Os 30 arquivos de `PRESETS.zip`. Hashes da imagem, flags e valores no JSON da pesquisa. |
| USB | Upstream em `9c868b04d90e4d5a33b3bd2cf7683dc2fedc18f3`, Stage V1.7.0, 13 ocorrências de imagem e oito hashes distintos. |
| U138 | `tests/fixtures/patch138.hex` e `docs/captures/ampero-sysex-capture-2026-09-07.txt:4–6`. PIT-TETO. |
| U286 | `tests/fixtures/patch_input_source_input.bin` e `patch_input_source_usb34.bin`. Par A58-2. |
| U280 | `tests/fixtures/patch_a57_1_midi_cc56.bin`. A57-1 com canal 1, CC56, valor 127. |
| U96 | `docs/captures/ampero-sysex-capture2-2026-09-07.txt:42–44`. Pick Strumming. |
| IR | Seis WAV em `IMPULSE+RESPONSE.zip` e duas páginas do PDF do kit. |
| Editor oficial | Ampero II 1.5.1 para Windows, asset `v1.0.9_alg_data.json`. As descrições de parâmetros complementam a comparação feita com USB e PRST. [Editor](08-Editor-Oficial.md) |
| KK Live / Rec | Dois PRST de Koichi Korenaga publicados pela Hotone Japan. 7.701 bytes, cinco cenas nomeadas e alvos EXP preenchidos. [Publicação](https://www.hotone.jp/blog/1175) · [Hashes](../Ampero_II_Stage_SDD/evidencias/variantes_prst_offline.json) |
| Backups locais | Três exports de 7.701 bytes. Os pares com o kit preservam os corpos, com o marcador 2 → 3 e uma extensão de 96 bytes. A captura do equipamento confirma V1.7.0. [Comparação](09-Fechamento-offline.md#backups-da-pedaleira-do-proprietário) |

Os hashes por origem e as linhas do catálogo estão no mapa gerado. [Mapa JSON](../Ampero_II_Stage_SDD/evidencias/mapeamento_codex.json) · [JSON de análise original](../Ampero_II_Stage_SDD/evidencias/ampero_research_readonly.json) · [Upstream fixado](https://github.com/jpfaria/hotone-ampero-2/tree/9c868b04d90e4d5a33b3bd2cf7683dc2fedc18f3)

## Estrutura de arquivo e campos

| Campo | PRST | USB | Tipo e tamanho | Evidência e confiança |
|---|---:|---:|---|---|
| Envelope | arquivo inteiro | payload a partir de 8 | Base64 → JSON UInt8 → LZO1X no PRST. Fluxo LZO1X após cabeçalho USB. | CONFIRMADO OFFLINE. `verify_readonly.py:decode`, `patch.py:107`, U138 e 30 PRST. |
| Índice USB | sem prefixo | 0 | UInt32, 4 B | DOCUMENTADO UPSTREAM e reproduzido em `patch.py:118`. U138 = 138. O PRST começa pela tag 0. |
| Cabeçalhos de seção | 0, 18, 127, 141, 164, 244, 6691, 7239, 7417, 7516 | 4, 22, 131, 145, 168, 248, 6695, 7243, 7517, 7616 | UInt32 tag + UInt32 comprimento, 8 B por cabeçalho | CONFIRMADO OFFLINE com 30 PRST e 13 USB. `map_readonly.py:inspect_sections` percorre os campos até o fim. |
| Marcadores iniciais | 8 e 26 | 12 e 30 | 10 B da seção 0. Primeiro UInt32 da seção 1. | CONFIRMADO OFFLINE quanto aos bytes. A seção 0 é constante no corpus. O primeiro inteiro da seção 1 é 2 no corpus e tem valores 2 e 3 no USB. Semântica em aberto. |
| Nome | 30 | 34 | ASCII até NUL em campo de 17 B | CONFIRMADO OFFLINE. `patch.py:114–119` e todos os PRST. Preservar os bytes após NUL. |
| Footswitches | 149 | 153 | 7 × UInt8, início da seção 3 | CONFIRMADO OFFLINE quanto à leitura. `protocol.py:275–279` fornece nomes para 6 dos 10 códigos observados. U96 e os 30 PRST sustentam a correspondência. |
| Ordem de exibição | 172 | 176 | 12 × UInt8 | CONFIRMADO OFFLINE para as 30 permutações e DOCUMENTADO UPSTREAM em `docs/protocol.md:54`. `order[posição]` é o slot físico. |
| Categoria | `184 + slot` | `188 + slot` | UInt8 por slot, 12 B | CONFIRMADO OFFLINE. 275 pares de categoria e modelo conciliados e 85 sentinelas `FF`. O amp `0x07000083` nos quatro A01 usa a categoria 4. `catalog.json:8867`. |
| Código de modelo | `196 + 4×slot` | `200 + 4×slot` | UInt32 por slot, 48 B | CONFIRMADO OFFLINE. `patch.py:122–127`. Sentinela `FFFFFFFF` alinhada a categoria `FF`. |
| Valores de parâmetros | `252 + 1200×cena + 100×slot + 4×ID` | fórmula a partir de 256 | Float32, 6.000 B por imagem | CONFIRMADO OFFLINE para os 45.000 valores dos 30 PRST. `patch.py:74`. A interpretação via widget usa o par categoria/código. |
| Flags de bloco | `6252 + 12×cena + slot` | fórmula a partir de 6256 | 60 × UInt8, valores 0 e 1 | CONFIRMADO OFFLINE. `patch.py:130` e `test_patch.py:42`. Um slot vazio pode ter flag 1. |
| Volume candidato | 6312 | 6316 | 5 × UInt16, 10 B | CONFIRMADO OFFLINE quanto à representação. Valores PRST 28–97. `protocol.py:282` documenta o controle USB. A interpretação desses dez bytes como volume por cena é HIPÓTESE. |
| BPM | 6322 | 6326 | 5 × UInt16, 10 B | CONFIRMADO OFFLINE quanto aos valores PRST 74–188. DOCUMENTADO UPSTREAM em `patch.py:129`. |
| Nomes de cena | 6651 | 6655 | 5 × ASCII em campos de 8 B | CONFIRMADO OFFLINE para Scene 1 a Scene 5 nos 30 PRST. `patch.py:128` e U138. |
| Máscaras de cena | 6337, `6339 + slot`, `6351 + 25×slot + ID` | 6341, `6343 + slot`, `6355 + 25×slot + ID` | UInt8 com um bit por cena | HIPÓTESE de alteração individual com bit ativo em zero. Os KK e U280 dão exemplos de bits e valores correspondentes. [Evidência](09-Fechamento-offline.md#cenas-e-herança-de-valores) |
| Fonte da cadeia A | 6699 | 6703 | UInt8 | CONFIRMADO OFFLINE no USB com U286. Apenas o byte 6703 muda de 0 (Input) para 2 (USB 3/4). `test_input_source.py:30`. A posição correspondente em PRST fica em 0, com semântica HIPÓTESE para um export modificado. |
| Roteamento candidato | seção 6, 6699–7238 | seção 6, 6703–7242 | 540 B, com campos UInt8 e candidatos Float32 | CONFIRMADO OFFLINE para os agrupamentos de quatro dual amp e 26 single amp. Topologia, splitter, mixer e escala do pan são HIPÓTESES. |
| Mixer Node candidato | 7199 | 7203 | 7 × Float32 LE | HIPÓTESE com os valores e a ordem do manual, reforçada pelos presets com pan de A/B em ±50. [Evidência](09-Fechamento-offline.md#roteamento) |
| EXP candidato | 7247–7416 | 7251–7516 | Seção 7, 170/266 B | CONFIRMADO OFFLINE para os comprimentos. Nas cinco amostras A01, bytes 7249 e 7261 contêm 6 e 0. Tabelas de alvo e significado dos floats são HIPÓTESES. `protocol.py:295` documenta o conteúdo da mensagem USB de alvo. |
| Extensão USB da seção 7 | — | 7421–7516 | 24 × Float32, 96 B | CONFIRMADO OFFLINE. Séries 12×0 e 12×600 em todas as imagens USB. |
| Seção 8 | 7425–7515 | 7525–7615 | 91 B | CONFIRMADO OFFLINE em comprimento e posição. Onze corpos distintos no corpus. Semântica em aberto. |
| Seção 9 e MIDI | 7524–7604, candidato específico em 7587 | 7624–7704, MIDI em 7687 | 27 × 3 B. Últimas seis triplas no USB. | CONFIRMADO OFFLINE. U280 tem `00 38 7F` em 7687. `patch.py:30` e `test_patch_midi.py:46` corroboram a leitura. Todos os PRST têm `FF 00 00` repetido. Semântica da posição 7587 é HIPÓTESE. |
| Recursos IR | código no modelo | índice de upload | UInt32 de modelo e índice por representação | CONFIRMADO OFFLINE para os códigos de User IR 1, 2, 4, 5 e 7 nos PRST. O vínculo com cada WAV depende do inventário externo. [Cruzamento do kit](04-IR.md) |
| Resolução de User IR | `252 + 1200×cena + 100×slot + 28` | mesma fórmula a partir de 256 | Float32, ID 7 do widget `Resolution` | CONFIRMADO OFFLINE para as 170 ocorrências em 0. O editor documenta as duas opções Normal e High. A associação numérica permanece em aberto. [Editor](08-Editor-Oficial.md#sincronização-e-ir) |

## Implementação e evidências operacionais

A [especificação do exportador .NET e dos IRs](11-Exportacao-PRST-e-Dependencias-IR.md) registra quais campos a CLI edita, sua verificação por hash e os testes pendentes no equipamento. Os níveis de evidência dos outros campos continuam nesta matriz.

## Regras para o leitor

- Para o corpus, validar Base64, lista de bytes, fluxo LZO1X, tamanho de 7.605 ou 7.701, limites de seção e permutação da ordem. O proprietário confirmou o uso do kit original na V1.7.0. As regras de aceitação de arquivos modificados permanecem em aberto. [Validação do kit](09-Fechamento-offline.md#aceitação-pelo-editor-e-confirmação-no-equipamento)
- Representar categoria, código, slot físico e posição de exibição com seus valores próprios. Manter todos os bytes e flags inclusive quando a posição está vazia.
- Descrever `Type`, `Codeing`, enum, unidade, sincronização e conversão de exibição no nível de cada widget. Para um valor desconhecido, mostrar o bruto e a origem. As 238 divergências de faixa de exibição são evidência de que o valor salvo requer contexto.
- Resolver dependências IR por slot e vínculo externo quando houver evidência. Para o User IR 7, o que se comprovou é a referência. Identidade e áudio do slot continuam pendentes.

As hipóteses ficam vinculadas aos pares de exportação listados no plano de validação. A validação desta rodada é offline. [Plano](05-Plano-de-validacao.md)
