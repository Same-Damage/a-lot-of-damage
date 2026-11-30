using System;

namespace ALotOfDamage.Core
{
    // Tons de um desenho em pixel art. O desenho guarda só o tom; a cor de cada tom vem de quem o mostra
    // (cor da região, do monstro, do follower, da raridade da arma)
    public static class Tons
    {
        public const byte Vazio = 0, Contorno = 1,
            Base = 2, BaseSombra = 3, BaseLuz = 4,
            Segunda = 5, SegundaSombra = 6,
            Pele = 7, PeleSombra = 8,
            Cabelo = 9, CabeloSombra = 10,
            Dourado = 11, Arma = 12, ArmaLuz = 13,
            Olho = 14, Brilho = 15, Branco = 16;

        public const int Quantidade = 17;
    }

    // Grade de pixels; y = 0 é o pé do desenho e fora da grade é Vazio
    public sealed class DesenhoEmPixels
    {
        public readonly int Largura, Altura;
        public readonly byte[] Pixels;

        public DesenhoEmPixels(int largura, int altura)
        {
            Largura = largura;
            Altura = altura;
            Pixels = new byte[largura * altura];
        }

        public byte Em(int x, int y) =>
            x < 0 || y < 0 || x >= Largura || y >= Altura ? Tons.Vazio : Pixels[y * Largura + x];

        public void Pintar(int x, int y, byte tom)
        {
            if (x >= 0 && y >= 0 && x < Largura && y < Altura) Pixels[y * Largura + x] = tom;
        }

        public void Retangulo(int x0, int y0, int x1, int y1, byte tom)
        {
            for (int y = Math.Min(y0, y1); y <= Math.Max(y0, y1); y++)
            for (int x = Math.Min(x0, x1); x <= Math.Max(x0, x1); x++)
                Pintar(x, y, tom);
        }

        public void Elipse(float cx, float cy, float rx, float ry, byte tom)
        {
            for (int y = (int)Math.Floor(cy - ry); y <= (int)Math.Ceiling(cy + ry); y++)
            for (int x = (int)Math.Floor(cx - rx); x <= (int)Math.Ceiling(cx + rx); x++)
            {
                double dx = (x - cx) / rx, dy = (y - cy) / ry;
                if (dx * dx + dy * dy <= 1) Pintar(x, y, tom);
            }
        }

        // Polígono cheio; os vértices vêm em pares x, y
        public void Poligono(byte tom, params int[] xy)
        {
            int n = xy.Length / 2;
            for (int y = 0; y < Altura; y++)
            for (int x = 0; x < Largura; x++)
            {
                bool dentro = false;
                for (int i = 0, j = n - 1; i < n; j = i++)
                {
                    int xi = xy[2 * i], yi = xy[2 * i + 1], xj = xy[2 * j], yj = xy[2 * j + 1];
                    if (yi > y != yj > y && x < (xj - xi) * (y - yi) / (double)(yj - yi) + xi) dentro = !dentro;
                }
                if (dentro) Pintar(x, y, tom);
            }
            // as arestas entram junto, para pontas finas não sumirem
            for (int i = 0, j = n - 1; i < n; j = i++) Linha(xy[2 * j], xy[2 * j + 1], xy[2 * i], xy[2 * i + 1], tom);
        }

        // Linha de Bresenham,com espessura em pixels (para baixo e para a direita)
        public void Linha(int x0, int y0, int x1, int y1, byte tom, int espessura = 1)
        {
            int dx = Math.Abs(x1 - x0), dy = -Math.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1, erro = dx + dy;
            while (true)
            {
                for (int a = 0; a < espessura; a++)
                for (int b = 0; b < espessura; b++)
                    Pintar(x0 + a, y0 - b, tom);
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * erro;
                if (e2 >= dy) { erro += dy; x0 += sx; }
                if (e2 <= dx) { erro += dx; y0 += sy; }
            }
        }

        // Pinta só onde já há o tom "de", trocando por "para" (sombra numa parte, por exemplo)
        public void Trocar(int x0, int y0, int x1, int y1, byte de, byte para)
        {
            for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
                if (Em(x, y) == de) Pintar(x, y, para);
        }

        // Contorno escuro por fora de tudo que foi desenhado (menos embaixo, onde o desenho pisa no chão)
        public void Contornar()
        {
            var original = (byte[])Pixels.Clone();
            byte Original(int x, int y) => x < 0 || y < 0 || x >= Largura || y >= Altura ? Tons.Vazio : original[y * Largura + x];
            for (int y = 0; y < Altura; y++)
            for (int x = 0; x < Largura; x++)
            {
                if (original[y * Largura + x] != Tons.Vazio) continue;
                bool encosta = Ocupado(Original(x - 1, y)) || Ocupado(Original(x + 1, y)) || Ocupado(Original(x, y - 1)) || Ocupado(Original(x, y + 1));
                if (encosta) Pixels[y * Largura + x] = Tons.Contorno;
            }
        }

        static bool Ocupado(byte tom) => tom != Tons.Vazio && tom != Tons.Contorno;
    }
}
