# Arte da interface (menu pintado)

Lista das peças pintadas do menu, no estilo da referência (painel de equipamento de RPG de fantasia, ouro ornamentado).
Cada peça é gerada por IA e salva em `Assets/_Project/Art/UI/Resources/Interface/` com o nome indicado.

## Regras para todas as peças

- PNG com **fundo transparente** (nada de fundo branco ou xadrez desenhado).
- **Só as 26 cores da paleta** Celestial Sapien 26. Ao entrar no jogo, cada pixel vai para a cor mais próxima da paleta, então cor fora dela muda.
- **Luz de cima à esquerda** em todas as peças, a mesma família de ouro (Areia `#e4c183` no brilho, Mostarda `#b1993a` no corpo, Madeira `#80592e` na sombra) e o mesmo azul de fundo (Noite `#2f4063`, Sombra `#32293c`, Breu `#202020`).
- **Peças 9-slice** (molduras, placas, faixas, botões): os cantos ornamentados ficam dentro da margem indicada e o meio de cada borda é liso e repetível, porque ele estica.
- Sem texto escrito na arte: o texto vem do jogo.

## Começo de todo prompt

> Ornate fantasy RPG game UI element, painted high-detail style, polished gold filigree metal with engraved details,
> dark navy enamel, soft inner glow, light from top-left, isolated on transparent background, no text, no watermark,
> limited palette: #e6dac5 #e4c183 #b1993a #ca7c3b #80592e #9c4429 #682c32 #9f81c5 #7a6260 #5a4439 #4f4d60 #443236
> #302b25 #96c359 #606a40 #416553 #2c403c #919284 #666861 #444d4e #353535 #202020 #7899bf #407685 #2f4063 #32293c

Depois, a parte de cada peça abaixo.

## Lote 1: estrutura (o que eu preciso primeiro)

| Arquivo | Tamanho | 9-slice (margem) | Prompt da peça |
|---|---|---|---|
| `MolduraCartao.png` | 256×256 | 48 | square panel frame, double gold border with small blue gem in each corner, dark navy center, plain straight edges between corners |
| `MolduraCartaoEscolhido.png` | 256×256 | 48 | same frame as before, brighter gold with stronger glow (selected state) |
| `AbaNormal.png` | 320×96 | 40 lados, 20 cima/baixo | trapezoid tab plate, dark navy with thin gold border, unselected |
| `AbaAtiva.png` | 320×96 | 40 / 20 | trapezoid tab plate, glowing gold filled, small diamond ornament centered at bottom |
| `Estandarte.png` | 384×128 | 64 / 32 | horizontal banner plaque, royal blue enamel, ornate gold frame with curled ends |
| `FaixaDeSelecao.png` | 384×80 | 48 / 20 | horizontal selection bar, gold gradient fill fading to the right, arrow-shaped tips on both ends |
| `AnelDeIcone.png` | 128×128 | inteiro | round gold ring frame for an icon, empty dark center, engraved rim |
| `CasaDeItem.png` | 128×128 | 24 | square item slot frame, thin gold border, dark navy inside |
| `CasaEscolhida.png` | 128×128 | 24 | square item slot frame with bright blue glowing border (selected) |
| `CasaVazia.png` | 128×128 | 24 | square empty inventory slot, very dark, subtle bevel, no gold |
| `BotaoPrincipal.png` | 256×80 | 32 / 24 | rounded button, gold filled with engraved gold frame (normal) |
| `BotaoPrincipalAceso.png` | 256×80 | 32 / 24 | same gold button, brighter (hover) |
| `BotaoPrincipalApertado.png` | 256×80 | 32 / 24 | same gold button, darker and pressed in |
| `BotaoSecundario.png` | 256×80 | 32 / 24 | rounded button, royal blue enamel fill, gold frame (normal) |
| `BotaoSecundarioAceso.png` | 256×80 | 32 / 24 | same blue button, brighter (hover) |
| `BotaoSecundarioApertado.png` | 256×80 | 32 / 24 | same blue button, darker and pressed in |
| `BotaoFechar.png` | 96×96 | inteiro | square red enamel button with gold frame and a gold X |
| `Pilula.png` | 256×64 | 32 / 16 | dark rounded pill counter background with thin gold rim |
| `Separador.png` | 512×32 | 160 / 0 | thin gold divider line with a small diamond ornament in the middle |
| `Tecla.png` | 64×64 | 20 | keyboard keycap, dark with gold rim, empty top |

## Lote 2: ícones (128×128, inteiros)

Prompt da peça: `game icon of a <objeto>, centered, painted, fits a round frame`.

- Menu: `IconeInventario` (treasure chest), `IconeUpgrades` (golden up arrow), `IconeForja` (anvil and hammer), `IconeFollowers` (paw print badge), `IconeTaverna` (beer mug), `IconeExpedicoes` (compass), `IconeGuilda` (red banner), `IconeArena` (crossed swords), `IconeCidade` (castle gate), `IconeConversa` (speech scroll), `IconeRanking` (trophy), `IconeConta` (hero bust), `IconeAlquimia` (potion flask), `IconeAscensao` (rising star), `IconeConquistas` (medal), `IconeReliquias` (ancient amulet), `IconeBestiario` (monster book).
- Slots: `SlotArma` (sword), `SlotElmo` (knight helmet), `SlotPeitoral` (breastplate), `SlotLuvas` (gauntlets), `SlotBotas` (boots), `SlotCinto` (belt), `SlotAnel` (ring), `SlotColar` (necklace).
- Atributos (64×64): `AtributoVida` (red heart), `AtributoAtaque` (sword), `AtributoDefesa` (blue shield), `AtributoCritico` (gold star burst), `IconePoder` (crossed swords).
- Moedas (64×64): `MoedaOuro` (gold coin), `MoedaCristal` (blue gem).

## Lote 3: efeitos e fundo

| Arquivo | Tamanho | Prompt da peça |
|---|---|---|
| `BrilhoRaro.png` (e `BrilhoIncomum`, `BrilhoEpico`, `BrilhoLendario`) | 128×128 | soft square glow aura, <cor da raridade>, transparent center |
| `CirculoDeRunas.png` | 512×256 | glowing blue magic rune circle seen in perspective on the floor, ellipse |
| `Brasao.png` | 512×512 | faded engraved heraldic crest, very subtle, low contrast |
| `FundoDoMenu.png` | 1920×1080 | fantasy castle on cliffs at dusk, soft blur, painted background, no characters |

## Como me entregar

Salve os PNGs na pasta `Assets/_Project/Art/UI/Resources/Interface/` (ou me diga onde estão). Pode mandar por lote: com o lote 1 eu já monto a barra do topo, a coluna e o inventário. Peça que faltar fica com o desenho atual até chegar.
