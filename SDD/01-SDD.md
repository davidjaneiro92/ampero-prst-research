# SDD — Software Design Description / especificação de engenharia reversa

**Sistema:** Ampero Preset Studio (nome de trabalho, não produto existente)  
**Dispositivo:** Hotone Ampero II Stage  
**Firmware alvo:** V1.7.0, confirmado na tela Firmware Settings do equipamento do proprietário.  
**Versão do documento:** 0.4.2 — 01/12/2026<br>
**Status:** análise offline concluída nas amostras disponíveis. Funcionamento do kit original na Stage V1.7.0 confirmado pelo proprietário.

## 1. Propósito e escopo

O proprietário deseja desenvolver a capacidade de criar timbres próprios diretamente importáveis, com controle exato das configurações, sem depender de vendedores de presets. A prioridade musical é melhorar ambiência e modulações para worship sem trocar a Ampero. Os presets comerciais formam o corpus privado de estudo. Para o primeiro teste, o proprietário autorizou a criação de um arquivo de solo worship com ambiência estéreo e drive sem modulação. [Primeiro teste](06-Historico.md#primeiro-teste-worship-solo)

A CLI atual analisa, compara, verifica e reexporta presets a partir de uma base com ajustes em parâmetros brutos. [Especificação operacional](11-Exportacao-PRST-e-Dependencias-IR.md) O formato de transporte USB é uma fonte de evidência, não requisito de escrita direta. Capturas NAM e IRs constituem recursos externos referenciados, não plugins VST de reverb. Não prometer replicação perfeita de um timbre a partir de áudio; vários equipamentos e configurações produzem resultados semelhantes.

## 2. Fontes e metodologia

- S1: PRESETS.zip, 30 arquivos .prst, material adquirido e fornecido pelo usuário.
- S2: IMPULSE+RESPONSE.zip, seis WAV; entradas de metadados macOS não são amostras.
- S3: IMPULSE+RESPONSE+AMPERO+STAGE.pdf, duas páginas, instruções do vendedor.
- S4: repositório MIT com o catálogo e as amostras USB da Stage em firmware V1.7.0, clonado no commit `9c868b04d90e4d5a33b3bd2cf7683dc2fedc18f3`. [Árvore do commit](https://github.com/jpfaria/hotone-ampero-2/tree/9c868b04d90e4d5a33b3bd2cf7683dc2fedc18f3)
- S5: evidencias/ampero_research_readonly.json — resultados de análise anteriores, revalidados offline nesta entrega para os campos explicitamente lidos pelo verificador.
- S6: histórico da conversa, incluindo hipóteses, preferências e decisões. [Histórico](06-Historico.md)
- S7: quatro catálogos JSON do editor oficial 1.5.1 instalado no Windows. O asset `v1.0.9` reproduz o catálogo normalizado do upstream. [Editor oficial](08-Editor-Oficial.md)
- S8: dois presets de Koichi Korenaga publicados pela Hotone Japan. Revelam a variante PRST de 7.701 bytes e trazem cenas e alvos EXP que variam em relação ao kit. [Publicação](https://www.hotone.jp/blog/1175) · [Análise offline](09-Fechamento-offline.md)
- S9: captura do firmware e três backups locais de 7.701 bytes. Dois têm as mesmas configurações dos respectivos originais do kit, com um marcador atualizado e a seção 7 ampliada. [Comparação dos backups](09-Fechamento-offline.md#backups-da-pedaleira-do-proprietário)
- S10: relato do proprietário de importação e funcionamento dos presets originais e IRs do kit na Stage V1.7.0. [Registro do teste do kit](09-Fechamento-offline.md#aceitação-pelo-editor-e-confirmação-no-equipamento)

A análise recalcula os hashes, campos e distribuições dos 30 presets, confere os 30 dumps e tabelas Markdown e reproduz as métricas dos seis WAV. O cruzamento com o catálogo e os 13 dumps USB confirma os dez cabeçalhos de seção e a tabela de categorias por slot. A matriz indica os campos que ainda dependem de mudança isolada no editor. [Verificação](../Ampero_II_Stage_SDD/evidencias/verification_codex.log) · [Matriz de rastreabilidade](07-Matriz-de-rastreabilidade.md)

## 3. Requisitos

| ID | Requisito | Estado |
|---|---|---|
| R01 | Preservar corpus original e hashes | Confirmado offline |
| R02 | Decodificar 30 PRST, Base64, JSON de bytes e LZO1X | Confirmado offline |
| R03 | Ler nome, modelos, ordem, 5 cenas, 25 valores por slot e flags | Confirmado offline quanto à representação |
| R04 | Ler tempos, nomes de cena e campos auxiliares | Valores recuperados; semântica parcial |
| R05 | Resolver códigos com catálogo derivado e versão | 63 de 63 códigos do corpus nas quatro versões consultadas. O asset `v1.0.9` confirma as 609 entradas do upstream. |
| R06 | Mapear limites, defaults, enum, sync, unidades, parâmetros por código | IDs e metadados conciliados. Descrições oficiais confirmam canais de blocos, modos de Sync e as opções de resolução de IR. Conversões de exibição e enums completos permanecem em aberto. |
| R07 | Mapear todos os tipos de roteamento e divisão/mesclagem de sinal | Posições candidatas de split/mixer e sete Float32 compatíveis com a ordem dos controles do Mixer Node. |
| R08 | Mapear FS, EXP, MIDI e seleção de cena | Nove códigos FS reconhecidos nas amostras PRST, alvos EXP e máscaras de cena com evidência diferencial, seis triplas MIDI confirmadas no USB. |
| R09 | Investigar integridade, header, trailer, versão e campos reservados | Dez seções e extensão do leiaute longo confirmadas. Seis cálculos de integridade sobre a imagem inteira testados. Regras completas do editor em aberto. |
| R10 | Analisar IRs e referências a slots e preservar dependências | Seis WAV revalidados. Três presets usam o slot 7 nas cinco cenas. Arquivo do slot 7 pendente. |
| R11 | Gerar documentação e permitir repetição offline | Esta entrega |
| R12 | Escrever arquivos importáveis com preservação de campos desconhecidos | Primeiro teste histórico reaberto offline. A CLI .NET também reexportou a V2 com hash descomprimido idêntico. O aceite físico desse exportador está pendente. |
| R13 | Validar os arquivos no editor e no equipamento | Originais do kit confirmados pelo proprietário. Importação do WORSHIP SOLO na Stage V1.7.0 confirmada pelo proprietário. Avaliação do timbre em andamento. |
| R14 | Equalizar volumes e testar timbres A/B estéreo, sem shimmer | Futuro |
| R15 | Não utilizar hardware ou gerar timbres sem autorização | Obrigatório |

## 4. Modelo conceitual (proposta futura)

```mermaid
flowchart LR
 A[PRST original] --> B[Decoder Base64 e JSON]
 B --> C[LZO decoder]
 C --> D[RawPreset imutável]
 D --> E[Parser por versão]
 F[Catálogo de efeitos] --> E
 E --> G[Preset / Cenas / Slots / Parâmetros]
 G --> H[Relatório e validador offline]
 I[WAV / NAM / CLONE] --> J[Inventário de dependências]
 J --> H
 H -. autorização e validação futura .-> K[Editor e writer]
```

`RawPreset` guarda a imagem completa, hash, metadados de origem e versão quando conhecida. `Preset` distingue `PhysicalSlotIndex` e `ChainPosition`. `EffectModel` contém categoria, código bruto e versão do catálogo. `ParameterDefinition` contém ID e metadados de exibição. `ParameterValue` mantém o valor bruto e a interpretação disponível. `Scene` guarda valores e estados específicos. `RoutingGraph` depende dos campos de topologia validados. `ResourceReference` guarda o slot do recurso, o hash e o formato quando disponíveis.

## 5. Arquitetura C#/.NET

A implementação atual é a CLI `tools/AmperoPreset`. `Program.cs` recebe os comandos, `Preset.cs` interpreta e edita a imagem e `Lzo1x.cs` implementa a compressão. A estrutura abaixo descreve uma proposta de evolução.

```
Ampero.PresetStudio.sln
  src/Ampero.Domain/              entidades, value objects, enums conhecidos
  src/Ampero.Application/         casos de uso AnalyzePreset, VerifyCorpus, CompareExports
  src/Ampero.Infrastructure/      LZO, JSON, Base64, Binários, WAV, catálogo
  src/Ampero.Cli/                 inspeção offline e relatórios
  tests/Ampero.UnitTests/         offsets, endianness, limites, parsing
  tests/Ampero.IntegrationTests/  corpus privado, hashes, comparação de fixtures
  docs/                           SDD, ADRs, mapa de campos, protocolos
```

Princípios: SRP (separar transporte, compressão, interpretação e validação), OCP (parsers por versão), ISP (interfaces pequenas), DIP (injeção de decoder/catalog). Strategy para parser e codecs, Factory para selecionar versão validada, Repository para catálogo, Specification para constraints. Generics para resultados tipados, LINQ para agrupamento e consultas, expressões lambda para filtros; delegates para operações de inspeção sem acoplar o transporte. A divisão em projetos e os padrões acima fazem parte da proposta de evolução. O verificador Python serve de referência para as verificações históricas.

Exemplo conceitual somente leitura:

```csharp
public interface IPresetDecoder { byte[] Decode(ReadOnlySpan<byte> encoded); }
public interface IEffectCatalog { bool TryGet(uint code, out EffectDefinition definition); }
public interface IPresetReader<T> { T Read(ReadOnlyMemory<byte> raw); }
// offset baseado em evidência offline; não representa uma API de escrita.
static int ParameterOffset(int scene, int slot, int parameter) {
    if ((uint)scene >= 5 || (uint)slot >= 12 || (uint)parameter >= 25)
        throw new ArgumentOutOfRangeException();
    return 252 + 1200 * scene + 100 * slot + 4 * parameter;
}
```

## 6. Decisões de arquitetura

- ADR-001: leitura primeiro; nenhuma escrita ou envio USB nesta fase.
- ADR-002: preservar bytes desconhecidos e separar campos conhecidos de hipóteses.
- ADR-003: formatos USB/PRST são modelos separados; mapeamento explícito.
- ADR-004: catálogo versionado e códigos completos, não apenas sufixos hexadecimais.
- ADR-005: corpus privado; não distribuir materiais comerciais e não confundir licença MIT do upstream com a licença do kit.
- ADR-006: teste offline reproduzível antes de validação física.
- ADR-007: tratamento de IR separado da simulação de amplificador. Se captura já inclui caixa, evitar duplicação de cabinet no futuro; não presumir conteúdo da captura pelo nome.

## 7. Riscos e não requisitos

Firmware desconhecido do usuário, modelos com IDs dependentes da versão, parâmetros fora de faixa, interpretação incorreta de enums, topologia inválida, orçamento DSP, integridade de arquivos, dependências de slots, clipping, perda de dados, possíveis travamentos USB. Não se sabe se cabeçalho/trailer possuem validações adicionais. Não executar comandos experimentais MIDI ou SysEx. A ferramenta não precisa implementar captura real de hardware nem algoritmos novos de reverb; esses recursos não foram demonstrados pelo corpus.

## 8. Critérios de qualidade

Repetibilidade (hash e teste), rastreabilidade (offset, fixture, commit e origem), documentação completa, segurança de operação, versionamento e compatibilidade comprovada, separação de hipótese e fato, preservação de dados desconhecidos. A análise offline pode ser concluída por etapa; a engenharia reversa total exige evidências ainda ausentes, inclusive exportações controladas e validação no editor. Consulte o plano de validação para critérios específicos.
