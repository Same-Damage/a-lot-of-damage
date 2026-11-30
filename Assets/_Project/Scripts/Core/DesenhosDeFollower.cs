using System;

namespace ALotOfDamage.Core
{
    // Followers em pixel art, um desenho por família; Base é a cor do follower, Segunda a secundária e Brilho a joia
    // (na cor da raridade, posta por quem mostra)
    public static class DesenhosDeFollower
    {
        // Quem voa fica no alto ao lado do herói; quem anda fica no chão
        public static bool Voa(FamiliaDoFollower f) =>
            f == FamiliaDoFollower.Ave || f == FamiliaDoFollower.Dragao || f == FamiliaDoFollower.Espirito;

        public static DesenhoEmPixels Criar(FamiliaDoFollower f, DirecaoDoSprite d, PoseDoSprite pose, int q)
        {
            switch (f)
            {
                case FamiliaDoFollower.Humanoide: return Humanoide(d, pose, q);
                case FamiliaDoFollower.Besta: return DesenhosDeMonstro.Quadrupede(24, 18, d, pose, q, false);
                case FamiliaDoFollower.Mitico: return DesenhosDeMonstro.Quadrupede(24, 18, d, pose, q, true);
                case FamiliaDoFollower.Constructo: return DesenhosDeMonstro.Golem(20, 26, d, pose, q);
                case FamiliaDoFollower.Ave: return Alado(d, pose, q, false);
                case FamiliaDoFollower.Dragao: return Alado(d, pose, q, true);
                default: return Espirito(d, pose, q);
            }
        }

        // Pessoa pequena (escudeiro, aprendiz): corpo, cabeça e um broche na cor da raridade
        static DesenhoEmPixels Humanoide(DirecaoDoSprite d, PoseDoSprite pose, int q)
        {
            var s = new DesenhoEmPixels(18, 24);
            int bob = pose == PoseDoSprite.Andar && q % 2 == 1 ? 1 : pose == PoseDoSprite.Parado && q == 1 ? -1 : 0;
            int dx = pose == PoseDoSprite.Dano ? -1 : pose == PoseDoSprite.Golpe && q == 1 ? (d == DirecaoDoSprite.Costas ? -1 : 1) : 0;
            int ergueE = pose == PoseDoSprite.Andar && q == 0 ? 1 : 0, ergueD = pose == PoseDoSprite.Andar && q == 2 ? 1 : 0;
            s.Retangulo(6, ergueE, 7, 5, Tons.SegundaSombra);
            s.Retangulo(10, ergueD, 11, 5, Tons.SegundaSombra);
            s.Retangulo(5 + dx, 6 + bob, 12 + dx, 12 + bob, Tons.Segunda);
            s.Trocar(11 + dx, 6 + bob, 12 + dx, 12 + bob, Tons.Segunda, Tons.SegundaSombra);
            // braço que golpeia
            int my = pose == PoseDoSprite.Golpe ? (q == 0 ? 16 : q == 1 ? 10 : 7) : 8;
            int mx = d == DirecaoDoSprite.Costas ? 3 : 14;
            if (pose == PoseDoSprite.Golpe && q == 1) mx += d == DirecaoDoSprite.Costas ? -1 : 2;
            s.Linha(d == DirecaoDoSprite.Costas ? 5 : 12, 11 + bob, mx + dx, my + bob, Tons.Segunda, 2);
            int cx = 9 + dx, cy = 16 + bob;
            s.Elipse(cx, cy, 4, 4, Tons.Pele);
            s.Elipse(cx, cy + 2, 4.5f, 2.5f, Tons.Base);
            if (d == DirecaoDoSprite.Costas) s.Elipse(cx, cy, 4, 4, Tons.Base);
            else
            {
                byte olho = pose == PoseDoSprite.Dano ? Tons.Contorno : Tons.Olho;
                if (d == DirecaoDoSprite.Frente) { s.Pintar(cx - 2, cy - 1, olho); s.Pintar(cx + 1, cy - 1, olho); }
                else { s.Pintar(cx + 2, cy - 1, olho); s.Retangulo(cx - 4, cy - 2, cx - 1, cy + 1, Tons.Base); }
                s.Pintar(cx, 10 + bob, Tons.Brilho);
            }
            s.Contornar();
            return s;
        }

        // Ave e dragão: corpo no ar com asas batendo (o quadro de andar é a batida); o dragão tem cauda e chifres
        static DesenhoEmPixels Alado(DirecaoDoSprite d, PoseDoSprite pose, int q, bool dragao)
        {
            var s = new DesenhoEmPixels(26, 22);
            // asas: em cima, no meio, embaixo, no meio
            int batida = pose == PoseDoSprite.Andar ? q : pose == PoseDoSprite.Parado ? q * 2 : pose == PoseDoSprite.Golpe ? 2 - q : 1;
            int asa = batida == 0 ? 6 : batida == 2 ? -4 : 1;
            int avanca = pose == PoseDoSprite.Golpe && q == 1 ? 2 : 0;
            int cy = 9 + (batida == 0 ? -1 : 0);
            bool dano = pose == PoseDoSprite.Dano;
            // pés recolhidos embaixo do corpo
            s.Retangulo(11, cy - 5, 12, cy - 3, Tons.Dourado);
            s.Retangulo(14, cy - 5, 15, cy - 3, Tons.Dourado);

            if (d == DirecaoDoSprite.Lado)
            {
                int cx = 12 + avanca;
                if (dragao) s.Linha(cx - 5, cy, cx - 11, cy + 3 + (q % 2), Tons.Base, 2);
                else s.Retangulo(cx - 9, cy, cx - 5, cy + 2, Tons.Segunda);
                s.Elipse(cx, cy + 1, 6, 4, Tons.Base);
                s.Linha(cx - 2, cy + 3, cx - 5, cy + 3 + asa, Tons.Segunda, 3);
                int hx = cx + 6, hy = cy + 5;
                s.Elipse(hx, hy, 3, 3, Tons.Base);
                if (dragao) { s.Retangulo(hx + 2, hy - 1, hx + 5, hy, Tons.Base); s.Linha(hx - 1, hy + 2, hx - 3, hy + 5, Tons.Segunda); }
                else s.Retangulo(hx + 3, hy - 1, hx + 5, hy, Tons.Dourado);
                if (pose == PoseDoSprite.Golpe && q == 1) s.Retangulo(hx + 5, hy, hx + 7, hy + 1, dragao ? Tons.Brilho : Tons.Dourado);
                s.Pintar(hx + 1, hy + 1, dano ? Tons.Contorno : Tons.Olho);
                s.Pintar(cx, cy, Tons.Brilho);
            }
            else
            {
                int cx = 13;
                s.Linha(cx - 4, cy + 3, cx - 11, cy + 3 + asa, Tons.Segunda, 3);
                s.Linha(cx + 4, cy + 3, cx + 10, cy + 3 + asa, Tons.Segunda, 3);
                if (dragao && d == DirecaoDoSprite.Costas) s.Linha(cx, cy - 1, cx + 2, cy - 5 + (q % 2), Tons.Base, 2);
                s.Elipse(cx, cy + 1, 5, 4.5f, Tons.Base);
                int hy = cy + 7 - (pose == PoseDoSprite.Golpe && q == 1 ? 2 : 0);
                s.Elipse(cx, hy, 3.5f, 3, Tons.Base);
                if (dragao) { s.Pintar(cx - 3, hy + 3, Tons.Segunda); s.Pintar(cx + 3, hy + 3, Tons.Segunda); }
                if (d == DirecaoDoSprite.Frente)
                {
                    byte olho = dano ? Tons.Contorno : Tons.Olho;
                    s.Pintar(cx - 2, hy, olho);
                    s.Pintar(cx + 2, hy, olho);
                    s.Retangulo(cx, hy - 2, cx + 1, hy - 1, dragao ? Tons.Segunda : Tons.Dourado);
                    s.Pintar(cx, cy, Tons.Brilho);
                }
            }
            s.Trocar(0, 0, 25, cy - 1, Tons.Base, Tons.BaseSombra);
            s.Contornar();
            return s;
        }

        // Espírito: chama flutuante com rastro que ondula; não pisa no chão
        static DesenhoEmPixels Espirito(DirecaoDoSprite d, PoseDoSprite pose, int q)
        {
            var s = new DesenhoEmPixels(18, 24);
            int sobe = pose == PoseDoSprite.Andar || pose == PoseDoSprite.Parado ? (q % 2) : 0;
            int cresce = pose == PoseDoSprite.Golpe ? (q == 1 ? 2 : q == 0 ? -1 : 0) : 0;
            int ondula = pose == PoseDoSprite.Andar ? (q == 0 ? -1 : q == 2 ? 1 : 0) : 0;
            int lado = d == DirecaoDoSprite.Lado ? 1 : 0;
            int cx = 9 + lado * (pose == PoseDoSprite.Golpe && q == 1 ? 2 : 0), cy = 13 + sobe;
            s.Linha(cx + ondula - lado * 2, cy - 4, cx - ondula - lado * 4, cy - 10, Tons.Segunda, 2);
            s.Elipse(cx, cy, 5 + cresce, 5.5f + cresce, Tons.Base);
            s.Elipse(cx, cy + 5 + cresce, 2, 2.5f, Tons.Base);
            s.Elipse(cx - 1, cy + 1, 2, 2, Tons.BaseLuz);
            byte olho = pose == PoseDoSprite.Dano ? Tons.Contorno : Tons.Olho;
            if (d == DirecaoDoSprite.Frente) { s.Pintar(cx - 2, cy, olho); s.Pintar(cx + 2, cy, olho); }
            else if (d == DirecaoDoSprite.Lado) s.Pintar(cx + 3, cy, olho);
            else s.Pintar(cx, cy, Tons.Brilho);
            if (pose == PoseDoSprite.Dano) s.Pintar(cx + 4, cy + 4, Tons.Branco);
            s.Contornar();
            return s;
        }
    }
}
