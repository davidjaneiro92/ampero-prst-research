# Ampero II Stage — transferência de pesquisa para Codex

**Data:** 30/11/2026 · **Versão:** 0.2.0 · **Estado:** engenharia reversa offline em andamento.

Este pacote privado é a transferência técnica do projeto Timbre guitarra. O objetivo é dominar o formato de presets da Hotone e a biblioteca de efeitos antes de criar qualquer timbre. A pesquisa não é um editor pronto, nem um conjunto de presets novos.

## Comece aqui

1. Leia as regras do projeto e a especificação atual. [AGENTS.md](AGENTS.md) · [SDD](docs/01-SDD.md)
2. Consulte o layout, o cruzamento com o catálogo e as evidências por campo. [Formato PRST](docs/03-Formato-PRST.md) · [Rastreabilidade](docs/07-Matriz-de-rastreabilidade.md)
3. O repositório MIT já está em `vendor/hotone-ampero-2`. Para reproduzir em outra cópia, faça o checkout do mesmo commit.

```powershell
git clone https://github.com/jpfaria/hotone-ampero-2.git vendor/hotone-ampero-2
git -C vendor/hotone-ampero-2 checkout --detach 9c868b04d90e4d5a33b3bd2cf7683dc2fedc18f3
```

4. A partir desta pasta, rode os verificadores em um ambiente Python com `lzokay`, `numpy` e `soundfile`. O verificador de presets também aceita `liblzo2` via `LZO_LIBRARY`. O mapa usa o decodificador de capturas do repositório local e imprime JSON. [Ambiente e resultados](evidencias/verification_codex.log)

```powershell
python -X utf8 tools/verify_readonly.py
python -X utf8 tools/verify_ir_readonly.py
python -X utf8 tools/map_readonly.py
```

## Conteúdo

| Caminho | Função |
|---|---|
| AGENTS.md | Regras persistentes para o Codex |
| PROMPT_CODEX.md | Prompt de retomada |
| docs/01-SDD.md | Arquitetura, requisitos, decisões, riscos e critérios |
| docs/02-Repositorio-e-USB.md | Referências do upstream e diferenças USB/PRST |
| docs/03-Formato-PRST.md | Especificação binária e interpretação |
| docs/04-IR.md | Seis WAV e associações do vendedor |
| docs/05-Plano-de-validacao.md | Backlog, experimentos e critérios de encerramento |
| docs/06-Historico.md | Registro detalhado dos requisitos e descobertas da conversa, não transcrição literal integral |
| docs/07-Matriz-de-rastreabilidade.md | Campos, offsets, fontes, amostras e nível de confiança |
| evidencias/ampero_research_readonly.json | Dados originais da análise, 45.000 valores, 7.605 distribuições de bytes, hashes |
| evidencias/Inventario.md | Índice dos 30 presets, modelos e links locais |
| evidencias/Mapa-byte-a-byte.md | Uma linha por offset, distribuição de valores nos 30 arquivos |
| evidencias/presets/ | Um Markdown por preset, todas as 5 cenas × 12 slots × 25 valores, inclusive zeros |
| evidencias/hex/ | Hex dump completo de cada preset descompactado, não importável |
| evidencias/verification.log | Resultado da execução offline nesta sessão |
| tools/verify_readonly.py | Verificador independente, somente leitura |
| tools/verify_ir_readonly.py | Revalidação de métricas dos seis WAV (numpy e soundfile) |
| evidencias/verification_ir.log | Log de revalidação de áudio |
| tools/map_readonly.py | Verificação de seções e cruzamento com catálogo e dumps USB |
| evidencias/mapeamento_codex.json | Dez seções em cada formato, hashes dos dumps e metadados dos 63 modelos do corpus |
| evidencias/verification_codex.log | Resultados desta rodada no Windows |
| corpus/originais/ | Os três arquivos enviados pelo proprietário, preservados com SHA-256 |

Os ZIPs, o PDF e os dados originais de análise foram preservados. O ZIP de transferência continua sendo a referência da versão 0.1.0. O manifesto desta pasta cobre os arquivos de trabalho da versão 0.2.0 e o catálogo está vinculado ao commit do repositório externo. Mantenha o corpus comercial e seus derivados privados.

## Biblioteca de timbres

[Catálogo de estilos e receitas para pedais físicos](estilos-de-musica/README.md)

[Receitas de worship, chorus, rock e samba/bossa](SDD/10-Receitas-de-timbre.md)
