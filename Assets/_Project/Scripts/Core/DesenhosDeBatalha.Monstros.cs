using System;

namespace ALotOfDamage.Core
{
    // Monstros novos da arena, de lado e olhando para a direita, no dobro da resolução:
    // mortos-vivos (Esqueleto e Cavaleiro Morto), insetos (Besouro e Escorpião), plantas (Planta Carnívora e Espinheira)
    // e piratas fantasmas (Marujo e Capitão). Tons: Base = cor do monstro, Segunda = a mesma mais escura,
    // Arma = metal, Cabelo = folhas (plantas), Olho = brilho dos olhos, Dourado = enfeites, Branco = dentes e reflexos.
    public static partial class DesenhosDeBatalha
    {
        static DesenhoEmPixels MonstroNovo(FormaDoMonstro forma, PoseDoSprite pose, int q)
        {
            switch (forma)
            {
                case FormaDoMonstro.MortoVivo: return Esqueleto(pose, q, false);
                case FormaDoMonstro.CavaleiroMorto: return Esqueleto(pose, q, true);
                case FormaDoMonstro.Besouro: return Besouro(pose, q);
                case FormaDoMonstro.Escorpiao: return Escorpiao(pose, q);
                case FormaDoMonstro.Planta: return Planta(pose, q);
                case FormaDoMonstro.Espinheira: return Espinheira(pose, q);
                case FormaDoMonstro.Pirata: return Fantasma(pose, q, false);
                default: return Fantasma(pose, q, true);
            }
        }

        // Pose comum: quanto sobe (b), quanto avança (x) e o ângulo do braço/arma no golpe
        static (int b, int x, int passo, double braco) Pose(PoseDoSprite pose, int q)
        {
            switch (pose)
            {
                case PoseDoSprite.Parado: return (q == 1 ? -1 : 0, 0, 0, -0.9);
                case PoseDoSprite.Andar: return (q % 2, 0, q == 0 ? 3 : q == 2 ? -3 : 0, -0.9 + (q % 2) * 0.15);
                case PoseDoSprite.Golpe: return q == 0 ? (0, -2, 0, 1.9) : q == 1 ? (-1, 4, 2, -0.2) : (0, 2, 1, -0.6);
                default: return (0, -3, 0, -1.2);
            }
        }

        static (int x, int y) Ponta(int x, int y, double angulo, double comprimento) =>
            ((int)Math.Round(x + Math.Cos(angulo) * comprimento), (int)Math.Round(y + Math.Sin(angulo) * comprimento));

        // ---------- mortos-vivos ----------

        static DesenhoEmPixels Esqueleto(PoseDoSprite pose, int q, bool cavaleiro)
        {
            var s = new DesenhoEmPixels(cavaleiro ? 72 : 60, cavaleiro ? 80 : 68);
            var (b, x, passo, braco) = Pose(pose, q);
            bool dano = pose == PoseDoSprite.Dano;
            int cx = (cavaleiro ? 32 : 26) + x, quadril = (cavaleiro ? 24 : 21) + b;
            int ombro = quadril + (cavaleiro ? 20 : 17);

            // capa rasgada atrás (cavaleiro)
            if (cavaleiro)
            {
                s.Poligono(Tons.SegundaSombra, cx - 4, ombro + 2, cx - 16, 6 + b, cx - 13, 10 + b, cx - 10, 4 + b, cx - 7, 9, cx - 3, 3 + b, cx + 2, ombro - 4);
                s.Linha(cx - 8, ombro - 2, cx - 12, 12 + b, Tons.Segunda);
            }

            // braço de trás (com escudo no cavaleiro)
            var (mx, my) = Ponta(cx - 3, ombro - 1, -1.9 - passo * 0.05, cavaleiro ? 14 : 12);
            s.Linha(cx - 3, ombro - 1, mx, my, Tons.BaseSombra, 2);
            if (cavaleiro)
            {
                s.Elipse(mx - 1, my + 4, 7, 9, Tons.Arma);
                s.Elipse(mx - 2, my + 5, 5, 7, Tons.Segunda);
                s.Linha(mx - 6, my + 4, mx + 4, my + 4, Tons.Dourado);
                s.Linha(mx - 1, my - 4, mx - 1, my + 12, Tons.Dourado);
                s.Pintar(mx - 1, my + 4, Tons.Olho);
            }

            // pernas: ossos com joelho e pé
            for (int k = 0; k < 2; k++)
            {
                int lado = k == 0 ? -1 : 1, p = passo * lado;
                byte tom = k == 0 ? Tons.BaseSombra : Tons.Base;
                int joelhoX = cx + lado * 2 + p / 2 + 1, joelhoY = quadril / 2 + 1;
                s.Linha(cx + lado * 2, quadril - 2, joelhoX, joelhoY, tom, 2);
                s.Linha(joelhoX, joelhoY, cx + lado * 2 + p, 2, tom, 2);
                s.Retangulo(cx + lado * 2 + p - 1, 0, cx + lado * 2 + p + 4, 1, tom);
                s.Elipse(joelhoX, joelhoY, 1.5f, 1.5f, Tons.BaseLuz);
                if (cavaleiro) s.Retangulo(cx + lado * 2 + p - 2, 0, cx + lado * 2 + p + 4, 6, k == 0 ? Tons.Segunda : Tons.Arma);
            }

            // bacia, coluna e costelas (no cavaleiro, peitoral amassado)
            s.Elipse(cx, quadril, 5, 3, Tons.Base);
            s.Elipse(cx, quadril, 2, 1.5f, Tons.Contorno);
            for (int y = quadril + 2; y < ombro - 8; y += 3) s.Retangulo(cx - 1, y, cx + 1, y + 1, Tons.Base);
            if (cavaleiro)
            {
                s.Poligono(Tons.Arma, cx - 9, ombro + 2, cx + 10, ombro + 2, cx + 8, ombro - 14, cx - 6, ombro - 15);
                s.Poligono(Tons.ArmaLuz, cx - 7, ombro + 1, cx + 1, ombro + 1, cx - 1, ombro - 13, cx - 5, ombro - 13);
                s.Linha(cx + 3, ombro - 3, cx + 6, ombro - 9, Tons.Contorno);
                s.Linha(cx - 9, ombro - 15, cx + 8, ombro - 15, Tons.Dourado);
                s.Elipse(cx - 7, ombro + 1, 5, 4, Tons.Arma);
                s.Linha(cx - 11, ombro + 2, cx - 3, ombro + 4, Tons.ArmaLuz);
            }
            else
            {
                s.Elipse(cx + 1, ombro - 5, 7, 6.5f, Tons.Base);
                s.Elipse(cx + 2, ombro - 5, 4, 4, Tons.Contorno);
                for (int i = 0; i < 4; i++)
                {
                    int ry = ombro - 9 + i * 3;
                    s.Linha(cx - 5, ry, cx + 7 - Math.Abs(i - 1), ry, i % 2 == 0 ? Tons.BaseLuz : Tons.Base);
                }
                s.Linha(cx - 6, ombro - 9, cx - 6, ombro - 1, Tons.BaseSombra);
            }

            // crânio: maxilar que bate, órbitas com brasa
            int hx = cx + 4, hy = ombro + (cavaleiro ? 7 : 6) + (dano ? -1 : 0);
            bool boca = pose == PoseDoSprite.Golpe && q == 1 || pose == PoseDoSprite.Parado && q == 1;
            s.Elipse(hx, hy + 1, 6, 6, Tons.Base);
            s.Elipse(hx - 1, hy + 3, 4, 3, Tons.BaseLuz);
            s.Retangulo(hx - 1, hy - 7 - (boca ? 2 : 0), hx + 5, hy - 4 - (boca ? 2 : 0), Tons.Base);
            for (int i = 0; i < 3; i++) s.Pintar(hx + i * 2, hy - 4 - (boca ? 2 : 0), Tons.Contorno);
            s.Retangulo(hx + 1, hy - 4, hx + 6, hy - 3, boca ? Tons.Contorno : Tons.Base);
            s.Elipse(hx + 3, hy + 1, 2, 2, Tons.Contorno);
            if (!dano) { s.Pintar(hx + 3, hy + 1, Tons.Olho); s.Pintar(hx + 4, hy + 2, Tons.Brilho); }
            s.Pintar(hx + 6, hy - 1, Tons.Contorno);
            if (cavaleiro)
            {
                // elmo amassado com crista
                s.Poligono(Tons.Arma, hx - 7, hy - 2, hx - 7, hy + 7, hx - 2, hy + 10, hx + 6, hy + 9, hx + 8, hy + 4, hx + 8, hy - 2);
                s.Poligono(Tons.ArmaLuz, hx - 6, hy + 2, hx - 6, hy + 7, hx - 2, hy + 9, hx + 1, hy + 8);
                s.Retangulo(hx, hy + 1, hx + 8, hy + 2, Tons.Contorno);
                if (!dano) s.Pintar(hx + 4, hy + 1, Tons.Olho);
                s.Poligono(Tons.Segunda, hx - 2, hy + 10, hx - 10, hy + 15, hx - 12, hy + 11, hx - 6, hy + 8);
            }

            // braço da frente com a espada (enferrujada no esqueleto, espadão no cavaleiro)
            var (ex, ey) = Ponta(cx + 3, ombro - 1, braco, cavaleiro ? 12 : 11);
            s.Linha(cx + 3, ombro - 1, ex, ey, cavaleiro ? Tons.Arma : Tons.Base, 2);
            if (cavaleiro) s.Elipse(cx + 4, ombro, 4.5f, 3.5f, Tons.Arma);
            double lamina = braco + 1.4;
            int alcance = cavaleiro ? 30 : 20;
            var (px, py) = Ponta(ex, ey, lamina, alcance);
            s.Linha(ex, ey, px, py, Tons.Arma, cavaleiro ? 3 : 2);
            var (lx, ly) = Ponta(ex, ey, lamina, alcance - 4);
            s.Linha(ex, ey, lx, ly, Tons.ArmaLuz);
            var (g1x, g1y) = Ponta(ex, ey, lamina + Math.PI / 2, 4);
            var (g2x, g2y) = Ponta(ex, ey, lamina - Math.PI / 2, 4);
            s.Linha(g1x, g1y, g2x, g2y, cavaleiro ? Tons.Dourado : Tons.SegundaSombra, 2);
            if (!cavaleiro) { var (fx, fy) = Ponta(ex, ey, lamina, 12); s.Pintar(fx, fy, Tons.Segunda); s.Pintar(fx + 1, fy, Tons.Segunda); }
            if (pose == PoseDoSprite.Golpe && q == 1)
                for (double a = lamina + 0.2; a < lamina + 1.3; a += 0.06) { var (tx, ty) = Ponta(ex, ey, a, alcance + 1); s.Pintar(tx, ty, Tons.Branco); }
            s.Contornar();
            return s;
        }

        // ---------- insetos ----------

        static void PernaDeInseto(DesenhoEmPixels s, int x, int y, int passo, int lado, byte tom)
        {
            s.Linha(x, y, x + lado * 4 + passo, y + 4, tom, 2);
            s.Linha(x + lado * 4 + passo, y + 4, x + lado * 6 + passo * 2, 0, tom, 2);
            s.Pintar(x + lado * 6 + passo * 2 + lado, 0, Tons.Contorno);
        }

        // Besouro-rinoceronte: carapaça em domo com faixa de brilho, chifre que estoca no golpe
        static DesenhoEmPixels Besouro(PoseDoSprite pose, int q)
        {
            var s = new DesenhoEmPixels(72, 48);
            var (b, x, passo, _) = Pose(pose, q);
            bool golpe = pose == PoseDoSprite.Golpe, dano = pose == PoseDoSprite.Dano;
            int cx = 32 + x, cy = 16 + b;

            for (int i = 0; i < 3; i++) PernaDeInseto(s, cx - 8 + i * 9, cy - 2, (i % 2 == 0 ? passo : -passo) / 2, i == 0 ? -1 : 1, Tons.SegundaSombra);
            // carapaça
            s.Elipse(cx, cy + 8, 18, 13, Tons.Base);
            s.Retangulo(cx - 18, cy - 2, cx + 18, cy + 4, Tons.Vazio);
            s.Elipse(cx, cy + 6, 18, 11, Tons.Base);
            s.Elipse(cx - 5, cy + 13, 11, 5, Tons.BaseLuz);
            s.Elipse(cx - 8, cy + 15, 4, 2, Tons.Branco);
            s.Poligono(Tons.BaseSombra, cx + 4, cy - 2, cx + 18, cy - 2, cx + 17, cy + 8, cx + 10, cy + 4);
            s.Linha(cx - 17, cy + 4, cx + 17, cy + 4, Tons.Contorno);
            s.Linha(cx - 2, cy + 19, cx + 6, cy + 4, Tons.SegundaSombra);
            // asas quase abertas no golpe
            if (golpe && q == 0) s.Poligono(Tons.Brilho, cx - 4, cy + 16, cx - 24, cy + 30, cx - 14, cy + 18);
            // pernas da frente e cabeça com chifre
            for (int i = 0; i < 3; i++) PernaDeInseto(s, cx - 6 + i * 9, cy - 1, (i % 2 == 0 ? -passo : passo) / 2, i == 0 ? -1 : 1, Tons.Segunda);
            int hx = cx + 18 + (golpe && q == 1 ? 3 : 0), hy = cy + 1 + (golpe ? (q == 0 ? -2 : q == 1 ? 2 : 0) : 0);
            s.Elipse(hx, hy, 7, 6, Tons.Segunda);
            s.Elipse(hx - 1, hy + 2, 3, 2, Tons.Base);
            double chifre = golpe ? (q == 0 ? 0.1 : q == 1 ? 0.9 : 0.6) : 0.55;
            var (ax, ay) = Ponta(hx + 4, hy + 1, chifre, 10);
            s.Linha(hx + 4, hy + 1, ax, ay, Tons.Base, 3);
            var (bx, by) = Ponta(ax, ay, chifre + 1.3, 5);
            s.Linha(ax, ay, bx, by, Tons.Base, 2);
            s.Linha(hx + 3, hy + 4, ax, ay + 1, Tons.BaseLuz);
            s.Pintar(hx + 2, hy, dano ? Tons.Contorno : Tons.Olho);
            s.Linha(hx + 5, hy - 3, hx + 8, hy - 4, Tons.SegundaSombra);
            s.Contornar();
            return s;
        }

        // Escorpião: corpo baixo em segmentos, pinças à frente e cauda em arco com ferrão que pinga veneno
        static DesenhoEmPixels Escorpiao(PoseDoSprite pose, int q)
        {
            var s = new DesenhoEmPixels(80, 60);
            var (b, x, passo, _) = Pose(pose, q);
            bool golpe = pose == PoseDoSprite.Golpe, dano = pose == PoseDoSprite.Dano;
            int cx = 36 + x, cy = 12 + b;

            for (int i = 0; i < 4; i++) PernaDeInseto(s, cx - 8 + i * 6, cy, (i % 2 == 0 ? passo : -passo) / 2, i < 2 ? -1 : 1, Tons.SegundaSombra);
            // cauda: segmentos em arco; no golpe ela passa por cima e crava à frente
            double curva = golpe ? (q == 0 ? 2.2 : q == 1 ? 3.4 : 2.8) : 2.6 + (pose == PoseDoSprite.Parado && q == 1 ? 0.15 : 0);
            double ang = Math.PI * 0.75, px = cx - 12, py = cy + 4;
            for (int i = 0; i < 6; i++)
            {
                double r = 5 - i * 0.4;
                s.Elipse((float)px, (float)py, (float)r, (float)r, i % 2 == 0 ? Tons.Base : Tons.BaseSombra);
                s.Pintar((int)(px - 1), (int)(py + r - 1), Tons.BaseLuz);
                ang -= curva / 5.5;
                px += Math.Cos(ang) * 6.5;
                py += Math.Sin(ang) * 6.5 + 3.5;
            }
            // ferrão
            var (fx, fy) = Ponta((int)px, (int)py, ang - 0.6, 8);
            s.Poligono(Tons.Segunda, (int)px - 3, (int)py + 2, (int)px + 3, (int)py + 2, fx, fy);
            s.Pintar(fx, fy, Tons.Brilho);
            s.Pintar(fx, fy - 2 - q % 2, Tons.Brilho);
            // corpo em placas
            s.Elipse(cx, cy + 5, 15, 7, Tons.Base);
            for (int i = -2; i <= 2; i++) s.Linha(cx + i * 5, cy + 1, cx + i * 5 + 1, cy + 11, Tons.BaseSombra);
            s.Linha(cx - 12, cy + 10, cx + 10, cy + 11, Tons.BaseLuz);
            for (int i = 0; i < 4; i++) PernaDeInseto(s, cx - 6 + i * 6, cy + 1, (i % 2 == 0 ? -passo : passo) / 2, i < 2 ? -1 : 1, Tons.Segunda);
            // cabeça e pinças (abrem e fecham)
            int hx = cx + 15, hy = cy + 5;
            s.Elipse(hx, hy, 5, 5, Tons.Base);
            s.Pintar(hx + 2, hy + 2, dano ? Tons.Contorno : Tons.Olho);
            s.Pintar(hx, hy + 3, dano ? Tons.Contorno : Tons.Olho);
            int abre = golpe && q == 1 ? 1 : pose == PoseDoSprite.Andar ? q % 2 * 2 : 3;
            for (int k = 0; k < 2; k++)
            {
                int dy = k == 0 ? 0 : -4;
                s.Linha(hx + 2, hy + dy, hx + 10 + (golpe && q == 1 ? 5 : 0), hy + dy + 6, k == 0 ? Tons.Base : Tons.BaseSombra, 3);
                int ox = hx + 10 + (golpe && q == 1 ? 5 : 0), oy = hy + dy + 6;
                s.Elipse(ox + 2, oy, 4, 3, k == 0 ? Tons.Base : Tons.BaseSombra);
                s.Poligono(Tons.Segunda, ox + 4, oy + 1, ox + 11, oy + 2 + abre, ox + 6, oy + 3);
                s.Poligono(Tons.Segunda, ox + 4, oy - 1, ox + 11, oy - 2 - abre, ox + 6, oy - 3);
                s.Pintar(ox + 1, oy + 2, Tons.BaseLuz);
            }
            s.Contornar();
            return s;
        }

        // ---------- plantas ----------

        // Planta Carnívora: bulbo plantado com raízes, caule em curva e cabeça de mandíbulas com dentes; não anda, balança
        static DesenhoEmPixels Planta(PoseDoSprite pose, int q)
        {
            var s = new DesenhoEmPixels(64, 72);
            bool golpe = pose == PoseDoSprite.Golpe, dano = pose == PoseDoSprite.Dano;
            double balanco = pose == PoseDoSprite.Andar ? (q - 1.5) * 0.08 : pose == PoseDoSprite.Parado ? q * 0.05 : 0;
            double estica = golpe ? (q == 0 ? -0.35 : q == 1 ? 0.55 : 0.2) : dano ? -0.3 : 0;
            int bx = 22;

            // folhas baixas
            s.Poligono(Tons.CabeloSombra, bx - 2, 6, bx - 18, 14 - q % 2, bx - 14, 6, bx - 20, 2);
            s.Poligono(Tons.Cabelo, bx + 2, 6, bx + 18, 16 + q % 2, bx + 14, 7, bx + 22, 3);
            s.Linha(bx + 2, 6, bx + 16, 13, Tons.CabeloSombra);
            // bulbo e raízes
            s.Elipse(bx, 6, 9, 6, Tons.Segunda);
            s.Elipse(bx - 2, 8, 5, 3, Tons.Base);
            for (int i = -1; i <= 1; i++) s.Linha(bx + i * 5, 1, bx + i * 9, 0, Tons.SegundaSombra);
            // caule em curva (pontos ao longo de uma curva que estica para a frente no golpe)
            double ang = Math.PI / 2 - 0.2 + balanco, cx = bx, cy = 10;
            for (int i = 0; i < 12; i++)
            {
                double alvo = 0.15 + estica * 0.5;
                ang += (alvo - ang) * 0.12 + Math.Sin(i * 0.5) * 0.04;
                cx += Math.Cos(ang) * 3;
                cy += Math.Sin(ang) * 3.2;
                s.Elipse((float)cx, (float)cy, 2.5f, 2.5f, Tons.Cabelo);
                if (i == 5) s.Poligono(Tons.Cabelo, (int)cx, (int)cy, (int)cx - 12, (int)cy + 8, (int)cx - 4, (int)cy + 2);
            }
            int hx = (int)cx + 4, hy = (int)cy + 2;
            int abre = golpe ? (q == 0 ? 9 : q == 1 ? 1 : 5) : pose == PoseDoSprite.Parado ? 4 + q : 5;
            // mandíbula de cima e de baixo, com pintas e dentes
            s.Poligono(Tons.Base, hx - 6, hy, hx + 16, hy + abre, hx + 10, hy + abre + 7, hx - 4, hy + 9);
            s.Poligono(Tons.BaseSombra, hx - 6, hy, hx + 16, hy - abre / 2, hx + 10, hy - abre / 2 - 6, hx - 4, hy - 7);
            s.Poligono(Tons.Pele, hx - 3, hy + 1, hx + 14, hy + abre - 1, hx + 14, hy - abre / 2 + 1);
            for (int i = 0; i < 4; i++)
            {
                int tx = hx + 1 + i * 4;
                double k = (tx - hx + 6) / 22.0;
                int cima = hy + (int)(abre * k), baixo = hy - (int)(abre / 2 * k);
                s.Poligono(Tons.Branco, tx, cima, tx + 2, cima, tx + 1, cima - 3);
                s.Poligono(Tons.Branco, tx, baixo, tx + 2, baixo, tx + 1, baixo + 3);
            }
            s.Pintar(hx + 2, hy + abre + 3, Tons.BaseLuz);
            s.Pintar(hx + 7, hy + abre + 4, Tons.BaseLuz);
            s.Pintar(hx + 4, hy - abre / 2 - 3, Tons.BaseLuz);
            s.Elipse(hx - 2, hy + 6, 2, 2, dano ? Tons.Contorno : Tons.Olho);
            if (golpe && q == 1) for (int i = 0; i < 3; i++) s.Pintar(hx + 18 + i * 2, hy + 1 - i, Tons.Pele);
            s.Contornar();
            return s;
        }

        // Espinheira Anciã: tronco vivo de casca rachada, olhos acesos, braços de galho e cipó de espinhos que chicoteia
        static DesenhoEmPixels Espinheira(PoseDoSprite pose, int q)
        {
            var s = new DesenhoEmPixels(76, 84);
            var (b, x, passo, braco) = Pose(pose, q);
            bool golpe = pose == PoseDoSprite.Golpe, dano = pose == PoseDoSprite.Dano;
            int cx = 32 + x;

            // raízes que servem de pernas
            for (int k = 0; k < 3; k++)
            {
                int p = (k - 1) * 7 + (k == 1 ? 0 : passo * (k == 0 ? 1 : -1));
                s.Poligono(k == 0 ? Tons.SegundaSombra : Tons.Segunda, cx - 4 + k * 4, 18 + b, cx - 8 + k * 4 + p, 0, cx - 2 + k * 4 + p, 0, cx + 2 + k * 4, 16 + b);
            }
            // tronco com casca em faixas
            s.Poligono(Tons.Base, cx - 12, 14 + b, cx - 14, 52 + b, cx - 6, 64 + b, cx + 10, 62 + b, cx + 14, 46 + b, cx + 12, 14 + b);
            s.Poligono(Tons.BaseSombra, cx + 4, 14 + b, cx + 12, 14 + b, cx + 14, 46 + b, cx + 10, 62 + b, cx + 6, 60 + b);
            for (int i = 0; i < 5; i++) s.Linha(cx - 10 + i * 4, 16 + b + i % 2 * 3, cx - 11 + i * 4, 48 + b - i % 3 * 4, Tons.Segunda);
            s.Linha(cx - 10, 30 + b, cx - 6, 44 + b, Tons.BaseLuz);
            // boca de casca e olhos acesos
            s.Poligono(Tons.Contorno, cx + 2, 36 + b, cx + 12, 38 + b, cx + 10, 32 + b, cx + 4, 33 + b);
            if (golpe && q == 1) s.Poligono(Tons.Contorno, cx + 2, 36 + b, cx + 13, 40 + b, cx + 12, 30 + b, cx + 3, 32 + b);
            for (int i = 0; i < 3; i++) s.Pintar(cx + 5 + i * 2, 33 + b, Tons.Branco);
            s.Elipse(cx + 5, 46 + b, 2, 1.5f, dano ? Tons.Contorno : Tons.Olho);
            s.Elipse(cx + 11, 45 + b, 1.5f, 1.5f, dano ? Tons.Contorno : Tons.Olho);
            s.Linha(cx + 2, 49 + b, cx + 7, 48 + b, Tons.Contorno);
            // copa de folhas e galhos no alto
            s.Elipse(cx - 2, 66 + b, 16, 10, Tons.CabeloSombra);
            s.Elipse(cx - 4, 69 + b, 12, 8, Tons.Cabelo);
            for (int i = 0; i < 6; i++) s.Pintar(cx - 14 + i * 5, 62 + b + i % 2 * 9, Tons.Dourado);
            s.Linha(cx - 14, 62 + b, cx - 22, 74 + b, Tons.Segunda, 2);
            s.Linha(cx + 10, 64 + b, cx + 18, 76 + b, Tons.Segunda, 2);
            // braço de galho de trás
            s.Linha(cx - 10, 46 + b, cx - 20, 34 + b + passo, Tons.SegundaSombra, 3);
            // cipó de espinhos: chicote que vai de trás para a frente
            var (mx, my) = Ponta(cx + 10, 48 + b, braco, 14);
            s.Linha(cx + 10, 48 + b, mx, my, Tons.Segunda, 3);
            double a = braco + (golpe ? (q == 1 ? 0.6 : 0.2) : 0.9);
            double vx = mx, vy = my;
            for (int i = 0; i < 14; i++)
            {
                a -= golpe && q == 1 ? 0.05 : 0.14;
                vx += Math.Cos(a) * 2.4;
                vy += Math.Sin(a) * 2.4;
                s.Elipse((float)vx, (float)vy, 1.2f, 1.2f, Tons.Cabelo);
                if (i % 3 == 1) { s.Pintar((int)vx + 1, (int)vy + 2, Tons.Branco); s.Pintar((int)vx - 1, (int)vy - 2, Tons.Branco); }
            }
            s.Contornar();
            return s;
        }

        // ---------- piratas fantasmas ----------

        // Marujo fantasma (lenço e cutelo) e Capitão (tricórnio com pena, dragonas, gancho e casaca): flutuam,
        // o corpo some num rastro pontilhado em vez de pernas
        static DesenhoEmPixels Fantasma(PoseDoSprite pose, int q, bool capitao)
        {
            var s = new DesenhoEmPixels(capitao ? 72 : 64, capitao ? 84 : 72);
            var (_, x, _, braco) = Pose(pose, q);
            bool dano = pose == PoseDoSprite.Dano;
            int fase = pose == PoseDoSprite.Andar ? q : pose == PoseDoSprite.Parado ? q * 2 : 1;
            int b = fase == 0 ? 0 : fase == 2 ? 2 : 1;
            int cx = (capitao ? 30 : 26) + x, cintura = (capitao ? 30 : 26) + b;
            int ombro = cintura + (capitao ? 22 : 18);

            // rastro fantasma: afina e se desfaz em pontilhado, ondulando
            for (int y = 2; y < cintura; y++)
            {
                double k = (double)(y - 2) / (cintura - 2);
                double w = 2 + k * (capitao ? 10 : 8);
                int meio = cx - (int)((1 - k) * 8) + (int)(Math.Sin(y * 0.35 + fase * 1.6) * 2);
                for (int xx = (int)(meio - w); xx <= meio + w; xx++)
                {
                    double quanto = k * 1.3 - Math.Abs(xx - meio) / Math.Max(1, w) * 0.4;
                    if (((xx + y) & 1) == 0 ? quanto > 0.15 : quanto > 0.55)
                        s.Pintar(xx, y, k > 0.6 ? Tons.Base : Tons.BaseLuz);
                }
            }
            // casaca (capitão, longa com abas) ou camisa listrada (marujo)
            if (capitao)
            {
                s.Poligono(Tons.Segunda, cx - 11, cintura - 6, cx - 12, ombro, cx + 11, ombro, cx + 12, cintura - 8, cx + 4, cintura - 2);
                s.Poligono(Tons.SegundaSombra, cx + 3, cintura - 3, cx + 11, ombro, cx + 12, cintura - 8);
                s.Linha(cx - 1, cintura - 2, cx + 1, ombro, Tons.Dourado);
                for (int i = 0; i < 4; i++) s.Pintar(cx + 3, cintura + 2 + i * 4, Tons.Dourado);
                s.Retangulo(cx - 11, cintura + 3, cx + 11, cintura + 5, Tons.Contorno);
                s.Retangulo(cx - 2, cintura + 2, cx + 2, cintura + 6, Tons.Dourado);
            }
            else
            {
                s.Retangulo(cx - 8, cintura, cx + 8, ombro, Tons.BaseLuz);
                for (int y = cintura + 1; y < ombro; y += 3) s.Linha(cx - 8, y, cx + 8, y, Tons.Segunda);
                s.Retangulo(cx + 3, cintura, cx + 8, ombro, Tons.Base);
                s.Retangulo(cx - 9, cintura, cx + 9, cintura + 2, Tons.Arma);
            }
            // braço de trás (gancho no capitão)
            var (tx, ty) = Ponta(cx - 6, ombro - 2, -2.0, 11);
            s.Linha(cx - 6, ombro - 2, tx, ty, capitao ? Tons.SegundaSombra : Tons.Base, 3);
            if (capitao)
            {
                s.Elipse(tx, ty, 2, 2, Tons.Dourado);
                s.Linha(tx, ty - 1, tx - 1, ty - 5, Tons.Arma, 2);
                s.Linha(tx - 1, ty - 5, tx + 2, ty - 7, Tons.ArmaLuz);
                s.Elipse(cx - 9, ombro, 4, 2.5f, Tons.Dourado);
                s.Elipse(cx + 9, ombro, 4, 2.5f, Tons.Dourado);
                for (int i = -2; i <= 2; i++) s.Pintar(cx + 9 + i * 2, ombro - 3, Tons.Dourado);
            }
            // cabeça de caveira translúcida, olhos vazios acesos e barba de névoa
            int hx = cx + 3, hy = ombro + (capitao ? 9 : 8);
            s.Elipse(hx, hy, 7, 7, Tons.BaseLuz);
            s.Elipse(hx + 2, hy - 1, 5, 5, Tons.Base);
            s.Elipse(hx + 3, hy + 1, 2, 2, Tons.Contorno);
            s.Elipse(hx - 1, hy + 1, 1.5f, 2, Tons.Contorno);
            if (!dano) { s.Pintar(hx + 3, hy + 1, Tons.Olho); s.Pintar(hx - 1, hy + 1, Tons.Olho); }
            s.Retangulo(hx, hy - 4, hx + 6, hy - 3, Tons.Contorno);
            for (int i = 0; i < 3; i++) s.Pintar(hx + 1 + i * 2, hy - 4, Tons.Branco);
            if (capitao)
            {
                for (int i = 0; i < 5; i++) s.Linha(hx - 3 + i * 2, hy - 5, hx - 4 + i * 2 + (fase + i) % 2, hy - 11 - i % 2 * 2, Tons.BaseLuz);
                // tricórnio com aba dourada e pena
                s.Poligono(Tons.SegundaSombra, hx - 12, hy + 5, hx + 12, hy + 5, hx + 7, hy + 14, hx - 6, hy + 14);
                s.Linha(hx - 12, hy + 5, hx + 12, hy + 5, Tons.Dourado);
                s.Poligono(Tons.SegundaSombra, hx - 12, hy + 5, hx - 15, hy + 9, hx - 7, hy + 8);
                s.Elipse(hx - 2, hy + 10, 2.5f, 2.5f, Tons.Branco);
                s.Pintar(hx - 2, hy + 10, Tons.Contorno);
                s.Poligono(Tons.Arma, hx - 6, hy + 13, hx - 18, hy + 22 + fase % 2, hx - 14, hy + 16);
                s.Linha(hx - 7, hy + 13, hx - 17, hy + 21 + fase % 2, Tons.ArmaLuz);
            }
            else
            {
                // lenço amarrado com pontas voando
                s.Poligono(Tons.Pele, hx - 7, hy + 2, hx - 5, hy + 7, hx + 4, hy + 8, hx + 8, hy + 3);
                s.Poligono(Tons.PeleSombra, hx - 7, hy + 3, hx - 13, hy + 1 + fase % 2, hx - 12, hy - 2);
                s.Pintar(hx - 1, hy + 6, Tons.Branco);
                s.Pintar(hx + 3, hy + 5, Tons.Branco);
            }
            // braço da frente com o cutelo curvo
            var (ex, ey) = Ponta(cx + 5, ombro - 2, braco, 11);
            s.Linha(cx + 5, ombro - 2, ex, ey, capitao ? Tons.Segunda : Tons.Base, 3);
            double lamina = braco + 1.4;
            int alcance = capitao ? 22 : 17;
            for (int i = 2; i <= alcance; i++)
            {
                double curva = Math.Sin((double)i / alcance * Math.PI) * 0.25;
                var (lx, ly) = Ponta(ex, ey, lamina + curva, i);
                s.Pintar(lx, ly, Tons.ArmaLuz);
                var (sx, sy) = Ponta(ex, ey, lamina + curva + 0.1, i);
                s.Pintar(sx, sy, Tons.Arma);
            }
            var (g1x, g1y) = Ponta(ex, ey, lamina + Math.PI / 2, 3);
            s.Linha(ex, ey, g1x, g1y, Tons.Dourado, 2);
            if (pose == PoseDoSprite.Golpe && q == 1)
                for (double a = lamina + 0.2; a < lamina + 1.3; a += 0.06) { var (rx, ry) = Ponta(ex, ey, a, alcance + 1); s.Pintar(rx, ry, Tons.Branco); }
            s.Contornar();
            return s;
        }
    }
}
