using System;
using System.Collections.Generic;

namespace ALotOfDamage.Core
{
    // Nível do herói: experiência das vitórias (mais por estágio, chefe e monstro dourado). Não zera na Ascensão
    public static class RegrasDoNivel
    {
        public const int NivelMaximo = 200;

        public static long ExperienciaDaVitoria(int estagio, bool chefe, bool dourado) =>
            (10 + 2L * Math.Max(1, estagio)) * (chefe ? 5 : 1) * (dourado ? RegrasDoMonstroDourado.MultiplicadorDeRecompensa : 1);

        // Experiência total para chegar ao nível n (nível 1 = 0); cada nível pede um pouco mais que o anterior
        public static long ExperienciaAte(int nivel)
        {
            long total = 0;
            for (int n = 2; n <= Math.Min(nivel, NivelMaximo); n++) total += (long)Math.Round(60 * Math.Pow(n - 1, 1.45));
            return total;
        }

        public static int Nivel(long experiencia)
        {
            int n = 1;
            while (n < NivelMaximo && experiencia >= ExperienciaAte(n + 1)) n++;
            return n;
        }
    }

    public enum ResultadoDaArvore { Pode, JaLiberada, NivelBaixo, SemPontos, FaltaAnterior, NaoExiste }

    // Uma habilidade na árvore: ramo (0 a 2, cada um nasce de uma habilidade inicial) e degrau (0 = inicial)
    public sealed class NoDaArvore
    {
        public DefinicaoDeHabilidade Habilidade;
        public int Ramo, Degrau, NivelMinimo, Pontos;
        public string Requer;   // id da habilidade de antes no mesmo ramo
    }

    // Árvore de habilidades de cada classe: 3 iniciais e 6 para liberar com pontos de nível (1 ponto por nível
    // depois do 1). O jogador equipa 3 das liberadas nas casas 1, 2 e 3 da barra de batalha
    public static class RegrasDaArvore
    {
        public const int Casas = 3;
        static readonly int[] NivelDoDegrau = { 1, 5, 15 };
        static readonly int[] PontosDoDegrau = { 0, 1, 2 };

        static DefinicaoDeHabilidade H(string id, string nome, TipoDeHabilidade tipo, float recarga, double valor, float duracao = 0) =>
            RegrasDasHabilidades.H(id, nome, tipo, recarga, valor, duracao);

        // as novas de cada ramo: [ramo][degrau 1 e 2]
        static readonly Dictionary<string, DefinicaoDeHabilidade[][]> novas = new Dictionary<string, DefinicaoDeHabilidade[][]>
        {
            [Progresso.ClassePadrao] = new[]
            {
                new[] { H("fenda_sismica", "Fenda Sísmica", TipoDeHabilidade.Golpe, 10, 16), H("executar", "Executar", TipoDeHabilidade.Golpe, 18, 34) },
                new[] { H("furia_cega", "Fúria Cega", TipoDeHabilidade.Critico, 14, 0.35, 6), H("estandarte", "Estandarte de Batalha", TipoDeHabilidade.ReforcoDeDano, 20, 0.9, 8) },
                new[] { H("redemoinho", "Redemoinho", TipoDeHabilidade.GolpeDuplo, 14, 0.5, 6), H("terremoto", "Terremoto", TipoDeHabilidade.Golpe, 20, 40) },
            },
            ["mago"] = new[]
            {
                new[] { H("lanca_de_chamas", "Lança de Chamas", TipoDeHabilidade.Golpe, 9, 14), H("supernova", "Supernova", TipoDeHabilidade.Golpe, 22, 45) },
                new[] { H("corrente_de_raios", "Corrente de Raios", TipoDeHabilidade.GolpeDuplo, 14, 0.5, 6), H("tempestade_arcana", "Tempestade Arcana", TipoDeHabilidade.Golpe, 20, 40) },
                new[] { H("mente_afiada", "Mente Afiada", TipoDeHabilidade.ReforcoDeDano, 14, 0.6, 6), H("sobrecarga", "Sobrecarga", TipoDeHabilidade.Critico, 20, 0.5, 6) },
            },
            ["arqueira"] = new[]
            {
                new[] { H("flecha_perfurante", "Flecha Perfurante", TipoDeHabilidade.Golpe, 9, 14), H("tiro_do_falcao", "Tiro do Falcão", TipoDeHabilidade.Golpe, 20, 40) },
                new[] { H("flechas_gemeas", "Flechas Gêmeas", TipoDeHabilidade.GolpeDuplo, 14, 0.5, 6), H("flecha_venenosa", "Flecha Venenosa", TipoDeHabilidade.Veneno, 18, 4, 6) },
                new[] { H("olho_de_lince", "Olho de Lince", TipoDeHabilidade.Critico, 14, 0.3, 6), H("cacada", "Caçada", TipoDeHabilidade.ReforcoDeDano, 20, 0.8, 8) },
            },
            ["ladino"] = new[]
            {
                new[] { H("golpe_nas_costas", "Golpe nas Costas", TipoDeHabilidade.Golpe, 9, 14), H("assassinato", "Assassinato", TipoDeHabilidade.Golpe, 20, 42) },
                new[] { H("lamina_toxica", "Lâmina Tóxica", TipoDeHabilidade.Veneno, 12, 5, 6), H("praga", "Praga", TipoDeHabilidade.Veneno, 22, 9, 8) },
                new[] { H("passo_sombrio", "Passo Sombrio", TipoDeHabilidade.Critico, 14, 0.35, 6), H("mil_cortes", "Mil Cortes", TipoDeHabilidade.GolpeDuplo, 20, 0.9, 6) },
            },
            ["lanceiro"] = new[]
            {
                new[] { H("estocada_dupla", "Estocada Dupla", TipoDeHabilidade.GolpeDuplo, 12, 0.5, 6), H("lanca_trovejante", "Lança Trovejante", TipoDeHabilidade.Golpe, 20, 40) },
                new[] { H("ciclone", "Ciclone", TipoDeHabilidade.Golpe, 12, 18), H("varredura", "Varredura", TipoDeHabilidade.Golpe, 18, 30) },
                new[] { H("postura_firme", "Postura Firme", TipoDeHabilidade.ReforcoDeDano, 14, 0.7, 8), H("ponto_vital", "Ponto Vital", TipoDeHabilidade.Critico, 20, 0.4, 6) },
            },
        };

        static readonly Dictionary<string, List<NoDaArvore>> cache = new Dictionary<string, List<NoDaArvore>>();

        static string Classe(string classeId) => classeId != null && novas.ContainsKey(classeId) ? classeId : Progresso.ClassePadrao;

        public static IReadOnlyList<NoDaArvore> Da(string classeId)
        {
            string c = Classe(classeId);
            if (cache.TryGetValue(c, out var nos)) return nos;
            nos = new List<NoDaArvore>();
            var iniciais = RegrasDasHabilidades.Da(new DefinicaoDeClasse { Id = c });
            for (int r = 0; r < Casas; r++)
            {
                var inicial = iniciais[r];
                nos.Add(new NoDaArvore { Habilidade = inicial, Ramo = r, Degrau = 0, NivelMinimo = 1 });
                string antes = inicial.Id;
                for (int d = 1; d <= 2; d++)
                {
                    var h = novas[c][r][d - 1];
                    nos.Add(new NoDaArvore { Habilidade = h, Ramo = r, Degrau = d, NivelMinimo = NivelDoDegrau[d], Pontos = PontosDoDegrau[d], Requer = antes });
                    antes = h.Id;
                }
            }
            cache[c] = nos;
            return nos;
        }

        static NoDaArvore No(string classeId, string id)
        {
            foreach (var n in Da(classeId)) if (n.Habilidade.Id == id) return n;
            return null;
        }

        public static bool Liberada(string classeId, Progresso p, string id)
        {
            var n = No(classeId, id);
            return n != null && (n.Degrau == 0 || p.HabilidadeLiberada(id));
        }

        public static int Gastos(string classeId, Progresso p)
        {
            int g = 0;
            foreach (var n in Da(classeId)) if (n.Degrau > 0 && p.HabilidadeLiberada(n.Habilidade.Id)) g += n.Pontos;
            return g;
        }

        public static int Pontos(string classeId, Progresso p) => Math.Max(0, p.NivelDoHeroi - 1 - Gastos(classeId, p));

        public static ResultadoDaArvore PodeLiberar(string classeId, Progresso p, string id)
        {
            var n = No(classeId, id);
            if (n == null) return ResultadoDaArvore.NaoExiste;
            if (Liberada(classeId, p, id)) return ResultadoDaArvore.JaLiberada;
            if (!Liberada(classeId, p, n.Requer)) return ResultadoDaArvore.FaltaAnterior;
            if (p.NivelDoHeroi < n.NivelMinimo) return ResultadoDaArvore.NivelBaixo;
            if (Pontos(classeId, p) < n.Pontos) return ResultadoDaArvore.SemPontos;
            return ResultadoDaArvore.Pode;
        }

        public static bool Liberar(string classeId, Progresso p, string id)
        {
            if (PodeLiberar(classeId, p, id) != ResultadoDaArvore.Pode) return false;
            p.LiberarHabilidade(id);
            return true;
        }

        // As 3 habilidades das casas 1 a 3; casa vazia ou com habilidade que não vale mais usa a inicial do ramo
        public static IReadOnlyList<DefinicaoDeHabilidade> Equipadas(string classeId, Progresso p)
        {
            var nos = Da(classeId);
            var r = new DefinicaoDeHabilidade[Casas];
            var usadas = new HashSet<string>();
            for (int i = 0; i < Casas; i++)
            {
                string id = p.HabilidadeNaCasa(i);
                if (id != null && Liberada(classeId, p, id) && usadas.Add(id)) r[i] = No(classeId, id).Habilidade;
            }
            for (int i = 0; i < Casas; i++)
            {
                if (r[i] != null) continue;
                foreach (var n in nos)
                    if (n.Degrau == 0 && n.Ramo == i && usadas.Add(n.Habilidade.Id)) { r[i] = n.Habilidade; break; }
                if (r[i] != null) continue;
                foreach (var n in nos)
                    if (Liberada(classeId, p, n.Habilidade.Id) && usadas.Add(n.Habilidade.Id)) { r[i] = n.Habilidade; break; }
            }
            return r;
        }

        // Põe a habilidade na casa; se ela já estava em outra casa, as duas trocam de lugar
        public static bool Equipar(string classeId, Progresso p, int casa, string id)
        {
            if (casa < 0 || casa >= Casas || !Liberada(classeId, p, id)) return false;
            var atuais = Equipadas(classeId, p);
            var ids = new string[Casas];
            for (int i = 0; i < Casas; i++) ids[i] = atuais[i].Id;
            int onde = Array.IndexOf(ids, id);
            if (onde >= 0) ids[onde] = ids[casa];
            ids[casa] = id;
            for (int i = 0; i < Casas; i++) p.ColocarHabilidadeNaCasa(i, ids[i]);
            return true;
        }
    }

    // Monstro dourado: nasce raro no mapa, brilha, foge se não for atacado a tempo e paga muito mais
    public static class RegrasDoMonstroDourado
    {
        public const double Chance = 0.01;
        public const float SegundosAteFugir = 30;
        public const int MultiplicadorDeRecompensa = 10;
        public const long Cristais = 25;
        public const string Cor = "#FFD24A";

        // sorteio em [0, 1)
        public static bool Nasce(double sorteio) => sorteio < Chance;
    }
}
