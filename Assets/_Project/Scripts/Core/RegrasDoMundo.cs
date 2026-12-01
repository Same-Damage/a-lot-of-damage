namespace ALotOfDamage.Core
{
    public enum Direcao { Norte, Leste, Sul, Oeste }

    public static class RegrasDoMundo
    {
        public static Direcao Oposta(Direcao d) => (Direcao)(((int)d + 2) % 4);
    }
}
