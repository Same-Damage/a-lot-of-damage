namespace ALotOfDamage.Core
{
    // Grupos do menu do mapa, na ordem do carrossel
    public enum CategoriaDoMenu { Equipamento, Companheiros, Poder, Mundo }

    public static class RegrasDoMenu
    {
        public static readonly string[] Nomes = { "Equipamento", "Companheiros", "Poder", "Mundo" };
        public const int Categorias = 4;

        public static int Vizinha(int atual, int passo, int total) => ((atual + passo) % total + total) % total;

        // O botão Herói abre as categorias do personagem; o Mundo, o que é online e social
        public static bool DoHeroi(CategoriaDoMenu c) => c != CategoriaDoMenu.Mundo;

        // Saída cúbica: começa rápido e assenta devagar
        public static float Suavizar(float t)
        {
            if (t <= 0) return 0;
            if (t >= 1) return 1;
            float u = 1 - t;
            return 1 - u * u * u;
        }
    }
}
