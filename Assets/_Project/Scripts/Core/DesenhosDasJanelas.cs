using System;

namespace ALotOfDamage.Core
{
    // Peças das janelas do menu, no mesmo grão da barra de batalha: losango de ouro para o Poder e o ícone do detalhe,
    // moldura de bronze para os ícones dos cartões, encaixe de joia e o pedestal de pedra do herói.
    // Luz de cima à esquerda. Tons: Dourado/Brilho/Segunda* = ouro e bronze, Base* = pedra e ferro, Pele* = fundo escuro,
    // Arma/ArmaLuz = rubi.
    public static class DesenhosDasJanelas
    {
        public const int LadoDaMolduraDeJanela = 36, FatiaDaMolduraDeJanela = 13;
        public const int LadoDoLosango = 41, LadoDaMoldura = 38, LadoDoEncaixe = 15, LarguraDoPedestal = 112, AlturaDoPedestal = 30;

        // Moldura das janelas e modais (9-slice): contorno escuro, faixa de ouro de 4 pixels com bisel
        // (luz em cima e à esquerda), friso gravado, fio escuro por dentro, fundo de ameixa com a
        // sombra da borda em cima e, em cada canto, uma joia em losango presa por garras de ouro.
        // Tons: Dourado/Brilho/Segunda/SegundaSombra = ouro, Base* = fundo, Olho/Pele = joia, Branco = reflexo.
        // escolhida: ouro mais claro e fundo mais aceso, para o cartão selecionado.
        public static DesenhoEmPixels MolduraDeJanela(bool escolhida = false)
        {
            int n = LadoDaMolduraDeJanela;
            var s = new DesenhoEmPixels(n, n);
            int a = 1, b = n - 2;
            byte corpo = escolhida ? Tons.Brilho : Tons.Dourado, luz = escolhida ? Tons.Branco : Tons.Brilho;
            // fundo: sombra da borda logo abaixo do topo e à esquerda, depois o tom do fundo
            s.Retangulo(a, a, b, b, escolhida ? Tons.BaseLuz : Tons.Base);
            s.Linha(a + 6, b - 6, b - 6, b - 6, Tons.BaseSombra);
            s.Linha(a + 6, a + 6, a + 6, b - 6, Tons.BaseSombra);
            // faixa de ouro
            for (int k = 0; k < 4; k++)
            {
                byte cima = k == 0 ? luz : k == 3 ? Tons.Segunda : corpo;
                byte baixo = k == 0 ? Tons.SegundaSombra : k == 3 ? corpo : Tons.Segunda;
                s.Linha(a + k, b - k, b - k, b - k, cima);          // topo
                s.Linha(a + k, a + k, a + k, b - k, cima);          // esquerda
                s.Linha(a + k, a + k, b - k, a + k, baixo);         // baixo
                s.Linha(b - k, a + k, b - k, b - k - 1, baixo);     // direita
            }
            // friso gravado no meio da faixa (contínuo: as bordas esticam no 9-slice)
            s.Linha(a + 2, b - 2, b - 2, b - 2, Tons.Segunda);
            s.Linha(a + 2, a + 2, a + 2, b - 2, Tons.Segunda);
            s.Linha(a + 2, a + 2, b - 2, a + 2, Tons.SegundaSombra);
            s.Linha(b - 2, a + 2, b - 2, b - 2, Tons.SegundaSombra);
            // fio escuro entre o ouro e o fundo
            s.Linha(a + 4, b - 4, b - 4, b - 4, Tons.Contorno);
            s.Linha(a + 4, a + 4, a + 4, b - 4, Tons.Contorno);
            s.Linha(a + 4, a + 4, b - 4, a + 4, Tons.Contorno);
            s.Linha(b - 4, a + 4, b - 4, b - 4, Tons.Contorno);
            // joias nos cantos
            JoiaDoCanto(s, a + 4, b - 4, corpo, luz);
            JoiaDoCanto(s, b - 4, b - 4, corpo, luz);
            JoiaDoCanto(s, a + 4, a + 4, corpo, luz);
            JoiaDoCanto(s, b - 4, a + 4, corpo, luz);
            s.Contornar();
            return s;
        }

        // Losango de ouro de raio 4 com a joia no meio (lado claro em cima à esquerda) e garras nas quatro pontas
        static void JoiaDoCanto(DesenhoEmPixels s, int cx, int cy, byte corpo, byte luz)
        {
            for (int dy = -4; dy <= 4; dy++)
            for (int dx = -4; dx <= 4; dx++)
            {
                int d = Math.Abs(dx) + Math.Abs(dy);
                if (d > 4) continue;
                byte tom = d == 4 ? Tons.Contorno
                    : d == 3 ? (dx + dy > 0 ? luz : dx + dy < 0 ? Tons.SegundaSombra : corpo)
                    : d == 2 ? Tons.Pele
                    : (dx < 0 || dy > 0) ? Tons.Olho : Tons.Pele;
                s.Pintar(cx + dx, cy + dy, tom);
            }
            s.Pintar(cx - 1, cy + 1, Tons.Branco);
            // garras
            s.Pintar(cx, cy + 4, luz);
            s.Pintar(cx - 4, cy, luz);
            s.Pintar(cx + 4, cy, Tons.Segunda);
            s.Pintar(cx, cy - 4, Tons.Segunda);
        }

        // Losango de ouro com bisel, rubis nas pontas de cima e de baixo, volutas nos lados e o miolo escuro e fundo
        public static DesenhoEmPixels Losango()
        {
            int n = LadoDoLosango, c = n / 2;
            var s = new DesenhoEmPixels(n, n);
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                int dx = x - c, dy = y - c, d = Math.Abs(dx) + Math.Abs(dy);
                if (d > c - 1) continue;
                byte tom;
                if (d >= c - 6)
                {
                    // aro de ouro: luz nas faces de cima à esquerda, sombra nas de baixo à direita, pontilhado na divisa
                    bool luz = dy > 0 && dx <= 0, sombra = dy < 0 && dx >= 0;
                    bool divisa = (dy > 0 && dx > 0 && dx <= 2) || (dy < 0 && dx < 0 && dx >= -2);
                    tom = luz ? Tons.Brilho : sombra ? Tons.SegundaSombra : Tons.Dourado;
                    if (divisa && ((x + y) & 1) == 0) tom = dy > 0 ? Tons.Brilho : Tons.SegundaSombra;
                    if (d == c - 1) tom = sombra ? Tons.Segunda : luz ? Tons.Dourado : tom;
                    if (d == c - 6) tom = Tons.Contorno;               // fio escuro entre o aro e o miolo
                    if (d == c - 4) tom = luz ? Tons.Dourado : sombra ? Tons.Contorno : Tons.Segunda;   // friso gravado
                }
                else
                {
                    // miolo fundo: sombra do aro caindo em cima à esquerda
                    bool sombraDoAro = d >= c - 8 && dy >= 0 && dx <= 0;
                    tom = sombraDoAro ? Tons.PeleSombra : Tons.Pele;
                }
                s.Pintar(x, y, tom);
            }
            Rubi(s, c, n - 4);
            Rubi(s, c, 3);
            Voluta(s, 1, c, 1);
            Voluta(s, n - 2, c, -1);
            s.Contornar();
            return s;
        }

        static void Rubi(DesenhoEmPixels s, int cx, int cy)
        {
            s.Poligono(Tons.Contorno, cx, cy - 3, cx + 3, cy, cx, cy + 3, cx - 3, cy);
            s.Poligono(Tons.Arma, cx, cy - 2, cx + 2, cy, cx, cy + 2, cx - 2, cy);
            s.Pintar(cx - 1, cy, Tons.ArmaLuz);
            s.Pintar(cx, cy + 1, Tons.ArmaLuz);
            s.Pintar(cx - 1, cy + 1, Tons.Branco);
        }

        // Voluta pequena de ouro presa à ponta do lado
        static void Voluta(DesenhoEmPixels s, int x, int y, int lado)
        {
            s.Pintar(x, y, Tons.Dourado);
            s.Pintar(x, y + 1, Tons.Brilho);
            s.Pintar(x, y - 1, Tons.SegundaSombra);
            s.Pintar(x + lado, y + 2, Tons.Dourado);
            s.Pintar(x + lado, y - 2, Tons.Segunda);
        }

        // Moldura quadrada de bronze chanfrado, com cantos de ouro rebitados e o fundo escuro com sombra interna
        public static DesenhoEmPixels MolduraDeIcone()
        {
            int n = LadoDaMoldura;
            var s = new DesenhoEmPixels(n, n);
            int a = 1, b = n - 2;   // um pixel livre em volta para o contorno
            s.Retangulo(a, a, b, b, Tons.Segunda);
            // bisel: luz em cima e à esquerda, sombra embaixo e à direita, com a quina chanfrada
            for (int k = 0; k < 2; k++)
            {
                s.Linha(a + k, b - k, b - k, b - k, Tons.Brilho);
                s.Linha(a + k, a + k, a + k, b - k, Tons.Dourado);
                s.Linha(a + k, a + k, b - k, a + k, Tons.SegundaSombra);
                s.Linha(b - k, a + k, b - k, b - k - 1, Tons.SegundaSombra);
            }
            // fio gravado no meio da faixa
            s.Linha(a + 3, b - 3, b - 3, b - 3, Tons.SegundaSombra);
            s.Linha(a + 3, a + 3, a + 3, b - 3, Tons.SegundaSombra);
            // fundo escuro, com a sombra da moldura em cima e à esquerda
            int i0 = a + 5, i1 = b - 5;
            s.Retangulo(i0 - 1, i0 - 1, i1 + 1, i1 + 1, Tons.Contorno);
            s.Retangulo(i0, i0, i1, i1, Tons.Pele);
            s.Linha(i0, i1, i1, i1, Tons.PeleSombra);
            s.Linha(i0, i0, i0, i1, Tons.PeleSombra);
            for (int x = i0 + 1; x <= i1; x += 2) s.Pintar(x, i1 - 1, Tons.PeleSombra);
            // cantos de ouro com rebite
            Canto(s, a, a);
            Canto(s, b - 4, a);
            Canto(s, a, b - 4);
            Canto(s, b - 4, b - 4);
            s.Contornar();
            return s;
        }

        static void Canto(DesenhoEmPixels s, int x, int y)
        {
            s.Retangulo(x, y, x + 4, y + 4, Tons.Dourado);
            s.Linha(x, y + 4, x + 4, y + 4, Tons.Brilho);
            s.Linha(x + 4, y, x + 4, y + 3, Tons.SegundaSombra);
            s.Linha(x, y, x + 3, y, Tons.SegundaSombra);
            s.Pintar(x + 2, y + 2, Tons.Branco);
            s.Pintar(x + 3, y + 1, Tons.Segunda);
        }

        // Encaixe de joia vazio: aro de bronze e o buraco fundo
        public static DesenhoEmPixels Encaixe()
        {
            int n = LadoDoEncaixe;
            float c = (n - 1) / 2f;
            var s = new DesenhoEmPixels(n, n);
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = x - c, dy = y - c, d2 = dx * dx + dy * dy;
                if (d2 > 6.6f * 6.6f) continue;
                byte tom;
                if (d2 > 4.2f * 4.2f)
                    tom = dx - dy < -3 ? Tons.Brilho : dx - dy > 3 ? Tons.SegundaSombra : Tons.Segunda;
                else if (d2 > 3.4f * 3.4f) tom = Tons.Contorno;
                else tom = dx - dy < -1 ? Tons.PeleSombra : Tons.Pele;
                s.Pintar(x, y, tom);
            }
            s.Pintar((int)c + 2, (int)c - 1, Tons.BaseSombra);   // reflexo no fundo, do lado oposto à luz
            s.Contornar();
            return s;
        }

        // Pedestal redondo de pedra: tampo com borda de ouro gravada, laterais em blocos com juntas
        public static DesenhoEmPixels Pedestal()
        {
            int w = LarguraDoPedestal, h = AlturaDoPedestal;
            var s = new DesenhoEmPixels(w, h);
            float cx = (w - 1) / 2f, rx = cx - 1, ry = 8;
            float topo = h - 1 - ry - 1, baixo = ry - 2;

            // lateral: faixa entre as duas elipses, em blocos
            for (int y = (int)baixo; y <= (int)topo; y++)
            for (int x = 1; x < w - 1; x++)
            {
                float dx = (x - cx) / rx;
                if (dx * dx > 1) continue;
                bool junta = x % 14 == 0;
                bool clara = x < cx - rx * 0.3f;
                s.Pintar(x, y, junta ? Tons.Contorno : clara ? Tons.BaseLuz : x < cx + rx * 0.4f ? Tons.Base : Tons.BaseSombra);
            }
            // base arredondada
            s.Elipse(cx, baixo, rx, ry, Tons.BaseSombra);
            for (int x = 1; x < w - 1; x += 2) s.Pintar(x, (int)baixo - 1, Tons.Contorno);
            // tampo
            s.Elipse(cx, topo, rx, ry, Tons.Dourado);
            s.Elipse(cx, topo, rx - 2, ry - 1, Tons.Base);
            s.Elipse(cx - 6, topo + 1, rx - 14, ry - 3, Tons.BaseLuz);
            // pontilhado na divisa entre a pedra clara e a comum
            for (int y = (int)(topo - ry); y <= (int)(topo + ry); y++)
            for (int x = 1; x < w - 1; x++)
                if (s.Em(x, y) == Tons.BaseLuz && ((x + y) & 1) == 0 && (s.Em(x + 1, y) == Tons.Base || s.Em(x, y - 1) == Tons.Base || s.Em(x + 2, y) == Tons.Base))
                    s.Pintar(x, y, Tons.Base);
            // borda de ouro: luz atrás (em cima), sombra na frente
            for (int x = 1; x < w - 1; x++)
            for (int y = 0; y < h; y++)
                if (s.Em(x, y) == Tons.Dourado) s.Pintar(x, y, y > topo ? (x < cx ? Tons.Brilho : Tons.Dourado) : Tons.Segunda);
            // runas gravadas no tampo
            for (int k = -2; k <= 2; k++)
            {
                int x = (int)(cx + k * 16), y = (int)topo - 2 + Math.Abs(k);
                s.Pintar(x, y, Tons.BaseSombra);
                s.Pintar(x + 1, y + 1, Tons.BaseSombra);
                s.Pintar(x + 1, y, Tons.BaseLuz);
            }
            s.Contornar();
            return s;
        }
    }
}
