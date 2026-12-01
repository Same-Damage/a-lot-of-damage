using System;
using System.Collections.Generic;

namespace ALotOfDamage.Core
{
    // Quadros das animações de habilidade e de status, em pixel art, no grão dos sprites de batalha (24 px por metro).
    // Cada animação é feita como numa animação à mão: antecipação, golpe, impacto e dissipação, com o núcleo branco,
    // o brilho em volta, a cor do efeito e a sombra na ponta, e pontilhado (Bayer) nas divisas de tom.
    // Tons: Branco = núcleo, Brilho = quente/claro, BaseLuz/Base/BaseSombra = cor do efeito, Segunda* = fumaça,
    // Dourado = faísca, Contorno = partes sólidas (pedra, flecha). A cor de cada tom vem da paleta do efeito.
    public static class DesenhosDeEfeitos
    {
        static readonly Dictionary<string, DesenhoEmPixels[]> cache = new Dictionary<string, DesenhoEmPixels[]>();

        public static readonly string[] Todos =
        {
            "corte", "corte_pesado", "faisca", "explosao", "bola_de_fogo", "raio", "flecha", "aura", "runas", "nuvem",
            "sombras", "gelo", "mandibula", "onda", "meteoro", "pilar", "laminas", "chuva_de_flechas",
            "s_veneno", "s_sangue", "s_fogo", "s_estrelas", "s_gelo", "s_dourado",
        };

        public static IReadOnlyList<DesenhoEmPixels> Quadros(string id)
        {
            if (cache.TryGetValue(id, out var q)) return q;
            q = Criar(id);
            cache[id] = q;
            return q;
        }

        static DesenhoEmPixels[] Criar(string id)
        {
            switch (id)
            {
                case "corte": return Serie(8, 64, 64, (s, t) => Corte(s, t, 22, 8, 0.35, false));
                case "corte_pesado": return Serie(9, 96, 96, (s, t) => Corte(s, t, 36, 13, 0.6, true));
                case "faisca": return Serie(6, 48, 48, Faisca);
                case "explosao": return Serie(10, 96, 96, Explosao);
                case "bola_de_fogo": return Serie(4, 48, 32, BolaDeFogo);
                case "raio": return Serie(8, 64, 160, Raio);
                case "flecha": return Serie(2, 48, 16, Flecha);
                case "aura": return Serie(12, 64, 96, Aura);
                case "runas": return Serie(10, 96, 48, Runas);
                case "nuvem": return Serie(10, 80, 64, Nuvem);
                case "sombras": return Serie(10, 96, 96, Sombras);
                case "gelo": return Serie(9, 80, 80, Gelo);
                case "mandibula": return Serie(7, 64, 64, Mandibula);
                case "onda": return Serie(9, 128, 48, Onda);
                case "meteoro": return Serie(3, 48, 48, Meteoro);
                case "pilar": return Serie(10, 64, 192, Pilar);
                case "laminas": return Serie(14, 112, 112, Laminas);
                case "chuva_de_flechas": return Serie(10, 112, 128, ChuvaDeFlechas);
                case "s_veneno": return Serie(6, 40, 40, (s, t) => Bolhas(s, t));
                case "s_sangue": return Serie(6, 40, 40, Gotas);
                case "s_fogo": return Serie(6, 40, 40, Chamas);
                case "s_estrelas": return Serie(8, 48, 24, EstrelasGirando);
                case "s_gelo": return Serie(4, 48, 48, Crosta);
                case "s_dourado": return Serie(6, 64, 64, Cintilar);
                default: return Serie(6, 48, 48, Faisca);
            }
        }

        static DesenhoEmPixels[] Serie(int quadros, int l, int a, Action<DesenhoEmPixels, double> desenhar)
        {
            var r = new DesenhoEmPixels[quadros];
            for (int i = 0; i < quadros; i++)
            {
                r[i] = new DesenhoEmPixels(l, a);
                // t vai de 0 (primeiro quadro) a 1 (último); nos laços (loops) o último não repete o primeiro
                desenhar(r[i], quadros == 1 ? 0 : (double)i / (quadros - 1));
            }
            return r;
        }

        // ---------- utilidades ----------

        static readonly int[] Bayer = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };

        // Pontilhado ordenado 4×4: verdadeiro em "quanto" (0..1) dos pixels
        static bool Pontilhado(int x, int y, double quanto) => (Bayer[(y & 3) * 4 + (x & 3)] + 0.5) / 16 < quanto;

        static double Ruido(int x, int y, int semente = 0)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + semente * 974711);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xFFFF) / 65535.0;
            }
        }

        static double Suave(double x, double y, int semente)
        {
            int xi = (int)Math.Floor(x), yi = (int)Math.Floor(y);
            double fx = x - xi, fy = y - yi;
            fx = fx * fx * (3 - 2 * fx);
            fy = fy * fy * (3 - 2 * fy);
            double a = Ruido(xi, yi, semente), b = Ruido(xi + 1, yi, semente), c = Ruido(xi, yi + 1, semente), d = Ruido(xi + 1, yi + 1, semente);
            return a + (b - a) * fx + (c - a) * fy + (a - b - c + d) * fx * fy;
        }

        static double Entre(double a, double b, double t) => Math.Max(0, Math.Min(1, (t - a) / (b - a)));
        static double Sobe(double t) => 1 - (1 - t) * (1 - t);        // começa rápido e freia
        static double Desce(double t) => t * t;                        // começa devagar e acelera

        // Rampa de tons do quente ao frio: 1 = núcleo branco, 0 = sombra, com pontilhado entre eles
        static byte Rampa(double calor, int x, int y)
        {
            double v = calor * 4;
            int i = (int)Math.Floor(v);
            if (Pontilhado(x, y, v - i)) i++;
            switch (Math.Max(0, Math.Min(4, i)))
            {
                case 4: return Tons.Branco;
                case 3: return Tons.Brilho;
                case 2: return Tons.BaseLuz;
                case 1: return Tons.Base;
                default: return Tons.BaseSombra;
            }
        }

        // Fumaça: duas sombras com pontilhado
        static byte Fumaca(double densidade, int x, int y) =>
            Pontilhado(x, y, densidade * 2 - 1) ? Tons.Segunda : Tons.SegundaSombra;

        static void Pixel(DesenhoEmPixels s, int x, int y, byte tom)
        {
            if (x >= 0 && y >= 0 && x < s.Largura && y < s.Altura) s.Pintar(x, y, tom);
        }

        static void Estrela(DesenhoEmPixels s, int x, int y, int r, byte tom, byte nucleo)
        {
            for (int i = -r; i <= r; i++) { Pixel(s, x + i, y, tom); Pixel(s, x, y + i, tom); }
            if (r >= 3) { Pixel(s, x - 1, y - 1, tom); Pixel(s, x + 1, y + 1, tom); Pixel(s, x - 1, y + 1, tom); Pixel(s, x + 1, y - 1, tom); }
            Pixel(s, x, y, nucleo);
        }

        // ---------- golpes de lâmina ----------

        // Meia-lua de corte: a cabeça varre o arco (rápida no começo, como um golpe de verdade), o rastro fica para trás
        // afinando nas pontas, e no fim o arco se desfaz em pixels soltos que caem
        static void Corte(DesenhoEmPixels s, double t, double raio, double espessura, double inclinacao, bool pesado)
        {
            double cx = s.Largura * 0.45, cy = s.Altura * 0.5;
            double inicio = 2.4, fim = -0.9;                          // de cima-esquerda para baixo-direita
            double varrida = Sobe(Entre(0, 0.45, t));
            double cabeca = inicio + (fim - inicio) * varrida;
            double cauda = inicio + (fim - inicio) * Desce(Entre(0.1, 0.8, t));
            double some = Entre(0.62, 1, t);
            for (int y = 0; y < s.Altura; y++)
            for (int x = 0; x < s.Largura; x++)
            {
                double dx = x - cx, dy = (y - cy) / (1 - inclinacao * 0.5);
                double r = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(dy, dx);
                if (a > cauda || a < cabeca) continue;
                double ao = (a - cabeca) / Math.Max(0.001, cauda - cabeca);      // 0 na cabeça, 1 na cauda
                double grossura = espessura * Math.Sin(Math.PI * Math.Min(1, ao * 0.9 + 0.1)) * (1 - ao * 0.5);
                double d = r - raio;
                if (d < -grossura || d > grossura * 0.35) continue;
                double calor = (1 - ao) * 0.9 + 0.1 - Math.Abs(d + grossura * 0.2) / Math.Max(1, grossura) * 0.5;
                if (some > 0 && Ruido(x, y, 7) < some * 1.15) continue;
                s.Pintar(x, y, Rampa(calor, x, y));
            }
            // fio de luz na borda de fora
            if (t < 0.55)
                for (double a = cabeca; a < Math.Min(cauda, cabeca + 0.9); a += 0.01)
                    Pixel(s, (int)(cx + Math.Cos(a) * (raio + espessura * 0.3)), (int)(cy + Math.Sin(a) * (raio + espessura * 0.3) * (1 - inclinacao * 0.5)), Tons.Branco);
            // pixels que se soltam e caem
            if (some > 0)
                for (int i = 0; i < (pesado ? 26 : 14); i++)
                {
                    double a = inicio + (fim - inicio) * Ruido(i, 3, 11);
                    double px = cx + Math.Cos(a) * raio + (Ruido(i, 5, 11) - 0.3) * 10 * some;
                    double py = cy + Math.Sin(a) * raio * (1 - inclinacao * 0.5) - some * some * 14 * (0.5 + Ruido(i, 9, 11));
                    if (Ruido(i, 1, 12) > some * 0.9) Pixel(s, (int)px, (int)py, some < 0.5 ? Tons.Brilho : Tons.Base);
                }
            if (pesado && t > 0.25 && t < 0.6) Faisca(s, Entre(0.25, 0.6, t), (int)(cx + Math.Cos(fim) * raio), (int)(cy + Math.Sin(fim) * raio * 0.7), 1.4);
        }

        static void Faisca(DesenhoEmPixels s, double t) => Faisca(s, t, s.Largura / 2, s.Altura / 2, 1);

        // Explosão de faíscas: clarão no centro, raios que crescem e se partem em pontos que caem
        static void Faisca(DesenhoEmPixels s, double t, int cx, int cy, double tamanho)
        {
            if (t < 0.34)
            {
                double r = (t < 0.17 ? 5 : 8) * tamanho;
                s.Elipse(cx, cy, (float)r, (float)r, Tons.Brilho);
                s.Elipse(cx, cy, (float)(r * 0.6), (float)(r * 0.6), Tons.Branco);
            }
            for (int i = 0; i < 10; i++)
            {
                double a = i * Math.PI * 2 / 10 + Ruido(i, 1, 3) * 0.4;
                double comprimento = (8 + Ruido(i, 2, 3) * 12) * tamanho;
                double frente = Sobe(t) * comprimento * 1.4, tras = Math.Max(0, frente - comprimento * (1 - t));
                for (double d = tras; d <= frente; d += 0.7)
                {
                    int x = (int)(cx + Math.Cos(a) * d), y = (int)(cy + Math.Sin(a) * d - t * t * 6);
                    bool ponta = frente - d < 2.5;
                    if (t > 0.6 && !ponta && Ruido(x, y, i) < (t - 0.6) * 2.5) continue;
                    Pixel(s, x, y, ponta ? Tons.Branco : d > comprimento * 0.6 ? Tons.Dourado : Tons.Brilho);
                }
            }
        }

        // ---------- fogo ----------

        // Explosão: clarão branco, bola de fogo que incha com borda irregular, anel de choque e fumaça que sobe e some
        static void Explosao(DesenhoEmPixels s, double t)
        {
            double cx = s.Largura / 2.0, cy = s.Altura * 0.42;
            double raio = 6 + Sobe(Entre(0, 0.4, t)) * 34;
            double esfria = Entre(0.15, 0.85, t);
            double fumaca = Entre(0.35, 1, t);
            for (int y = 0; y < s.Altura; y++)
            for (int x = 0; x < s.Largura; x++)
            {
                double dx = x - cx, dy = (y - cy - fumaca * 14) * 1.1;
                double r = Math.Sqrt(dx * dx + dy * dy);
                double borda = raio * (0.82 + Suave(x / 5.0, y / 5.0 - t * 6, 4) * 0.36);
                if (r > borda) continue;
                double centro = 1 - r / borda;
                if (fumaca > 0.2)
                {
                    // a bola vira fumaça de fora para dentro e o miolo se apaga
                    double some = fumaca * 1.2 - centro * 0.4;
                    if (Ruido(x, y, 21) < (fumaca - 0.2) * 1.3 * (1.2 - centro)) continue;
                    if (centro < some) { s.Pintar(x, y, Fumaca(centro + 0.4, x, y)); continue; }
                }
                double calor = centro * 1.25 - esfria * 0.75 + (Suave(x / 3.0, y / 3.0 + t * 9, 5) - 0.5) * 0.35;
                s.Pintar(x, y, Rampa(calor, x, y));
            }
            // anel de choque achatado no chão
            if (t > 0.1 && t < 0.6)
            {
                double ra = 10 + Sobe(Entre(0.1, 0.6, t)) * 40;
                for (double a = 0; a < Math.PI * 2; a += 0.02)
                {
                    if (Ruido((int)(a * 50), 0, 9) < Entre(0.3, 0.6, t)) continue;
                    Pixel(s, (int)(cx + Math.Cos(a) * ra), (int)(s.Altura * 0.2 + Math.Sin(a) * ra * 0.22), t < 0.35 ? Tons.Branco : Tons.Brilho);
                }
            }
            // clarão inicial
            if (t < 0.12) { s.Elipse((float)cx, (float)cy, 18, 18, Tons.Brilho); s.Elipse((float)cx, (float)cy, 12, 12, Tons.Branco); }
            // brasas que voam
            for (int i = 0; i < 16; i++)
            {
                double a = Ruido(i, 0, 31) * Math.PI;
                double v = 20 + Ruido(i, 1, 31) * 30;
                int x = (int)(cx + Math.Cos(a) * v * t * 1.5), y = (int)(cy + Math.Sin(a) * v * t * 1.2 - t * t * 30);
                if (t > 0.1 && t < 0.95) Pixel(s, x, y, t < 0.5 ? Tons.Brilho : Tons.Dourado);
            }
        }

        // Bola de fogo voando para a direita: cabeça redonda e quente, cauda de chamas que tremula (laço de 4 quadros)
        static void BolaDeFogo(DesenhoEmPixels s, double t)
        {
            int fase = (int)Math.Round(t * 3);
            double hx = s.Largura - 12, hy = s.Altura / 2.0;
            for (int y = 0; y < s.Altura; y++)
            for (int x = 0; x < s.Largura; x++)
            {
                double dx = x - hx, dy = y - hy;
                double atras = Math.Max(0, -dx);
                double largura = 9 - atras * 0.22 + (Suave(x / 3.0 + fase * 2.5, y / 3.0, 8) - 0.5) * 5;
                if (dx > 0) largura = 9 - dx * 1.1;
                if (Math.Abs(dy) > largura || largura <= 0) continue;
                double calor = 1 - Math.Abs(dy) / Math.Max(1, largura) * 0.7 - atras / 40;
                if (atras > 26 && Ruido(x, y, fase) > 0.5) continue;
                s.Pintar(x, y, Rampa(calor, x + fase, y));
            }
            s.Elipse((float)hx, (float)hy, 4, 4, Tons.Branco);
            for (int i = 0; i < 4; i++)
                Pixel(s, (int)(hx - 16 - Ruido(i, fase, 2) * 22), (int)(hy + (Ruido(i, fase, 3) - 0.5) * 16), Tons.Dourado);
        }

        // Meteoro: rocha escura em brasa caindo na diagonal, com cauda de fogo (laço de 3 quadros)
        static void Meteoro(DesenhoEmPixels s, double t)
        {
            int fase = (int)Math.Round(t * 2);
            int hx = 30, hy = 14;
            for (int i = 0; i < 40; i++)
            {
                double d = i * 0.9;
                double w = 7 - d * 0.16;
                for (double o = -w; o <= w; o += 1)
                {
                    int x = (int)(hx - d * 0.7 - o * 0.7), y = (int)(hy + d * 0.7 - o * 0.7);
                    if (d > 18 && Ruido(x, y, fase + 40) > 0.6) continue;
                    double calor = 1 - Math.Abs(o) / Math.Max(1, w) * 0.6 - d / 45 + (Ruido(x, y, fase) - 0.5) * 0.3;
                    Pixel(s, x, y, Rampa(calor, x, y));
                }
            }
            s.Elipse(hx, hy, 7, 6.5f, Tons.Contorno);
            s.Elipse(hx - 1, hy + 1, 5.5f, 5, Tons.SegundaSombra);
            s.Elipse(hx - 2, hy + 2, 3, 2.5f, Tons.Segunda);
            s.Linha(hx + 1, hy - 3, hx + 4, hy - 1, Tons.Brilho);
            s.Pintar(hx - 3, hy - 1, Tons.Brilho);
            s.Linha(hx - 4, hy + 5, hx + 3, hy + 6, Tons.Branco);
        }

        // ---------- energia ----------

        // Raio caindo do céu: um fio fino avisa, o raio grosso cai com galhos, o chão acende e tudo se apaga em faíscas
        static void Raio(DesenhoEmPixels s, double t)
        {
            int baseY = 6, cx = s.Largura / 2;
            if (t > 0.85) { Faisca(s, Entre(0.5, 1, t), cx, baseY + 4, 1); return; }
            bool fino = t < 0.1;
            int grossura = fino ? 0 : t < 0.45 ? 2 : 1;
            int semente = t < 0.45 ? 1 : 2;
            double x = cx + (Ruido(0, 0, semente) - 0.5) * 10;
            for (int y = s.Altura - 1; y >= baseY; y--)
            {
                if (y % 6 == 0) x += (Ruido(y, 1, semente) - 0.5) * 12;
                x += (cx - x) * 0.04;
                for (int o = -grossura - 1; o <= grossura + 1; o++)
                    Pixel(s, (int)x + o, y, Math.Abs(o) <= grossura - 1 || fino ? Tons.Branco : Math.Abs(o) <= grossura ? Tons.Brilho : Tons.BaseLuz);
                if (!fino && y % 23 == 0)
                {
                    // galho
                    double gx = x, dir = Ruido(y, 2, semente) > 0.5 ? 1 : -1;
                    for (int g = 0; g < 14; g++)
                    {
                        gx += dir * (1 + Ruido(g, y, semente));
                        Pixel(s, (int)gx, y - g, g < 6 ? Tons.Brilho : Tons.Base);
                    }
                }
            }
            if (!fino)
            {
                double brilho = 1 - Entre(0.15, 0.85, t);
                s.Elipse(cx, baseY, (float)(10 + brilho * 12), (float)(3 + brilho * 3), Tons.BaseLuz);
                s.Elipse(cx, baseY, (float)(6 + brilho * 8), (float)(2 + brilho * 2), Tons.Brilho);
                s.Elipse(cx, baseY, 4, 1.5f, Tons.Branco);
            }
        }

        // Pilar de luz que desce do céu (Estocada Celeste): coluna que cresce de cima, explode na base e afina até sumir
        static void Pilar(DesenhoEmPixels s, double t)
        {
            int cx = s.Largura / 2, baseY = 8;
            double desce = Sobe(Entre(0, 0.25, t));
            double largura = t < 0.25 ? 4 : t < 0.45 ? 14 : 14 * (1 - Entre(0.45, 1, t));
            int fundo = (int)(s.Altura - desce * (s.Altura - baseY));
            for (int y = fundo; y < s.Altura; y++)
            for (int x = 0; x < s.Largura; x++)
            {
                double d = Math.Abs(x - cx) / Math.Max(0.5, largura + Math.Sin(y * 0.3 + t * 30) * 1.2);
                if (d > 1) continue;
                s.Pintar(x, y, Rampa(1.05 - d * 0.9, x, y + (int)(t * 40)));
            }
            if (t >= 0.2)
            {
                double ex = Entre(0.2, 0.8, t);
                double r = 8 + Sobe(ex) * 26;
                for (double a = 0; a < Math.PI * 2; a += 0.015)
                    if (Ruido((int)(a * 80), 3, 2) > ex * 0.8)
                        Pixel(s, (int)(cx + Math.Cos(a) * r), (int)(baseY + Math.Sin(a) * r * 0.25), ex < 0.4 ? Tons.Branco : Tons.BaseLuz);
                // lascas de luz subindo
                for (int i = 0; i < 18; i++)
                {
                    int x = cx + (int)((Ruido(i, 0, 6) - 0.5) * 50);
                    int y = baseY + (int)(ex * (30 + Ruido(i, 1, 6) * 90));
                    if (Ruido(i, 2, 6) > ex) { Pixel(s, x, y, Tons.Brilho); Pixel(s, x, y - 1, Tons.BaseLuz); }
                }
            }
            if (t >= 0.2 && t < 0.4) { s.Elipse(cx, baseY, 20, 6, Tons.Brilho); s.Elipse(cx, baseY, 12, 3, Tons.Branco); }
        }

        // Aura no herói: anel de luz no chão que se abre, colunas de energia que sobem e partículas em espiral
        static void Aura(DesenhoEmPixels s, double t)
        {
            int cx = s.Largura / 2, baseY = 8;
            double abre = Sobe(Entre(0, 0.35, t)), apaga = Entre(0.6, 1, t);
            double rx = 6 + abre * 24, ry = 2 + abre * 6;
            for (double a = 0; a < Math.PI * 2; a += 0.01)
            {
                int x = (int)(cx + Math.Cos(a) * rx), y = (int)(baseY + Math.Sin(a) * ry);
                if (Ruido(x, y, 5) < apaga) continue;
                Pixel(s, x, y, Math.Sin(a) < 0 ? Tons.Brilho : Tons.BaseLuz);
                Pixel(s, x, y + 1, Tons.Base);
            }
            // colunas que sobem em volta do corpo
            for (int x = cx - (int)rx + 2; x <= cx + (int)rx - 2; x++)
            {
                double fase = Ruido(x, 0, 3);
                double altura = (20 + fase * 50) * Sobe(Entre(0.1, 0.5, t)) * (1 - apaga);
                double dist = Math.Abs(x - cx) / Math.Max(1, rx);
                for (int y = baseY; y < baseY + altura; y++)
                {
                    double alto = (y - baseY) / Math.Max(1, altura);
                    if (!Pontilhado(x, y + (int)(t * 50), (1 - alto) * (1 - dist * 0.6))) continue;
                    s.Pintar(x, y, alto > 0.8 ? Tons.Base : alto > 0.4 ? Tons.BaseLuz : Tons.Brilho);
                }
            }
            // faíscas em espiral
            for (int i = 0; i < 12; i++)
            {
                double a = i * 0.52 + t * 9;
                double h = ((i * 0.17 + t * 1.4) % 1) * 80;
                int x = (int)(cx + Math.Cos(a) * (rx * 0.8)), y = (int)(baseY + 6 + h);
                if (t < 0.95 && Ruido(i, 9, 1) > apaga) Estrela(s, x, y, i % 3 == 0 ? 2 : 1, Tons.Brilho, Tons.Branco);
            }
        }

        // Círculo mágico achatado no chão, que gira, com runas e anel duplo; acende, pulsa e some de fora para dentro
        static void Runas(DesenhoEmPixels s, double t)
        {
            double cx = s.Largura / 2.0, cy = s.Altura / 2.0;
            double abre = Sobe(Entre(0, 0.3, t)), some = Entre(0.7, 1, t);
            double giro = t * 3;
            double rFora = 44 * abre, rDentro = 34 * abre;
            for (double a = 0; a < Math.PI * 2; a += 0.008)
            {
                if (a > Math.PI * 2 * (1 - some)) continue;
                Pixel(s, (int)(cx + Math.Cos(a) * rFora), (int)(cy + Math.Sin(a) * rFora * 0.42), Tons.Brilho);
                Pixel(s, (int)(cx + Math.Cos(a) * rDentro), (int)(cy + Math.Sin(a) * rDentro * 0.42), Tons.BaseLuz);
            }
            // estrela de seis pontas dentro do círculo
            for (int k = 0; k < 6; k++)
            {
                double a0 = giro + k * Math.PI / 3, a1 = giro + (k + 2) * Math.PI / 3;
                int x0 = (int)(cx + Math.Cos(a0) * rDentro), y0 = (int)(cy + Math.Sin(a0) * rDentro * 0.42);
                int x1 = (int)(cx + Math.Cos(a1) * rDentro), y1 = (int)(cy + Math.Sin(a1) * rDentro * 0.42);
                if (Ruido(k, 0, 1) > some) s.Linha(x0, y0, x1, y1, Tons.Base);
            }
            // runas entre os anéis: tracinhos que piscam em sequência
            for (int k = 0; k < 16; k++)
            {
                double a = -giro * 0.7 + k * Math.PI / 8;
                double r = (rFora + rDentro) / 2;
                int x = (int)(cx + Math.Cos(a) * r), y = (int)(cy + Math.Sin(a) * r * 0.42);
                bool acesa = (k + (int)(t * 20)) % 4 == 0;
                byte tom = acesa ? Tons.Branco : Tons.BaseLuz;
                if (Ruido(k, 1, 1) < some) continue;
                Pixel(s, x, y, tom); Pixel(s, x, y + 1, tom);
                if (k % 2 == 0) Pixel(s, x + 1, y + 1, tom); else Pixel(s, x - 1, y, tom);
            }
            if (t > 0.2 && t < 0.5) s.Elipse((float)cx, (float)cy, (float)(rDentro * 0.4), (float)(rDentro * 0.16), Tons.Brilho);
        }

        // Onda de choque no chão: anel achatado que corre para fora, rachaduras e pedras que pulam
        static void Onda(DesenhoEmPixels s, double t)
        {
            double cx = s.Largura / 2.0, cy = 12;
            double r = 6 + Sobe(t) * 58;
            for (double a = 0; a < Math.PI * 2; a += 0.006)
            {
                for (int k = 0; k < 4; k++)
                {
                    double rr = r - k * 2.5;
                    if (rr <= 0) continue;
                    int x = (int)(cx + Math.Cos(a) * rr), y = (int)(cy + Math.Sin(a) * rr * 0.22);
                    if (Ruido(x, y, 3) < t * 0.9 + k * 0.1) continue;
                    Pixel(s, x, y, k == 0 ? Tons.Branco : k == 1 ? Tons.Brilho : k == 2 ? Tons.BaseLuz : Tons.Base);
                }
            }
            // rachaduras saindo do centro
            for (int k = 0; k < 7; k++)
            {
                double a = k * Math.PI * 2 / 7 + 0.3;
                double comprimento = Math.Min(r * 0.8, 40);
                double x = cx, y = cy;
                for (int i = 0; i < comprimento; i++)
                {
                    x += Math.Cos(a + (Ruido(i, k, 4) - 0.5) * 1.2);
                    y += Math.Sin(a + (Ruido(i, k, 4) - 0.5) * 1.2) * 0.25;
                    if (t < 0.85 || Ruido(i, k, 5) > (t - 0.85) * 6) Pixel(s, (int)x, (int)y, t < 0.3 ? Tons.Brilho : Tons.Contorno);
                }
            }
            // pedras que pulam e caem
            for (int i = 0; i < 10; i++)
            {
                double a = Ruido(i, 0, 8) * Math.PI * 2;
                double rr = r * (0.5 + Ruido(i, 1, 8) * 0.4);
                int x = (int)(cx + Math.Cos(a) * rr);
                int y = (int)(cy + Math.Sin(a) * rr * 0.22 + Math.Sin(Math.PI * Math.Min(1, t * 1.6)) * (10 + Ruido(i, 2, 8) * 16));
                Pixel(s, x, y, Tons.Contorno); Pixel(s, x + 1, y, Tons.SegundaSombra); Pixel(s, x, y + 1, Tons.Segunda);
            }
        }

        // ---------- natureza e sombras ----------

        // Nuvem de veneno: bolhas que incham da base, rodopiam e estouram em gotas, com caveiras de fumaça subindo
        static void Nuvem(DesenhoEmPixels s, double t)
        {
            double cresce = Sobe(Entre(0, 0.35, t)), some = Entre(0.6, 1, t);
            for (int y = 0; y < s.Altura; y++)
            for (int x = 0; x < s.Largura; x++)
            {
                double dx = (x - s.Largura / 2.0) / (34 * cresce + 1), dy = (y - 22 - t * 10) / (20 * cresce + 1);
                double d = dx * dx + dy * dy;
                double ruido = Suave(x / 6.0 + t * 4, y / 6.0 - t * 3, 2);
                if (d > 0.6 + ruido * 0.6) continue;
                if (Ruido(x, y, 3) < some * 1.1 * (0.4 + d)) continue;
                double dens = 1 - d / (0.6 + ruido * 0.6);
                s.Pintar(x, y, dens > 0.6 ? (Pontilhado(x, y, dens) ? Tons.BaseLuz : Tons.Base) : dens > 0.25 ? Tons.Base : Tons.BaseSombra);
            }
            for (int i = 0; i < 9; i++)
            {
                double fase = (Ruido(i, 0, 1) + t * 1.3) % 1;
                int x = (int)(12 + Ruido(i, 1, 1) * 56), y = (int)(14 + fase * 44);
                float r = (float)(1.5 + Ruido(i, 2, 1) * 2.5);
                if (fase > 0.85) { Pixel(s, x - 2, y, Tons.Brilho); Pixel(s, x + 2, y, Tons.Brilho); Pixel(s, x, y + 2, Tons.Brilho); continue; }
                s.Elipse(x, y, r, r, Tons.BaseLuz);
                Pixel(s, x - 1, y + 1, Tons.Branco);
            }
        }

        // Sombras: clones escuros cortam em X por dois lados, deixando rastros roxos que se desfazem
        static void Sombras(DesenhoEmPixels s, double t)
        {
            CorteReto(s, Entre(0, 0.8, t), 14, 14, 82, 82, 6);
            CorteReto(s, Entre(0.2, 1.05, t), 14, 82, 82, 14, 6);
            if (t > 0.3 && t < 0.75) Faisca(s, Entre(0.3, 0.75, t), 48, 48, 1.3);
            // silhuetas dos clones (vultos) aparecendo e sumindo
            for (int k = 0; k < 2; k++)
            {
                double aparece = Entre(k * 0.2, k * 0.2 + 0.2, t) * (1 - Entre(k * 0.2 + 0.4, k * 0.2 + 0.6, t));
                if (aparece <= 0) continue;
                int vx = k == 0 ? 10 : 86, vy = k == 0 ? 10 : 70;
                for (int y = 0; y < 22; y++)
                for (int x = -5; x <= 5; x++)
                {
                    bool corpo = y < 14 ? Math.Abs(x) <= 4 - (y < 3 ? 1 : 0) : (x * x + (y - 18) * (y - 18) <= 14);
                    if (corpo && Pontilhado(vx + x, vy + y, aparece)) Pixel(s, vx + x, vy + y, Tons.SegundaSombra);
                }
                Pixel(s, vx + 1, vy + 18, Tons.Brilho);
            }
        }

        // Corte reto (para os X e a dança das lâminas): cabeça branca correndo do início ao fim, rastro que esfria e se desfaz
        static void CorteReto(DesenhoEmPixels s, double t, int x0, int y0, int x1, int y1, double grossura)
        {
            if (t <= 0 || t >= 1) return;
            double cabeca = Sobe(Entre(0, 0.5, t)), cauda = Desce(Entre(0.15, 1, t));
            double dx = x1 - x0, dy = y1 - y0, comprimento = Math.Sqrt(dx * dx + dy * dy);
            double nx = -dy / comprimento, ny = dx / comprimento;
            for (double u = cauda; u <= cabeca; u += 0.5 / comprimento)
            {
                double ao = (cabeca - u) / Math.Max(0.001, cabeca - cauda);
                double g = grossura * Math.Sin(Math.PI * Math.Max(0.05, Math.Min(1, u))) * (1 - ao * 0.6);
                for (double o = -g; o <= g * 0.4; o += 0.5)
                {
                    int x = (int)(x0 + dx * u + nx * o), y = (int)(y0 + dy * u + ny * o);
                    double calor = (1 - ao) - Math.Abs(o) / Math.Max(1, g) * 0.4;
                    if (t > 0.55 && Ruido(x, y, 3) < (t - 0.55) * 2) continue;
                    Pixel(s, x, y, Rampa(calor, x, y));
                }
            }
        }

        // Dança das Lâminas: uma tempestade de cortes em ângulos diferentes, um atrás do outro, e um X final enorme
        static void Laminas(DesenhoEmPixels s, double t)
        {
            for (int k = 0; k < 8; k++)
            {
                double inicio = k * 0.07;
                double a = Ruido(k, 0, 13) * Math.PI;
                int cx = 56 + (int)((Ruido(k, 1, 13) - 0.5) * 30), cy = 56 + (int)((Ruido(k, 2, 13) - 0.5) * 30);
                int r = 26 + (int)(Ruido(k, 3, 13) * 16);
                CorteReto(s, Entre(inicio, inicio + 0.3, t), cx - (int)(Math.Cos(a) * r), cy - (int)(Math.Sin(a) * r), cx + (int)(Math.Cos(a) * r), cy + (int)(Math.Sin(a) * r), 3);
            }
            CorteReto(s, Entre(0.55, 0.95, t), 8, 104, 104, 8, 9);
            CorteReto(s, Entre(0.6, 1, t), 8, 8, 104, 104, 9);
            if (t > 0.62 && t < 0.98) Faisca(s, Entre(0.62, 0.98, t), 56, 56, 2);
        }

        // Gelo: estacas de cristal que rompem do chão em leque, com faces de luz e sombra, e se partem em lascas
        static void Gelo(DesenhoEmPixels s, double t)
        {
            double sobe = Sobe(Entre(0, 0.35, t)), quebra = Entre(0.65, 1, t);
            int baseY = 10;
            for (int k = 0; k < 7; k++)
            {
                int bx = 10 + k * 10;
                double alto = (18 + Ruido(k, 0, 2) * 36) * (1 - Math.Abs(k - 3) * 0.12) * sobe;
                double inclina = (k - 3) * 0.18;
                int larg = 4 + (k == 3 ? 2 : 0);
                for (int y = 0; y < alto; y++)
                {
                    double w = larg * (1 - y / Math.Max(1, alto));
                    int meio = (int)(bx + inclina * y);
                    for (int x = (int)(meio - w); x <= meio + w; x++)
                    {
                        if (quebra > 0 && Ruido(x, y, k) < quebra * 1.1) continue;
                        byte tom = x < meio - w * 0.3 ? Tons.BaseLuz : x > meio + w * 0.4 ? Tons.BaseSombra : Tons.Base;
                        if (x == meio && y > 2) tom = Tons.Branco;
                        Pixel(s, x, baseY + y, tom);
                    }
                }
                // reflexo que corre pela face clara do cristal
                if (quebra <= 0 && alto > 4)
                {
                    int ry = (int)(alto * ((t * 2.3 + k * 0.37) % 1));
                    Pixel(s, (int)(bx + inclina * ry) - 1, baseY + ry, Tons.Branco);
                    Pixel(s, (int)(bx + inclina * ry) - 2, baseY + ry - 1, Tons.Brilho);
                }
            }
            for (int i = 0; i < 14; i++)
            {
                double a = Ruido(i, 0, 4) * Math.PI;
                double d = quebra * (14 + Ruido(i, 1, 4) * 26);
                if (quebra <= 0 || quebra > 0.95) continue;
                int x = (int)(40 + Math.Cos(a) * d), y = (int)(baseY + 18 + Math.Sin(a) * d - quebra * quebra * 20);
                Pixel(s, x, y, Tons.Branco); Pixel(s, x + 1, y, Tons.BaseLuz);
            }
            if (t < 0.4)
            {
                double n = Entre(0, 0.4, t);
                s.Elipse(40, baseY, (float)(8 + n * 30), (float)(2 + n * 4), Tons.BaseLuz);
                s.Elipse(40, baseY, (float)(4 + n * 18), (float)(1 + n * 2), Tons.Branco);
            }
        }

        // Mandíbula: duas fileiras de presas fantasmas que se fecham com força e somem em lascas
        static void Mandibula(DesenhoEmPixels s, double t)
        {
            double fecha = t < 0.5 ? Desce(Entre(0, 0.5, t)) : 1;
            double some = Entre(0.6, 1, t);
            int abertura = (int)(26 * (1 - fecha));
            for (int dente = 0; dente < 6; dente++)
            {
                int x = 8 + dente * 9;
                for (int k = 0; k < 2; k++)
                {
                    int raiz = k == 0 ? 32 + abertura + 2 : 32 - abertura - 2, dir = k == 0 ? -1 : 1;
                    int alto = 10 + (dente == 1 || dente == 4 ? 5 : 0);
                    for (int i = 0; i < alto; i++)
                    {
                        int w = (int)Math.Round(3.5 * (1 - (double)i / alto));
                        for (int o = -w; o <= w; o++)
                        {
                            int px = x + o, py = raiz + dir * i;
                            if (Ruido(px, py, 6) < some) continue;
                            Pixel(s, px, py, o < 0 ? Tons.Branco : o == 0 ? Tons.Brilho : Tons.BaseLuz);
                        }
                    }
                    for (int o = -4; o <= 56; o++) if (Ruido(o, k, 7) > some) Pixel(s, 6 + o, raiz - dir, Tons.Base);
                }
            }
            if (t >= 0.45 && t < 0.8) Faisca(s, Entre(0.45, 0.8, t), 32, 32, 1.2);
        }

        // ---------- projéteis ----------

        // Flecha voando para a direita, com linhas de velocidade (laço de 2 quadros)
        static void Flecha(DesenhoEmPixels s, double t)
        {
            int y = 8, fase = t > 0.5 ? 1 : 0;
            s.Linha(10, y, 40, y, Tons.Segunda);
            s.Linha(10, y + 1, 40, y + 1, Tons.SegundaSombra);
            s.Poligono(Tons.BaseLuz, 40, y + 3, 46, y, 40, y - 2);
            s.Linha(40, y + 2, 45, y, Tons.Branco);
            s.Poligono(Tons.Base, 8, y + 4, 14, y + 1, 10, y + 1);
            s.Poligono(Tons.BaseSombra, 8, y - 3, 14, y, 10, y);
            for (int i = 0; i < 4; i++)
            {
                int ly = y - 5 + i * 3 + fase, lx = (int)(Ruido(i, fase, 2) * 6);
                s.Linha(lx, ly, lx + 6 + i, ly, Tons.Brilho);
            }
        }

        // Chuva de Flechas: um arco de flechas cai do céu em ondas, cravam no chão e levantam poeira
        static void ChuvaDeFlechas(DesenhoEmPixels s, double t)
        {
            for (int i = 0; i < 18; i++)
            {
                double inicio = Ruido(i, 0, 4) * 0.5;
                double queda = Entre(inicio, inicio + 0.3, t);
                if (queda <= 0) continue;
                int x = 10 + (int)(Ruido(i, 1, 4) * 92);
                int chao = 6 + (int)(Ruido(i, 2, 4) * 18);
                int y = (int)(s.Altura + 10 - Desce(queda) * (s.Altura + 10 - chao));
                bool cravou = queda >= 1;
                if (cravou && t > inicio + 0.75) continue;
                int dx = -4;
                s.Linha(x, y, x - dx, y + 18, Tons.Segunda);
                s.Poligono(Tons.BaseLuz, x - 2, y + 2, x, y - 3, x + 2, y + 2);
                Pixel(s, x, y - 2, Tons.Branco);
                s.Linha(x - dx - 2, y + 18, x - dx + 2, y + 15, Tons.Base);
                if (!cravou) s.Linha(x - dx, y + 20, x - dx * 2, y + 30, Tons.Brilho);
                else
                {
                    double p = Entre(inicio + 0.3, inicio + 0.6, t);
                    if (p < 1)
                    {
                        Pixel(s, x - 3 - (int)(p * 5), chao + (int)(p * 3), Tons.Segunda);
                        Pixel(s, x + 3 + (int)(p * 5), chao + (int)(p * 3), Tons.Segunda);
                        Pixel(s, x, chao + 1 + (int)(p * 5), Tons.Brilho);
                    }
                }
            }
        }

        // ---------- golpe final e monstro dourado ----------

        // O inimigo se desfaz em pixels: primeiro pisca em branco, depois cada pixel sobe e se espalha, cada vez mais
        // pontilhado, até sumir. O desenho entra pronto (o quadro que estava na tela) e as cores são as do monstro
        public static DesenhoEmPixels[] Desintegrar(DesenhoEmPixels d, int quadros)
        {
            int margem = 24;
            var r = new DesenhoEmPixels[quadros];
            for (int q = 0; q < quadros; q++)
            {
                var s = new DesenhoEmPixels(d.Largura + margem * 2, d.Altura + margem * 2);
                double t = quadros == 1 ? 1 : (double)q / (quadros - 1);
                for (int y = 0; y < d.Altura; y++)
                for (int x = 0; x < d.Largura; x++)
                {
                    byte tom = d.Em(x, y);
                    if (tom == Tons.Vazio) continue;
                    // quem está mais no alto começa a se soltar antes
                    double atraso = (1 - (double)y / d.Altura) * 0.35 + Ruido(x, y, 51) * 0.2;
                    double k = Math.Max(0, (t - atraso) / (1 - atraso));
                    if (k > 0 && Ruido(x, y, 52) < k * 1.1) continue;
                    double ang = Ruido(x, y, 53) * Math.PI;
                    int px = x + margem + (int)(Math.Cos(ang) * k * 18 + (x - d.Largura / 2.0) * k * 0.3);
                    int py = y + margem + (int)(k * k * 40 + Math.Sin(ang) * k * 8);
                    byte cor = q == 0 ? (Ruido(x, y, 54) < 0.35 ? Tons.Branco : tom) : k > 0.4 ? (Ruido(x, y, 55) < 0.5 ? Tons.Brilho : Tons.Branco) : tom;
                    Pixel(s, px, py, cor);
                }
                r[q] = s;
            }
            return r;
        }

        // Brilho do monstro dourado: estrelinhas que acendem e apagam em volta e um anel no chão
        static void Cintilar(DesenhoEmPixels s, double t)
        {
            int fase = (int)Math.Round(t * 5);
            for (int i = 0; i < 9; i++)
            {
                int ciclo = (fase + i * 2) % 6;
                if (ciclo > 3) continue;
                int x = 6 + (int)(Ruido(i, 0, 61) * 52), y = 8 + (int)(Ruido(i, 1, 61) * 52);
                Estrela(s, x, y, ciclo == 1 || ciclo == 2 ? 2 : 1, Tons.Brilho, Tons.Branco);
            }
            for (double a = 0; a < Math.PI * 2; a += 0.05)
                if (((int)(a * 20) + fase) % 3 != 0) Pixel(s, (int)(32 + Math.Cos(a) * 24), (int)(3 + Math.Sin(a) * 3), Tons.Brilho);
        }

        // ---------- status (laços que ficam no inimigo) ----------

        static void Bolhas(DesenhoEmPixels s, double t)
        {
            for (int i = 0; i < 7; i++)
            {
                double fase = (Ruido(i, 0, 3) + t) % 1;
                int x = 6 + (int)(Ruido(i, 1, 3) * 28) + (int)(Math.Sin(fase * 6 + i) * 2);
                int y = 4 + (int)(fase * 32);
                float r = (float)(1 + Ruido(i, 2, 3) * 2) * (fase > 0.85 ? 1.5f : 1);
                if (fase > 0.92) { Pixel(s, x - 2, y, Tons.BaseLuz); Pixel(s, x + 2, y, Tons.BaseLuz); continue; }
                s.Elipse(x, y, r, r, Tons.Base);
                Pixel(s, x - 1, y + 1, Tons.Branco);
            }
        }

        static void Gotas(DesenhoEmPixels s, double t)
        {
            for (int i = 0; i < 5; i++)
            {
                double fase = (Ruido(i, 0, 5) + t) % 1;
                int x = 6 + (int)(Ruido(i, 1, 5) * 28);
                int y = 34 - (int)(Desce(fase) * 30);
                if (fase > 0.9) { Pixel(s, x - 1, y, Tons.Base); Pixel(s, x + 1, y, Tons.Base); continue; }
                Pixel(s, x, y + 2, Tons.Base);
                s.Elipse(x, y, 1.5f, 1.5f, Tons.Base);
                Pixel(s, x, y, Tons.BaseLuz);
            }
        }

        static void Chamas(DesenhoEmPixels s, double t)
        {
            for (int k = 0; k < 4; k++)
            {
                int bx = 6 + k * 9;
                double fase = (t + k * 0.27) % 1;
                double alto = 10 + Math.Sin(fase * Math.PI * 2) * 4 + Ruido(k, 0, 9) * 6;
                for (int y = 0; y < alto; y++)
                {
                    double w = 4 * (1 - y / alto) * (y < 2 ? 0.7 : 1);
                    int meio = bx + (int)(Math.Sin(y * 0.6 + fase * 6.28) * 1.5);
                    for (int x = (int)(meio - w); x <= meio + w; x++)
                        Pixel(s, x, 2 + y, Rampa(1 - y / alto * 0.8 - Math.Abs(x - meio) / Math.Max(1, w) * 0.4, x, y));
                }
            }
            for (int i = 0; i < 3; i++)
            {
                double f = (t + i * 0.33) % 1;
                Pixel(s, 8 + i * 12, 14 + (int)(f * 22), Tons.Dourado);
            }
        }

        static void EstrelasGirando(DesenhoEmPixels s, double t)
        {
            for (int i = 0; i < 3; i++)
            {
                double a = t * Math.PI * 2 + i * Math.PI * 2 / 3;
                int x = (int)(24 + Math.Cos(a) * 18), y = (int)(12 + Math.Sin(a) * 6);
                bool frente = Math.Sin(a) < 0;
                Estrela(s, x, y, frente ? 3 : 2, frente ? Tons.Dourado : Tons.Base, Tons.Branco);
            }
        }

        static void Crosta(DesenhoEmPixels s, double t)
        {
            int brilho = (int)Math.Round(t * 3);
            for (int k = 0; k < 6; k++)
            {
                int bx = 4 + k * 8, alto = 8 + (int)(Ruido(k, 0, 2) * 14);
                for (int y = 0; y < alto; y++)
                {
                    double w = 3 * (1 - (double)y / alto);
                    for (int x = (int)(bx - w); x <= bx + w; x++)
                        Pixel(s, x, y, x < bx ? Tons.BaseLuz : x > bx ? Tons.BaseSombra : Tons.Base);
                }
                if (k == brilho || k == brilho + 3) { Pixel(s, bx, alto - 2, Tons.Branco); Pixel(s, bx - 1, alto - 4, Tons.Branco); }
            }
        }
    }
}
