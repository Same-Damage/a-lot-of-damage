using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class DesenhosDaInterfaceTestes
    {
        [Test]
        public void Vidro_dos_orbes_fica_vazado_na_barra_para_o_liquido_aparecer()
        {
            var b = DesenhosDaInterface.Barra();
            Assert.AreEqual(Tons.Vazio, b.Em(DesenhosDaInterface.OrbeEsquerdoX, DesenhosDaInterface.OrbeY));
            Assert.AreEqual(Tons.Vazio, b.Em(DesenhosDaInterface.OrbeDireitoX - 10, DesenhosDaInterface.OrbeY + 5));
        }

        [Test]
        public void Casas_tem_fundo_escuro_e_aro_por_fora()
        {
            var b = DesenhosDaInterface.Barra();
            foreach (int x in DesenhosDaInterface.CasasX)
            {
                Assert.AreEqual(Tons.Pele, b.Em(x + 10, DesenhosDaInterface.CasaY + 8), x.ToString());
                Assert.AreEqual(Tons.Contorno, b.Em(x - 3, DesenhosDaInterface.CasaY + 10), x.ToString());
            }
        }

        [Test]
        public void Casas_nao_se_sobrepoem()
        {
            var x = DesenhosDaInterface.CasasX;
            for (int i = 1; i < x.Length; i++)
                Assert.GreaterOrEqual(x[i] - x[i - 1], DesenhosDaInterface.LadoDaCasa + 4);
        }

        [Test]
        public void Vidro_e_uma_esfera_com_reflexo()
        {
            var v = DesenhosDaInterface.Vidro();
            int c = DesenhosDaInterface.RaioDoVidro;
            Assert.AreEqual(Tons.Vazio, v.Em(0, 0));
            Assert.AreNotEqual(Tons.Vazio, v.Em(c, c));
            Assert.AreEqual(Tons.Branco, v.Em(c - 9, c + 9));
        }
    }
}
