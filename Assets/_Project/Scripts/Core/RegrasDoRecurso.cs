using System;

namespace ALotOfDamage.Core
{
    public enum TipoDeRecurso { Mana, Energia, Furia }

    // Recurso que as habilidades da classe gastam: mana (mago) regenera devagar, energia regenera rápido,
    // fúria (guerreiro) começa vazia e só enche batendo e apanhando
    public static class RegrasDoRecurso
    {
        public const float RegeneracaoDaMana = 6;
        public const float RegeneracaoDaEnergia = 14;
        public const float FuriaPorAtaque = 9;
        public const float FuriaPorDano = 12;

        public static TipoDeRecurso DaClasse(string classeId)
        {
            switch (classeId)
            {
                case "mago": return TipoDeRecurso.Mana;
                case "ladino":
                case "arqueira":
                case "lanceiro": return TipoDeRecurso.Energia;
                default: return TipoDeRecurso.Furia;
            }
        }

        public static string Nome(TipoDeRecurso tipo) =>
            tipo == TipoDeRecurso.Mana ? "Mana" : tipo == TipoDeRecurso.Energia ? "Energia" : "Fúria";

        // Custo padrão de uma habilidade: as de recarga longa custam mais
        public static double CustoPadrao(float recarga) => Math.Round(recarga * 2 + 8);
    }

    public sealed class RecursoDeCombate
    {
        public const float Maximo = 100;

        public RecursoDeCombate(TipoDeRecurso tipo)
        {
            Tipo = tipo;
            Atual = tipo == TipoDeRecurso.Furia ? 0 : Maximo;
        }

        public TipoDeRecurso Tipo { get; }
        public double Atual { get; private set; }

        public bool Pode(double custo) => Atual >= custo;

        public bool Gastar(double custo)
        {
            if (!Pode(custo)) return false;
            Atual -= custo;
            return true;
        }

        public void Avancar(float dt)
        {
            if (Tipo == TipoDeRecurso.Mana) Somar(RegrasDoRecurso.RegeneracaoDaMana * dt);
            else if (Tipo == TipoDeRecurso.Energia) Somar(RegrasDoRecurso.RegeneracaoDaEnergia * dt);
        }

        public void AoAtacar() { if (Tipo == TipoDeRecurso.Furia) Somar(RegrasDoRecurso.FuriaPorAtaque); }

        public void AoLevarDano() { if (Tipo == TipoDeRecurso.Furia) Somar(RegrasDoRecurso.FuriaPorDano); }

        void Somar(double v) => Atual = Math.Min(Maximo, Atual + v);
    }

    // O inimigo tira uma fração da vida máxima do herói a cada golpe; a luta vira corrida contra o tempo.
    // Cair não tira nada: o herói só volta ao mapa sem a recompensa da luta.
    public static class RegrasDaVidaDoHeroi
    {
        public const double FracaoPorGolpe = 0.06;
        public const double FracaoPorGolpeDoChefe = 0.09;
        const double VidaPorDano = 25;

        public static double Maxima(double danoDoClick, double danoAutomatico) =>
            Math.Max(100, Math.Round((danoDoClick + danoAutomatico) * VidaPorDano));
    }

    public sealed class VidaDoHeroi
    {
        public VidaDoHeroi(double maxima)
        {
            Maxima = maxima;
            Atual = maxima;
        }

        public double Maxima { get; }
        public double Atual { get; private set; }
        public bool Caiu => Atual <= 0;

        // Devolve se o herói caiu com este golpe
        // forca: multiplica o golpe (fases do chefe)
        public bool LevarGolpe(bool chefe, double forca = 1)
        {
            if (Caiu) return false;
            double dano = Maxima * forca * (chefe ? RegrasDaVidaDoHeroi.FracaoPorGolpeDoChefe : RegrasDaVidaDoHeroi.FracaoPorGolpe);
            // sobra de arredondamento conta como zero
            Atual = Atual - dano < Maxima * 1e-9 ? 0 : Atual - dano;
            return Caiu;
        }

        public void Restaurar() => Atual = Maxima;
    }
}
