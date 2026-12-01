using System.Collections.Generic;

namespace ALotOfDamage.Core
{
    public enum TipoDeConstrucao { Casa, Tenda, Torre, Muralha, EntradaDaMina, Fogueira }

    public struct Construcao
    {
        public TipoDeConstrucao Tipo;
        public float X, Z;      // metros no bloco
        public float Giro;      // graus
        public float Tamanho;   // comprimento da muralha (metros)
    }

    // O que há de construído em cada bloco, nos lugares em que a pintura do mundo mostra
    public static class ConstrucoesDoBloco
    {
        public const float LadoDaPintura = 1024;
        const float PorBloco = LadoDaPintura / MapaDosCamposVerdes.Lado;

        // Ponto da pintura em metros no bloco; "dentro" diz se ele cai neste bloco
        public static (float X, float Z, bool Dentro) NoBloco(RelevoDoBloco relevo, float u, float v)
        {
            float x = u / PorBloco - relevo.Coluna, y = v / PorBloco - relevo.Linha;
            return ((x - 0.5f) * relevo.Lado, (0.5f - y) * relevo.Lado, x >= 0 && x < 1 && y >= 0 && y < 1);
        }

        public static List<Construcao> Do(RelevoDoBloco relevo)
        {
            var lista = new List<Construcao>();
            void C(TipoDeConstrucao tipo, float u, float v, float giro = 0, float tamanho = 0)
            {
                var (x, z, dentro) = NoBloco(relevo, u, v);
                if (dentro) lista.Add(new Construcao { Tipo = tipo, X = x, Z = z, Giro = giro, Tamanho = tamanho });
            }

            foreach (var (u, v) in new[] { (770, 283), (762, 360), (875, 472), (612, 90) }) C(TipoDeConstrucao.EntradaDaMina, u, v);
            foreach (var (u, v) in new[] { (435, 872), (478, 860), (535, 858), (585, 855), (598, 886), (615, 910) }) C(TipoDeConstrucao.Tenda, u, v);
            C(TipoDeConstrucao.Fogueira, 458, 893);
            C(TipoDeConstrucao.Fogueira, 553, 880);
            C(TipoDeConstrucao.Casa, 360, 908);
            C(TipoDeConstrucao.Casa, 296, 475);
            C(TipoDeConstrucao.Torre, 897, 305);
            C(TipoDeConstrucao.Muralha, 932, 325, 90, 20);

            // as duas fortalezas: muralha nos fundos e nos lados, aberta para o sul, e torres nos cantos
            foreach (var (u, v) in new[] { (378, 225), (875, 590) })
            {
                C(TipoDeConstrucao.Muralha, u, v - 25, 0, 90);
                C(TipoDeConstrucao.Muralha, u - 22, v + 25, 0, 28);
                C(TipoDeConstrucao.Muralha, u + 22, v + 25, 0, 28);
                foreach (int lado in new[] { -34, 34 })
                {
                    C(TipoDeConstrucao.Muralha, u + lado, v, 90, 90);
                    C(TipoDeConstrucao.Torre, u + lado, v - 25);
                    C(TipoDeConstrucao.Torre, u + lado, v + 25);
                }
            }
            return lista;
        }
    }
}
