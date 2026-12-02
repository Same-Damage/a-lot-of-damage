namespace ALotOfDamage.Core
{
    // O que cada NPC do salão diz de vez em quando, no balão de fala
    public static class FalasDaTaverna
    {
        public static string[] De(string npc)
        {
            switch (npc)
            {
                case "Taverneiro Bartolo": return new[] { "Senta, descansa, que a vida volta!", "Hidromel fresquinho!", "Quem quebrar caneca paga em dobro." };
                case "Bardo Lírio": return new[] { "~ Lá vem a Coroa partida... ~", "Uma moeda pela próxima canção?", "~ Rei Caído, rei caído... ~" };
                case "Dançarina Safira": return new[] { "Mais rápido, Lírio!", "Ninguém dança comigo?", "Hop! Hop!" };
                case "Garçonete Pipa": return new[] { "Já vai, já vai!", "Olha o caldo quente!", "As mesas de xadrez estão livres." };
                case "Velho Gusmão": return new[] { "Hic!", "No meu tempo o mar era mais raso...", "Xeque! ...digo, hic!" };
                case "Marujo Tonho": return new[] { "Terra à vista? Não, é a caneca.", "Aposto essência que te ganho no xadrez!", "Saúde!" };
                default: return new[] { "..." };
            }
        }

        // Escolhe a fala pelo número do sorteio em [0, 1)
        public static string Escolher(string npc, double sorte)
        {
            var falas = De(npc);
            int i = (int)(sorte * falas.Length);
            return falas[i < 0 ? 0 : i >= falas.Length ? falas.Length - 1 : i];
        }
    }
}
