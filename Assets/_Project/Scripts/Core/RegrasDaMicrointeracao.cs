using System;

namespace ALotOfDamage.Core
{
    public enum EstadoDoBotao { Normal, Sobre, Pressionado, Desabilitado }

    // Microinterações dos botões: o botão cresce um pouco sob o cursor, afunda ao apertar,
    // e dá um pulinho ao soltar
    public static class RegrasDaMicrointeracao
    {
        public const double EscalaSobre = 1.06, EscalaPressionado = 0.92;
        public const double DuracaoDoPulo = 0.2, AlturaDoPulo = 0.08;
        public const double Velocidade = 18;

        public static double EscalaAlvo(EstadoDoBotao e) => e switch
        {
            EstadoDoBotao.Sobre => EscalaSobre,
            EstadoDoBotao.Pressionado => EscalaPressionado,
            _ => 1,
        };

        // Aproxima o valor atual do alvo sem depender da taxa de quadros
        public static double Seguir(double atual, double alvo, double segundos)
        {
            if (segundos <= 0) return atual;
            return atual + (alvo - atual) * (1 - Math.Exp(-segundos * Velocidade));
        }

        // Pulinho depois do clique: sobe e volta em DuracaoDoPulo segundos
        public static double Pulo(double segundosDesdeOClique)
        {
            if (segundosDesdeOClique < 0 || segundosDesdeOClique >= DuracaoDoPulo) return 0;
            return AlturaDoPulo * Math.Sin(Math.PI * segundosDesdeOClique / DuracaoDoPulo);
        }

        // Nada mais a animar: o Update pode dormir
        public static bool Parado(double escala, EstadoDoBotao e, double segundosDesdeOClique) =>
            Math.Abs(escala - EscalaAlvo(e)) < 0.001 && segundosDesdeOClique >= DuracaoDoPulo;
    }
}
