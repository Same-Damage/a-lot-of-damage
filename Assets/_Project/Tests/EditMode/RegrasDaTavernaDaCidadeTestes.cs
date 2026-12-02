using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    public class RegrasDaTavernaDaCidadeTestes
    {
        [Test]
        public void Perto_do_assento_acha_a_mesa_e_o_lado()
        {
            var a = RegrasDaTavernaDaCidade.Assento(2, CorNoXadrez.Pretas);
            Assert.AreEqual(2, RegrasDaTavernaDaCidade.MesaPerto(a.x + 0.3f, a.z, out var lado));
            Assert.AreEqual(CorNoXadrez.Pretas, lado);
            Assert.AreEqual(-1, RegrasDaTavernaDaCidade.MesaPerto(15, 10, out _));
        }

        [Test]
        public void Posicao_da_rede_fica_dentro_do_salao()
        {
            float x = 500, z = -500;
            Assert.IsTrue(RegrasDaTavernaDaCidade.Ponto(ref x, ref z));
            Assert.LessOrEqual(x, RegrasDaTavernaDaCidade.MeiaLargura);
            Assert.GreaterOrEqual(z, -RegrasDaTavernaDaCidade.MeioFundo);
            float n = float.NaN;
            Assert.IsFalse(RegrasDaTavernaDaCidade.Ponto(ref n, ref z));
        }

        [Test]
        public void Id_da_mesa_e_valido_para_o_servidor()
        {
            Assert.IsTrue(IdsDasMesas.Valido(RegrasDaTavernaDaCidade.IdDaMesa("aBc123-x", 3)));
            Assert.IsTrue(IdsDasMesas.Valido(RegrasDaTavernaDaCidade.IdDaMesa("", 0)));
            Assert.IsFalse(IdsDasMesas.Valido("mesa com espaço"));
        }

        [Test]
        public void Portas_da_cidade_e_do_salao()
        {
            Assert.IsTrue(RegrasDaTavernaDaCidade.PertoDaPortaNaCidade(0, 17.5f));
            Assert.IsFalse(RegrasDaTavernaDaCidade.PertoDaPortaNaCidade(0, 0));
            Assert.IsTrue(RegrasDaTavernaDaCidade.PertoDaSaida(RegrasDaTavernaDaCidade.PortaX, RegrasDaTavernaDaCidade.PortaZ + 1));
        }

        [Test]
        public void Baloes_quebram_o_texto_e_cortam_o_excesso()
        {
            Assert.AreEqual("olá", RegrasDoBalaoDeFala.Quebrar("olá"));
            string longo = new string('a', 10) + " " + new string('b', 20) + " " + new string('c', 20) + " " + new string('d', 20);
            var linhas = RegrasDoBalaoDeFala.Quebrar(longo).Split('\n');
            Assert.AreEqual(RegrasDoBalaoDeFala.MaximoDeLinhas, linhas.Length);
            Assert.IsTrue(linhas[2].EndsWith("…"));
            Assert.Greater(RegrasDoBalaoDeFala.Duracao(longo), RegrasDoBalaoDeFala.Duracao("oi"));
        }
    }
}
