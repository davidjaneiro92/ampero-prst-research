# Editor oficial Ampero II no Windows

O executável `Ampero II.exe` em `C:\Program Files\Hotone\Ampero II` informa `ProductVersion` e `FileVersion` iguais a **1.5.1**. Os catálogos legíveis ficam em `data/flutter_assets/assets/data/`. A inspeção usou os metadados do executável, o manifesto de assets e quatro arquivos JSON. A captura de Firmware Settings da pedaleira do proprietário confirma **V1.7.0** no equipamento. [Registro da captura](../Ampero_II_Stage_SDD/evidencias/variantes_prst_offline.json)

## Catálogos instalados

| Asset | Categorias | Modelos (categoria + código) | Códigos distintos | Widgets | Modelos do kit encontrados |
|---|---:|---:|---:|---:|---:|
| `v1.0.6_alg_data.json` | 17 | 551 | 545 | 2.938 | 63/63 |
| `v1.0.7_alg_data.json` | 17 | 571 | 565 | 3.038 | 63/63 |
| `v1.0.8_alg_data.json` | 17 | 579 | 573 | 3.064 | 63/63 |
| `v1.0.9_alg_data.json` | 18 | 609 | 603 | 3.214 | 63/63 |

**CONFIRMADO OFFLINE.** O resultado de `ampero2.catalog_build.build` sobre o asset `v1.0.9` é igual ao `catalog.json` do commit fixado, após interpretar ambos como JSON. A comparação cobre todas as categorias, modelos e widgets da versão normalizada. O fabricante identifica a planilha de origem como `Ampero II Series_FX List_V20_260613.xlsx`. [Conversor do upstream](../Ampero_II_Stage_SDD/vendor/hotone-ampero-2/ampero2/catalog_build.py) · [Hashes e comparação](../Ampero_II_Stage_SDD/evidencias/editor_local_1_5_1.json)

Para os 63 modelos do kit, os IDs e os metadados de widgets são numericamente equivalentes nas quatro versões comparadas. As seis diferenças textuais são o `DefaultValue` de Volume (ID 1) nos User IR 1, 2, 4, 5 e 7, de `"50.0"` para `"50"`, e o `Step` do Time R do Dual Delay (ID 4), de `"1.0"` para `"1"`.

## Canais dos efeitos

O asset completo mantém `descriptionEN` e `descriptionCN`. As descrições oficiais explicitam a entrada e a saída destes modelos do corpus.

| Modelo | Código | `Signal` | Caminho descrito |
|---|---|---:|---|
| Aozora Chorus | `0x04000000` | 1 | Entrada mono pelo canal esquerdo, saída estéreo |
| Pulser | `0x04000015` | 1 | Entrada mono pelo canal esquerdo, saída estéreo |
| Modern Stereolizer | `0x0400002C` | 2 | Entrada e saída estéreo |
| Dual Delay | `0x0B000022` | 2 | Entrada e saída estéreo, com ajustes independentes por lado |
| Cloud | `0x0C000015` | 2 | Entrada e saída estéreo |

Esses dados descrevem o comportamento do bloco. As conexões entre os blocos, os splits e as saídas do preset dependem dos campos de roteamento. [Formato PRST](03-Formato-PRST.md)

## Sincronização e IR

- No Dual Delay, a descrição oficial define o controle Time como tempo de atraso ou divisão rítmica conforme o Sync de cada lado. L Sync (ID 10) aponta para Time L (ID 1), e R Sync (ID 11) aponta para Time R (ID 4). Os quatro valores de `SyncDefault` do Infidelay 1 e 2, 4, 5, 7 e 8, foram cruzados com o manual. O valor 8 do CLEAN WORSHIP tem evidência forte de colcheia pontuada pelo codificador compartilhado. [Divisão rítmica](09-Fechamento-offline.md#divisão-rítmica-e-resolução-de-ir)
- Nos User IR, o widget `Resolution` tem ID 7, tipo 2, limites de exibição 0–1, padrão 0 e codificador `ValToStr_081`. A descrição oficial lista **Normal (1.024 pontos)** e **High (2.048 pontos)**. O corpus tem 170 ocorrências desse campo, todas com valor 0. Um par de exportações com a resolução visível permitiria vincular cada valor salvo à opção correspondente. [Análise dos IRs](04-IR.md)
- O campo `runtime` aparece em 40 modelos nessa versão. Ele tem valor `43` em Comprosso, `48` em Comparoma 4 e está vazio em 38 outros. A unidade e a relação com o orçamento de DSP permanecem em aberto.

## Continuidade

Os JSONs entregam o catálogo e as descrições de interface. Os próximos campos a comprovar continuam sendo o grafo de roteamento, atribuições e curvas de EXP, figuras de Sync e regras de importação. A inspeção foi limitada aos arquivos legíveis da instalação. [Amostras diferenciais planejadas](05-Plano-de-validacao.md#amostras-diferenciais-para-as-hipóteses-em-aberto)
