namespace ALotOfDamage.Core
{
    // Gosma, golem, dragão, espírito e aprendiz da arena
    public static partial class DesenhosDeBatalha
    {
        static DesenhoEmPixels Gosma(PoseDoSprite pose, int q)
        {
            var s = new DesenhoEmPixels(56, 44);
            bool golpe = pose == PoseDoSprite.Golpe, dano = pose == PoseDoSprite.Dano;
            float rx = 20, ry = 15, cx = 27;
            if (pose == PoseDoSprite.Parado && q == 1) { rx = 22; ry = 13; }
            if (pose == PoseDoSprite.Andar) { rx = q % 2 == 0 ? 23 : 18; ry = q % 2 == 0 ? 13 : 18; }
            if (golpe) { rx = q == 0 ? 24 : q == 1 ? 22 : 20; ry = q == 0 ? 10 : q == 1 ? 18 : 15; cx = q == 1 ? 31 : q == 2 ? 29 : 25; }
            if (dano) { rx = 23; ry = 12; cx = 25; }

            s.Elipse(cx, ry, rx, ry, Tons.Base);
            s.Elipse(cx, 3, rx + 2, 3, Tons.BaseSombra);
            s.Trocar((int)cx + 7, 0, 55, 43, Tons.Base, Tons.BaseSombra);
            s.Trocar(0, 0, 55, (int)(ry * 0.5f), Tons.Base, Tons.BaseSombra);
            // brilho de gelatina e bolhas por dentro
            s.Elipse(cx - rx * 0.45f, ry * 1.45f, 5, 3, Tons.BaseLuz);
            s.Elipse(cx - rx * 0.5f, ry * 1.55f, 2, 1, Tons.Branco);
            s.Elipse(cx - 9, 8 + q % 3, 2, 2, Tons.BaseLuz);
            s.Elipse(cx - 2, 5 + (q * 2) % 4, 1.5f, 1.5f, Tons.BaseLuz);

            int ey = (int)(ry * 1.15f), ex = (int)(cx + rx * 0.2f);
            for (int i = 0; i < 2; i++)
            {
                int x = ex + i * 9;
                if (dano) { s.Linha(x, ey, x + 4, ey, Tons.Contorno, 2); continue; }
                s.Elipse(x + 2, ey, 2.5f, 3.5f, Tons.Olho);
                s.Retangulo(x + 2, ey - 2, x + 3, ey, Tons.Contorno);
                s.Linha(x, ey + 5, x + 5, ey + (i == 0 ? 3 : 7), Tons.Contorno);
            }
            int boca = golpe && q == 1 ? 6 : 2;
            s.Poligono(Tons.Contorno, ex + 2, ey - 6, ex + 13, ey - 5, ex + 8, ey - 6 - boca);
            s.Pintar(ex + 4, ey - 7, Tons.Branco);
            s.Pintar(ex + 10, ey - 7, Tons.Branco);
            s.Contornar();
            return s;
        }

        static DesenhoEmPixels Golem(PoseDoSprite pose, int q)
        {
            var s = new DesenhoEmPixels(64, 80);
            bool golpe = pose == PoseDoSprite.Golpe, dano = pose == PoseDoSprite.Dano;
            int b = pose == PoseDoSprite.Andar ? q % 2 : pose == PoseDoSprite.Parado && q == 1 ? -1 : 0;
            int x = dano ? -3 : golpe && q == 1 ? 3 : 0;

            // braço de trás e pernas
            s.Poligono(Tons.SegundaSombra, 14 + x, 54 + b, 22 + x, 52 + b, 16 + x, 22 + b, 6 + x, 24 + b);
            s.Poligono(Tons.BaseSombra, 18, 24, 29, 24, 28, 0, 15, 0);
            s.Poligono(Tons.Base, 33, 24, 44, 24, 48, 0, 35, 0);

            // tronco em blocos, com rachaduras e núcleo aceso
            s.Poligono(Tons.Base, 18 + x, 22 + b, 12 + x, 52 + b, 24 + x, 62 + b, 46 + x, 60 + b, 52 + x, 48 + b, 44 + x, 22 + b);
            s.Poligono(Tons.BaseSombra, 18 + x, 22 + b, 12 + x, 52 + b, 24 + x, 40 + b, 28 + x, 22 + b);
            s.Poligono(Tons.BaseLuz, 36 + x, 58 + b, 46 + x, 59 + b, 50 + x, 48 + b, 42 + x, 50 + b);
            s.Linha(22 + x, 34 + b, 32 + x, 42 + b, Tons.SegundaSombra);
            s.Linha(40 + x, 28 + b, 36 + x, 36 + b, Tons.SegundaSombra);
            s.Poligono(Tons.Brilho, 35 + x, 49 + b, 40 + x, 43 + b, 35 + x, 37 + b, 30 + x, 43 + b);
            s.Linha(33 + x, 44 + b, 35 + x, 47 + b, Tons.Branco);
            s.Retangulo(18 + x, 22 + b, 44 + x, 26 + b, Tons.Segunda);

            // cabeça afundada nos ombros e cristais
            s.Poligono(Tons.Base, 30 + x, 60 + b, 31 + x, 72 + b, 44 + x, 72 + b, 48 + x, 64 + b, 44 + x, 59 + b);
            s.Retangulo(32 + x, 69 + b, 46 + x, 71 + b, Tons.Segunda);
            s.Retangulo(37 + x, 65 + b, 39 + x, 66 + b, dano ? Tons.Contorno : Tons.Olho);
            s.Retangulo(43 + x, 65 + b, 45 + x, 66 + b, dano ? Tons.Contorno : Tons.Olho);
            s.Poligono(Tons.Brilho, 15 + x, 54 + b, 11 + x, 68 + b, 21 + x, 59 + b);
            s.Poligono(Tons.Brilho, 21 + x, 60 + b, 21 + x, 75 + b, 28 + x, 62 + b);

            // braço da frente: pendurado, erguido ou esmagando
            int px = 52 + x, py = 18 + b;
            if (golpe && q == 0) { px = 48; py = 70; }
            if (golpe && q == 1) { px = 55; py = 9; }
            if (golpe && q == 2) { px = 54; py = 15; }
            s.Linha(43 + x, 53 + b, px - 3, py + 3, Tons.Segunda, 8);
            s.Elipse(44 + x, 54 + b, 8, 7, Tons.Segunda);
            s.Elipse(px, py, 8, 8, Tons.Base);
            s.Linha(px - 3, py + 3, px + 4, py + 3, Tons.BaseLuz, 2);
            s.Linha(px - 2, py - 3, px + 4, py - 3, Tons.BaseSombra);
            s.Contornar();
            return s;
        }

        static DesenhoEmPixels Dragao(PoseDoSprite pose, int q)
        {
            var s = new DesenhoEmPixels(52, 44);
            bool golpe = pose == PoseDoSprite.Golpe, dano = pose == PoseDoSprite.Dano;
            int batida = pose == PoseDoSprite.Andar ? q : pose == PoseDoSprite.Parado ? q * 2 : golpe ? 2 - q : 1;
            int asa = batida == 0 ? 14 : batida == 2 ? -6 : 5;
            int x = dano ? -2 : golpe && q == 1 ? 2 : 0, y = 17;

            s.Poligono(Tons.SegundaSombra, 24 + x, y + 3, 20 + x, y + 10 + asa, 32 + x, y + 7 + asa, 30 + x, y + 4);
            s.Linha(18 + x, y, 9, y - 5 + batida, Tons.Base, 4);
            s.Linha(9, y - 6 + batida, 3, y - 1 + batida, Tons.Base, 2);
            s.Poligono(Tons.Segunda, 4, y + batida, 1, y + 5 + batida, 7, y + 2 + batida);

            s.Elipse(24 + x, y, 9, 7, Tons.Base);
            s.Elipse(27 + x, y - 2, 6, 4, Tons.BaseLuz);
            for (int i = 0; i < 3; i++) s.Linha(23 + x + i * 3, y - 4, 25 + x + i * 3, y - 1, Tons.BaseSombra);
            for (int i = 0; i < 2; i++) s.Linha(21 + x + i * 7, y - 5, 23 + x + i * 7, y - 10, Tons.Dourado, 2);

            s.Linha(29 + x, y + 2, 34 + x, y + 10, Tons.Base, 5);
            int hx = 37 + x, hy = y + 10;
            s.Elipse(hx, hy, 5, 4.5f, Tons.Base);
            s.Poligono(Tons.Base, hx + 2, hy + 2, hx + 10, hy, hx + 10, hy - 2, hx + 2, hy - 2);
            s.Poligono(Tons.Segunda, hx - 1, hy + 3, hx - 10, hy + 9, hx - 3, hy);
            s.Linha(hx + 1, hy + 4, hx - 4, hy + 11, Tons.Dourado);
            if (dano) s.Linha(hx, hy + 1, hx + 3, hy + 1, Tons.Contorno);
            else s.Retangulo(hx + 1, hy, hx + 2, hy + 1, Tons.Olho);
            s.Pintar(hx + 8, hy - 3, Tons.Branco);

            // asa de membrana
            int py = y + 5 + asa;
            s.Poligono(Tons.Segunda, 26 + x, y + 3, 18 + x, py + 6, 5 + x, py + 2, 11 + x, py, 10 + x, py - 5, 17 + x, py - 4, 19 + x, y);
            s.Linha(26 + x, y + 3, 18 + x, py + 6, Tons.Dourado);
            s.Linha(18 + x, py + 5, 7 + x, py + 2, Tons.SegundaSombra);
            s.Linha(18 + x, py + 5, 12 + x, py - 4, Tons.SegundaSombra);
            s.Elipse(31 + x, y, 1.5f, 1.5f, Tons.Brilho);

            // sopro de fogo no golpe
            if (golpe && q == 1)
            {
                s.Poligono(Tons.Dourado, 46, hy - 3, 51, hy + 2, 50, hy - 3, 51, hy - 8);
                s.Linha(47, hy - 3, 50, hy - 3, Tons.Branco);
            }
            s.Contornar();
            return s;
        }

        static DesenhoEmPixels Espirito(PoseDoSprite pose, int q)
        {
            var s = new DesenhoEmPixels(36, 48);
            bool golpe = pose == PoseDoSprite.Golpe, dano = pose == PoseDoSprite.Dano;
            int sobe = pose == PoseDoSprite.Andar || pose == PoseDoSprite.Parado ? q % 2 : 0;
            int cresce = golpe ? (q == 1 ? 3 : q == 0 ? -2 : 0) : 0;
            int onda = q % 2 == 0 ? -2 : 2;
            int cx = 18 + (golpe && q == 1 ? 3 : dano ? -2 : 0), cy = 24 + sobe;

            // rastro e labaredas
            s.Poligono(Tons.Segunda, cx - 8, cy - 3, cx + 7, cy - 4, cx - 2 + onda, cy - 12, cx - 7 - onda, cy - 21, cx - 6 + onda, cy - 11);
            s.Poligono(Tons.Base, cx - 9 - cresce, cy, cx - 11, cy + 14 + onda, cx - 4, cy + 8, cx - 2 + onda, cy + 20, cx + 4, cy + 8, cx + 10, cy + 13 - onda, cx + 9 + cresce, cy);
            s.Elipse(cx, cy, 10 + cresce, 10 + cresce, Tons.Base);
            s.Elipse(cx - 1, cy - 1, 6, 6, Tons.BaseLuz);
            s.Elipse(cx - 1, cy - 5, 3, 3, Tons.Brilho);
            if (dano) s.Linha(cx - 1, cy + 2, cx + 7, cy + 2, Tons.Contorno);
            else
            {
                s.Retangulo(cx, cy + 1, cx + 1, cy + 4, Tons.Olho);
                s.Retangulo(cx + 5, cy + 1, cx + 6, cy + 4, Tons.Olho);
            }
            s.Contornar();
            // fagulhas em órbita
            for (int i = 0; i < 4; i++)
            {
                int fx = cx + (i % 2 == 0 ? -14 : 13) + (q + i) % 3, fy = cy - 12 + i * 7 + q % 2 * 2;
                s.Pintar(fx, fy, Tons.Brilho);
                s.Pintar(fx, fy + 1, Tons.Branco);
            }
            return s;
        }

        // Pessoa pequena, de capuz e varinha, com a joia da raridade
        static DesenhoEmPixels Aprendiz(PoseDoSprite pose, int q)
        {
            var s = new DesenhoEmPixels(36, 48);
            bool golpe = pose == PoseDoSprite.Golpe, dano = pose == PoseDoSprite.Dano;
            int b = pose == PoseDoSprite.Andar ? q % 2 : pose == PoseDoSprite.Parado && q == 1 ? -1 : 0;
            int x = dano ? -2 : golpe && q == 1 ? 2 : 0;
            int passo = pose == PoseDoSprite.Andar ? (q == 0 ? 2 : q == 2 ? -2 : 0) : 0;

            s.Poligono(Tons.SegundaSombra, 12 - passo, 0, 17 - passo, 0, 17, 12, 13, 12);
            s.Poligono(Tons.SegundaSombra, 20 + passo, 0, 26 + passo, 0, 22, 12, 18, 12);
            s.Poligono(Tons.Segunda, 12 + x, 9 + b, 15 + x, 24 + b, 23 + x, 24 + b, 26 + x, 9 + b);
            s.Linha(13 + x, 10 + b, 25 + x, 10 + b, Tons.Dourado);
            s.Linha(14 + x, 16 + b, 23 + x, 16 + b, Tons.SegundaSombra, 2);

            int cx = 19 + x, cy = 31 + b;
            s.Poligono(Tons.Base, cx - 6, cy + 5, cx - 13, cy + 11, cx - 8, cy - 6);
            s.Elipse(cx, cy + 1, 9, 9, Tons.Base);
            s.Elipse(cx + 2, cy - 1, 6, 6, Tons.Pele);
            s.Linha(cx - 3, cy + 4, cx + 7, cy + 4, Tons.BaseSombra, 2);
            if (dano) s.Linha(cx + 2, cy, cx + 6, cy, Tons.Contorno);
            else s.Retangulo(cx + 3, cy - 1, cx + 5, cy + 1, Tons.Olho);
            s.Elipse(21 + x, 21 + b, 2, 2, Tons.Brilho);

            int mx = golpe ? (q == 0 ? 25 : 28) : 27, my = golpe ? (q == 0 ? 30 : q == 1 ? 20 : 15) : 17 + b;
            s.Linha(21 + x, 22 + b, mx, my, Tons.Segunda, 3);
            s.Linha(mx + 1, my, mx + 5, my + (golpe && q == 1 ? 1 : 7), Tons.Dourado);
            s.Elipse(mx + 1, my - 1, 2, 2, Tons.Pele);
            s.Pintar(mx + 5, my + (golpe && q == 1 ? 2 : 8), Tons.Branco);
            s.Contornar();
            return s;
        }
    }
}
