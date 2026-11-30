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
    
        [Test]
        public void Pecas_das_janelas_tem_contorno_e_luz_em_cima_a_esquerda()
        {
            var l = DesenhosDasJanelas.Losango();
            int c = DesenhosDasJanelas.LadoDoLosango / 2;
            Assert.AreEqual(Tons.Pele, l.Em(c, c));                    // miolo escuro para o número
            Assert.AreEqual(Tons.Contorno, l.Em(c, 0));                 // ponta de baixo contornada
            Assert.AreEqual(Tons.Brilho, l.Em(c - 7, c + 10));          // face de cima à esquerda na luz

            var m = DesenhosDasJanelas.MolduraDeIcone();
            int n = DesenhosDasJanelas.LadoDaMoldura;
            Assert.AreEqual(Tons.Contorno, m.Em(0, n / 2));
            Assert.AreEqual(Tons.Brilho, m.Em(n / 2, n - 2));            // bisel de cima claro
            Assert.AreEqual(Tons.SegundaSombra, m.Em(n / 2, 1));         // bisel de baixo em sombra

            var e = DesenhosDasJanelas.Encaixe();
            int k = DesenhosDasJanelas.LadoDoEncaixe / 2;
            Assert.AreEqual(Tons.Pele, e.Em(k, k));

            var p = DesenhosDasJanelas.Pedestal();
            Assert.AreEqual(DesenhosDasJanelas.LarguraDoPedestal, p.Largura);
            Assert.AreNotEqual(Tons.Vazio, p.Em(p.Largura / 2, p.Altura / 2));
        }
    }
}
