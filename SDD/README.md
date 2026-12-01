# Engenharia reversa da Hotone Ampero II Stage

Esta é a documentação de trabalho do projeto. A versão 0.4.2 reúne a análise offline dos 30 presets do kit, três backups locais, dois presets públicos da Hotone Japan, seis IRs, o protocolo USB e os catálogos do editor 1.5.1. O proprietário confirmou que os originais do kit foram importados e funcionam na Stage V1.7.0. [Validação do kit](09-Fechamento-offline.md#aceitação-pelo-editor-e-confirmação-no-equipamento)

## Documentação

A especificação operacional atual reúne a CLI .NET, o fluxo de exportação e as dependências de IR. [11 · Exportação PRST e dependências de IR](11-Exportacao-PRST-e-Dependencias-IR.md)

| Arquivo | Conteúdo |
|---|---|
| [01 · SDD](01-SDD.md) | Escopo, requisitos, fontes e arquitetura proposta |
| [02 · Repositório e USB](02-Repositorio-e-USB.md) | Código de referência, catálogo, capturas e comparação com PRST |
| [12 · Especificação USB-MIDI](12-Especificacao-USB-MIDI.md) | Frames SysEx, remontagem, offsets, comandos, recursos e hashes dos 13 dumps |
| [03 · Formato PRST](03-Formato-PRST.md) | Dez seções, offsets, tipos, parâmetros e cenas |
| [04 · IRs](04-IR.md) | Arquivos WAV, dependências por preset e o User IR 7 |
| [05 · Plano de validação](05-Plano-de-validacao.md) | Campos pendentes e amostras diferenciais |
| [06 · Histórico](06-Historico.md) | Decisões do chat web e descobertas do Codex |
| [07 · Rastreabilidade](07-Matriz-de-rastreabilidade.md) | Evidência e grau de confiança por campo |
| [08 · Editor oficial](08-Editor-Oficial.md) | Arquivos legíveis da instalação, versões de catálogo e metadados de efeitos |
| [09 · Análise offline](09-Fechamento-offline.md) | Duas variantes de PRST, leitor validado em 35 arquivos e evidência para cenas, EXP, mixer e Sync |

## Evidências e ferramentas

- [CLI C# para inspeção, comparação, verificação e exportação PRST](../README.md#ferramenta-cnet).


- O inventário liga os 30 presets às suas tabelas de cenas, slots e valores. A distribuição de cada offset e os 30 dumps completos também estão em Markdown. [Inventário](evidencias/Inventario.md) · [Mapa byte a byte](evidencias/Mapa-byte-a-byte.md) · [Dumps](evidencias/hex/)
- Os originais, os dados estruturados e os verificadores continuam na pasta do projeto. O README de referência tem os comandos de reprodução. [Corpus](../corpus/originais/) · [Mapa PRST/USB](../evidencias/mapeamento_codex.json) · [Dados do editor](../evidencias/editor_local_1_5_1.json) · [Verificadores e instruções](../README.md)
- O inspetor lê um PRST ou compara dois por seção. O plano detalha as amostras necessárias para validar os campos restantes no editor e no equipamento. [Inspetor](../tools/inspect_prst.py) · [Regras do projeto](../AGENTS.md) · [Plano de validação](05-Plano-de-validacao.md)

## Biblioteca de timbres

[Catálogo de estilos e receitas para pedais físicos](../estilos-de-musica/README.md)

[Receitas de worship, chorus, rock e samba/bossa](10-Receitas-de-timbre.md)
