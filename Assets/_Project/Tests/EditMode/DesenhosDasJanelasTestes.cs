using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    public class DesenhosDasJanelasTestes
    {
        const int N = DesenhosDasJanelas.LadoDaMolduraDeJanela, F = DesenhosDasJanelas.FatiaDaMolduraDeJanela;

        [Test]
        public void A_moldura_de_janela_tem_contorno_por_fora_e_fundo_no_meio()
        {
            var d = DesenhosDasJanelas.MolduraDeJanela();
            Assert.AreEqual(N, d.Largura);
            Assert.AreEqual(N, d.Altura);
            Assert.AreEqual(Tons.Contorno, d.Em(N / 2, 0));
            Assert.AreEqual(Tons.Contorno, d.Em(0, N / 2));
            Assert.AreEqual(Tons.Base, d.Em(N / 2, N / 2));
            Assert.AreEqual(Tons.BaseLuz, DesenhosDasJanelas.MolduraDeJanela(true).Em(N / 2, N / 2));
        }

        [Test]
        public void A_luz_vem_de_cima_e_a_sombra_fica_embaixo()
        {
            var d = DesenhosDasJanelas.MolduraDeJanela();
            Assert.AreEqual(Tons.Brilho, d.Em(N / 2, N - 2));
            Assert.AreEqual(Tons.SegundaSombra, d.Em(N / 2, 1));
        }

        [Test]
        public void O_meio_de_cada_borda_e_igual_em_toda_a_parte_que_estica()
        {
            foreach (bool escolhida in new[] { false, true })
            {
                var d = DesenhosDasJanelas.MolduraDeJanela(escolhida);
                for (int i = F; i < N - F; i++)
                for (int k = 0; k < N; k++)
                {
                    Assert.AreEqual(d.Em(N / 2, k), d.Em(i, k), $"coluna {i}, linha {k}");
                    Assert.AreEqual(d.Em(k, N / 2), d.Em(k, i), $"linha {i}, coluna {k}");
                }
            }
        }

        [Test]
        public void Os_cantos_cabem_na_fatia_do_9_slice()
        {
            var d = DesenhosDasJanelas.MolduraDeJanela();
            // a joia do canto termina antes da fatia: a linha da fatia já é a borda lisa
            Assert.AreEqual(d.Em(N / 2, N - 6), d.Em(F, N - 6));
        }
    }
}
