using System;

namespace ALotOfDamage.Core
{
    // Zoom da câmera do mapa e da cidade: distância até o jogador, em passos. O jogador escolhe livremente como quer
    // jogar, de colado no herói até a ilha inteira; os extremos só existem para a câmera não entrar no herói
    // nem sumir no infinito
    public static class RegrasDaCamera
    {
        public const float DistanciaMinima = 1.5f, DistanciaMaxima = 1000, DistanciaPadrao = 30;
        const float FatorPorPasso = 0.85f;

        public static float Limitar(float distancia) =>
            float.IsNaN(distancia) || float.IsInfinity(distancia) ? DistanciaPadrao : Math.Max(DistanciaMinima, Math.Min(DistanciaMaxima, distancia));

        // Passos positivos aproximam (diminuem a distância)
        public static float Zoom(float distancia, float passos) => Limitar(Limitar(distancia) * (float)Math.Pow(FatorPorPasso, passos));
    }

    // Mini mapa: norte (+z) para cima, o centro do mapa no meio, em pixels por metro
    public static class RegrasDoMiniMapa
    {
        public const float PixelsPorMetroMinimo = 0.5f, PixelsPorMetroMaximo = 8f;
        const float FatorPorPasso = 1.5f;

        // Graus a partir do norte, no sentido do relógio, do último passo; parado ou teletransportado, não muda
        public static float Rumo(float dx, float dz, float anterior)
        {
            float d = dx * dx + dz * dz;
            return d < 0.000001f || d > 25 ? anterior : (float)(Math.Atan2(dx, dz) * 180 / Math.PI);
        }

        public static string Coordenada(float x, float z) => $"X {(int)Math.Round(x)}  Z {(int)Math.Round(z)}";

        // Posição na tela (relativa ao centro); fora do raio, fica presa na borda e "dentro" vem false
        public static (float x, float y, bool dentro) ParaTela(float mundoX, float mundoZ, float centroX, float centroZ, float pixelsPorMetro, float raio)
        {
            float x = (mundoX - centroX) * pixelsPorMetro, y = (mundoZ - centroZ) * pixelsPorMetro;
            float d = (float)Math.Sqrt(x * x + y * y);
            if (d <= raio) return (x, y, true);
            return (x / d * raio, y / d * raio, false);
        }

        public static (float x, float z) ParaMundo(float telaX, float telaY, float centroX, float centroZ, float pixelsPorMetro) =>
            (centroX + telaX / pixelsPorMetro, centroZ + telaY / pixelsPorMetro);

        public static float Zoom(float pixelsPorMetro, int passos) =>
            Math.Max(PixelsPorMetroMinimo, Math.Min(PixelsPorMetroMaximo, pixelsPorMetro * (float)Math.Pow(FatorPorPasso, passos)));
    }
}
