# 11 · Especificação da exportação PRST e das dependências de IR

**Alvo validado na pesquisa** — Hotone Ampero II Stage V1.7.0. **Ferramenta** — CLI C# com SDK .NET 10 LTS. [Código da CLI](../tools/AmperoPreset/Ampero.Prst.csproj) · [Comandos](../README.md#ferramenta-cnet)

## Contrato atual da CLI

| Comando | Entrada | Resultado |
|---|---|---|
| `inspect` | PRST de 7.605 ou 7.701 bytes após decomprimir | JSON com hash da imagem, seções, slots, modelos, cenas, flags, tempos e valores brutos |
| `compare` | Dois PRST | Intervalos diferentes por seção, com offsets e bytes hexadecimais |
| `verify` | ZIP de presets e JSON de referência | Compara hashes da imagem, nomes, ordem, modelos, parâmetros, flags, tempos e nomes de cena |
| `export` | PRST-base, JSON de ajustes e caminho novo | PRST com os Float32 LE indicados, preservando os demais bytes da imagem |

A exportação usa índices de cena 0–4, slot físico 0–11 e parâmetro 0–24. Cada ajuste exige `scene`, `slot`, `parameter`, `model_code` e `value`. O código de modelo deve coincidir com o slot ocupado. O valor é bruto e finito. O offset é `252 + cena × 1200 + slot × 100 + parâmetro × 4`. A CLI rejeita ajustes duplicados e saída existente. Antes de salvar, descomprime o envelope recriado e compara a imagem inteira com a versão editada. [Formato binário](03-Formato-PRST.md)

O catálogo de estilos oferece referências musicais. A tradução de botões, unidades e enums para valores brutos depende do modelo e do catálogo Hotone. A seleção do IR, a atribuição de slots e a conversão de receitas para JSON ainda são etapas manuais. A verificação completa do acervo, as métricas de WAV e o cruzamento USB continuam nos scripts históricos. [Receitas](../estilos-de-musica/README.md) · [Catálogo do editor](08-Editor-Oficial.md)

## Biblioteca local de IRs

| Origem | Caixa ou identificação | WAVs | Pasta relativa ao projeto |
|---|---|---:|---|
| Pasta do proprietário | Vox, Matchless, Fender, Marshall, Two-Rock e WhiteyCoffeeBox | 6 | `irs/locais/kit-comercial/` |
| TONE3000 45022 | Marshall 1960TV Greenback 4×12 SM57 | 120 | `irs/locais/tone3000/Marshall/1960TV-Greenback-4x12/45022/` |
| TONE3000 98463 | Vox AC30 Alnico Blue 2×12 | 6 | `irs/locais/tone3000/Vox/AC30-Alnico-Blue-2x12/98463/` |
| TONE3000 97667 | Fender Twin Reverb Jensen C12N 2×12 | 3 | `irs/locais/tone3000/Fender/Twin-Reverb-2x12/97667/` |
| TONE3000 26222 | Mesa Boogie Standard Oversized V30 4×12 | 2 | `irs/locais/tone3000/Mesa-Boogie/Standard-Oversized-V30-4x12/26222/` |

Os seis WAVs coincidem por SHA-256 com os arquivos da pasta `D:\presetesAmpero\IMPULSE+RESPONSE`. Os 131 WAVs do TONE3000 foram conferidos com os respectivos ZIPs. O Git guarda o catálogo e as referências de origem. Os WAVs ficam na cópia de trabalho local. [Catálogo e licenças](../irs/README.md)

## Especificação da dependência de cada preset

Para cada bloco User IR utilizado, o manifesto do preset deve registrar o slot físico do bloco, o número visível **User IR**, marca/modelo, nome exato do WAV, SHA-256 e procedência. Registre o caminho L/R quando a topologia estiver confirmada. O mesmo WAV pode atender mais de um bloco, e cada bloco mantém sua própria referência. Este é o contrato da documentação. A CLI atual não ingere esse manifesto.

O número de User IR `n` corresponde ao código de modelo `0x0A100000 + (n - 1)`. O PRST referencia o slot. A biblioteca local e o WAV não fazem parte desse envelope. Primeiro importe o WAV no número User IR indicado e depois importe o PRST. Em estéreo, confira os dois blocos. Caso o número já esteja ocupado, preserve o IR instalado e use uma variante do preset montada para outro número. A CLI atual edita parâmetros de modelos existentes. Ela não troca o modelo do bloco. [Especificação dos IRs](04-IR.md)

## Evidência e aceite

- **Confirmado offline** — o verificador .NET reproduziu os hashes e parâmetros de 30 presets de referência. Um teste de escrita alterou somente o Float32 escolhido. A reexportação `WORSHIP SOLO V2 NET.prst` preservou os 7.605 bytes descomprimidos e o SHA-256 `8a60eea78ff1f61453f7ad944148c8902efc6309ef7beb5cf4644691d7c022ab`. O tamanho comprimido mudou.
- **Confirmado pelo proprietário** — o kit original e o primeiro `WORSHIP SOLO` funcionaram na Stage V1.7.0.
- **Pendente** — releitura independente do arquivo gerado pela CLI .NET, importação desse arquivo no editor e na pedaleira, e teste dos IRs TONE3000 na Stage. Comparar as cenas AMBIENT e SECO em volume equivalente e conferir ambos os canais. [Plano de validação](05-Plano-de-validacao.md)
