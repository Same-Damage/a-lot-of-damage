namespace ALotOfDamage.Core
{
    public enum TipoDeTextura { Liso, Tijolo, Telha, Lajota, Tabua, Agua, Grama }

    // Texturas em pixel art que ladrilham (16 x 16), em três tons da cor do material: Base, BaseSombra e BaseLuz.
    // Cobrem os prédios e o chão da cidade (e o que mais for low-poly)
    public static class TexturasEmPixels
    {
        public const int Lado = 16;

        public static DesenhoEmPixels Criar(TipoDeTextura tipo)
        {
            var d = new DesenhoEmPixels(Lado, Lado);
            d.Retangulo(0, 0, Lado - 1, Lado - 1, Tons.Base);
            switch (tipo)
            {
                case TipoDeTextura.Tijolo:
                    // duas fileiras de tijolos com rejunte embaixo de cada uma; a de cima desencontrada
                    for (int f = 0; f < 2; f++)
                    {
                        int y0 = f * Lado / 2, desvio = f == 0 ? 0 : Lado / 4;
                        d.Retangulo(0, y0, Lado - 1, y0, Tons.BaseSombra);
                        for (int x = desvio; x < Lado; x += Lado / 2) d.Retangulo(x, y0, x, y0 + Lado / 2 - 1, Tons.BaseSombra);
                        d.Retangulo(desvio + 1, y0 + Lado / 2 - 1, desvio + 3, y0 + Lado / 2 - 1, Tons.BaseLuz);
                    }
                    break;
                case TipoDeTextura.Telha:
                    // fileiras de telhas arredondadas, com sombra embaixo e brilho em cima
                    for (int f = 0; f < 4; f++)
                    {
                        int y0 = f * 4, desvio = f % 2 == 0 ? 0 : 2;
                        d.Retangulo(0, y0, Lado - 1, y0, Tons.BaseSombra);
                        for (int x = desvio; x < Lado; x += 4) d.Pintar(x, y0 + 1, Tons.BaseSombra);
                        for (int x = desvio + 2; x < Lado; x += 4) d.Pintar(x, y0 + 3, Tons.BaseLuz);
                    }
                    break;
                case TipoDeTextura.Lajota:
                    d.Retangulo(0, 0, Lado - 1, 0, Tons.BaseSombra);
                    d.Retangulo(0, 0, 0, Lado - 1, Tons.BaseSombra);
                    d.Retangulo(Lado / 2, 1, Lado / 2, Lado / 2, Tons.BaseSombra);
                    d.Retangulo(1, Lado / 2, Lado - 1, Lado / 2, Tons.BaseSombra);
                    d.Pintar(3, 3, Tons.BaseLuz);
                    d.Pintar(11, 12, Tons.BaseLuz);
                    d.Pintar(12, 4, Tons.BaseLuz);
                    break;
                case TipoDeTextura.Tabua:
                    for (int x = 0; x < Lado; x += 4)
                    {
                        d.Retangulo(x, 0, x, Lado - 1, Tons.BaseSombra);
                        d.Pintar(x + 2, (x * 5) % Lado, Tons.BaseSombra);   // nó da madeira
                        d.Retangulo(x + 1, (x * 3) % Lado, x + 1, (x * 3) % Lado + 2, Tons.BaseLuz);
                    }
                    break;
                case TipoDeTextura.Agua:
                    for (int y = 0; y < Lado; y += 4)
                    {
                        int desvio = (y / 4) * 5 % Lado;
                        for (int i = 0; i < 4; i++) d.Pintar((desvio + i) % Lado, y + 1, Tons.BaseLuz);
                        for (int i = 0; i < 3; i++) d.Pintar((desvio + 8 + i) % Lado, y + 3, Tons.BaseSombra);
                    }
                    break;
                case TipoDeTextura.Grama:
                    for (int i = 0; i < 14; i++)
                    {
                        int x = (i * 7 + 3) % Lado, y = (i * 11 + 5) % Lado;
                        d.Pintar(x, y, Tons.BaseLuz);
                        d.Pintar(x, (y + 1) % Lado, Tons.BaseSombra);
                    }
                    break;
                default:
                    for (int i = 0; i < 10; i++) d.Pintar((i * 5 + 2) % Lado, (i * 9 + 1) % Lado, i % 2 == 0 ? Tons.BaseSombra : Tons.BaseLuz);
                    break;
            }
            return d;
        }
    }
}
