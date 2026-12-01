using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    public class PaletaDoJogoTestes
    {
        [Test]
        public void A_paleta_tem_26_cores_diferentes()
        {
            Assert.AreEqual(26, PaletaDoJogo.Todas.Length);
            CollectionAssert.AllItemsAreUnique(PaletaDoJogo.Todas);
        }

        [Test]
        public void Hex_escreve_a_cor_em_maiusculas_com_cerquilha()
        {
            Assert.AreEqual("#E6DAC5", PaletaDoJogo.Hex(PaletaDoJogo.Pergaminho));
            Assert.AreEqual("#202020", PaletaDoJogo.Hex(PaletaDoJogo.Breu));
        }

        [Test]
        public void Mais_proxima_devolve_a_propria_cor_quando_ela_esta_na_paleta()
        {
            foreach (int c in PaletaDoJogo.Todas) Assert.AreEqual(c, PaletaDoJogo.MaisProxima(c));
        }

        [Test]
        public void Mais_proxima_leva_uma_cor_solta_para_o_tom_vizinho()
        {
            Assert.AreEqual(PaletaDoJogo.Breu, PaletaDoJogo.MaisProxima(0x000000));
            Assert.AreEqual(PaletaDoJogo.Pergaminho, PaletaDoJogo.MaisProxima(0xffffff));
            Assert.AreEqual(PaletaDoJogo.Musgo, PaletaDoJogo.MaisProxima(0x99cc55));
        }

        [Test]
        public void As_raridades_usam_cores_da_paleta()
        {
            foreach (Raridade r in System.Enum.GetValues(typeof(Raridade)))
                CollectionAssert.Contains(System.Array.ConvertAll(PaletaDoJogo.Todas, PaletaDoJogo.Hex), RegrasDosItens.CorDaRaridade(r));
        }
    }
}
