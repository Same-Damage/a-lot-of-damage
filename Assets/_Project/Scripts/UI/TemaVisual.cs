using ALotOfDamage.Core;
using UnityEngine;

namespace ALotOfDamage.UI
{
    // Sprites ornamentados do KitDeInterface, gerados por código (sem arte de terceiros):
    // moldura dourada chanfrada com sulco e cravos em losango nos cantos, fundo com grão de couro,
    // botões em bronze e fundo de barra. Cada sprite é criado uma vez só.
    public static class TemaVisual
    {
        // Cores da interface pelo uso, todas tiradas da PaletaDoJogo. Nada de new Color solto nas janelas: use estas.
        public static readonly Color Texto = Cor(PaletaDoJogo.Pergaminho);
        public static readonly Color TextoApagado = Cor(PaletaDoJogo.Pedra);
        public static readonly Color TextoEscuro = Cor(PaletaDoJogo.Carvao);
        public static readonly Color Ouro = Cor(PaletaDoJogo.Areia);
        public static readonly Color OuroEscuro = Cor(PaletaDoJogo.Mostarda);
        public static readonly Color Bronze = Cor(PaletaDoJogo.Madeira);
        public static readonly Color Positivo = Cor(PaletaDoJogo.Musgo);
        public static readonly Color Negativo = Cor(PaletaDoJogo.Ferrugem);
        public static readonly Color Alerta = Cor(PaletaDoJogo.Cobre);
        public static readonly Color Destaque = Cor(PaletaDoJogo.Ceu);
        public static readonly Color Magia = Cor(PaletaDoJogo.Lavanda);
        public static readonly Color Vida = Cor(PaletaDoJogo.Musgo);
        public static readonly Color Branco = Cor(PaletaDoJogo.Pergaminho);
        public static readonly Color Bloqueado = Cor(PaletaDoJogo.PedraEscura);
        // Fundos e linhas
        public static readonly Color Fundo = Cor(PaletaDoJogo.Sombra, 0.92f);
        public static readonly Color FundoDaTela = Cor(PaletaDoJogo.Sombra, 0.97f);
        public static readonly Color FundoDoCartao = Cor(PaletaDoJogo.Sombra, 0.96f);
        public static readonly Color Escurecer = Cor(PaletaDoJogo.Breu, 0.6f);
        public static readonly Color Linha = Cor(PaletaDoJogo.Mostarda, 0.7f);
        public static readonly Color LinhaApagada = Cor(PaletaDoJogo.Pedra, 0.5f);
        public static readonly Color RealceDoJogador = Cor(PaletaDoJogo.Areia, 0.18f);
        public static readonly Color SombraDoTexto = Cor(PaletaDoJogo.Breu, 0.8f);
        // Tinta acima de 1 que clareia a arte da casa escolhida
        public static readonly Color Realcar = new Color(1.4f, 1.4f, 1.4f);
        public static readonly Color Invisivel = new Color(1, 1, 1, 0);
        // Duelo: um lado em cada cor
        public static readonly Color Desafiante = Cor(PaletaDoJogo.Ceu);
        public static readonly Color Defensor = Cor(PaletaDoJogo.Cobre);
        // Combate: cor do número de cada tipo de golpe
        public static readonly Color Critico = Cor(PaletaDoJogo.Areia);
        public static readonly Color Veneno = Cor(PaletaDoJogo.Musgo);
        public static readonly Color Ultimate = Cor(PaletaDoJogo.Lavanda);
        public static readonly Color GolpeDoFollower = Cor(PaletaDoJogo.Ceu);

        public static Color Cor(int rgb, float alfa = 1f) =>
            new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, alfa);

        // Leva uma cor qualquer para a cor mais próxima da PaletaDoJogo, mantendo a transparência
        public static Color NaPaleta(Color c)
        {
            if (c.a <= 0) return c;
            int rgb = (Mathf.RoundToInt(Mathf.Clamp01(c.r) * 255) << 16) | (Mathf.RoundToInt(Mathf.Clamp01(c.g) * 255) << 8) | Mathf.RoundToInt(Mathf.Clamp01(c.b) * 255);
            return Cor(PaletaDoJogo.MaisProxima(rgb), c.a);
        }

        public static Color[] NaPaleta(Color[] cores)
        {
            for (int i = 0; i < cores.Length; i++) cores[i] = NaPaleta(cores[i]);
            return cores;
        }

        public static Color ComAlfa(Color c, float alfa) => new Color(c.r, c.g, c.b, alfa);

        // Fundo das linhas de lista: alterna dois tons, e a linha do próprio jogador fica dourada
        public static Color FundoDaLinha(int i, bool doJogador = false) =>
            doJogador ? RealceDoJogador : Cor(PaletaDoJogo.Breu, i % 2 == 0 ? 0.28f : 0.14f);

        static readonly Color[] raridades = new Color[5];
        public static Color Raridade(Raridade r)
        {
            int i = (int)r;
            if (raridades[i].a == 0) ColorUtility.TryParseHtmlString(RegrasDosItens.CorDaRaridade(r), out raridades[i]);
            return raridades[i];
        }

        // Cores para rich text, no formato #RRGGBB
        public static readonly string HexPositivo = PaletaDoJogo.Hex(PaletaDoJogo.Musgo);
        public static readonly string HexOuro = PaletaDoJogo.Hex(PaletaDoJogo.Areia);
        public static readonly string HexApagado = PaletaDoJogo.Hex(PaletaDoJogo.Pedra);

        // Rich text com uma cor da paleta (só para texto nosso; texto de outra pessoa nunca usa rich text)
        public static string Colorir(string texto, Color cor) => $"<color=#{ColorUtility.ToHtmlStringRGB(cor)}>{texto}</color>";

        static readonly Color MetalClaro = Cor(PaletaDoJogo.Areia);
        static readonly Color MetalEscuro = Cor(PaletaDoJogo.Madeira);
        static readonly Color CorDoPainel = Cor(PaletaDoJogo.Carvao, 0.94f);

        const int Borda = 12;
        // Cravo em losango no canto das molduras (centro em pixels a partir da borda da textura)
        public const int CentroDoCravo = 8;
        const int RaioDoCravo = 7;
        // Fatia do 9-slice: cobre a moldura e o cravo, para os cantos nunca esticarem
        const int Fatia = CentroDoCravo + RaioDoCravo + 3;
        const int FatiaPequena = 6;
        // Peças em pixel art: texturas pequenas, sem filtro, cada pixel da textura vira EscalaDoPixel unidades da tela
        const float EscalaDoPixel = 3;
        const float PixelsPorUnidadeDoPixel = 100 / EscalaDoPixel;
        const int LadoDoBotao = 16, ChanfroDoBotao = 2, FatiaDoBotao = 5;

        static Texture2D painel, botao, botaoHover, botaoPressionado, fundoDaBarra;
        static Sprite spritePainel, spriteBotao, spriteBotaoHover, spriteBotaoPressionado, spriteFundoDaBarra;

        public static Texture2D TexturaDoPainel => painel ??= CriarMoldura(96, CorDoPainel, Cor(PaletaDoJogo.Breu, 0.95f));
        public static Texture2D TexturaDoBotao => botao ??= CriarEmPixels(LadoDoBotao, ChanfroDoBotao, Cor(PaletaDoJogo.Couro), Cor(PaletaDoJogo.Mostarda));
        public static Texture2D TexturaDoBotaoHover => botaoHover ??= CriarEmPixels(LadoDoBotao, ChanfroDoBotao, Cor(PaletaDoJogo.Madeira), Cor(PaletaDoJogo.Areia));
        public static Texture2D TexturaDoBotaoPressionado => botaoPressionado ??= CriarEmPixels(LadoDoBotao, ChanfroDoBotao, Cor(PaletaDoJogo.Carvao), Cor(PaletaDoJogo.Madeira), afundado: true);
        public static Texture2D TexturaDoFundoDaBarra => fundoDaBarra ??= CriarMoldura(32, Cor(PaletaDoJogo.Breu, 0.95f), Cor(PaletaDoJogo.Carvao, 0.95f), 4, false);

        // Sprites fatiados para Image.Type.Sliced
        // Com arte pintada em Resources/Interface/<nome>.png, ela é usada no lugar da gerada por código
        // Moldura das janelas e modais: desenho em pixel art do Core (DesenhosDasJanelas.MolduraDeJanela)
        // Moldura das janelas e cartões: arte em Resources/Interface; sem ela, o desenho do Core (DesenhosDasJanelas.MolduraDeJanela)
        static Sprite painelEscolhido;
        public static Sprite Painel => spritePainel ? spritePainel : spritePainel = Arte("MolduraCartao", 44, true, 200) ?? SpriteDeDesenho.Criar(
            DesenhosDasJanelas.MolduraDeJanela(), PaletaDaMoldura, fatia: DesenhosDasJanelas.FatiaDaMolduraDeJanela);
        public static Sprite PainelEscolhido => painelEscolhido ? painelEscolhido : painelEscolhido = Arte("MolduraCartaoEscolhido", 46, true, 200) ?? SpriteDeDesenho.Criar(
            DesenhosDasJanelas.MolduraDeJanela(true), PaletaDaMoldura, fatia: DesenhosDasJanelas.FatiaDaMolduraDeJanela);

        // Moldura das placas do HUD e do mini mapa: a mesma do cartão, mais fina (2,5 pixels da arte por unidade)
        public static Sprite MolduraDoHud => Arte("MolduraCartao", 44, true, 250);

        // Peças pintadas do menu (Art/UI/Resources/Interface, recortadas da folha de arte). fatia: pixels fixos nas
        // bordas ao esticar (9-slice); 0 = inteira. Cada pixel da arte vale uma unidade do canvas. null se não existe.
        static readonly System.Collections.Generic.Dictionary<string, Sprite> artes = new System.Collections.Generic.Dictionary<string, Sprite>();
        public static Sprite Arte(string nome, float fatia = 0, bool nitida = true, float pixelsPorUnidade = 100)
        {
            string chave = nome + "|" + fatia + "|" + pixelsPorUnidade;
            if (artes.TryGetValue(chave, out var s)) return s;
            var t = Resources.Load<Texture2D>("Interface/" + nome);
            if (t)
            {
                t.filterMode = nitida ? FilterMode.Point : FilterMode.Bilinear;
                s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), pixelsPorUnidade, 0, SpriteMeshType.FullRect,
                    new Vector4(fatia, fatia, fatia, fatia));
                s.hideFlags = HideFlags.DontSave;
            }
            return artes[chave] = s;
        }

        static Color[] paletaDaMoldura;
        static Color[] PaletaDaMoldura => paletaDaMoldura ??= PaletaDeTons(PaletaDoJogo.Breu, PaletaDoJogo.Sombra, PaletaDoJogo.Breu, PaletaDoJogo.Ameixa,
            PaletaDoJogo.Madeira, PaletaDoJogo.Couro, PaletaDoJogo.Noite, PaletaDoJogo.Breu, PaletaDoJogo.Mostarda, PaletaDoJogo.Vinho,
            PaletaDoJogo.Ferrugem, PaletaDoJogo.Ceu, PaletaDoJogo.Areia, PaletaDoJogo.Pergaminho);

        // Casa de item (inventário): a moldura de bronze dos cartões com o metal na cor da raridade; null = casa vazia
        static readonly Sprite[] casas = new Sprite[7];
        public static Sprite MolduraDaCasa(Raridade? r, bool slot)
        {
            var arte = Arte(r.HasValue ? "CasaDeItem" : "CasaVazia", 22);
            if (arte) return arte;
            int i = r.HasValue ? (int)r.Value : slot ? 5 : 6;
            if (casas[i]) return casas[i];
            int[] metal = i switch
            {
                0 => new[] { PaletaDoJogo.Pergaminho, PaletaDoJogo.Pedra, PaletaDoJogo.PedraEscura, PaletaDoJogo.Chumbo },
                1 => new[] { PaletaDoJogo.Musgo, PaletaDoJogo.Oliva, PaletaDoJogo.Pinho, PaletaDoJogo.PinhoEscuro },
                2 => new[] { PaletaDoJogo.Ceu, PaletaDoJogo.Mar, PaletaDoJogo.Noite, PaletaDoJogo.Sombra },
                3 => new[] { PaletaDoJogo.Lavanda, PaletaDoJogo.Malva, PaletaDoJogo.Ameixa, PaletaDoJogo.Sombra },
                4 => new[] { PaletaDoJogo.Areia, PaletaDoJogo.Cobre, PaletaDoJogo.Ferrugem, PaletaDoJogo.Vinho },
                5 => new[] { PaletaDoJogo.Areia, PaletaDoJogo.Mostarda, PaletaDoJogo.Madeira, PaletaDoJogo.Couro },
                _ => new[] { PaletaDoJogo.PedraEscura, PaletaDoJogo.Chumbo, PaletaDoJogo.Grafite, PaletaDoJogo.Breu },
            };
            var p = PaletaDeTons(PaletaDoJogo.Breu, PaletaDoJogo.Chumbo, PaletaDoJogo.Grafite, PaletaDoJogo.PedraEscura,
                metal[2], metal[3], PaletaDoJogo.Sombra, PaletaDoJogo.Breu, metal[1], PaletaDoJogo.Vinho,
                PaletaDoJogo.Ferrugem, PaletaDoJogo.Ceu, metal[0], PaletaDoJogo.Pergaminho);
            return casas[i] = SpriteDeDesenho.Criar(DesenhosDasJanelas.MolduraDeIcone(), p);
        }

        // Paleta de tons: contorno, base, base sombra, base luz, segunda, segunda sombra, pele, pele sombra,
        // dourado, arma, arma luz, olho, brilho, branco (cabelo fica igual à segunda)
        public static Color[] PaletaDeTons(int contorno, int b, int bSombra, int bLuz, int seg, int segSombra, int pele, int peleSombra,
            int dourado, int arma, int armaLuz, int olho, int brilho, int branco)
        {
            var p = new Color[ALotOfDamage.Core.Tons.Quantidade];
            void Por(byte tom, int rgb) => p[tom] = Cor(rgb);
            Por(ALotOfDamage.Core.Tons.Contorno, contorno); Por(ALotOfDamage.Core.Tons.Base, b); Por(ALotOfDamage.Core.Tons.BaseSombra, bSombra);
            Por(ALotOfDamage.Core.Tons.BaseLuz, bLuz); Por(ALotOfDamage.Core.Tons.Segunda, seg); Por(ALotOfDamage.Core.Tons.SegundaSombra, segSombra);
            Por(ALotOfDamage.Core.Tons.Pele, pele); Por(ALotOfDamage.Core.Tons.PeleSombra, peleSombra); Por(ALotOfDamage.Core.Tons.Cabelo, seg);
            Por(ALotOfDamage.Core.Tons.CabeloSombra, segSombra); Por(ALotOfDamage.Core.Tons.Dourado, dourado); Por(ALotOfDamage.Core.Tons.Arma, arma);
            Por(ALotOfDamage.Core.Tons.ArmaLuz, armaLuz); Por(ALotOfDamage.Core.Tons.Olho, olho); Por(ALotOfDamage.Core.Tons.Brilho, brilho);
            Por(ALotOfDamage.Core.Tons.Branco, branco);
            return p;
        }
        public static Sprite Botao => Arte("BotaoSecundario", 22) ?? Fatiado(ref spriteBotao, "Botao", () => TexturaDoBotao, FatiaDoBotao, PixelsPorUnidadeDoPixel);
        public static Sprite BotaoPrincipal => Arte("BotaoPrincipal", 24) ?? Botao;
        public static Sprite BotaoHover => Fatiado(ref spriteBotaoHover, "BotaoHover", () => TexturaDoBotaoHover, FatiaDoBotao, PixelsPorUnidadeDoPixel);
        public static Sprite BotaoPressionado => Fatiado(ref spriteBotaoPressionado, "BotaoPressionado", () => TexturaDoBotaoPressionado, FatiaDoBotao, PixelsPorUnidadeDoPixel);
        public static Sprite FundoDaBarra => Fatiado(ref spriteFundoDaBarra, "FundoDaBarra", () => TexturaDoFundoDaBarra, FatiaPequena);

        static Sprite Fatiado(ref Sprite cache, string nome, System.Func<Texture2D> gerada, int fatia, float pixelsPorUnidade = 100)
        {
            if (cache) return cache;
            var t = gerada();
            cache = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), pixelsPorUnidade, 0,
                SpriteMeshType.FullRect, new Vector4(fatia, fatia, fatia, fatia));
            cache.hideFlags = HideFlags.DontSave;
            return cache;
        }

        // Peças leves do HUD, sobre o cenário, em pixel art: placa translúcida chanfrada e o "disco" dos botões de ícone,
        // um octógono em degraus com contorno escuro, filete dourado, luz em cima e sombra embaixo
        const int LadoDaPlaca = 16, ChanfroDaPlaca = 2, FatiaDaPlaca = 5, LadoDoDisco = 24, ChanfroDoDisco = 6;
        static Texture2D placa, disco, discoClaro;
        static Sprite spritePlaca, spriteDisco, spriteDiscoClaro;

        public static Texture2D TexturaDaPlaca => placa ??= CriarEmPixels(LadoDaPlaca, ChanfroDaPlaca, Cor(PaletaDoJogo.Breu, 0.72f), Cor(PaletaDoJogo.Mostarda, 0.55f));
        public static Texture2D TexturaDoDisco => disco ??= CriarEmPixels(LadoDoDisco, ChanfroDoDisco, Cor(PaletaDoJogo.Breu, 0.86f), Cor(PaletaDoJogo.Mostarda));
        public static Texture2D TexturaDoDiscoClaro => discoClaro ??= CriarEmPixels(LadoDoDisco, ChanfroDoDisco, Cor(PaletaDoJogo.Couro, 0.95f), Cor(PaletaDoJogo.Areia));

        public static Sprite Placa => spritePlaca ? spritePlaca : spritePlaca = Sprite.Create(TexturaDaPlaca, new Rect(0, 0, LadoDaPlaca, LadoDaPlaca), new Vector2(0.5f, 0.5f),
            PixelsPorUnidadeDoPixel, 0, SpriteMeshType.FullRect, Vector4.one * FatiaDaPlaca);
        public static Sprite Disco => spriteDisco ? spriteDisco : spriteDisco = Inteiro(TexturaDoDisco);
        public static Sprite DiscoClaro => spriteDiscoClaro ? spriteDiscoClaro : spriteDiscoClaro = Inteiro(TexturaDoDiscoClaro);

        // Círculo branco em pixels (selos, preenchimento da ultimate, máscara do mini mapa), tingido pela cor da imagem
        static Sprite circulo;
        public static Sprite Circulo => circulo ? circulo : circulo = Inteiro(CriarCirculoEmPixels(32));

        // Anel do mini mapa: contorno escuro, faixa de metal dourado com sulco, contorno por dentro
        static Sprite anel;
        public static Sprite AnelDoMiniMapa => anel ? anel : anel = Inteiro(CriarAnelEmPixels(80));

        static Sprite Inteiro(Texture2D t) => Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100);


        static Texture2D NovoEmPixels(int l, int a)
        {
            var t = Novo(l, a);
            t.filterMode = FilterMode.Point;
            return t;
        }

        static readonly Color Contorno = Cor(PaletaDoJogo.Breu);

        // Quadrado de cantos cortados em degraus: contorno escuro, filete, luz nas linhas de cima e sombra nas de baixo
        static Texture2D CriarEmPixels(int lado, int chanfro, Color miolo, Color filete, bool afundado = false)
        {
            var t = NovoEmPixels(lado, lado);
            var px = new Color[lado * lado];
            bool Dentro(int x, int y) => x >= 0 && y >= 0 && x < lado && y < lado
                && Mathf.Min(x, lado - 1 - x) + Mathf.Min(y, lado - 1 - y) >= chanfro;
            int Anel(int x, int y)
            {
                for (int r = 1; r <= 2; r++)
                    for (int dx = -r; dx <= r; dx++)
                        for (int dy = -r; dy <= r; dy++)
                            if (Mathf.Abs(dx) + Mathf.Abs(dy) <= r && !Dentro(x + dx, y + dy)) return r;
                return 3;
            }
            Color luz = Color.Lerp(miolo, Color.white, 0.18f), sombra = Color.Lerp(miolo, Color.black, 0.35f);
            luz.a = sombra.a = miolo.a;
            if (afundado) (luz, sombra) = (sombra, luz);
            for (int y = 0; y < lado; y++)
            for (int x = 0; x < lado; x++)
            {
                Color c = Color.clear;
                if (Dentro(x, y))
                {
                    int a = Anel(x, y);
                    c = a == 1 ? Contorno : a == 2 ? filete : y >= lado - 4 ? luz : y <= 3 ? sombra : miolo;
                }
                px[y * lado + x] = c;
            }
            t.SetPixels(NaPaleta(px));
            t.Apply();
            return t;
        }

        static Texture2D CriarCirculoEmPixels(int lado)
        {
            var t = NovoEmPixels(lado, lado);
            var px = new Color[lado * lado];
            float meio = lado / 2f, raio = meio - 0.5f;
            for (int y = 0; y < lado; y++)
            for (int x = 0; x < lado; x++)
            {
                float dx = x + 0.5f - meio, dy = y + 0.5f - meio;
                px[y * lado + x] = dx * dx + dy * dy <= raio * raio ? Color.white : Color.clear;
            }
            t.SetPixels(px);
            t.Apply();
            return t;
        }

        static Texture2D CriarAnelEmPixels(int lado)
        {
            var t = NovoEmPixels(lado, lado);
            var px = new Color[lado * lado];
            float meio = lado / 2f, fora = meio - 0.5f;
            for (int y = 0; y < lado; y++)
            for (int x = 0; x < lado; x++)
            {
                float dx = x + 0.5f - meio, dy = y + 0.5f - meio, d = Mathf.Sqrt(dx * dx + dy * dy);
                float k = fora - d;   // pixels para dentro da borda de fora
                Color c = Color.clear;
                if (k >= 0 && k < 1) c = Contorno;
                else if (k >= 1 && k < 4)
                {
                    // luz em cima à esquerda, sombra embaixo à direita, como metal
                    float brilho = Mathf.Clamp01(0.55f + (dy - dx) / lado * 0.9f);
                    if (k >= 2 && k < 3) brilho *= 0.6f;
                    c = Metal(brilho, x, y);
                }
                else if (k >= 4 && k < 5) c = Contorno;
                px[y * lado + x] = c;
            }
            t.SetPixels(NaPaleta(px));
            t.Apply();
            return t;
        }

        static Texture2D Novo(int l, int a)
        {
            return new Texture2D(l, a, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.DontSave,
            };
        }

        // Ruído de valor por hash: sempre o mesmo resultado para o mesmo pixel, sem usar Random
        public static float Ruido(int x, int y)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xFFFF) / 65535f;
            }
        }

        // Ruído em duas escalas, para parecer couro ou metal batido
        static float Grao(int x, int y) => Ruido(x, y) * 0.5f + Ruido(x / 3, y / 3) * 0.5f;

        static Color Metal(float brilho, int x, int y)
        {
            var c = Color.Lerp(MetalEscuro, MetalClaro, Mathf.Clamp01(brilho));
            float g = 0.88f + Grao(x, y) * 0.24f;
            return new Color(c.r * g, c.g * g, c.b * g);
        }

        // Moldura de 9 fatias: linha escura por fora, faixa dourada chanfrada com um sulco gravado,
        // filete dourado por dentro, cravos em losango nos cantos e o miolo com grão de couro e sombra nas bordas.
        static Texture2D CriarMoldura(int tamanho, Color miolo, Color mioloBaixo, int borda = Borda, bool cravos = true)
        {
            var t = Novo(tamanho, tamanho);
            var px = new Color[tamanho * tamanho];
            float faixa = borda - 4;
            for (int y = 0; y < tamanho; y++)
            for (int x = 0; x < tamanho; x++)
            {
                int dx = Mathf.Min(x, tamanho - 1 - x), dy = Mathf.Min(y, tamanho - 1 - y);
                int d = Mathf.Min(dx, dy);
                Color c;
                if (d == 0) c = Cor(PaletaDoJogo.Breu);
                else if (d < borda - 3)
                {
                    float pos = (d - 1) / Mathf.Max(1f, faixa - 1);
                    // chanfro: claro do lado de fora, escuro do lado de dentro, com sulco no meio
                    float brilho = Mathf.Lerp(1f, 0.35f, pos);
                    if (borda > 8 && Mathf.Abs(pos - 0.5f) < 0.12f) brilho *= 0.45f;
                    if (y > tamanho / 2) brilho += 0.1f;
                    c = Metal(brilho, x, y);
                }
                else if (d < borda - 1) c = Cor(PaletaDoJogo.Carvao);
                else if (d == borda - 1) c = Metal(0.55f, x, y);
                else
                {
                    var b = Color.Lerp(mioloBaixo, miolo, (float)y / tamanho);
                    float grao = 0.82f + Grao(x, y) * 0.3f;
                    // sombra perto da moldura, como um painel afundado
                    float sombra = Mathf.Clamp01((d - borda) / 10f) * 0.35f + 0.65f;
                    c = new Color(b.r * grao * sombra, b.g * grao * sombra, b.b * grao * sombra, b.a);
                }

                if (cravos && dx < Fatia && dy < Fatia)
                {
                    int l = Mathf.Abs(dx - CentroDoCravo) + Mathf.Abs(dy - CentroDoCravo);
                    if (l <= RaioDoCravo)
                    {
                        float luz = 1f - (float)l / RaioDoCravo;
                        c = l == RaioDoCravo ? Cor(PaletaDoJogo.Carvao) : Metal(0.55f + luz * 0.5f, x, y);
                    }
                }
                px[y * tamanho + x] = c;
            }
            t.SetPixels(NaPaleta(px));
            t.Apply();
            return t;
        }
    }
}
