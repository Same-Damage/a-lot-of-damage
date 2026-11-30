using System;

namespace ALotOfDamage.Core
{
    // Cidade online: o que vem dos outros jogadores é conferido antes de aparecer
    public static class RegrasDaCidade
    {
        public const int MaximoPorSala = 20;
        public const float Raio = 30f;                  // área onde se anda
        public const float EnviosPorSegundo = 5f;
        public const float DistanciaMinima = 0.15f;     // andou menos que isso, não envia
        public const float DistanciaDoSalto = 9f;       // atrasou mais que isso: aparece direto no lugar

        // Coliseu do duelo: longe da praça, na mesma cena (a sala online continua a mesma)
        public const float CentroDoColiseuX = 0, CentroDoColiseuZ = 160, RaioDoColiseu = 14;
        const float AfastamentoNoDuelo = 6;

        // Cada duelista fica de um lado; os dois chegam à mesma divisão comparando os ids
        public static (float x, float z) LugarNoColiseu(string meuId, string idDoOutro)
        {
            float lado = string.CompareOrdinal(meuId ?? "", idDoOutro ?? "") < 0 ? -1 : 1;
            return (CentroDoColiseuX + lado * AfastamentoNoDuelo, CentroDoColiseuZ);
        }

        public static bool DeveEnviar(float distancia, float segundosDesdeOUltimo) =>
            distancia >= DistanciaMinima && segundosDesdeOUltimo >= 1f / EnviosPorSegundo;

        // Ponto válido dentro da cidade; false para números impossíveis
        public static bool Ponto(ref float x, ref float z)
        {
            if (float.IsNaN(x) || float.IsInfinity(x) || float.IsNaN(z) || float.IsInfinity(z)) return false;
            double cx = x - CentroDoColiseuX, cz = z - CentroDoColiseuZ;
            if (Math.Sqrt(cx * cx + cz * cz) <= RaioDoColiseu) return true;
            double d = Math.Sqrt((double)x * x + (double)z * z);
            if (d > Raio)
            {
                x = (float)(x / d * Raio);
                z = (float)(z / d * Raio);
            }
            return true;
        }

        public static string NomeParaMostrar(string nome)
        {
            string s = RegrasDaGuilda.NomeLimpo(nome);
            return s.Length <= 30 ? s : s.Substring(0, 30);
        }
    }
}
