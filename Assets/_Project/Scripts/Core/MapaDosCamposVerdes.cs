using System.Collections.Generic;

namespace ALotOfDamage.Core
{
    public enum TipoDeBloco { Mar, Costa, Floresta, Fortaleza, Mina, Campo, Ruina, Lago, Brejo, Pantano, Acampamento, Covil }

    // A grade 10×10 dos Campos Verdes (docs/mundo-campos-verdes.md): coluna 0 = A (oeste), linha 0 = 1 (norte)
    public static class MapaDosCamposVerdes
    {
        public const int Lado = 10;

        static readonly string[] Linhas =
        {
            "Ma Ma Ma Ma Cv Cv Cv Ma Ma Ma",
            "Ma Co Fl Fl Cv Cv Cv Fl Ru Ma",
            "Ma Fl Fl Fo Fl Mi Mi Mi Ca Ma",
            "Ma Fl Fl Ca Ca Mi Mi Mi Mi Co",
            "Ma Fl Ca Ca La La Mi Ru Mi Ma",
            "Ma Br Br Ca La La Fl Ru Fo Ma",
            "Ma Br Br Ca Ca Ca Ca Ca Ru Ma",
            "Ma Br Br Fl Fl Fl Fl Pa Pa Ma",
            "Ma Co Ca Ca Ac Ac Ca Pa Pa Ma",
            "Ma Ma Ma Ma Co Co Ma Ma Ma Ma",
        };

        const string Codigos = "Ma Co Fl Fo Mi Ca Ru La Br Pa Ac Cv";

        public static TipoDeBloco Tipo(int coluna, int linha) =>
            coluna < 0 || linha < 0 || coluna >= Lado || linha >= Lado
                ? TipoDeBloco.Mar
                : (TipoDeBloco)(Codigos.IndexOf(Linhas[linha].Substring(coluna * 3, 2)) / 3);

        public static bool Andavel(int coluna, int linha) => Tipo(coluna, linha) != TipoDeBloco.Mar;

        // Tipos de terra do mapa, na ordem do enum: as etiquetas do mapa do mundo
        public static List<TipoDeBloco> Etiquetas()
        {
            var tipos = new List<TipoDeBloco>();
            for (int l = 0; l < Lado; l++)
            for (int c = 0; c < Lado; c++)
            {
                var t = Tipo(c, l);
                if (t != TipoDeBloco.Mar && !tipos.Contains(t)) tipos.Add(t);
            }
            tipos.Sort();
            return tipos;
        }

        public static List<(int Coluna, int Linha)> Blocos(TipoDeBloco tipo)
        {
            var blocos = new List<(int, int)>();
            for (int l = 0; l < Lado; l++)
            for (int c = 0; c < Lado; c++)
                if (Tipo(c, l) == tipo) blocos.Add((c, l));
            return blocos;
        }

        public static string NomeDoTipo(TipoDeBloco tipo)
        {
            switch (tipo)
            {
                case TipoDeBloco.Ruina: return "Ruína";
                case TipoDeBloco.Pantano: return "Pântano";
                default: return tipo.ToString();
            }
        }

        public static string Nome(int coluna, int linha) => $"{(char)('A' + coluna)}{linha + 1}";

        public static (int Coluna, int Linha) Vizinho(int coluna, int linha, Direcao d) =>
            (coluna + (d == Direcao.Leste ? 1 : d == Direcao.Oeste ? -1 : 0), linha + (d == Direcao.Sul ? 1 : d == Direcao.Norte ? -1 : 0));

        public static bool TemPassagem(int coluna, int linha, Direcao d)
        {
            var (c, l) = Vizinho(coluna, linha, d);
            return Andavel(c, l);
        }
    }
}
