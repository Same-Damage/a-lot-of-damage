using System;

namespace ALotOfDamage.Core
{
    // Peças e casas do xadrez da taverna, em pixel art de 16 × 16. Luz de cima à esquerda: cada linha da peça
    // tem o lado esquerdo claro e o direito em sombra, com pontilhado na divisa.
    // Tons: Base* = corpo da peça (marfim ou ébano, a cor vem de quem mostra), Dourado/Brilho = coroa e frisos,
    // Olho = joia, Arma/ArmaLuz = madeira da casa escura, Pele/PeleSombra = pedra da casa clara.
    public static class DesenhosDoXadrez
    {
        public const int Lado = 16;

        public static DesenhoEmPixels Peca(PecaDeXadrez p)
        {
            var d = new DesenhoEmPixels(Lado, Lado);
            if (p == PecaDeXadrez.Nada) return d;
            // pedestal comum: sapata larga, degrau e colarinho dourado
            d.Retangulo(3, 1, 12, 2, Tons.Base);
            d.Retangulo(4, 3, 11, 3, Tons.Base);
            switch (p)
            {
                case PecaDeXadrez.Peao:
                    d.Poligono(Tons.Base, 5, 4, 10, 4, 9, 7, 6, 7);
                    d.Retangulo(5, 8, 10, 8, Tons.Base);
                    d.Elipse(7.5f, 10.5f, 2.6f, 2.6f, Tons.Base);
                    break;
                case PecaDeXadrez.Torre:
                    d.Retangulo(5, 4, 10, 10, Tons.Base);
                    d.Retangulo(4, 11, 11, 13, Tons.Base);
                    d.Pintar(6, 13, Tons.Vazio); d.Pintar(9, 13, Tons.Vazio);
                    d.Linha(5, 11, 10, 11, Tons.Dourado);
                    // tijolos gravados
                    d.Linha(6, 7, 9, 7, Tons.BaseSombra);
                    d.Pintar(7, 8, Tons.BaseSombra); d.Pintar(8, 6, Tons.BaseSombra);
                    break;
                case PecaDeXadrez.Cavalo:
                    d.Poligono(Tons.Base, 5, 4, 11, 4, 11, 7, 12, 10, 11, 13, 9, 14, 7, 14, 4, 11, 4, 9, 6, 9, 7, 8, 5, 6);
                    // crina dourada pelas costas e o olho
                    d.Linha(11, 7, 12, 10, Tons.Dourado);
                    d.Linha(12, 10, 10, 13, Tons.Dourado);
                    d.Pintar(7, 12, Tons.Olho);
                    d.Pintar(4, 10, Tons.BaseSombra);
                    break;
                case PecaDeXadrez.Bispo:
                    d.Poligono(Tons.Base, 6, 4, 9, 4, 9, 6, 6, 6);
                    d.Retangulo(5, 7, 10, 7, Tons.Base);
                    d.Elipse(7.5f, 10.5f, 2.6f, 3.4f, Tons.Base);
                    d.Pintar(7, 14, Tons.Dourado); d.Pintar(8, 14, Tons.Dourado);
                    d.Linha(8, 9, 9, 11, Tons.Contorno);   // fenda da mitra
                    d.Linha(5, 7, 10, 7, Tons.Dourado);
                    break;
                case PecaDeXadrez.Dama:
                    d.Poligono(Tons.Base, 5, 4, 10, 4, 10, 6, 11, 11, 4, 11, 5, 6);
                    d.Retangulo(4, 11, 11, 12, Tons.Dourado);
                    for (int x = 4; x <= 11; x += 2) d.Pintar(x + (x > 7 ? 1 : 0), 13, Tons.Dourado);
                    d.Pintar(7, 14, Tons.Olho); d.Pintar(8, 14, Tons.Olho);
                    d.Pintar(7, 12, Tons.Olho);
                    break;
                case PecaDeXadrez.Rei:
                    d.Poligono(Tons.Base, 5, 4, 10, 4, 10, 6, 11, 9, 4, 9, 5, 6);
                    d.Retangulo(4, 9, 11, 11, Tons.Dourado);
                    d.Linha(5, 10, 10, 10, Tons.Base);
                    d.Retangulo(7, 12, 8, 15, Tons.Dourado);
                    d.Retangulo(5, 13, 10, 13, Tons.Dourado);
                    d.Pintar(7, 10, Tons.Olho); d.Pintar(8, 10, Tons.Olho);
                    d.Retangulo(0, 15, 15, 15, Tons.Vazio);
                    d.Retangulo(7, 15, 8, 15, Tons.Dourado);
                    break;
            }
            d.Linha(4, 3, 11, 3, Tons.Dourado);      // colarinho
            Sombrear(d);
            d.Contornar();
            return d;
        }

        // Em cada linha, as primeiras casas do corpo ficam na luz e as últimas na sombra
        static void Sombrear(DesenhoEmPixels d)
        {
            for (int y = 0; y < d.Altura; y++)
            {
                int min = -1, max = -1;
                for (int x = 0; x < d.Largura; x++)
                {
                    if (d.Em(x, y) == Tons.Vazio) continue;
                    if (min < 0) min = x;
                    max = x;
                }
                if (min < 0) continue;
                for (int x = min; x <= max; x++)
                {
                    byte t = d.Em(x, y);
                    if (t == Tons.Dourado)
                    {
                        if (x == min) d.Pintar(x, y, Tons.Brilho);
                        continue;
                    }
                    if (t != Tons.Base) continue;
                    int largura = max - min;
                    if (x == min || (x == min + 1 && largura >= 6)) d.Pintar(x, y, Tons.BaseLuz);
                    else if (x == max || (x == max - 1 && largura >= 4)) d.Pintar(x, y, Tons.BaseSombra);
                }
            }
        }

        // Casa do tabuleiro: escura em madeira com veios, clara em pedra polida com pintas; o veio muda com a casa
        public static DesenhoEmPixels Casa(bool clara, int indice)
        {
            var d = new DesenhoEmPixels(Lado, Lado);
            byte corpo = clara ? Tons.Pele : Tons.Arma, veio = clara ? Tons.PeleSombra : Tons.ArmaLuz;
            d.Retangulo(0, 0, Lado - 1, Lado - 1, corpo);
            var r = new Random(indice * 7919 + (clara ? 1 : 0));
            if (clara)
            {
                for (int i = 0; i < 6; i++) d.Pintar(r.Next(1, Lado - 1), r.Next(1, Lado - 1), veio);
            }
            else
            {
                for (int i = 0; i < 3; i++)
                {
                    int y = r.Next(2, Lado - 2), x0 = r.Next(0, 6), x1 = x0 + r.Next(5, 10);
                    d.Linha(x0, y, Math.Min(Lado - 1, x1), y, veio);
                }
            }
            return d;
        }

        // Moldura de madeira em volta do tabuleiro (9-slice), com cantos de ouro
        public const int LadoDaMoldura = 24, FatiaDaMoldura = 8;

        public static DesenhoEmPixels Moldura()
        {
            int n = LadoDaMoldura;
            var d = new DesenhoEmPixels(n, n);
            d.Retangulo(0, 0, n - 1, n - 1, Tons.Arma);
            for (int k = 0; k < 6; k++)
            {
                byte cima = k == 0 ? Tons.ArmaLuz : k == 5 ? Tons.Contorno : Tons.Arma;
                byte baixo = k == 0 ? Tons.Contorno : k == 5 ? Tons.ArmaLuz : Tons.BaseSombra;
                d.Linha(k, n - 1 - k, n - 1 - k, n - 1 - k, cima);
                d.Linha(k, k, k, n - 1 - k, cima);
                d.Linha(k, k, n - 1 - k, k, baixo);
                d.Linha(n - 1 - k, k, n - 1 - k, n - 2 - k, baixo);
            }
            d.Retangulo(6, 6, n - 7, n - 7, Tons.Vazio);
            foreach (var (cx, cy) in new[] { (2, 2), (n - 3, 2), (2, n - 3), (n - 3, n - 3) })
            {
                d.Retangulo(cx - 1, cy - 1, cx + 1, cy + 1, Tons.Dourado);
                d.Pintar(cx - 1, cy + 1, Tons.Brilho);
            }
            return d;
        }

        // Ponto de lance possível e anel de captura, desenhados por cima da casa
        public static DesenhoEmPixels Marca(bool captura)
        {
            var d = new DesenhoEmPixels(Lado, Lado);
            if (captura)
            {
                for (int k = 0; k < 2; k++)
                {
                    d.Linha(k, k, Lado - 1 - k, k, Tons.Contorno);
                    d.Linha(k, Lado - 1 - k, Lado - 1 - k, Lado - 1 - k, Tons.Contorno);
                    d.Linha(k, k, k, Lado - 1 - k, Tons.Contorno);
                    d.Linha(Lado - 1 - k, k, Lado - 1 - k, Lado - 1 - k, Tons.Contorno);
                }
            }
            else d.Elipse(7.5f, 7.5f, 2.6f, 2.6f, Tons.Contorno);
            return d;
        }
    }

    // Balão de fala sobre a cabeça: pergaminho com contorno escuro, luz em cima e sombra embaixo (9-slice) e o rabicho
    public static class DesenhosDoBalao
    {
        public const int Lado = 18, Fatia = 6, LarguraDoRabicho = 7, AlturaDoRabicho = 5;

        public static DesenhoEmPixels Balao()
        {
            var d = new DesenhoEmPixels(Lado, Lado);
            d.Retangulo(1, 1, Lado - 2, Lado - 2, Tons.Base);
            // cantos arredondados em degrau
            foreach (var (x, y) in new[] { (1, 1), (Lado - 2, 1), (1, Lado - 2), (Lado - 2, Lado - 2) }) d.Pintar(x, y, Tons.Vazio);
            d.Linha(2, Lado - 2, Lado - 3, Lado - 2, Tons.BaseLuz);
            d.Linha(1, 2, 1, Lado - 3, Tons.BaseLuz);
            d.Linha(2, 1, Lado - 3, 1, Tons.BaseSombra);
            d.Linha(Lado - 2, 2, Lado - 2, Lado - 3, Tons.BaseSombra);
            for (int x = 3; x < Lado - 3; x += 2) d.Pintar(x, 2, Tons.BaseSombra);
            d.Contornar();
            return d;
        }

        public static DesenhoEmPixels Rabicho()
        {
            var d = new DesenhoEmPixels(LarguraDoRabicho, AlturaDoRabicho + 1);
            d.Poligono(Tons.Base, 1, AlturaDoRabicho, 5, AlturaDoRabicho, 2, 1);
            d.Linha(3, AlturaDoRabicho - 1, 4, AlturaDoRabicho - 1, Tons.BaseSombra);
            d.Contornar();
            return d;
        }
    }

    // Quanto tempo o balão fica e como o texto quebra em linhas curtas
    public static class RegrasDoBalaoDeFala
    {
        public const int CaracteresPorLinha = 24, MaximoDeLinhas = 3;

        public static float Duracao(string texto) => Math.Min(9f, 3f + (texto?.Length ?? 0) * 0.06f);

        public static string Quebrar(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return "";
            var linhas = new System.Collections.Generic.List<string>();
            var atual = new System.Text.StringBuilder();
            foreach (var palavra in texto.Split(' '))
            {
                string p = palavra.Length > CaracteresPorLinha ? palavra.Substring(0, CaracteresPorLinha) : palavra;
                if (atual.Length > 0 && atual.Length + 1 + p.Length > CaracteresPorLinha)
                {
                    linhas.Add(atual.ToString());
                    atual.Clear();
                }
                if (atual.Length > 0) atual.Append(' ');
                atual.Append(p);
            }
            if (atual.Length > 0) linhas.Add(atual.ToString());
            if (linhas.Count > MaximoDeLinhas)
            {
                linhas.RemoveRange(MaximoDeLinhas, linhas.Count - MaximoDeLinhas);
                string ultima = linhas[MaximoDeLinhas - 1];
                linhas[MaximoDeLinhas - 1] = (ultima.Length > CaracteresPorLinha - 1 ? ultima.Substring(0, CaracteresPorLinha - 1) : ultima) + "…";
            }
            return string.Join("\n", linhas);
        }
    }
}
