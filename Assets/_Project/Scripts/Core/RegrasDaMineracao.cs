using System;

namespace ALotOfDamage.Core
{
    public struct AvancoDaMineracao
    {
        public int Ciclos;        // ciclos completos neste passo
        public double Andamento;  // fração do próximo ciclo (0 a 1)
    }

    // Mineração longa nos veios: o herói golpeia sozinho enquanto está no veio, e cada ciclo rende uma fração
    // do material. Clicar adianta o ciclo; parar de clicar só deixa de adiantar. Só com o jogo aberto.
    public static class RegrasDaMineracao
    {
        public const int FracoesPorUnidade = 10;
        public const int NivelMaximoDaPicareta = 20;
        public const double CicloPorClique = 0.2;
        public const string MinerioDaPicaretaId = "minerio_de_ferro";

        public static bool EVeio(DefinicaoDeRecurso r) => r != null && r.Forma == FormaDoRecurso.Veio;

        // Cada nível da picareta deixa o golpe 15% mais rápido
        public static double SegundosPorCiclo(DefinicaoDeRecurso r, int nivelDaPicareta) =>
            Math.Max(0.1, r.SegundosPorCiclo) / (1 + 0.15 * (Math.Max(1, nivelDaPicareta) - 1));

        public static AvancoDaMineracao Avancar(double andamento, double segundos, int cliques, double segundosPorCiclo)
        {
            double total = Math.Max(0, andamento) + Math.Max(0, segundos) / Math.Max(0.1, segundosPorCiclo)
                           + Math.Max(0, cliques) * CicloPorClique;
            int ciclos = (int)Math.Floor(total);
            return new AvancoDaMineracao { Ciclos = ciclos, Andamento = total - ciclos };
        }

        // Um ciclo rende uma fração; o veio não dá mais do que tem
        public static int FracoesDoCiclo(int ciclos, int reservaRestante) => Math.Max(0, Math.Min(ciclos, reservaRestante));

        public static long Cristais(DefinicaoDeRecurso r, int unidades) => (long)Math.Max(0, r.CristaisPorUnidade) * Math.Max(0, unidades);

        public static bool PodeMelhorar(int nivel) => nivel < NivelMaximoDaPicareta;
        public static double OuroDaPicareta(int nivel) => 300 * Math.Pow(1.8, Math.Max(1, nivel) - 1);
        public static int MinerioDaPicareta(int nivel) => 3 * Math.Max(1, nivel);
    }
}
