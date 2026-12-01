using System;
using System.Collections.Generic;

namespace ALotOfDamage.Core
{
    // Sorteio que se repete pela semente (xorshift): o servidor guarda a semente e qualquer um refaz a luta igual
    public sealed class SorteioComSemente : ISorteio
    {
        uint estado;

        public SorteioComSemente(int semente) => estado = (uint)semente ^ 0x9E3779B9u | 1u;

        public double Proximo()
        {
            estado ^= estado << 13;
            estado ^= estado >> 17;
            estado ^= estado << 5;
            return (estado >> 8) / (double)(1 << 24);
        }
    }

    // Quem entra no duelo: os atributos que o save dele dá, como no CalcularAtributos
    public class CombatenteDoDuelo
    {
        public string Nome = "", Aparencia = "";
        public AtributosDeCombate Atributos;
    }

    public enum TipoDeLance { Ataque, Habilidade, Ultimate, Follower, HabilidadeDoFollower, Veneno }

    // O que o cliente precisa para desenhar cada lado
    [Serializable]
    public class LutadorDoDuelo
    {
        public string Nome = "", Aparencia = "", FollowerId = "";
        public double Vida;
    }

    // Lado: 0 é quem desafiou, 1 o defensor. VidaDoAlvo é a vida do outro lado depois do lance
    [Serializable]
    public class LanceDoDuelo
    {
        public float Tempo;
        public int Lado;
        public TipoDeLance Tipo;
        public string Nome = "";
        public double Dano, VidaDoAlvo;
        public bool Critico;
    }

    [Serializable]
    public class RegistroDoDuelo
    {
        public int Semente;
        public bool Venceu;
        public float Duracao;
        public LutadorDoDuelo Desafiante = new LutadorDoDuelo(), Defensor = new LutadorDoDuelo();
        public List<LanceDoDuelo> Lances = new List<LanceDoDuelo>();
    }

    // Os dois lutam no Auto: ataque, habilidades da classe com recarga e recurso, ultimate, follower e passivas.
    // Tempo esgotado com os dois de pé: o defensor vence.
    public static class SimuladorDeDuelo
    {
        const float Passo = 0.1f;

        sealed class Lado
        {
            public CombatenteDoDuelo C;
            public DefinicaoDeClasse Classe;
            public CombateDeHabilidades Habilidades, DoFollower;
            public IReadOnlyList<DefinicaoDeHabilidade> ListaDaClasse, ListaDoFollower;
            public RecursoDeCombate Recurso;
            public double Vida, Golpe;
            public float ProximoAtaque, ProximoDoFollower;
            public int Combo;

            public double Multiplicador => Habilidades.MultiplicadorDeDano * (DoFollower?.MultiplicadorDeDano ?? 1);
            public double Critico => C.Atributos.ChanceCritica + Habilidades.CriticoExtra + (DoFollower?.CriticoExtra ?? 0);
            public double Duplo => Habilidades.ChanceDeGolpeDuplo + (DoFollower?.ChanceDeGolpeDuplo ?? 0);
        }

        public static RegistroDoDuelo Simular(ParametrosDaArena p, CombatenteDoDuelo desafiante, CombatenteDoDuelo defensor, int semente)
        {
            var sorteio = new SorteioComSemente(semente);
            var lados = new[] { Montar(p, desafiante), Montar(p, defensor) };
            var r = new RegistroDoDuelo { Semente = semente, Desafiante = Ficha(desafiante, lados[0]), Defensor = Ficha(defensor, lados[1]) };

            float t = 0;
            while (t < p.DuracaoDoDuelo - 0.0001f)
            {
                t = Math.Min(p.DuracaoDoDuelo, t + Passo);
                // quem age primeiro é sorteado a cada passo, para nenhum lado ter vantagem fixa
                int primeiro = sorteio.Proximo() < 0.5 ? 0 : 1;
                for (int k = 0; k < 2; k++)
                {
                    int i = (k + primeiro) % 2;
                    Agir(p, lados[i], lados[1 - i], i, t, sorteio, r.Lances);
                    if (lados[1 - i].Vida <= 0)
                    {
                        r.Venceu = i == 0;
                        r.Duracao = t;
                        return r;
                    }
                }
            }
            r.Duracao = p.DuracaoDoDuelo;
            return r;
        }

        static Lado Montar(ParametrosDaArena p, CombatenteDoDuelo c)
        {
            var a = c.Atributos;
            var recurso = new RecursoDeCombate(RegrasDoRecurso.DaClasse(a.Classe?.Id));
            var lista = RegrasDasHabilidades.Da(a.Classe);
            var doFollower = a.Follower == null ? null : RegrasDasHabilidades.DoFollower(a.Follower.Familia);
            return new Lado
            {
                C = c, Classe = a.Classe, Recurso = recurso,
                ListaDaClasse = lista, Habilidades = new CombateDeHabilidades(lista, recurso),
                ListaDoFollower = doFollower, DoFollower = doFollower == null ? null : new CombateDeHabilidades(doFollower),
                Vida = RegrasDaVidaDoHeroi.Maxima(a.DanoDoClick, a.DanoAutomatico) * p.VidaNoDuelo,
                Golpe = a.DanoDoClick + a.DanoAutomatico / p.AtaquesPorSegundo,
                ProximoAtaque = 1f / p.AtaquesPorSegundo, ProximoDoFollower = 1,
            };
        }

        static LutadorDoDuelo Ficha(CombatenteDoDuelo c, Lado l) =>
            new LutadorDoDuelo { Nome = c.Nome ?? "", Aparencia = c.Aparencia ?? "", FollowerId = c.Atributos.Follower?.Id ?? "", Vida = l.Vida };

        static void Agir(ParametrosDaArena p, Lado eu, Lado alvo, int lado, float t, ISorteio sorteio, List<LanceDoDuelo> lances)
        {
            void Bater(TipoDeLance tipo, string nome, double dano, bool critico = false)
            {
                if (dano > 0) dano *= 1 + p.VariacaoDoDano * (2 * sorteio.Proximo() - 1);
                alvo.Vida = Math.Max(0, alvo.Vida - dano);
                if (dano > 0) alvo.Recurso.AoLevarDano();
                lances.Add(new LanceDoDuelo { Tempo = t, Lado = lado, Tipo = tipo, Nome = nome ?? "", Dano = dano, Critico = critico, VidaDoAlvo = alvo.Vida });
            }

            double veneno = eu.Habilidades.Avancar(Passo) * eu.Golpe;
            double venenoDoFollower = (eu.DoFollower?.Avancar(Passo) ?? 0) * eu.C.Atributos.DanoDoFollower;
            if (veneno + venenoDoFollower > 0) Bater(TipoDeLance.Veneno, "Veneno", (veneno + venenoDoFollower) * eu.Multiplicador);
            if (alvo.Vida <= 0) return;

            if (t >= eu.ProximoAtaque)
            {
                eu.ProximoAtaque += 1f / p.AtaquesPorSegundo;
                eu.Combo++;
                bool critico = sorteio.Proximo() < eu.Critico;
                double dano = eu.Golpe * RegrasDePersonagem.MultiplicadorDaClasse(eu.Classe, eu.Combo) * eu.Multiplicador
                    * (critico ? RegrasDePoder.MultiplicadorCriticoPadrao : 1);
                if (RegrasDePersonagem.GolpeDuplo(eu.Classe, sorteio.Proximo()) || sorteio.Proximo() < eu.Duplo) dano *= 2;
                eu.Recurso.AoAtacar();
                eu.Habilidades.Carregar(p.CargaDaUltimatePorAtaque);
                Bater(TipoDeLance.Ataque, "", dano, critico);
                if (alvo.Vida <= 0) return;
            }

            int h = eu.Habilidades.PrimeiraPronta();
            if (h >= 0 && eu.Habilidades.Usar(h, out double golpe))
            {
                eu.Habilidades.Carregar(p.CargaDaUltimatePorHabilidade);
                Bater(TipoDeLance.Habilidade, eu.ListaDaClasse[h].Nome, golpe * eu.Golpe * eu.Multiplicador);
                if (alvo.Vida <= 0) return;
            }

            if (eu.Habilidades.GastarUltimate())
            {
                Bater(TipoDeLance.Ultimate, eu.Classe?.NomeDaUltimate ?? "Ultimate", (eu.Classe?.MultiplicadorDaUltimate ?? 50) * eu.Golpe * eu.Multiplicador);
                if (alvo.Vida <= 0) return;
            }

            if (eu.DoFollower == null) return;
            double doFollower = eu.C.Atributos.DanoDoFollower;
            if (t >= eu.ProximoDoFollower)
            {
                eu.ProximoDoFollower += 1;
                Bater(TipoDeLance.Follower, eu.C.Atributos.Follower.Nome, doFollower * eu.Multiplicador);
                if (alvo.Vida <= 0) return;
            }
            int f = eu.DoFollower.PrimeiraPronta();
            if (f >= 0 && eu.DoFollower.Usar(f, out double golpeDoFollower))
                Bater(TipoDeLance.HabilidadeDoFollower, eu.ListaDoFollower[f].Nome, golpeDoFollower * doFollower * eu.Multiplicador);
        }
    }
}
