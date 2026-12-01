using System;

namespace ALotOfDamage.Core
{
    // Objetos do cenário em pixel art (cenário HD-2D): desenhados por regra, com luz de cima e da esquerda,
    // pontilhado entre os tons e contorno escuro. Folhas e pedras usam Base; tronco, Segunda; cristal, Brilho.
    public static class DesenhosDoCenario
    {
        public const byte Vazio = Tons.Vazio, FolhaEscura = Tons.BaseSombra, Folha = Tons.Base, FolhaClara = Tons.BaseLuz,
            TroncoEscuro = Tons.SegundaSombra, Tronco = Tons.Segunda;
        public const int Variacoes = 3;

        // Todo objeto do cenário é sprite
        public static bool EhSprite(TipoDeItemDoCenario tipo) => true;

        // Quanto a copa balança com o vento, em pixels (pedras e ruínas não balançam)
        public static int Balanco(TipoDeItemDoCenario tipo) =>
            tipo == TipoDeItemDoCenario.Pedra || tipo == TipoDeItemDoCenario.Cristal || tipo == TipoDeItemDoCenario.Ruina ? 0 : 1;

        public static DesenhoEmPixels Criar(TipoDeItemDoCenario tipo, int variacao)
        {
            var sorteio = new Random(1000 + (int)tipo * 97 + variacao * 7);
            switch (tipo)
            {
                case TipoDeItemDoCenario.Arvore: return Arvore(sorteio);
                case TipoDeItemDoCenario.Pinheiro: return Pinheiro(sorteio);
                case TipoDeItemDoCenario.Arbusto: return Arbusto(sorteio);
                case TipoDeItemDoCenario.Grama: return Grama(sorteio);
                case TipoDeItemDoCenario.Pedra: return Pedra(sorteio);
                case TipoDeItemDoCenario.Cristal: return Cristal(sorteio);
                default: return Ruina(sorteio);
            }
        }

        static DesenhoEmPixels Arvore(Random r)
        {
            var d = new DesenhoEmPixels(32, 48);
            // o tronco entra na copa, para não sobrar vão entre os dois
            Tronco_(d, 16, 4, 24);
            r.Next(4);   // mantém o sorteio das copas igual ao de antes
            // copa: uma bolha grande e três menores em volta
            var copa = new bool[d.Largura, d.Altura];
            Bolha(copa, 16, 30, 11 + r.Next(2), 10);
            Bolha(copa, 9 + r.Next(3), 25 + r.Next(3), 6 + r.Next(2), 6);
            Bolha(copa, 22 + r.Next(3), 25 + r.Next(3), 6 + r.Next(2), 6);
            Bolha(copa, 15 + r.Next(4), 38 + r.Next(3), 7, 6);
            Folhagem(d, copa, 16, 31, 13);
            return d;
        }

        static DesenhoEmPixels Pinheiro(Random r)
        {
            var d = new DesenhoEmPixels(24, 48);
            Tronco_(d, 12, 3, 8);
            var copa = new bool[d.Largura, d.Altura];
            int base_ = 6, andares = 3 + r.Next(2);
            for (int a = 0; a < andares; a++)
            {
                int altura = 16 - a * 2, meia = 11 - a * 2 - r.Next(2);
                for (int y = 0; y < altura; y++)
                {
                    int w = meia * (altura - y) / altura;
                    for (int x = 12 - w; x <= 12 + w; x++)
                        if (x >= 0 && x < d.Largura && base_ + y < d.Altura - 1) copa[x, base_ + y] = true;
                }
                base_ += 10 - a;
            }
            Folhagem(d, copa, 12, 24, 16);
            return d;
        }

        static DesenhoEmPixels Arbusto(Random r)
        {
            var d = new DesenhoEmPixels(24, 16);
            var copa = new bool[d.Largura, d.Altura];
            Bolha(copa, 12, 5, 10, 9);
            Bolha(copa, 7 + r.Next(3), 7, 5, 6);
            Bolha(copa, 15 + r.Next(3), 8, 5, 6);
            Folhagem(d, copa, 12, 6, 10);
            return d;
        }

        static DesenhoEmPixels Grama(Random r)
        {
            var d = new DesenhoEmPixels(12, 10);
            int laminas = 4 + r.Next(3);
            for (int i = 0; i < laminas; i++)
            {
                int x = 2 + r.Next(8), altura = 4 + r.Next(5), lado = r.Next(3) - 1;
                for (int y = 0; y < altura; y++)
                {
                    int px = x + (y > altura / 2 ? lado : 0);
                    byte tom = y == altura - 1 ? FolhaClara : y < 2 ? FolhaEscura : Folha;
                    if (d.Em(px, y) != FolhaClara) d.Pintar(px, y, tom);
                }
            }
            return d;
        }

        static DesenhoEmPixels Pedra(Random r)
        {
            var d = new DesenhoEmPixels(24, 16);
            var forma = new bool[d.Largura, d.Altura];
            Bolha(forma, 11, 4, 9 + r.Next(2), 8);
            if (r.Next(2) == 0) Bolha(forma, 18, 2, 5, 4);
            Folhagem(d, forma, 11, 5, 9);
            d.Linha(8 + r.Next(4), 7, 11 + r.Next(3), 3, Tons.BaseSombra);
            return d;
        }

        static DesenhoEmPixels Cristal(Random r)
        {
            var d = new DesenhoEmPixels(20, 28);
            var base_ = new bool[d.Largura, d.Altura];
            Bolha(base_, 10, 1, 8, 4);
            Folhagem(d, base_, 10, 2, 8);
            // três pontas: a do meio mais alta
            Ponta(d, 10, 3, 3, 20 + r.Next(5));
            Ponta(d, 5, 2, 2, 11 + r.Next(4));
            Ponta(d, 15, 2, 2, 12 + r.Next(4));
            return d;
        }

        static void Ponta(DesenhoEmPixels d, int cx, int y0, int meia, int altura)
        {
            for (int y = 0; y < altura; y++)
            {
                int w = y < altura - meia ? meia : meia - (y - (altura - meia));
                for (int x = cx - w; x <= cx + w; x++)
                {
                    byte tom = x < cx ? Tons.Brilho : x == cx ? Tons.Branco : Tons.Segunda;
                    d.Pintar(x, y0 + y, tom);
                }
            }
        }

        // Pilar quebrado com base larga e pedaços caídos
        static DesenhoEmPixels Ruina(Random r)
        {
            var d = new DesenhoEmPixels(24, 40);
            int altura = 18 + r.Next(16);
            d.Retangulo(3, 0, 20, 3, Tons.Base);
            d.Retangulo(6, 4, 17, altura, Tons.Base);
            for (int x = 6; x <= 17; x++)
            {
                int quebra = altura + 1 + (int)(3 * Math.Abs(Math.Sin(x * 1.7 + r.Next(3))));
                d.Retangulo(x, altura, x, Math.Min(d.Altura - 2, quebra), Tons.Base);
            }
            // caneluras e sombra do lado direito
            for (int x = 8; x <= 16; x += 3) d.Retangulo(x, 5, x, altura - 1, Tons.BaseSombra);
            d.Trocar(15, 0, 23, d.Altura - 1, Tons.Base, Tons.BaseSombra);
            d.Retangulo(3, 3, 20, 3, Tons.BaseLuz);
            if (r.Next(3) > 0) d.Retangulo(19 + r.Next(2), 0, 22, 2, Tons.BaseSombra);
            d.Contornar();
            return d;
        }

        // Pontos de coleta: Base é a cor do recurso (folha, chapéu, minério); Segunda é a haste ou a rocha
        public static DesenhoEmPixels Recurso(FormaDoRecurso forma)
        {
            if (forma == FormaDoRecurso.Veio) return Veio();
            var d = new DesenhoEmPixels(20, 16);
            switch (forma)
            {
                case FormaDoRecurso.Erva:
                    for (int i = 0; i < 7; i++)
                    {
                        int x = 3 + i * 2, h = 6 + (i * 5) % 5;
                        d.Linha(x, 0, x + (i % 3) - 1, h, Tons.Base);
                    }
                    d.Elipse(6, 8, 1.5f, 1.5f, Tons.Branco);
                    d.Elipse(13, 10, 1.5f, 1.5f, Tons.Branco);
                    d.Trocar(0, 0, 19, 2, Tons.Base, Tons.BaseSombra);
                    break;
                case FormaDoRecurso.Cogumelo:
                    foreach (var (x, h, rx) in new[] { (6, 5, 4f), (13, 8, 5f) })
                    {
                        d.Retangulo(x - 1, 0, x, h, Tons.Segunda);
                        d.Elipse(x, h + 1, rx, 2.5f, Tons.Base);
                        d.Pintar(x - 2, h + 2, Tons.Branco);
                        d.Pintar(x + 1, h + 1, Tons.Branco);
                    }
                    d.Trocar(11, 0, 19, 15, Tons.Base, Tons.BaseSombra);
                    break;
                default:
                    d.Elipse(10, 2, 9, 4, Tons.Segunda);
                    d.Trocar(12, 0, 19, 15, Tons.Segunda, Tons.SegundaSombra);
                    Ponta(d, 9, 3, 2, 9);
                    Ponta(d, 14, 2, 1, 6);
                    d.Trocar(0, 0, 19, 15, Tons.Brilho, Tons.Base);
                    break;
            }
            d.Contornar();
            return d;
        }

        // Veio de mineração: rocha grande em blocos, luz em cima à esquerda, filões da cor do material e cristais brotando
        static DesenhoEmPixels Veio()
        {
            var d = new DesenhoEmPixels(28, 22);
            d.Elipse(14, 7, 13, 7, Tons.Segunda);
            d.Elipse(11, 12, 8, 7, Tons.Segunda);
            d.Elipse(19, 10, 6, 6, Tons.Segunda);
            d.Trocar(16, 0, 27, 21, Tons.Segunda, Tons.SegundaSombra);
            for (int y = 1; y < 20; y += 2) d.Pintar(16 + (y % 4 == 1 ? 0 : 1), y, Tons.SegundaSombra);   // pontilhado na divisa
            d.Linha(5, 15, 10, 18, Tons.Branco);                                                         // aresta de luz
            d.Linha(4, 4, 12, 11, Tons.Base, 2);                                                         // filões
            d.Linha(12, 11, 20, 8, Tons.Base);
            d.Linha(9, 3, 14, 6, Tons.BaseSombra);
            Ponta(d, 9, 15, 2, 5);
            Ponta(d, 20, 13, 1, 4);
            d.Pintar(8, 18, Tons.Brilho);
            d.Pintar(20, 16, Tons.Brilho);
            d.Contornar();
            return d;
        }

        static void Tronco_(DesenhoEmPixels d, int centro, int largura, int topo)
        {
            for (int y = 0; y < topo; y++)
            for (int x = centro - largura / 2; x < centro - largura / 2 + largura; x++)
                d.Pintar(x, y, x < centro ? Tronco : TroncoEscuro);
        }

        static void Bolha(bool[,] copa, int cx, int cy, int rx, int ry)
        {
            for (int y = cy - ry; y <= cy + ry; y++)
            for (int x = cx - rx; x <= cx + rx; x++)
            {
                if (x < 0 || y < 0 || x >= copa.GetLength(0) || y >= copa.GetLength(1)) continue;
                double dx = (x - cx) / (double)rx, dy = (y - cy) / (double)ry;
                if (dx * dx + dy * dy <= 1) copa[x, y] = true;
            }
        }

        // Tom pela distância a um brilho no alto à esquerda da copa, com pontilhado em xadrez na passagem entre
        // tons; a borda fica com o tom escuro, como contorno
        static void Folhagem(DesenhoEmPixels d, bool[,] copa, int cx, int cy, int raio)
        {
            int largura = copa.GetLength(0), altura = copa.GetLength(1);
            bool Tem(int x, int y) => x >= 0 && y >= 0 && x < largura && y < altura && copa[x, y];
            for (int y = 0; y < altura; y++)
            for (int x = 0; x < largura; x++)
            {
                if (!copa[x, y]) continue;
                bool borda = !Tem(x - 1, y) || !Tem(x + 1, y) || !Tem(x, y + 1) || x == largura - 1 || y == altura - 1;
                if (borda) { d.Pintar(x, y, FolhaEscura); continue; }
                double dx = x - (cx - raio * 0.4), dy = y - (cy + raio * 0.4);
                double distancia = Math.Sqrt(dx * dx + dy * dy) / raio;
                bool xadrez = ((x + y) & 1) == 0;
                byte tom = distancia < 0.45 || (distancia < 0.6 && xadrez) ? FolhaClara
                    : distancia > 1.35 || (distancia > 1.2 && xadrez) ? FolhaEscura
                    : Folha;
                d.Pintar(x, y, tom);
            }
        }
    }
}
