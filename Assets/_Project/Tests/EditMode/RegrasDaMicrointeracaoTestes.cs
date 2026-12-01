using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    public class RegrasDaMicrointeracaoTestes
    {
        [Test]
        public void O_botao_cresce_sob_o_cursor_e_afunda_ao_apertar()
        {
            Assert.AreEqual(1, RegrasDaMicrointeracao.EscalaAlvo(EstadoDoBotao.Normal));
            Assert.Greater(RegrasDaMicrointeracao.EscalaAlvo(EstadoDoBotao.Sobre), 1);
            Assert.Less(RegrasDaMicrointeracao.EscalaAlvo(EstadoDoBotao.Pressionado), 1);
            Assert.AreEqual(1, RegrasDaMicrointeracao.EscalaAlvo(EstadoDoBotao.Desabilitado));
        }

        [Test]
        public void Seguir_chega_ao_alvo_sem_passar_e_nao_depende_dos_quadros()
        {
            double umPasso = RegrasDaMicrointeracao.Seguir(1, 2, 0.1);
            double doisPassos = RegrasDaMicrointeracao.Seguir(RegrasDaMicrointeracao.Seguir(1, 2, 0.05), 2, 0.05);
            Assert.AreEqual(umPasso, doisPassos, 1e-9);
            Assert.Greater(umPasso, 1);
            Assert.LessOrEqual(umPasso, 2);
            Assert.AreEqual(1, RegrasDaMicrointeracao.Seguir(1, 2, 0));
        }

        [Test]
        public void O_pulo_comeca_e_termina_em_zero_e_sobe_no_meio()
        {
            Assert.AreEqual(0, RegrasDaMicrointeracao.Pulo(0), 1e-9);
            Assert.AreEqual(RegrasDaMicrointeracao.AlturaDoPulo, RegrasDaMicrointeracao.Pulo(RegrasDaMicrointeracao.DuracaoDoPulo / 2), 1e-9);
            Assert.AreEqual(0, RegrasDaMicrointeracao.Pulo(RegrasDaMicrointeracao.DuracaoDoPulo));
            Assert.AreEqual(0, RegrasDaMicrointeracao.Pulo(-1));
        }

        [Test]
        public void Parado_so_quando_chegou_ao_alvo_e_o_pulo_acabou()
        {
            Assert.IsTrue(RegrasDaMicrointeracao.Parado(1, EstadoDoBotao.Normal, 1));
            Assert.IsFalse(RegrasDaMicrointeracao.Parado(1, EstadoDoBotao.Sobre, 1));
            Assert.IsFalse(RegrasDaMicrointeracao.Parado(1, EstadoDoBotao.Normal, 0.05));
        }
    }
}
