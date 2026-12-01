using System;

namespace ALotOfDamage.Core
{
    // Barra do ciclo da mineração em pixel art (a picareta é desenhada na mão do herói, TipoDeArma.Picareta)
    public static class DesenhosDaMineracao
    {
        // Barra do ciclo: moldura de madeira com rebites dourados, enchimento com faixa de luz e pontilhado na divisa
        public static DesenhoEmPixels Barra(float andamento)
        {
            const int largura = 44, altura = 8;
            var d = new DesenhoEmPixels(largura, altura);
            d.Retangulo(0, 0, largura - 1, altura - 1, Tons.Segunda);
            d.Retangulo(0, 0, largura - 1, 0, Tons.SegundaSombra);
            d.Retangulo(2, 2, largura - 3, altura - 3, Tons.Contorno);
            int cheio = (int)Math.Round(Math.Max(0, Math.Min(1, andamento)) * (largura - 4));
            if (cheio > 0)
            {
                d.Retangulo(2, 2, 1 + cheio, altura - 3, Tons.Base);
                d.Retangulo(2, altura - 3, 1 + cheio, altura - 3, Tons.BaseLuz);
                d.Retangulo(2, 2, 1 + cheio, 2, Tons.BaseSombra);
                for (int y = 3; y < altura - 3; y += 2) d.Pintar(1 + cheio, y, Tons.BaseSombra);
            }
            foreach (int x in new[] { 1, largura - 2 }) { d.Pintar(x, 1, Tons.Dourado); d.Pintar(x, altura - 2, Tons.Dourado); }
            d.Contornar();
            return d;
        }
    }
}
