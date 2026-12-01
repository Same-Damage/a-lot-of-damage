namespace ALotOfDamage.Core
{
    // Cenário da reprodução do duelo da arena: coliseu de pedra ao entardecer, com arquibancada cheia,
    // estandartes, tochas e a areia com o brasão no centro. Luz vindo de cima à esquerda.
    // Tons: Segunda = céu, Base = pedra, Pele = areia, Cabelo = estandarte, Olho = público, Brilho = fogo, Arma = ferro
    public static class DesenhosDaArena
    {
        public const int Largura = 236, Altura = 160;
        const int Muro = 72, TopoDoMuro = 128, Arcos = 9;

        public static DesenhoEmPixels Fundo()
        {
            var d = new DesenhoEmPixels(Largura, Altura);
            Ceu(d);
            Arquibancada(d);
            Areia(d);
            Mureta(d);
            return d;
        }

        static bool Pontilhado(int x, int y) => ((x + y) & 1) == 0;

        static void Ceu(DesenhoEmPixels d)
        {
            for (int y = TopoDoMuro; y < Altura; y++)
            for (int x = 0; x < Largura; x++)
            {
                // faixas do mais escuro (alto) para o mais claro (horizonte), com pontilhado nas divisas
                int faixa = (Altura - y) / 8;
                byte tom = faixa >= 3 ? Tons.Segunda : faixa == 2 ? (Pontilhado(x, y) ? Tons.Segunda : Tons.SegundaSombra) : Tons.SegundaSombra;
                if (faixa == 0 || y > Altura - 6) tom = Tons.Contorno;
                d.Pintar(x, y, tom);
            }
            // estrelas em posições fixas
            for (int i = 0; i < 26; i++)
            {
                int x = (i * 53 + 17) % Largura, y = Altura - 3 - (i * 29 % 22);
                d.Pintar(x, y, i % 5 == 0 ? Tons.Brilho : Tons.Branco);
            }
            d.Elipse(196, 150, 6, 6, Tons.Branco);
            d.Elipse(198, 151, 5, 5, Tons.Contorno);
        }

        static void Arquibancada(DesenhoEmPixels d)
        {
            // paredão de pedra com fiadas de blocos
            for (int y = Muro; y < TopoDoMuro; y++)
            for (int x = 0; x < Largura; x++)
            {
                bool junta = (y - Muro) % 7 == 0 || (x + ((y - Muro) / 7 % 2) * 6) % 12 == 0;
                d.Pintar(x, y, junta ? Tons.BaseSombra : Tons.Base);
            }
            // cornija no alto, com luz em cima e frisos dourados
            d.Retangulo(0, TopoDoMuro - 4, Largura - 1, TopoDoMuro, Tons.BaseLuz);
            d.Retangulo(0, TopoDoMuro - 5, Largura - 1, TopoDoMuro - 5, Tons.Contorno);
            for (int x = 2; x < Largura; x += 6) d.Pintar(x, TopoDoMuro - 2, Tons.Dourado);
            // ameias
            for (int x = 0; x < Largura; x += 10) d.Retangulo(x, TopoDoMuro + 1, x + 5, TopoDoMuro + 5, Tons.BaseLuz);

            int passo = Largura / Arcos;
            for (int i = 0; i < Arcos; i++)
            {
                int cx = i * passo + passo / 2;
                Arco(d, cx, Muro + 14, 9, 30);
                Pilar(d, i * passo, Muro + 4, TopoDoMuro - 6);
                if (i % 2 == 1) Estandarte(d, cx, TopoDoMuro - 6);
                else Tocha(d, i * passo + 1, Muro + 30);
            }
            Pilar(d, Largura - 3, Muro + 4, TopoDoMuro - 6);
        }

        static void Arco(DesenhoEmPixels d, int cx, int baseY, int raio, int altura)
        {
            // vão escuro com o público
            d.Retangulo(cx - raio, baseY, cx + raio, baseY + altura - raio, Tons.Contorno);
            d.Elipse(cx, baseY + altura - raio, raio, raio, Tons.Contorno);
            for (int fila = 0; fila < 3; fila++)
            for (int x = cx - raio + 2 + fila % 2 * 2; x <= cx + raio - 2; x += 4)
            {
                int y = baseY + 3 + fila * 7;
                d.Retangulo(x - 1, y, x + 1, y + 2, Tons.Olho);
                d.Pintar(x, y + 4, (x + fila) % 3 == 0 ? Tons.Cabelo : Tons.Pele);
                d.Pintar(x, y + 3, Tons.PeleSombra);
                if ((x * 7 + fila) % 11 == 0) d.Pintar(x + 1, y + 5, Tons.Pele);   // braço erguido
            }
            // aduelas: luz no lado esquerdo do arco, sombra no direito
            for (int a = -raio - 1; a <= raio + 1; a++)
            {
                int y = baseY + altura - raio + (int)System.Math.Round(System.Math.Sqrt(System.Math.Max(0, (raio + 1) * (raio + 1) - a * a)));
                d.Pintar(cx + a, y, a < 0 ? Tons.BaseLuz : Tons.BaseSombra);
            }
            d.Pintar(cx, baseY + altura + 1, Tons.Dourado);   // pedra-chave
        }

        static void Pilar(DesenhoEmPixels d, int x, int y0, int y1)
        {
            d.Retangulo(x, y0, x + 3, y1, Tons.Base);
            d.Retangulo(x, y0, x, y1, Tons.BaseLuz);
            d.Retangulo(x + 3, y0, x + 3, y1, Tons.BaseSombra);
            d.Retangulo(x - 1, y1 - 1, x + 4, y1, Tons.BaseLuz);
            d.Retangulo(x - 1, y0, x + 4, y0 + 1, Tons.BaseSombra);
        }

        static void Estandarte(DesenhoEmPixels d, int cx, int topo)
        {
            d.Retangulo(cx - 6, topo, cx + 6, topo, Tons.Arma);
            d.Retangulo(cx - 5, topo - 22, cx + 5, topo - 1, Tons.Cabelo);
            d.Retangulo(cx + 3, topo - 22, cx + 5, topo - 1, Tons.CabeloSombra);
            // ponta em V
            for (int i = 0; i < 5; i++) { d.Pintar(cx - 5 + i, topo - 23 - i, Tons.Cabelo); d.Pintar(cx + 5 - i, topo - 23 - i, Tons.CabeloSombra); }
            d.Retangulo(cx - 5, topo - 3, cx + 5, topo - 3, Tons.Dourado);
            // coroa partida bordada
            d.Retangulo(cx - 3, topo - 12, cx + 3, topo - 10, Tons.Dourado);
            d.Pintar(cx - 3, topo - 9, Tons.Dourado); d.Pintar(cx, topo - 8, Tons.Dourado); d.Pintar(cx + 3, topo - 9, Tons.Dourado);
            d.Pintar(cx + 1, topo - 11, Tons.CabeloSombra);
        }

        static void Tocha(DesenhoEmPixels d, int x, int y)
        {
            d.Retangulo(x, y, x + 2, y + 5, Tons.Arma);
            d.Retangulo(x - 1, y + 5, x + 3, y + 6, Tons.Arma);
            d.Elipse(x + 1, y + 10, 2.5f, 4, Tons.Brilho);
            d.Elipse(x + 1, y + 9, 1.2f, 2, Tons.Dourado);
            d.Pintar(x + 1, y + 8, Tons.Branco);
            // halo de luz na pedra
            for (int yy = y - 4; yy < y + 18; yy++)
            for (int xx = x - 6; xx < x + 9; xx++)
                if (d.Em(xx, yy) == Tons.Base && Pontilhado(xx, yy) && (xx - x - 1) * (xx - x - 1) + (yy - y - 9) * (yy - y - 9) < 60)
                    d.Pintar(xx, yy, Tons.BaseLuz);
        }

        static void Mureta(DesenhoEmPixels d)
        {
            // mureta entre a arquibancada e a areia, com friso dourado e rebites
            d.Retangulo(0, Muro - 8, Largura - 1, Muro + 3, Tons.BaseSombra);
            d.Retangulo(0, Muro + 2, Largura - 1, Muro + 3, Tons.BaseLuz);
            d.Retangulo(0, Muro - 3, Largura - 1, Muro - 3, Tons.Dourado);
            for (int x = 5; x < Largura; x += 14) d.Pintar(x, Muro - 6, Tons.ArmaLuz);
            d.Retangulo(0, Muro - 9, Largura - 1, Muro - 9, Tons.Contorno);
        }

        static void Areia(DesenhoEmPixels d)
        {
            for (int y = 0; y < Muro - 8; y++)
            for (int x = 0; x < Largura; x++)
            {
                // a areia escurece perto da mureta (sombra do muro) e tem grãos espalhados
                byte tom = y > Muro - 16 ? (Pontilhado(x, y) ? Tons.PeleSombra : Tons.Pele) : Tons.Pele;
                if (y > Muro - 12) tom = Tons.PeleSombra;
                if ((x * 31 + y * 17) % 23 == 0) tom = Tons.PeleSombra;
                if ((x * 13 + y * 29) % 97 == 0) tom = Tons.Branco;
                d.Pintar(x, y, tom);
            }
            // brasão no centro: anel dourado em perspectiva com a coroa partida
            int cx = Largura / 2, cy = 26;
            d.Elipse(cx, cy, 46, 15, Tons.Dourado);
            d.Elipse(cx, cy, 44, 13.5f, Tons.PeleSombra);
            d.Elipse(cx, cy, 40, 12, Tons.Pele);
            d.Elipse(cx, cy, 38, 11, Tons.Dourado);
            d.Elipse(cx, cy, 37, 10, Tons.Pele);
            d.Poligono(Tons.PeleSombra, cx - 14, cy - 3, cx + 14, cy - 3, cx + 14, cy + 2, cx + 7, cy + 6, cx, cy + 2, cx - 7, cy + 6, cx - 14, cy + 2);
            d.Linha(cx - 2, cy - 3, cx + 3, cy + 4, Tons.Pele);   // a rachadura da coroa
            // marcas de batalha e pedras soltas
            for (int i = 0; i < 14; i++)
            {
                int x = (i * 71 + 9) % Largura, y = 3 + (i * 37) % 40;
                if (System.Math.Abs(x - cx) < 48 && System.Math.Abs(y - cy) < 16) continue;
                d.Pintar(x, y, Tons.BaseSombra);
                d.Pintar(x + 1, y, Tons.Base);
                d.Pintar(x, y + 1, Tons.BaseLuz);
            }
        }
    }
}
