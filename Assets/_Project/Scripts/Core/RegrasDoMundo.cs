using System.Collections.Generic;

namespace ALotOfDamage.Core
{
    public enum Direcao { Norte, Leste, Sul, Oeste }

    public static class RegrasDoMundo
    {
        // E9, o acampamento inicial na praia sul
        public const int ColunaInicial = 4, LinhaInicial = 8;

        public static Direcao Oposta(Direcao d) => (Direcao)(((int)d + 2) % 4);

        // A primeira região da campanha (Campos Verdes) é o mundo em blocos; as outras seguem na ilha gerada
        public static bool UsaBlocos(IReadOnlyList<DefinicaoDeRegiao> regioes, DefinicaoDeRegiao regiao) =>
            regiao != null && regioes != null && regioes.Count > 0 && regioes[0] == regiao;
    }
}
