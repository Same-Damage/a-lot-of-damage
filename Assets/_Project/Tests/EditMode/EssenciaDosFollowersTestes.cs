using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    public class EssenciaDosFollowersTestes
    {
        [Test]
        public void Essencia_soma_e_volta_do_save()
        {
            var p = new Progresso();
            p.ReceberEssencia(30);
            p.ReceberEssencia(-5);
            Assert.AreEqual(30, p.Essencia);
            var d = Progresso.Importar(p.Exportar());
            Assert.AreEqual(30, d.Essencia);
        }

        [Test]
        public void Acerto_do_xadrez_aplica_so_a_diferenca_do_saldo_do_servidor()
        {
            var p = new Progresso();
            p.ReceberEssencia(100);
            Assert.AreEqual(-40, p.AcertarXadrez(-40));
            Assert.AreEqual(60, p.Essencia);
            Assert.AreEqual(0, p.AcertarXadrez(-40), "mesmo saldo de novo não muda nada");
            Assert.AreEqual(90, p.AcertarXadrez(50));
            Assert.AreEqual(150, p.Essencia);
            Assert.AreEqual(50, Progresso.Importar(p.Exportar()).SaldoDoXadrez);
        }

        [Test]
        public void Essencia_e_da_conta_e_segue_entre_personagens()
        {
            var conta = new DadosDaConta();
            conta.Personagens.Add(new FichaDoPersonagem { Id = "p1", Nome = "A", ClasseId = Progresso.ClassePadrao, Progresso = new DadosDoProgresso() });
            conta.AtivoId = "p1";
            var p = RegrasDaConta.ProgressoDoAtivo(conta);
            p.ReceberEssencia(12);
            p.AcertarXadrez(5);
            RegrasDaConta.Guardar(conta, p);
            Assert.AreEqual(17, conta.Essencia);
            Assert.AreEqual(5, conta.SaldoDoXadrez);
            Assert.AreEqual(17, RegrasDaConta.ProgressoDoAtivo(conta).Essencia);
        }
    }
}
