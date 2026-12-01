using System;

namespace ALotOfDamage.Core
{
    // Peças em pixel art da abertura da batalha (RegrasDaTransicao): pinceladas de tinta, clarão em estrela e anel de choque.
    // Sem contorno: são luz e tinta branca por cima da arena, tingidas na Unity (branco ou dourado no preventivo).
    public static class DesenhosDaAbertura
    {
        // Pincelada deitada que nasce grossa à esquerda e afina rasgada até a ponta da direita, com farpas e respingos
        public static DesenhoEmPixels Pincelada(int semente)
        {
            const int largura = 64, altura = 16;
            var d = new DesenhoEmPixels(largura, altura);
            var r = new Random(semente);
            double fase = r.NextDouble() * Math.PI * 2, onda = 1 + r.NextDouble() * 1.5;
            for (int x = 0; x < largura; x++)
            {
                double resto = 1 - x / (double)largura;
                double meio = altura / 2.0 + Math.Sin(fase + x * 0.12) * onda;
                double raio = 5.5 * Math.Pow(resto, 0.8) + (r.Next(3) - 1) * 0.6;
                if (raio < 0.5) continue;
                int de = (int)Math.Round(meio - raio), ate = (int)Math.Round(meio + raio);
                for (int y = de; y <= ate; y++) d.Pintar(x, y, Tons.Branco);
                d.Pintar(x, ate, Tons.BaseLuz);   // sombra embaixo, a luz vem de cima
                if (raio > 2) d.Pintar(x, de, Tons.Brilho);
            }
            // farpas: riscos finos que escapam da tinta para a frente
            for (int i = 0; i < 4; i++)
            {
                int x0 = 6 + r.Next(30), y0 = 4 + r.Next(8);
                d.Linha(x0, y0, x0 + 10 + r.Next(16), y0 + r.Next(5) - 2, Tons.Branco);
            }
            for (int i = 0; i < 5; i++) d.Pintar(20 + r.Next(42), 1 + r.Next(altura - 2), Tons.Branco);
            return d;
        }

        // Clarão de quatro pontas, comprido na vertical, com miolo amarelado
        public static DesenhoEmPixels Estrela()
        {
            var d = new DesenhoEmPixels(32, 32);
            d.Poligono(Tons.Branco, 16, 0, 18, 14, 16, 31, 14, 14);
            d.Poligono(Tons.Branco, 2, 16, 14, 14, 30, 16, 14, 18);
            d.Poligono(Tons.BaseLuz, 10, 10, 16, 14, 22, 22, 14, 16);
            d.Poligono(Tons.BaseLuz, 22, 10, 16, 14, 10, 22, 18, 16);
            d.Elipse(15.5f, 15.5f, 4.5f, 4.5f, Tons.Branco);
            d.Elipse(15.5f, 15.5f, 2.5f, 2.5f, Tons.Brilho);
            return d;
        }

        // Anel de choque de dois pixels, mais grosso embaixo
        public static DesenhoEmPixels Anel()
        {
            var d = new DesenhoEmPixels(64, 64);
            for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
            {
                double dx = x - 31.5, dy = y - 31.5, dist = Math.Sqrt(dx * dx + dy * dy);
                double grossura = dy < 0 ? 2.6 : 1.6;
                if (dist <= 31 && dist >= 31 - grossura) d.Pintar(x, y, dist > 30 ? Tons.Branco : Tons.BaseLuz);
            }
            return d;
        }
    
        // Linhas de velocidade saindo do meio da tela, com o miolo vazio para a luta aparecer
        public static DesenhoEmPixels Velocidade(int semente)
        {
            const int lado = 96;
            var d = new DesenhoEmPixels(lado, lado);
            var r = new Random(semente);
            double centro = (lado - 1) / 2.0;
            for (int i = 0; i < 40; i++)
            {
                double angulo = r.NextDouble() * Math.PI * 2, de = 26 + r.NextDouble() * 14, ate = lado * 0.72;
                int x0 = (int)Math.Round(centro + Math.Cos(angulo) * de), y0 = (int)Math.Round(centro + Math.Sin(angulo) * de);
                int x1 = (int)Math.Round(centro + Math.Cos(angulo) * ate), y1 = (int)Math.Round(centro + Math.Sin(angulo) * ate);
                d.Linha(x0, y0, x1, y1, i % 3 == 0 ? Tons.BaseLuz : Tons.Branco);
            }
            return d;
        }
    }
}
