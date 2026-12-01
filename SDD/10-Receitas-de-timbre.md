# Receitas de timbre para Ampero II Stage

Pontos de partida para a Stage V1.7.0, adaptados ao catálogo local. Os números são propostas de ajuste, com os demais controles nos padrões do modelo. Confira os valores separados das unidades de exibição antes de gravá-los no binário. [Catálogo do editor](08-Editor-Oficial.md)

## Worship · solo estéreo

**Prince of Drive → Voxy 30HW TB → User IR → Digital Delay S → Velvet Verb HQ.**

- Drive com Gain 55, Tone 44 e Volume 53. Amp com Volume 39, Tone Cut 48, Master 43, Bass 43 e Treble 51.
- AC30 no slot 1 se for o WAV instalado nesse slot. Low Cut 90 Hz e High Cut 6.800 Hz. Para duas cadeias, registre o IR de cada lado.
- Digital Delay S com Mix 18, Time 425 ms, Time R% 71, Feedback 24, Spread 100 e Sync desligado. Velvet Verb HQ com Mix 30, Decay 68, Early Ref 35, Late Ref 69, Low Pass 5.400 Hz, Hi Pass 180 Hz e Mod Depth 0.
- **AMBIENT** aciona delay e reverb. **SECO** mantém o drive com ambos em bypass. Se a música pedir colcheia pontuada, use 45.000 dividido pelo BPM em ms. A 100 BPM, são 450 ms. Deixe a última nota apagar para avaliar a cauda. [Subdivisões da Strymon](https://www.strymon.net/faq/what-is-the-delay-time-range-for-dig/) · [Histórico na Stage](06-Historico.md)

## Chorus · limpo estéreo

**Black Twin → caixa limpa conhecida → Aozora Chorus → Studio.** No Black Twin, Volume 20, Output 50, Bass 45, Middle 50 e Treble 52. No Aozora, Rate 0,55 Hz, Depth 30, Tone 50 e Sync desligado. No Studio, Mix 12, Decay 28 e Mod 0. Compare acordes longos com o chorus ligado e em bypass. O Aozora usa a entrada esquerda e gera saída estéreo. Coloque-o antes dos efeitos que devem preservar os dois canais. [Aplicações de chorus da BOSS](https://articles.boss.info/a-chorus-of-tones-ce-2w-studio-applications/) · [Metadados do Aozora](08-Editor-Oficial.md)

## Rock · crunch e solo clássico

**Marshell 800 → UK Green 4x12 → Small Plate.** No amp, Gain 48, Presence 42, Master 45, Bass 43, Middle 62 e Treble 50. Na caixa, Low Cut 85 Hz e Hi Cut 6.500 Hz. No plate, Mix 12, Pre Delay 20, Decay 30 e Mod 0. Na cena SOLO, mantenha a equalização e experimente Mix 18. Compare o nível da cena BASE com SOLO. Se a palhetada perder definição, reduza Gain primeiro. [Controles do JCM800](https://www.marshall.com/au/en/support/amps/support-for-marshall-jcm800-synergy-preamp-module/settings-controls) · [Presets da comunidade Hotone](https://community.hotone.com/)

## Samba e bossa · base limpa

Para **guitarra elétrica**, Black Twin → caixa limpa conhecida → Studio. No amp, Volume 18, Output 50, Bass 42, Middle 53, Treble 48 e Bright desligado. No Studio, Mix 8, Pre Delay 10, Decay 22 e Mod 0. Confira se os acordes curtos e as pausas ficam claros no acompanhamento. Para **violão de nylon**, use uma ficha própria com o tipo de entrada e a captação registrados. [Padrões de acompanhamento da Yamaha](https://hub.yamaha.com/keyboards/k-how-to/exploring-latin-rhythms/) · [Nylon na bossa nova](https://www.yamaha.com/en/about/experience/innovation-road/collection/detail/3012/)

## Da ficha ao arquivo importável

1. Registre guitarra, captadores, saída, BPM, cenas e IRs carregados. Para maior portabilidade, escolha uma caixa interna.
2. Identifique a base pelo hash e pelo leiaute. Resolva cada bloco por categoria e código e cada ajuste pelo ID do widget. Preserve os bytes desconhecidos.
3. Exporte o .prst, reabra no inspetor e confira seções, modelos, ordem e estados das cenas. Entregue junto a lista de IRs externos e seus slots.
4. No editor, escolha o slot de destino e use **Import Patch → Choose Local**. Confira os blocos, IRs e volumes. Compare a mesma frase em níveis parecidos. [Importação oficial](https://www.hotone.jp/blog/1175) · [Plano de validação](05-Plano-de-validacao.md)

## Melhoria proposta

Criar um comando que leia uma ficha JSON e produza o .prst, um resumo das cenas e dependências e um relatório de verificação. A ficha deve incluir hash da base, firmware, IDs, valores e slots de IR. O comando valida a base e os valores antes da escrita e reabre o export para conferir os campos alterados. Assim um pedido como **rock clássico** pode partir de uma ficha reutilizável.
