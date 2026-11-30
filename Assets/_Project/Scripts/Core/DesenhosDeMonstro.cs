using System;

namespace ALotOfDamage.Core
{
    // Monstros em pixel art, um desenho por forma; Base é a cor do monstro, Segunda o detalhe (mais escuro),
    // Brilho os cristais do golem. Quadrúpede e golem também servem, menores, para os followers
    public static class DesenhosDeMonstro
    {
        public static DesenhoEmPixels Criar(FormaDoMonstro forma, DirecaoDoSprite d, PoseDoSprite pose, int q)
        {
            switch (forma)
            {
                case FormaDoMonstro.Gosma: return Gosma(d, pose, q);
                case FormaDoMonstro.Quadrupede: return Quadrupede(32, 24, d, pose, q, false);
                // as do céu usam os desenhos dos followers alados e do espírito, na cor do monstro
                case FormaDoMonstro.Ave: return DesenhosDeFollower.Criar(FamiliaDoFollower.Ave, d, pose, q);
                case FormaDoMonstro.Elemental: return DesenhosDeFollower.Criar(FamiliaDoFollower.Espirito, d, pose, q);
                case FormaDoMonstro.Golem: return Golem(32, 40, d, pose, q);
                // as formas novas usam o desenho de batalha na metade do tamanho, de lado em todas as direções
                default:
                    var lado = Reduzir(DesenhosDeBatalha.Monstro(forma, pose, q));
                    return d == DirecaoDoSprite.Lado ? lado : Espelhar(lado, d == DirecaoDoSprite.Frente);
            }
        }

        // Frente e costas das formas novas: a metade da frente do desenho de lado (onde fica a cabeça), espelhada para
        // os dois lados; de costas, os olhos somem
        static DesenhoEmPixels Espelhar(DesenhoEmPixels lado, bool frente)
        {
            var r = new DesenhoEmPixels(lado.Largura, lado.Altura);
            int meio = lado.Largura / 2;
            // a cabeça olha para a direita: centraliza o corpo pela média dos pixels pintados
            int soma = 0, n = 0;
            for (int y = 0; y < lado.Altura; y++) for (int x = 0; x < lado.Largura; x++) if (lado.Em(x, y) != Tons.Vazio) { soma += x; n++; }
            int centro = n > 0 ? soma / n : meio;
            for (int y = 0; y < lado.Altura; y++)
            for (int x = 0; x <= meio; x++)
            {
                byte t = lado.Em(centro + (meio - x), y);
                if (t == Tons.Vazio) t = lado.Em(centro - (meio - x), y);
                if (!frente && (t == Tons.Olho || t == Tons.Branco)) t = Tons.BaseSombra;
                if (t == Tons.Vazio) continue;
                r.Pintar(x, y, t);
                r.Pintar(lado.Largura - 1 - x, y, t);
            }
            return r;
        }

        // Metade do tamanho: cada bloco de 2×2 vira o tom mais comum nele (o contorno ganha empates, para a silhueta não sumir)
        internal static DesenhoEmPixels Reduzir(DesenhoEmPixels d)
        {
            var r = new DesenhoEmPixels((d.Largura + 1) / 2, (d.Altura + 1) / 2);
            var conta = new int[Tons.Quantidade];
            for (int y = 0; y < r.Altura; y++)
            for (int x = 0; x < r.Largura; x++)
            {
                Array.Clear(conta, 0, conta.Length);
                for (int j = 0; j < 2; j++) for (int i = 0; i < 2; i++) conta[d.Em(x * 2 + i, y * 2 + j)]++;
                // na linha do chão basta um pixel, para o pé continuar pisando
                if (conta[Tons.Vazio] >= (y == 0 ? 4 : 3)) continue;
                byte melhor = Tons.Contorno;
                for (byte t = 2; t < Tons.Quantidade; t++) if (conta[t] > conta[melhor]) melhor = t;
                if (conta[Tons.Olho] > 0) melhor = Tons.Olho;   // o olho é um pixel só e não pode sumir
                if (melhor == Tons.Contorno && conta[Tons.Contorno] == 0) melhor = Tons.Base;
                r.Pintar(x, y, melhor);
            }
            return r;
        }

        static DesenhoEmPixels Gosma(DirecaoDoSprite d, PoseDoSprite pose, int q)
        {
            var s = new DesenhoEmPixels(28, 22);
            float rx = 10, ry = 8, sobe = 0, avanca = 0;
            switch (pose)
            {
                case PoseDoSprite.Parado: if (q == 1) { rx = 11; ry = 7; } break;
                case PoseDoSprite.Andar:
                    (rx, ry, sobe) = q == 0 ? (11.5f, 6f, 0f) : q == 1 ? (8.5f, 9.5f, 2f) : q == 2 ? (9f, 9f, 1f) : (10.5f, 7f, 0f);
                    break;
                case PoseDoSprite.Golpe:
                    (rx, ry, avanca) = q == 0 ? (12f, 5f, 0f) : q == 1 ? (11f, 8.5f, 3f) : (10f, 8f, 1f);
                    break;
                case PoseDoSprite.Dano: rx = 12; ry = 6; break;
            }
            float cx = 14 + (d == DirecaoDoSprite.Lado ? avanca : 0), cy = ry + sobe;
            s.Elipse(cx, cy, rx, ry, Tons.Base);
            s.Trocar((int)cx + 2, 0, 27, 21, Tons.Base, Tons.BaseSombra);
            s.Trocar(0, 0, 27, (int)(cy - ry * 0.55f), Tons.Base, Tons.BaseSombra);
            s.Elipse(cx - rx * 0.45f, cy + ry * 0.45f, 2, 1.5f, Tons.BaseLuz);
            if (sobe > 0) s.Elipse(14, 0, rx * 0.7f, 0.6f, Tons.Vazio);

            bool fechados = pose == PoseDoSprite.Dano;
            int ey = (int)(cy + ry * 0.1f);
            if (d == DirecaoDoSprite.Frente)
            {
                Olho(s, (int)cx - 4, ey, fechados);
                Olho(s, (int)cx + 3, ey, fechados);
                if (pose == PoseDoSprite.Golpe && q == 1) s.Retangulo((int)cx - 2, ey - 4, (int)cx + 2, ey - 3, Tons.Contorno);
            }
            else if (d == DirecaoDoSprite.Lado)
            {
                Olho(s, (int)(cx + rx * 0.45f), ey, fechados);
                if (pose == PoseDoSprite.Golpe && q == 1) s.Retangulo((int)(cx + rx * 0.6f), ey - 3, (int)(cx + rx - 1), ey - 2, Tons.Contorno);
            }
            s.Contornar();
            return s;
        }

        // Olho de gosma: branco com pupila; fechado é um traço
        static void Olho(DesenhoEmPixels s, int x, int y, bool fechado)
        {
            if (fechado) { s.Retangulo(x, y, x + 1, y, Tons.Contorno); return; }
            s.Retangulo(x, y - 1, x + 1, y + 1, Tons.Olho);
            s.Pintar(x + 1, y, Tons.Contorno);
        }

        // Quadrúpede de lado (corpo, cabeça, orelhas, cauda e quatro pernas); de frente e de costas, encurtado
        internal static DesenhoEmPixels Quadrupede(int largura, int altura, DirecaoDoSprite d, PoseDoSprite pose, int q, bool chifre)
        {
            var s = new DesenhoEmPixels(largura, altura);
            float e = largura / 32f;   // escala do desenho
            int I(float v) => (int)Math.Round(v * e);
            int baixa = pose == PoseDoSprite.Golpe && q == 0 ? 1 : 0;
            int avanca = pose == PoseDoSprite.Golpe ? (q == 1 ? 3 : q == 2 ? 1 : 0) : 0;
            int bob = pose == PoseDoSprite.Andar && q % 2 == 1 ? 1 : pose == PoseDoSprite.Parado && q == 1 ? -1 : 0;
            int corpoY = I(9) + bob - baixa;
            bool dano = pose == PoseDoSprite.Dano;

            if (d == DirecaoDoSprite.Lado)
            {
                int cx = I(15) + avanca - (dano ? 1 : 0);
                // pernas: par de trás e par da frente, alternando ao andar
                int passo = pose == PoseDoSprite.Andar ? (q == 0 ? 2 : q == 2 ? -2 : 0) : 0;
                Pata(s, cx - I(5), corpoY, passo, Tons.BaseSombra, e);
                Pata(s, cx + I(5), corpoY, -passo, Tons.BaseSombra, e);
                Pata(s, cx - I(3), corpoY, -passo, Tons.Base, e);
                Pata(s, cx + I(7), corpoY, passo, Tons.Base, e);
                s.Elipse(cx, corpoY + I(1), I(9), Math.Max(2, I(4)), Tons.Base);
                s.Linha(cx - I(9), corpoY + I(2), cx - I(13), corpoY + I(5) + (q % 2), Tons.Segunda, Math.Max(1, I(2)));
                int hx = cx + I(10) + (pose == PoseDoSprite.Golpe && q == 1 ? 1 : 0), hy = corpoY + I(4) - baixa;
                s.Elipse(hx, hy, Math.Max(2, I(4)), Math.Max(2, I(3.5f)), Tons.Base);
                s.Retangulo(hx + I(3), hy - I(2), hx + I(6), hy, Tons.Base);
                s.Linha(hx - I(2), hy + I(3), hx - I(1), hy + I(6), Tons.Segunda, 1);
                if (chifre) s.Linha(hx + I(1), hy + I(3), hx + I(4), hy + I(8), Tons.Brilho);
                if (pose == PoseDoSprite.Golpe && q == 1) s.Retangulo(hx + I(3), hy - I(3), hx + I(6), hy - I(2), Tons.Branco);
                s.Pintar(hx + I(1), hy + I(1), dano ? Tons.Contorno : Tons.Olho);
                s.Trocar(0, 0, largura - 1, corpoY - 1, Tons.Base, Tons.BaseSombra);
            }
            else
            {
                int cx = largura / 2;
                int passo = pose == PoseDoSprite.Andar ? (q == 0 ? 1 : q == 2 ? -1 : 0) : 0;
                s.Retangulo(cx - I(6), Math.Max(0, passo), cx - I(4), corpoY, Tons.BaseSombra);
                s.Retangulo(cx + I(4), Math.Max(0, -passo), cx + I(6), corpoY, Tons.BaseSombra);
                s.Elipse(cx, corpoY + I(2), I(7), Math.Max(2, I(5)), Tons.Base);
                if (d == DirecaoDoSprite.Frente)
                {
                    int hy = corpoY + I(6) - baixa + (pose == PoseDoSprite.Golpe && q == 1 ? -2 : 0);
                    s.Elipse(cx, hy, Math.Max(3, I(5)), Math.Max(3, I(4.5f)), Tons.Base);
                    s.Linha(cx - I(4), hy + I(3), cx - I(5), hy + I(7), Tons.Segunda, 1);
                    s.Linha(cx + I(4), hy + I(3), cx + I(5), hy + I(7), Tons.Segunda, 1);
                    if (chifre) s.Linha(cx, hy + I(4), cx, hy + I(9), Tons.Brilho);
                    s.Retangulo(cx - 1, hy - I(3), cx + 1, hy - I(2), pose == PoseDoSprite.Golpe && q == 1 ? Tons.Branco : Tons.Segunda);
                    byte olho = dano ? Tons.Contorno : Tons.Olho;
                    s.Pintar(cx - I(2), hy, olho);
                    s.Pintar(cx + I(2), hy, olho);
                }
                else
                {
                    s.Linha(cx, corpoY + I(5), cx + (q % 2 == 0 ? 1 : -1), corpoY + I(10), Tons.Segunda, Math.Max(1, I(2)));
                    if (pose == PoseDoSprite.Golpe) s.Retangulo(cx - I(7), corpoY + I(6) + q, cx - I(5), corpoY + I(8) + q, Tons.Segunda);
                    if (dano) s.Retangulo(cx + I(5), corpoY + I(6), cx + I(7), corpoY + I(8), Tons.Segunda);
                }
                s.Trocar(cx + I(3), 0, largura - 1, altura - 1, Tons.Base, Tons.BaseSombra);
            }
            s.Contornar();
            return s;
        }

        static void Pata(DesenhoEmPixels s, int x, int topo, int passo, byte tom, float e)
        {
            int largura = Math.Max(1, (int)Math.Round(2 * e));
            s.Linha(x, topo, x + passo, largura - 1, tom, largura);
        }

        // Golem de pedra: pernas, tronco largo, braços grossos, cabeça pequena, cristais nos ombros e olhos brilhando
        internal static DesenhoEmPixels Golem(int largura, int altura, DirecaoDoSprite d, PoseDoSprite pose, int q)
        {
            var s = new DesenhoEmPixels(largura, altura);
            float e = largura / 32f;
            int I(float v) => (int)Math.Round(v * e);
            int cx = largura / 2;
            int bob = pose == PoseDoSprite.Andar && q % 2 == 1 ? -1 : pose == PoseDoSprite.Parado && q == 1 ? -1 : 0;
            bool lado = d == DirecaoDoSprite.Lado, dano = pose == PoseDoSprite.Dano;
            int meio = lado ? I(5) : I(8);
            int dx = dano ? -1 : 0;

            int ergue = pose == PoseDoSprite.Andar ? q : -1;
            s.Retangulo(cx - meio + 1, ergue == 0 ? 1 : 0, cx - 1, I(10), Tons.BaseSombra);
            s.Retangulo(cx + 1, ergue == 2 ? 1 : 0, cx + meio - 1, I(10), lado ? Tons.Base : Tons.BaseSombra);

            int topo = I(30) + bob;
            s.Retangulo(cx - meio + dx, I(10) + bob, cx + meio + dx, topo, Tons.Base);
            s.Retangulo(cx + meio - I(3) + dx, I(10) + bob, cx + meio + dx, topo, Tons.BaseSombra);
            s.Retangulo(cx - I(3) + dx, topo, cx + I(3) + dx, topo + I(6), Tons.Base);
            s.Retangulo(cx - meio + I(2) + dx, I(17) + bob, cx - meio + I(4) + dx, I(19) + bob, Tons.Segunda);

            // braços: pendurados, erguidos (golpe 0), batendo no chão (golpe 1)
            int bracoTopo = topo - I(2), bracoBase = pose == PoseDoSprite.Golpe ? (q == 0 ? topo + I(8) : q == 1 ? 1 : I(6)) : I(8) + bob;
            int afasta = pose == PoseDoSprite.Golpe && q == 1 ? I(3) : 0;
            if (lado)
            {
                int bx = cx + I(1) + afasta;
                s.Retangulo(bx, Math.Min(bracoTopo, bracoBase), bx + I(4), Math.Max(bracoTopo, bracoBase), Tons.Segunda);
            }
            else
            {
                s.Retangulo(cx - meio - I(4) + dx, Math.Min(bracoTopo, bracoBase), cx - meio - 1 + dx, Math.Max(bracoTopo, bracoBase), Tons.Segunda);
                s.Retangulo(cx + meio + 1 + dx, Math.Min(bracoTopo, bracoBase), cx + meio + I(4) + dx, Math.Max(bracoTopo, bracoBase), Tons.SegundaSombra);
                s.Retangulo(cx - meio - I(3) + dx, topo, cx - meio - I(2) + dx, topo + I(2), Tons.Brilho);
                s.Retangulo(cx + meio + I(2) + dx, topo, cx + meio + I(3) + dx, topo + I(2), Tons.Brilho);
            }

            int oy = topo + I(3);
            byte olho = dano ? Tons.Contorno : Tons.Olho;
            if (d == DirecaoDoSprite.Frente)
            {
                s.Retangulo(cx - I(2) + dx, oy, cx - I(1) + dx, oy, olho);
                s.Retangulo(cx + I(1) + dx, oy, cx + I(2) + dx, oy, olho);
            }
            else if (lado) s.Retangulo(cx + I(2) + dx, oy, cx + I(3) + dx, oy, olho);
            else s.Retangulo(cx - I(1), topo + I(1), cx + I(1), topo + I(2), Tons.Brilho);
            s.Contornar();
            return s;
        }
    }
}
