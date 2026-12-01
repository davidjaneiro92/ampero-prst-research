# Biblioteca de IRs de caixa

A biblioteca reúne referências por marca e modelo de caixa. As sugestões de uso são pontos de partida para comparar com a guitarra e a base. Para um preset publicado, use o arquivo exato especificado no manifesto.

## Referências do TONE3000

- [Fender Twin Reverb 2×12](tone3000/Fender/Twin-Reverb-2x12/README.md)
- [Marshall 1960TV 4×12 · Celestion G12M25 Greenback](tone3000/Marshall/1960TV-Greenback-4x12/README.md)
- [Vox AC30 2×12 · Alnico Blue](tone3000/Vox/AC30-Alnico-Blue-2x12/README.md)
- [Mesa Boogie Standard Oversized 4×12 · Celestion V30](tone3000/Mesa-Boogie/Standard-Oversized-V30-4x12/README.md)

Os pacotes selecionados usam a licença T3K. O autor autoriza baixar e usar o IR, e a redistribuição do WAV exige permissão. O catálogo aponta para o botão de download na origem. A API exige conta autenticada. [IRs no TONE3000](https://www.tone3000.com/search?format=ir) · [Documentação da API](https://www.tone3000.com/api)

Na cópia local, os quatro pacotes somam 131 WAVs verificados contra os ZIPs originais, em `locais/tone3000/`. [Inventário de pastas e contrato do preset](../SDD/11-Exportacao-PRST-e-Dependencias-IR.md)

## Kit adquirido

Na cópia de trabalho do proprietário, a pasta `locais/kit-comercial/` agrupa os seis WAVs originais por marca ou identificação do kit. Os WAVs ficam protegidos pelo `.gitignore`. [Slots originais do kit](../SDD/04-IR.md#slots-segundo-o-vendedor)

## Dependência de um preset

1. Baixe o WAV indicado pelo nome exato na página do autor e confira o SHA-256 quando estiver publicado.
2. No editor Ampero, importe o WAV no número **User IR** especificado pelo preset. Use um slot livre para evitar trocar o IR de outros presets. Se usar outro slot, ajuste também a referência do bloco no preset.
3. Importe o `.prst` e confira se todos os blocos apontam para os slots corretos, inclusive os dois lados quando o preset usa dois IRs.

Ao documentar um preset, registre `marca/modelo`, `arquivo WAV`, `página do autor`, `SHA-256` e `User IR` de cada bloco. O número do slot depende do preset. [Mapeamento dos User IRs](../SDD/04-IR.md)
