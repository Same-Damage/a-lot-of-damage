using System;

namespace ALotOfDamage.Core
{
    public enum EfeitoDeStatus { Envenenado, Sangrando, Queimando, Atordoado, Congelado }

    // Efeitos de status no inimigo da arena: quem aplica cada um, quanto duram e quanto dano por segundo causam
    public static class RegrasDosEfeitos
    {
        public const int Quantidade = 5;
        public const float DuracaoDoAtordoamento = 2;
        public const float DuracaoDoCongelamento = 3;
        public const float DuracaoDoSangramento = 4;
        public const float DuracaoDaQueimadura = 5;
        // vezes o dano base, por segundo
        public const double SangramentoPorSegundo = 0.5;
        public const double QueimaduraPorSegundo = 2;

        public static EfeitoDeStatus? DaHabilidade(TipoDeHabilidade tipo) =>
            tipo == TipoDeHabilidade.Veneno ? EfeitoDeStatus.Envenenado
            : tipo == TipoDeHabilidade.GolpeDuplo ? EfeitoDeStatus.Sangrando
            : tipo == TipoDeHabilidade.Critico ? EfeitoDeStatus.Atordoado
            : (EfeitoDeStatus?)null;

        // O follower aplica o efeito da família: o dragão queima (Brasas) e o espírito congela (Toque Etéreo)
        public static EfeitoDeStatus? DoFollower(FamiliaDoFollower familia, TipoDeHabilidade tipo) =>
            familia == FamiliaDoFollower.Dragao && tipo == TipoDeHabilidade.Veneno ? EfeitoDeStatus.Queimando
            : familia == FamiliaDoFollower.Espirito && tipo == TipoDeHabilidade.Golpe ? EfeitoDeStatus.Congelado
            : (EfeitoDeStatus?)null;

        public static EfeitoDeStatus? DaUltimate(string classeId) => classeId == "mago" ? EfeitoDeStatus.Queimando : (EfeitoDeStatus?)null;

        public static bool Para(EfeitoDeStatus e) => e == EfeitoDeStatus.Atordoado || e == EfeitoDeStatus.Congelado;

        public static string Nome(EfeitoDeStatus e) => e switch
        {
            EfeitoDeStatus.Envenenado => "ENVENENADO",
            EfeitoDeStatus.Sangrando => "SANGRANDO",
            EfeitoDeStatus.Queimando => "QUEIMANDO",
            EfeitoDeStatus.Atordoado => "ATORDOADO",
            _ => "CONGELADO",
        };
    }

    // Efeitos ativos num inimigo; o tempo entra por parâmetro
    public sealed class EfeitosNoInimigo
    {
        readonly float[] restante = new float[RegrasDosEfeitos.Quantidade];
        readonly double[] porSegundo = new double[RegrasDosEfeitos.Quantidade];
        readonly float[] acumulado = new float[RegrasDosEfeitos.Quantidade];

        public bool Tem(EfeitoDeStatus e) => restante[(int)e] > 0;
        public float Restante(EfeitoDeStatus e) => restante[(int)e];
        public double DanoPorSegundo(EfeitoDeStatus e) => porSegundo[(int)e];
        public bool Parado => Tem(EfeitoDeStatus.Atordoado) || Tem(EfeitoDeStatus.Congelado);

        // Reaplicar renova a duração e fica com o maior dano
        public void Aplicar(EfeitoDeStatus e, float duracao, double danoPorSegundo)
        {
            int i = (int)e;
            if (restante[i] <= 0) { acumulado[i] = 0; porSegundo[i] = 0; }
            restante[i] = Math.Max(restante[i], duracao);
            porSegundo[i] = Math.Max(porSegundo[i], danoPorSegundo);
        }

        // Passa o tempo e devolve o dano que venceu (cada efeito bate uma vez por segundo)
        public double Avancar(float dt)
        {
            double dano = 0;
            for (int i = 0; i < restante.Length; i++)
            {
                if (restante[i] <= 0) continue;
                acumulado[i] += Math.Min(dt, restante[i]);
                while (acumulado[i] >= 0.999f) { acumulado[i] -= 1; dano += porSegundo[i]; }
                restante[i] = restante[i] - dt < 0.001f ? 0 : restante[i] - dt;
            }
            return dano;
        }

        public void Limpar()
        {
            Array.Clear(restante, 0, restante.Length);
            Array.Clear(porSegundo, 0, porSegundo.Length);
            Array.Clear(acumulado, 0, acumulado.Length);
        }
    }

    // O chefe fica mais bravo em 2/3 e 1/3 da vida: ataca mais rápido e mais forte
    public static class RegrasDasFasesDoChefe
    {
        public const int Fases = 3;
        static readonly float[] intervalo = { 1f, 0.75f, 0.55f };
        static readonly double[] forca = { 1, 1.3, 1.6 };
        static readonly string[] nomes = { "", "O CHEFE SE ENFURECE!", "FÚRIA FINAL!" };

        public static int Fase(double fracaoDaVida) => fracaoDaVida <= 1 / 3.0 + 1e-9 ? 2 : fracaoDaVida <= 0.66 + 1e-9 ? 1 : 0;

        // multiplica o intervalo entre os ataques
        public static float IntervaloDeAtaque(int fase) => intervalo[Math.Max(0, Math.Min(Fases - 1, fase))];

        // multiplica o dano de cada golpe no herói
        public static double Forca(int fase) => forca[Math.Max(0, Math.Min(Fases - 1, fase))];

        public static string Anuncio(int fase) => nomes[Math.Max(0, Math.Min(Fases - 1, fase))];
    }
}
