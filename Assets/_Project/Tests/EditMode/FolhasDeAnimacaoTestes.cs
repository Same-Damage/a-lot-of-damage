using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    public class FolhasDeAnimacaoTestes
    {
        static FolhaDeAnimacao Lobo => FolhasDeAnimacao.Do(FormaDoMonstro.Quadrupede);

        [Test]
        public void So_o_quadrupede_tem_folha_por_enquanto()
        {
            Assert.IsNotNull(Lobo);
            Assert.IsNull(FolhasDeAnimacao.Do(FormaDoMonstro.Golem));
        }

        [Test]
        public void Todo_quadro_da_folha_existe_no_atlas()
        {
            foreach (AnimacaoDaFolha a in System.Enum.GetValues(typeof(AnimacaoDaFolha)))
                foreach (int q in Lobo.Quadros(a))
                    Assert.That(q, Is.InRange(0, Lobo.Colunas * Lobo.Linhas - 1), a.ToString());
        }

        [Test]
        public void Parado_e_andar_dao_a_volta()
        {
            var parado = Lobo.Quadros(AnimacaoDaFolha.Parado);
            float volta = parado.Length / Lobo.QuadrosPorSegundo(AnimacaoDaFolha.Parado);
            Assert.AreEqual(Lobo.Quadro(AnimacaoDaFolha.Parado, 0), Lobo.Quadro(AnimacaoDaFolha.Parado, volta + 0.001f));
        }

        [Test]
        public void Golpe_cobre_a_duracao_inteira_e_termina_na_mordida()
        {
            var golpe = Lobo.Quadros(AnimacaoDaFolha.Golpe);
            Assert.AreEqual(golpe[0], Lobo.QuadroPorProgresso(AnimacaoDaFolha.Golpe, 0));
            Assert.AreEqual(golpe[golpe.Length - 1], Lobo.QuadroPorProgresso(AnimacaoDaFolha.Golpe, 0.999f));
            Assert.AreEqual(golpe[golpe.Length - 1], Lobo.QuadroPorProgresso(AnimacaoDaFolha.Golpe, 2));
        }

        [Test]
        public void O_uivo_da_entrada_e_curto_e_o_preparo_vem_antes_do_bote()
        {
            float uivo = Lobo.Quadros(AnimacaoDaFolha.Uivo).Length / Lobo.QuadrosPorSegundo(AnimacaoDaFolha.Uivo);
            Assert.LessOrEqual(uivo, 0.5f);
            var preparo = Lobo.Quadros(AnimacaoDaFolha.Preparo);
            Assert.AreEqual(Lobo.Quadros(AnimacaoDaFolha.Golpe)[0], preparo[0]);
            Assert.AreEqual(preparo[preparo.Length - 1], Lobo.Quadro(AnimacaoDaFolha.Preparo, 5));
        }

        [Test]
        public void A_morte_para_no_ultimo_quadro_deitado()
        {
            var morte = Lobo.Quadros(AnimacaoDaFolha.Morte);
            Assert.AreEqual(morte[morte.Length - 1], Lobo.Quadro(AnimacaoDaFolha.Morte, 10));
            Assert.IsFalse(Lobo.Repete(AnimacaoDaFolha.Morte));
            Assert.IsTrue(Lobo.Repete(AnimacaoDaFolha.Andar));
        }
    }
}
