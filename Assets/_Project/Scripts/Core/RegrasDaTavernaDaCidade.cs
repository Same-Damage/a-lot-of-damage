using System;

namespace ALotOfDamage.Core
{
    // Taverna da praça: a porta fica na cidade e o salão é uma cena própria, com sala online separada.
    // Coordenadas em metros, chão em y = 0; o salão é um retângulo centrado na origem
    public static class RegrasDaTavernaDaCidade
    {
        public const string TipoDaSala = "taverna";

        // Na cidade: a porta da taverna (prédio ao norte da praça) e onde o herói aparece ao sair
        public const float PortaNaCidadeX = 0, PortaNaCidadeZ = 18.6f, SaidaNaCidadeX = 0, SaidaNaCidadeZ = 16.2f;
        public const float DistanciaDaPorta = 2.6f;

        // Salão
        public const float MeiaLargura = 19, MeioFundo = 14;
        public const float PortaX = 0, PortaZ = -MeioFundo + 0.6f, ChegadaX = 0, ChegadaZ = -MeioFundo + 3.2f;

        // Mesas de xadrez: centro de cada uma; os assentos ficam a leste e a oeste
        public static readonly (float x, float z)[] Mesas =
        {
            (-12, -5), (-12, 2), (-6, -5), (-6, 2),
        };
        public const float AfastamentoDoAssento = 1.5f, DistanciaParaSentar = 1.4f;

        public static (float x, float z) Assento(int mesa, CorNoXadrez cor)
        {
            var m = Mesas[mesa];
            return (m.x + (cor == CorNoXadrez.Brancas ? -AfastamentoDoAssento : AfastamentoDoAssento), m.z);
        }

        public static string IdDaMesa(string sala, int mesa) =>
            (string.IsNullOrEmpty(sala) ? "local" : sala.Length > 40 ? sala.Substring(0, 40) : sala) + "-" + mesa;

        // Mesa (e lado) do assento mais perto, dentro da distância para sentar; -1 se nenhuma
        public static int MesaPerto(float x, float z, out CorNoXadrez lado)
        {
            lado = CorNoXadrez.Brancas;
            int melhor = -1;
            float menor = DistanciaParaSentar;
            for (int i = 0; i < Mesas.Length; i++)
            foreach (CorNoXadrez c in new[] { CorNoXadrez.Brancas, CorNoXadrez.Pretas })
            {
                var a = Assento(i, c);
                float d = (float)Math.Sqrt((a.x - x) * (a.x - x) + (a.z - z) * (a.z - z));
                if (d > menor) continue;
                menor = d; melhor = i; lado = c;
            }
            return melhor;
        }

        public static bool PertoDaSaida(float x, float z) =>
            Math.Abs(x - PortaX) <= DistanciaDaPorta && Math.Abs(z - PortaZ) <= DistanciaDaPorta;

        public static bool PertoDaPortaNaCidade(float x, float z) =>
            (x - PortaNaCidadeX) * (x - PortaNaCidadeX) + (z - PortaNaCidadeZ) * (z - PortaNaCidadeZ) <= DistanciaDaPorta * DistanciaDaPorta;

        // Ponto dentro do salão (o que vem da rede é preso às paredes); false para números impossíveis
        public static bool Ponto(ref float x, ref float z)
        {
            if (float.IsNaN(x) || float.IsInfinity(x) || float.IsNaN(z) || float.IsInfinity(z)) return false;
            x = Math.Max(-MeiaLargura + 1, Math.Min(MeiaLargura - 1, x));
            z = Math.Max(-MeioFundo + 1, Math.Min(MeioFundo - 1, z));
            return true;
        }
    }
}
