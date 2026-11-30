using System;
using System.Collections.Generic;

namespace ALotOfDamage.Core
{
    public enum CenaDaIntro { Ilhas, Coroa, CoroaPartida, Monstros, ReiCaido, Heroi }

    public class TrechoDaIntro
    {
        public CenaDaIntro Cena;
        public string Texto;
        public float Segundos;
    }

    // Abertura do jogo: a história em poucas cenas, com o texto aparecendo letra por letra
    public static class RegrasDaIntro
    {
        public const float LetrasPorSegundo = 32;

        public static readonly IReadOnlyList<TrechoDaIntro> Cenas = new[]
        {
            new TrechoDaIntro { Cena = CenaDaIntro.Ilhas, Segundos = 5.5f, Texto = "Num mar sem fim, ilhas de terra guardam reinos, portos e lendas." },
            new TrechoDaIntro { Cena = CenaDaIntro.Coroa, Segundos = 5f, Texto = "Sobre todas elas brilhava a Coroa Celeste, que mantinha mar e céu em paz." },
            new TrechoDaIntro { Cena = CenaDaIntro.CoroaPartida, Segundos = 5f, Texto = "Até o dia em que ela se partiu." },
            new TrechoDaIntro { Cena = CenaDaIntro.Monstros, Segundos = 5.5f, Texto = "Os fragmentos caíram pelas ilhas, e onde caíram, os monstros despertaram." },
            new TrechoDaIntro { Cena = CenaDaIntro.ReiCaido, Segundos = 5.5f, Texto = "O Rei Caído caça cada pedaço da coroa para governar o mar e o céu." },
            new TrechoDaIntro { Cena = CenaDaIntro.Heroi, Segundos = 6f, Texto = "Mas um náufrago acaba de acordar numa praia... e a jornada é sua." },
        };

        public static string TextoAte(string texto, float segundos)
        {
            int n = (int)Math.Floor(Math.Max(0, segundos) * LetrasPorSegundo);
            return n >= texto.Length ? texto : texto.Substring(0, n);
        }
    }

    // A abertura aparece na primeira vez que o jogo abre neste aparelho, ou quando a pessoa pede para ver de novo
    public class AberturaDoJogo
    {
        readonly IPreferenciasDoAparelho preferencias;
        bool deNovo;

        public AberturaDoJogo(IPreferenciasDoAparelho preferencias) => this.preferencias = preferencias;

        public bool Mostrar => deNovo || !preferencias.IntroVista;

        public void VerDeNovo() => deNovo = true;

        public void Terminou()
        {
            deNovo = false;
            preferencias.MarcarIntroVista();
        }
    }

    // Desenhos da abertura: a Coroa Celeste (inteira e se partindo) e os fragmentos
    public static class DesenhosDaIntro
    {
        // etapa 0 = inteira; 1 e 2 = partida, com as metades cada vez mais longe
        public static DesenhoEmPixels Coroa(int etapa)
        {
            var d = new DesenhoEmPixels(56, 36);
            int vao = etapa <= 0 ? 0 : etapa == 1 ? 3 : 8;
            for (int lado = -1; lado <= 1; lado += 2)
            {
                int desvio = lado * vao / 2, queda = etapa >= 2 ? 3 : 0;
                // aro
                for (int x = 0; x < 20; x++)
                {
                    int px = lado < 0 ? 27 - x + desvio : 28 + x + desvio;
                    d.Retangulo(px, 4 - queda, px, 11 - queda, Tons.Dourado);
                    if (x % 5 == 2) d.Pintar(px, 7 - queda, Tons.Brilho);
                }
                // três pontas por metade, a do meio mais alta
                foreach (var (x, h) in new[] { (3, 14), (10, 20), (17, 11) })
                {
                    int px = lado < 0 ? 27 - x + desvio : 28 + x + desvio;
                    for (int y = 0; y < h; y++)
                    {
                        int w = Math.Max(0, 2 - y * 3 / h);
                        d.Retangulo(px - w, 12 + y - queda, px + w, 12 + y - queda, Tons.Dourado);
                    }
                    d.Elipse(px, 12 + h - queda, 1.5f, 1.5f, Tons.Brilho);
                }
            }
            d.Trocar(0, 0, 55, 6, Tons.Dourado, Tons.BaseSombra);
            d.Contornar();
            return d;
        }

        public static DesenhoEmPixels Fragmento()
        {
            var d = new DesenhoEmPixels(10, 10);
            d.Linha(5, 1, 8, 5, Tons.Brilho, 2);
            d.Linha(5, 1, 2, 6, Tons.Brilho, 2);
            d.Linha(2, 6, 8, 5, Tons.Dourado);
            d.Pintar(5, 4, Tons.Branco);
            d.Contornar();
            return d;
        }
    }
}
