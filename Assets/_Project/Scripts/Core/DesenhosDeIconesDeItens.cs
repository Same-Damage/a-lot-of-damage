namespace ALotOfDamage.Core
{
    // Ícones dos itens por slot, 24×24, no estilo dos ícones de menu. O metal é aço (Base*), o couro é Segunda*,
    // o ouro é Dourado/Brilho; a joia de cada item usa TomDaRaridade, que a interface pinta com a cor da raridade.
    public static partial class DesenhosDeIcones
    {
        public const byte TomDaRaridade = Tons.Olho;

        public static DesenhoEmPixels DoItem(SlotDeItem slot)
        {
            var s = new DesenhoEmPixels(Lado, Lado);
            switch (slot)
            {
                case SlotDeItem.Arma: Lamina(s); break;
                case SlotDeItem.Elmo: ElmoDeItem(s); break;
                case SlotDeItem.Peitoral: Peitoral(s); break;
                case SlotDeItem.Luvas: Manopla(s); break;
                case SlotDeItem.Botas: Bota(s); break;
                case SlotDeItem.Cinto: Cinto(s); break;
                case SlotDeItem.Anel: Anel(s); break;
                default: Colar(s); break;
            }
            s.Contornar();
            return s;
        }

        // Pedra no engaste de ouro, com o reflexo no alto à esquerda
        static void Joia(DesenhoEmPixels s, int x, int y, int raio = 1)
        {
            s.Elipse(x, y, raio + 1, raio + 1, Tons.Dourado);
            s.Elipse(x, y, raio + 0.4f, raio + 0.4f, TomDaRaridade);
            s.Pintar(x - 1, y + 1, Tons.Branco);
        }

        static void Recolorir(DesenhoEmPixels s, byte de, byte para, System.Func<int, int, bool> onde)
        {
            for (int y = 0; y < Lado; y++)
                for (int x = 0; x < Lado; x++)
                    if (s.Em(x, y) == de && onde(x, y)) s.Pintar(x, y, para);
        }

        // Espada longa na diagonal: lâmina com fio claro e sombra, guarda dourada, cabo de couro e pomo com joia
        static void Lamina(DesenhoEmPixels s)
        {
            for (int i = 0; i < 13; i++)
            {
                s.Pintar(8 + i, 9 + i, Tons.BaseLuz);
                s.Pintar(8 + i, 8 + i, Tons.Base);
                s.Pintar(9 + i, 8 + i, Tons.Base);
                s.Pintar(10 + i, 8 + i, Tons.BaseSombra);
            }
            s.Pintar(21, 21, Tons.Branco);
            s.Linha(3, 11, 11, 3, Tons.Dourado, 2);
            s.Linha(3, 12, 11, 4, Tons.Brilho);
            s.Linha(4, 4, 7, 7, Tons.Segunda, 2);
            s.Pintar(5, 6, Tons.SegundaSombra);
            s.Pintar(6, 5, Tons.SegundaSombra);
            Joia(s, 3, 3);
        }

        // Elmo fechado de frente: cúpula com crista de ouro, viseira em fenda, laterais em sombra e joia na testa
        static void ElmoDeItem(DesenhoEmPixels s)
        {
            s.Elipse(12, 12, 8, 9, Tons.Base);
            s.Retangulo(4, 2, 20, 12, Tons.Base);
            Recolorir(s, Tons.Base, Tons.BaseSombra, (x, y) => x >= 16);
            Recolorir(s, Tons.Base, Tons.BaseLuz, (x, y) => x <= 7 || (x <= 10 && y >= 15));
            s.Retangulo(11, 15, 13, 22, Tons.Dourado);
            s.Linha(11, 15, 11, 22, Tons.Brilho);
            s.Retangulo(5, 9, 19, 10, Tons.Contorno);
            s.Retangulo(11, 3, 13, 7, Tons.Contorno);
            s.Linha(4, 2, 20, 2, Tons.Dourado);
            s.Pintar(6, 5, Tons.Brilho);
            s.Pintar(18, 5, Tons.Dourado);
            Joia(s, 12, 13);
        }

        // Couraça: ombreiras redondas com friso, peito com quilha, faixa de placa e joia no centro
        static void Peitoral(DesenhoEmPixels s)
        {
            s.Retangulo(6, 3, 18, 19, Tons.Base);
            s.Elipse(5, 17, 4, 3, Tons.BaseLuz);
            s.Elipse(19, 17, 4, 3, Tons.BaseSombra);
            s.Retangulo(6, 3, 11, 19, Tons.BaseLuz);
            s.Retangulo(13, 3, 18, 19, Tons.BaseSombra);
            s.Retangulo(9, 19, 15, 21, Tons.Contorno);
            s.Linha(9, 19, 15, 19, Tons.Dourado);
            s.Linha(6, 8, 18, 8, Tons.Dourado);
            s.Linha(6, 5, 18, 5, Tons.Contorno);
            s.Linha(1, 15, 9, 15, Tons.Dourado);
            s.Linha(15, 15, 23, 15, Tons.Dourado);
            s.Pintar(7, 12, Tons.Brilho);
            Joia(s, 12, 12, 2);
        }

        // Manopla: punho de couro, dorso e dedos em placas de aço, polegar de lado e joia no dorso
        static void Manopla(DesenhoEmPixels s)
        {
            s.Retangulo(6, 2, 16, 8, Tons.Segunda);
            s.Retangulo(13, 2, 16, 8, Tons.SegundaSombra);
            s.Linha(6, 8, 16, 8, Tons.Dourado);
            s.Retangulo(5, 9, 17, 15, Tons.Base);
            s.Retangulo(5, 9, 8, 15, Tons.BaseLuz);
            s.Retangulo(14, 9, 17, 15, Tons.BaseSombra);
            for (int d = 0; d < 4; d++)
            {
                int x = 5 + d * 3;
                s.Retangulo(x, 16, x + 2, d == 0 || d == 3 ? 20 : 21, d < 2 ? Tons.BaseLuz : Tons.Base);
                s.Linha(x, 18, x + 2, 18, Tons.BaseSombra);
                s.Linha(x + 2, 16, x + 2, 21, Tons.Contorno);
            }
            s.Poligono(Tons.Base, 17, 10, 21, 13, 21, 15, 17, 14);
            s.Linha(18, 11, 20, 13, Tons.BaseLuz);
            Joia(s, 11, 12);
        }

        // Bota de cano alto: couro com dobra clara, caneleira de aço, sola escura e joia na caneleira
        static void Bota(DesenhoEmPixels s)
        {
            s.Retangulo(6, 3, 14, 21, Tons.Segunda);
            s.Poligono(Tons.Segunda, 6, 7, 6, 2, 21, 2, 21, 4, 16, 7);
            Recolorir(s, Tons.Segunda, Tons.SegundaSombra, (x, y) => x >= 12 && y >= 6 || y <= 3 && x >= 10);
            s.Retangulo(5, 1, 21, 1, Tons.Contorno);
            s.Retangulo(5, 18, 15, 21, Tons.Segunda);
            s.Linha(5, 21, 15, 21, Tons.Pele);
            s.Retangulo(7, 9, 13, 16, Tons.Base);
            s.Linha(7, 9, 7, 16, Tons.BaseLuz);
            s.Linha(13, 9, 13, 16, Tons.BaseSombra);
            s.Linha(7, 17, 13, 17, Tons.Dourado);
            Joia(s, 10, 13);
        }

        // Cinto de couro enrolado, com furos, fivela de ouro e joia no pino
        static void Cinto(DesenhoEmPixels s)
        {
            s.Elipse(12, 12, 10, 7, Tons.Segunda);
            s.Elipse(12, 12, 7.5f, 4.5f, Tons.Vazio);
            Recolorir(s, Tons.Segunda, Tons.SegundaSombra, (x, y) => y <= 11);
            for (int x = 4; x <= 20; x += 4) if (s.Em(x, 17) == Tons.Segunda) s.Pintar(x, 17, Tons.Contorno);
            s.Linha(5, 15, 9, 18, Tons.Pele);
            s.Retangulo(7, 2, 17, 9, Tons.Dourado);
            s.Retangulo(9, 4, 15, 7, Tons.SegundaSombra);
            s.Linha(7, 9, 17, 9, Tons.Brilho);
            s.Linha(7, 2, 7, 9, Tons.Brilho);
            s.Linha(17, 2, 17, 8, Tons.Segunda);
            Joia(s, 12, 6);
        }

        // Anel de ouro grosso visto em ângulo, com engaste de garras e pedra grande
        static void Anel(DesenhoEmPixels s)
        {
            s.Elipse(12, 9, 8, 6, Tons.Dourado);
            s.Elipse(12, 9, 5.5f, 3.5f, Tons.Vazio);
            Recolorir(s, Tons.Dourado, Tons.Segunda, (x, y) => x > 15 || y < 6);
            Recolorir(s, Tons.Dourado, Tons.Brilho, (x, y) => x < 8 && y > 9);
            s.Retangulo(8, 14, 16, 16, Tons.Dourado);
            s.Linha(8, 16, 16, 16, Tons.Brilho);
            s.Elipse(12, 19, 4, 3.5f, TomDaRaridade);
            s.Pintar(8, 17, Tons.Dourado);
            s.Pintar(16, 17, Tons.Dourado);
            s.Pintar(9, 22, Tons.Dourado);
            s.Pintar(15, 22, Tons.Dourado);
            s.Retangulo(10, 20, 11, 21, Tons.Branco);
        }

        // Colar: corrente de elos alternados em V, pingente de ouro e joia grande
        static void Colar(DesenhoEmPixels s)
        {
            for (int i = 0; i <= 8; i++)
            {
                int y = 21 - i - i / 2;
                s.Pintar(3 + i, y, i % 2 == 0 ? Tons.Dourado : Tons.Segunda);
                s.Pintar(21 - i, y, i % 2 == 0 ? Tons.Segunda : Tons.Dourado);
            }
            s.Poligono(Tons.Dourado, 12, 12, 17, 8, 12, 1, 7, 8);
            s.Linha(12, 12, 7, 8, Tons.Brilho);
            s.Linha(12, 1, 17, 8, Tons.Segunda);
            s.Elipse(12, 7, 3, 3.5f, TomDaRaridade);
            s.Pintar(11, 9, Tons.Branco);
            s.Pintar(11, 8, Tons.Branco);
        }
    }
}
