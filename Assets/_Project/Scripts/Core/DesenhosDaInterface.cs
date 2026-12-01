using System;

namespace ALotOfDamage.Core
{
    // Barra de combate desenhada como uma peça só, no mesmo grão dos personagens: placa de ferro gravada com frisos
    // e debrum dourado, casas fundas, joia no centro, brasão de espadas cruzadas, e nas pontas os orbes presos por
    // garras, com coroa, asas de penas douradas e uma plaqueta para o número.
    // Tons: Base* = ferro, Segunda* = bronze, Dourado/Brilho = ouro, Arma/ArmaLuz = rubi, Pele* = fundo das casas.
    public static class DesenhosDaInterface
    {
        public const int Largura = 440, Altura = 80;
        public const int OrbeEsquerdoX = 48, OrbeDireitoX = 392, OrbeY = 44, RaioDoVidro = 22;
        public const int CasaY = 17, LadoDaCasa = 24, PlaquetaY = 6;
        // canto de baixo à esquerda do fundo de cada casa: cinco habilidades, depois Z e X
        public static readonly int[] CasasX = { 82, 111, 140, 169, 198, 252, 281 };
        const int CristaX = 238, PlacaDe = 74, PlacaAte = 366, PlacaBaixo = 9, PlacaCima = 49, MeioDaPlaca = 29;

        public static DesenhoEmPixels Barra()
        {
            var s = new DesenhoEmPixels(Largura, Altura);
            Asas(s, OrbeEsquerdoX, -1);
            Asas(s, OrbeDireitoX, 1);
            Placa(s);
            foreach (int x in CasasX) Casa(s, x);
            Crista(s);
            Joia(s, 326, MeioDaPlaca);
            Joia(s, 348, MeioDaPlaca);
            Pedestal(s, OrbeEsquerdoX);
            Pedestal(s, OrbeDireitoX);
            Engaste(s, OrbeEsquerdoX);
            Engaste(s, OrbeDireitoX);
            s.Contornar();
            return s;
        }

        static void Placa(DesenhoEmPixels s)
        {
            s.Retangulo(PlacaDe, PlacaBaixo, PlacaAte, PlacaCima, Tons.Base);
            // debrum dourado em cima e embaixo, com luz na borda de cima de cada um
            s.Retangulo(PlacaDe, PlacaCima - 2, PlacaAte, PlacaCima, Tons.Dourado);
            s.Linha(PlacaDe, PlacaCima, PlacaAte, PlacaCima, Tons.Brilho);
            s.Linha(PlacaDe, PlacaCima - 2, PlacaAte, PlacaCima - 2, Tons.SegundaSombra);
            s.Retangulo(PlacaDe, PlacaBaixo, PlacaAte, PlacaBaixo + 2, Tons.Dourado);
            s.Linha(PlacaDe, PlacaBaixo + 2, PlacaAte, PlacaBaixo + 2, Tons.Brilho);
            s.Linha(PlacaDe, PlacaBaixo, PlacaAte, PlacaBaixo, Tons.SegundaSombra);
            // ferro: sombra sob o debrum de cima, luz sobre o de baixo
            s.Linha(PlacaDe, PlacaCima - 3, PlacaAte, PlacaCima - 3, Tons.BaseSombra);
            s.Linha(PlacaDe, PlacaBaixo + 3, PlacaAte, PlacaBaixo + 3, Tons.BaseLuz);

            // friso gravado em onda, com pontos nas cristas
            int[] onda = { 0, 2, 3, 3, 2, 0, -2, -3, -3, -2 };
            for (int x = PlacaDe + 2; x < PlacaAte - 2; x++)
            {
                int y = MeioDaPlaca + onda[(x - PlacaDe) % onda.Length];
                s.Pintar(x, y, Tons.BaseLuz);
                s.Pintar(x, y - 1, Tons.BaseSombra);
                if ((x - PlacaDe) % onda.Length == 2) { s.Pintar(x, y + 4, Tons.BaseLuz); s.Pintar(x, y + 3, Tons.BaseSombra); }
                if ((x - PlacaDe) % onda.Length == 7) { s.Pintar(x, y - 4, Tons.BaseLuz); s.Pintar(x, y - 5, Tons.BaseSombra); }
            }
            // rebites no debrum
            for (int x = PlacaDe + 6; x < PlacaAte - 4; x += 14)
            {
                s.Pintar(x, PlacaCima - 1, Tons.Brilho); s.Pintar(x + 1, PlacaCima - 1, Tons.SegundaSombra);
                s.Pintar(x, PlacaBaixo + 1, Tons.Brilho); s.Pintar(x + 1, PlacaBaixo + 1, Tons.SegundaSombra);
            }
        }

        // Casa funda: aro de bronze chanfrado (luz em cima e à esquerda), fundo escuro com sombra interna
        static void Casa(DesenhoEmPixels s, int x)
        {
            int y = CasaY, n = LadoDaCasa;
            s.Retangulo(x - 3, y - 3, x + n + 2, y + n + 2, Tons.Contorno);
            s.Retangulo(x - 2, y - 2, x + n + 1, y + n + 1, Tons.Segunda);
            s.Linha(x - 2, y + n + 1, x + n + 1, y + n + 1, Tons.Brilho);
            s.Linha(x - 2, y - 2, x - 2, y + n + 1, Tons.Dourado);
            s.Linha(x - 2, y - 2, x + n + 1, y - 2, Tons.SegundaSombra);
            s.Linha(x + n + 1, y - 2, x + n + 1, y + n, Tons.SegundaSombra);
            s.Retangulo(x - 1, y - 1, x + n, y + n, Tons.Contorno);
            s.Retangulo(x, y, x + n - 1, y + n - 1, Tons.Pele);
            s.Linha(x, y + n - 1, x + n - 1, y + n - 1, Tons.PeleSombra);
            s.Linha(x, y + n - 2, x + n - 1, y + n - 2, Tons.PeleSombra);
            s.Linha(x, y, x, y + n - 1, Tons.PeleSombra);
            s.Pintar(x - 2, y + n + 1, Tons.Branco);
        }

        // Joia de rubi lapidada num engaste dourado em losango, que passa por cima do debrum
        static void Crista(DesenhoEmPixels s)
        {
            int x = CristaX, m = MeioDaPlaca;
            s.Poligono(Tons.Dourado, x, m - 25, x + 11, m, x, m + 25, x - 11, m);
            s.Linha(x - 11, m, x, m + 25, Tons.Brilho);
            s.Linha(x, m - 25, x + 11, m, Tons.SegundaSombra);
            s.Poligono(Tons.Contorno, x, m - 19, x + 7, m, x, m + 19, x - 7, m);
            s.Poligono(Tons.Arma, x, m - 17, x + 5, m, x, m + 17, x - 5, m);
            s.Poligono(Tons.ArmaLuz, x - 5, m, x, m + 17, x, m);
            s.Pintar(x - 2, m + 6, Tons.Branco);
            s.Pintar(x - 2, m + 5, Tons.Branco);
            // volutas dos lados
            s.Linha(x - 11, m, x - 15, m + 4, Tons.Dourado, 2);
            s.Linha(x + 11, m, x + 15, m - 4, Tons.Dourado, 2);
        }

        // Joia pequena engastada no ferro
        static void Joia(DesenhoEmPixels s, int cx, int cy)
        {
            s.Elipse(cx, cy, 4, 4, Tons.Contorno);
            s.Elipse(cx, cy, 3, 3, Tons.Dourado);
            s.Elipse(cx, cy, 2, 2, Tons.Arma);
            s.Pintar(cx - 1, cy + 1, Tons.ArmaLuz);
            s.Pintar(cx - 3, cy + 2, Tons.Brilho);
        }

        // Asa de penas largas: a de cima é a mais longa e sobe em curva, as de baixo ficam mais curtas e deitadas;
        // cada pena tem luz em cima, sombra embaixo e a ponta arredondada
        static void Asas(DesenhoEmPixels s, int cx, int lado)
        {
            double px0 = cx + lado * 20, py0 = OrbeY - 2;
            // do alto para baixo: cada pena nova cobre a raiz da anterior
            for (int k = 0; k < 5; k++)
            {
                double ang = (78 - k * 14) * Math.PI / 180;
                double comp = 22 + k * 3;
                double ux = Math.Cos(ang) * lado, uy = Math.Sin(ang);
                double nx = -uy, ny = ux * lado;   // normal para o lado de fora da curva
                double meio = comp * 0.62;
                int[] p =
                {
                    R(px0 - nx * 2), R(py0 - ny * 2),
                    R(px0 + ux * meio - nx * 3.5), R(py0 + uy * meio - ny * 3.5),
                    R(px0 + ux * comp - nx * 1), R(py0 + uy * comp - ny * 1),
                    R(px0 + ux * (comp + 1)), R(py0 + uy * (comp + 1)),
                    R(px0 + ux * comp + nx * 1.5), R(py0 + uy * comp + ny * 1.5),
                    R(px0 + ux * meio + nx * 3.5), R(py0 + uy * meio + ny * 3.5),
                    R(px0 + nx * 2), R(py0 + ny * 2),
                };
                s.Poligono(Tons.Contorno, p);
                // miolo um pixel para dentro, luz no lado de cima e nervura
                for (int q = 0; q < p.Length; q += 2) { p[q] = R(p[q] + (px0 + ux * meio - p[q]) * 0.25); p[q + 1] = R(p[q + 1] + (py0 + uy * meio - p[q + 1]) * 0.25); }
                s.Poligono(k % 2 == 0 ? Tons.Dourado : Tons.Segunda, p);
                s.Linha(R(px0 + ux * 3), R(py0 + uy * 3), R(px0 + ux * (comp - 2)), R(py0 + uy * (comp - 2)), k % 2 == 0 ? Tons.Brilho : Tons.Dourado);
            }
        }

        static int R(double v) => (int)Math.Round(v);

        // Degraus de bronze sob o orbe e a plaqueta escura do número
        static void Pedestal(DesenhoEmPixels s, int cx)
        {
            s.Poligono(Tons.Segunda, cx - 18, 12, cx + 18, 12, cx + 12, 22, cx - 12, 22);
            s.Linha(cx - 12, 22, cx + 12, 22, Tons.Brilho);
            s.Linha(cx - 18, 12, cx - 12, 22, Tons.Dourado);
            s.Retangulo(cx - 22, 0, cx + 22, 12, Tons.Contorno);
            s.Retangulo(cx - 21, 1, cx + 21, 11, Tons.Dourado);
            s.Linha(cx - 21, 11, cx + 21, 11, Tons.Brilho);
            s.Linha(cx - 21, 1, cx + 21, 1, Tons.SegundaSombra);
            s.Retangulo(cx - 19, 3, cx + 19, 9, Tons.Pele);
            s.Linha(cx - 19, 9, cx + 19, 9, Tons.PeleSombra);
        }

        // Aro grosso com luz vindo de cima à esquerda, vidro vazado, quatro garras segurando o orbe e coroa em cima
        static void Engaste(DesenhoEmPixels s, int cx)
        {
            int cy = OrbeY;
            Aro(s, cx, cy, RaioDoVidro + 0.5, 28.5);
            s.Elipse(cx, cy, RaioDoVidro + 0.5f, RaioDoVidro + 0.5f, Tons.Vazio);
            // cravos no aro
            for (int i = 0; i < 12; i++)
            {
                double a = i * Math.PI / 6;
                s.Pintar(cx + (int)Math.Round(Math.Cos(a) * 26.5), cy + (int)Math.Round(Math.Sin(a) * 26.5), Tons.Branco);
            }
            // garras nas diagonais, com a ponta por cima do vidro
            for (int i = 0; i < 4; i++)
            {
                double a = Math.PI / 4 + i * Math.PI / 2;
                double ux = Math.Cos(a), uy = Math.Sin(a);
                int bx = cx + (int)Math.Round(ux * 27), by = cy + (int)Math.Round(uy * 27);
                int px = cx + (int)Math.Round(ux * 17), py = cy + (int)Math.Round(uy * 17);
                int ox = (int)Math.Round(-uy * 4), oy = (int)Math.Round(ux * 4);
                s.Poligono(Tons.Dourado, bx + ox, by + oy, px, py, bx - ox, by - oy);
                s.Linha(bx + ox, by + oy, px, py, uy - ux > 0 ? Tons.Brilho : Tons.SegundaSombra);
                s.Pintar(px, py, Tons.Contorno);
            }
            // coroa de três pontas com uma joia
            s.Poligono(Tons.Dourado, cx - 10, cy + 26, cx - 8, cy + 33, cx - 4, cy + 29, cx, cy + 35, cx + 4, cy + 29, cx + 8, cy + 33, cx + 10, cy + 26);
            s.Linha(cx - 10, cy + 26, cx - 8, cy + 33, Tons.Brilho);
            s.Linha(cx - 4, cy + 29, cx, cy + 35, Tons.Brilho);
            s.Pintar(cx, cy + 29, Tons.Arma);
            s.Pintar(cx, cy + 30, Tons.ArmaLuz);
        }

        // Aro de metal chanfrado entre dois raios: contorno por fora e por dentro, ouro com luz em cima à esquerda
        // e um degrau de bronze virado para o centro
        static void Aro(DesenhoEmPixels s, int cx, int cy, double dentro, double fora)
        {
            int r = (int)Math.Ceiling(fora);
            for (int y = cy - r; y <= cy + r; y++)
            for (int x = cx - r; x <= cx + r; x++)
            {
                double dx = x - cx, dy = y - cy, d = Math.Sqrt(dx * dx + dy * dy);
                if (d > fora || d <= dentro) continue;
                double luz = (dy - dx) / (d * Math.Sqrt(2));
                double t = (d - dentro) / (fora - dentro);
                byte tom;
                if (t > 0.86) tom = Tons.Contorno;
                else if (t > 0.5) tom = luz > 0.3 ? Tons.Brilho : luz < -0.4 ? Tons.SegundaSombra : Tons.Dourado;
                else if (t > 0.36) tom = Tons.Contorno;
                else tom = luz > 0.2 ? Tons.Segunda : Tons.SegundaSombra;
                s.Pintar(x, y, tom);
            }
        }

        public const int LadoDoBotao = 35;

        // Botão redondo (Auto): aro dourado com cravos e miolo de ferro abaulado
        public static DesenhoEmPixels BotaoRedondo()
        {
            int c = LadoDoBotao / 2;
            var s = new DesenhoEmPixels(LadoDoBotao, LadoDoBotao);
            for (int y = 0; y < LadoDoBotao; y++)
            for (int x = 0; x < LadoDoBotao; x++)
            {
                double dx = x - c, dy = y - c, d = Math.Sqrt(dx * dx + dy * dy);
                if (d > 12.5) continue;
                double luz = (dy - dx) / 25 + 0.5 - d / 25;
                s.Pintar(x, y, luz > 0.55 ? Tons.BaseLuz : luz > 0.2 ? Tons.Base : Tons.BaseSombra);
            }
            Aro(s, c, c, 12.5, 17);
            for (int i = 0; i < 8; i++)
            {
                double a = i * Math.PI / 4;
                s.Pintar(c + (int)Math.Round(Math.Cos(a) * 15), c + (int)Math.Round(Math.Sin(a) * 15), Tons.Branco);
            }
            return s;
        }

        // Esfera de vidro do orbe em tons: o líquido é pintado pela cor do recurso
        public static DesenhoEmPixels Vidro()
        {
            int n = RaioDoVidro * 2 + 1, c = RaioDoVidro;
            var s = new DesenhoEmPixels(n, n);
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                double dx = x - c, dy = y - c, d = Math.Sqrt(dx * dx + dy * dy) / RaioDoVidro;
                if (d > 1) continue;
                // luz de cima à esquerda; bandas com pontilhado nas divisas
                double luz = 0.55 + (dy - dx) / (2.6 * RaioDoVidro) - d * 0.45;
                bool xadrez = ((x + y) & 1) == 0;
                byte tom = luz > 0.62 ? Tons.BaseLuz : luz > 0.56 ? (xadrez ? Tons.BaseLuz : Tons.Base)
                    : luz > 0.3 ? Tons.Base : luz > 0.24 ? (xadrez ? Tons.Base : Tons.BaseSombra) : Tons.BaseSombra;
                if (d > 0.93) tom = Tons.BaseSombra;
                s.Pintar(x, y, tom);
            }
            // reflexo da janela e brilho de borda embaixo à direita
            s.Poligono(Tons.Branco, c - 13, c + 6, c - 8, c + 13, c - 6, c + 11, c - 11, c + 5);
            s.Pintar(c - 14, c + 1, Tons.Brilho); s.Pintar(c - 14, c, Tons.Brilho);
            for (int i = -6; i <= 6; i++) s.Pintar(c + 6 + i, c - 17 + Math.Abs(i) / 2, Tons.Brilho);
            return s;
        }
    }
}
