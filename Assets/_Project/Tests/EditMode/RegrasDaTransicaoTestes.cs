using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    public class RegrasDaTransicaoTestes
    {
        [Test]
        public void Andamento_vai_de_zero_a_um_dentro_da_parte()
        {
            var p = RegrasDaTransicao.Pinceladas;
            Assert.AreEqual(0, RegrasDaTransicao.Andamento(p, p.Inicio - 0.1f));
            Assert.AreEqual(0.5f, RegrasDaTransicao.Andamento(p, (p.Inicio + p.Fim) / 2), 1e-4);
            Assert.AreEqual(1, RegrasDaTransicao.Andamento(p, p.Fim + 0.1f));
        }

        [Test]
        public void Cada_parte_aparece_cheia_e_some_no_fim()
        {
            var p = RegrasDaTransicao.Anel;
            Assert.AreEqual(0, RegrasDaTransicao.Opacidade(p, p.Inicio - 0.01f));
            Assert.AreEqual(1, RegrasDaTransicao.Opacidade(p, p.Inicio + 0.01f));
            Assert.Less(RegrasDaTransicao.Opacidade(p, p.Fim - 0.02f), 0.3f);
            Assert.AreEqual(0, RegrasDaTransicao.Opacidade(p, p.Fim));
        }

        [Test]
        public void A_abertura_segue_a_ordem_risco_estrela_pinceladas_anel()
        {
            Assert.Less(RegrasDaTransicao.Risco.Inicio, RegrasDaTransicao.Estrela.Inicio);
            Assert.Less(RegrasDaTransicao.Estrela.Inicio, RegrasDaTransicao.Pinceladas.Inicio);
            Assert.Less(RegrasDaTransicao.Pinceladas.Inicio, RegrasDaTransicao.Anel.Inicio);
            Assert.LessOrEqual(RegrasDaTransicao.Grito.Fim, RegrasDaTransicao.DuracaoDaAbertura);
        }

        [Test]
        public void O_grito_chega_grande_e_assenta()
        {
            Assert.Greater(RegrasDaTransicao.EscalaDoGrito(RegrasDaTransicao.Grito.Inicio), 1.5f);
            Assert.AreEqual(1, RegrasDaTransicao.EscalaDoGrito(RegrasDaTransicao.Grito.Inicio + 0.2f), 1e-4);
        }

        [Test]
        public void Ataque_preventivo_e_dourado_e_tem_outro_grito()
        {
            Assert.IsTrue(RegrasDaTransicao.Dourada(Vantagem.Preventivo));
            Assert.IsFalse(RegrasDaTransicao.Dourada(Vantagem.Normal));
            Assert.AreEqual("ATAQUE PREVENTIVO!", RegrasDaTransicao.TextoDoGrito(Vantagem.Preventivo));
            Assert.AreEqual("À LUTA!", RegrasDaTransicao.TextoDoGrito(Vantagem.Normal));
        }

        [Test]
        public void Desenhos_da_abertura_tem_pixels_e_as_pinceladas_variam_pela_semente()
        {
            Assert.IsTrue(TemPixel(DesenhosDaAbertura.Estrela()));
            Assert.IsTrue(TemPixel(DesenhosDaAbertura.Anel()));
            var a = DesenhosDaAbertura.Pincelada(1);
            Assert.IsTrue(TemPixel(a));
            CollectionAssert.AreEqual(a.Pixels, DesenhosDaAbertura.Pincelada(1).Pixels);
            CollectionAssert.AreNotEqual(a.Pixels, DesenhosDaAbertura.Pincelada(2).Pixels);
        }

        [Test]
        public void No_mapa_a_camera_mergulha_e_rola_cada_vez_mais()
        {
            var comeco = RegrasDaTransicao.MergulhoNoMapa(0);
            var meio = RegrasDaTransicao.MergulhoNoMapa(0.5f);
            var fim = RegrasDaTransicao.MergulhoNoMapa(1);
            Assert.AreEqual(0, comeco.Rolar);
            Assert.AreEqual(0, comeco.Aproximar);
            Assert.Greater(meio.Rolar, 0);
            Assert.Greater(fim.Rolar, meio.Rolar);
            Assert.Greater(fim.Aproximar, meio.Aproximar);
        }

        [Test]
        public void Na_arena_o_giro_comeca_de_lado_e_termina_no_enquadramento_travado()
        {
            var comeco = RegrasDaTransicao.GiroNaArena(0);
            var fim = RegrasDaTransicao.GiroNaArena(RegrasDaTransicao.SegundosDoGiro);
            Assert.Greater(System.Math.Abs(comeco.Orbita), 90);
            Assert.Greater(comeco.Aproximar, 0);
            Assert.AreEqual(0, fim.Orbita, 1e-4);
            Assert.AreEqual(0, fim.Aproximar, 1e-4);
            Assert.AreEqual(0, fim.Rolar, 1e-4);
            Assert.AreEqual(0, fim.Baixar, 1e-4);
        }

        [Test]
        public void O_tremor_estoura_na_explosao_e_some()
        {
            Assert.AreEqual(0, RegrasDaTransicao.Tremor(-0.1f));
            Assert.Greater(RegrasDaTransicao.Tremor(0), 0.2f);
            Assert.Less(RegrasDaTransicao.Tremor(0.3f), RegrasDaTransicao.Tremor(0.1f));
            Assert.AreEqual(0, RegrasDaTransicao.Tremor(0.5f));
        }

        [Test]
        public void Linhas_de_velocidade_deixam_o_meio_vazio()
        {
            var d = DesenhosDaAbertura.Velocidade(1);
            Assert.IsTrue(TemPixel(d));
            Assert.AreEqual(Tons.Vazio, d.Em(d.Largura / 2, d.Altura / 2));
        }

        static bool TemPixel(DesenhoEmPixels d)
        {
            foreach (var p in d.Pixels) if (p != Tons.Vazio) return true;
            return false;
        }
    }
}
