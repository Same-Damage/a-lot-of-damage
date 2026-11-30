using System;

namespace ALotOfDamage.Core
{
    public enum TipoDeMissaoDiaria { VencerMonstros, ColetarRecursos, FabricarItens, DerrotarChefes }

    // Missão diária de um NPC da cidade: fazer algo hoje (desde a meia-noite UTC) e coletar com ele
    [Serializable]
    public class DefinicaoDeMissaoDiaria
    {
        public string Id;
        public string Npc;
        public string Fala;                 // o pedido, na voz do NPC
        public TipoDeMissaoDiaria Tipo;
        public int Meta = 10;
        public long Cristais = 10;
        public double VitoriasDeOuro = 10;  // ouro igual a tantas vitórias comuns no estágio atual
    }

    public static class RegrasDasMissoesDiarias
    {
        public static int Dia(long utcEmSegundos) => (int)Math.Floor(utcEmSegundos / 86400.0);

        public static int Dia(DateTime utc) => Dia((long)(utc - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds);

        static int Contador(Progresso p, TipoDeMissaoDiaria tipo)
        {
            switch (tipo)
            {
                case TipoDeMissaoDiaria.VencerMonstros: return p.Vitorias;
                case TipoDeMissaoDiaria.ColetarRecursos: return p.RecursosColetados;
                case TipoDeMissaoDiaria.FabricarItens: return p.ItensFabricados;
                default: return p.ChefesDerrotados;
            }
        }

        // Dia novo: o andamento passa a contar de agora e as coletas zeram. Devolve true se renovou
        public static bool Renovar(Progresso p, int dia)
        {
            if (p.DiaDasMissoes == dia) return false;
            var bases = new int[Enum.GetValues(typeof(TipoDeMissaoDiaria)).Length];
            for (int i = 0; i < bases.Length; i++) bases[i] = Contador(p, (TipoDeMissaoDiaria)i);
            p.ComecarDiaDasMissoes(dia, bases);
            return true;
        }

        // Quanto já foi feito hoje, sem passar da meta
        public static int Feito(Progresso p, DefinicaoDeMissaoDiaria m) =>
            Math.Min(m.Meta, Math.Max(0, Contador(p, m.Tipo) - p.BaseDaMissao((int)m.Tipo)));

        public static bool Pronta(Progresso p, DefinicaoDeMissaoDiaria m) => Feito(p, m) >= m.Meta;
    }

    public enum FaseDoDuelo { Contagem, Lutando, Terminado }

    public enum ResultadoDoDuelo { Vitoria, Derrota, Empate }

    // Duelo ao vivo na cidade: os dois se desafiam, começam juntos depois de uma contagem e clicam por 30 s.
    // Cada um calcula o próprio placar; placar acima do possível conta como zero
    public static class RegrasDoDuelo
    {
        public const double SegundosDeContagem = 3, SegundosDeLuta = 30;
        public const int CliquesPorSegundo = 15;
        const int PontosBase = 10, BonusMaximoDeCombo = 90;

        public static long PontosMaximos => (long)(CliquesPorSegundo * SegundosDeLuta) * (PontosBase + BonusMaximoDeCombo);

        public static bool Pareados(string meuId, string meuDesafio, string idDoOutro, string desafioDoOutro) =>
            !string.IsNullOrEmpty(meuId) && !string.IsNullOrEmpty(idDoOutro)
            && meuDesafio == idDoOutro && desafioDoOutro == meuId;

        // Cada lado marca quando viu o par formado; os dois chegam ao mesmo início
        public static double Inicio(double meuPronto, double prontoDoOutro) => Math.Max(meuPronto, prontoDoOutro) + SegundosDeContagem;

        public static FaseDoDuelo Fase(double agora, double inicio) =>
            agora < inicio ? FaseDoDuelo.Contagem : agora < inicio + SegundosDeLuta ? FaseDoDuelo.Lutando : FaseDoDuelo.Terminado;

        public static int PontosDoClique(int combo) => PontosBase + Math.Min(Math.Max(0, combo), BonusMaximoDeCombo);

        public static ResultadoDoDuelo Resultado(long meus, long deles)
        {
            if (meus > PontosMaximos || meus < 0) meus = 0;
            if (deles > PontosMaximos || deles < 0) deles = 0;
            return meus > deles ? ResultadoDoDuelo.Vitoria : meus < deles ? ResultadoDoDuelo.Derrota : ResultadoDoDuelo.Empate;
        }
    }
}
