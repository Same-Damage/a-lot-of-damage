using System;

namespace ALotOfDamage.Core
{
    // Paleta base do jogo inteiro (TY - Celestial Sapien 26, de Toby_Yasha): interface, ícones e arte nova
    // usam só estas 26 cores. Os nomes dizem o tom, não o uso; o uso fica no TemaVisual.
    public static class PaletaDoJogo
    {
        public const int Pergaminho = 0xe6dac5;
        public const int Areia = 0xe4c183;
        public const int Mostarda = 0xb1993a;
        public const int Cobre = 0xca7c3b;
        public const int Madeira = 0x80592e;
        public const int Ferrugem = 0x9c4429;
        public const int Vinho = 0x682c32;
        public const int Lavanda = 0x9f81c5;
        public const int Malva = 0x7a6260;
        public const int Couro = 0x5a4439;
        public const int Ardosia = 0x4f4d60;
        public const int Ameixa = 0x443236;
        public const int Carvao = 0x302b25;
        public const int Musgo = 0x96c359;
        public const int Oliva = 0x606a40;
        public const int Pinho = 0x416553;
        public const int PinhoEscuro = 0x2c403c;
        public const int Pedra = 0x919284;
        public const int PedraEscura = 0x666861;
        public const int Chumbo = 0x444d4e;
        public const int Grafite = 0x353535;
        public const int Breu = 0x202020;
        public const int Ceu = 0x7899bf;
        public const int Mar = 0x407685;
        public const int Noite = 0x2f4063;
        public const int Sombra = 0x32293c;

        public static readonly int[] Todas =
        {
            Pergaminho, Areia, Mostarda, Cobre, Madeira, Ferrugem, Vinho, Lavanda, Malva, Couro, Ardosia, Ameixa, Carvao,
            Musgo, Oliva, Pinho, PinhoEscuro, Pedra, PedraEscura, Chumbo, Grafite, Breu, Ceu, Mar, Noite, Sombra,
        };

        // "#RRGGBB", para rich text e para quem guarda cor em texto
        public static string Hex(int rgb) => "#" + (rgb & 0xffffff).ToString("X6");

        // A cor da paleta mais perto de uma cor qualquer (distância no RGB): serve para trazer arte antiga para a paleta
        public static int MaisProxima(int rgb)
        {
            int r = (rgb >> 16) & 0xff, g = (rgb >> 8) & 0xff, b = rgb & 0xff;
            int melhor = Todas[0], menor = int.MaxValue;
            foreach (int c in Todas)
            {
                int dr = ((c >> 16) & 0xff) - r, dg = ((c >> 8) & 0xff) - g, db = (c & 0xff) - b;
                int d = dr * dr + dg * dg + db * db;
                if (d < menor) { menor = d; melhor = c; }
            }
            return melhor;
        }
    }
}
